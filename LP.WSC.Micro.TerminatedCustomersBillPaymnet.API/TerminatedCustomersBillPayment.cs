using LP.Core.Utilities.Logging;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.Logs;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.TerminatedCustomersBillPaymnet;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel.Security;
using System.Web;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;

namespace LP.WSC.Micro.TerminatedCustomersBillPayment.API
{
    public class TerminatedCustomersBillPayment
    {
        private readonly string defaultRecordforUnreigesterdUsers = ConfigurationManager.AppSettings["defaultRecordforUnreigesterdUsers"] ?? "966000000000";

        /// <summary>
        /// Resolves payer email using the booked record for each bill line (Quick Top Up pattern); <paramref name="emailAddresss"/> after the loop is the last processed line — booked email when registered, else <c>{Number}@virginmobile.sa</c>.
        /// </summary>
        private string ResolvePaymentEmailAddressForLastProcessedLine(BillPaymentData[] lines)
        {
            if (lines == null || lines.Length == 0)
                return string.Empty;

            string emailAddresss = string.Empty;
            using (var db = new WSCEntities())
            {
                foreach (var line in lines)
                {
                    if (line == null || string.IsNullOrWhiteSpace(line.Number))
                        continue;

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == line.Number && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (bookednumber == null || bookednumber.RegId == 0)
                    {
                        bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == defaultRecordforUnreigesterdUsers && x.BookingStatus == 1);
                        emailAddresss = line.Number + "@virginmobile.sa";
                    }
                    else
                    {
                        emailAddresss = bookednumber.Email;
                    }
                }
            }

            return emailAddresss;
        }

