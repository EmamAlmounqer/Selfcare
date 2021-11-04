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
using System.Text;
using System.Collections.Specialized;
using System.Globalization;
using LP.WSC.Core.PlanServices;

using LP.WSC.Core.Integration;

namespace LP.WSC.Micro.RegisterCCWVerify
{
    public class RegisterCCWVerify
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string DefaultSpendLimit = System.Configuration.ConfigurationManager.AppSettings["DefaultSpendLimit"];
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private string ServiceType = ConfigurationManager.AppSettings.Get("ServiceType");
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
        private int ExtendBookingExpiryDate = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ExtendBookingExpiryDate"));
        private bool SREWrapperFlag = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("SREWrapperFlag"));
        /// <summary>
        /// RegisterCCWVerificationPayFort 
        /// </summary>
        /// <param name="regid"></param>
        /// <param name="ALIAS"> generate from payfort </param>
        /// <param name="customerName"> customer Name</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public RegisterCreditCardWithVerificationResults RegisterCCWVerificationPayFort(string regid, string ALIAS, string customerName, out int responseCode)
        {
            bool SupportRecurringPayment = false;
            string deviceId = string.Empty;
            int regId = Convert.ToInt32(regid);
            customerName = HttpUtility.UrlDecode(customerName);
            string PlanIDs = string.Empty;
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                string ChannelID = System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"] ?? "Web";
                string BookedNumber = string.Empty;
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                UserSelectedPlan selectedplan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == regId);
                if (number != null)
                {
                    BookedNumber = number.BookedNumber;
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                string userIp = HttpContext.Current.Items["UserIP"].ToString();
                string emailAddresss = ClientContext.Instance["Email"];
                if (string.IsNullOrEmpty(emailAddresss))
                {
                    responseCode = 1;
                    return CreditCard;
                }
                int currentCreditCardId = -99;
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                if (credit != null)
                {
                    currentCreditCardId = credit.CreditID;
                }
                var paymentgateway = new PaymentGateWayAPIs();
                var paymentresponse = paymentgateway.RegisterCreditCardWithVerification(currentCreditCardId, ALIAS, "-1", "", customerName, "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + BookedNumber,userReg.AccountNumber,ChannelID);
                LP.Core.Utilities.Logging.LPLogger.Information("STATUS=" + paymentresponse.STATUS ?? "STATUS is empty,error=" + paymentresponse.NCERRORPLUS ?? string.Empty);
                var servicePayment = new ServicePayment
                {
                    PaymentTransactionId = paymentresponse.PaymentTransactionsID,
                    ServiceId = (int)(int)LP.WSC.Core.Utilites.Services.VerifyCC,
                    MSISDN = BookedNumber,
                    CreationDate = DateTime.Now,
                    RegId = regId,
                    PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                    OrderID=paymentresponse.orderID
                };
                db.ServicePayment.Add(servicePayment);
                db.SaveChanges();
                try
                {
                    CreditCard.Status = paymentresponse.STATUS;
                    if (string.IsNullOrWhiteSpace(paymentresponse.STATUS))
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        responseCode = 5;
                    }
                    if (Convert.ToInt32(paymentresponse.STATUS) == 0)
                    {
                        var CardInfo = paymentgateway.GetCreditCardInfo(paymentresponse.CreditCardId);
                        if (CardInfo != null)
                        {
                            bool IsEligibileCheck = IsEligibile(CardInfo.CARDNO, DateTime.Parse(CardInfo.ExpiryDate));
                            if (IsEligibileCheck == false)
                            {
                                responseCode = 7;
                                return new RegisterCreditCardWithVerificationResults();
                            }
                        }
                        paymentgateway.ConfirmPaymentByOrderId(paymentresponse.orderID);
                        Booked_Numbers bookednumbers = db.Booked_Numbers.FirstOrDefault(c => c.RegId == regId && c.ReservationStatus == 3 && c.BookingStatus == 1);
                        if (bookednumbers != null)
                        {
                            using (Plan_Services.PlanServicesClient Client = new Plan_Services.PlanServicesClient())
                            {
                                Client.UpdateCustomerCreditCardId(bookednumbers.BookedNumber, paymentresponse.CreditCardId, string.Empty);
                                Client.ForceRetryActivateServicesAsync(bookednumbers.BookedNumber, paymentresponse.CreditCardId);
                            }
                        }
                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Success.", customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        string Note = string.Empty;
                        responseCode = 0;
                        if (responseCode == 0)
                            CreditCard.OrderID = paymentresponse.orderID;
                        CreditCard.Note = Note;
                     
                        UserCreditCard Newcredit = new UserCreditCard
                        {
                            CreditID = paymentresponse.CreditCardId,
                            RegID = regId,
                            IsActive = true,
                            PaymentType = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                            CreationDate = DateTime.Now,
                          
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
                        Registration user = db.Registration.FirstOrDefault(p => p.ID == regId);
                        if (user != null)
                        {
                            user.IsSubscribed = true;
                        }
                        CreditCardInfo CreditCardInfo = GetCreditCardInfo(user.ID);
                        if (CreditCardInfo != null)
                        {
                            DateTime expiryDate = DateTime.Parse(CreditCardInfo.ExpiryDate);
                            string ExpiryDate = expiryDate.ToString("dd/MM/yyyy HH:mm:ss");
                            HttpClientContext.Add("Card_ExpiryDate", ExpiryDate); 
                        }
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(paymentresponse.STATUS) == 2)
                    {
                        int Count = db.UserCreditCard.Where(x => x.RegID == regId).Count();
                        if (Count >= 1)
                        {
                            HttpClientContext.Add("ResponseCode", "10");//ReplaceCreditCard
                        }
                        responseCode = 4;
                        CreditCard.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                        CreditCard.OrderID = paymentresponse.orderID;
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        db.SaveChanges();
                        responseCode = 2;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                        responseCode = 5;
                        db.SaveChanges();
                    }
                    CreditCard.Status = paymentresponse.STATUS;

                }

                catch (Exception)
                {
                    responseCode = -1;
                    return CreditCard;
                }
                HttpClientContext.Add("uniqueDeviceId", deviceId);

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
        public RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS, string CVV, string customerName, int regId, out int responseCode)
        {
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            customerName = HttpUtility.UrlDecode(customerName);
            string userIp = HttpContext.Current.Items["UserIP"].ToString();
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"] ?? "Web";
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
                        responseCode = 9;
                        return CreditCard;
                    }
                    if(number != null)
                    {
                        if (initialToChangeNumber == null)
                            number.BookingExpiryDate = number.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        else
                            initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        db.SaveChanges();
                    }
                    List<int> PlanIDs = new List<int>();
                    List<Service> Services = null;
                    UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x=>x.ID).FirstOrDefault(x => x.RegId == regId);
                    string plansList = string.Empty;
                    PlanServices planServices = new PlanServices();
                    if (userSelectedPlan == null || string.IsNullOrEmpty(userSelectedPlan.SubscriptionTypeIDs))
                    {
                        responseCode = 10;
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
                    planServices.GetAvailableServices(null, out Services);
                    amount = GetPlanPrice(regId, Services, out PlanIDs);
                    foreach (int item in PlanIDs.OrderBy(p => p))
                    {
                        if (!string.IsNullOrEmpty(plansList) && Services.Any(p => p.Id == item && p.ServiceType == eServiceType.DATA))
                            plansList += "-";
                        if (Services.Any(p => p.Id == item && p.ServiceType == eServiceType.DATA))
                            plansList += Services.FirstOrDefault(p => p.Id == item && p.ServiceType == eServiceType.DATA).ServiceNameEn;
                    }
                    foreach (int item in PlanIDs.OrderBy(p => p))
                    {
                        if (!string.IsNullOrEmpty(plansList) && Services.Any(p => p.Id == item && p.ServiceType != eServiceType.DATA))
                            plansList += "-";
                        if (Services.Any(p => p.Id == item && p.ServiceType != eServiceType.DATA))
                            plansList += Services.FirstOrDefault(p => p.Id == item && p.ServiceType != eServiceType.DATA).ServiceNameEn;
                    }
                    HttpClientContext.Add("uniqueDeviceId", emailAddresss);
                    deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];                    
                    if (number == null)
                    {
                        responseCode = 8;
                        return CreditCard;
                    }
                    if (PlanIDs.Count == 0 || PlanIDs == null)
                    {
                        responseCode = 10;
                        return CreditCard;
                    }
                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = 1;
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
                        paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", customerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + plansList, lstpayment.ToArray(),userReg.AccountNumber,ChannelID);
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
                        responseCode = 4;
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = 2;
                        return CreditCard;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = 5;
                        return CreditCard;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "PayForPlansWithCCRegistration");
                    responseCode = -1;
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
        /// RegisterCCWVerify PayPal
        /// </summary>
        /// <param name="regid"></param>
        /// <param name="addNewCreditCard"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayPal(string regid, bool addNewCreditCard, out int responseCode)
        {
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                int regId = Convert.ToInt32(regid);
                string userIp = HttpContext.Current.Items["UserIP"].ToString();
                string emailAddresss = ClientContext.Instance["Email"];
                if (string.IsNullOrEmpty(emailAddresss))
                {
                    responseCode = 1;
                    return CreditCard;
                }
                int currentCreditCardId = 0;
                UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayPal);
                if (credit != null)
                {
                    currentCreditCardId = credit.CreditID;
                }
                if (addNewCreditCard)
                    currentCreditCardId = 0;
                int amount = 1;
                LP.WSC.Core.wsPaymentGateWay.PaymentItem[] lstpayment = new LP.WSC.Core.wsPaymentGateWay.PaymentItem[] { new LP.WSC.Core.wsPaymentGateWay.PaymentItem() { Amount = amount, CallbackData = "", ServiceType = LP.WSC.Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING } };
                var paymentgateway = new PaymentGateWayAPIs();
                var paymentresponse = paymentgateway.PayByPal(currentCreditCardId, lstpayment);
                var servicePayment = new ServicePayment
                {
                    PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                    ServiceId = (int)LP.WSC.Core.Utilites.Services.VerifyCC,
                    MSISDN = string.Empty,
                    CreationDate = DateTime.Now,
                    PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayPal,
                    RegId = regId,
                    Amount = amount
                };
                db.ServicePayment.Add(servicePayment);
                db.SaveChanges();
                try
                {
                    CreditCard.Status = paymentresponse.Status;
                    if (Convert.ToInt32(paymentresponse.Status) == 51)
                    {
                        responseCode = 4;
                        CreditCard.PAYPAL_REDIRECT_URL = paymentresponse.PAYPAL_REDIRECT_URL;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        db.SaveChanges();
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 9)
                    {
                        responseCode = 5;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.Ncerrorplus;
                        responseCode = 6;
                        db.SaveChanges();
                    }
                    CreditCard.Status = paymentresponse.Status;
                }
                catch (Exception)
                {
                    responseCode = -1;
                    return CreditCard;
                }
            }
            return CreditCard;
        }
        /// <summary>
        /// Confirm Register CCWVerify PayPal
        /// </summary>
        /// <param name="payerID"></param>
        /// <param name="regid"></param>
        /// <returns></returns>
        public bool ConfirmRegisterCCWVerifyPayPal(string payerID, int regid)
        {
            bool result = false;
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            using (WSCEntities db = new WSCEntities())
            {
                ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.ID).FirstOrDefault(p => p.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCC && p.RegId == regid && p.PaymentTypeId == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayPal);
                int PaymentTransactionId = servicePayment.PaymentTransactionId ?? -99;
                if (PaymentTransactionId != -99 && paymentsManagement.ConfirmPaymentByPaymentTransactionId(PaymentTransactionId, db))
                {
                    try
                    {
                        using (var pay = new PaymentGateWayAPIs())
                        {
                            var payment = (pay.CompletePayPalPayment(PaymentTransactionId, payerID));
                            using (WSCEntities db1 = new WSCEntities())
                            {
                                if (payment.Status == "9")
                                {
                                    int cardid = Convert.ToInt32(payment.CARD_ID);
                                    paymentsManagement.SaveCreditCard_PayPal(db, payment.CARD_ID, regid);
                                    paymentsManagement.UpdateserviceDelivery(PaymentTransactionId, db);
                                    Registration user = db.Registration.FirstOrDefault(p => p.ID == regid);
                                    if (user != null)
                                    {
                                        user.IsSubscribed = true;
                                    }
                                    result = true;
                                }

                                else
                                {
                                    result = false;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                        servicePayment.IsConfirmed = false;
                        servicePayment.IsServiceDelivered = false;
                        result = false;
                    }
                }

            }
            return result;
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
                    LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse CreditCard = paymentgateway.GetCreditCardInfo(credit.CreditID);
                    if (!string.IsNullOrWhiteSpace(CreditCard.ExpiryDate))
                    {
                        DateTime ExpiryDate = DateTime.Parse(CreditCard.ExpiryDate);
                        creditCardInfo = new CreditCardInfo()
                        {
                            ID = credit.CreditID,
                            ALIAS = CreditCard.ALIAS,
                            HolderName = CreditCard.HolderName,
                            ExpiryDate = CreditCardExpiryFormat(ExpiryDate),
                            CARDNO = CreditCard.CARDNO,
                            CardType = CreditCard.CardType,
                            SupportRecurringPayment = CreditCard.CreditCardBlockedMethodID != 0 ? false : true,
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
        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse, out int responseCode)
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
                    checkcceligibilityresult.IsEligibile=IsEligibile(card_number, expiry);
                    checkcceligibilityresult.SupportRecurringPayment = paymentgateway.GetCardBlockingByBin(card_number.Substring(0, 6)) != 0 ? false : true;
                    responseCode = 0;
                    return checkcceligibilityresult;
                }
                else
                {
                    responseCode = -1;
                    return checkcceligibilityresult;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "CheckCCEligibility-fortResponse:" + fortResponse);
                responseCode = 0;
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
            List<int> cardlist = new List<int>();
            int count = 0;
            if (!Convert.ToBoolean(IsEligibileFlag))
            {
                return true;
            }
            string firstSixDigts = card_number.Substring(0, 6);
            string lasFourDigits = card_number.Substring(Math.Max(0, card_number.Length - 4));
            int[] cardId = paymentgateway.GetCardIDByCardProperties(firstSixDigts, lasFourDigits, expiry_date);
            cardlist = cardId.ToList();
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
        private decimal GetPlanPrice(int regId, List<Service> services, out List<int> planIds)
        {
            decimal amount = 0;
            PlanServices planservices = new PlanServices();
            Core.PricingServices.Promotion promotion = new Core.PricingServices.Promotion();
            using (WSCEntities db = new WSCEntities())
            {
                planIds = new List<int>();
                Booked_Numbers bookednumber = db.Booked_Numbers.OrderByDescending(x=>x.ReservationTime).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                UserSelectedPlan userselectedplan = db.UserSelectedPlan.OrderByDescending(x=>x.ID).FirstOrDefault(x => x.RegId == regId);
                if (userselectedplan != null)
                {
                    planIds = userselectedplan.SubscriptionTypeIDs.ToIntegerList();
                    bool IsSocial = false;
                    foreach (int planId in planIds)
                    {
                       Service service = services.FirstOrDefault(p => p.Id == planId);
                       if(service!=null && service.IsSocial)
                        {
                            IsSocial = true;
                            break;
                        }
                    }
                    //if (bookednumber != null && bookednumber.PromotionID != null && (!IsSocial || (IsSocial && bookednumber.PromoCode.PromoDiscount.DiscountTypeID != (int)DataContact.SimReplacement.PromoDiscountType.AmountDiscount)))
                    //{
                    //    Promotion promotionResult = GetPromotionEquation(Convert.ToInt32(bookednumber.PromoCode.PromoDiscount.PricingEquationID));
                    //    promotion = new Core.PricingServices.Promotion { Type = promotionResult.Type, Value = promotionResult.Value };
                    //}
                    planservices.GetPlanPrice(userselectedplan.SubscriptionTypeIDs.ToIntegerList(), promotion, out amount);
                   
                }
            }
            return amount;
        }
        /// <summary>
        /// Calculates a Promotion value and get Promotion Type  
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>
        private Promotion GetPromotionEquation(int equationId)
        {
            PromotionEquation promotionequation = null;
            PlanServices planservices = new PlanServices();
            Promotion promotion = new Promotion();
            var resultCode = planservices.GetPromotionEquation(equationId, out promotionequation);
            if (promotionequation != null)
            {
                if (resultCode.ErrorCode == "000")
                {
                    switch (promotionequation.Type.ToLower())
                    {
                        case "percentage":
                            promotion.Type = DataContact.RegisterCCWVerify.PromotionType.DiscountEquation.ToString();
                            break;
                        case "fixedamount":
                            promotion.Type = DataContact.RegisterCCWVerify.PromotionType.DiscountEquation.ToString();
                            break;
                        default:
                            promotion.Type = DataContact.RegisterCCWVerify.PromotionType.FreePlan.ToString();
                            break;
                    }
                    promotion.Value = equationId;
                }
            }
            else
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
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
            List<Service> Services = null;
            PlanServices planServices = new PlanServices();
            planServices.GetAvailableServices(null, out Services);
            using (WSCEntities db = new WSCEntities())
            {
                UserSelectedPlan userselectedplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                if (userselectedplan != null)
                {
                    List<int> planIds = userselectedplan.SubscriptionTypeIDs.ToIntegerList();
                    foreach (int planId in planIds)
                    {
                        Service service = Services.FirstOrDefault(p => p.Id == planId);
                        if (service != null && service.IsSocial)
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
        }


        public PaymentTransactionByOrderIDResult CheckPaymentStatusWithConfirmRegisterCC(string orderID, int regId)
        {
            int responseCode = 8;
            using (WSCEntities db = new WSCEntities())
            {
                PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
                System.Threading.Thread.Sleep(ConfirmSleep);
                var paymentTransactions = paymentgateway.ConfirmUIPaymentAsync(orderID, string.Empty);
                if (paymentTransactions.ID > 0)
                {
                    HttpClientContext.Add("VATApplied", VATApplied);
                    HttpClientContext.Add("Last4DigitCreditCard", paymentTransactions.CARDNO.Substring(Math.Max(0, paymentTransactions.CARDNO.Length - 4)));
                    bool IsEligibileCheck = IsEligibile(paymentTransactions.CARDNO, DateTime.Parse(paymentTransactions.ExpiryDate));
                    if (IsEligibileCheck)
                    {
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC) && p.OrderID == orderID);
                        if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                        {
                            ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderID, ePaymentStatus.COMPLETED, out responseCode);
                        }
                        HttpClientContext.Add("ResponseCode", responseCode.ToString());
                        return new PaymentTransactionByOrderIDResult
                        {
                            Response = (new ValidationMsg())[ResponseCode.Success].Result,
                            PaymentStatus = Convert.ToInt32(Core.Utilites.PaymentStatus.PaymentConfirmed),
                            PaymentStatusDec = Core.Utilites.PaymentStatus.PaymentConfirmed.ToString()
                        };
                    }
                    else
                    {
                        return new PaymentTransactionByOrderIDResult { Response = (new ValidationMsg())[ResponseCode.TheCreditCardIsNotEligibile].Result };
                    }
                }
                else
                {
                    var paymentTransactionsByOrderID = paymentgateway.GetPaymentTransactionsByOrderIDs(new List<string> { orderID });
                    if (paymentTransactionsByOrderID.Count > 0)
                    {
                        var paymentTransaction = paymentTransactionsByOrderID.FirstOrDefault();
                        return new PaymentTransactionByOrderIDResult
                        {
                            Response = (new ValidationMsg())[ResponseCode.Success].Result,
                            PaymentStatus = Convert.ToInt32(paymentTransaction.PaymentStatus),
                            PaymentStatusDec = paymentTransaction.PaymentStatus.ToString()
                        };
                    }
                    else
                    {
                        return new PaymentTransactionByOrderIDResult { Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result };
                    }
                }
            }
        }
    }
}