using LP.Core.Utilities.Logging;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.Integration;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using LP.WSC.Micro.DataContract.PostPaidBillManagment;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using System.Threading;
using System.Web;
using System.Web.Http;
using booleanResult = LP.WSC.Micro.DataContract.PostPaidBillManagment.booleanResult;
using Services = LP.WSC.Micro.DataContract.PostPaidBillManagment.Services;
using System.IO;
using System.Net.Mail;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using static System.Net.Mime.MediaTypeNames;

namespace LP.WSC.Micro.PostPaidBillManagment.API.v2
{
    public class PostPaidBillManagmentOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];


        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);


        public InvoicesListResponse InvoicesList(string MSISDN, int NumberOfRecords, string OTP)
        {
            GetInvoicesListResponse InvoicesListResponse = new GetInvoicesListResponse();
            GetSubscriptionDataResponse getSubscriptionDataResponse = new GetSubscriptionDataResponse();
            InvoicesListResponse Result = new InvoicesListResponse();

            String lang = (string)HttpClientContext.Get("Lang");
            if (lang != null)
            {
                lang = "EN";
            }
            else
            {
                if (lang.ToUpper() == "AR")
                    lang = "AR";
                else
                    lang = "EN";

            }


            if (!string.IsNullOrEmpty(MSISDN))
            {

                Result.InvoicesList = new List<DataContract.PostPaidBillManagment.InvoiceDetails>();
                InvoicesListResponse.InvoicesList = new List<Core.CRMIntegration.InvoiceDetails>();


                //------Validate otp -------------------------
                int maxRetryCount = Convert.ToInt32(ConfigurationManager.AppSettings["OTP_MaxRetryCount"]);
                int retryBlockMinutes = Convert.ToInt32(ConfigurationManager.AppSettings["OTP_RetryBlockMinutes"]);
                WSCEntities db = new WSCEntities();
                if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                var now = DateTime.Now;

                VerificationOTP otpRecord = db.VerificationOTP.OrderByDescending(x=>x.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);


                if (otpRecord == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoOTPrequest].Result;
                    return Result;
                }

                if (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP)
                {
                }
                else
                {
                    int retryCount = otpRecord.ValidationRetryCount ?? 0;

                    //  If user already reached max attempts
                    if (retryCount >= maxRetryCount)
                    {
                        if (otpRecord.LastValidationRetryDatetime.HasValue)
                        {
                            var minutesPassed = (now - otpRecord.LastValidationRetryDatetime.Value).TotalMinutes;

                            if (minutesPassed < retryBlockMinutes)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.MaxOTPAttemptsExceeded].Result;
                                return Result;
                            }
                            else
                            {
                                // Reset after block window
                                retryCount = 0;
                                otpRecord.ValidationRetryCount = 0;
                            }
                        }
                    }

                    //  SUCCESS CASE
                    if (otpRecord.Code == OTP && otpRecord.ExpiryDate > now)
                    {
                        otpRecord.Status = 0;
                        otpRecord.ValidationRetryCount = 0;
                        otpRecord.LastValidationRetryDatetime = null;

                        db.SaveChanges();


                    }
                    else if(otpRecord.Code == OTP && otpRecord.ExpiryDate < now)
                    {
                        otpRecord.ValidationRetryCount = retryCount + 1;
                        otpRecord.LastValidationRetryDatetime = now;
                       

                        db.SaveChanges();
                        Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        return Result;
                    }
                    else
                    {
                        // FAILED ATTEMPT
                        otpRecord.ValidationRetryCount = retryCount + 1;
                        otpRecord.LastValidationRetryDatetime = now;

                        db.SaveChanges();
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                        return Result;
                    }
                }

                //--------------------------------------------
                InvoicesListResponse = CRMWrapper.GetInvoicesList(new GetInvoicesListRequest() { MSISDN = MSISDN, Language = lang == "AR" ? Language.AR : Language.EN, NumberOfRecords = (short)NumberOfRecords });

                getSubscriptionDataResponse = CRMWrapper.GetSubscriptionDataByMSISDN(new GetSubscriptionDataRequest() { MSISDN = MSISDN });

                if (InvoicesListResponse.InvoicesList != null && InvoicesListResponse.InvoicesList.Count > 0)
                {
                    Result.InvoicesList = new List<DataContract.PostPaidBillManagment.InvoiceDetails>();
                    foreach (Core.CRMIntegration.InvoiceDetails invoice in InvoicesListResponse.InvoicesList)
                    {
                        DataContract.PostPaidBillManagment.InvoiceDetails SCinvoice = new DataContract.PostPaidBillManagment.InvoiceDetails();
                        DateTime? billDate = null;
                        if (invoice.BillDate != null)
                            billDate = ParseInvoiceBillDate(invoice.BillDate);



                        DateTime? billDueDate = null;
                        if (invoice.BillDueDate != null)
                            billDueDate = ParseInvoiceBillDate(invoice.BillDueDate);

                        SCinvoice.InvoiceNo = invoice.InvoiceNo;
                        SCinvoice.Month = Month(invoice.Month); //invoice.Month;
                        SCinvoice.BillDate = billDate.ToWSCFormat();
                        SCinvoice.BillDueDate = billDueDate.ToWSCFormat();
                        SCinvoice.BillAmount = invoice.BillAmount;
                        SCinvoice.Status = invoice.Status;
                        Result.InvoicesList.Add(SCinvoice);

                    }


                    if (getSubscriptionDataResponse != null && getSubscriptionDataResponse.BilledDues != 0)
                        Result.DueAmount = getSubscriptionDataResponse.BilledDues;

                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoInvoicesfoundforInsertedPhoneNumber].Result;
                    return Result;
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return Result;
            }

        }




        public string Month(string Mothvalue)
        {
            string input = Mothvalue;
            int year = 2024;

            // Parse the input string to get the month
            DateTime parsedDate = DateTime.ParseExact(input.Trim(), "MMMM", CultureInfo.InvariantCulture);

            // Create a DateTime object for the first day of the parsed month in the target year
            DateTime dateTime = new DateTime(year, parsedDate.Month, 1);

            // Define the time of day (21:00:00)
            TimeSpan timeOfDay = new TimeSpan(21, 0, 0);

            // Combine the date and time to create a DateTimeOffset object in UTC
            DateTimeOffset dateTimeOffset = new DateTimeOffset(dateTime.Add(timeOfDay), TimeSpan.Zero);

            // Format the DateTimeOffset object to the desired format
            string formattedDate = dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:ssZ");

            return formattedDate;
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
        public bool AutomaticBillFromCard(string msisdn, decimal amount, out int responseCode)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            string ChannelID = "Web";
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            if (!msisdn.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + msisdn;
            }
            string emailAddresss = string.Empty;

            bool operationStatus = false;
            responseCode = 6;
            using (var db = new WSCEntities())
            {

                var Booked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == msisdn && x.ReservationStatus == 3 && x.BookingStatus == 1);


                if (Booked_Numbers != null)
                {
                    Registration user = db.Registration.FirstOrDefault(x => x.ID == Booked_Numbers.RegId && x.IsActive);
                    List<UserCreditCard> ListOfUserCreditCard = db.UserCreditCard.Where(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive && ccr.SupportRecurringPayment == true).ToList();
                    if (ListOfUserCreditCard.Count > 0 && ListOfUserCreditCard != null)
                    {
                        UserCreditCard userCreditCard = ListOfUserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive);
                        if (userCreditCard != null)
                        {
                            emailAddresss = user.Email;
                            Threshold itemThreshold = db.Threshold.FirstOrDefault(x => x.RegId == Booked_Numbers.RegId && x.BookedNumberID == Booked_Numbers.ID && x.IsActive == 1);
                            if (itemThreshold != null)
                            {
                                if (itemThreshold.CardId != null && itemThreshold.CardId != 0)
                                {
                                    UserCreditCard ThresholdCard = ListOfUserCreditCard.FirstOrDefault(ccr => ccr.RegID == Booked_Numbers.RegId && ccr.IsActive && ccr.CreditID == itemThreshold.CardId);
                                    if (ThresholdCard != null)
                                    {
                                        userCreditCard = ThresholdCard;
                                    }
                                }
                                int AllowedRecurringPayment = userCreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(userCreditCard.CreditID) : 2;
                                if (AllowedRecurringPayment != 0)
                                {
                                    HttpClientContext.Add("uniqueDeviceId", emailAddresss);
                                    HttpClientContext.Add("ResponseCode", "CreditCardNotSupportRecurringPayment");
                                    itemThreshold.IsActive = 0;
                                    db.SaveChanges();
                                    responseCode = -16;
                                    return false;
                                }
                                itemThreshold.Status = (int)RechargServiceStatus.Waitingpaymentconfirmation;
                                if (amount != 0)
                                {

                                    if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                                    {
                                        responseCode = -15;
                                        HttpClientContext.Add("uniqueDeviceId", emailAddresss);
                                        HttpClientContext.Add("ResponseCode", "-7100");
                                        return false;
                                    }
                                    List<PaymentItem> lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = Convert.ToDecimal(amount), CallbackData = "", ServiceType = Core.wsPaymentGateWay.eServiceTypes.subscribBilling } };
                                    PaymentRequest paymentRequest = new PaymentRequest();
                                    paymentRequest.Items = lstpayment.ToArray();
                                    paymentRequest.EmailAddresss = user.Email;
                                    paymentRequest.UserIp = "10.0.0.0";
                                    paymentRequest.UID = user.AccountNumber;
                                    paymentRequest.Channel = ChannelID;
                                    paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                                    var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                    else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.subscribBilling.ToString();
                                    paymentRequest.CardId = userCreditCard.CreditID;
                                    paymentRequest.PaymentTransActionId = -1;
                                    paymentRequest.IsOnlinePayment = false;

                                    PaymentClientResponse paymentresponse = paymentgateway.Pay(paymentRequest, msisdn);
                                    if (paymentresponse.Status == "-11")
                                    {
                                        responseCode = -11;
                                        return false;
                                    }
                                    if (Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        responseCode = -12;
                                        HttpClientContext.Add("ResponseCode", "-12");//INSUFFICIENTFUNDS
                                        return false;
                                    }
                                    else if (Convert.ToInt32(paymentresponse.Status) == 13)
                                    {
                                        responseCode = -7;
                                        HttpClientContext.Add("ResponseCode", "-7");//Spendlimitreached
                                        return false;
                                    }
                                    ThresholdTransaction thresholdTransaction = AddNewThresholdTransaction(itemThreshold.Id, paymentresponse.PaymentTransactionsId, db);
                                    var obj = new ServicePayment
                                    {
                                        ServiceId = (int)Core.wsPaymentGateWay.eServiceTypes.subscribBilling,
                                        IsServiceDelivered = false,
                                        MSISDN = msisdn,
                                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                        Amount = amount,
                                        ChannelId = ChannelID,
                                        CreationDate = DateTime.Now,
                                        RegId = Booked_Numbers.RegId
                                    };
                                    db.ServicePayment.Add(obj);
                                    db.SaveChanges();

                                    if (paymentresponse.Status.Equals("9", StringComparison.OrdinalIgnoreCase))
                                    {
                                        var paymentsManagement = new PaymentsManagement();
                                        if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(paymentresponse.PaymentTransactionsId, db))
                                        {
                                            paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                                            DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                            string comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                            var paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = msisdn, Amount = Convert.ToDecimal(amount), ContactNo = null, Notes = null, PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
                                            if (paymentAPIResponse.ErrorCode == "0")
                                            {
                                                obj.IsServiceDelivered = true;
                                                itemThreshold.Status = (int)RechargServiceStatus.Confirmcharged;
                                                thresholdTransaction.StatusId = (int)RechargServiceStatus.Confirmcharged;
                                                db.SaveChanges();
                                                responseCode = 0;
                                                operationStatus = true;

                                            }
                                            else
                                            {
                                                obj.IsServiceDelivered = false;
                                                thresholdTransaction.StatusId = (int)RechargServiceStatus.PaidNotCharged;
                                                itemThreshold.Status = (int)RechargServiceStatus.PaidNotCharged;
                                                db.SaveChanges();
                                                responseCode = -6;
                                            }
                                        }
                                        else if (paymentresponse.Status.Equals("0", StringComparison.OrdinalIgnoreCase))
                                        {
                                            obj.IsServiceDelivered = false;
                                            itemThreshold.Status = (int)RechargServiceStatus.Failed;
                                            thresholdTransaction.StatusId = (int)RechargServiceStatus.Failed;
                                            db.SaveChanges();
                                            responseCode = -7;
                                        }
                                        db.SaveChanges();
                                    }
                                }
                                else
                                {
                                    operationStatus = true;
                                    responseCode = 0;
                                }
                            }


                            else
                            {
                                responseCode = -2;

                            }
                        }
                        else
                        {
                            responseCode = -3;
                        }
                    }
                    else
                    {
                        responseCode = -3;
                    }
                }
                else
                {
                    responseCode = -5;
                    HttpClientContext.Add("ResponseCode", "-5");//number not found

                }
            }
            HttpClientContext.Add("uniqueDeviceId", emailAddresss);//to NotificationEngine
            return operationStatus;
        }
        private ThresholdTransaction AddNewThresholdTransaction(int thresholdId, int transId, WSCEntities db)
        {
            var thresholdTransaction = new ThresholdTransaction()
            {
                ThresholdId = thresholdId,
                PaymentTransactionId = transId,
                CreationDate = DateTime.Now,
                StatusId = (int)RechargServiceStatus.Initial,
                CheckPaymentDate = DateTime.Now,
            };
            db.ThresholdTransaction.Add(thresholdTransaction);
            db.SaveChanges();
            var returnData = db.ThresholdTransaction.FirstOrDefault(x => x.Id == thresholdTransaction.Id);
            return returnData;

        }






    }


}