        public OnlineBillsPaymentResults OnlineBillsPayment(string alias, LBillPaymentData BillPaymentData, out int responseCode)
        {
            int reCodee = 0;
            OnlineBillsPaymentResults paymentBillsPaymentresults = new OnlineBillsPaymentResults();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";

            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            var lstpayment = new List<PaymentItem>();

            string uid = string.Empty;

            string brand = HttpClientContext.Get("Virgin-Brand");
            foreach (var _data in BillPaymentData.BillPaymentData)
            {
                PaymentItem _PaymentItem = new PaymentItem() { Amount = _data.Amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = _data.Number };
                lstpayment.Add(_PaymentItem);
            }

            string emailAddresss = ResolvePaymentEmailAddressForLastProcessedLine(BillPaymentData?.BillPaymentData);

            PaymentRequest paymentRequest = new PaymentRequest();
            paymentRequest.CardAlias = alias;
            paymentRequest.CVV = "";
            paymentRequest.EmailAddresss = emailAddresss;
            paymentRequest.UserIp = userIp;
            paymentRequest.UID = uid;
            paymentRequest.Channel = !string.IsNullOrEmpty(brand) && brand.ToLower() == "friendi" && ChannelID.ToLower() == "web" ? "WebTopup" : ChannelID.ToLower();
            if (brand.ToLower() == "friendi-web")
            {
                paymentRequest.Channel = brand.ToLower();
            }
            paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
            paymentRequest.IsOnlinePayment = true;
            paymentRequest.Benefited_UID = uid;
            paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
            paymentRequest.PaymentTransActionId = -1;
            paymentRequest.Items = lstpayment.ToArray();
            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.QUICK_RECHARGE.ToString();
            paymentresponse = paymentgateway.Pay(paymentRequest, null);

            if (Convert.ToInt32(paymentresponse.Status) == -100)
            {
                responseCode = 27;
                return paymentBillsPaymentresults;
            }
            else if (Convert.ToInt32(paymentresponse.Status) == 13)
            {
                responseCode = -7;
                return paymentBillsPaymentresults;
            }
            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
            {
                responseCode = -8;
                return paymentBillsPaymentresults;
            }

            using (var db = new WSCEntities())
            {
                foreach (var _data in BillPaymentData.BillPaymentData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.PayPostPaidBillForTerminated,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount,
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = 0,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                    };
                    db.ServicePayment.Add(servicepayment);
                }
                db.SaveChanges();
                try
                {

                    NotificationEngine notification = new NotificationEngine();
                    foreach (var _data in BillPaymentData.BillPaymentData)
                    {
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MSISDN == _data.Number && x.ServiceId == (int)Core.Utilites.Services.PayPostPaidBillForTerminated && x.PaymentStatus == (int)Core.Utilites.PaymentStatus.Initiated);

                        db.SaveChanges();

                        if (Convert.ToInt32(paymentresponse.Status) == 20)
                        {
                            paymentBillsPaymentresults = new OnlineBillsPaymentResults
                            {
                                HTML_ANSWER = paymentresponse.HtmlAnswer,
                                OrderID = paymentresponse.OrderId,
                                Status = "2"
                            };
                            responseCode = 1;
                            reCodee = 1;
                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                            db.SaveChanges();

                            // add delay to be sure that the service is added 
                            System.Threading.Thread.Sleep(2000);

                            //return paymentonetimeresults;
                        }
                        else
                        {

                            servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                            db.SaveChanges();
                            responseCode = 6;
                            reCodee = 6;
                            return paymentBillsPaymentresults;
                        }
                    }
                    responseCode = reCodee;
                    return paymentBillsPaymentresults;

                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex.Message);
                    responseCode = -1;
                    return paymentBillsPaymentresults;
                }
            }


        }

        public ConfirmBillPaymentResponse OnlineBillsPaymentApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, LBillPaymentData BillPaymentData, out int responseCode, out List<NumberList> _NumberList)
        {
            ConfirmBillPaymentResponse paymentonetimeresults = new ConfirmBillPaymentResponse();
            string ChannelID = "WebTopup";
            string comment = null;
            string userIp = "10.10.10.10";
            int reCode = 0;
            List<NumberList> oNumberList = new List<NumberList>();
            string emailAddresss = string.Empty;
            int ConfirmresponseCode;

            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            var lstpayment = new List<PaymentItem>();
            foreach (var data in BillPaymentData.BillPaymentData)
            {

                PaymentItem _PaymentItem = new PaymentItem() { Amount = data.Amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = data.Number };
                lstpayment.Add(_PaymentItem);


            }

            string uid = string.Empty;
            var firstMsisdn = BillPaymentData.BillPaymentData.FirstOrDefault()?.Number;
            if (!string.IsNullOrEmpty(firstMsisdn))
            {
                NobillCommunicator.VMNobillAPIs.AccountData accountDetails = null;
                int code = CreditManagementAPIs.GetAccountData(firstMsisdn, out accountDetails);
                if (code == CreditManagementAPIs.NobillSuccessCode && accountDetails != null)
                {
                    var crmresponse = CRMWrapper.GetActivationDetails(accountDetails.AccountNum);
                    if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                        uid = crmresponse.AccountNo;
                    else
                        uid = accountDetails.AccountNum;
                }
            }

            emailAddresss = ResolvePaymentEmailAddressForLastProcessedLine(BillPaymentData?.BillPaymentData);

            PaymentRequest paymentRequest = new PaymentRequest();
            paymentRequest.Apple_Header = new AppleHeader();
            paymentRequest.Apple_PaymentMethod = new ApplePaymentMethod();
            paymentRequest.Apple_ApplicationData = Apple_ApplicationData;
            paymentRequest.Apple_Data = apple_data;
            paymentRequest.Apple_Signature = apple_signature;
            paymentRequest.Apple_Header.apple_ephemeralPublicKey = apple_ephemeralPublicKey;
            paymentRequest.Apple_Header.apple_publicKeyHash = apple_publicKeyHash;
            paymentRequest.Apple_Header.apple_transactionId = apple_transactionId;
            paymentRequest.Apple_PaymentMethod.apple_displayName = apple_displayName;
            paymentRequest.Apple_PaymentMethod.apple_network = apple_network;
            paymentRequest.Apple_PaymentMethod.apple_type = apple_type;
            paymentRequest.Items = lstpayment.ToArray();
            paymentRequest.EmailAddresss = emailAddresss;
            paymentRequest.UserIp = userIp;
            paymentRequest.UID = uid;
            paymentRequest.Channel = ChannelID.ToLower() == "web" ? "WebTopup" : ChannelID;
            paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
            paymentRequest.IsOnlinePayment = false;
            paymentRequest.Benefited_UID = uid;


            paymentresponse = paymentgateway.Pay(paymentRequest, null);
            try
            {
                if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                {
                    responseCode = 27;
                    _NumberList = new List<NumberList>();

                    return paymentonetimeresults;
                }
                else if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 13)
                {
                    responseCode = -7;
                    _NumberList = new List<NumberList>();

                    return paymentonetimeresults;
                }
                else if (paymentresponse.NCERROR != null && paymentresponse.NCERROR.All(char.IsDigit) && Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                {
                    responseCode = -8;
                    _NumberList = new List<NumberList>();

                    return paymentonetimeresults;
                }
            }
            catch (Exception ex)
            {

            }

            using (var db = new WSCEntities())
            {
                foreach (var _data in BillPaymentData.BillPaymentData)
                {
                    var servicepayment = new ServicePayment
                    {
                        ServiceId = (int)Core.Utilites.Services.PayPostPaidBillForTerminated,
                        MSISDN = _data.Number,
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        Amount = _data.Amount,
                        ChannelId = ChannelID,
                        CreationDate = DateTime.Now,
                        RegId = 0,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,
                        PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                    };
                    db.ServicePayment.Add(servicepayment);
                }
                db.SaveChanges();

                bool confirm = OnlineConfirmBillsPayment(paymentresponse.OrderId, paymentresponse.Status, out ConfirmresponseCode, out _NumberList);

                if (confirm == true)
                {
                    responseCode = 0;
                    _NumberList = oNumberList;
                    return paymentonetimeresults;
                }
                else
                {

                    responseCode = ConfirmresponseCode;
                    _NumberList = oNumberList;
                    return paymentonetimeresults;
                }

            }





        }


        public bool OnlineConfirmBillsPayment(string orderId, string status, out int responseCode, out List<NumberList> _NumberList)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            bool SuccessResponse = false;



            _NumberList = new List<NumberList>();

            Logs.Information(
                string.Format("Terminated bill confirm started. orderId={0}, statusFromClient={1}", orderId ?? "(null)", status ?? "(null)"),
                "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");

            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            Logs.Information(
                "Terminated bill after gateway confirm. " + FormatCreditCardRegistrationResponseBrief(result),
                "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    List<ServicePayment> servicepayment = db.ServicePayment.Where(x => x.OrderID == orderId).ToList();

                    if (servicepayment != null && servicepayment.Count > 0)
                    {
                        var lineSummary = string.Join(", ", servicepayment.Select(sp =>
                            string.Format("ServicePaymentId={0},MSISDN={1},PaymentTransactionId={2},Delivered={3}",
                                sp.ID, sp.MSISDN ?? "(null)", sp.PaymentTransactionId.HasValue ? sp.PaymentTransactionId.ToString() : "(null)", sp.IsServiceDelivered)));
                        Logs.Information(
                            string.Format("ServicePayment rows for orderId (count={0}): {1}", servicepayment.Count, lineSummary),
                            "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                    }
                    else
                    {
                        Logs.Information(
                            string.Format("No ServicePayment rows found for orderId={0}", orderId ?? "(null)"),
                            "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                    }

                    if (servicepayment != null && servicepayment.Count > 0)
                    {
                        foreach (ServicePayment item in servicepayment)
                        {
                            if (item.IsServiceDelivered)
                                continue;

                            // Two CRM payment attempts; on third step (all failed) trigger refund or recorded failure.
                            const int maxCrmPaymentAttempts = 2;
                            bool crmPaymentSucceeded = false;
                            for (int attempt = 0; attempt < maxCrmPaymentAttempts; attempt++)
                            {
                                PaymentAPIResponse crmResponse = null;
                                try
                                {
                                    crmResponse = CRMWrapper.PaymentAPI(CreateCrmPaymentApiRequest(item));
                                }
                                catch (Exception)
                                {
                                    //Plz remove this once the testing is complete or wrap it inside env var check
                                    if (attempt < maxCrmPaymentAttempts - 1)
                                        continue;
                                }

                                var crmErr = crmResponse == null ? "(null)" : (crmResponse.ErrorCode ?? "(null)");
                                Logs.Information(
                                    string.Format("CRM PaymentAPI attempt {0}/{1} for ServicePaymentId={2}, MSISDN={3}, ErrorCode={4}",
                                        attempt + 1, maxCrmPaymentAttempts, item.ID, item.MSISDN ?? "(null)", crmErr),
                                    "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");

                                if (crmResponse != null && crmResponse.ErrorCode == "0")
                                {
                                    UpdateServicePaymentAfterCrmResult(item, db, paymentStatus: 4, numberListStatus: "Success", _NumberList);
                                    SuccessResponse = true;
                                    crmPaymentSucceeded = true;
                                    break;
                                }
                            }

                            if (crmPaymentSucceeded)
                                continue;

                            if (item.PaymentTypeId != 0)
                            {
                                Logs.Information(
                                    string.Format("CRM failed; refund path. ServicePaymentId={0}, PaymentTypeId={1}, Amount={2}",
                                        item.ID, item.PaymentTypeId, item.Amount),
                                    "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                                paymentGateWayAPIs.RefundPayment(item.PaymentTypeId ?? 0, Convert.ToDecimal(item.Amount), "BillPaymentFaild", "SC", item.MSISDN);
                                UpdateServicePaymentAfterCrmResult(item, db, paymentStatus: 7, numberListStatus: "refunded", _NumberList);
                                SuccessResponse = true;
                            }
                            else
                            {
                                Logs.Information(
                                    string.Format("CRM failed; no refund (PaymentTypeId=0). ServicePaymentId={0}", item.ID),
                                    "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                                UpdateServicePaymentAfterCrmResult(item, db, paymentStatus: 3, numberListStatus: "failed", _NumberList);
                                SuccessResponse = true;
                            }
                        }
                        responseCode = 0;
                        Logs.Information(
                            string.Format("Confirm branch: multi-line CRM path finished. responseCode=0, SuccessResponse={0}", SuccessResponse),
                            "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                        return SuccessResponse;
                    }
                    responseCode = 0;
                    Logs.Information(
                        string.Format("Confirm branch: ServicePayment count<=1 (no multi-line CRM loop). responseCode=0, SuccessResponse={0}", SuccessResponse),
                        "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                    return SuccessResponse;

                }


            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {

                    if (result?.Acquirer_Response_Code != "00")
                    {
                        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(result.Acquirer_Response_Code);
                        Logs.Information(
                            string.Format("Confirm branch: gateway returned acquirer code ({0}), mapped responseCode={1}", result.Acquirer_Response_Code, responseCode),
                            "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                        return false;
                    }
                    else
                    {
                        responseCode = 0;
                        Logs.Information(
                            "Confirm branch: gateway ID=0 but acquirer 00; treating as success (responseCode=0).",
                            "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                        return true;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                        responseCode = -10;
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        responseCode = -8;
                    else
                        responseCode = -2;
                    Logs.Information(
                        string.Format("Confirm branch: gateway confirm not OK (ID=0), no acquirer code; client status mapped to responseCode={0}", responseCode),
                        "TerminatedCustomersBillPayment.OnlineConfirmBillsPayment");
                    return false;
                }

            }
        }

        private static string FormatCreditCardRegistrationResponseBrief(CreditCardRegistrationResponse r)
        {
            if (r == null)
                return "result=(null)";
            return string.Format(
                "result.ID={0}, Acquirer_Response_Code={1}, Processor_Response_Code={2}, CardType={3}, HasAlias={4}",
                r.ID,
                r.Acquirer_Response_Code ?? "(null)",
                r.Processor_Response_Code ?? "(null)",
                r.CardType ?? "(null)",
                !string.IsNullOrEmpty(r.ALIAS));
        }

        private static PaymentAPIRequest CreateCrmPaymentApiRequest(ServicePayment item)
        {
            return new PaymentAPIRequest
            {
                MSISDN = item.MSISDN,
                Amount = Convert.ToDecimal(item.Amount),
                ContactNo = null,
                Notes = null,
                PaymentMethod = 3,
                ReceiptNumber = item.PaymentTransactionId.ToString()
            };
        }

        private static void UpdateServicePaymentAfterCrmResult(
            ServicePayment item,
            WSCEntities db,
            int paymentStatus,
            string numberListStatus,
            List<NumberList> numberList)
        {
            var numberDetails = new NumberList
            {
                Number = item.MSISDN,
                Amount = Convert.ToDouble(item.Amount),
                Status = numberListStatus
            };

            item.UpdateStatusDate = DateTime.Now;
            item.Status = (int)ePaymentStatus.COMPLETED;
            item.IsConfirmed = true;
            item.IsServiceDelivered = true;
            item.PaymentStatus = paymentStatus;
            db.SaveChanges();
            numberList.Add(numberDetails);
        }

    }
}