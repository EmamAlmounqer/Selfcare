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
using LP.WSC.Micro.DataContract.CreditLimitManagment;
using LP.WSC.Micro.Family.DataContract.PaymentManagement;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using booleanResult = LP.WSC.Micro.DataContract.CreditLimitManagment.booleanResult;
using Services = LP.WSC.Micro.DataContract.CreditLimitManagment.Services;

namespace LP.WSC.Micro.CreditLimitManagment.API
{
    public class CreditLimitManagmentOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);

        private string DefaultSpendLimit = System.Configuration.ConfigurationManager.AppSettings["DefaultSpendLimit"];

        private int ActivationCompletionTime = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ActivationCompletionTime"));

        private bool ActivationCompletion = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ActivationCompletion"));
        private bool SREWrapperFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("SREWrapperFlag"));
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];


        public CreditLimitDetailsResult Details(string MSISDN)
        {
            GetContractCreditLimitDetailsResponse getContractCreditLimitDetailsResponse = new GetContractCreditLimitDetailsResponse();
            CreditLimitDetailsResult Result = new CreditLimitDetailsResult();
            string Email = string.Empty;

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    using (WSCEntities db = new WSCEntities())
                    {
                        Booked_Numbers userNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        if (userNumber != null)
                        {
                            getContractCreditLimitDetailsResponse = CRMWrapper.GetContractCreditLimitDetails(new GetContractCreditLimitDetailsRequest() { MSISDN = MSISDN });
                            if (getContractCreditLimitDetailsResponse != null)
                            {
                                Result.AdditionalNonPaidAmount = getContractCreditLimitDetailsResponse.AdditionalNonPaidAmount;
                                Result.AdditionalPaidAmount = getContractCreditLimitDetailsResponse.AdditionalPaidAmount;
                                Result.ConsumedCreditLimitAmount = getContractCreditLimitDetailsResponse.ConsumedCreditLimitAmount;
                                Result.DefaultCreditLimitAmount = getContractCreditLimitDetailsResponse.DefaultCreditLimitAmount;
                                Result.RemainingCreditLimit = getContractCreditLimitDetailsResponse.RemainingCreditLimit;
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

        public booleanResult OfflineCreditLimitRecharge(string MSISDN, decimal amount, int PaymentMethodId)
        {
            bool result = false;
            string ChannelID = "Web";
            string comment = null;
            booleanResult Result = new booleanResult();
            string userIp = "10.10.10.10";
            UpdateOOBUAResponse updateOOBUAResponse = new UpdateOOBUAResponse();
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
                    var threshold = db.Threshold.FirstOrDefault(x => x.IsActive == 1 && x.RegId == regId && x.TypeID == 1);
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

                        AuthorizeClientResponse paymentresponse;
                        var paymentgateway = new PaymentGateWayAPIs();

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT, ExtraDetails = MSISDN } };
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

                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = MainUaid;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Auth";
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);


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
                                ServiceId = (int)Services.IncreaseCreditLimit,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegID,

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("OffilneIncreaseCreditLimitfromCard", "8");
                            try
                            {

                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9 || Convert.ToInt32(paymentresponse.Status) == 14 || paymentresponse.Status == "CAPTURED")
                                {
                                    string authid = paymentresponse.PAYID;
                                    int AuthPaymentTransactionsId = paymentresponse.PaymentTransactionsId;
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;

                                    updateOOBUAResponse = CRMWrapper.UpdateOOBUA(new UpdateOOBUARequest() { PhoneNo = MSISDN, Amount = amount, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString(), PaymentMethod = 3 });

                                    if (updateOOBUAResponse.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Charge";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {
                                            if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                            {
                                                //NotificationEngine notification = new NotificationEngine();
                                                //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "IncreaseCreditLimit", Value = "ONE-OFF" });
                                                //HttpClientContext.Add("OffilnelneIncreaseCreditLimit", param);
                                                //HttpClientContext.Add("ResponseCode", "8");

                                                result = true;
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
                                        //-----------we need to add roll bake methode then call paymnet to roll bake the paymnet 
                                        else
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return Result;
                                        }


                                    }
                                    else
                                    {

                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = authid;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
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
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
                            paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = UserRegistration.AccountNumber;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.RECURRING;
                            var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                            if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                            else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Family_Numbe_" + MSISDN + "_Auth";
                            paymentRequest.CardId = userCreditCard.CreditID;
                            paymentRequest.PaymentTransActionId = -1;
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = CRMAccountNumber;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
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
                                ServiceId = (int)Services.IncreaseCreditLimit,
                                MSISDN = MSISDN,
                                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                                Amount = AmountWithVat,
                                ChannelId = ChannelID,
                                CreationDate = DateTime.Now,
                                RegId = RegIdForMSISDN.RegId,

                            };
                            db.ServicePayment.Add(obj);
                            db.SaveChanges();
                            HttpClientContext.Add("IncreaseCreditLimitForSubAccount", "8");
                            try
                            {

                                db.SaveChanges();
                                if (Convert.ToInt32(paymentresponse.Status) == 9)
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                    //var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                    DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                    comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                    updateOOBUAResponse = CRMWrapper.UpdateOOBUA(new UpdateOOBUARequest() { PhoneNo = MSISDN, Amount = amount, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString(), PaymentMethod = 3 });
                                    if (updateOOBUAResponse.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = paymentresponse.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Family_Numbe_" + MSISDN + "_Charge";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {
                                            if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                            {


                                                result = true;
                                                //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                                //NotificationEngine notification = new NotificationEngine();

                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = amount.ToString() });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber != null ? bookednumber.TagName : Booked_NumbersForAccessNumber != null ? Booked_NumbersForAccessNumber.TagName : "" });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "IncreaseCreditLimit", Value = "ONE-OFF" });
                                                //HttpClientContext.Add("IncreaseCreditLimitForSubAccount", "8");


                                                //HttpClientContext.Add("OffilneIncreaseCreditLimit", param);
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
                                        //-----------we need to add roll bake methode then call paymnet to roll bake the paymnet 
                                        else
                                        {
                                            Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return Result;
                                        }
                                    }
                                    else
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = paymentresponse.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Family_Numbe_" + MSISDN + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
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

        public PaymentOneTimeResults OnlineCreditLimitRecharge(string MSISDN, decimal Amount, string CustomerName, bool skipPendingPaymentCheck, bool SaveCard = false, string Alias = "", string CVV = "")
        {
            PaymentOneTimeResults paymentonetimeresults = new PaymentOneTimeResults();
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            SubscribtionData subscribtionDetails = null;
            AuthorizeClientResponse paymentresponse;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            UpdateOOBUAResponse updateOOBUAResponse = new UpdateOOBUAResponse();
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
                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT, ExtraDetails = MSISDN } };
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

                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Auth";
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.rememberCard = true;
                                //paymentRequest.CVV = "";





                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);

                                //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(Alias, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString(), lstpayment.ToArray(), MainUaid, ChannelID);
                            }

                            else
                            {
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = MainUaid;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Auth";
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = BenefitedUID;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.CVV = "";




                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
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

                            int serviceId = (int)Services.IncreaseCreditLimit;
                            if (SaveCard)
                            {
                                serviceId = (int)Core.Utilites.Services.VerifyCCWithRecharge;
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


                                //if (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                                //{

                                //    // call Confirm Payment 

                                //    IRestResponse Response = null;
                                //    RestClient ConfirmClient = new RestClient(ConfigurationManager.AppSettings["SCAPIBasePaymentManagementURL"]);
                                //    RestRequest ConfirmRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmOnlinePaymentTransactionApiURL"], Method.POST);

                                //    ConfirmRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                //    ConfirmRequest.AddHeader("Channelid", ChannelID);
                                //    ConfirmRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                //    ConfirmRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                //    ConfirmRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                //    ConfirmRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                //    ConfirmRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                //    ConfirmRequest.AddParameter("orderId", paymentresponse.OrderId, ParameterType.QueryString);
                                //    ConfirmRequest.AddParameter("status", paymentresponse.Status, ParameterType.QueryString);



                                //    Response = ConfirmClient.Execute(ConfirmRequest);
                                //    var ConfirmResponse = JsonConvert.DeserializeObject<ConfirmOnlinePaymentTransactionResult>(Response.Content);

                                //    if (ConfirmResponse.Response.Code == 0)
                                //    {
                                //        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                //        //Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                                //        return paymentonetimeresults;
                                //    }
                                //    else
                                //    {

                                //        paymentonetimeresults.Response.Code = ConfirmResponse.Response.Code;
                                //        paymentonetimeresults.Response.ErrorMessage = ConfirmResponse.Response.ErrorMessage;
                                //        paymentonetimeresults.Response.IsSuccess = false;
                                //        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                //        return paymentonetimeresults;
                                //    }
                                // }
                                if (Convert.ToInt32(paymentresponse.Status) == 9)
                                {
                                    paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);

                                    updateOOBUAResponse = CRMWrapper.UpdateOOBUA(new UpdateOOBUARequest() { PhoneNo = MSISDN, Amount = Amount });

                                    if (updateOOBUAResponse.ErrorCode == "0")//  "0" Success reponce from nobil
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = paymentresponse.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Charge";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = true;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);

                                        if (UpdateAuthorizeResponse.response.IsSuccess)
                                        {
                                            if (UpdateserviceAndConfirmDelivery(paymentresponse.PaymentTransactionsId, db, (int)ServiceStatus.Success))
                                            {

                                                //paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                                //List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = Amount.ToString() });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = bookednumber.TagName });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TopUpType", Value = "IncreaseCreditLimit" });
                                                //param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "AutoTopUp_Bonus", Value = "IncreaseCreditLimit" });
                                                //HttpClientContext.Add("OnlineTopUP", param);
                                                //HttpClientContext.Add("ResponseCode", "IncreaseCreditLimit");

                                                return paymentonetimeresults;
                                            }
                                            else
                                            {
                                                paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                                return paymentonetimeresults;
                                            }
                                        }
                                        //-----------we need to add roll bake methode then call paymnet to roll bake the paymnet 
                                        else
                                        {
                                            paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                                            return paymentonetimeresults;
                                        }

                                    }
                                    else
                                    {
                                        UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                        UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                        UpdateAuthorizeRequest.AuthID = paymentresponse.PAYID;
                                        UpdateAuthorizeRequest.Subscribername = null;
                                        UpdateAuthorizeRequest.UserIp = userIp;
                                        UpdateAuthorizeRequest.Channel = ChannelID;
                                        UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Void";
                                        UpdateAuthorizeRequest.Ownertelno = null;
                                        UpdateAuthorizeRequest.Ownertown = null;
                                        UpdateAuthorizeRequest.Device = null;
                                        UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                        UpdateAuthorizeRequest.IsSuccess = false;


                                        UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                        paymentonetimeresults.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                        return paymentonetimeresults;
                                    }

                                }
                                else if (Convert.ToInt32(paymentresponse.Status) == 20)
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
                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpayment.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Auth";
                                //paymentRequest.PaymentTransActionId = -1;
                                //paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = UserRegistration.AccountNumber;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                //paymentRequest.CVV = "";
                                paymentRequest.rememberCard = true;
                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);


                            }
                            else
                            {


                                AuthorizeRequest paymentRequest = new AuthorizeRequest();
                                paymentRequest.Items = lstpaymentForSubAccont.ToArray();
                                paymentRequest.EmailAddresss = emailAddresss;
                                paymentRequest.UserIp = userIp;
                                paymentRequest.UID = UserRegistration.AccountNumber;
                                paymentRequest.Channel = ChannelID;
                                paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                paymentRequest.COM = "Family_Number_" + MSISDN + "_" + Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Auth";
                                paymentRequest.PaymentTransActionId = -1;
                                paymentRequest.IsOnlinePayment = true;
                                paymentRequest.Benefited_UID = CRMAccountNumber;
                                paymentRequest.CardAlias = Alias;
                                paymentRequest.CVV = CVV;



                                paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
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
                                ServiceId = (int)Services.IncreaseCreditLimit,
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

        public booleanResult ConfirmOnlineCreditLimitRecharge(string orderId, string status)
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
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge)
                        {

                            ConfirmRegisterCCWVerifyPaymentCallBackPayFort(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);
                        }
                        ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);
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

        public bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            UpdateOOBUAResponse updateOOBUAResponse = new UpdateOOBUAResponse();
            bool result = false;
            responseCode = 1;
            string comment = string.Empty;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {


                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    OneTimeRechargeByCardLog onetimerechargebycardlog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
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

                                updateOOBUAResponse = CRMWrapper.UpdateOOBUA(new UpdateOOBUARequest() { PhoneNo = servicepayment.MSISDN, Amount = Convert.ToDecimal(servicepayment.Amount), ReceiptNumber = paymentTransactionId.ToString(), PaymentMethod = 3 });
                                if (updateOOBUAResponse.ErrorCode == "0")
                                {
                                    UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                    UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                    UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                    UpdateAuthorizeRequest.Subscribername = null;
                                    UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                    UpdateAuthorizeRequest.Channel = null;
                                    UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Charge";
                                    UpdateAuthorizeRequest.Ownertelno = null;
                                    UpdateAuthorizeRequest.Ownertown = null;
                                    UpdateAuthorizeRequest.Device = null;
                                    UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                    UpdateAuthorizeRequest.IsSuccess = true;


                                    UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                    servicepayment.UpdateStatusDate = DateTime.Now;
                                    servicepayment.Status = (int)status;
                                    servicepayment.IsConfirmed = true;
                                    servicepayment.IsServiceDelivered = true;
                                    db.SaveChanges();

                                    responseCode = 0;
                                    return true;

                                }
                                else
                                {
                                    UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                    UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                    UpdateAuthorizeRequest.AuthID = servicepayment.PAYID;
                                    UpdateAuthorizeRequest.Subscribername = null;
                                    UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                    UpdateAuthorizeRequest.Channel = null;
                                    UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Void";
                                    UpdateAuthorizeRequest.Ownertelno = null;
                                    UpdateAuthorizeRequest.Ownertown = null;
                                    UpdateAuthorizeRequest.Device = null;
                                    UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                    UpdateAuthorizeRequest.IsSuccess = false;


                                    UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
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
                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("ConfirmOneTimeRecharge-ConfirmOneTimeRechargen", " paymentTransactionId: " + paymentTransactionId, ex);
                }

            }
            return result;
        }

        public booleanResult OnlineCreditLimitRechargeApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal amount, string MSISDN)
        {
            bool paymentonetimeresults = false;
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            int responseCode = 0;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            booleanResult Result = new booleanResult();
            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            SubscribtionData subscribtionDetails = null;
            AuthorizeClientResponse paymentresponse = new AuthorizeClientResponse();
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            UpdateOOBUAResponse updateOOBUAResponse = new UpdateOOBUAResponse();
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

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT, ExtraDetails = MSISDN } };
                        var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT, ExtraDetails = MSISDN } };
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
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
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
                            paymentRequest.PaymentMethodID = eMethodID.AUTH_To_Capture;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                            paymentRequest.COM = Services.IncreaseCreditLimit.ToString() + "_Auth";
                            paymentRequest.IsOnlinePayment = false;
                            paymentRequest.Benefited_UID = BenefitedUID;


                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.ToLower() != "Authorised".ToLower())
                                {
                                    if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                        return Result;
                                    }
                                    else if ((paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 5) || paymentresponse.Status.ToLower() == "paymenterror")
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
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
                                    else
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.IncreaseCreditLimit,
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

                            if (ConfirmOneTimeRecharge(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, out responseCode))
                            {
                                //updateOOBUAResponse = CRMWrapper.UpdateOOBUA(new UpdateOOBUARequest() { PhoneNo = MSISDN, Amount = amount, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString(), PaymentMethod = 3 });
                                //if (updateOOBUAResponse.ErrorCode != "0")//  "0" Success reponce from nobil
                                //{
                                //    Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                //    return Result;
                                //}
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
                            AuthorizeRequest paymentRequest = new AuthorizeRequest();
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
                            paymentRequest.PaymentMethodID = eMethodID.AUTH_To_Capture;
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.INCREASE_CREDIT_LIMIT.ToString() + "_Family_Numbe_" + MSISDN + "_Auth";
                            paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;

                            paymentRequest.Benefited_UID = CRMAccountNumber; // Sub Account CrmAccount 
                            paymentRequest.IsOnlinePayment = false;

                            paymentresponse = paymentgateway.Authorize(paymentRequest, MSISDN);
                            try
                            {
                                if (paymentresponse.Status.ToLower() != "Authorised".ToLower())
                                {
                                    if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == -100)
                                    {
                                        Result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                                        return Result;
                                    }
                                    else if (paymentresponse.Status.All(char.IsDigit) && Convert.ToInt32(paymentresponse.Status) == 5)
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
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
                                    else
                                    {
                                        HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                        Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                        return Result;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                HttpClientContext.Add("ResponseCode", "PaymentFailure");
                                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                                return Result;
                            }
                            var servicepayment = new ServicePayment
                            {
                                ServiceId = (int)Services.IncreaseCreditLimit,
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
                            if (ConfirmOneTimeRecharge(paymentresponse.PaymentTransactionsId, paymentresponse.OrderId, ePaymentStatus.COMPLETED, out responseCode))
                            {
                                //// updateOOBUAResponse = CRMWrapper.UpdateOOBUA(new UpdateOOBUARequest() { PhoneNo = MSISDN, Amount = amount, ReceiptNumber = paymentresponse.PaymentTransactionsId.ToString(), PaymentMethod = 3 });
                                // if (updateOOBUAResponse.ErrorCode != "0")//  "0" Success reponce from nobil
                                // {
                                //     Result.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                                //     return Result;
                                // }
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
    }
}



