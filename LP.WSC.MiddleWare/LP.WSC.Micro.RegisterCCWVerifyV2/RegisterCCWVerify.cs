using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using System.Configuration;
using System.Globalization;
using LP.WSC.Core.Integration;
using LP.Core.Utilities.Logging;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.PlanServices;

namespace LP.WSC.Micro.RegisterCCWVerifyV2
{
    public class RegisterCCWVerify
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string DefaultSpendLimit = System.Configuration.ConfigurationManager.AppSettings["DefaultSpendLimit"];
        private string IsEligibileFlag = ConfigurationManager.AppSettings.Get("IsEligibileFlag");
        private string VATApplied = ConfigurationManager.AppSettings.Get("VATApplied");
        private int NumberofCreditCard = Convert.ToInt16(ConfigurationManager.AppSettings.Get("NumberofCreditCard"));
        private string WhiteListedEmailCreditCard = ConfigurationManager.AppSettings.Get("WhiteListedEmailCreditCard");
        private int ConfirmSleep = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ConfirmSleep"));
        private bool ActivationCompletion = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("ActivationCompletion"));
        private int ActivationCompletionTime = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ActivationCompletionTime"));
        private bool CreditCardExpiryFormatFromBusinessSettings = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("CreditCardExpiryFormatFromBusinessSettings"));
        private static int BusinessSettingsIDforTheGoldPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheGoldPlanIDs"]);
        private static int BusinessSettingsIDforTheSilverPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheSilverPlanIDs"]);

        /// <summary>
        /// RegisterCCWVerificationPayFort 
        /// </summary>
        /// <param name="regid"></param>
        /// <param name="ALIAS"> generate from payfort </param>
        /// <param name="customerName"> customer Name</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public RegisterCreditCardWithVerificationResults RegisterCCWVerificationPayFort(string regid, string ALIAS, string customerName, out ResponseCode responseCode)
        {
            int regId = Convert.ToInt32(regid);
            string userIp = HttpContext.Current.Items["UserIP"].ToString();
            customerName = HttpUtility.UrlDecode(customerName);
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {

                string BookedNumber = string.Empty;
                var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                if (number != null)
                {
                    BookedNumber = number.BookedNumber;
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                int currentCreditCardId = credit != null ? credit.CreditID : -99;

                var paymentgateway = new PaymentGateWayAPIs();
                var paymentresponse = paymentgateway.RegisterCreditCardWithVerification(currentCreditCardId, ALIAS, "-1", "", customerName, "", userReg.Email, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + BookedNumber);
                LPLogger.Information("STATUS=" + paymentresponse.STATUS ?? "STATUS is empty,error=" + paymentresponse.NCERRORPLUS ?? string.Empty);
                var servicePayment = new ServicePayment
                {
                    PaymentTransactionId = paymentresponse.PaymentTransactionsID,
                    ServiceId = (int)(int)LP.WSC.Core.Utilites.Services.VerifyCC,
                    MSISDN = BookedNumber,
                    CreationDate = DateTime.Now,
                    RegId = regId,
                    PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                    OrderID = paymentresponse.orderID
                };
                db.ServicePayment.Add(servicePayment);
                db.SaveChanges();
                try
                {
                    CreditCard.Status = paymentresponse.STATUS;
                    if (string.IsNullOrWhiteSpace(paymentresponse.STATUS))
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        responseCode = ResponseCode.PaymentError;
                    }
                    if (Convert.ToInt32(paymentresponse.STATUS) == 0)
                    {
                        var CardInfo = paymentgateway.GetCreditCardInfo(paymentresponse.CreditCardId);
                        if (CardInfo != null)
                        {
                            bool IsEligibileCheck = IsEligibile(CardInfo.CARDNO, DateTime.Parse(CardInfo.ExpiryDate));
                            if (IsEligibileCheck == false)
                            {
                                responseCode = ResponseCode.TheCreditCardIsNotEligibile;
                                return new RegisterCreditCardWithVerificationResults();
                            }
                        }
                        paymentgateway.ConfirmPaymentByOrderId(paymentresponse.orderID);
                        Booked_Numbers bookednumbers = db.Booked_Numbers.FirstOrDefault(c => c.RegId == regId && c.ReservationStatus == 3 && c.BookingStatus == 1);
                      
                            using (POPlanServices client = new POPlanServices())
                            {
                                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                client.UpdateCustomerInfo(new SRECustomerInfo() { CardId = paymentresponse.CreditCardId, CardHolder = customerName, MSISDN = bookednumbers?.BookedNumber, Email = userReg.Email }, out resultCode);
                            }

                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Success.", customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        responseCode = ResponseCode.Success;
                        CreditCard.OrderID = paymentresponse.orderID;
                        CreditCard.Note = string.Empty;

                        UserCreditCard Newcredit = new UserCreditCard
                        {
                            CreditID = paymentresponse.CreditCardId,
                            RegID = regId,
                            IsActive = true,
                            PaymentType = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                            CreationDate = DateTime.Now
                        };

                        db.UserCreditCard.Add(Newcredit);
                        decimal SpendLimit = Convert.ToDecimal(DefaultSpendLimit);
                        paymentgateway.UpdateCardLimit(Newcredit.CreditID, SpendLimit, Core.wsPaymentGateWay.eSetLimitPeriod.MONTHLY);
                        if (credit == null)
                        {
                            db.ChangeSpendingLimitLog.Add(new ChangeSpendingLimitLog() { CardId = Newcredit.CreditID, DateTime = DateTime.Now, RegId = Convert.ToInt32(regid), OldSpendLimit = 0, NewSpendLimit = Convert.ToDecimal(SpendLimit) });
                            db.SaveChanges();
                        }
                        if (credit != null)
                        {
                            credit.IsActive = false;
                            paymentgateway.ReplaceCreditCard(credit.CreditID, Newcredit.CreditID);
                            HttpClientContext.Add("ResponseCode", "10");//ReplaceCreditCard 
                        }
                        else
                        {
                            if (userReg.ChannelID.ToUpper() == "DST")
                            {
                                if (number.PromotionID != null)
                                    HttpClientContext.Add("ResponseCode", "12");
                                else
                                    HttpClientContext.Add("ResponseCode", "11");
                            }
                        }
                        CreditCardInfo CreditCardInfo = GetCreditCardInfo(userReg.ID);
                        if (CreditCardInfo != null)
                        {
                            DateTime expiryDate = DateTime.Parse(CreditCardInfo.ExpiryDate);
                            string ExpiryDate = expiryDate.ToString("dd/MM/yyyy HH:mm:ss");
                            HttpClientContext.Add("Card_ExpiryDate", ExpiryDate);
                        }
                        userReg.IsSubscribed = true;
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(paymentresponse.STATUS) == 2)
                    {
                        if (db.UserCreditCard.Where(x => x.RegID == regId).Count() >= 1)
                        {
                            HttpClientContext.Add("ResponseCode", "10");//ReplaceCreditCard
                        }
                        responseCode = ResponseCode.WaitingPaymentIdentification;
                        CreditCard.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                        CreditCard.OrderID = paymentresponse.orderID;
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        responseCode = ResponseCode.Thecardisalreadyinuse;
                        db.SaveChanges();
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        responseCode = ResponseCode.PaymentError;
                        db.SaveChanges();
                    }
                    CreditCard.Status = paymentresponse.STATUS;
                }

                catch (Exception)
                {
                    responseCode = ResponseCode.FAILED;
                    return CreditCard;
                }
                HttpClientContext.Add("uniqueDeviceId", WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]);
            }
            return CreditCard;
        }
        /// <summary>
        /// PayFor Plans WithCCRegistration 
        /// </summary>
        /// <param name="ALIAS"></param>
        /// <param name="CVV">generate from payfort</param>
        /// <param name="customerName"> customer Name</param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS, string CVV, string customerName, int regId, out ResponseCode responseCode)
        {
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            customerName = HttpUtility.UrlDecode(customerName);
            string userIp = HttpContext.Current.Items["UserIP"].ToString();
            string emailAddresss = ClientContext.Instance["Email"];
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Booked_Numbers initialToChangeNumber=null;
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    if (number != null)
                    {
                       initialToChangeNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    }
                    if (db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive))
                    {
                        responseCode = ResponseCode.YourCreditCardAlreadyRegistered;
                        return CreditCard;
                    }
                    List<Core.POPlanServices.Service> Services = null;
                    UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x=>x.ID).FirstOrDefault(x => x.RegId == regId);
                    string plansList = string.Empty;
                    POPlanServices planServices = new POPlanServices();
                    if (userSelectedPlan == null || string.IsNullOrEmpty(userSelectedPlan.SubscriptionTypeIDs))
                    {
                        responseCode = ResponseCode.NoPlansSelected;
                        return CreditCard;
                    }
                    if (number?.VanityLevelId == (int)VanityLevelId.Gold || (initialToChangeNumber != null && initialToChangeNumber?.VanityLevelId == (int)VanityLevelId.Gold))
                    {
                        PlanVanityIDs = CommonUtilites.GetBusinessSettingsByID(BusinessSettingsIDforTheGoldPlanIDs).Value ?? "";
                        if (!((PlanVanityIDs.ToIntegerList()).OrderByDescending(p => p).SequenceEqual(userSelectedPlan.SubscriptionTypeIDs.ToIntegerList().OrderByDescending(p => p))))
                        {
                            userSelectedPlan.SubscriptionTypeIDs = PlanVanityIDs;
                        }
                        if(number?.PromotionID != null)
                        {
                            number.PromotionID = null;
                            number.IDNumber = null;
                        }
                    }
                    else if (number?.VanityLevelId == (int)VanityLevelId.Silver || (initialToChangeNumber != null && initialToChangeNumber?.VanityLevelId == (int)VanityLevelId.Silver))
                    {
                        PlanVanityIDs = CommonUtilites.GetBusinessSettingsByID(BusinessSettingsIDforTheSilverPlanIDs).Value ?? "";
                        if (!((PlanVanityIDs.ToIntegerList()).OrderByDescending(p => p).Equals(userSelectedPlan.SubscriptionTypeIDs.ToIntegerList().OrderByDescending(p => p))))
                        {
                            userSelectedPlan.SubscriptionTypeIDs = PlanVanityIDs;
                        }
                        if (number?.PromotionID != null)
                        {
                            number.PromotionID = null;
                            number.IDNumber = null;
                        }
                    }
                    db.SaveChanges();
                  //  planServices.GetAvailableServices(null, out Services);

                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    Services = planServices.GetServices(new ServiceRequest { MSISDN = number?.BookedNumber, ProductCode = planServices.GetProductCode(regId) }, out resultCode);
                    List<int> PlanIDs = new List<int>();
                    amount = GetPlanPrice(regId, Services, out PlanIDs);
                    foreach (int item in PlanIDs.OrderBy(p => p))
                    {
                        if (!string.IsNullOrEmpty(plansList) && Services.Any(p => p.Id == item && p.ServiceTypeId == Core.POPlanServices.eServiceType.DATA))
                            plansList += "-";
                        if (Services.Any(p => p.Id == item && p.ServiceTypeId == Core.POPlanServices.eServiceType.DATA))
                            plansList += Services.FirstOrDefault(p => p.Id == item && p.ServiceTypeId == Core.POPlanServices.eServiceType.DATA).Name;
                    }
                    foreach (int item in PlanIDs.OrderBy(p => p))
                    {
                        if (!string.IsNullOrEmpty(plansList) && Services.Any(p => p.Id == item && p.ServiceTypeId != Core.POPlanServices.eServiceType.DATA))
                            plansList += "-";
                        if (Services.Any(p => p.Id == item && p.ServiceTypeId != Core.POPlanServices.eServiceType.DATA))
                            plansList += Services.FirstOrDefault(p => p.Id == item && p.ServiceTypeId != Core.POPlanServices.eServiceType.DATA).Name;
                    }
                    HttpClientContext.Add("uniqueDeviceId", emailAddresss);
                    deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];                    
                    if (number == null)
                    {
                        responseCode = ResponseCode.NoReservedNumber;
                        return CreditCard;
                    }
                    if (PlanIDs.Count == 0 || PlanIDs == null)
                    {
                        responseCode = ResponseCode.NoPlansSelected;
                        return CreditCard;
                    }
                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return CreditCard;
                    }
                    int currentCreditCardId = -99;
                    UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                    if (credit != null)
                    {
                        currentCreditCardId = credit.CreditID;
                    }
                    var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = amount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD } };
                    if (amount > 0)
                        paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", customerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + plansList, lstpayment.ToArray());
                    else
                        return RegisterCCWVerificationPayFort(regId.ToString(), ALIAS, customerName, out responseCode);
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = amount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();

                    if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {

                        responseCode = 0;
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Status = "2";
                        db.SaveChanges();
                        responseCode = ResponseCode.WaitingPaymentIdentification;
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.Thecardisalreadyinuse;
                        return CreditCard;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        return CreditCard;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "PayForPlansWithCCRegistration");
                    responseCode = ResponseCode.FAILED;
                    return CreditCard;
                }

            }

        }
        /// <summary>
        /// Confirm RegisterCCWVerify Payment CallBack PayFort
        /// </summary>
        /// <param name="paymentTransactionId"></param>
        /// <param name="orderID"></param>
        /// <param name="status"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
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
                    if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(paymentTransactionId, db))
                    {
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
                                    UserSelectedPlan userselectedplan = db.UserSelectedPlan.OrderByDescending(x=>x.ID).FirstOrDefault(x => x.RegId == servicePayment.RegId);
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
                                            planservices.UpdateCustomerCreditCardId(bookednumbers.BookedNumber, usercredit.CreditID);
                                            planservices.ForceRetryActivateServices(bookednumbers.BookedNumber, usercredit.CreditID);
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
                    }
                    else
                    {
                        return true;
                    }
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
        /// <summary>
        /// Process Payment Response From External Party(check status)
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool ConfirmUIPaymentAsync(string orderId, string status, int regId, out int responseCode)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            System.Threading.Thread.Sleep(ConfirmSleep);
            var Response = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            responseCode = 8;
            using (WSCEntities db = new WSCEntities())
            {
                if (Response?.ID != 0)
                {
                    HttpClientContext.Add("VATApplied", VATApplied);
                    HttpClientContext.Add("Last4DigitCreditCard", Response.CARDNO.Substring(Math.Max(0, Response.CARDNO.Length - 4)));
                    bool IsEligibileCheck = IsEligibile(Response.CARDNO, DateTime.Parse(Response.ExpiryDate));
                    if (IsEligibileCheck)
                    {
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC) &&p.OrderID==orderId);
                        if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                        {
                            ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderId, ePaymentStatus.COMPLETED, out responseCode);
                        }
                        HttpClientContext.Add("ResponseCode", responseCode.ToString());
                        responseCode = 0;
                        return Response.response.IsSuccess;
                    }
                    else
                    {
                        responseCode = -2;
                        return false;
                    }
                }
                else
                {
                    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds || Convert.ToInt32(status) == 3029)
                    {
                        responseCode = -1;
                        return false;
                    }
                    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                    {
                        responseCode = -8;
                        return false;
                    }
                    else
                    {
                        responseCode = -3;
                        return Response.response.IsSuccess;
                    }
                }

            }
        }
        /// <summary>
        /// Get Credit Card Info
        /// </summary>
        /// <param name="regId"></param>
        /// <returns></returns>
        public CreditCardInfo GetCreditCardInfo(int regId)
        {
            CreditCardInfo creditCardInfo = null;
            using (WSCEntities db = new WSCEntities())
            {
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);

                var paymentgateway = new PaymentGateWayAPIs();
                if (credit != null)
                {
                    LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(credit.CreditID);
                    if (!string.IsNullOrWhiteSpace(creditCard.ExpiryDate))
                    {
                        DateTime ExpiryDate = DateTime.Parse(creditCard.ExpiryDate);
                        creditCardInfo = new CreditCardInfo()
                        {
                            ID = credit.CreditID,
                            ALIAS = creditCard.ALIAS,
                            HolderName = creditCard.HolderName,
                            ExpiryDate = CreditCardExpiryFormat(ExpiryDate),
                            CARDNO = creditCard.CARDNO,
                            CardType = creditCard.CardType,
                            SupportRecurringPayment = creditCard.CreditCardBlockedMethodID != 0 ? false : true,
                        };
                    }
                }
            }
            return creditCardInfo;
        }
        /// <summary>
        /// Check CC Eligibility
        /// </summary>
        /// <param name="ALIAS">ALIAS</param>
        /// <param name="fortResponse">fortResponse</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse, out ResponseCode responseCode)
        {
            CheckCCEligibilityResult checkcceligibilityresult = new CheckCCEligibilityResult();
            var paymentgateway = new PaymentGateWayAPIs();
            string decodedUrl = string.Empty;
            Uri myUri = null;
            try
            {
                if (fortResponse.StartsWith("http"))
                {
                    decodedUrl = HttpUtility.UrlDecode(fortResponse);
                    myUri = new Uri(decodedUrl);
                }
                else
                {
                    decodedUrl = HttpUtility.UrlDecode(fortResponse);
                    myUri = new Uri("http://www.example.com?" + decodedUrl);
                }
                string card_number = HttpUtility.ParseQueryString(myUri.Query.Replace("amp;", "").Trim()).Get("card_number");
                string expiry_date = HttpUtility.ParseQueryString(myUri.Query.Replace("amp;", "").Trim()).Get("expiry_date");
                if (card_number != null && expiry_date != null)
                {
                    DateTime expiry = DateTime.ParseExact(expiry_date, "yyMM", null);
                    checkcceligibilityresult.IsEligibile = IsEligibile(card_number, expiry);
                    checkcceligibilityresult.SupportRecurringPayment = paymentgateway.GetCardBlockingByBin(card_number.Substring(0, 6)) != 0 ? false : true;
                    responseCode = ResponseCode.Success;
                    return checkcceligibilityresult;
                }
                else
                {
                    responseCode = ResponseCode.FAILED;
                    return checkcceligibilityresult;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "CheckCCEligibility-fortResponse:" + fortResponse);
                responseCode = ResponseCode.Success;
                return checkcceligibilityresult;
            }
        }
        /// <summary>
        /// Is Eligibile to Register Credit Card
        /// </summary>
        /// <param name="card_number"></param>
        /// <param name="expiry_date"></param>
        /// <returns></returns>
        private bool IsEligibile(string card_number, DateTime expiry_date)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            string carddetails = card_number + "|" + expiry_date.ToString("MM/yy", CultureInfo.InvariantCulture);
            List<string> WhiteListedEmailCreditCardList = WhiteListedEmailCreditCard.ToStringList();
            foreach (string item in WhiteListedEmailCreditCardList)
            {
                if (item == carddetails)
                {
                    return true;
                }
            }
            int count = 0;
            if (!Convert.ToBoolean(IsEligibileFlag))
            {
                return true;
            }
            string firstSixDigts = card_number.Substring(0, 6);
            string lasFourDigits = card_number.Substring(Math.Max(0, card_number.Length - 4));
            int[] cardId = paymentgateway.GetCardIDByCardProperties(firstSixDigts, lasFourDigits, expiry_date);
            List<int> cardlist = cardId.ToList();
            using (WSCEntities db = new WSCEntities())
            {
                if (cardlist.Count != 0)
                {
                    foreach (int item in cardlist)
                    {
                        UserCreditCard usercard = db.UserCreditCard.FirstOrDefault(x => x.CreditID == item && x.IsActive);
                        if (usercard != null)
                        {
                            count++;
                        }
                    }
                    if (count >= NumberofCreditCard)
                        return false;
                    else
                        return true;
                }
                else
                {
                    return true;
                }
            }
        }
        /// <summary>
        /// Get Plan Price
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="planIds"></param>
        /// <returns></returns>
        private decimal GetPlanPrice(int regId, List<Core.POPlanServices.Service> services, out List<int> planIds)
        {
            decimal amount = 0;
            PlanServices planservices = new PlanServices();
            Core.PricingServices.Promotion promotion = new Core.PricingServices.Promotion();
            using (WSCEntities db = new WSCEntities())
            {
                planIds = new List<int>();
                Booked_Numbers bookednumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                UserSelectedPlan userselectedplan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == regId);
                if (userselectedplan != null)
                {
                    planIds = userselectedplan.SubscriptionTypeIDs.ToIntegerList();
                    bool IsSocial = false;
                    foreach (int planId in planIds)
                    {
                        Core.POPlanServices.Service service = services.FirstOrDefault(p => p.Id == planId);
                        if (service != null && service.ServiceTypeId == Core.POPlanServices.eServiceType.DATA_SOCIAL)
                        {
                            IsSocial = true;
                            break;
                        }
                    }
                    if (bookednumber != null && bookednumber.PromotionID != null && (!IsSocial || (IsSocial && bookednumber.PromoCode.PromoDiscount.DiscountTypeID != (int)DataContact.RegisterCCWVerify.PromoDiscountType.AmountDiscount)))
                    {
                        PromoCode promocode = db.PromoCode.FirstOrDefault(x => x.Code == bookednumber.PromoCode.Code && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                        Promotion promotionResult = GetPromotionEquation(promocode.PromoDiscount, regId);
                        promotion = new Core.PricingServices.Promotion { Type = promotionResult.Type, Value = promotionResult.Value };
                    }
                    planservices.GetPlanPrice(userselectedplan.SubscriptionTypeIDs.ToIntegerList(), promotion, out amount);
                }
            }
            return amount;
        }



        private Promotion GetPromotionEquation(PromoDiscount promoDiscount, int regId)
        {
            Core.POPlanServices.ResultCode resultCode;
            PromotionBenefit promotionBenefit;
            Promotion promotion = new Promotion();
            using (POPlanServices client = new POPlanServices())
            {
                promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, string.Empty, new List<int>(), out resultCode);
                if (promotionBenefit != null)
                {
                    if (resultCode.ErrorCode == "000")
                    {
                        promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
                        promotion.Value = Convert.ToInt32(promotionBenefit.DiscountAmount);
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                }
            }
            return promotion;
        }

        /// <summary>
        /// if the user start from dealer App
        /// </summary>
        /// <param name="servicePayment"></param>
        /// <param name="channelID"></param>
        /// <returns></returns>
        private bool CCRegistrationSacleCompletion(ServicePayment servicePayment, string channelID)
        {
            try
            {
                CAS_ServicesIntegration cas_servicesintegration = new CAS_ServicesIntegration();
                using (WSCEntities db = new WSCEntities())
                {
                    UserSelectedPlan userselectedplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == servicePayment.RegId);
                    if (db.UserCreditCard.Any(x => x.RegID == servicePayment.RegId))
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
                               // CommonUtilites.commitReservation(bookednumber);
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
        /// <summary>
        /// Credit Card Expiry Format
        /// </summary>
        /// <returns></returns>
        private string CreditCardExpiryFormat(DateTime expiryDate)
        {
            string expirydate = string.Empty;
            if (CreditCardExpiryFormatFromBusinessSettings)
            {
                string CCexpiryday = CommonUtilites.GetBusinessSettingsByID((int)eBusinessSettings.CCexpirydayofmonthcheck).Value;
                expirydate = expiryDate.ToString("yyyy-MM-") + CCexpiryday;
            }
            else
            {
                expirydate = expiryDate.ToString("yyyy-MM-") + DateTime.DaysInMonth(expiryDate.Year, expiryDate.Month).ToString();
            }
            return expirydate;
        }

        public bool CancelPromoCode(int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.PromoCode != null && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                if (number != null)
                {
                    PromoCode promoCode = db.PromoCode.FirstOrDefault(p => p.ID == number.PromotionID);
                    number.PromotionID = null;
                    db.SaveChanges();
                    if (promoCode != null && promoCode.ExpiryDate > DateTime.Now)
                    {
                        if (db.Booked_Numbers.Where(p => p.PromotionID == promoCode.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).Count() <= promoCode.MaxNumberOfUses)
                        {
                            promoCode.Status = 1;
                            db.SaveChanges();
                            return true;
                        }
                        return true;
                    }
                    return false;
                }
                return false;
            }
        }

        public bool CheckIsUserHaveSocialPlan(int regId)
        {
            using (POPlanServices planServices = new POPlanServices())
            {
                Core.POPlanServices.ResultCode resultCode;
                List<Core.POPlanServices.Service> Services = planServices.GetServices(null, out resultCode);
                using (WSCEntities db = new WSCEntities())
                {
                    UserSelectedPlan userselectedplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                    if (userselectedplan != null)
                    {
                        List<int> planIds = userselectedplan.SubscriptionTypeIDs.ToIntegerList();
                        foreach (int planId in planIds)
                        {
                            Core.POPlanServices.Service service = Services.FirstOrDefault(p => p.Id == planId);
                            if (service != null && service.ServiceTypeId == Core.POPlanServices.eServiceType.DATA_SOCIAL)
                            {
                                return true;
                            }
                        }
                    }
                    return false;
                }
            }
        }
    }
}