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
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Threading.Tasks;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.Micro.Family.DataContract.PaymentManagement;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using System.Web.UI;
using LP.WSC.Micro.DataContract.MNP;

namespace LP.WSC.Micro.RegisterCCWVerify.API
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
        private string CRMOnboardingPayment = System.Configuration.ConfigurationManager.AppSettings[" CRMOnboardingPayment"];
        private static string _eSBSubscriberURL = ConfigurationManager.AppSettings["ESBSubscriberURL"];
        private static int CheckOldPaymentperiod = Convert.ToInt16(ConfigurationManager.AppSettings["CheckOldPaymentperiod"]);
        private int MaximumAllowedWalletAmount = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAllowedWalletAmount"]);
        private int _maximumAmountAllowedForOfflinePayment = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumAmountAllowedForOfflinePayment"] ?? "200");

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
            string ChannelID = /*System.ServiceModel.1.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/(string)HttpClientContext.Get("ChannelID") ?? "Web";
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
                List<UserCreditCard> RegisterdCreditCard = db.UserCreditCard.Where(p => p.RegID == regId && p.IsActive && p.CreditID != 0).ToList();
                //if (newCard.response.IsSuccess == true && RegisterdCreditCard.Count > 0 && RegisterdCreditCard != null)
                //{
                //    foreach (var creditcard in RegisterdCreditCard)
                //    {
                //        var CurrentCard = paymentgateway.GetCreditCardInfo(creditcard.CreditID);

                //        if (CurrentCard.CARDNO == newCard.CARDNO && newCard.ExpiryDate == CurrentCard.ExpiryDate)
                //        {

                //            responseCode = ResponseCode.Thecardisalreadyinuse;
                //            return CreditCard;
                //        }
                //    }
                //}
                //-------------------------------------------------------------------------------------------------------------------------------------------------
                UserCreditCard credit = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == regId && p.IsActive && p.CreditID != 0 /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                int currentCreditCardId = credit != null ? credit.CreditID : -99;
                string brand = HttpClientContext.Get("Virgin-Brand")??"";
                if (brand.ToLower() == "friendi-web")
                {
                    ChannelID = brand.ToLower();
                }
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
                    if ((Convert.ToInt32(paymentresponse.STATUS) == 0) || (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0")))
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
        public RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS, string CVV, string customerName, int regId, out ResponseCode responseCode)
        {
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            customerName = HttpUtility.UrlDecode(customerName);
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Booked_Numbers initialToChangeNumber = null;
            POPlanServices planServices = new POPlanServices();
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------------block Payment if the customer Ask for delivery 
                if (BlockPaymentAfterDelivery)
                {
                    bool IsTripCompleted = false;
                    DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                    DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {

                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                        {
                            int DeliveryOperation = 0;
                            try
                            {
                                IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
                                tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);

                                if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED" && tripInfo.status != "TRIP_ENDED")
                                {

                                    responseCode = ResponseCode.youcantpaywhilethedeliveryrequestinprogress;
                                    return CreditCard;
                                }
                            }
                            catch (Exception ex)
                            {
                                delivery = null;
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                            }


                        }
                    }
                }
                //----------------------------------------------------------------------------
                try
                {
                    //----------------------Check for Anouther Payment For done For The Same Type ------------------------------
                    ServicePayment oldPayment = db.ServicePayment.FirstOrDefault(x => x.RegId == regId && x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment);
                    if (oldPayment != null)
                    {
                        if (oldPayment.IsServiceDelivered == true && oldPayment.IsConfirmed == true && oldPayment.CreationDate.AddMinutes(CheckOldPaymentperiod) > DateTime.Now)
                        {
                            responseCode = ResponseCode.ThereIsASuccessPaymentForthisUser;
                            return CreditCard;
                        }

                        if (oldPayment.IsServiceDelivered != true && oldPayment.IsConfirmed != true && (oldPayment.PaymentTransactionId != 0 && oldPayment.PaymentTransactionId != null))
                        {
                            var pay = new PaymentGateWayAPIs();
                            var payment = pay.GetPaymentTransactionById(oldPayment.PaymentTransactionId ?? 0);

                            if (payment.StatusID == 3)
                            {
                                responseCode = ResponseCode.ThereIsAPendingPaymentforthisUser;
                                return CreditCard;

                            }
                            else if (payment.StatusID == 4)
                            {
                                ConfiermPaymentAndCommitNumber(oldPayment.PaymentTransactionId ?? 0, oldPayment.OrderID, ePaymentStatus.COMPLETED);
                                responseCode = ResponseCode.ThereIsASuccessPaymentForthisUser;
                                return CreditCard;
                            }

                        }
                    }

                    //----------------------------------------------------------------------------------------------------------
                    CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    if (number != null)
                    {
                        initialToChangeNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    }
                    else
                    {
                        responseCode = ResponseCode.NoReservedNumber;
                        return CreditCard;
                    }
                    if (db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive))
                    {
                        responseCode = ResponseCode.YourCreditCardAlreadyRegistered;
                        return CreditCard;
                    }
                    if (number != null)
                    {
                        if (initialToChangeNumber == null)
                            number.BookingExpiryDate = number.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        else
                            initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        db.SaveChanges();
                    }
                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    bool isPlanPaid = Convert.ToBoolean(planServices.GetProductByCode(Convert.ToInt32(number?.Registration.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x?.Key?.ToLower() == Core.Utilites.FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value);

                    string plansList = string.Empty;

                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }

                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], RestSharp.Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddParameter("deliveryMethod", null);
                    request.AddParameter("isIncludePromotion", true);

                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);

                    response = client.Execute(request);
                    var summaryResponse = JsonConvert.DeserializeObject<ConfirmationResponse>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = summaryResponse.TotalAmountVatIncluded;
                        isPlansSelected = summaryResponse.SavedPlans.Count() > 0 && summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                        if (summaryResponse.SavedPlans.Count > 0)
                        {
                            plansList = summaryResponse.NumberDetails.Cateogry;
                            plansList += "-" + string.Join("-", summaryResponse.SavedPlans[0].Plans.Select(p => p.Name).ToList());
                        }

                        if (summaryResponse.AdvancePayment == 0 && summaryResponse.SavedPlans != null && summaryResponse.SavedPlans.Count > 0)
                        {
                            decimal planCost = (decimal)summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                            decimal planFinalCost = Math.Round(planCost, 3); // Chaange for KWT
                            decimal plansVATAmount = Math.Round((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal plansCostVatIncluded = Math.Round((planFinalCost + plansVATAmount), 3); // Chaange for KWT

                            if (plansCostVatIncluded > 0)
                            {
                                string plansListId = string.Join(",", summaryResponse.SavedPlans[0].Plans.Select(p => p.ID).ToList());
                                lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = plansListId });
                            }

                        }
                        if (summaryResponse.Extras != null && summaryResponse.Extras.Count > 0)
                        {
                            decimal ExtrasCost = (decimal)summaryResponse.Extras.Sum(p => p.Price);
                            decimal ExtrasFinalCost = Math.Round(ExtrasCost, 3); // Chaange for KWT
                            decimal ExtrasVATAmount = Math.Round((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal ExtrasCostVatIncluded = Math.Round((ExtrasFinalCost + ExtrasVATAmount), 3); // Chaange for KWT

                            lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        }

                        decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.DiscountedPrice; //: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
                        decimal NumberFinalCost = Math.Round(NumberCost, 3); // Chaange for KWT
                        decimal NumberVATAmount = Math.Round((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                        decimal NumberCostVatIncluded = Math.Round((NumberFinalCost + NumberVATAmount), 3); // Chaange for KWT

                        if (NumberCostVatIncluded > 0)
                            lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                        decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
                        if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
                        decimal SIMFinalCost = Math.Round(SIMCost, 3); // Chaange for KWT
                        decimal SIMVATAmount = Math.Round((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                        decimal SIMCostVatIncluded = Math.Round((SIMFinalCost + SIMVATAmount), 3); // Chaange for KWT
                        if (SIMCostVatIncluded > 0)
                            lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                        if (summaryResponse.Deposit != 0)
                            lstpayment.Add(new PaymentItem() { Amount = summaryResponse.Deposit, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });

                        if (summaryResponse.AdvancePayment != 0)
                            lstpayment.Add(new PaymentItem() { Amount = summaryResponse.AdvancePayment, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });
                    }

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return CreditCard;
                    }
                    int currentCreditCardId = -99;
                    UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                    if (credit != null)
                    {
                        currentCreditCardId = credit.CreditID;
                    }

                    if (paymentAmount <= 0 || isPlanPaid)
                        return RegisterCCWVerificationPayFort(regId.ToString(), ALIAS, customerName, out responseCode);
                    else
                        paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", customerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + plansList, lstpayment.ToArray(), userReg.AccountNumber, ChannelID);
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,

                        ServiceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = paymentAmount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();

                    if (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                    {

                        // call Confirm Payment 

                        IRestResponse Response = null;
                        RestClient ConfirmClient = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseConfirmURL"]);
                        RestRequest ConfirmRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmRegistrationAndCommitNumberApiURL"], Method.POST);

                        ConfirmRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        ConfirmRequest.AddHeader("Channelid", ChannelID);
                        ConfirmRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        ConfirmRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        ConfirmRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        ConfirmRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        ConfirmRequest.AddHeader("Virgin-Device-Id", DeviceID);
                        ConfirmRequest.AddParameter("orderId", paymentresponse.OrderId, ParameterType.QueryString);
                        ConfirmRequest.AddParameter("status", paymentresponse.Status, ParameterType.QueryString);
                        ConfirmRequest.AddParameter("bookingCode", number.NumberBookingCode, ParameterType.QueryString);


                        Response = ConfirmClient.Execute(ConfirmRequest);
                        var ConfirmResponse = JsonConvert.DeserializeObject<ConfirmRegisterCreditCardWithVerificationResult>(response.Content);

                        if (ConfirmResponse.Response.Code == 0)
                        {
                            responseCode = ResponseCode.Success;

                            Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                            return CreditCard;
                        }
                        else
                        {

                            CreditCard.Response.Code = ConfirmResponse.Response.Code;
                            CreditCard.Response.ErrorMessage = ConfirmResponse.Response.ErrorMessage;
                            CreditCard.Response.IsSuccess = false;
                            responseCode = 0;
                            return CreditCard;
                        }
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        responseCode = 0;


                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Status = "2";
                        db.SaveChanges();
                        responseCode = ResponseCode.WaitingPaymentIdentification;
                        try
                        {

                            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "Waiting Payment Identification.", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

                        };
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.Thecardisalreadyinuse;


                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "The card is already in use", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                        return CreditCard;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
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

            using (WSCEntities db = new WSCEntities())
            {
                ServicePayment servicePayment = db.ServicePayment.FirstOrDefault(p => p.PaymentTransactionId == paymentTransactionId);
                if (status == ePaymentStatus.COMPLETED && servicePayment.IsServiceDelivered != true)
                {
                    if (paymentsManagement.ConfirmPaymentByPaymentTransactionId(paymentTransactionId, db))
                    {
                        try
                        {
                            if (servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge /*|| servicePayment.ServiceId == (int)Core.Utilites.Services.OneTimeRecharge*/)
                            {
                                RechargeAccountBalance.RechargeAccountBalance rechargeaccountbalance = new RechargeAccountBalance.RechargeAccountBalance();
                                rechargeaccountbalance.ConfirmOneTimeRecharge(servicePayment.PaymentTransactionId ?? 0, orderID, ePaymentStatus.COMPLETED, out responseCode);
                            }
                            using (var pay = new PaymentGateWayAPIs())
                            {
                                var payment = pay.GetPaymentTransactionById(paymentTransactionId);
                                var cardid = pay.GetSavedCard(paymentTransactionId.ToString(), eCardBy.PaymentTransactionId);
                                pay.ConfirmPaymentByOrderId(payment.OrderID);
                                var paymenttransaction = db.ServicePayment.OrderByDescending(p => p.ID).FirstOrDefault(x => x.PaymentTransactionId == payment.ID);
                                Registration user = db.Registration.FirstOrDefault(p => p.ID == (int)paymenttransaction.RegId);
                                if (cardid.ID != 0)
                                {
                                    var oldCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == (int)paymenttransaction.RegId && x.IsActive /*&& x.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                                    //Registration user = db.Registration.FirstOrDefault(p => p.ID == (int)paymenttransaction.RegId);
                                    Booked_Numbers bookednumber = user.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == 10 || x.ReservationStatus == 15));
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
                                                if (userselectedplan.IsPlanPaid == false)
                                                {
                                                    userselectedplan.ServicePaymentId = servicePayment.ID;
                                                    userselectedplan.IsPlanPaid = true;
                                                }
                                                bookednumber.ServicePaymentId = servicePayment.ID;

                                                //------------------------------------Add Payment Serves Id on the Addons Table if the Customer pay for the plan  with the Extra ----------------------
                                                var objSingupAddOns = db.UserSelectedAddOns.Where(p => p.RegID == bookednumber.RegId && (p.ProcessID == 1 || p.ProcessID == 3) && p.StatusId == 1).OrderByDescending(p => p.CreationDate).ToList();
                                                if (objSingupAddOns != null)
                                                {
                                                    foreach (var _objSingupAddOns in objSingupAddOns)
                                                    {
                                                        List<UserSelectedAddOnsDetails> objSingupAddOnsDetails = db.UserSelectedAddOnsDetails.Where(x => x.UserSelectedAddOnID == _objSingupAddOns.ID).ToList();
                                                        foreach (UserSelectedAddOnsDetails _objSingupAddOnsDetails in objSingupAddOnsDetails)
                                                        {
                                                            if (_objSingupAddOnsDetails.ServesPaymentId == null)
                                                            {

                                                                _objSingupAddOnsDetails.ServesPaymentId = servicePayment.ID;
                                                                _objSingupAddOns.ServicePaymentId = servicePayment.ID;
                                                                db.SaveChanges();
                                                            }
                                                            else
                                                            {

                                                                var IspaymentConfirmed = db.ServicePayment.FirstOrDefault(x => x.ID == _objSingupAddOnsDetails.ServesPaymentId && x.PaymentStatus == 4);
                                                                if (IspaymentConfirmed == null)
                                                                {
                                                                    _objSingupAddOnsDetails.ServesPaymentId = servicePayment.ID;
                                                                    _objSingupAddOns.ServicePaymentId = servicePayment.ID;
                                                                    db.SaveChanges();
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //---------------------------------------------------------------------------------------------------------------------------------------------------------

                                                //try
                                                //{
                                                //    NotificationEngine notification = new NotificationEngine();
                                                //    List<EventParam> parameterList = new List<EventParam>();



                                                //    parameterList = new List<EventParam>();
                                                //    parameterList.Add(new EventParam() { Name = "Amount", Value = servicePayment.Amount.ToString() });
                                                //    parameterList.Add(new EventParam() { Name = "VanityLevel", Value = bookednumber.VanityLevels.Description });
                                                //    parameterList.Add(new EventParam() { Name = "MSISDN", Value = bookednumber.BookedNumber });



                                                //    notification.CallNotification("CreditCard/ConfirmRegistrationPayFort", bookednumber.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                                //}
                                                //catch (Exception ex)
                                                //{
                                                //    LP.WSC.Core.Logs.Logs.Error(ex, "NEMRegisterCardWithRecharge");



                                                //};
                                                db.SaveChanges();
                                            }
                                            responseCode = 10;
                                        }
                                        else
                                        {
                                            //double Appversion = Convert.ToDouble(HttpClientContext.Get("AppVersion"));
                                            //if (Appversion != 0 && Appversion <= 2.11) paymentsManagement.SaveCreditCard_Payfort_ForOldVirgin_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");

                                            //new chnage for svaed creditcard 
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

                                    //try
                                    //{
                                    //    NotificationEngine notification = new NotificationEngine();
                                    //    List<EventParam> parameterList = new List<EventParam>();



                                    //    parameterList = new List<EventParam>();
                                    //    parameterList.Add(new EventParam() { Name = "Amount", Value = servicePayment.Amount.ToString() });
                                    //    parameterList.Add(new EventParam() { Name = "VanityLevel", Value = bookednumber.VanityLevels.Description });
                                    //    parameterList.Add(new EventParam() { Name = "MSISDN", Value = bookednumber.BookedNumber });



                                    //    notification.CallNotification("CreditCard/ConfirmRegistrationPayFort", bookednumber.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                                    //}
                                    //catch (Exception ex)
                                    //{
                                    //    LP.WSC.Core.Logs.Logs.Error(ex, "NEMRegisterCardWithRecharge");



                                    //};
                                    #endregion ---------Home screen Notification for CC Expire----------
                                    db.SaveChanges();



                                }
                                else
                                {
                                    CCRegistrationSacleCompletion(servicePayment, user.ChannelID.ToUpper());
                                }
                            }
                            paymentsManagement.UpdateserviceDelivery(paymentTransactionId, db);

                            Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);

                            if (result && IseNET)
                            {
                                var user = db.Registration.FirstOrDefault(x => x.ID == servicePayment.RegId);
                                var number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicePayment.RegId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.BookingStatus == 0 /*&& x.ServicePaymentId == servicePayment.ID*/);

                                if (number != null)
                                {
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
                                                        string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                                        var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));

                                                        Dictionary<string, string> dict = new Dictionary<string, string>();
                                                        foreach (var item in prefixesList)
                                                        {
                                                            dict.Add(item[0], item[1]);
                                                        }

                                                        string MSISDNWithoutCountry = number.BookedNumber;

                                                        if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                                        {
                                                            MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                                        }

                                                        List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                                        var donor = donorsList.FirstOrDefault(x => x.CompanyName == number.MNP_Details.Operator);
                                                        string transactionId = eNetWrapper.TransactionInitial(new eNETTransactionInitialRequest() { Amount = amount, MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId });
                                                        if (!string.IsNullOrEmpty(transactionId))
                                                            eNetWrapper.TransactionConfirmation(new eNETTransactionConfirmationRequest() { TransactionId = transactionId });
                                                    }

                                                }
                                            }

                                            UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == servicePayment.RegId);
                                            if (userSelectedPlan != null)
                                            {
                                                string paymentPlanIds = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION).ExtraDetails;
                                                if (paymentPlanIds != null && userSelectedPlan.SubscriptionTypeIDs != paymentPlanIds)
                                                {
                                                    userSelectedPlan.SubscriptionTypeIDs = paymentPlanIds;
                                                    db.SaveChanges();
                                                }
                                            }


                                        }
                                    }
                                }
                            }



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
            bool WithoutCountryCode = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["WithoutCountryCode"] ?? "false");
            string paidNumber;
            PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
            System.Threading.Thread.Sleep(ConfirmSleep);
            var Response = paymentGateWayAPIs.ConfirmUIPaymentAsync(orderId, status);
            responseCode = 8;
            using (WSCEntities db = new WSCEntities())
            {
                if (Response?.ID != 0)
                {
                    bool IsEligibileCheck;
                    HttpClientContext.Add("VATApplied", VATApplied);
                    HttpClientContext.Add("Last4DigitCreditCard", Response.CARDNO.Substring(Math.Max(0, Response.CARDNO.Length - 4)));

                    IsEligibileCheck = true;
                    if (IsEligibileCheck)
                    {
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC || p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || p.ServiceId == (int)Core.Utilites.Services.Onboarding || p.ServiceId == (int)Core.Utilites.Services.KNetOnboarding) && p.OrderID == orderId);
                        if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                        {
                            bool result = ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderId, ePaymentStatus.COMPLETED, out responseCode);

                            Boolean IseNET = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IseNET"]);

                            if (result && IseNET)
                            {
                                var user = db.Registration.FirstOrDefault(x => x.ID == servicePayment.RegId);
                                var number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicePayment.RegId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.BookingStatus == 0 /*&& x.ServicePaymentId == servicePayment.ID*/);

                                if (number != null)
                                {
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
                                                        string prefixes = ConfigurationManager.AppSettings["prefixes"].ToString();
                                                        var prefixesList = prefixes.Split(new[] { '|' }).Select(s => s.Split(new[] { ',' }));

                                                        Dictionary<string, string> dict = new Dictionary<string, string>();
                                                        foreach (var item in prefixesList)
                                                        {
                                                            dict.Add(item[0], item[1]);
                                                        }

                                                        string MSISDNWithoutCountry = number.BookedNumber;

                                                        if (MSISDNWithoutCountry.StartsWith(COUNTRY_CODE))
                                                        {
                                                            MSISDNWithoutCountry = MSISDNWithoutCountry.Remove(0, 3);
                                                        }

                                                        List<eNETDonorsResponse> donorsList = eNetWrapper.DonorsList();
                                                        var donor = donorsList.FirstOrDefault(x => x.CompanyName == number.MNP_Details.Operator);

                                                        string transactionId = eNetWrapper.TransactionInitial(new eNETTransactionInitialRequest() { Amount = amount, MSISDN = MSISDNWithoutCountry, DonorId = donor.DonorId });
                                                        if (!string.IsNullOrEmpty(transactionId))
                                                            eNetWrapper.TransactionConfirmation(new eNETTransactionConfirmationRequest() { TransactionId = transactionId });


                                                    }

                                                }
                                            }

                                            //UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == servicePayment.RegId);
                                            //if (userSelectedPlan != null)
                                            //{

                                            //    if (transaction != null && transaction.PaymentItems != null)
                                            //    {
                                            //        string paymentPlanIds = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION).ExtraDetails;
                                            //        if (paymentPlanIds != null && userSelectedPlan.SubscriptionTypeIDs != paymentPlanIds)
                                            //        {
                                            //            userSelectedPlan.SubscriptionTypeIDs = paymentPlanIds;
                                            //            db.SaveChanges();
                                            //        }
                                            //    }
                                            //}

                                            //------------------------------------------------------------

                                            ////-----------Get The Number from transaction------------------
                                            //paidNumber = transaction.PaymentItems.FirstOrDefault(x => x.ServiceType == Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING).ExtraDetails;
                                            //Booked_Numbers currentSelectedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == servicePayment.RegId && x.ReservationStatus == (int)ReservationType.initial);
                                            //if (!string.IsNullOrEmpty(paidNumber) && currentSelectedNumber.BookedNumber != paidNumber)
                                            //{

                                            //    string BookingCode;
                                            //    if (CancelUnpaidNumber(currentSelectedNumber))
                                            //    {
                                            //        if (ReReservePaidNumber(paidNumber, out BookingCode))
                                            //        {

                                            //        }
                                            //    }

                                            //}
                                            //------------------------------------------------------------
                                        }
                                    }
                                }
                            }
                        }

                        //Generat QR Code For Email 
                        HttpClientContext.Add("ResponseCode", responseCode.ToString());

                        //if (!string.IsNullOrWhiteSpace(Response?.Acquirer_Response_Code))
                        //{
                        //    responseCode = paymentGateWayAPIs.AcurierPaymnetResponseCode(Response.Acquirer_Response_Code);
                        //    if (Response.Acquirer_Response_Code == "00")
                        //        return true;
                        //    else
                        //        return false;
                        //}
                        //else
                        //{
                        //    if (Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds || Convert.ToInt32(status) == 3029)
                        //    {
                        //        responseCode = -10;
                        //        HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                        //        return false;
                        //    }
                        //    else if (Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        //    {
                        //        responseCode = -8;
                        //        HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                        //        return false;
                        //    }
                        //    else
                        //    {
                        //        responseCode = -30;
                        //        return Response.response.IsSuccess;
                        //    }
                        //}
                        responseCode = 0;

                        Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.ServicePaymentId == servicePayment.ID);

                        HttpClientContext.Add("Amount", servicePayment.Amount.ToString());
                        if (bookednumber != null)
                        {
                            HttpClientContext.Add("VanityLevel", bookednumber.VanityLevels.Description);
                            if (WithoutCountryCode)
                                HttpClientContext.Add("MSISDN", bookednumber.BookedNumber.Remove(0, 3));
                            else
                                HttpClientContext.Add("MSISDN", bookednumber.BookedNumber);
                        }
                        return Response.response.IsSuccess;
                        //return Response.response.IsSuccess;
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
                            ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC || p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || p.ServiceId == (int)Core.Utilites.Services.Onboarding) && p.OrderID == orderId);
                            if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                            {
                                ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderId, ePaymentStatus.COMPLETED, out responseCode);
                            }

                            Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.ServicePaymentId == servicePayment.ID);

                            HttpClientContext.Add("Amount", servicePayment.Amount.ToString());
                            if (bookednumber != null)
                            {
                                HttpClientContext.Add("VanityLevel", bookednumber.VanityLevels.Description);
                                if (WithoutCountryCode)
                                    HttpClientContext.Add("MSISDN", bookednumber.BookedNumber.Remove(0, 3));
                                else
                                    HttpClientContext.Add("MSISDN", bookednumber.BookedNumber);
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
                            if (userselectedplan.IsPlanPaid == false)
                            {
                                userselectedplan.ServicePaymentId = servicePayment.ID;
                                userselectedplan.IsPlanPaid = true;
                            }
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

                            try
                            {
                                NotificationEngine notification = new NotificationEngine();
                                List<EventParam> parameterList = new List<EventParam>();



                                parameterList = new List<EventParam>();
                                parameterList.Add(new EventParam() { Name = "Amount", Value = servicePayment.Amount.ToString() });
                                parameterList.Add(new EventParam() { Name = "VanityLevel", Value = bookednumber.VanityLevels.Description });
                                parameterList.Add(new EventParam() { Name = "MSISDN", Value = bookednumber.BookedNumber });



                                notification.CallNotification("CreditCard/ConfirmRegistrationPayFort", bookednumber.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, "NEMRegisterCardWithRecharge");



                            };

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

        public RegisterCreditCardWithVerificationResults RegisterCardWithRecharge(string ALIAS, string CVV, string customerName, int regId, out ResponseCode responseCode)
        {
            bool SupportRecurringPayment = false;
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            customerName = HttpUtility.UrlDecode(customerName);
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            Booked_Numbers initialToChangeNumber = null;
            POPlanServices planServices = new POPlanServices();
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                if (BlockPaymentAfterDelivery)
                {
                    bool IsTripCompleted = false;
                    DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                    DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {

                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                        {
                            int DeliveryOperation = 0;
                            try
                            {
                                IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
                                tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);

                                if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED" && tripInfo.status != "TRIP_ENDED")
                                {

                                    responseCode = ResponseCode.youcantpaywhilethedeliveryrequestinprogress;
                                    return CreditCard;
                                }
                            }
                            catch (Exception ex)
                            {
                                delivery = null;
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                            }


                        }
                    }
                }
                try
                {
                    decimal paymentAmount = decimal.Parse(ConfigurationManager.AppSettings["MadaCardRegRecharegAmount"]);
                    //var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    //Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    string BookedNumber = string.Empty;
                    Registration userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    Booked_Numbers number = userReg.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit);
                    if (number != null)
                    {
                        BookedNumber = number.BookedNumber;
                        HttpClientContext.Add("BookedNumber", BookedNumber);
                    }
                    UserCreditCard credit = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == regId && p.IsActive /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                    int currentCreditCardId = credit != null ? credit.CreditID : -99;

                    var lstpayment = new List<PaymentItem>();
                    lstpayment.Add(new PaymentItem() { Amount = paymentAmount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = number.BookedNumber });

                    var paymentgateway = new PaymentGateWayAPIs();
                    var paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", customerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + number.BookedNumber, lstpayment.ToArray(), userReg.AccountNumber, ChannelID);

                    LPLogger.Information("STATUS=" + paymentresponse.Status ?? "STATUS is empty,error=" + paymentresponse.Ncerrorplus ?? string.Empty);
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithRecharge,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = paymentAmount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);

                    var oneTimeRechargeByCardLog = new OneTimeRechargeByCardLog()
                    {
                        ServicePayment = servicePayment,
                        CreationDate = DateTime.Now,
                        Amount = Convert.ToInt16(paymentAmount),
                        MSISDN = number.BookedNumber,
                        Status = 1,
                        CheckPaymentDate = DateTime.Now,
                    };
                    db.OneTimeRechargeByCardLog.Add(oneTimeRechargeByCardLog);

                    db.SaveChanges();


                    if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer) || (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0")))
                    {
                        responseCode = 0;
                        //var CardInfo = paymentgateway.GetCreditCardInfo(paymentresponse.CARD_ID);
                        //if (CardInfo != null)
                        //{
                        //    bool IsEligibileCheck = IsEligibile(CardInfo.CARDNO, DateTime.Parse(CardInfo.ExpiryDate));
                        //    if (IsEligibileCheck == false)
                        //    {
                        //        responseCode = ResponseCode.TheCreditCardIsNotEligibile;
                        //        return new RegisterCreditCardWithVerificationResults();
                        //    }
                        //}
                        paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                        Booked_Numbers bookednumbers = db.Booked_Numbers.FirstOrDefault(c => c.RegId == regId && c.ReservationStatus == 3 && c.BookingStatus == 1);

                        using (POPlanServices client = new POPlanServices())
                        {
                            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                            client.UpdateCustomerInfo(new SRECustomerInfo() { CardId = paymentresponse.CARD_ID, CardHolder = customerName, MSISDN = bookednumbers?.BookedNumber, Email = userReg.Email }, out resultCode);
                        }
                        CreditCardRegistrationResponse creditcard = paymentgateway.GetCreditCardInfo(credit.CreditID);
                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        try
                        {
                            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Card_No" + " " + creditcard.CARDNO, customerjourneystatus = customerjourneystatus_CCregistration, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });

                            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

                        };
                        responseCode = ResponseCode.Success;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Note = string.Empty;
                        bool IsDefaultForTopUp = false;
                        bool IsDefultforRecurringPayment = false;

                        //-----------------Check if the payment method SupportRecurringPayment--------------------------------------------
                        int CheckSupportRecurringPayment = paymentresponse.CARD_ID != 0 ? paymentgateway.GetCardBlockingById(paymentresponse.CARD_ID) : 2; ;
                        if (CheckSupportRecurringPayment == 0) SupportRecurringPayment = true;
                        if (credit == null) IsDefaultForTopUp = true;
                        if (credit == null && SupportRecurringPayment) IsDefultforRecurringPayment = true;
                        //-----------------------------------------------------------------------------------------------------------------
                        List<UserCreditCard> UserAllCard = db.UserCreditCard.Where(x => x.RegID == regId).ToList();
                        if (!(UserAllCard.Count > 0 && UserAllCard.Any(x => x.CreditID == paymentresponse.CARD_ID)))
                        {
                            UserCreditCard Newcredit = new UserCreditCard
                            {
                                CreditID = paymentresponse.CARD_ID,
                                RegID = regId,
                                IsActive = true,
                                PaymentType = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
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
                                db.ChangeSpendingLimitLog.Add(new ChangeSpendingLimitLog() { CardId = Newcredit.CreditID, DateTime = DateTime.Now, RegId = Convert.ToInt32(regId), OldSpendLimit = 0, NewSpendLimit = Convert.ToDecimal(SpendLimit) });
                                db.SaveChanges();
                            }
                        }
                        else
                        {
                            UserAllCard.FirstOrDefault(x => x.CreditID == paymentresponse.CARD_ID).IsActive = true;
                            db.SaveChanges();
                        }




                        //if (credit != null)
                        //{
                        //    credit.IsActive = false;
                        //    paymentgateway.ReplaceCreditCard(credit.CreditID, Newcredit.CreditID);
                        //    HttpClientContext.Add("ResponseCode", "10");//ReplaceCreditCard 
                        //}
                        //else
                        //{
                        //    if (userReg.ChannelID.ToUpper() == "DST")
                        //    {
                        //        if (number.PromotionID != null)
                        //            HttpClientContext.Add("ResponseCode", "12");
                        //        else
                        //            HttpClientContext.Add("ResponseCode", "11");
                        //    }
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
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Status = "2";
                        db.SaveChanges();
                        responseCode = ResponseCode.WaitingPaymentIdentification;
                        try
                        {
                            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + "Payment failure details" + "Waiting Payment Identification.", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

                        };

                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.Thecardisalreadyinuse;
                        try
                        {
                            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + "Payment failure details" + "The card is already in use", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

                        };
                        return CreditCard;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        try
                        {
                            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + "Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

                        };
                        return CreditCard;
                    }
                    CreditCard.Status = paymentresponse.Status;

                    HttpClientContext.Add("uniqueDeviceId", /*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/(string)HttpClientContext.Get("Virgin-Device-Id"));
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "RegisterCardWithRecharge");
                    responseCode = ResponseCode.FAILED;
                    return CreditCard;
                }

            }

        }

        public DataContact.RegisterCCWVerify.booleanResult RemoveCreditCard(int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Core.POPlanServices.ResultCode resultCode;
                using (POPlanServices PO = new POPlanServices())
                {
                    Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                    UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive);
                    PO.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = bookedNumbers?.BookedNumber, RemoveCreditCard = true }, out resultCode);
                    if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                    {
                        if (userCreditCard != null)
                        {
                            if (db.Threshold.Any(x => x.RegId == regId && x.CardId == userCreditCard.CreditID && x.IsActive == 1))
                            {
                                db.Threshold.Where(x => x.RegId == regId && x.CardId == userCreditCard.CreditID && x.IsActive == 1).ToList().ForEach(x => { x.IsActive = 0; x.LastUpdate = DateTime.Now; });
                            }

                            userCreditCard.IsActive = false;
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
                    }
                }
                return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
            }
        }

        public DataContact.RegisterCCWVerify.booleanResult RemovePaymentMethod(int regId, int PaymentMethodID)
        {
            Core.POPlanServices.ResultCode resultCode;
            var paymentgateway = new PaymentGateWayAPIs();
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                List<UserCreditCard> userCreditCard = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive).ToList();

                UserCreditCard CardToRemove = userCreditCard.FirstOrDefault(x => x.CreditID == PaymentMethodID);
                if (CardToRemove != null)
                {
                    CardToRemove.IsActive = false;
                    CardToRemove.IsDefaultForTopUp = false;
                    userCreditCard.Remove(CardToRemove);
                    UserCreditCard CreditCard = userCreditCard.FirstOrDefault(x => x.IsActive == true);
                    if (CreditCard != null)
                    {

                        int AllowedRecurringPayment = CreditCard.CreditID != 0 ? paymentgateway.GetCardBlockingById(CreditCard.CreditID) : 2;
                        if (AllowedRecurringPayment == 0)
                        {
                            CreditCard.IsDefaultForTopUp = true;
                            CreditCard.IsDefultforRecurringPayment = true;
                            if (db.Threshold.Any(x => x.RegId == regId && x.CardId == CardToRemove.CreditID && x.IsActive == 1))
                            {
                                db.Threshold.Where(x => x.RegId == regId && x.CardId == CardToRemove.CreditID && x.IsActive == 1).ToList().ForEach(x => { x.IsActive = 1; x.LastUpdate = DateTime.Now; x.CardId = CreditCard.ID; });
                            }
                            db.SaveChanges();
                            return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
                        }
                        else
                        {

                            using (POPlanServices PO = new POPlanServices())
                            {
                                PO.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = bookedNumbers?.BookedNumber, RemoveCreditCard = true }, out resultCode);
                                if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                                {
                                    if (userCreditCard != null)
                                    {
                                        if (db.Threshold.Any(x => x.RegId == regId && x.CardId == CardToRemove.CreditID && x.IsActive == 1))
                                        {
                                            db.Threshold.Where(x => x.RegId == regId && x.CardId == CardToRemove.CreditID && x.IsActive == 1).ToList().ForEach(x => { x.IsActive = 0; x.LastUpdate = DateTime.Now; });
                                        }

                                    }
                                    db.SaveChanges();
                                    return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };

                                }
                                else
                                {
                                    return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
                                }
                            }
                        }
                    }

                    else
                    {

                        using (POPlanServices PO = new POPlanServices())
                        {
                            PO.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = bookedNumbers?.BookedNumber, RemoveCreditCard = true }, out resultCode);
                            if (resultCode.MessageDetails == ResultCodeStatus.Success.ToString())
                            {
                                if (userCreditCard != null)
                                {
                                    if (db.Threshold.Any(x => x.RegId == regId && x.CardId == CardToRemove.CreditID && x.IsActive == 1))
                                    {
                                        db.Threshold.Where(x => x.RegId == regId && x.CardId == CardToRemove.CreditID && x.IsActive == 1).ToList().ForEach(x => { x.IsActive = 0; x.LastUpdate = DateTime.Now; });
                                    }

                                }
                                db.SaveChanges();
                            }
                            else
                            {
                                return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.FAILED].Result };
                            }


                        }
                        return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
                    }
                }
                else
                {
                    return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.InvalidPaymentMethodId].Result };
                }





            }
        }

        public PaymentMethodsResponse UserPaymentMethods(int regId)
        {
            bool DefultforRecurringPayment = false;
            var paymentgateway = new PaymentGateWayAPIs();
            PaymentMethodsResponse Results = new PaymentMethodsResponse();
            Results.PaymentMethods = new List<DataContact.RegisterCCWVerify.PaymentMethodCreditCard>();
            //PaymentMethod _paymentmethode = new PaymentMethod();
            using (WSCEntities db = new WSCEntities())
            {
                List<UserCreditCard> UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();
                if (UserPaymentMethod.Count != 0)
                {
                    foreach (var Paymentmethod in UserPaymentMethod)
                    {
                        DataContact.RegisterCCWVerify.PaymentMethodCreditCard _paymentmethode = new DataContact.RegisterCCWVerify.PaymentMethodCreditCard();
                        string _method = null;
                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(Paymentmethod.CreditID);
                        if (creditCard.CardType != "ApplePay") _method = "CreditCard";
                        else _method = ePaymentTypes.ApplePay.ToString();
                        DateTime ExpiryDate = DateTime.Parse(creditCard.ExpiryDate);
                        int AllowedRecurringPayment = Paymentmethod.CreditID != 0 ? paymentgateway.GetCardBlockingById(Paymentmethod.CreditID) : 2;
                        if (AllowedRecurringPayment == 0) DefultforRecurringPayment = true;
                        _paymentmethode.IsDefaultForNonRecurring = Paymentmethod.IsDefaultForTopUp;
                        _paymentmethode.IsDefultforRecurringPayment = Paymentmethod.IsDefultforRecurringPayment ?? false;
                        _paymentmethode.info = "";
                        _paymentmethode.method = _method;//Enum.GetName(typeof(eMethodID), Paymentmethod.PaymentType); 
                        _paymentmethode.ExpiryDate = ExpiryDate.ToWSCFormat();
                        _paymentmethode.SupportRecurringPayment = DefultforRecurringPayment;
                        _paymentmethode.Id = Paymentmethod.CreditID;
                        _paymentmethode.CARDNO = creditCard.CARDNO;
                        _paymentmethode.HolderName = creditCard.HolderName;
                        _paymentmethode.CardType = creditCard.CardType;

                        Results.PaymentMethods.Add(_paymentmethode);
                    }


                }
                else
                {
                    Results.PaymentMethods = new List<DataContact.RegisterCCWVerify.PaymentMethodCreditCard>();
                }

            }

            return Results;
        }

        public DataContact.RegisterCCWVerify.booleanResult RegisterAndPayApple(int regId, string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation, out ResponseCode responseCode, out string orderID, out string statusID)
        {

            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Booked_Numbers initialToChangeNumber = null;
            POPlanServices planServices = new POPlanServices();
            DataContact.RegisterCCWVerify.booleanResult result = new DataContact.RegisterCCWVerify.booleanResult();
            var lstpayment = new List<PaymentItem>();
            decimal paymentAmount = 0;
            bool isPlanPaid = false;
            string plansList = string.Empty;

            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------------block Payment if the customer Ask for delivery 
                if (BlockPaymentAfterDelivery)
                {
                    bool IsTripCompleted = false;
                    DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                    DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {

                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                        {
                            int DeliveryOperation = 0;
                            try
                            {
                                IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
                                tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);

                                if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED" && tripInfo.status != "TRIP_ENDED")
                                {

                                    responseCode = ResponseCode.youcantpaywhilethedeliveryrequestinprogress;
                                    orderID = null;
                                    statusID = null;
                                    return result;

                                }
                            }
                            catch (Exception ex)
                            {
                                delivery = null;
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                            }


                        }
                    }
                }
                //----------------------------------------------------------------------------
                try
                {
                    //----------------------Check for Another Payment done or in process ------------------------------


                    ServicePayment oldPayment = db.ServicePayment.FirstOrDefault(x => x.RegId == regId && x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment);
                    if (oldPayment != null)
                    {
                        if (oldPayment.IsServiceDelivered == true && oldPayment.IsConfirmed == true && oldPayment.CreationDate.AddMinutes(CheckOldPaymentperiod) > DateTime.Now)
                        {
                            orderID = null;
                            statusID = null;
                            responseCode = ResponseCode.ThereIsASuccessPaymentForthisUser;
                            return result;

                        }

                        if (oldPayment.IsServiceDelivered != true && oldPayment.IsConfirmed != true && (oldPayment.PaymentTransactionId != 0 && oldPayment.PaymentTransactionId != null))
                        {
                            var pay = new PaymentGateWayAPIs();
                            var payment = pay.GetPaymentTransactionById(oldPayment.PaymentTransactionId ?? 0);

                            if (payment.StatusID == 3)
                            {
                                orderID = null;
                                statusID = null;
                                responseCode = ResponseCode.ThereIsAPendingPaymentforthisUser;
                                return result;

                            }
                            else if (payment.StatusID == 4)
                            {
                                ConfiermPaymentAndCommitNumber(oldPayment.PaymentTransactionId ?? 0, oldPayment.OrderID, ePaymentStatus.COMPLETED);
                                responseCode = ResponseCode.ThereIsASuccessPaymentForthisUser;
                                orderID = null;
                                statusID = null;
                                return result;
                            }

                        }
                    }

                    //----------------------------------------------------------------------------------------------------------
                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));

                    if (paymentOperation == (int)eMethodID.AUTH_WITH_PAYMENT)
                    {
                        if (number != null)
                        {
                            initialToChangeNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                        }
                        else
                        {
                            responseCode = ResponseCode.NoReservedNumber;
                            orderID = null;
                            statusID = null;
                            return result;
                        }
                        //if (db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive))
                        //{
                        //    responseCode = ResponseCode.YourCreditCardAlreadyRegistered;
                        //    orderID = null;
                        //    statusID = null;
                        //    return result;
                        //}
                        if (number != null)
                        {
                            if (initialToChangeNumber == null)
                                number.BookingExpiryDate = number.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                            else
                                initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                            db.SaveChanges();
                        }
                        Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                        isPlanPaid = Convert.ToBoolean(planServices.GetProductByCode(Convert.ToInt32(number?.Registration.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x?.Key?.ToLower() == Core.Utilites.FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value);

                        string DeviceID = string.Empty;
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                        {
                            DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                        }


                        IRestResponse response = null;
                        RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                        RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], RestSharp.Method.GET);
                        request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        request.AddParameter("deliveryMethod", null);
                        request.AddParameter("isIncludePromotion", true);
                        request.AddHeader("Channelid", ChannelID);
                        request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        request.AddHeader("Virgin-Device-Id", DeviceID);

                        response = client.Execute(request);
                        var summaryResponse = JsonConvert.DeserializeObject<ConfirmationResponse>(response.Content);

                        //decimal paymentAmount = 0;
                        //var lstpayment = new List<PaymentItem>();
                        decimal multiplier = (decimal)Math.Pow(10, 2);
                        bool isPlansSelected = false;
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            paymentAmount = summaryResponse.TotalAmountVatIncluded;
                            isPlansSelected = summaryResponse.SavedPlans.Count() > 0 && summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                            if (summaryResponse.SavedPlans.Any(x => x.Plans != null) && summaryResponse.isPlanPaid == false)
                            {
                                plansList = summaryResponse.NumberDetails.Cateogry;
                                plansList += "-" + string.Join("-", summaryResponse.SavedPlans[0].Plans.Select(p => p.Name).ToList());
                            }

                            if (summaryResponse.AdvancePayment == 0 && summaryResponse.SavedPlans != null && summaryResponse.SavedPlans.Count > 0 && summaryResponse.isPlanPaid == false)
                            {
                                decimal planCost = (decimal)summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                                decimal planFinalCost = Math.Round(planCost, 3); // Chaange for KWT
                                decimal plansVATAmount = Math.Round((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                                decimal plansCostVatIncluded = Math.Round((planFinalCost + plansVATAmount), 3); // Chaange for KWT

                                if (plansCostVatIncluded > 0)
                                {
                                    string plansListId = string.Join(",", summaryResponse.SavedPlans[0].Plans.Select(p => p.ID).ToList());
                                    lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = plansListId });
                                }

                                if (summaryResponse.Deposit != 0)
                                    lstpayment.Add(new PaymentItem() { Amount = summaryResponse.Deposit, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });

                                if (summaryResponse.AdvancePayment != 0)
                                    lstpayment.Add(new PaymentItem() { Amount = summaryResponse.AdvancePayment, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });

                            }
                            else
                            {
                                if (summaryResponse.Deposit != 0)
                                    lstpayment.Add(new PaymentItem() { Amount = summaryResponse.Deposit, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });

                                if (summaryResponse.AdvancePayment != 0)
                                    lstpayment.Add(new PaymentItem() { Amount = summaryResponse.AdvancePayment, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });
                            }
                            if (summaryResponse.Extras != null && summaryResponse.Extras.Count > 0 && summaryResponse.isPlanPaid == false)
                            {
                                decimal ExtrasCost = (decimal)summaryResponse.Extras.Sum(p => p.Price);
                                decimal ExtrasFinalCost = Math.Round(ExtrasCost, 3); // Chaange for KWT
                                decimal ExtrasVATAmount = Math.Round((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                                decimal ExtrasCostVatIncluded = Math.Round((ExtrasFinalCost + ExtrasVATAmount), 3); // Chaange for KWT

                                lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                            }

                            if (summaryResponse.IsNumberPaid == false)
                            {
                                decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.DiscountedPrice;//: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
                                decimal NumberFinalCost = Math.Round(NumberCost, 3); // Chaange for KWT
                                decimal NumberVATAmount = Math.Round((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                                decimal NumberCostVatIncluded = Math.Round((NumberFinalCost + NumberVATAmount), 3); // Chaange for KWT

                                if (NumberCostVatIncluded > 0)
                                    lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                                decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
                                if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
                                decimal SIMFinalCost = Math.Round(SIMCost, 3); // Chaange for KWT
                                decimal SIMVATAmount = Math.Round((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                                decimal SIMCostVatIncluded = Math.Round((SIMFinalCost + SIMVATAmount), 3); // Chaange for KWT
                                if (SIMCostVatIncluded > 0)
                                    lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                                if (summaryResponse.NumberDetails.IsMNP && summaryResponse.OutstandingAmount > 0)
                                {
                                    lstpayment.Add(new PaymentItem() { Amount = (decimal)summaryResponse.OutstandingAmount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding, ExtraDetails = number.BookedNumber });
                                }



                            }
                        }
                    }
                    //if (PlanIDs.Count == 0 || PlanIDs == null)
                    //if (!isPlansSelected)
                    //{
                    //    responseCode = ResponseCode.NoPlansSelected;
                    //    return CreditCard;
                    //}


                    //fix for amount that inserted to ServicePayment
                    paymentAmount = lstpayment.Sum(x => x.Amount);
                    //fix for amount that inserted to ServicePayment

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        orderID = null;
                        statusID = null;
                        return result;
                    }
                    //int currentCreditCardId = -99;
                    //UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                    //if (credit != null)
                    //{
                    //    currentCreditCardId = credit.CreditID;
                    //}

                    RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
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
                    //paymentRequest.Apple_PaymentMethod = Payment_type;
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = userReg.AccountNumber;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = (eMethodID)paymentOperation;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;



                    if (paymentAmount <= 0 || isPlanPaid || paymentRequest.PaymentMethodID != eMethodID.AUTH_WITH_PAYMENT)
                    {
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_APPLEPAY.ToString();
                        paymentresponse = paymentgateway.RegisterWithVerification(paymentRequest);
                    }
                    else
                    {
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_APPLEPAY_WITH_PLAN_PAYMENT.ToString() + "_" + number.BookedNumber + "_" + plansList;
                        paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);
                    }

                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (paymentAmount <= 0 || isPlanPaid || paymentRequest.PaymentMethodID != eMethodID.AUTH_WITH_PAYMENT) ? (int)LP.WSC.Core.Utilites.Services.VerifyCC : (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.ApplePay,
                        Amount = paymentAmount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId,

                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();

                    //if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    //{
                    if (!string.IsNullOrWhiteSpace(paymentresponse.OrderId))
                    {
                        responseCode = ResponseCode.Success;
                        orderID = paymentresponse.OrderId;
                        statusID = paymentresponse.Status;


                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.ApplePay.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                        return result;


                    }
                    //}
                    //else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    //{
                    //    result.HTML_ANSWER = paymentresponse.HtmlAnswer;
                    //    result.OrderID = paymentresponse.OrderId;
                    //    result.Status = "2";
                    //    db.SaveChanges();
                    //    responseCode = ResponseCode.WaitingPaymentIdentification;
                    //    return result;
                    //}
                    //else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    //{
                    //    result.Response.ErrorMessage = paymentresponse.NCERROR;
                    //    db.SaveChanges();
                    //    responseCode = ResponseCode.Thecardisalreadyinuse;
                    //    return result;
                    //}
                    else
                    {
                        result.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        orderID = null;
                        statusID = null;

                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.ApplePay.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                        return result;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "RegisterAndPayApple");
                    responseCode = ResponseCode.FAILED;
                    orderID = null;
                    statusID = null;
                    return result;
                }

            }

        }

        public PayForEsimResponse PayForEsim(string CVV, int PaymentMehodId, int regId, string MSISDN, out ResponseCode responseCode)
        {
            decimal multiplier = (decimal)Math.Pow(10, 2);
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Booked_Numbers initialToChangeNumber = null;
            POPlanServices planServices = new POPlanServices();
            PayForEsimResponse CreditCard = new PayForEsimResponse();
            Registration userReg = new Registration();
            Booked_Numbers numberDetails = new Booked_Numbers();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (MSISDN == null)
                    {
                        userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                        numberDetails = userReg.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                        if (numberDetails != null)
                        {
                            initialToChangeNumber = userReg.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                        }
                        else
                        {
                            responseCode = ResponseCode.NoReservedNumber;
                            return CreditCard;
                        }
                        if (numberDetails != null)
                        {
                            if (initialToChangeNumber == null)
                                numberDetails.BookingExpiryDate = numberDetails.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                            else
                                initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                        MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                        numberDetails = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                        if (numberDetails.RegId != regId)
                        {
                            bool AccessDetails = db.Access.Any(x => x.BookedNumberID == numberDetails.ID && x.RegID == regId && x.AccessTypeID == 1);

                            if (!AccessDetails)
                            {
                                responseCode = ResponseCode.InvalidMSISDN;
                                return CreditCard;
                            }
                        }
                    }
                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }
                    decimal EsimPrice = decimal.Parse(ConfigurationManager.AppSettings["ESIMPrice"]);
                    decimal EsimSIMFinalCost = Math.Round(EsimPrice, 3); // change for KWT
                    decimal EsimSIMVATAmount = Math.Round((EsimSIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                    decimal SIMCostVatIncluded = Math.Round((EsimSIMFinalCost + EsimSIMVATAmount), 3); // Chaange for KWT

                    var lstpayment = new List<PaymentItem>();
                    lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ESIM_PRICE, ExtraDetails = numberDetails.BookedNumber });
                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return CreditCard;
                    }
                    int currentCreditCardId = -99;
                    UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.CreditID == PaymentMehodId);
                    if (credit != null)
                    {
                        currentCreditCardId = credit.CreditID;
                    }

                    string BenefitedUID = userReg.AccountNumber;
                    if (numberDetails != null && (numberDetails.CRMAccountID != null && numberDetails.CRMAccountID != string.Empty))
                    {
                        BenefitedUID = numberDetails.CRMAccountID;
                    }

                    string MainUaid = userReg.AccountNumber;
                    if (MainUaid == null)
                    {
                        MainUaid = numberDetails.CRMAccountID;
                    }
                    //--------------------------------------------------------------------------
                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = MainUaid;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                    var cardInfo = paymentgateway.GetCreditCardInfo(credit.CreditID);
                    if (cardInfo.PaymentChannel != ePaymentChannelID.ApplePayPayFort) paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                    else paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.ESIM_PRICE.ToString();
                    paymentRequest.CardId = credit.CreditID;
                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = BenefitedUID;
                    paymentRequest.CVV = CVV;



                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);

                    //paymentresponse = paymentgateway.PaymentOnline(currentCreditCardId, CVV, Core.wsPaymentGateWay.eServiceTypes.ESIM_PRICE.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), numberDetails.CRMAccountID);
                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.EsimPayment,
                        MSISDN = numberDetails.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = EsimPrice,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();

                    if (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                    {

                        // call Confirm Payment 

                        IRestResponse Response = null;
                        RestClient ConfirmClient = new RestClient(ConfigurationManager.AppSettings["SCAPIBasePaymentManagementURL"]);
                        RestRequest ConfirmRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmOnlinePaymentTransactionApiURL"], Method.POST);

                        ConfirmRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        ConfirmRequest.AddHeader("Channelid", ChannelID);
                        ConfirmRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        ConfirmRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        ConfirmRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        ConfirmRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        ConfirmRequest.AddHeader("Virgin-Device-Id", DeviceID);
                        ConfirmRequest.AddParameter("orderId", paymentresponse.OrderId, ParameterType.QueryString);
                        ConfirmRequest.AddParameter("status", paymentresponse.Status, ParameterType.QueryString);



                        Response = ConfirmClient.Execute(ConfirmRequest);
                        var ConfirmResponse = JsonConvert.DeserializeObject<ConfirmOnlinePaymentTransactionResult>(Response.Content);

                        if (ConfirmResponse.Response.Code == 0)
                        {
                            responseCode = ResponseCode.Success;

                            //Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                            return CreditCard;
                        }
                        else
                        {

                            CreditCard.Response.Code = ConfirmResponse.Response.Code;
                            CreditCard.Response.ErrorMessage = ConfirmResponse.Response.ErrorMessage;
                            CreditCard.Response.IsSuccess = false;
                            responseCode = 0;
                            return CreditCard;
                        }
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        responseCode = 0;
                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Status = "2";
                        //Add EsimDetails 
                        if (!db.ESimDetails.Any(x => x.RegID == numberDetails.RegId && x.BookedNumberID == numberDetails.ID && x.IsESIM == true && x.IsValid == true))
                        {
                            ESimDetails Esim = new ESimDetails();
                            Esim.RegID = numberDetails.RegId ?? 0;
                            Esim.BookedNumberID = numberDetails.ID;
                            Esim.IsESIM = true;
                            Esim.IsValid = true;
                            db.ESimDetails.Add(Esim);
                        }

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
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        return CreditCard;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "PayForEsim");
                    responseCode = ResponseCode.FAILED;
                    return CreditCard;
                }

            }

        }

        public bool PayForEsimApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string MSISDN, int RegId, out int responseCode)
        {
            decimal multiplier = (decimal)Math.Pow(10, 2);
            bool paymentonetimeresults = false;
            string ChannelID = "Web";
            string comment = null;
            string userIp = "10.10.10.10";
            bool IfSubAccount = false;

            if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            string emailAddresss = ClientContext.Instance["Email"];
            Booked_Numbers bookednumber = new Booked_Numbers();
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

                    if (MSISDN == null)
                    {
                        bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegId && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial));
                    }
                    else
                    {
                        bookednumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit) && p.BookingStatus == 0);
                        if (bookednumber.RegId != RegId)
                        {
                            IfSubAccount = db.Access.Any(x => x.BookedNumberID == bookednumber.ID && x.RegID == RegId && x.AccessTypeID == 1);

                            if (!IfSubAccount)
                            {
                                responseCode = 33;
                                return paymentonetimeresults;
                            }
                        }


                    }

                    decimal EsimPrice = decimal.Parse(ConfigurationManager.AppSettings["ESIMPrice"]);
                    decimal EsimSIMFinalCost = Math.Round(EsimPrice, 3); // change for KWT
                    decimal EsimSIMVATAmount = Math.Round((EsimSIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                    decimal SIMCostVatIncluded = Math.Round((EsimSIMFinalCost + EsimSIMVATAmount), 3); // Chaange for KWT



                    var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ESIM_PRICE, ExtraDetails = MSISDN } };
                    var lstpaymentForSubAccont = new List<PaymentItem>() { new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ESIM_PRICE, ExtraDetails = MSISDN } };
                    int RegID = Convert.ToInt32(ClientContext.Instance["RegId"]);


                    if (RegId == bookednumber.RegId)
                    {
                        string BenefitedUID = bookednumber.Registration.AccountNumber;
                        if (bookednumber != null && (bookednumber.CRMAccountID != null && bookednumber.CRMAccountID != string.Empty))
                        {
                            BenefitedUID = bookednumber.CRMAccountID;
                        }

                        string MainUaid = bookednumber.Registration.AccountNumber;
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
                        //paymentRequest.Apple_PaymentMethod = Payment_type;
                        paymentRequest.Items = lstpayment.ToArray();
                        paymentRequest.EmailAddresss = emailAddresss;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.UID = MainUaid;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                        paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.ESIM_PRICE.ToString();
                        paymentRequest.Benefited_UID = BenefitedUID;
                        paymentRequest.IsOnlinePayment = false;
                        paymentresponse = paymentgateway.Pay(paymentRequest, bookednumber.BookedNumber);

                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {
                            responseCode = 27;
                            return paymentonetimeresults;
                        }
                        else if (Convert.ToInt32(paymentresponse.Status) == 13)
                        {
                            responseCode = -7;
                            return paymentonetimeresults;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            return paymentonetimeresults;
                        }
                        var servicepayment = new ServicePayment
                        {
                            ServiceId = (int)Core.Utilites.Services.EsimPayment,
                            MSISDN = bookednumber.BookedNumber,
                            PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                            Amount = SIMCostVatIncluded,
                            ChannelId = ChannelID,
                            CreationDate = DateTime.Now,
                            RegId = RegId,
                            PAYID = paymentresponse.PAYID,
                            OrderID = paymentresponse.OrderId,
                            PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                        };
                        db.ServicePayment.Add(servicepayment);
                        if (!db.ESimDetails.Any(x => x.RegID == bookednumber.RegId && x.BookedNumberID == bookednumber.ID && x.IsESIM == true && x.IsValid == true))
                        {
                            ESimDetails Esim = new ESimDetails();
                            Esim.RegID = bookednumber.RegId ?? 0;
                            Esim.BookedNumberID = bookednumber.ID;
                            Esim.IsESIM = true;
                            Esim.IsValid = true;
                            db.ESimDetails.Add(Esim);
                        }

                        db.SaveChanges();

                        return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
                    }
                    else if (RegID != bookednumber.RegId && IfSubAccount)
                    {
                        var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                        string CRMAccountNumber = bookednumber.CRMAccountID;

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
                        paymentRequest.UID = FatherMSISDN.Registration.AccountNumber;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.ESIM_PRICE.ToString();
                        paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                        paymentRequest.IsOnlinePayment = false;
                        paymentRequest.Benefited_UID = CRMAccountNumber;

                        paymentresponse = paymentgateway.Pay(paymentRequest, bookednumber.BookedNumber);

                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {
                            responseCode = 27;
                            return paymentonetimeresults;
                        }
                        else if (Convert.ToInt32(paymentresponse.Status) == 13)
                        {
                            responseCode = -7;
                            return paymentonetimeresults;
                        }
                        else if (Convert.ToInt32(paymentresponse.NCERROR) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            return paymentonetimeresults;
                        }
                        var servicepayment = new ServicePayment
                        {
                            ServiceId = (int)Core.Utilites.Services.EsimPayment,
                            MSISDN = bookednumber.BookedNumber,
                            PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                            Amount = SIMCostVatIncluded,
                            ChannelId = ChannelID,
                            CreationDate = DateTime.Now,
                            RegId = RegID,
                            PAYID = paymentresponse.PAYID,
                            OrderID = paymentresponse.OrderId,
                            PaymentStatus = (int)Core.Utilites.PaymentStatus.Initiated

                        };
                        db.ServicePayment.Add(servicepayment);
                        db.SaveChanges();
                        return ConfirmOnlinePaymentTransaction(paymentresponse.OrderId, paymentresponse.Status, out responseCode);
                    }
                }


            }
            else
            {
                responseCode = 16;
                return paymentonetimeresults;
            }
            responseCode = 0;
            return paymentonetimeresults;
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
                                    UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.Success);

                                }
                                else
                                {
                                    responseCode = -1;
                                    UpdateServiceAndConfirmDeliveryOnlinePayment(paymentTransactionId, ExternalApis.ServiceStatus.FailedPermanently);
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

        public bool UpdateServiceAndConfirmDeliveryOnlinePayment(int paymentTransactionId, ExternalApis.ServiceStatus status)
        {
            using (ExternalApis.SCExternalApisClient client = new ExternalApis.SCExternalApisClient())
            {
                client.UpdateServiceStatusAsync(new ExternalApis.ServiceStatusObj { status = status, transactionID = paymentTransactionId });
            }
            return true;
        }



        public RegisterCreditCardWithVerificationResults RegisterCCWVerificationPayFort_ForOldAppVirgin(string regid, string ALIAS, string customerName, out ResponseCode responseCode)
        {
            int regId = Convert.ToInt32(regid);
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string ChannelID = /*System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/(string)HttpClientContext.Get("ChannelID") ?? "Web";
            customerName = HttpUtility.UrlDecode(customerName);
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                string BookedNumber = string.Empty;
                Registration userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                Booked_Numbers number = userReg.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit);
                if (number != null)
                {
                    BookedNumber = number.BookedNumber;
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                UserCreditCard credit = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort);
                int currentCreditCardId = credit != null ? credit.CreditID : -99;
                var paymentgateway = new PaymentGateWayAPIs();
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
                        //LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Card_No" + " " + credicard.CARDNO, customerjourneystatus = customerjourneystatus_CCregistration, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        //LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "CreditCard", customerjourneystatus = customerjourneystatus_PaymentMethod, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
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

        public RegisterCreditCardWithVerificationResults RegisterCCWVerificationPayFort_ForNewAppVirgin(string regid, string ALIAS, string customerName, out ResponseCode responseCode)
        {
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


        public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool SaveCard, int regId, /*bool AutoTopup,*/ out ResponseCode responseCode)
        {
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            CustomerName = HttpUtility.UrlDecode(CustomerName);
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Booked_Numbers initialToChangeNumber = null;
            POPlanServices planServices = new POPlanServices();
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------------block Payment if the customer Ask for delivery 
                if (BlockPaymentAfterDelivery)
                {
                    bool IsTripCompleted = false;
                    DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                    DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {

                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                        {
                            int DeliveryOperation = 0;
                            try
                            {
                                IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
                                tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);

                                if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED" && tripInfo.status != "TRIP_ENDED")
                                {

                                    responseCode = ResponseCode.youcantpaywhilethedeliveryrequestinprogress;
                                    return CreditCard;
                                }
                            }
                            catch (Exception ex)
                            {
                                delivery = null;
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                            }


                        }
                    }
                }
                //----------------------------------------------------------------------------
                try
                {

                    ////----------------------Check for Anouther Payment For done For The Same Type ------------------------------
                    ServicePayment oldPayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == regId && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding));
                    if (oldPayment != null)
                    {
                        if (oldPayment.IsServiceDelivered == true && oldPayment.IsConfirmed == true && oldPayment.CreationDate.AddMinutes(CheckOldPaymentperiod) > DateTime.Now)
                        {
                            responseCode = ResponseCode.ThereIsASuccessPaymentForthisUser;
                            return CreditCard;
                        }

                        if (oldPayment.IsServiceDelivered != true && oldPayment.IsConfirmed != true && (oldPayment.PaymentTransactionId != 0 && oldPayment.PaymentTransactionId != null))
                        {
                            var pay = new PaymentGateWayAPIs();
                            var payment = pay.GetPaymentTransactionById(oldPayment.PaymentTransactionId ?? 0);

                            if (payment.StatusID == 3)
                            {
                                responseCode = ResponseCode.ThereIsAPendingPaymentforthisUser;
                                return CreditCard;

                            }
                            else if (payment.StatusID == 4)
                            {
                                ConfiermPaymentAndCommitNumber(oldPayment.PaymentTransactionId ?? 0, oldPayment.OrderID, ePaymentStatus.COMPLETED);
                                responseCode = ResponseCode.ThereIsASuccessPaymentForthisUser;
                                return CreditCard;
                            }

                        }
                    }

                    ////----------------------------------------------------------------------------------------------------------
                    //CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    if (number != null)
                    {
                        initialToChangeNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    }
                    else
                    {
                        responseCode = ResponseCode.NoReservedNumber;
                        return CreditCard;
                    }
                    // KWT DK-26891
                    //if (db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive)) 
                    //{
                    //    responseCode = ResponseCode.YourCreditCardAlreadyRegistered;
                    //    return CreditCard;
                    //}
                    if (number != null)
                    {
                        if (initialToChangeNumber == null)
                            number.BookingExpiryDate = number.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        else
                            initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        db.SaveChanges();
                    }
                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    bool isPlanPaid = Convert.ToBoolean(planServices.GetProductByCode(Convert.ToInt32(userReg.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x?.Key?.ToLower() == Core.Utilites.FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value);

                    string plansList = string.Empty;



                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }

                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], RestSharp.Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddParameter("deliveryMethod", null);
                    request.AddParameter("isIncludePromotion", true);
                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);

                    response = client.Execute(request);
                    var summaryResponse = JsonConvert.DeserializeObject<ConfirmationResponse>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = summaryResponse.TotalAmountVatIncluded;
                        isPlansSelected = summaryResponse.SavedPlans.Count() > 0 && summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                        if (summaryResponse.SavedPlans.Any(x => x.Plans != null) && summaryResponse.isPlanPaid == false)
                        {
                            plansList = summaryResponse.NumberDetails.Cateogry;
                            plansList += "-" + string.Join("-", summaryResponse.SavedPlans[0].Plans.Select(p => p.Name).ToList());
                        }

                        if (summaryResponse.AdvancePayment == 0 && summaryResponse.SavedPlans != null && summaryResponse.SavedPlans.Count > 0 && summaryResponse.isPlanPaid == false)
                        {
                            decimal planCost = (decimal)summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                            decimal planFinalCost = Math.Round(planCost, 3); // Chaange for KWT
                            decimal plansVATAmount = Math.Round((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal plansCostVatIncluded = Math.Round((planFinalCost + plansVATAmount), 3); // Chaange for KWT

                            if (plansCostVatIncluded > 0)
                            {
                                string plansListId = string.Join(",", summaryResponse.SavedPlans[0].Plans.Select(p => p.ID).ToList());
                                lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = plansListId });
                            }



                        }
                        else
                        {
                            if (summaryResponse.Deposit != 0)
                                lstpayment.Add(new PaymentItem() { Amount = summaryResponse.Deposit, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });

                            if (summaryResponse.AdvancePayment != 0)
                                lstpayment.Add(new PaymentItem() { Amount = summaryResponse.AdvancePayment, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.ACCOUNT_DEPOSIT, ExtraDetails = number.BookedNumber });
                        }
                        if (summaryResponse.Extras != null && summaryResponse.Extras.Count > 0 && summaryResponse.isPlanPaid == false)
                        {
                            decimal ExtrasCost = (decimal)summaryResponse.Extras.Sum(p => p.Price);
                            decimal ExtrasFinalCost = Math.Round(ExtrasCost, 3); // Chaange for KWT
                            decimal ExtrasVATAmount = Math.Round((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal ExtrasCostVatIncluded = Math.Round((ExtrasFinalCost + ExtrasVATAmount), 3); // Chaange for KWT

                            lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        }

                        if (summaryResponse.IsNumberPaid == false)
                        {
                            decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.DiscountedPrice;//: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
                            decimal NumberFinalCost = Math.Round(NumberCost, 3); // Chaange for KWT
                            decimal NumberVATAmount = Math.Round((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal NumberCostVatIncluded = Math.Round((NumberFinalCost + NumberVATAmount), 3); // Chaange for KWT

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                            decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
                            if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
                            decimal SIMFinalCost = Math.Round(SIMCost, 3); // Chaange for KWT
                            decimal SIMVATAmount = Math.Round((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal SIMCostVatIncluded = Math.Round((SIMFinalCost + SIMVATAmount), 3); // Chaange for KWT
                            if (SIMCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                            if ((summaryResponse.NumberDetails.IsMNP && summaryResponse.OutstandingAmount > 0) || (summaryResponse.NumberDetails.IsMNP && summaryResponse.MNPServiceCharge > 0))
                            {
                                lstpayment.Add(new PaymentItem() { Amount = (decimal)summaryResponse.OutstandingAmount + (decimal)summaryResponse.MNPServiceCharge, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding, ExtraDetails = number.BookedNumber });
                            }



                        }


                    }


                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return CreditCard;
                    }
                    //int currentCreditCardId = -99;
                    //UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                    //if (credit != null)
                    //{
                    //    currentCreditCardId = credit.CreditID;
                    //}
                    if (SaveCard)
                    {
                        if (paymentAmount <= 0 || isPlanPaid)
                            return RegisterCCWVerificationPayFort(regId.ToString(), ALIAS, CustomerName, out responseCode);
                        else
                        {
                            RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
                            paymentRequest.CardAlias = ALIAS;

                            //paymentRequest.CVV = CVV;
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.EmailAddresss = emailAddresss;
                            paymentRequest.UserIp = userIp;
                            paymentRequest.UID = userReg.AccountNumber;
                            paymentRequest.Channel = ChannelID;
                            paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;

                            //if (string.IsNullOrWhiteSpace(plansList))
                            //    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber;
                            //else
                            //    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + plansList;

                            if (string.IsNullOrWhiteSpace(plansList))
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber;
                            else if (number.ReservationStatus == (int)ReservationType.commit)
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + plansList;
                            else
                                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + number.BookedNumber + "_" + plansList;

                            //paymentRequest.PaymentTransActionId = -1;
                            //paymentRequest.IsOnlinePayment = true;
                            paymentRequest.Benefited_UID = userReg.AccountNumber;
                            paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;

                            paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);
                        }
                        // paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", CustomerName, "", "", emailAddresss, userIp, Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + plansList, lstpayment.ToArray(), userReg.AccountNumber, ChannelID);
                    }
                    else
                    {
                        PaymentRequest paymentRequest = new PaymentRequest();
                        paymentRequest.CardAlias = ALIAS;
                        //paymentRequest.CVV = CVV;
                        paymentRequest.Items = lstpayment.ToArray();
                        paymentRequest.EmailAddresss = emailAddresss;
                        paymentRequest.UserIp = userIp;
                        paymentRequest.UID = userReg.AccountNumber;
                        paymentRequest.Channel = ChannelID;
                        paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                        if (string.IsNullOrWhiteSpace(plansList))
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + number.BookedNumber;
                        else
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + number.BookedNumber + "_" + plansList;
                        paymentRequest.PaymentTransActionId = -1;
                        paymentRequest.IsOnlinePayment = true;
                        paymentRequest.Benefited_UID = userReg.AccountNumber;
                        paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;

                        paymentresponse = paymentgateway.Pay(paymentRequest, summaryResponse.NumberDetails.MSISDN);

                        //usedCardId
                        //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", CustomerName, "", "", emailAddresss, userIp, "Onboarding"/*Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() */+ "_" + number.BookedNumber + "_" + plansList, lstpayment.ToArray(), userReg.AccountNumber, ChannelID);
                    }

                    int serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;
                    if (SaveCard)
                        serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;
                    else
                        serviceId = (int)LP.WSC.Core.Utilites.Services.Onboarding;


                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = serviceId,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = paymentAmount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();
                    if (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                    {

                        // call Confirm Payment 

                        IRestResponse Response = null;
                        RestClient ConfirmClient = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseConfirmURL"]);
                        RestRequest ConfirmRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmRegistrationAndCommitNumberApiURL"], Method.POST);

                        ConfirmRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        ConfirmRequest.AddHeader("Channelid", ChannelID);
                        ConfirmRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        ConfirmRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        ConfirmRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        ConfirmRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        ConfirmRequest.AddHeader("Virgin-Device-Id", DeviceID);
                        ConfirmRequest.AddParameter("orderId", paymentresponse.OrderId, ParameterType.QueryString);
                        ConfirmRequest.AddParameter("status", paymentresponse.Status, ParameterType.QueryString);
                        ConfirmRequest.AddParameter("bookingCode", number.NumberBookingCode, ParameterType.QueryString);


                        Response = ConfirmClient.Execute(ConfirmRequest);
                        var ConfirmResponse = JsonConvert.DeserializeObject<ConfirmRegisterCreditCardWithVerificationResult>(Response.Content);

                        if (ConfirmResponse.Response.Code == 0)
                        {
                            responseCode = ResponseCode.Success;

                            Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                            return CreditCard;
                        }
                        else
                        {

                            CreditCard.Response.Code = ConfirmResponse.Response.Code;
                            CreditCard.Response.ErrorMessage = ConfirmResponse.Response.ErrorMessage;
                            CreditCard.Response.IsSuccess = false;
                            responseCode = 0;
                            return CreditCard;
                        }
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        responseCode = 0;


                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));



                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Status = "2";
                        db.SaveChanges();
                        responseCode = ResponseCode.WaitingPaymentIdentification;
                        if (SaveCard)
                        {
                            try
                            {

                                LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "Waiting Payment Identification.", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

                            };
                        }

                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.Thecardisalreadyinuse;

                        if (SaveCard)
                            Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "The card is already in use", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                        return CreditCard;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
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

        public RegisterCreditCardWithVerificationResults KNet(int regId, out ResponseCode responseCode)
        {
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Booked_Numbers initialToChangeNumber = null;
            POPlanServices planServices = new POPlanServices();
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------------block Payment if the customer Ask for delivery 
                if (BlockPaymentAfterDelivery)
                {
                    bool IsTripCompleted = false;
                    DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                    DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {

                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                        {
                            int DeliveryOperation = 0;
                            try
                            {
                                IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
                                tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);

                                if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED" && tripInfo.status != "TRIP_ENDED")
                                {

                                    responseCode = ResponseCode.youcantpaywhilethedeliveryrequestinprogress;
                                    return CreditCard;
                                }
                            }
                            catch (Exception ex)
                            {
                                delivery = null;
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                            }


                        }
                    }
                }
                //----------------------------------------------------------------------------
                try
                {

                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    if (number != null)
                    {
                        initialToChangeNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    }
                    else
                    {
                        responseCode = ResponseCode.NoReservedNumber;
                        return CreditCard;
                    }
                    //if (db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive))
                    //{
                    //    responseCode = ResponseCode.YourCreditCardAlreadyRegistered;
                    //    return CreditCard;
                    //}
                    if (number != null)
                    {
                        if (initialToChangeNumber == null)
                            number.BookingExpiryDate = number.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        else
                            initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        db.SaveChanges();
                    }
                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    bool isPlanPaid = Convert.ToBoolean(planServices.GetProductByCode(Convert.ToInt32(userReg.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x?.Key?.ToLower() == Core.Utilites.FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value);

                    string plansList = string.Empty;



                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }

                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], RestSharp.Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);

                    response = client.Execute(request);
                    var summaryResponse = JsonConvert.DeserializeObject<ConfirmationResponse>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = summaryResponse.TotalAmountVatIncluded;
                        isPlansSelected = summaryResponse.SavedPlans.Count() > 0 && summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                        if (summaryResponse.SavedPlans.Any(x => x.Plans != null) && summaryResponse.isPlanPaid == false)
                        {
                            plansList = summaryResponse.NumberDetails.Cateogry;
                            plansList += "-" + string.Join("-", summaryResponse.SavedPlans[0].Plans.Select(p => p.Name).ToList());
                        }

                        if (summaryResponse.SavedPlans != null && summaryResponse.SavedPlans.Count > 0 && summaryResponse.isPlanPaid == false)
                        {
                            decimal planCost = (decimal)summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                            decimal planFinalCost = Math.Round(planCost, 3); // Chaange for KWT
                            decimal plansVATAmount = Math.Round((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal plansCostVatIncluded = Math.Round((planFinalCost + plansVATAmount), 3); // Chaange for KWT

                            if (plansCostVatIncluded > 0)
                            {
                                string plansListId = string.Join(",", summaryResponse.SavedPlans[0].Plans.Select(p => p.ID).ToList());
                                lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = plansListId });
                            }

                        }
                        if (summaryResponse.Extras != null && summaryResponse.Extras.Count > 0 && summaryResponse.isPlanPaid == false)
                        {
                            decimal ExtrasCost = (decimal)summaryResponse.Extras.Sum(p => p.Price);
                            decimal ExtrasFinalCost = Math.Round(ExtrasCost, 3); // Chaange for KWT
                            decimal ExtrasVATAmount = Math.Round((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal ExtrasCostVatIncluded = Math.Round((ExtrasFinalCost + ExtrasVATAmount), 3); // Chaange for KWT

                            lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        }

                        if (summaryResponse.IsNumberPaid == false)
                        {
                            decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.DiscountedPrice; //: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
                            decimal NumberFinalCost = Math.Round(NumberCost, 3); // Chaange for KWT
                            decimal NumberVATAmount = Math.Round((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal NumberCostVatIncluded = Math.Round((NumberFinalCost + NumberVATAmount), 3); // Chaange for KWT

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                            decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
                            if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
                            decimal SIMFinalCost = Math.Round(SIMCost, 3); // Chaange for KWT
                            decimal SIMVATAmount = Math.Round((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal SIMCostVatIncluded = Math.Round((SIMFinalCost + SIMVATAmount), 3); // Chaange for KWT
                            if (SIMCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                            if (summaryResponse.NumberDetails.IsMNP && (summaryResponse.OutstandingAmount > 0 || summaryResponse.MNPServiceCharge > 0))
                            {
                                lstpayment.Add(new PaymentItem() { Amount = (decimal)summaryResponse.OutstandingAmount + (decimal)summaryResponse.MNPServiceCharge, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding, ExtraDetails = number.BookedNumber });
                            }
                        }


                    }


                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return CreditCard;
                    }

                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.CardAlias = "";
                    paymentRequest.CVV = "";
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = userReg.AccountNumber;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.KNet;
                    if (string.IsNullOrWhiteSpace(plansList))
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING.ToString() + "_" + number.BookedNumber;
                    else if (number.ReservationStatus == (int)ReservationType.commit)
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + plansList;
                    else
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + number.BookedNumber + "_" + plansList;
                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = userReg.AccountNumber;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.KNetTap;

                    paymentresponse = paymentgateway.Pay(paymentRequest, summaryResponse.NumberDetails.MSISDN);

                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = (int)LP.WSC.Core.Utilites.Services.KNetOnboarding,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.KNet,
                        Amount = paymentAmount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();

                    //if (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                    //{

                    //    // call Confirm Payment 

                    //    IRestResponse Response = null;
                    //    RestClient ConfirmClient = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseConfirmURL"]);
                    //    RestRequest ConfirmRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmRegistrationAndCommitNumberApiURL"], Method.POST);

                    //    ConfirmRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    //    request.AddHeader("Channelid", ChannelID);
                    //    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    //    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    //    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    //    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    //    request.AddHeader("Virgin-Device-Id", DeviceID);
                    //    ConfirmRequest.AddParameter("orderId", paymentresponse.OrderId, ParameterType.QueryString);
                    //    ConfirmRequest.AddParameter("status", paymentresponse.Status, ParameterType.QueryString);
                    //    ConfirmRequest.AddParameter("bookingCode", number.NumberBookingCode, ParameterType.QueryString);


                    //    Response = ConfirmClient.Execute(request);
                    //    var ConfirmResponse = JsonConvert.DeserializeObject<ConfirmRegisterCreditCardWithVerificationResult>(response.Content);

                    //    if (ConfirmResponse.Response.Code == 8)
                    //    {
                    //        responseCode = 0;

                    //        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                    //        return CreditCard;
                    //    }
                    //    else
                    //    {
                    //        responseCode = (ResponseCode)ConfirmResponse.Response.Code;
                    //        return CreditCard;
                    //    }
                    //}
                    /* else */
                    if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        responseCode = 0;


                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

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
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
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


        private void ConfiermPaymentAndCommitNumber(int paymentTransactionID, string orderNumber, ePaymentStatus status)
        {
            int responseCode = 0;
            var client = new RestClient(string.Format(_eSBSubscriberURL, paymentTransactionID, orderNumber, status));
            var request = new RestRequest(Method.POST);
            //request.AddHeader("Sectokn", "cb52c1fd-eea4-4c33-b70e-0099889988554");
            //request.AddHeader("Userip", "00.1.0.0");
            IRestResponse response = client.Execute(request);

            //if (!response.IsSuccessful)
            //{
            //    var errorResponse = JsonConvert.DeserializeObject<WebAPIResponse>(response.Content);
            //    if (errorResponse != null)
            //    {
            //        responseCode = errorResponse.ErrorCode;
            //    }
            //}
            //return responseCode;
        }

        public KNETPaymentResults KNETPayment(int regId, string MSISDN, string Process, decimal Amount, out ResponseCode responseCode)
        {
            if (MSISDN != null)
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
            }
            bool isIntoEsim = false;
            string deviceId = string.Empty;
            string Url = string.Empty;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            POPlanServices planServices = new POPlanServices();
            KNETPaymentResults kNETPayment = new KNETPaymentResults();
            CartSummary cartResponse = new CartSummary();
            AccountData accountDetails = null;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    Booked_Numbers number = null;
                    Booked_Numbers Booked_NumbersForAccessNumber = null;

                    //if (Process.ToUpper() == "FAMILY")
                    //{
                    //    number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.initial);
                    //}
                    if (Process.ToUpper() != "FAMILY")
                    {
                        number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                        Booked_NumbersForAccessNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                        if (Booked_NumbersForAccessNumber == null)
                        {
                            responseCode = ResponseCode.NoReservedNumber;
                            return kNETPayment;
                        }
                        var IfHaveAccess = db.Access.FirstOrDefault(x => x.BookedNumberID == Booked_NumbersForAccessNumber.ID && x.RegID == regId && x.AccessTypeID == 1);

                        if (number == null && IfHaveAccess == null)
                        {
                            responseCode = ResponseCode.NoReservedNumber;
                            return kNETPayment;
                        }
                    }

                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return kNETPayment;
                    }

                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.CardAlias = "";
                    paymentRequest.CVV = "";
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = userReg.AccountNumber;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.KNet;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = userReg.AccountNumber;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.KNetTap;
                    paymentRequest.PaymentTransActionId = -1;

                    decimal VATAmount = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATAmount"]);
                    decimal AmountWithVat = 0;

                    var servicePayment = new ServicePayment();
                    if (Process.ToUpper() == "TOPUP")
                    {
                        AmountWithVat = Amount + (Amount * VATAmount);
                        int Code = CreditManagementAPIs.GetAccountData(MSISDN, out accountDetails);
                        if (Code == CreditManagementAPIs.NobillSuccessCode)
                        {
                            if (Convert.ToDecimal(accountDetails.Balance) + AmountWithVat > MaximumAllowedWalletAmount)
                            {
                                responseCode = ResponseCode.CustomerReachedTheMaximumAllowedRechargeAmount;
                                kNETPayment.Response.IsSuccess = false;
                                return kNETPayment;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("APiProxy-GetAccountData", "MSISDN=" + MSISDN + ",responseCode=" + Code);
                        }

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge, ExtraDetails = MSISDN } };
                        paymentRequest.Items = lstpayment.ToArray();
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString();

                        servicePayment.ServiceId = (int)LP.WSC.Core.Utilites.Services.TopUp;
                    }
                    else if (Process.ToUpper() == "SIM_REPLACEMENT")
                    {
                        decimal multiplier = (decimal)Math.Pow(10, 2);
                        string DeviceID = string.Empty;
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                        {
                            DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                        }

                        number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookedNumber == MSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                        isIntoEsim = number.SimReplacement.ReplacementOperation == ereplacementOperation.eSIM.ToString();

                        IRestResponse response = null;
                        RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSimReplacement"]);
                        RestRequest request = new RestRequest(ConfigurationManager.AppSettings["SimReplacementSummaryApiURL"], Method.GET);
                        request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                        request.AddHeader("Channelid", ChannelID);
                        request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        request.AddHeader("Virgin-Device-Id", DeviceID);

                        request.AddParameter("MSISDN", MSISDN);
                        request.AddParameter("isIntoEsim", isIntoEsim);

                        response = client.Execute(request);
                        var summaryResponse = JsonConvert.DeserializeObject<SummaryResponse>(response.Content);

                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            decimal SimReplacementPrice = summaryResponse.Price;
                            decimal SimReplacementPriceFinalCost = Math.Ceiling((SimReplacementPrice * multiplier)) / multiplier;
                            decimal EsimSIMVATAmount = Math.Ceiling(((SimReplacementPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal SIMCostVatIncluded = Math.Ceiling((SimReplacementPriceFinalCost + EsimSIMVATAmount) * multiplier) / multiplier;
                            if (SIMCostVatIncluded == 0)
                            {
                                number.SimReplacement.SkipPayment = true;
                                if (isIntoEsim) number.SimReplacement.ReplacementOperation = ereplacementOperation.eSIM.ToString();
                                else number.SimReplacement.ReplacementOperation = ereplacementOperation.SIM.ToString();
                                responseCode = ResponseCode.WaitingPaymentIdentification;
                                if (isIntoEsim)
                                {
                                    var _esimDetails = db.ESimDetails.Where(x => x.RegID == number.RegId && x.BookedNumberID == number.ID).ToList();
                                    if (_esimDetails.Count > 0 && _esimDetails != null) _esimDetails.ForEach(x => x.IsValid = false);
                                    ESimDetails SimDetails = (new ESimDetails
                                    {
                                        RegID = number.RegId ?? 0,
                                        //IMSI = IMSI,
                                        IsValid = true,
                                        IsESIM = isIntoEsim,
                                        BookedNumberID = number.ID
                                    });
                                    db.ESimDetails.Add(SimDetails);
                                }
                                db.SaveChanges();
                                return kNETPayment;
                            }
                            if (summaryResponse.isPaid)
                            {
                                responseCode = ResponseCode.SimReplacementAlreadyPaid;
                                return kNETPayment;
                            }

                            AmountWithVat = summaryResponse.Price;

                            var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = AmountWithVat, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIMChangeFee, ExtraDetails = MSISDN } };
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.SIMChangeFee.ToString();
                            servicePayment.ServiceId = (int)LP.WSC.Core.Utilites.Services.SIMChangeFee;
                        }
                        else
                        {

                        }
                    }
                    else if (Process.ToUpper() == "FAMILY")
                    {
                        decimal amount = 0;
                        PaymentsManagement paymentsmanagement = new PaymentsManagement();
                        string SimsList = "Payment For ";
                        try
                        {
                            string DeviceID = string.Empty;
                            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                            {
                                DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                            }
                            IRestResponse response = null;
                            RestClient client = new RestClient(ConfigurationManager.AppSettings["FamilySCAPIBaseSelectedPlans"]);
                            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["FamilyConfirmationApiURL"], Method.GET);
                            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                            request.AddHeader("Channelid", ChannelID);
                            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                            request.AddHeader("Virgin-Device-Id", DeviceID);
                            request.AddParameter("UIProcess", "Family", ParameterType.QueryString);

                            response = client.Execute(request);
                            if (response.StatusCode != System.Net.HttpStatusCode.OK)
                            {

                                responseCode = ResponseCode.InvalidMSISDN;
                                return kNETPayment;
                            }

                            cartResponse = JsonConvert.DeserializeObject<CartSummary>(response.Content);

                            decimal paymentAmount = 0;
                            var lstpayment = new List<PaymentItem>();
                            decimal multiplier = (decimal)Math.Pow(10, 2);
                            bool isPlansSelected = false;
                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {
                                paymentAmount = cartResponse.Payment.TotalVatIncluded;

                                foreach (FamilySimCard sim in cartResponse.SimCards)
                                {
                                    SimsList += "--" + sim.MSISDN;

                                    if (sim.Allowance != 0)
                                    {
                                        decimal Allowance = (decimal)sim.Allowance;
                                        decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                                        decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                        decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += AllowanceCostVatIncluded;
                                    }

                                    if (sim.PlanPrice != 0)
                                    {
                                        decimal planprice = (decimal)sim.PlanPrice;
                                        decimal PlanPriceFinalCost = Math.Round(planprice, 3); // Chaange for KWT
                                        decimal PlanPriceVATAmount = Math.Round((PlanPriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                                        decimal PlanPriceCostVatIncluded = Math.Round((PlanPriceFinalCost + PlanPriceVATAmount), 3); // Chaange for KWT

                                        lstpayment.Add(new PaymentItem() { Amount = PlanPriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                        amount += PlanPriceCostVatIncluded;
                                    }

                                    if (sim.DevicePrice != 0)
                                    {
                                        decimal DevicePrice = (decimal)sim.DevicePrice;
                                        decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                                        decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                        decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                                        lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                                        amount += DevicePriceCostVatIncluded;
                                    }

                                    decimal NumberCost = sim.NumberDiscountedPrice;
                                    decimal NumberFinalCost = Math.Round(NumberCost, 3); // Chaange for KWT
                                    decimal NumberVATAmount = Math.Round((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                                    decimal NumberCostVatIncluded = Math.Round((NumberFinalCost + NumberVATAmount), 3); // Chaange for KWT

                                    if (NumberCostVatIncluded > 0)
                                        lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                                    amount += NumberCostVatIncluded;
                                    if (sim.SimPrice != 0 && sim.DevicePrice == 0)
                                    {
                                        decimal SIMCost = !isPlansSelected ? (decimal)sim.SimPrice : 0;
                                        decimal SIMFinalCost = Math.Round(SIMCost, 3); // Chaange for KWT
                                        decimal SIMVATAmount = Math.Round((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                                        decimal SIMCostVatIncluded = Math.Round((SIMFinalCost + SIMVATAmount), 3); // Chaange for KWT
                                        if (SIMCostVatIncluded > 0)
                                            lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = sim.MSISDN });
                                        amount += SIMCost;
                                    }
                                    var ChildBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.initial);
                                    if (db.Access.Any(x => x.BookedNumberID == ChildBooked_Numbers.ID))
                                        paymentRequest.Benefited_UID = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.initial).CRMAccountID;
                                }


                                if (cartResponse.OutstandingAmount != 0)
                                {
                                    decimal OutstandingPrice = (decimal)cartResponse.OutstandingAmount;
                                    decimal OutstandingFinalCost = Math.Ceiling((OutstandingPrice * multiplier)) / multiplier;
                                    decimal OutstandingVATAmount = Math.Ceiling(((OutstandingFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                    decimal OutstandingVatIncluded = Math.Ceiling((OutstandingFinalCost + OutstandingVATAmount) * multiplier) / multiplier;

                                    lstpayment.Add(new PaymentItem() { Amount = OutstandingVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding, ExtraDetails = cartResponse.SimCards.FirstOrDefault().MSISDN });
                                    amount += OutstandingVatIncluded;
                                }
                            }

                            if (string.IsNullOrEmpty(emailAddresss))
                            {

                                responseCode = ResponseCode.EmailIsNullOrEmpty;
                                return kNETPayment;
                            }

                            if (number == null)
                            {
                                number = db.Booked_Numbers.Where(n => n.RegId == userReg.ID && n.ReservationStatus == 8 && n.BookingStatus == 1 && n.IsPrimary).FirstOrDefault();
                            }
                            string MainUaid = userReg.AccountNumber;
                            if (MainUaid == null)
                            {
                                MainUaid = number.CRMAccountID;
                            }
                            paymentRequest.Items = lstpayment.ToArray();
                            paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER.ToString();
                            servicePayment.ServiceId = (int)LP.WSC.Core.Utilites.Services.FamilyPayment;
                            Booked_Numbers PrimaryNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == userReg.ID && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary);
                            servicePayment.MSISDN = PrimaryNumber.BookedNumber != null ? PrimaryNumber.BookedNumber : number.BookedNumber;
                            AmountWithVat = amount;
                            //--check If the MSISDN --------------

                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, "FamilyKNETPayment");
                            responseCode = ResponseCode.FAILED;
                            return kNETPayment;
                        }


                    }
                    else
                    {
                        responseCode = ResponseCode.InvalidProcessName;
                        return kNETPayment;
                    }

                    paymentresponse = paymentgateway.Pay(paymentRequest, MSISDN);


                    servicePayment.PaymentTransactionId = paymentresponse.PaymentTransactionsId;
                    if (Process.ToUpper() != "FAMILY")
                    {
                        servicePayment.MSISDN = number != null ? number.BookedNumber : Booked_NumbersForAccessNumber.BookedNumber;
                    }
                    servicePayment.CreationDate = DateTime.Now;
                    servicePayment.RegId = regId;
                    servicePayment.PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.KNet;
                    servicePayment.Amount = AmountWithVat;
                    servicePayment.PAYID = paymentresponse.PAYID;
                    servicePayment.OrderID = paymentresponse.OrderId;

                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();

                    if (Process.ToUpper() == "FAMILY")
                    {
                        foreach (FamilySimCard sim in cartResponse.SimCards)
                        {
                            Booked_Numbers paidNumber = db.Booked_Numbers.Where(n => n.BookedNumber == sim.MSISDN && n.ReservationStatus == 1 && n.BookingStatus == 0).FirstOrDefault();
                            paidNumber.ServicePayment = servicePayment;
                            paidNumber.ServicePaymentId = servicePayment.ID;
                            //Add Payment on the user selected plan table 
                            UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == paidNumber.ID && x.RegId == paidNumber.RegId);
                            if (UserPlan != null && UserPlan.ServicePaymentId == null)
                                UserPlan.ServicePayment = servicePayment;
                            else if (UserPlan != null && UserPlan.ServicePaymentId != null && !(db.ServicePayment.Any(x => x.ID == UserPlan.ServicePaymentId && x.ServiceId == 22 && x.IsServiceDelivered == true && x.IsConfirmed == true)))
                            {
                                UserPlan.ServicePayment = servicePayment;
                                UserPlan.ServicePaymentId = servicePayment.ID;
                            }
                            //number.ServicePayment = servicePayment;
                            //UserSelectedPlan userPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == userReg.ID && x.BookedNumberId == number.ID);
                            //if (userPlan != null && userPlan.ServicePaymentId == null)
                            //    userPlan.ServicePayment = servicePayment;
                            //else if (userPlan != null && userPlan.ServicePaymentId != null && !(db.ServicePayment.Any(x => x.ID == userPlan.ServicePaymentId && x.ServiceId == 22 && x.IsServiceDelivered == true && x.IsConfirmed == true)))
                            //    userPlan.ServicePayment = servicePayment;
                        }
                        db.SaveChanges();
                    }


                    if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        number.SimReplacement.ServesPaymentId = servicePayment.ID;
                        responseCode = 0;
                        return kNETPayment;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        kNETPayment.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        kNETPayment.OrderID = paymentresponse.OrderId;
                        kNETPayment.Status = "2";
                        if (Process.ToUpper() == "SIM_REPLACEMENT")
                        {
                            number.SimReplacement.ServesPaymentId = servicePayment.ID;
                            if (isIntoEsim)
                            {
                                List<ESimDetails> _esimDetails = new List<ESimDetails>();
                                _esimDetails = db.ESimDetails.Where(x => x.RegID == number.RegId && x.BookedNumberID == number.ID).ToList();
                                if (_esimDetails.Count > 0 && _esimDetails != null) _esimDetails.ForEach(x => x.IsValid = false);
                                ESimDetails SimDetails = (new ESimDetails
                                {
                                    RegID = number.RegId ?? 0,
                                    //IMSI = IMSI,
                                    IsValid = true,
                                    IsESIM = isIntoEsim,
                                    BookedNumberID = number.ID
                                });
                                db.ESimDetails.Add(SimDetails);
                            }
                        }
                        db.SaveChanges();
                        responseCode = ResponseCode.WaitingPaymentIdentification;

                        return kNETPayment;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        kNETPayment.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.Thecardisalreadyinuse;
                        return kNETPayment;
                    }
                    else
                    {
                        kNETPayment.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        return kNETPayment;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "KNETPayment");
                    responseCode = ResponseCode.FAILED;
                    return kNETPayment;
                }

            }
        }

        public DataContact.RegisterCCWVerify.booleanResult ConfirmZeroPayment(int regId)
        {
            string ChannelID = (string)HttpClientContext.Get("ChannelID");
            using (WSCEntities db = new WSCEntities())
            {
                var userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                if (userSelectedPlan == null)
                {
                    return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.NoPlansSelected].Result };
                }
                else
                {
                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }

                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);
                    request.AddParameter("deliveryMethod", "", ParameterType.QueryString);

                    response = client.Execute(request);
                    var summaryResponse = JsonConvert.DeserializeObject<ConfirmationResponse>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        if (/*summaryResponse.IsNumberPaid && summaryResponse.isPlanPaid &&*/ summaryResponse.TotalAmountVatIncluded == 0)
                        {
                            var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 1);
                            if (bookedNumber != null)
                            {
                                IRestResponse CommitResponse = null;
                                RestClient Commitclient = new RestClient(ConfigurationManager.AppSettings["NumberSCAPIBaseURL"]);
                                RestRequest Commitrequest = new RestRequest(ConfigurationManager.AppSettings["commitReservationApiURL"], Method.POST);
                                Commitrequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                Commitrequest.AddParameter("bookingCode", bookedNumber.NumberBookingCode, ParameterType.QueryString);
                                Commitrequest.AddHeader("Channelid", ChannelID);
                                Commitrequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                Commitrequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                Commitrequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                Commitrequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                                Commitrequest.AddHeader("Virgin-Device-Id", DeviceID);
                                CommitResponse = Commitclient.Execute(Commitrequest);

                                if (CommitResponse.StatusCode != System.Net.HttpStatusCode.OK)
                                {
                                    return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result };

                                }
                            }
                            else
                            {
                                return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result };
                            }

                            userSelectedPlan.IsPlanPaid = true;
                            db.SaveChanges();
                        }
                        else
                        {
                            return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.PlansNotPaid].Result };
                        }

                    }
                    else
                    {
                        return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.NoPlansSelected].Result };
                    }




                }
            }



            return new DataContact.RegisterCCWVerify.booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
        }



        public RegisterCreditCardWithVerificationResults CompleteOnboardingPayment(string CVV, int PaymentMethodId, int regId, out ResponseCode responseCode)
        {
            string deviceId = string.Empty;
            string Url = string.Empty;
            decimal amount = 0;
            var paymentgateway = new PaymentGateWayAPIs();
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID")/* System.ServiceModel.Web.WebOperationContext.Current?.IncomingRequest?.Headers["ChannelID"]*/ ?? "Web";
            string PlanVanityIDs = string.Empty;
            PaymentClientResponse paymentresponse;
            Booked_Numbers initialToChangeNumber = null;
            POPlanServices planServices = new POPlanServices();
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            using (WSCEntities db = new WSCEntities())
            {
                //-----------------------------block Payment if the customer Ask for delivery 
                if (BlockPaymentAfterDelivery)
                {
                    bool IsTripCompleted = false;
                    DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                    DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {

                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                        {
                            int DeliveryOperation = 0;
                            try
                            {
                                IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
                                tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);

                                if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED" && tripInfo.status != "TRIP_ENDED")
                                {

                                    responseCode = ResponseCode.youcantpaywhilethedeliveryrequestinprogress;
                                    return CreditCard;
                                }
                            }
                            catch (Exception ex)
                            {
                                delivery = null;
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
                            }


                        }
                    }
                }
                //----------------------------------------------------------------------------
                try
                {
                    //------------------------Get The payment method by PaymentMethodId---------------------------
                    UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1 && p.CreditID == PaymentMethodId);
                    if (userCreditCard == null)
                    {
                        responseCode = ResponseCode.SavedCreditCardNotFound;
                        return CreditCard;
                    }
                    if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                    {
                        responseCode = ResponseCode.TheCreditCardHadBeenExpired;
                        return CreditCard;
                    }
                    bool skipPendingPaymentCheck = false;

                    if (paymentsmanagement.CheckPendingPayments((int)LP.WSC.Core.Utilites.Services.OneTimeRecharge, regId, skipPendingPaymentCheck))
                    {
                        responseCode = ResponseCode.PendingPayments;
                        return CreditCard;
                    }

                    //CVV = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(CVV);
                    var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    if (number != null)
                    {
                        initialToChangeNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    }
                    else
                    {
                        responseCode = ResponseCode.NoReservedNumber;
                        return CreditCard;
                    }
                    //if (db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive))
                    //{
                    //    responseCode = ResponseCode.YourCreditCardAlreadyRegistered;
                    //    return CreditCard;
                    //}
                    if (number != null)
                    {
                        if (initialToChangeNumber == null)
                            number.BookingExpiryDate = number.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        else
                            initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
                        db.SaveChanges();
                    }
                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    bool isPlanPaid = Convert.ToBoolean(planServices.GetProductByCode(Convert.ToInt32(userReg.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x?.Key?.ToLower() == Core.Utilites.FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value);

                    string plansList = string.Empty;



                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }

                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], Method.GET);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Device-Id", DeviceID);

                    response = client.Execute(request);
                    var summaryResponse = JsonConvert.DeserializeObject<ConfirmationResponse>(response.Content);

                    decimal paymentAmount = 0;
                    var lstpayment = new List<PaymentItem>();
                    decimal multiplier = (decimal)Math.Pow(10, 2);
                    bool isPlansSelected = false;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        paymentAmount = summaryResponse.TotalAmountVatIncluded;
                        isPlansSelected = summaryResponse.SavedPlans.Count() > 0 && summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                        if (summaryResponse.SavedPlans.Any(x => x.Plans != null))
                        {
                            plansList = summaryResponse.NumberDetails.Cateogry;
                            plansList += "-" + string.Join("-", summaryResponse.SavedPlans[0].Plans.Select(p => p.Name).ToList());
                        }

                        if (summaryResponse.SavedPlans != null && summaryResponse.SavedPlans.Count > 0)
                        {
                            decimal planCost = (decimal)summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                            decimal planFinalCost = Math.Round(planCost, 3); // Chaange for KWT
                            decimal plansVATAmount = Math.Round((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal plansCostVatIncluded = Math.Round((planFinalCost + plansVATAmount), 3); // Chaange for KWT

                            if (plansCostVatIncluded > 0)
                            {
                                string plansListId = string.Join(",", summaryResponse.SavedPlans[0].Plans.Select(p => p.ID).ToList());
                                lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = plansListId });
                            }

                        }
                        if (summaryResponse.Extras != null && summaryResponse.Extras.Count > 0)
                        {
                            decimal ExtrasCost = (decimal)summaryResponse.Extras.Sum(p => p.Price);
                            decimal ExtrasFinalCost = Math.Round(ExtrasCost, 3); // Chaange for KWT
                            decimal ExtrasVATAmount = Math.Round((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal ExtrasCostVatIncluded = Math.Round((ExtrasFinalCost + ExtrasVATAmount), 3); // Chaange for KWT

                            lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        }

                        if (summaryResponse.IsNumberPaid == false)
                        {
                            decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.DiscountedPrice; //: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
                            decimal NumberFinalCost = Math.Round(NumberCost, 3); // Chaange for KWT
                            decimal NumberVATAmount = Math.Round((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal NumberCostVatIncluded = Math.Round((NumberFinalCost + NumberVATAmount), 3); // Chaange for KWT

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                            decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
                            if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
                            decimal SIMFinalCost = Math.Round(SIMCost, 3); // Chaange for KWT
                            decimal SIMVATAmount = Math.Round((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])), 3); // Chaange for KWT
                            decimal SIMCostVatIncluded = Math.Round((SIMFinalCost + SIMVATAmount), 3); // Chaange for KWT
                            if (SIMCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                            if (summaryResponse.NumberDetails.IsMNP && summaryResponse.OutstandingAmount > 0)
                            {
                                lstpayment.Add(new PaymentItem() { Amount = (decimal)summaryResponse.OutstandingAmount, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.MNPOutstanding, ExtraDetails = number.BookedNumber });
                            }
                        }
                    }


                    if (string.IsNullOrEmpty(emailAddresss))
                    {
                        responseCode = ResponseCode.EmailIsNullOrEmpty;
                        return CreditCard;
                    }
                    //int currentCreditCardId = -99;
                    //UserCreditCard credit = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive /*&& p.PaymentType == (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort*/);
                    //if (credit != null)
                    //{
                    //    currentCreditCardId = credit.CreditID;
                    //}

                    PaymentRequest paymentRequest = new PaymentRequest();
                    paymentRequest.CVV = CVV;
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = userReg.AccountNumber;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                    //if (string.IsNullOrWhiteSpace(plansList))
                    //    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + number.BookedNumber;
                    //else
                    //    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + number.BookedNumber + "_" + plansList;

                    if (string.IsNullOrWhiteSpace(plansList))
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING.ToString() + "_" + number.BookedNumber;
                    else if (number.ReservationStatus == (int)ReservationType.commit)
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + plansList;
                    else
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.NUMBER_BOOKING.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + number.BookedNumber + "_" + plansList;


                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = userReg.AccountNumber;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                    paymentRequest.CardId = userCreditCard.CreditID;

                    paymentresponse = paymentgateway.Pay(paymentRequest, summaryResponse.NumberDetails.MSISDN);

                    //usedCardId
                    //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", CustomerName, "", "", emailAddresss, userIp, "Onboarding"/*Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() */+ "_" + number.BookedNumber + "_" + plansList, lstpayment.ToArray(), userReg.AccountNumber, ChannelID);


                    int serviceId = (int)LP.WSC.Core.Utilites.Services.Onboarding;

                    var servicePayment = new ServicePayment
                    {
                        PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                        ServiceId = serviceId,
                        MSISDN = number.BookedNumber,
                        CreationDate = DateTime.Now,
                        RegId = regId,
                        PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                        Amount = paymentAmount,
                        PAYID = paymentresponse.PAYID,
                        OrderID = paymentresponse.OrderId
                    };
                    db.ServicePayment.Add(servicePayment);
                    db.SaveChanges();

                    if (paymentresponse.Acquirer_Response_Code != null && (paymentresponse.Acquirer_Response_Code == "00" || paymentresponse.Acquirer_Response_Code == "0"))
                    {

                        // call Confirm Payment 

                        IRestResponse Response = null;
                        RestClient ConfirmClient = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseConfirmURL"]);
                        RestRequest ConfirmRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmRegistrationAndCommitNumberApiURL"], Method.POST);

                        ConfirmRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        ConfirmRequest.AddHeader("Channelid", ChannelID);
                        ConfirmRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        ConfirmRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        ConfirmRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        ConfirmRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        ConfirmRequest.AddHeader("Virgin-Device-Id", DeviceID);
                        ConfirmRequest.AddParameter("orderId", paymentresponse.OrderId, ParameterType.QueryString);
                        ConfirmRequest.AddParameter("status", paymentresponse.Status, ParameterType.QueryString);
                        ConfirmRequest.AddParameter("bookingCode", number.NumberBookingCode, ParameterType.QueryString);


                        Response = ConfirmClient.Execute(ConfirmRequest);
                        var ConfirmResponse = JsonConvert.DeserializeObject<ConfirmRegisterCreditCardWithVerificationResult>(Response.Content);

                        if (ConfirmResponse.Response.Code == 0)
                        {
                            responseCode = ResponseCode.Success;

                            Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                            return CreditCard;
                        }
                        else
                        {

                            CreditCard.Response.Code = ConfirmResponse.Response.Code;
                            CreditCard.Response.ErrorMessage = ConfirmResponse.Response.ErrorMessage;
                            CreditCard.Response.IsSuccess = false;
                            responseCode = 0;
                            return CreditCard;
                        }
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
                    {
                        responseCode = 0;


                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));



                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 20)
                    {
                        CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
                        CreditCard.OrderID = paymentresponse.OrderId;
                        CreditCard.Status = "2";
                        db.SaveChanges();
                        responseCode = ResponseCode.WaitingPaymentIdentification;
                        //if (SaveCard)
                        //{
                        //    try
                        //    {

                        //        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "Waiting Payment Identification.", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

                        //    };
                        //}

                        return CreditCard;
                    }
                    else if (Convert.ToInt32(paymentresponse.Status) == 5)
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.Thecardisalreadyinuse;

                        //if (SaveCard)
                        //    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "The card is already in use", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                        return CreditCard;
                    }
                    else
                    {
                        CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                        db.SaveChanges();
                        responseCode = ResponseCode.PaymentError;
                        HttpClientContext.Add("ResponseCode", "PaymentError");
                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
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



        //    private bool CancelUnpaidNumber(Booked_Numbers NumberDetails)
        //    {
        //        int responseCode = -1;
        //        responseCode = NumberBookingAPIs.UnReserveNumber(NumberDetails.BookedNumber);
        //        if (responseCode == 0)
        //        {
        //            using (WSCEntities db = new WSCEntities())
        //            {

        //                NumberDetails.ReservationStatus = (int)ReservationType.cancel;
        //                NumberDetails.CancelReservationTime = DateTime.Now;
        //                db.SaveChanges();
        //                return true;
        //            }



        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }

        //    private bool ReReservePaidNumber(string paidNumber, out string BookingCode)
        //    {
        //        BookingCode = null;

        //        string ChannelID = "Android";
        //        if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
        //        {
        //            ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
        //        }
        //        string DeviceID = string.Empty;
        //        if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
        //        {
        //            DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
        //        }
        //        IRestResponse response = null;
        //        RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseNumbersURL"]);
        //        RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ReservationApiURL"], Method.POST);
        //        request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //        request.AddHeader("Channelid", ChannelID);
        //        request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
        //        request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //        request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //        request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //        request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
        //        request.AddParameter("MSISDN", paidNumber, ParameterType.QueryString);

        //        response = client.Execute(request);
        //        ReservationResponse Resresult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);
        //        if (Resresult.Response.IsSuccess)
        //        {
        //            BookingCode = Resresult.bookingCode;
        //            return true;
        //        }
        //        else
        //            return false;



        //    }
        //}
        public DataContact.RegisterCCWVerify.checkAuthorizeStatusResponse checkAuthorizeStatus(int regId)
        {

            string deviceId = string.Empty;
            string Url = string.Empty;
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            POPlanServices planServices = new POPlanServices();
            DataContact.RegisterCCWVerify.checkAuthorizeStatusResponse result = new DataContact.RegisterCCWVerify.checkAuthorizeStatusResponse();
            var lstpayment = new List<PaymentItem>();
            string plansList = string.Empty;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    ServicePayment Payment = db.ServicePayment.Where(x => x.RegId == regId && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment 
                    || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding 
                    || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard)).OrderByDescending(x=>x.ID).FirstOrDefault();
                    
                    if (Payment != null && Payment.PaymentStatus != (int)Core.Utilites.PaymentStatus.Void)
                    {
                        //var id = 72372;
                        var PaymentStatus = paymentgateway.CheckPaymentStatusV3(Payment.PaymentTransactionId ?? 0);
                        if (PaymentStatus.Status == 21)
                        {
                            var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId).ToList();
                            if (customerAgeRange != null && customerAgeRange.Count() > 0)
                            {
                                List<int> SubRegID = customerAgeRange.Select(x => (int)x.SubRegId).ToList();
                                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => SubRegID.Any(y => y == x.RegId) && (x.ReservationStatus == 3 || x.ReservationStatus == 1) && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);

                                if (number != null)
                                {
                                    number.ReservationStatus = (int)ReservationType.initial;
                                    number.ServicePaymentId = null;
                                    var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == number.ID);
                                    ifUserHadServicePaymentId.ServicePaymentId = null;
                                    ifUserHadServicePaymentId.IsPlanPaid = false;
                                    Payment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    result.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                                    return result;
                                }
                            }
                            else
                            {
                                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 3 || x.ReservationStatus==1) && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);

                                if (number != null)
                                {
                                    number.ReservationStatus = (int)ReservationType.initial;
                                    number.ServicePaymentId = null;
                                    var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == number.ID);
                                    ifUserHadServicePaymentId.ServicePaymentId = null;
                                    ifUserHadServicePaymentId.IsPlanPaid = false;
                                    Payment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;
                                    var cardTRemove = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive).ToList();
                                    if(cardTRemove.Count>0)
                                    db.UserCreditCard.RemoveRange(cardTRemove);

                                    db.SaveChanges();
                                }
                                else
                                {
                                    result.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                                    return result;
                                }
                            }
                            result.IsExpired = true;
                        }
                        else if (PaymentStatus.Status == 20)
                        {
                            result.IsExpired = false;
                        }
                    }
                    else if (Payment!=null && Payment.PaymentStatus == (int)Core.Utilites.PaymentStatus.Void)
                    {
                        var customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId).ToList();
                        if (customerAgeRange != null && customerAgeRange.Count() > 0)
                        {
                            List<int> SubRegID = customerAgeRange.Select(x => (int)x.SubRegId).ToList();
                            Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => SubRegID.Any(y => y == x.RegId) && (x.ReservationStatus == 3 || x.ReservationStatus == 1) && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);

                            if (number != null)
                            {
                                number.ReservationStatus = (int)ReservationType.initial;
                                number.ServicePaymentId = null;
                                var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == number.ID);
                                ifUserHadServicePaymentId.ServicePaymentId = null;
                                ifUserHadServicePaymentId.IsPlanPaid = false;
                                Payment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;
                                db.SaveChanges();
                            }
                            else
                            {
                                result.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                                return result;
                            }
                        }
                        else
                        {
                            Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 3 || x.ReservationStatus == 1) && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);


                            if (number != null)
                            {
                                number.ReservationStatus = (int)ReservationType.initial;
                                number.ServicePaymentId = null;
                                var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == number.ID);
                                ifUserHadServicePaymentId.ServicePaymentId = null;
                                ifUserHadServicePaymentId.IsPlanPaid = false;
                                Payment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;
                                var cardTRemove = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive).ToList();
                                if (cardTRemove.Count > 0)
                                    db.UserCreditCard.RemoveRange(cardTRemove);
                                db.SaveChanges();
                            }
                            else
                            {
                                result.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                                return result;
                            }
                        }
                        result.IsExpired = true;

                    }
                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.Notfoundanydata].Result;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    result.Response.ErrorMessage = ex.Message;
                    return result;
                }

            }
            return result;

        }
        public DataContact.RegisterCCWVerify.booleanResult CancelOnboarding(int regId)
        {

            string deviceId = string.Empty;
            string Url = string.Empty;
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            POPlanServices planServices = new POPlanServices();
            DataContact.RegisterCCWVerify.booleanResult result = new DataContact.RegisterCCWVerify.booleanResult();
            var lstpayment = new List<PaymentItem>();
            string plansList = string.Empty;
            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    Registration UserRegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                    Booked_Numbers UserCommitNumber = UserRegistrationDetails.Booked_Numbers.FirstOrDefault(x => x.RegId == regId &&
                    (x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);
                    if (UserCommitNumber != null)
                    {

                        var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID/*&& x.ServicePaymentId != null*/);

                        if (ifUserHadServicePaymentId != null)
                        {
                            NumberBookingAPIs.UnReserveNumber(UserCommitNumber.BookedNumber);
                            if (ifUserHadServicePaymentId.ServicePayment != null)
                            {
                                var userServicePaymentId = ifUserHadServicePaymentId.ServicePaymentId ?? 0;
                                var servicePayment = db.ServicePayment.FirstOrDefault(x => x.ID == userServicePaymentId && x.IsConfirmed == true && x.RegId == UserRegistrationDetails.ID);
                                PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
                                UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                UpdateAuthorizeRequest.AuthID = servicePayment.PAYID;
                                UpdateAuthorizeRequest.Subscribername = null;
                                UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                UpdateAuthorizeRequest.Channel = null;
                                UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + UserCommitNumber.BookedNumber + "_Void";
                                UpdateAuthorizeRequest.Ownertelno = null;
                                UpdateAuthorizeRequest.Ownertown = null;
                                UpdateAuthorizeRequest.Device = null;
                                UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                UpdateAuthorizeRequest.IsSuccess = false;
                                UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;

                                var parameterList = new List<EventParam>();

                                parameterList.Add(new EventParam() { Name = "MSISDN", Value = servicePayment.MSISDN });
                                parameterList.Add(new EventParam() { Name = "Amount", Value = servicePayment.Amount.ToString() });
                                var notification = new NotificationEngine();
                                notification.CallNotification("ConfirmRegistration/OnboardingPaymentAuthorize", UserCommitNumber.Email, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();
                            }
                            UserCommitNumber.ReservationStatus = (int)ReservationType.cancel;
                            UserCommitNumber.CancelReservationTime = DateTime.Now;
                            UserCommitNumber.ServicePaymentId = null;
                            if (UserCommitNumber.IsMNP)
                            {
                                UserCommitNumber.MNPStatusID = (int)eMNPStatus.Cancel;
                                UserCommitNumber.IsHidden = true;
                            }
                            UserRegistrationDetails.Email = "";
                            if (UserRegistrationDetails.CustomerEligibililtyID != null)
                            {
                                db.CustomerEligibililty.RemoveRange(db.CustomerEligibililty.Where(x => x.ID == UserRegistrationDetails.CustomerEligibililtyID).AsEnumerable());
                                UserRegistrationDetails.CustomerEligibililtyID = null;
                            }
                            db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID).AsEnumerable());
                            db.ESimDetails.RemoveRange(db.ESimDetails.Where(x => x.RegID == regId && x.BookedNumberID == UserCommitNumber.ID).AsEnumerable());
                            db.CustomerContactInfo.RemoveRange(db.CustomerContactInfo.Where(x => x.RegId == regId).AsEnumerable());
                            db.CustomerFlowStatusFlags.RemoveRange(db.CustomerFlowStatusFlags.Where(x => x.RegId == regId).AsEnumerable());
                            var absherDetails=db.AbsherDetails.Where(x => x.RegID == regId && x.IsValid == true).ToList();
                            foreach(var item in absherDetails)
                            {
                                item.IsValid = false;
                            }
                            var cardTRemove = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive).ToList();
                            if (cardTRemove.Count > 0)
                                db.UserCreditCard.RemoveRange(cardTRemove);
                            db.SaveChanges();

                        }
                    }
                    else
                    {
                        result.Response = (new ValidationMsg())[ResponseCode.BookingCancelled].Result;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return result;
                }

            }
            return result;

        }
    }
}


