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
using System.Web;
using booleanResult = LP.WSC.Micro.DataContract.PostPaidBillManagment.booleanResult;
using Services = LP.WSC.Micro.DataContract.PostPaidBillManagment.Services;

namespace LP.WSC.Micro.PostPaidBillManagment.API
{
    public class PostPaidBillManagmentOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
        private string DefaultSpendLimit = System.Configuration.ConfigurationManager.AppSettings["DefaultSpendLimit"];

        private int ActivationCompletionTime = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ActivationCompletionTime"));

        private bool ActivationCompletion = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ActivationCompletion"));
        private bool SREWrapperFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("SREWrapperFlag"));
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        public ListofPendingInvoiceDetailsResponse PendingInvoiceDetails(string InvoiceNo)
        {
            GetPendingInvoiceDetailsResponse PendingInvoiceDetailsResponse = new GetPendingInvoiceDetailsResponse();
            ListofPendingInvoiceDetailsResponse Result = new ListofPendingInvoiceDetailsResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            List<string> InvoicesNo = InvoiceNo.ToStringList();

            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(InvoiceNo))
                {
                    Result.PendingInvoiceDetails = new List<PendingInvoiceDetails>();
                    foreach (string _InvoicesNo in InvoicesNo)
                    {
                        PendingInvoiceDetailsResponse = CRMWrapper.GetPendingInvoiceDetails(new GetPendingInvoiceDetailsRequest() { InvoiceNo = _InvoicesNo });
                        PendingInvoiceDetails InvoiceDetails = new PendingInvoiceDetails();
                        if (PendingInvoiceDetailsResponse != null)
                        {

                            string dateFormat = "dd/MM/yyyy";
                            DateTime? dueDate = null;

                            if (PendingInvoiceDetailsResponse.DueDate != null)
                            {
                                string SDueDate = PendingInvoiceDetailsResponse.DueDate.ToString(dateFormat);
                                dueDate = DateTime.ParseExact(SDueDate, dateFormat, CultureInfo.InvariantCulture);
                            }


                            InvoiceDetails.InvoiceNo = PendingInvoiceDetailsResponse.InvoiceNo;
                            InvoiceDetails.DueDate = dueDate.ToWSCFormat();
                            InvoiceDetails.PricePlanName = PendingInvoiceDetailsResponse.PricePlanName;
                            InvoiceDetails.PricePlanCode = PendingInvoiceDetailsResponse.PricePlanCode;
                            InvoiceDetails.OutOfBundleUsage = PendingInvoiceDetailsResponse.OutOfBundleUsage;
                            InvoiceDetails.MonthlySubFees = PendingInvoiceDetailsResponse.MonthlySubFees;
                            InvoiceDetails.UsageBasedSubFees = PendingInvoiceDetailsResponse.UsageBasedSubFees;
                            InvoiceDetails.TaxAmount = PendingInvoiceDetailsResponse.TaxAmount;
                            InvoiceDetails.TotalInvoiceAmount = PendingInvoiceDetailsResponse.TotalInvoiceAmount;

                            Result.PendingInvoiceDetails.Add(InvoiceDetails);

                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.NoInvoicesfoundforInsertedPhoneNumber].Result;
                            return Result;
                        }
                    }

                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }

                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidInvoiceNo].Result;
                    return Result;
                }
            }

            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


        public SCDownloadBillInvoiceResponse DownloadBillInvoice(string InvoiceNo)
        {
            DownloadBillInvoiceResponse DownloadBillInvoiceResponse = new DownloadBillInvoiceResponse();
            SCDownloadBillInvoiceResponse Result = new SCDownloadBillInvoiceResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(InvoiceNo))
                {

                    DownloadBillInvoiceResponse = CRMWrapper.DownloadBillInvoice(new DownloadBillInvoiceRequest() { InvoiceNo = InvoiceNo });

                    if (DownloadBillInvoiceResponse != null)
                    {
                        Result.FileByteArray = DownloadBillInvoiceResponse.FileByteArray;

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;

                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidInvoiceNo].Result;
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidInvoiceNo].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


        public InvoicesListResponse InvoicesList(string MSISDN, int NumberOfRecords)
        {

            GetInvoicesListResponse InvoicesListResponse = new GetInvoicesListResponse();
            InvoicesListResponse Result = new InvoicesListResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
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

            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    DataContract.PostPaidBillManagment.InvoiceDetails SCinvoice = new DataContract.PostPaidBillManagment.InvoiceDetails();
                    Result.InvoicesList = new List<DataContract.PostPaidBillManagment.InvoiceDetails>();
                    InvoicesListResponse.InvoicesList = new List<Core.CRMIntegration.InvoiceDetails>();
                    InvoicesListResponse = CRMWrapper.GetInvoicesList(new GetInvoicesListRequest() { MSISDN = MSISDN, Language = lang == "AR" ? Language.AR : Language.EN, NumberOfRecords = (short)NumberOfRecords });

                    if (InvoicesListResponse.InvoicesList != null && InvoicesListResponse.InvoicesList.Count > 0)
                    {
                        Result.InvoicesList = new List<DataContract.PostPaidBillManagment.InvoiceDetails>();
                        foreach (Core.CRMIntegration.InvoiceDetails invoice in InvoicesListResponse.InvoicesList)
                        {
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
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


        public LastInvoiceUsageResponse LastInvoiceUsage(string MSISDN)
        {

            GetLastInvoiceUsageResponse LastInvoiceUsage = new GetLastInvoiceUsageResponse();
            LastInvoiceUsageResponse Result = new LastInvoiceUsageResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);


            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    LastInvoiceUsage = CRMWrapper.GetLastInvoiceUsage(new GetLastInvoiceUsageRequest() { PhoneNo = MSISDN });

                    if (LastInvoiceUsage != null)
                    {
                        Result.SavedAmount = LastInvoiceUsage.SavedAmount;
                        Result.OutOfBundleUsage = LastInvoiceUsage.OutOfBundleUsage;
                        Result.TotalDueAmount = LastInvoiceUsage.TotalDueAmount;
                        Result.DueAmount = LastInvoiceUsage.DueAmount;
                        Result.Package = LastInvoiceUsage.Package;
                        Result.Date = LastInvoiceUsage.Date;
                        Result.DueDate = LastInvoiceUsage.DueDate;
                        Result.TaxAmount = LastInvoiceUsage.TaxAmount;
                        Result.SelectedTier = LastInvoiceUsage.SelectedTier;
                        Result.InvoiceNo = LastInvoiceUsage.InvoiceNo;
                        Result.TierDetails = LastInvoiceUsage.TierDetails == null ? null : new DataContract.PostPaidBillManagment.TierDetails()
                        {
                            Data = LastInvoiceUsage.TierDetails.Data,
                            OnnetMinutes = LastInvoiceUsage.TierDetails.OnnetMinutes,
                            OffnetMinutes = LastInvoiceUsage.TierDetails.OffnetMinutes,
                            OffnetSMS = LastInvoiceUsage.TierDetails.OffnetSMS,
                            OnnetSMS = LastInvoiceUsage.TierDetails.OnnetSMS,

                        };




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
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public booleanResult OfflineBillPayment(string MSISDN, decimal amount, int PaymentMethodId)
        {
            bool result = false;
            string ChannelID = "Web";
            string comment = null;
            booleanResult Result = new booleanResult();
            string userIp = "10.10.10.10";
            PaymentAPIResponse paymentAPIResponse = new PaymentAPIResponse();
            if (HttpContext.Current != null)
            {
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            SubscribtionData subscribtionDetails;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }

            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            string emailAddresss = ClientContext.Instance["Email"];


            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    // var threshold = db.Threshold.FirstOrDefault(x => x.IsActive == 1 && x.RegId == regId && x.TypeID == 1);
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }

                    if (amount >= 0.1m)
                    {

                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);

                            Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Result;
                        }

                        decimal AmountWithVat = amount + (amount * VATAmount);

                        PaymentClientResponse paymentresponse;
                        var paymentgateway = new PaymentGateWayAPIs();

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == RegID && p.IsActive && p.CreditID == PaymentMethodId /*&& p.PaymentType == 1*/);

                        if (userCreditCard == null)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                            return Result;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                            return Result;
                        }

                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);


                        if (regId == RegIdForMSISDN.RegId)
                        {
                            //--------------------------------------------------------------------------
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }

                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            //-------------------------------------------------------------------------
                            //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return Result;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)Services.PayPostPaidBill,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegID,

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OfflineBillPayment", "8");
                            try
                            {

                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9 || Convert.ToInt32(paymentresponse.Status) == 14 || paymentresponse.Status == "CAPTURED")
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;

                                    paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = MSISDN, Amount = AmountWithVat, Notes = "", ContactNo = null, PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString(), });

                                    if (paymentAPIResponse.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {
                                            //NotificationEngine notification = new NotificationEngine();
                                            //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "BillPayment", Value = "ONE-OFF" });
                                            //HttpClientContext.Add("OfflineBillPayment", param);
                                            //HttpClientContext.Add("ResponseCode", "8");

                                            //result = true;
                                            db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                            userCreditCard.IsDefultforRecurringPayment = true;
                                            db.SaveChanges();
                                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Result;

                                        }
                                        else
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return Result;
                                        }
                                    }
                                    else
                                    {
                                        HttpClientContext.Add("ResponseCode", "TechnicalError");
                                        Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                        return Result;

                                    }

                                }


                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");

                                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                    return Result;

                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                        }

                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }
                            //--------------------------------------------------------------------------
                            PaymentRequest paymentRequest = new PaymentRequest();
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString() + "_Family_Numbe_" + MSISDN;
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = CRMAccountNumber;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            //paymentresponse = paymentgateway.PaymentOffline(userCreditCard.CreditID, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                            {
                                HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return Result;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return Result;
                            }

                            var obj = new ServicePayment
                            {
                                ServiceId = (int)Services.PayPostPaidBill,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegIdForMSISDN.RegId,

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OfflineBillPaymentForSubAccount", "8");
                            try
                            {

                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9)
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = MSISDN, Amount = AmountWithVat, Notes = "", ContactNo = null, PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString() });
                                    if (paymentAPIResponse.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {


                                            result = true;
                                            //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            //NotificationEngine notification = new NotificationEngine();

                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber != null ? bookednumber.TagName : Booked_NumbersForAccessNumber != null ? Booked_NumbersForAccessNumber.TagName : "" });
                                            //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "BillPayment", Value = "ONE-OFF" });
                                            //HttpClientContext.Add("OfflineBillPaymenttForSubAccount", "8");


                                            //HttpClientContext.Add("OfflineBillPayment", param);
                                            //HttpClientContext.Add("ResponseCode", "8");

                                            //notification.CallNotification("AccountBalance/Recharge", bookednumber.Email, new Core.Utilites.PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();
                                            db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                            userCreditCard.IsDefultforRecurringPayment = true;
                                            db.SaveChanges();
                                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Result;
                                        }
                                        else
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return Result;
                                        }
                                    }
                                    else
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                        return Result;
                                    }

                                }


                                else
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                                    return Result;
                                }

                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "TechnicalError");
                                LPLogger.Error(ex.Message);
                                Result.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Result;
                        }
                    }
                    else
                    {

                        Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            return Result;
        }

        public bool UpdateserviceAndConfirmDelivery(int paymentTransactionId, WSCEntities db, int paymentOnlineStatus)
        {
            bool result = false;
            var paymentTransaction = db.ServicePayment.FirstOrDefault(pt => pt.PaymentTransactionId == paymentTransactionId);
            if (paymentTransaction != null)
            {
                paymentTransaction.IsServiceDelivered = true;
                paymentTransaction.Status = paymentOnlineStatus;
                paymentTransaction.UpdateStatusDate = DateTime.Now;
                paymentTransaction.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                paymentTransaction.IsConfirmed = true;
                result = true;
            }
            else
            {
                result = false;
            }
            db.SaveChanges();
            return result;
        }

        public PaymentOneTimeResults OnlineBillPayment(string MSISDN, decimal Amount, string CustomerName, bool skipPendingPaymentCheck, bool SaveCard = false, string Alias = "", string CVV = "")
        {
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();

            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }

            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                    if (!string.IsNullOrEmpty(CVV))
                    {
                        CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    }
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (Booked_NumbersForAccessNumber == null)
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return paymentonetimeresults;
                    }
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return paymentonetimeresults;
                    }
                    if (Amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return paymentonetimeresults;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return paymentonetimeresults;
                        }


                        decimal AmountWithVat = Amount + (Amount * VATAmount);
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }

                            // New Implementation //

                            if (SaveCard)
                            {
                                RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;

                                //paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);

                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }

                            else
                            {
                                PaymentRequest paymentRequest = new PaymentRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp,  Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }
                            //--------------------------------------------------------------------------

                            //------------------------------------------------------------------------

                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), bookednumber.Registration.AccountNumber);
                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 13)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return paymentonetimeresults;
                            }

                            int serviceId = (int)Services.PayPostPaidBill;
                            if (SaveCard)
                            {
                                serviceId = (int)Core.Utilites.Services.VerifyCCWithPayment;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = serviceId,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);
                            db.SaveChanges();
                            try
                            {

                                db.SaveChanges();

                                if (Convert.ToInt32(paymentresponse.Status) == 20)
                                {
                                    paymentonetimeresults = new PaymentOneTimeResults
                                    {
                                        HTML_ANSWER = paymentresponse.HtmlAnswer,
                                        OrderID = paymentresponse.OrderId,
                                        Status = "2"
                                    };
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                    db.SaveChanges();


                                    return paymentonetimeresults;
                                }
                                else
                                {

                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                    db.SaveChanges();
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {
                                LPLogger.Error(ex.Message);
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return paymentonetimeresults;
                            }
                        }
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }



                            if (SaveCard)
                            {
                                RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = UserRegistration.AccountNumber;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                //paymentRequest.CVV = "";

                                paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);


                            }
                            else
                            {


                                PaymentRequest paymentRequest = new PaymentRequest();
                                paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.COM = "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString();
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = CRMAccountNumber;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.CVV = CVV;



                                paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            }
                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);

                            if (Convert.ToInt32(paymentresponse.Status) == -100)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 13)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                return paymentonetimeresults;
                            }
                            else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                            {
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                return paymentonetimeresults;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.PayPostPaidBill,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);
                            db.SaveChanges();
                            try
                            {


                                if (Convert.ToInt32(paymentresponse.Status) == 20)
                                {
                                    paymentonetimeresults = new PaymentOneTimeResults
                                    {
                                        HTML_ANSWER = paymentresponse.HtmlAnswer,
                                        OrderID = paymentresponse.OrderId,
                                        Status = "2"
                                    };
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.WaitingPINVerification;
                                    db.SaveChanges();

                                    return paymentonetimeresults;
                                }
                                else
                                {

                                    servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentError;
                                    db.SaveChanges();
                                    paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                                    return paymentonetimeresults;
                                }
                            }
                            catch (Exception ex)
                            {
                                LPLogger.Error(ex.Message);
                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return paymentonetimeresults;
                            }
                        }

                    }
                    else
                    {
                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return paymentonetimeresults;
                    }
                }
            }
            else
            {
                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                return paymentonetimeresults;
            }
            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return paymentonetimeresults;
        }

        public booleanResult ConfirmOnlinBillPayment(string orderId, string status)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            booleanResult Result = new booleanResult();
            int responseCode = 0;

            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {

                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment)
                        {

                            ConfirmRegisterCCWVerifyPaymentCallBackPayFort(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);
                        }
                        ConfirmBillPayment(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);
                        if (responseCode == 0)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                            return Result;
                        }

                    }
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {

                    if (result?.Acquirer_Response_Code != "00")
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                        responseCode = -10;
                    }
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                        responseCode = -8;
                    }
                    else
                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                    return Result;
                }

            }
            return Result;

        }


        public bool ConfirmBillPayment(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            PaymentAPIResponse paymentAPIResponse = new PaymentAPIResponse();
            bool result = false;
            responseCode = 1;
            string comment = string.Empty;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {


                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    //OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                    PostEventData postEventData = new PostEventData();



                    if (status == ePaymentStatus.COMPLETED)
                    {
                        if (servicepayment != null)
                        {
                            if (!servicepayment.IsServiceDelivered /*|| servicepayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge*/)
                            {
                                var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
                                Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
                                //paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
                                if (!string.IsNullOrWhiteSpace(payment.CardALIAS))
                                {
                                    if (payment.CardALIAS != "DEBITCARD")
                                    {
                                        var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                        if (cardInfo.CARDNO != null)
                                        {
                                            if (!string.IsNullOrEmpty(cardInfo.ExpiryDate))
                                            {
                                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
                                            }
                                            else
                                            {
                                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";;" + servicepayment.PAYID;
                                            }

                                        }
                                        else
                                        {
                                            comment = "ApplePay;" + servicepayment.PAYID;
                                        }
                                    }
                                    else
                                    {
                                        comment = "DEBITCARD;" + servicepayment.PAYID;
                                    }
                                }
                                else
                                {
                                    comment = "ApplePay;" + servicepayment.PAYID;
                                }

                                paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = servicepayment.MSISDN, Amount = Convert.ToDecimal(servicepayment.Amount), ContactNo = null, Notes = null, PaymentMethod = 3, ReceiptNumber = paymentTransactionId.ToString() });
                                if (paymentAPIResponse.ErrorCode == "0")
                                {
                                    servicepayment.UpdateStatusDate = DateTime.Now;
                                    servicepayment.Status = (int)status;
                                    servicepayment.IsConfirmed = true;
                                    servicepayment.IsServiceDelivered = true;
                                    db.SaveChanges();

                                }
                                else
                                {
                                    servicepayment.UpdateStatusDate = DateTime.Now;
                                    servicepayment.Status = (int)status;
                                    servicepayment.IsConfirmed = true;
                                    servicepayment.IsServiceDelivered = false;
                                    db.SaveChanges();
                                }

                            }
                            else
                            {
                                responseCode = 0;
                                return true;
                            }
                        }
                        else
                        {
                            responseCode = -2;
                            return false;
                        }
                    }
                    else if (status == ePaymentStatus.DECLINED)
                    {


                        responseCode = 5;
                        return true;
                    }
                    else
                    {
                        responseCode = 5;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmBillPaymnet-ConfirmBillPaymnet", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }

        public booleanResult OnlineBillPaymentApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal amount, string MSISDN)
        {
            bool paymentonetimeresults = false;
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            int responseCode = 0;
            PaymentAPIResponse paymentAPIResponse = new PaymentAPIResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            booleanResult Result = new booleanResult();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            PaymentClientResponse paymentresponse = new PaymentClientResponse();
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                userIp = HttpContext.Current.Items["UserIP"].ToString();
            }
            if (!string.IsNullOrEmpty(emailAddresss))
            {
                using (var db = new WSCEntities())
                {
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);

                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    var Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                    if (bookednumber == null && IfHaveAccess == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                        return Result;
                    }
                    if (amount > 0)
                    {
                        int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NumberDetails == 0)
                        {
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked)
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                                return Result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                            Result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                            return Result;
                        }




                        decimal AmountWithVat = amount;

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = MSISDN } };
                        int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                        var RegIdForMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        var RegIdHaveAcsses = db.Access.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == RegIdForMSISDN.ID && x.AccessTypeID == 1);

                        if (regId == RegIdForMSISDN.RegId)
                        {
                            string BenefitedUID = UserRegistration.AccountNumber;
                            if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                            {
                                BenefitedUID = bookednumber.CRMAccountID;
                            }

                            string MainUaid = UserRegistration.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = bookednumber.CRMAccountID;
                            }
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
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Services.PayPostPaidBill.ToString();
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;


                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                    return Result;
                                }
                                else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                                {
                                    HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                    Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                    return Result;
                                }
                                else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                {
                                    HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                    Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                    return Result;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.PayPostPaidBill,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };
                            db.ServicePayment.Add(servicepayment);

                            db.SaveChanges();

                            if (ConfirmBillPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, out responseCode))
                            {
                                paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = MSISDN, Amount = AmountWithVat, Notes = "", ContactNo = null, PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString(), });
                                if (paymentAPIResponse.ErrorCode != "0")//  "0" Success reponce from nobil
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                    return Result;
                                }
                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;
                                        db.SaveChanges();
                                    }

                                }
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                return Result;
                            }
                        }
                        else if (regId != RegIdForMSISDN.RegId && RegIdHaveAcsses != null)
                        {
                            var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            string CRMAccountNumber;
                            if (bookednumber == null)
                            {
                                CRMAccountNumber = Booked_NumbersForAccessNumber.CRMAccountID;
                            }
                            else
                            {
                                CRMAccountNumber = bookednumber.CRMAccountID;
                            }

                            //paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpaymentForSubAccont.ToArray(), CRMAccountNumber);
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
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber; // Father CrmAccount
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString() + "_Family_Numbe_" + MSISDN;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;

                            paymentRequest.Benefited_UID = CRMAccountNumber; // Sub Account CrmAccount 
                            paymentRequest.IsOnlinePayment = false;

                            paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);
                            try
                            {

                                if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                    return Result;
                                }
                                else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.InsufficientFunds)
                                {
                                    HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                                    Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                                    return Result;
                                }
                                else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                                {
                                    HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                                    Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                                    return Result;
                                }
                            }
                            catch (Exception ex)
                            {

                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.PayPostPaidBill,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = regId,
                                PAYID = paymentresponse.PAYID,
                                OrderID = paymentresponse.OrderId,
                                PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                            };

                            db.ServicePayment.Add(servicepayment);

                            db.SaveChanges();
                            //return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
                            if (ConfirmBillPayment(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, out responseCode))
                            {
                                paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = MSISDN, Amount = AmountWithVat, Notes = "", ContactNo = null, PaymentMethod = 3, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString(), });
                                if (paymentAPIResponse.ErrorCode != "0")//  "0" Success reponce from nobil
                                {
                                    HttpClientContext.Add("ResponseCode", "TechnicalError");
                                    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                    return Result;
                                }
                                RestClient PaymentMethodsClient = new RestClient(ConfigurationManager.AppSettings["SCAPICreditCardURL"]);
                                RestRequest PaymentMethodsRequest = new RestRequest(ConfigurationManager.AppSettings["UserPaymentMethodsURL"], Method.GET);
                                PaymentMethodsRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                PaymentMethodsRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                PaymentMethodsRequest.AddHeader("Content-Type", "application/json");
                                PaymentMethodsRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                PaymentMethodsRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                                PaymentMethodsRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                PaymentMethodsRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                PaymentMethodsRequest.AddParameter("MSISDN", null, ParameterType.QueryString);
                                PaymentMethodsRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                                IRestResponse ConfirmationResponse = PaymentMethodsClient.Execute(PaymentMethodsRequest);
                                if (ConfirmationResponse.IsSuccessful)
                                {
                                    var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<PaymentMethodsResponse>(ConfirmationResponse.Content);
                                    var ApplePay = Results.PaymentMethods.FirstOrDefault(x => x.method == ePaymentTypes.ApplePay.ToString());

                                    if (ApplePay != null)
                                    {
                                        List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                                        UserPaymentMethod.ForEach(x => x.IsDefaultForTopUp = false);
                                        UserCreditCard ApplePayCard = UserPaymentMethod.FirstOrDefault(x => x.CreditID == ApplePay.Id);
                                        ApplePayCard.IsDefaultForTopUp = true;
                                        db.SaveChanges();
                                    }

                                }
                                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                return Result;
                            }

                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                return Result;
            }
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public FullOutstandingAmountResponse FullOutstandingAmount(string MSISDN)
        {

            GetFullOutstandingAmountResponse OFullOutstandingAmount = new GetFullOutstandingAmountResponse();
            FullOutstandingAmountResponse Result = new FullOutstandingAmountResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);


            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    OFullOutstandingAmount = CRMWrapper.FullOutstandingAmount(new GetFullOutstandingAmountRequest() { MSISDN = MSISDN });

                    if (OFullOutstandingAmount != null)
                    {
                        Result.FullOutstandingAmount = OFullOutstandingAmount.FullOutstandingAmount;
                        Result.OutOfBundleUsage = OFullOutstandingAmount.OutOfBundleUsage;
                        Result.BilledAmount = OFullOutstandingAmount.BilledAmount;
                        Result.UnbilledAmounts = OFullOutstandingAmount.UnbilledAmounts;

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
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


        public bool ConfirmRegisterCCWVerifyPaymentCallBackPayFort(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            bool result = false;
            responseCode = 8;
            bool IsSavedCardId = false;
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            PlanServices planservices = new PlanServices();

            using (WSCEntities db = new WSCEntities())
            {
                ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(p => p.PaymentTransactionId == paymentTransactionId);
                if (status == ePaymentStatus.COMPLETED)//&& paymentStatus == PaymentStatus.WaitingPINVerification)
                {
                    //if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(paymentTransactionId, db))
                    //{
                    try
                    {
                        using (var pay = new PaymentGateWayAPIs())
                        {
                            var payment = pay.GetPaymentTransactionById(paymentTransactionId);
                            var cardid = pay.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                            var ConfirmPaymentStatus = pay.ConfirmPaymentByOrderId(payment.OrderID);
                            var paymenttransaction = db.ServicePayment.OrderByDescending(p => p.ID).FirstOrDefault(x => x.PaymentTransactionId == payment.ID);
                            if (cardid.ID != 0)
                            {
                                var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == (int)paymenttransaction.RegId && x.IsActive && x.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                                Registration user = db.Registration.FirstOrDefault(p => p.ID == (int)paymenttransaction.RegId);
                                var bookednumber = user.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                                UserSelectedPlan userselectedplan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == servicePayment.RegId);
                                var paymentgateway = new PaymentGateWayAPIs();
                                decimal SpendLimit = Convert.ToDecimal(DefaultSpendLimit);
                                paymentgateway.UpdateCardLimit(cardid.ID, Convert.ToDecimal(SpendLimit), Core.wsPaymentGateWay.eSetLimitPeriod.MONTHLY);
                                if (oldCreditCard == null)
                                {
                                    db.ChangeSpendingLimitLog.Add(new ChangeSpendingLimitLog() { CardId = cardid.ID, DateTime = DateTime.Now, RegId = Convert.ToInt32(paymenttransaction.RegId), OldSpendLimit = 0, NewSpendLimit = Convert.ToDecimal(SpendLimit) });
                                    db.SaveChanges();
                                }
                                if (oldCreditCard != null)
                                {

                                    paymentgateway.ReplaceCreditCard(oldCreditCard.CreditID, cardid.ID);
                                    if (userselectedplan != null && servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment)
                                    {
                                        userselectedplan.ServicePaymentId = servicePayment.ID;
                                        if (bookednumber != null && bookednumber.ReservationStatus == (int)ReservationType.initial)
                                            bookednumber.ServicePaymentId = servicePayment.ID;
                                        db.SaveChanges();
                                    }
                                    responseCode = 10;
                                }
                                else
                                {
                                    //if (CheckIsUserHaveSocialPlan(paymenttransaction.RegId ?? 0))
                                    //{
                                    //    CancelPromoCode(paymenttransaction.RegId ?? 0);
                                    //}
                                    paymentsManagement.SaveCreditCard_Payfort_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");
                                    IsSavedCardId = true;
                                    CCRegistrationSacleCompletion(servicePayment, user.ChannelID.ToUpper());
                                    if (user.ChannelID.ToUpper() == "DST")
                                    {
                                        if (bookednumber.PromotionID != null)
                                            responseCode = 12;
                                        else
                                            responseCode = 11;
                                    }
                                }
                                if (IsSavedCardId == false)
                                {
                                    paymentsManagement.SaveCreditCard_Payfort_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");
                                }
                                LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                                LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = user.CustomerID, description = "Success.", customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                                if (user != null)
                                {
                                    user.IsSubscribed = true;
                                    Booked_Numbers bookednumbers = db.Booked_Numbers.FirstOrDefault(c => c.RegId == (int)paymenttransaction.RegId && c.ReservationStatus == 3 && c.BookingStatus == 1);
                                    if (bookednumbers != null)
                                    {
                                        var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == paymenttransaction.RegId && x.IsActive && x.PaymentType == 1);
                                        if (SREWrapperFlag)
                                        {
                                            Core.POPlanServices.POPlanServices POPlanServices = new Core.POPlanServices.POPlanServices();
                                            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                            POPlanServices.UpdateCustomerInfo(new Core.POPlanServices.SRECustomerInfo { CardId = usercredit.CreditID, MSISDN = bookednumbers.BookedNumber, Email = user.Email, ProductCode = Convert.ToInt32(user.ProductCode) }, out resultCode);
                                        }
                                        else
                                        {
                                            planservices.UpdateCustomerCreditCardId(bookednumbers.BookedNumber, usercredit.CreditID);
                                            planservices.ForceRetryActivateServices(bookednumbers.BookedNumber, usercredit.CreditID);
                                        }
                                    }
                                }

                                #region ---------Home screen Notification for CC Expire----------

                                //DateTime expiryDate = DateTime.Parse(cardid.ExpiryDate);
                                //List<HomeScreenNotification> homeScreenNotifications = db.HomeScreenNotification.ToList();
                                //CommonUtilites.HomeNotificationStatusId(user.ID, homeScreenNotifications.FirstOrDefault(x => x.ID == (int)eHomeNotification.CC_About_To_Expire).DependNotificationIDs, (int)eHomeNotification.CC_About_To_Expire);
                                //if (expiryDate >= DateTime.Now.Date)
                                //{
                                //    db.RegistrationHomeScreenNotification.Add(new RegistrationHomeScreenNotification
                                //    {
                                //        ActiveOn = expiryDate.AddMonths(-1),
                                //        IsDissmissed = false,
                                //        RegID = user.ID,
                                //        ValidUntil = expiryDate,
                                //        HSNID = (int)eHomeNotification.CC_About_To_Expire,
                                //    });
                                //}

                                //CommonUtilites.HomeNotificationStatusId(user.ID, homeScreenNotifications.FirstOrDefault(x => x.ID == (int)eHomeNotification.CC_About_To_Expire).DependNotificationIDs, (int)eHomeNotification.CC_Expired);
                                //db.RegistrationHomeScreenNotification.Add(new RegistrationHomeScreenNotification
                                //{
                                //    ActiveOn = expiryDate,
                                //    IsDissmissed = false,
                                //    RegID = user.ID,
                                //    ValidUntil = DateTime.MaxValue,
                                //    HSNID = (int)eHomeNotification.CC_Expired,
                                //});

                                #endregion ---------Home screen Notification for CC Expire----------
                                LP.WSC.Core.Logs.Logs.IntegrationError("Login", "ErrorMessage=" + (int)paymenttransaction.RegId + "" + "ResponseCode=" + cardid.ID, null);
                                db.SaveChanges();
                            }
                        }
                        paymentsManagement.UpdateserviceDelivery(paymentTransactionId, db);
                        result = true;
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmRegisterCCWVerifyPaymentCallBackPayFort", " regId: " + servicePayment.RegId, ex);
                        servicePayment.IsConfirmed = false;
                        servicePayment.IsServiceDelivered = false;
                        result = false;
                    }
                    //}
                    //else
                    //{
                    //    return true;
                    //}
                    db.SaveChanges();
                }
                else
                {
                    responseCode = 5;
                    result = true;
                }


            }
            return result;
        }

        private bool CCRegistrationSacleCompletion(ServicePayment servicePayment, string channelID)
        {
            try
            {
                CAS_ServicesIntegration cas_servicesintegration = new CAS_ServicesIntegration();
                using (WSCEntities db = new WSCEntities())
                {
                    UserSelectedPlan userselectedplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == servicePayment.RegId);
                    UserCreditCard usercreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == servicePayment.RegId);
                    if (usercreditcard != null)
                    {
                        if (userselectedplan != null && servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment)
                        {
                            userselectedplan.ServicePaymentId = servicePayment.ID;
                            db.SaveChanges();
                        }
                        Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicePayment.RegId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));

                        if (bookednumber != null)
                        {
                            if (bookednumber.ReservationStatus == (int)ReservationType.initial && ActivationCompletion)
                            {
                                // to handling issue from front end
                                CommonUtilites.commitReservation(bookednumber);
                            }
                            else if (bookednumber.ReservationStatus == (int)ReservationType.commit && bookednumber.BookingStatus == 1 && ActivationCompletion)
                            {
                                if (bookednumber.RedemptionTime.Value.AddDays(ActivationCompletionTime) < DateTime.Now || channelID != "DST")
                                {
                                    cas_servicesintegration.NotifyOfActivationCompletion(bookednumber.BookedNumber);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("CCRegistration-CCRegistrationSacleCompletion", " regId: " + servicePayment.RegId, ex);
            }
            return true;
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
    }


}
