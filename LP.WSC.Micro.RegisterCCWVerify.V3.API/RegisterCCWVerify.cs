using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel.Web;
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
using System.Runtime.Remoting.Messaging;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using LP.WSC.Micro.DataContract.Extras;
using System.Threading.Tasks;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using LP.WSC.Core.eNETIntegration;

namespace LP.WSC.Micro.RegisterCCWVerify.V3.API
{
    public class RegisterCCWVerify
    {
        private string customerjourneystatus_CCregistration = System.Configuration.ConfigurationManager.AppSettings["CRM_CCRegistration"];
        private string customerjourneystatus_PaymentMethod = System.Configuration.ConfigurationManager.AppSettings["CRM_PaymentMethod"];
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
        private int ExtendBookingExpiryDate = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ExtendBookingExpiryDate"));
        private int ImageWidth = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageWidth"));
        private int ImageHeight = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ImageHeight"));
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private bool BlockPaymentAfterDelivery = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["BlockPaymentAfterDelivery"]);
        private string CRMOnboardingPayment = System.Configuration.ConfigurationManager.AppSettings["CRMOnboardingPayment"];
        private bool _checkSubscriptionTypeIDs = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["CheckSubscriptionTypeIDs"]);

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
            ////HttpClientContext.Get("Appversion");
            //double Appversion = Convert.ToDouble(HttpClientContext.Get("AppVersion"));
            //RegisterCreditCardWithVerificationResults Results = new RegisterCreditCardWithVerificationResults();
            //if (Appversion != 0 && Appversion <=2.11)
            //{
            //    Results = RegisterCCWVerificationPayFort_ForOldAppVirgin(regid, ALIAS, customerName, out responseCode);
            //    responseCode = responseCode;
            //    return Results;
            //}
            //else
            //{
            //    Results = RegisterCCWVerificationPayFort_ForNewAppVirgin(regid, ALIAS, customerName, out responseCode);
            //    responseCode = responseCode;
            //    return Results;
            //}

            bool SupportRecurringPayment = false;
            int regId = Convert.ToInt32(regid);
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string ChannelID = /*System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/(string)HttpClientContext.Get("ChannelID") ?? "Web";
            customerName = HttpUtility.UrlDecode(customerName);
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                var paymentgateway = new PaymentGateWayAPIs();
                string BookedNumber = string.Empty;
                Registration userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                Booked_Numbers number = userReg.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit);
                if (number != null)
                {
                    BookedNumber = number.BookedNumber;
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                ////////////////////////////////////////////////////////Extra Check If the user try to register credit card already registered for him ////////////////////////////////////////////////////////////////////////////////////////////
                var newCard = paymentgateway.GetSavedCard(ALIAS, eCardBy.Alias);
                List<UserCreditCard> RegisterdCreditCard = db.UserCreditCard.Where(p => p.RegID == regId && p.IsActive).ToList();
                if (newCard.response.IsSuccess == true && RegisterdCreditCard.Count > 0 && RegisterdCreditCard != null)
                {
                    foreach (var creditcard in RegisterdCreditCard)
                    {
                        var CurrentCard = paymentgateway.GetCreditCardInfo(creditcard.CreditID);

                        if (CurrentCard.CARDNO == newCard.CARDNO && newCard.ExpiryDate == CurrentCard.ExpiryDate)
                        {

                            responseCode = ResponseCode.Thecardisalreadyinuse;
                            return CreditCard;
                        }
                    }
                }
                //-------------------------------------------------------------------------------------------------------------------------------------------------
                UserCreditCard credit = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == regId && p.IsActive /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                int currentCreditCardId = credit != null ? credit.CreditID : -99;

                var paymentresponse = paymentgateway.RegisterCreditCardWithVerification(currentCreditCardId, ALIAS, "-1", "", customerName, "", userReg.Email, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + BookedNumber, userReg.AccountNumber, ChannelID);
                LPLogger.Information("STATUS=" + paymentresponse.STATUS ?? "STATUS is empty,error=" + paymentresponse.NCERRORPLUS ?? string.Empty);
                var servicePayment = new ServicePayment
                {
                    PaymentTransactionId = paymentresponse.PaymentTransactionsID,
                    ServiceId = (int)LP.WSC.Core.Utilites.Services.VerifyCC,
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
                        HttpClientContext.Add("ResponseCode", "PaymentError");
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
                        CreditCardRegistrationResponse creditcard = paymentgateway.GetCreditCardInfo(credit.CreditID);
                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Card_No" + " " + creditcard.CARDNO, customerjourneystatus = customerjourneystatus_CCregistration, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + 0 + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
                        //LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Card_No" + " " + credicard.CARDNO, customerjourneystatus = customerjourneystatus_CCregistration, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        //LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "CreditCard", customerjourneystatus = customerjourneystatus_PaymentMethod, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        responseCode = ResponseCode.Success;
                        CreditCard.OrderID = paymentresponse.orderID;
                        CreditCard.Note = string.Empty;
                        bool IsDefaultForTopUp = false;
                        bool IsDefultforRecurringPayment = false;
                        //-----------------Check if the payment method SupportRecurringPayment--------------------------------------------
                        int CheckSupportRecurringPayment = paymentresponse.CreditCardId != 0 ? paymentgateway.GetCardBlockingById(paymentresponse.CreditCardId) : 2;
                        if (CheckSupportRecurringPayment == 0) SupportRecurringPayment = true;
                        if (credit == null) IsDefaultForTopUp = true;
                        if (credit == null && SupportRecurringPayment) IsDefultforRecurringPayment = true;

                        if (newCard.response.IsSuccess != true)
                        {
                            foreach (var usercreditcard in RegisterdCreditCard)
                            {
                                var CurrentCard = paymentgateway.GetCreditCardInfo(usercreditcard.CreditID);

                                if (CurrentCard.CARDNO == CardInfo.CARDNO && CardInfo.ExpiryDate == CurrentCard.ExpiryDate)
                                {

                                    responseCode = ResponseCode.Thecardisalreadyinuse;
                                    return CreditCard;
                                }
                            }
                        }
                        //-----------------------------------------------------------------------------------------------------------------
                        int _PaymentType = 0;
                        if (CardInfo.CardType != "ApplePay") _PaymentType = (int)ePaymentTypes.CreditCardPayfort;
                        else _PaymentType = (int)ePaymentTypes.ApplePay;
                        UserCreditCard Newcredit = new UserCreditCard
                        {
                            CreditID = paymentresponse.CreditCardId,
                            RegID = regId,
                            IsActive = true,
                            PaymentType = _PaymentType,
                            CreationDate = DateTime.Now,
                            SupportRecurringPayment = SupportRecurringPayment,
                            IsDefaultForTopUp = IsDefaultForTopUp,
                            IsDefultforRecurringPayment = IsDefultforRecurringPayment

                        };

                        db.UserCreditCard.Add(Newcredit);
                        decimal SpendLimit = Convert.ToDecimal(DefaultSpendLimit);
                        paymentgateway.UpdateCardLimit(Newcredit.CreditID, SpendLimit, Core.wsPaymentGateWay.eSetLimitPeriod.MONTHLY);
                        if (credit == null)
                        {
                            db.ChangeSpendingLimitLog.Add(new ChangeSpendingLimitLog() { CardId = Newcredit.CreditID, DateTime = DateTime.Now, RegId = Convert.ToInt32(regid), OldSpendLimit = 0, NewSpendLimit = Convert.ToDecimal(SpendLimit) });
                            db.SaveChanges();
                        }
                        //-----------------------------------------------committed to allowing the user to register multiple Card------------
                        //if (credit != null)
                        //{
                        //    credit.IsActive = false;
                        //    paymentgateway.ReplaceCreditCard(credit.CreditID, Newcredit.CreditID);
                        //    HttpClientContext.Add("ResponseCode", "10");//ReplaceCreditCard 
                        //}
                        //else
                        //{
                        if (userReg.ChannelID.ToUpper() == "DST")
                        {
                            if (number.PromotionID != null)
                                HttpClientContext.Add("ResponseCode", "12");
                            else
                                HttpClientContext.Add("ResponseCode", "11");
                        }
                        //}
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
                        if (newCard.response.IsSuccess != true)
                        {
                            var CardInfo = paymentgateway.GetCreditCardInfo(paymentresponse.CreditCardId);
                            foreach (var usercreditcard in RegisterdCreditCard)
                            {
                                var CurrentCard = paymentgateway.GetCreditCardInfo(usercreditcard.CreditID);

                                if (CurrentCard.CARDNO == CardInfo.CARDNO && CardInfo.ExpiryDate == CurrentCard.ExpiryDate)
                                {

                                    responseCode = ResponseCode.Thecardisalreadyinuse;
                                    return CreditCard;
                                }
                            }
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
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        db.SaveChanges();
                    }
                    CreditCard.Status = paymentresponse.STATUS;
                }

                catch (Exception)
                {
                    responseCode = ResponseCode.FAILED;
                    return CreditCard;
                }
                HttpClientContext.Add("uniqueDeviceId", /*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/(string)HttpClientContext.Get("Virgin-Device-Id"));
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
            using (WSCEntities db = new WSCEntities())
            {
                ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(p => p.PaymentTransactionId == paymentTransactionId);
                if (status == ePaymentStatus.COMPLETED)
                {
                    if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(paymentTransactionId, db))
                    {
                        try
                        {
                            if (servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge)
                            {
                                RechargeAccountBalance.RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance.RechargeAccountBalance();
                                rechargeaccountbalance.ConfirmOneTimeRecharge(servicePayment.PaymentTransactionId ?? 0, orderID, ePaymentStatus.COMPLETED, out responseCode);
                            }
                            using (var pay = new PaymentGateWayAPIs())
                            {
                                var payment = pay.GetPaymentTransactionById(paymentTransactionId);
                                var cardid = pay.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                pay.ConfirmPaymentByOrderId(payment.OrderID);
                                var paymenttransaction = db.ServicePayment.OrderByDescending(p => p.ID).FirstOrDefault(x => x.PaymentTransactionId == payment.ID);
                                Registration user = db.Registration.FirstOrDefault(p => p.ID == (int)paymenttransaction.RegId);
                                if (cardid.ID != 0)
                                {
                                    var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == (int)paymenttransaction.RegId && x.IsActive /*&& x.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                                    //Registration user = db.Registration.FirstOrDefault(p => p.ID == (int)paymenttransaction.RegId);
                                    Booked_Numbers bookednumber = user.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber));
                                    UserSelectedPlan userselectedplan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == servicePayment.RegId);
                                    using (PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs())
                                    {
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
                                            if (userselectedplan != null && (servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.KNetOnboarding))
                                            {
                                                if (userselectedplan.IsPlanPaid == false) { userselectedplan.ServicePaymentId = servicePayment.ID; userselectedplan.IsPlanPaid = true; }
                                                if (bookednumber.ServicePaymentId == null)
                                                    bookednumber.ServicePaymentId = servicePayment.ID;

                                                //------------------------------------Add Payment Serves Id on the Addons Table if the Customer pay for the plan  with the Extra ----------------------
                                                var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == bookednumber.RegId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                                                if (objSingupAddOns != null)
                                                {
                                                    List<UserSelectedAddOnsDetails> objSingupAddOnsDetails = db.UserSelectedAddOnsDetails.Where(x => x.UserSelectedAddOnID == objSingupAddOns.ID).ToList();
                                                    foreach (UserSelectedAddOnsDetails _objSingupAddOnsDetails in objSingupAddOnsDetails)
                                                    {
                                                        if (_objSingupAddOnsDetails.ServesPaymentId == null)
                                                        {

                                                            _objSingupAddOnsDetails.ServesPaymentId = servicePayment.ID;
                                                            objSingupAddOns.ServicePaymentId = servicePayment.ID;
                                                            db.SaveChanges();
                                                        }
                                                        else
                                                        {

                                                            var IspaymentConfirmed = db.ServicePayment.FirstOrDefault(x => x.ID == _objSingupAddOnsDetails.ServesPaymentId && x.PaymentStatus == 4);
                                                            if (IspaymentConfirmed == null)
                                                            {
                                                                _objSingupAddOnsDetails.ServesPaymentId = servicePayment.ID;
                                                                objSingupAddOns.ServicePaymentId = servicePayment.ID;
                                                                db.SaveChanges();
                                                            }
                                                        }
                                                    }
                                                }

                                                db.SaveChanges();
                                            }
                                            responseCode = 10;
                                        }
                                        else
                                        {

                                            if (servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCC || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment)
                                            {
                                                paymentsManagement.SaveCreditCard_Payfort_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");

                                                Threshold oThreshold = db.Threshold.FirstOrDefault(x => x.CardId == cardid.ID && x.RegId == (int)paymenttransaction.RegId && x.IsActive == 0);
                                                if (oThreshold != null)
                                                {
                                                    oThreshold.IsActive = 1;
                                                    db.SaveChanges();
                                                }
                                            }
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
                                    }

                                    //new chnage for svaed creditcard 
                                    if (IsSavedCardId == false && (servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCC || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment))
                                    {
                                        //double Appversion = Convert.ToDouble(HttpClientContext.Get("AppVersion"));
                                        //if(Appversion!=0 && Appversion <= 2.11) paymentsManagement.SaveCreditCard_Payfort_ForOldVirgin_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");
                                        paymentsManagement.SaveCreditCard_Payfort_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");

                                    }

                                    //mohammad: add Task.Run(() =>
                                    LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = user.CustomerID, description = "Card_No" + " " + cardid.CARDNO, customerjourneystatus = customerjourneystatus_CCregistration, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
                                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = user.CustomerID, description = "CreditCard", customerjourneystatus = customerjourneystatus_PaymentMethod, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = user.CustomerID, description = "Amount paid" + servicePayment.Amount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));


                                    if (user != null)
                                    {
                                        user.IsSubscribed = true;
                                        Booked_Numbers bookednumbers = db.Booked_Numbers.FirstOrDefault(c => c.RegId == (int)paymenttransaction.RegId && c.ReservationStatus == 3 && c.BookingStatus == 1);
                                        if (bookednumbers != null)
                                        {
                                            var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == paymenttransaction.RegId && x.IsActive && x.PaymentType == 1);
                                            using (POPlanServices client = new POPlanServices())
                                            {
                                                //mohammad: add Task.Run(() =>
                                                Core.POPlanServices.ResultCode resultCode;
                                                client.UpdateCustomerInfo(new SRECustomerInfo() { Email = user.Email, CardId = usercredit.CreditID/*, ProductCode = client.GetProductCode(user.ID)*/, MSISDN = bookednumber?.BookedNumber }, out resultCode);
                                                // planservices.ForceRetryActivateServices(bookednumbers.BookedNumber, usercredit.CreditID);
                                            }
                                        }
                                    }
                                    #region ---------Home screen Notification for CC Expire----------



                                    #endregion ---------Home screen Notification for CC Expire----------
                                    db.SaveChanges();
                                }
                                else
                                {
                                    CCRegistrationSacleCompletion(servicePayment, user.ChannelID.ToUpper());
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
        public bool ConfirmUIPaymentAsync(string orderId, string status, int regId, out int responseCode, out string paidNumber)
        {
            paidNumber = null;
            bool WithoutCountryCode = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["WithoutCountryCode"] ?? "false");

            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            System.Threading.Thread.Sleep(ConfirmSleep);
            var Response = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            responseCode = 8;
            using (WSCEntities db = new WSCEntities())
            {
                if (Response?.ID != 0)
                {
                    bool IsEligibileCheck;

                    IsEligibileCheck = true;
                    if (IsEligibileCheck)
                    {
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC || p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || p.ServiceId == (int)Core.Utilites.Services.Onboarding || p.ServiceId == (int)Core.Utilites.Services.KNetOnboarding) && p.OrderID == orderId);
                        if (servicePayment != null && servicePayment.PaymentTransactionId != 0 /*&& !servicePayment.IsServiceDelivered==true*/) //Ask Adham
                        {
                            bool result = ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderId, ePaymentStatus.COMPLETED, out responseCode);

                            Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);

                            if (result && IseNET)
                            {
                                var user = db.Registration.FirstOrDefault(x => x.ID == servicePayment.RegId);
                                //var number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicePayment.RegId && x.ServicePaymentId == servicePayment.ID);
                                var number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicePayment.RegId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.BookingStatus == 0 /*&& x.ServicePaymentId == servicePayment.ID*/);

                                //if (number.IsMNP)
                                //{
                                using (var pay = new PaymentGateWayAPIs())
                                {
                                    var paymentTransactions = pay.GetPaymentTransactionsAllStatusesWithDetailsByUID(user.AccountNumber, servicePayment.CreationDate.AddMinutes(-10), servicePayment.CreationDate.AddMinutes(30));
                                    var transaction = paymentTransactions.FirstOrDefault(x => x.paymentTransactionID == servicePayment.PaymentTransactionId);
                                    if (transaction != null)
                                    {
                                        if (number.IsMNP)
                                        {
                                            var payment = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == LP.WSC.Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding);

                                            if (payment != null)
                                            {
                                                var amount = payment.Amount;
                                                if (amount > 0)
                                                {
                                                    //string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                                    //var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));

                                                    //Dictionary<string, string> dict = new Dictionary<string, string>();
                                                    //foreach (var item in prefixesList)
                                                    //{
                                                    //    dict.Add(item[0], item[1]);
                                                    //}

                                                    string MSISDNWithoutCountry = number.BookedNumber;

                                                    if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                                    {
                                                        MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                                    }

                                                    List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                                    var donor = donorsList.FirstOrDefault(x => x.CompanyName == number.MNP_Details.Operator);//.FirstOrDefault(x => x.CompanyName == dict[number.BookedNumber[3].ToString()]);

                                                    eNETAccountVerificationResponse accountVerification = eNetWrapper.AccountVerification(new eNETAccountVerificationRequest { MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId.ToString() });
                                                    if (accountVerification.MobileType == "PostPaid")
                                                    {
                                                        if (accountVerification.CurrentBalance < Convert.ToDouble(System.Configuration.ConfigurationManager.AppSettings["OutstandingValue"]))
                                                            accountVerification.CurrentBalance = 0;

                                                        if (accountVerification.CurrentBalance > 0)
                                                        {
                                                            string transactionId = eNetWrapper.TransactionInitial(new eNETTransactionInitialRequest() { Amount = amount, MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId });
                                                            if (!string.IsNullOrEmpty(transactionId))
                                                                eNetWrapper.TransactionConfirmation(new eNETTransactionConfirmationRequest() { TransactionId = transactionId });
                                                        }
                                                    }

                                                }

                                            }
                                        }

                                        //------------Ckeck the Paid PlanId's --------------------------

                                        if (_checkSubscriptionTypeIDs)
                                        {
                                            UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == servicePayment.RegId);
                                            if (userSelectedPlan != null)
                                            {
                                                string paymentPlanIds = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION)?.ExtraDetails ?? null;
                                                if (paymentPlanIds != null && userSelectedPlan.SubscriptionTypeIDs != paymentPlanIds)
                                                {
                                                    userSelectedPlan.SubscriptionTypeIDs = paymentPlanIds;
                                                    db.SaveChanges();
                                                }
                                            }
                                        }
                                        //------------------------------------------------------------

                                        //-----------Get The Number from transaction------------------
                                        //paidNumber = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING || x.ServiceType == Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER).ExtraDetails;
                                        //------------------------------------------------------------
                                    }
                                }
                                //}
                            }
                        }

                        HttpClientContext.Add("ResponseCode", responseCode.ToString());

                        responseCode = 0;

                        Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.ServicePaymentId == servicePayment.ID);

                        HttpClientContext.Add("Amount", servicePayment.Amount.ToString());
                        if (bookednumber != null)
                        {
                            HttpClientContext.Add("VanityLevel", bookednumber.VanityLevels.Description);
                            if (WithoutCountryCode)
                                HttpClientContext.Add("MSISDN", bookednumber.BookedNumber.Remove(0, 3));
                            else
                                HttpClientContext.Add("MSISDN", bookednumber.BookedNumber);

                            if (bookednumber.ReservationStatus == (int)ReservationType.commit)
                                HttpClientContext.Add("ResponseCode", "DuplicateNotification");
                        }
                        else
                        {
                            HttpClientContext.Add("ResponseCode", "DuplicateNotification");  //Ask Adham  HttpClientContext.Add("ResponseCode", "FaildNotification");
                        }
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
                    if (!string.IsNullOrWhiteSpace(Response?.Acquirer_Response_Code))
                    {

                        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(Response.Acquirer_Response_Code);
                        if (Response.Acquirer_Response_Code == "00")
                        {
                            ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC || p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || p.ServiceId == (int)Core.Utilites.Services.Onboarding || p.ServiceId == (int)Core.Utilites.Services.KNetOnboarding) && p.OrderID == orderId);
                            if (servicePayment != null && servicePayment.PaymentTransactionId != 0 /*&& !servicePayment.IsServiceDelivered==true*/) //Ask Adham
                            {
                                ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderId, ePaymentStatus.COMPLETED, out responseCode);
                            }

                            Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.ServicePaymentId == servicePayment.ID);

                            HttpClientContext.Add("Amount", servicePayment.Amount.ToString());
                            if (bookednumber != null)
                            {
                                HttpClientContext.Add("VanityLevel", bookednumber.VanityLevels.Description);
                                if (WithoutCountryCode)
                                    HttpClientContext.Add("MSISDN", bookednumber.BookedNumber.Remove(0, 3));
                                else
                                    HttpClientContext.Add("MSISDN", bookednumber.BookedNumber);

                                if (bookednumber.ReservationStatus == (int)ReservationType.commit)
                                    HttpClientContext.Add("ResponseCode", "DuplicateNotification");
                            }
                            else
                            {
                                HttpClientContext.Add("ResponseCode", "DuplicateNotification");  //Ask Adham  HttpClientContext.Add("ResponseCode", "FaildNotification");
                            }

                            return true;
                        }
                        else
                        {
                            responseCode = -30;
                            return false;
                        }
                    }
                    else
                    {
                        if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds || Convert.ToInt32(status) == 3029)
                        {
                            responseCode = -10;
                            HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                            return false;
                        }
                        else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                            return false;
                        }
                        else
                        {
                            responseCode = -30;
                            return Response.response.IsSuccess;
                        }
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
                using (POPlanServices POPlanServices = new POPlanServices())
                {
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
                                ExpiryDate = ExpiryDate.ToWSCFormat(),// CreditCardExpiryFormat(ExpiryDate),
                                CARDNO = creditCard.CARDNO,
                                CardType = creditCard.CardType,
                                SupportRecurringPayment = POPlanServices.IsCardPriority(POPlanServices.GetProductCode(regId)) ? creditCard.CreditCardBlockedMethodID != 0 ? false : true : false,
                            };
                        }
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

            string cardDetails = card_number + "|" + expiry_date.ToString("MM/yy", CultureInfo.InvariantCulture);
            List<string> WhiteListedEmailCreditCardList = WhiteListedEmailCreditCard.ToStringList();
            foreach (string item in WhiteListedEmailCreditCardList)
            {
                if (item == cardDetails)
                {
                    return true;
                }
            }
            if (!Convert.ToBoolean(IsEligibileFlag))
            {
                return true;
            }
            using (PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs())
            {
                int count = 0;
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
        }
        /// <summary>
        /// Get Plan Price
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="planIds"></param>
        /// <returns></returns>
        private decimal GetPlanPrice(int regId, List<Core.POPlanServices.Service> services, string email, string crmAccountNumber, out List<int> planIds)
        {
            PlanPrice planPrice = null;
            POPlanServices POPlanServices = new POPlanServices();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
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
                        if (service != null && service.ServiceType == Core.POPlanServices.eServiceType.DATA_SOCIAL)
                        {
                            IsSocial = true;
                            break;
                        }
                    }
                    //if (bookednumber != null && bookednumber.PromotionID != null && (!IsSocial || (IsSocial && bookednumber.PromoCode.PromoDiscount.DiscountTypeID != (int)DataContact.RegisterCCWVerify.PromoDiscountType.AmountDiscount)))
                    //{
                    //    PromoCode promocode = db.PromoCode.FirstOrDefault(x => x.Code == bookednumber.PromoCode.Code && x.Status == 1 && x.ExpiryDate >= DateTime.Now);
                    //    planPrice = POPlanServices.GetPackagePrice(new Core.POPlanServices.SubscribeRequest { ServiceIds = userselectedplan.SubscriptionTypeIDs.ToIntegerList(), Promotion = new PromotionRequest { PromotionId = (int)promocode?.PromoDiscount?.PricingEquationID }, CustomerInfo = new SRECustomerInfo() { MSISDN = bookednumber.BookedNumber, ProductCode = POPlanServices.GetProductCode(regId), Email = email, UID = crmAccountNumber }, paymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard }, out resultCode);
                    //}
                    //else
                    //{
                    planPrice = POPlanServices.GetPackagePrice(new Core.POPlanServices.SubscribeRequest { ServiceIds = userselectedplan.SubscriptionTypeIDs.ToIntegerList(), CustomerInfo = new SRECustomerInfo() { MSISDN = bookednumber.BookedNumber, ProductCode = POPlanServices.GetProductCode(regId), Email = email, UID = crmAccountNumber }, paymentMethod = Core.POPlanServices.ePaymentMethod.CreditCard }, true, out resultCode);
                    //}
                }
            }
            return planPrice.NetCost;
        }
        //private Core.PlanServices.Promotion GetPromotionEquation(PromoDiscount promoDiscount, int regId)
        //{
        //    Core.POPlanServices.ResultCode resultCode;
        //    PromotionBenefit promotionBenefit;
        //    Core.PlanServices.Promotion promotion = new Core.PlanServices.Promotion();
        //    using (POPlanServices client = new POPlanServices())
        //    {
        //        promotionBenefit = client.CheckAbilityForPromotion(client.GetProductCode(regId), (int)promoDiscount.PricingEquationID, string.Empty, new List<int>(), out resultCode);
        //        if (promotionBenefit != null)
        //        {
        //            if (resultCode.ErrorCode == "000")
        //            {
        //                promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
        //                promotion.Value = Convert.ToInt32(promotionBenefit.DiscountAmount);
        //            }
        //        }
        //        else
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //        }
        //    }
        //    return promotion;
        //}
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
                    //new chnage for svaed creditcard 
                    bool savedCard = db.UserCreditCard.Any(x => x.RegID == servicePayment.RegId);
                    if (savedCard == true || savedCard == false)
                    {
                        if (userselectedplan != null && (servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.KNetOnboarding))
                        {
                            if (userselectedplan.IsPlanPaid == false) { userselectedplan.ServicePaymentId = servicePayment.ID; userselectedplan.IsPlanPaid = true; }
                            //------------------------------------Add Payment Serves Id on the Addons Table if the Customer pay for the plan  with the Extra ----------------------
                            var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == userselectedplan.RegId && p.ProcessID == 1 && p.StatusId == 1).OrderByDescending(p => p.CreationDate).FirstOrDefault();
                            if (objSingupAddOns != null)
                            {
                                List<UserSelectedAddOnsDetails> objSingupAddOnsDetails = db.UserSelectedAddOnsDetails.Where(x => x.UserSelectedAddOnID == objSingupAddOns.ID).ToList();
                                foreach (UserSelectedAddOnsDetails _objSingupAddOnsDetails in objSingupAddOnsDetails)
                                {
                                    if (_objSingupAddOnsDetails.ServesPaymentId == null)
                                    {

                                        _objSingupAddOnsDetails.ServesPaymentId = servicePayment.ID;
                                        objSingupAddOns.ServicePaymentId = servicePayment.ID;
                                        db.SaveChanges();
                                    }
                                    else
                                    {

                                        var IspaymentConfirmed = db.ServicePayment.FirstOrDefault(x => x.ID == _objSingupAddOnsDetails.ServesPaymentId && x.PaymentStatus == 4);
                                        if (IspaymentConfirmed == null)
                                        {
                                            _objSingupAddOnsDetails.ServesPaymentId = servicePayment.ID;
                                            objSingupAddOns.ServicePaymentId = servicePayment.ID;
                                            db.SaveChanges();
                                        }
                                    }
                                }
                            }
                            //---------------------------------------------------------------------------------------------------------------------------------------------------------

                            db.SaveChanges();
                        }
                        Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicePayment.RegId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)ReservationType.commitToChangeNumber));
                        if (bookednumber != null)
                        {
                            if (bookednumber.ServicePaymentId == null)
                                bookednumber.ServicePaymentId = servicePayment.ID;
                            db.SaveChanges();
                            if (bookednumber.ReservationStatus == (int)ReservationType.initial && ActivationCompletion)
                            {
                                //to handling issue from front end
                                //CommonUtilites.commitReservation(bookednumber);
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









        public bool ConfirmOnlinePaymentTransaction(string orderId, string status, out int responseCode)
        {
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();
            CreditCardRegistrationResponse result = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            if (result.ID != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.OrderID == orderId);

                    if (servicepayment != null)
                    {
                        servicepayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed;
                        db.SaveChanges();
                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge || servicepayment.ServiceId == (int)Core.Utilites.Services.TopUp || servicepayment.ServiceId == (int)Core.Utilites.Services.QuickRecharge)
                            ConfirmOneTimeRecharge(servicepayment.PaymentTransactionId ?? 0, orderId, ePaymentStatus.COMPLETED, out responseCode);

                        if (servicepayment.ServiceId == (int)Core.Utilites.Services.EsimPayment)
                        {
                            Registration userRegistration = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId);
                            parameterList = new List<EventParam>();
                            parameterList.Add(new EventParam() { Name = "RT7_NET_PRICE", Value = servicepayment.Amount.ToString() }); ;
                            parameterList.Add(new EventParam() { Name = "MSISDN", Value = servicepayment.MSISDN });

                            notification.CallNotification("CreditCard/PayForEsimApplePay", userRegistration.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

                        }
                    }
                }
                responseCode = 0;
                return true;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(result?.Acquirer_Response_Code))
                {

                    if (result?.Acquirer_Response_Code != "00")
                    {
                        responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(result.Acquirer_Response_Code);
                        return false;
                    }
                    else
                    {
                        responseCode = 0;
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
                    return false;
                }

            }
        }


        public bool UpdateServiceAndConfirmDeliveryOnlinePayment(int paymentTransactionId, V2.API.ExternalApis.ServiceStatus status)
        {
            using (V2.API.ExternalApis.SCExternalApisClient client = new V2.API.ExternalApis.SCExternalApisClient())
            {
                client.UpdateServiceStatusAsync(new V2.API.ExternalApis.ServiceStatusObj { status = status, transactionID = paymentTransactionId });
            }
            return true;
        }

        public bool ConfirmOneTimeRecharge(int paymentTransactionId, string orderID, ePaymentStatus status, out int responseCode)
        {
            bool result = false;
            responseCode = 1;
            string comment = string.Empty;
            PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    ServicePayment servicepayment = db.ServicePayment.FirstOrDefault(x => x.PaymentTransactionId == paymentTransactionId);
                    PostEventData postEventData = new PostEventData();
                    if (status == ePaymentStatus.COMPLETED)
                    {
                        if (servicepayment != null)
                        {
                            if (!servicepayment.IsServiceDelivered)
                            {
                                var payment = paymentgateway.GetPaymentTransactionById(paymentTransactionId);
                                Registration userReg = db.Registration.FirstOrDefault(x => x.ID == servicepayment.RegId && x.IsActive);
                                paymentgateway.ConfirmPaymentByOrderId(payment.OrderID);
                                var cardInfo = paymentgateway.GetSavedCard(payment.CardALIAS, eCardBy.Alias);
                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + servicepayment.PAYID;
                                if (responseCode == 0)
                                {
                                    UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, V2.API.ExternalApis.ServiceStatus.Success);

                                }
                                else
                                {
                                    responseCode = -1;
                                    UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, V2.API.ExternalApis.ServiceStatus.FailedPermanently);
                                    return false;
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

                        var oneTimeRechargeByCardLog = db.OneTimeRechargeByCardLog.FirstOrDefault(x => x.ServicePaymentId == servicepayment.ID);
                        if (oneTimeRechargeByCardLog != null)
                            oneTimeRechargeByCardLog.Status = (int)RechargServiceStatus.Failed;
                        db.SaveChanges();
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


    }
}


