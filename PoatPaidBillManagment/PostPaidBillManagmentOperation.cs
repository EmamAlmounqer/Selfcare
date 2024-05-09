using LP.Core.Utilities.Logging;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.PostPaidBillManagment;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Services = LP.WSC.Micro.DataContract.PostPaidBillManagment.Services;

namespace LP.WSC.Micro.PostPaidBillManagment.API
{
    public class PostPaidBillManagmentOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
        public PendingInvoiceDetailsResponse PendingInvoiceDetails(string InvoiceNo)
        {
            GetPendingInvoiceDetailsResponse PendingInvoiceDetailsResponse = new GetPendingInvoiceDetailsResponse();
            PendingInvoiceDetailsResponse Result = new PendingInvoiceDetailsResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                if (!string.IsNullOrEmpty(InvoiceNo))
                {

                    PendingInvoiceDetailsResponse = CRMWrapper.GetPendingInvoiceDetails(new GetPendingInvoiceDetailsRequest() { InvoiceNo = InvoiceNo });

                    if (PendingInvoiceDetailsResponse != null)
                    {
                        Result.InvoiceNo = PendingInvoiceDetailsResponse.InvoiceNo;
                        Result.DueDate = PendingInvoiceDetailsResponse.DueDate;
                        Result.PricePlanName = PendingInvoiceDetailsResponse.PricePlanName;
                        Result.PricePlanCode = PendingInvoiceDetailsResponse.PricePlanCode;
                        Result.OutOfBundleUsage = PendingInvoiceDetailsResponse.OutOfBundleUsage;
                        Result.MonthlySubFees = PendingInvoiceDetailsResponse.MonthlySubFees;
                        Result.UsageBasedSubFees = PendingInvoiceDetailsResponse.UsageBasedSubFees;
                        Result.TaxAmount = PendingInvoiceDetailsResponse.TaxAmount;
                        Result.TotalInvoiceAmount = PendingInvoiceDetailsResponse.TotalInvoiceAmount;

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

                    if (InvoicesListResponse != null && InvoicesListResponse.InvoicesList.Count > 0)
                    {
                        Result.InvoicesList = new List<DataContract.PostPaidBillManagment.InvoiceDetails>();
                        foreach (Core.CRMIntegration.InvoiceDetails invoice in InvoicesListResponse.InvoicesList)
                        {
                            SCinvoice.InvoiceNo = invoice.InvoiceNo;
                            SCinvoice.Month = invoice.Month;
                            SCinvoice.BillDate = invoice.BillDate;
                            SCinvoice.BillDueDate = invoice.BillDueDate;
                            SCinvoice.BillAmount = invoice.BillAmount;
                            SCinvoice.Status = invoice.Status;
                            Result.InvoicesList.Add(SCinvoice);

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
                        Result.TierDetails = new DataContract.PostPaidBillManagment.TierDetails()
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

        public booleanResult OfflineBillPayment(string MSISDN, decimal amount,  int PaymentMethodId)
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
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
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
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString() + "_ReceiptNumber_"+ ReceiptNumber;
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

                                    paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN=MSISDN, Amount= AmountWithVat, Notes = "", ContactNo=null ,PaymentMethod= cardInfo.CardType, ReceiptNumber=ReceiptNumber, });

                                    if (paymentAPIResponse.ErrorCode == "000")//  "0" Success reponce from nobil
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {
                                            NotificationEngine notification = new NotificationEngine();
                                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "BillPayment", Value = "ONE-OFF" });
                                            HttpClientContext.Add("OfflineBillPayment", param);
                                            HttpClientContext.Add("ResponseCode", "8");

                                            result = true;
                                            db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                            userCreditCard.IsDefultforRecurringPayment = true;
                                            db.SaveChanges();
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
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString()+ "_ReceiptNumber_"+ ReceiptNumber + "_Family_Numbe_" + MSISDN;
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
                                    paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = MSISDN, Amount = AmountWithVat, Notes = "", ContactNo = null, PaymentMethod = cardInfo.CardType, ReceiptNumber = ReceiptNumber, });
                                    if (paymentAPIResponse.ErrorCode == "000")//  "0" Success reponce from nobil
                                    {
                                        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                        {


                                            result = true;
                                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                            NotificationEngine notification = new NotificationEngine();

                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber != null ? bookednumber.TagName : Booked_NumbersForAccessNumber != null ? Booked_NumbersForAccessNumber.TagName : "" });
                                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "BillPayment", Value = "ONE-OFF" });
                                            HttpClientContext.Add("OfflineBillPaymenttForSubAccount", "8");


                                            HttpClientContext.Add("OfflineBillPayment", param);
                                            HttpClientContext.Add("ResponseCode", "8");

                                            //notification.CallNotification("AccountBalance/Recharge", bookednumber.Email, new Core.Utilites.PostEventData() { EventParam = param }, "Recharge").GetAwaiter().GetResult();
                                            db.UserCreditCard.Where(x => x.RegID == x.RegID && x.IsActive).ToList().ForEach(x => { x.IsDefultforRecurringPayment = false; });
                                            userCreditCard.IsDefultforRecurringPayment = true;
                                            db.SaveChanges();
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

        public PaymentOneTimeResults OnlineBillPayment(string MSISDN, decimal Amount, string CustomerName, bool skipPendingPaymentCheck, string ReceiptNumber, bool SaveCard = false, string Alias = "", string CVV = "")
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
                            if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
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
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = ReceiptNumber } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL, ExtraDetails = ReceiptNumber } };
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
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString() + "_ReceiptNumber_" + ReceiptNumber; 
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
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString() + "_ReceiptNumber_" + ReceiptNumber;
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
                                serviceId = (int)Core.Utilites.Services.PayPostPaidBill;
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
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString() + "_ReceiptNumber_" + ReceiptNumber; ;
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
                                paymentRequest.COM = "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.PAY_BILL.ToString() + "_ReceiptNumber_" + ReceiptNumber; ;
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

                                //if (Convert.ToInt32(paymentresponse.Status) == 9)
                                //{
                                //    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                                //    updateOOBUAResponse = CRMWrapper.UpdateOOBUA(new UpdateOOBUARequest() { PhoneNo = MSISDN, Amount = Amount });
                                //    if (updateOOBUAResponse.ErrorCode == "000")
                                //    {
                                //        if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                //        {


                                //            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                //            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                //            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = Amount.ToString() });
                                //            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = MSISDN });
                                //            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "FatherMSISDN", Value = FatherMSISDN.BookedNumber });
                                //            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = IfHaveAccess.TagName });
                                //            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "IncreaseCreditLimit" });
                                //            HttpClientContext.Add("OnlineIncreaseCreditLimit", param);
                                //            HttpClientContext.Add("ResponseCode", "FamilyIncreaseCreditLimit");
                                //            return paymentonetimeresults;
                                //        }
                                //    }
                                //    else
                                //    {
                                //        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                                //        return paymentonetimeresults;
                                //    }

                                //}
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

        public booleanResult ConfirmOnlinBillPayment(string orderId, string status, string ReceiptNumber)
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

                        ConfirmBillPayment(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, ReceiptNumber , out responseCode);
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


        public bool ConfirmBillPayment(int paymentTransactionId, string orderID, ePaymentStatus status,string ReceiptNumber, out int responseCode)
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

                                paymentAPIResponse = CRMWrapper.PaymentAPI(new PaymentAPIRequest() { MSISDN = servicepayment.MSISDN, Amount = Convert.ToDecimal(servicepayment.Amount), ContactNo=null , Notes=null , PaymentMethod= payment.CardBrand, ReceiptNumber = ReceiptNumber });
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
    }
}