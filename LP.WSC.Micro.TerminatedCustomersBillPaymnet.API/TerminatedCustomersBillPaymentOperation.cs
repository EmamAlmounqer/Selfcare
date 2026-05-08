using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.SurveyLinkIntegration;
using LP.WSC.Micro.DataContract.TerminatedCustomersBillPaymnet;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace LP.WSC.Micro.TerminatedCustomersBillPayment.API
{
    public class TerminatedCustomersBillPaymentOperation : OperationBase
    {
        private decimal MaximumAmountForNotTerminationNumber = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MaximumAmountForNotTerminationNumber"]);
        private decimal MinimumAmountForNotTerminationNumber = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MinimumAmountForNotTerminationNumber"]);
        private decimal MinimumAmountForTerminationNumber = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MinimumAmountForTerminationNumber"]);
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public PendingBillsPaymentResponse PendingBillsPayment(string CivilID)
        {

            PendingBillsPaymentResponse Result = new PendingBillsPaymentResponse();
            Result.PendingBillsPaymentDetails = new List<PendingBillsPaymentDetails>();

            //PendingBillsPaymentDetails SCpendingBill = new PendingBillsPaymentDetails();

            if (!string.IsNullOrEmpty(CivilID))
            {

                List<CRMPendingInvoiceResponse> InvoicesListResponse = new List<CRMPendingInvoiceResponse>();
                InvoicesListResponse = CRMWrapper.GetUnpaidInvoice(CivilID);

                if (InvoicesListResponse != null && InvoicesListResponse.Count > 1)
                {
                    foreach (CRMPendingInvoiceResponse Invoice in InvoicesListResponse)
                    {
                        PendingBillsPaymentDetails SCpendingBill = new PendingBillsPaymentDetails();

                        SCpendingBill.MSISDN = Invoice.MSISDN;
                        SCpendingBill.MaskMSISDN = MaskContactNumber(Invoice.MSISDN);
                        SCpendingBill.Status = Invoice.Status;
                        SCpendingBill.InvoiceNo = Invoice.ReceiptNumber;
                        SCpendingBill.NumberType = Invoice.NumberType;

                        DateTime? suspensionDate = null;
                        if (Invoice.SuspensionDate != null)
                            suspensionDate = ParseInvoiceBillDate(Invoice.SuspensionDate);

                        SCpendingBill.SuspensionDate = suspensionDate.ToWSCFormat();

                        DateTime? dueDate = null;
                        if (Invoice.DueDate != null)
                            suspensionDate = ParseInvoiceBillDate(Invoice.DueDate);

                        SCpendingBill.DueDate = dueDate.ToWSCFormat();


                        SCpendingBill.TotalDueAmount = Invoice.Amount;
                        SCpendingBill.email = Invoice.Email;

                        if (Invoice.Status == "terminated")
                        {
                            SCpendingBill.MaximumAmount = Invoice.Amount;
                            if (Invoice.Amount != 0)
                                SCpendingBill.MinimumAmount = MinimumAmountForTerminationNumber;
                            else
                                SCpendingBill.MinimumAmount = Invoice.Amount;
                        }

                        else
                        {
                            SCpendingBill.MaximumAmount = MaximumAmountForNotTerminationNumber;
                            if (Invoice.Amount != 0)
                                SCpendingBill.MinimumAmount = MinimumAmountForNotTerminationNumber;
                            else
                                SCpendingBill.MinimumAmount = Invoice.Amount;
                        }



                        Result.PendingBillsPaymentDetails.Add(SCpendingBill);


                    }

                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    return Result;
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return Result;
            }


        }

        /// <summary>
        /// Validates civil ID: 10 digits, starts with 1 (KSA citizen) or 2 (iqama holder).
        /// </summary>
        public static bool IsValidCivilId(string civilId)
        {
            if (string.IsNullOrWhiteSpace(civilId)) return false;
            return Regex.IsMatch(civilId.Trim(), @"^[12][0-9]{9}$");
        }

        /// <summary>
        /// Process unpaid bills flow: CheckUnpaidBills -> GetUnpaidInvoice -> GetSecureLinks -> SendPendingBillsOnCivilIdNotification.
        /// </summary>
        public async Task<UnpaidBillsResponse> ProcessUnpaidBills(string civilId)
        {
            var response = new UnpaidBillsResponse { Success = false, HasUnpaidBills = false };

            var checkResult = await CRMWrapper.CheckUnpaidBillsAsync(civilId).ConfigureAwait(false);
            if (checkResult == null || !checkResult.HasUnpaidBills)
                return response;

            //var invoices = await CRMWrapper.GetUnpaidInvoiceAsync(civilId).ConfigureAwait(false);
            //if (invoices == null || invoices.Count == 0)
            //    return response;

            var metadata = new SecureLinksMetadata
            {
                CustomerName = checkResult.CustomerName ?? string.Empty,
                CivilId = civilId,
                TotalAmount = checkResult.TotalUnpaidAmount,
                BillsCount = checkResult.BillsCount,
                Purpose = "terminated_customer_payment"
            };

            var secureLinksResponse = await SurveyWrapper.GetSecureLinks(new SecureLinksRequest
            {
                LinkType = "PAYMENT",
                Metadata = metadata,
                TtlSeconds = SurveyWrapper.DefaultTtlSeconds
            }).ConfigureAwait(false);

            if (secureLinksResponse.ExceptionThrown)
                throw new InvalidOperationException(secureLinksResponse.Message ?? "Secure links service request failed.");

            if (!secureLinksResponse.Success || string.IsNullOrEmpty(secureLinksResponse.SecureLinkId))
                return response;

            var notificationSent = await NotificationWrapper.SendPendingBillsOnCivilIdNotification(civilId, secureLinksResponse.SecureLinkId).ConfigureAwait(false);
            if (!notificationSent)
                return response;

            response.Success = true;
            response.HasUnpaidBills = checkResult.HasUnpaidBills;
            return response;
        }

        /// <summary>
        /// Resolves secure link metadata via SurveyWrapper, then loads unpaid bills from CRM for <c>metadata.civilId</c>.
        /// </summary>
        public async Task<SecureLinkBillsGetResult> GetSecureLinkBillsAsync(string secureLinkId)
        {
            if (string.IsNullOrWhiteSpace(secureLinkId))
            {
                return new SecureLinkBillsGetResult
                {
                    Success = false,
                    HttpStatusCode = (int)HttpStatusCode.BadRequest,
                    ErrorMessage = "Secure link ID is required"
                };
            }

            var retrieve = await SurveyWrapper.RetrieveSecureLink(secureLinkId.Trim()).ConfigureAwait(false);
            if (!retrieve.Success)
            {
                int status = retrieve.HttpStatusCode != 0
                    ? retrieve.HttpStatusCode
                    : (int)HttpStatusCode.BadGateway;
                return new SecureLinkBillsGetResult
                {
                    Success = false,
                    HttpStatusCode = status,
                    ErrorMessage = retrieve.Message ?? "Secure link could not be resolved",
                    ErrorCode = retrieve.ErrorCode
                };
            }

            var civilId = retrieve.Data?.Metadata?.CivilId;
            if (string.IsNullOrWhiteSpace(civilId))
            {
                return new SecureLinkBillsGetResult
                {
                    Success = false,
                    HttpStatusCode = (int)HttpStatusCode.BadGateway,
                    ErrorMessage = "Secure link metadata did not include a civil ID"
                };
            }

            civilId = civilId.Trim();

            decimal nonTerminatedMaxSar = decimal.Parse(ConfigurationManager.AppSettings["SecureLinkBillNonTerminatedMaxAmountSar"], CultureInfo.InvariantCulture);

            decimal minPercentOfDue = decimal.Parse( ConfigurationManager.AppSettings["SecureLinkBillMinPercentOfDue"], CultureInfo.InvariantCulture);


            var invoices = (await CRMWrapper.GetUnpaidInvoiceAsync(civilId).ConfigureAwait(false) ?? new List<CRMPendingInvoiceResponse>())
                .Where(inv => RoundMoney(inv.Amount) > 0)
                .ToList();

            var paymentItems = invoices
                .Select(inv => MapToSecureLinkPaymentItem(inv, minPercentOfDue, nonTerminatedMaxSar))
                .ToList();

            var data = new SecureLinkBillsListResponse
            {
                Bills = paymentItems
            };
            data.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return new SecureLinkBillsGetResult
            {
                Success = true,
                HttpStatusCode = (int)HttpStatusCode.OK,
                Data = data
            };
        }

        private static SecureLinkBillPaymentItem MapToSecureLinkPaymentItem(
            CRMPendingInvoiceResponse invoice,
            decimal minPercentOfDue,
            decimal nonTerminatedMaxAmountSar)
        {
            decimal due = RoundMoney(invoice.Amount);
            string status = invoice.Status ?? string.Empty;
            decimal minAmount = RoundMoney(due * minPercentOfDue);
            decimal maxAmount;
            if (IsTerminatedOrSuspendedByAdministrator(status))
                maxAmount = due;
            else
                maxAmount = RoundMoney(Math.Min(due, nonTerminatedMaxAmountSar));

            return new SecureLinkBillPaymentItem
            {
                Msisdn = invoice.MSISDN,
                Amount = due,
                Status = status,
                ReceiptNumber = invoice.ReceiptNumber,
                NumberType = invoice.NumberType,
                MinAmount = minAmount,
                MaxAmount = maxAmount,
                StatusDate = invoice.DueDate
            };
        }

        private static bool IsTerminatedOrSuspendedByAdministrator(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return false;
            string t = status.Trim();
            if (string.Equals(t, "terminated", StringComparison.OrdinalIgnoreCase))
                return true;
            if (string.Equals(t, "Suspended by administrator", StringComparison.OrdinalIgnoreCase))
                return true;
            return false;
        }

        private static decimal RoundMoney(decimal value)
        {
            return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        public static DateTime? ParseInvoiceBillDate(string invoice)
        {
            string dateFormat = "dd-MMM-yyyy";

            DateTime? billDate = null;

            if (invoice != null)
            {
                try
                {
                    billDate = DateTime.ParseExact(invoice, dateFormat, CultureInfo.InvariantCulture);
                }
                catch (FormatException)
                {
                    Console.WriteLine("String was not recognized as a valid DateTime.");
                }
            }

            return billDate;
        }
        public string MaskContactNumber(string contactNumber)
        {
            if (string.IsNullOrEmpty(contactNumber) || contactNumber.Length <= 6)
                return contactNumber; // return as it is if too short

            // Remove country code (first 3 digits)
            string numberWithoutCountry = contactNumber.Substring(3);

            // First 2 digits
            string firstPart = numberWithoutCountry.Substring(0, 2);

            // Last 4 digits
            string lastPart = numberWithoutCountry.Substring(numberWithoutCountry.Length - 4);

            // Final output
            return $"{firstPart}***{lastPart}";
        }


        public OnlineBillsPaymentResults OnlineBillsPayment(string alias, LBillPaymentData BillPaymentData)
        {
            OnlineBillsPaymentResults result = new OnlineBillsPaymentResults();
            int responseCode;
            TerminatedCustomersBillPayment OnlineBillsPaymentobj = new TerminatedCustomersBillPayment();



            foreach (var data in BillPaymentData.BillPaymentData)
            {
                if (data.Number.StartsWith("0"))
                {
                    data.Number = data.Number.Remove(0, 1);
                    if (!data.Number.StartsWith(COUNTRY_CODE)) data.Number = COUNTRY_CODE + data.Number;
                }
                else
                    data.Number = data.Number.StartsWith(COUNTRY_CODE) ? data.Number : COUNTRY_CODE + data.Number;
            }

            result = OnlineBillsPaymentobj.OnlineBillsPayment(alias, BillPaymentData, out responseCode);

            if (responseCode == 0)
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 30)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return result;
        }


        public ConfirmBillPaymentResponse OnlineBillsPaymentApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, LBillPaymentData BillPaymentData)
        {
            ConfirmBillPaymentResponse result = new ConfirmBillPaymentResponse();
            int responseCode;
            TerminatedCustomersBillPayment OnlineBillsPaymentobj = new TerminatedCustomersBillPayment();
            List<NumberList> _NumberList = new List<NumberList>();

            foreach (var data in BillPaymentData.BillPaymentData)
            {
                if (data.Number.StartsWith("0"))
                {
                    data.Number = data.Number.Remove(0, 1);
                    if (!data.Number.StartsWith(COUNTRY_CODE)) data.Number = COUNTRY_CODE + data.Number;
                }
                else
                    data.Number = data.Number.StartsWith(COUNTRY_CODE) ? data.Number : COUNTRY_CODE + data.Number;
            }


            result = OnlineBillsPaymentobj.OnlineBillsPaymentApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, BillPaymentData, out responseCode, out _NumberList);

            if (responseCode == 0)
            {
                List<NumberList> results = new List<NumberList>();

                foreach (var data in _NumberList)
                {
                    NumberList Details = new NumberList()
                    {
                        Amount = data.Amount,
                        Number = data.Number,
                        Status = data.Status,
                    };

                    results.Add(Details);
                }

                result.NumberList = results;
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                result.Response.IsSuccess = true;
            }
            else if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 30)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            //}
            //else
            //{
            //    result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return result;
            //}
            return result;

        }



        public ConfirmBillPaymentResponse OnlineConfirmBillsPayment(string Orderid, string Statusid)
        {
            ConfirmBillPaymentResponse result = new ConfirmBillPaymentResponse();
            int responseCode;
            TerminatedCustomersBillPayment OnlineBillsPaymentobj = new TerminatedCustomersBillPayment();
            List<NumberList> _NumberList = new List<NumberList>();
            bool Oconfirm = false;

            Oconfirm = OnlineBillsPaymentobj.OnlineConfirmBillsPayment(Orderid, Statusid, out responseCode, out _NumberList);

            if (responseCode == 0 && Oconfirm == true)
            {
                List<NumberList> results = new List<NumberList>();

                foreach (var data in _NumberList)
                {
                    NumberList Details = new NumberList()
                    {
                        Amount = data.Amount,
                        Number = data.Number,
                        Status = data.Status,
                    };

                    results.Add(Details);
                }

                result.NumberList = results;
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                result.Response.IsSuccess = true;
            }
            else if (responseCode == 1)
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == 6)
                result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -7)
                result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == 16)
                result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            else if (responseCode == 17)
                result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
            else if (responseCode == 25)
            {
                result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
            }
            else if (responseCode == 26)
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            else if (responseCode == 27)
                result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
            else if (responseCode == 28)
                result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
            else if (responseCode == 29)
                result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
            else if (responseCode == 30)
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            else if (responseCode == 31)
                result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
            else if (responseCode == 32)
                result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            //}
            //else
            //{
            //    result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return result;
            //}
            LP.WSC.Core.Logs.Logs.Information(
                string.Format(
                    "OnlineConfirmBillsPayment operation outcome: Orderid={0}, inner responseCode={1}, Oconfirm={2}, apiResponseCode={3}, IsSuccess={4}, ErrorMessage={5}, NumberListCount={6}",
                    Orderid ?? "(null)",
                    responseCode,
                    Oconfirm,
                    result.Response != null ? result.Response.Code : 0,
                    result.Response != null && result.Response.IsSuccess,
                    result.Response != null ? (result.Response.ErrorMessage ?? "") : "",
                    result.NumberList != null ? result.NumberList.Count : 0),
                "TerminatedCustomersBillPaymentOperation.OnlineConfirmBillsPayment");
            return result;
        }

    }
}