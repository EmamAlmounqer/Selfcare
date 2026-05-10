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
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using LP.WSC.Core.eNETIntegration;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System.Net.Mail;
using LP.WSC.Core.TraccarProxy;
using LP.Core.Utilities.CredentialStore.Base;
using Service = LP.WSC.Core.POPlanServices.Service;

namespace LP.WSC.Micro.RegisterCCWVerify.V2.API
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
        private bool IsKSA = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKSA"] ?? "false");
        private string CRMOnboardingPayment = System.Configuration.ConfigurationManager.AppSettings[" CRMOnboardingPayment"];
        private static int CheckOldPaymentperiod = Convert.ToInt16(ConfigurationManager.AppSettings["CheckOldPaymentperiod"]);
        private static string _eSBSubscriberURL = ConfigurationManager.AppSettings["ESBSubscriberURL"];
        private int MaximumCountOfCommitReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfCommitReservedNumbers"]);
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;
        private int MNPRejected = (int)ReservationType.MNPRejected;
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string TicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureTicketCategory"];
        private string SubTicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureSubTicketCategory"];
        private string contactNumberForCRMTicket = System.Configuration.ConfigurationManager.AppSettings["contactNumberForCRMTicket"];
        public PaymentMethodsResponse UserPaymentMethods(string MSISDN, int regId)
        {
            int PaymentMethodId = 0;

            var paymentgateway = new PaymentGateWayAPIs();
            PaymentMethodsResponse Results = new PaymentMethodsResponse();
            Results.PaymentMethods = new List<PaymentMethodCreditCard>();
            List<UserCreditCard> UserPaymentMethod = new List<UserCreditCard>();
            int ChildUserPaymentMethod = 0;
            //PaymentMethod _paymentmethode = new PaymentMethod();
            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    Booked_Numbers BookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit /*&& x.BookingStatus == 1*/);
                    if (BookedNumberDetails != null)
                    {
                        Access AccessDetails = db.Access.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.RegID == regId && x.AccessTypeID == 1);
                        if (BookedNumberDetails.RegId == regId || AccessDetails != null)
                        {
                            Threshold ThresholdDetails = db.Threshold.FirstOrDefault(x => x.BookedNumberID == BookedNumberDetails.ID && x.IsActive == 1 && x.TypeID == 3);
                            if (ThresholdDetails != null)
                            {
                                PaymentMethodId = ThresholdDetails.CardId ?? 0;
                                if (PaymentMethodId != 0) ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.CreditID == PaymentMethodId)?.CreditID ?? 0;
                                else ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.IsDefultforRecurringPayment == true)?.CreditID ?? 0;

                            }
                            else
                            {
                                ChildUserPaymentMethod = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive == true && x.IsDefultforRecurringPayment == true)?.CreditID ?? 0;
                            }

                        }
                        else
                        {
                            Results.PaymentMethods = new List<PaymentMethodCreditCard>();
                        }
                    }
                    else
                    {
                        Results.PaymentMethods = new List<PaymentMethodCreditCard>();
                    }
                }

                UserPaymentMethod = db.UserCreditCard.Where(x => x.RegID == regId && x.IsActive == true).ToList();

                if (UserPaymentMethod.Count != 0)
                {

                    foreach (var Paymentmethod in UserPaymentMethod)
                    {
                        bool SupportRecurringPayment = false;
                        PaymentMethodCreditCard _paymentmethode = new PaymentMethodCreditCard();
                        string _method = null;
                        LP.WSC.Core.wsPaymentGateWay.CreditCardRegistrationResponse creditCard = paymentgateway.GetCreditCardInfo(Paymentmethod.CreditID);
                        _method = creditCard.PaymentChannel == ePaymentChannelID.ApplePayPayFort || creditCard.PaymentChannel == ePaymentChannelID.ApplePayTap ? ePaymentTypes.ApplePay.ToString() : "CreditCard";
                        //if (creditCard.PaymentChannel == ePaymentChannelID.ApplePayPayFort || creditCard.PaymentChannel == ePaymentChannelID.ApplePayTap) _method = "CreditCard";
                        //else _method = ePaymentTypes.ApplePay.ToString();
                        if (!string.IsNullOrEmpty(creditCard.ExpiryDate))
                        {
                            DateTime dateTime = DateTime.Parse((creditCard != null) ? creditCard.ExpiryDate : null);
                            _paymentmethode.ExpiryDate = WSCExtensions.ToWSCFormat(dateTime, false);
                        }
                        else
                            _paymentmethode.ExpiryDate = string.Empty;
                        int AllowedRecurringPayment = paymentgateway.GetCardBlockingById(Paymentmethod.CreditID);
                        if (AllowedRecurringPayment == 0) SupportRecurringPayment = true;
                        _paymentmethode.IsDefaultForNonRecurring = Paymentmethod.IsDefaultForTopUp;
                        _paymentmethode.IsDefultforRecurringPayment = Paymentmethod.IsDefultforRecurringPayment ?? false;
                        _paymentmethode.info = "";
                        _paymentmethode.method = _method;//Enum.GetName(typeof(eMethodID), Paymentmethod.PaymentType); 
                        _paymentmethode.SupportRecurringPayment = SupportRecurringPayment;
                        _paymentmethode.Id = Paymentmethod.CreditID;
                        _paymentmethode.CARDNO = creditCard.CARDNO;
                        _paymentmethode.HolderName = creditCard.HolderName;

                        if (creditCard.PaymentChannel == ePaymentChannelID.ApplePayPayFort) _paymentmethode.CardType = _method;
                        else _paymentmethode.CardType = creditCard.CardType;

                        if (ChildUserPaymentMethod != 0)
                        {
                            if (_paymentmethode.Id != ChildUserPaymentMethod)
                            {
                                _paymentmethode.IsDefultforRecurringPayment = false;
                            };
                        }

                        Results.PaymentMethods.Add(_paymentmethode);


                    }


                }
                else
                {
                    Results.PaymentMethods = new List<PaymentMethodCreditCard>();
                }

                bool IsKWT = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKWT"] ?? "false");
                bool AddKnetCardPayment = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["AddKnetCardPayment"] ?? "false");

                if (IsKWT && AddKnetCardPayment)
                {
                    var KnetCreditCard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.CreditID == 0);

                    if (KnetCreditCard == null)
                    {
                        PaymentMethodCreditCard knetPayment = new PaymentMethodCreditCard();
                        knetPayment.Id = 0;
                        knetPayment.method = "KNET";
                        knetPayment.info = "";
                        knetPayment.CARDNO = "KNET";
                        knetPayment.HolderName = "KNET";
                        knetPayment.CardType = "KNET";
                        knetPayment.IsDefaultForNonRecurring = false;
                        knetPayment.IsDefultforRecurringPayment = false;
                        knetPayment.SupportRecurringPayment = false;
                        Results.PaymentMethods.Add(knetPayment);
                    }
                    else
                    {
                        var KnetCard = Results.PaymentMethods.FirstOrDefault(x => x.Id == 0);
                        if (KnetCard != null)
                        {
                            KnetCard.CARDNO = "KNET";
                            KnetCard.HolderName = "KNET";
                            KnetCard.CardType = "KNET";
                        }
                    }
                }
            }

            return Results;
        }

        public CheckCCEligibilityResult CheckEligibility(string ALIAS, string CardNumber, string ExpiryDate, out ResponseCode responseCode)
        {
            CheckCCEligibilityResult checkcceligibilityresult = new CheckCCEligibilityResult();
            var paymentgateway = new PaymentGateWayAPIs();
            string decodedUrl = string.Empty;
            Uri myUri = null;
            try
            {

                string card_number = CardNumber;
                string expiry_date = ExpiryDate;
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
                LP.WSC.Core.Logs.Logs.Error(ex, "CheckEligibilityWithoutfortResponse-CardNumber-ExpiryDate:" + CardNumber + ExpiryDate);
                responseCode = ResponseCode.Success;
                return checkcceligibilityresult;
            }
        }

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
                        int CheckSupportRecurringPayment = paymentgateway.GetCardBlockingById(paymentresponse.CreditCardId);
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
                        if (!string.IsNullOrEmpty(paymentresponse.Processor_Response_Code))
                        {
                            responseCode = paymentgateway.ErrorMapping(int.Parse(paymentresponse.Processor_Response_Code));
                            
                        }
                        else
                        {
                            responseCode = ResponseCode.PaymentError;
                        }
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
            AuthorizeClientResponse Authpaymentresponse;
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
                    ServicePayment oldPayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == regId && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard) && x.PaymentStatus!= (int)Core.Utilites.PaymentStatus.Void);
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
                            decimal planFinalCost = Math.Ceiling((planCost * multiplier)) / multiplier;
                            decimal plansVATAmount = Math.Ceiling(((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal plansCostVatIncluded = Math.Ceiling((planFinalCost + plansVATAmount) * multiplier) / multiplier;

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
                            decimal ExtrasFinalCost = Math.Ceiling((ExtrasCost * multiplier)) / multiplier;
                            decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal ExtrasCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;

                            lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        }

                        if (summaryResponse.IsNumberPaid == false)
                        {
                            decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.DiscountedPrice;//: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
                            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                            decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
                            if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
                            decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                            decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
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
                    int serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;

                    if (SaveCard)
                    {
                        if (paymentAmount <= 0 || isPlanPaid)
                            return RegisterCCWVerificationPayFort(regId.ToString(), ALIAS, CustomerName, out responseCode);
                        if (IsKSA)
                        {
                            return AuthorizePayment(lstpayment, ALIAS, plansList, userReg, number, SaveCard, summaryResponse, regId, paymentAmount, out responseCode);
                        }
                        else
                        {

                            serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;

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
                        if (IsKSA)
                        {
                            return AuthorizePayment(lstpayment, ALIAS, plansList, userReg, number, SaveCard, summaryResponse, regId, paymentAmount, out responseCode);
                        }
                        else
                        {
                            serviceId = (int)LP.WSC.Core.Utilites.Services.Onboarding;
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
                        }
                        //usedCardId
                        //paymentresponse = paymentgateway.RegisterCreditCardWithPayment(ALIAS, "", "", CustomerName, "", "", emailAddresss, userIp, "Onboarding"/*Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() */+ "_" + number.BookedNumber + "_" + plansList, lstpayment.ToArray(), userReg.AccountNumber, ChannelID);
                    }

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
                        OrderID = paymentresponse.OrderId,
                        IsConfirmed = false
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
                        if (!string.IsNullOrEmpty(paymentresponse.Processor_Response_Code))
                        {
                            responseCode = paymentgateway.ErrorMapping(int.Parse(paymentresponse.Processor_Response_Code));

                        }
                        else
                        {
                            responseCode = ResponseCode.PaymentError;
                        }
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
        private RegisterCreditCardWithVerificationResults AuthorizePayment(List<PaymentItem> lstpayment, string ALIAS, string plansList, Registration userReg, Booked_Numbers number, bool SaveCard, ConfirmationResponse summaryResponse, int regId, decimal paymentAmount, out ResponseCode responseCode)
        {
            RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
            AuthorizeClientResponse paymentresponse;
            string userIp = (string)HttpClientContext.Get("UserIP")/*HttpContext.Current.Items["UserIP"].ToString()*/;
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID");
            string DeviceID = string.Empty;
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
            {
                DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
            }
            AuthorizeRequest paymentRequest = new AuthorizeRequest();
            var paymentgateway = new PaymentGateWayAPIs();
            int serviceId = (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding;
            using (WSCEntities db = new WSCEntities())
            {
                if (SaveCard)
                {
                    serviceId = (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard;
                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = userReg.AccountNumber;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
                    paymentRequest.CardAlias = ALIAS;

                    if (string.IsNullOrWhiteSpace(plansList))
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_Auth";
                    else if (number.ReservationStatus == (int)ReservationType.commit)
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + plansList + "_Auth";
                    else
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION.ToString() + "_" + number.BookedNumber + "_" + plansList + "_Auth";


                    paymentRequest.Benefited_UID = userReg.AccountNumber;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                    paymentRequest.rememberCard = true;
                }
                else
                {

                    paymentRequest.Items = lstpayment.ToArray();
                    paymentRequest.EmailAddresss = emailAddresss;
                    paymentRequest.UserIp = userIp;
                    paymentRequest.UID = userReg.AccountNumber;
                    paymentRequest.Channel = ChannelID;
                    paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
                    paymentRequest.CardAlias = ALIAS;
                    if (string.IsNullOrWhiteSpace(plansList))
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + number.BookedNumber + "_Auth";
                    else
                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + number.BookedNumber + "_" + plansList + "_Auth";
                    paymentRequest.PaymentTransActionId = -1;
                    paymentRequest.IsOnlinePayment = true;
                    paymentRequest.Benefited_UID = userReg.AccountNumber;
                    paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                    paymentRequest.CVV = "";

                }
                paymentresponse = paymentgateway.Authorize(paymentRequest, summaryResponse.NumberDetails.MSISDN);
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
                    OrderID = paymentresponse.OrderId,
                    IsConfirmed = false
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
                    responseCode = ResponseCode.Thecardisalreadyinuse;

                    if (SaveCard)
                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "The card is already in use", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                    return CreditCard;
                }
                else
                {
                    CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
                    if (!string.IsNullOrEmpty(paymentresponse.Processor_Response_Code))
                    {
                        responseCode = paymentgateway.ErrorMapping(int.Parse(paymentresponse.Processor_Response_Code));
                        var contactInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == regId);
                        var Msg = (new Described<ResponseCode>(responseCode)).ToString();
                        string Summary = $"Email: {number.Email} , MSISDN: {servicePayment.MSISDN} , reason: {Msg}(errorcode: {paymentresponse.Processor_Response_Code})";
                        string description = "Failed to authorize the payment details of the customer.";
                        paymentgateway.AddCRMTicketWhenPaymentFailed(paymentresponse.Processor_Response_Code, contactNumberForCRMTicket, contactInfo.ContactNumber, number.Email, TicketCategory, SubTicketCategory, Summary, description);
                    }
                    else
                    {
                        responseCode = ResponseCode.PaymentError;
                    }
                    HttpClientContext.Add("ResponseCode", "PaymentError");
                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
                    return CreditCard;
                }
            }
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


                    ServicePayment oldPayment = db.ServicePayment.FirstOrDefault(x => x.RegId == regId && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard) && x.PaymentStatus!= (int)Core.Utilites.PaymentStatus.Void);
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
                                decimal planFinalCost = Math.Ceiling((planCost * multiplier)) / multiplier;
                                decimal plansVATAmount = Math.Ceiling(((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal plansCostVatIncluded = Math.Ceiling((planFinalCost + plansVATAmount) * multiplier) / multiplier;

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
                                decimal ExtrasFinalCost = Math.Ceiling((ExtrasCost * multiplier)) / multiplier;
                                decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal ExtrasCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                            }

                            if (summaryResponse.IsNumberPaid == false)
                            {
                                decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.DiscountedPrice;//: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
                                decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                                decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                                if (NumberCostVatIncluded > 0)
                                    lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                                decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
                                if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
                                decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                                decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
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
                    else if (IsKSA)
                    {
                        return AuthorizePaymentApplepay(lstpayment, userReg, number, regId, apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, paymentOperation, paymentAmount, plansList, out responseCode, out orderID, out statusID);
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


                    if (!string.IsNullOrWhiteSpace(paymentresponse.OrderId))
                    {
                        responseCode = ResponseCode.Success;
                        orderID = paymentresponse.OrderId;
                        statusID = paymentresponse.Status;


                        Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.ApplePay.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                        return result;


                    }
                    else
                    {
                        result.Response.ErrorMessage = paymentresponse.NCERROR;
                        if (!string.IsNullOrEmpty(paymentresponse.Processor_Response_Code)|| paymentresponse.response?.Code!=null)
                        {
                            int Response_Code = 0;
                            if (!string.IsNullOrEmpty(paymentresponse.Processor_Response_Code))
                            {
                                Response_Code = int.Parse(paymentresponse.Processor_Response_Code);
                            }
                            else
                            {
                                Response_Code = paymentresponse.response.Code;

                            }
                            responseCode=paymentgateway.ErrorMapping(Response_Code);
                        }
                        else
                        {
                            responseCode = ResponseCode.PaymentError;
                        }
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
        private DataContact.RegisterCCWVerify.booleanResult AuthorizePaymentApplepay(List<PaymentItem> lstpayment, Registration userReg, Booked_Numbers number, int regId, string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash,
            string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation, decimal paymentAmount, string plansList, out ResponseCode responseCode, out string orderID, out string statusID)
        {
            var paymentgateway = new PaymentGateWayAPIs();
            string userIp = (string)HttpClientContext.Get("UserIP");
            string emailAddresss = ClientContext.Instance["Email"];
            string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            string PlanVanityIDs = string.Empty;
            DataContact.RegisterCCWVerify.booleanResult result = new DataContact.RegisterCCWVerify.booleanResult();


            using (WSCEntities db = new WSCEntities())
            {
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
                paymentRequest.UID = userReg.AccountNumber;
                paymentRequest.Channel = ChannelID;
                paymentRequest.PaymentChannelID = ePaymentChannelID.ApplePayPayFort;
                paymentRequest.IsOnlinePayment = false;
                paymentRequest.Benefited_UID = userReg.AccountNumber;
                paymentRequest.PaymentMethodID = eMethodID.AUTH_To_Capture;
                paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_APPLEPAY_WITH_PLAN_PAYMENT.ToString() + "_" + number.BookedNumber + "_" + plansList + "_Auth";
                var paymentresponse = paymentgateway.Authorize(paymentRequest, number.BookedNumber);
                var servicePayment = new ServicePayment
                {
                    PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                    ServiceId = (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding,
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



                if (!string.IsNullOrWhiteSpace(paymentresponse.OrderId))
                {
                    responseCode = ResponseCode.Success;
                    orderID = paymentresponse.OrderId;
                    statusID = paymentresponse.Status;


                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.ApplePay.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                    return result;


                }
                else
                {
                    result.Response.ErrorMessage = paymentresponse.NCERROR;
                    if (!string.IsNullOrEmpty(paymentresponse.Processor_Response_Code) || paymentresponse.response?.Code != null)
                    {
                        int Response_Code = 0;
                        if (!string.IsNullOrEmpty(paymentresponse.Processor_Response_Code))
                        {
                            Response_Code = int.Parse(paymentresponse.Processor_Response_Code);
                        }
                        else
                        {
                            Response_Code = paymentresponse.response.Code;

                        }
                        responseCode = paymentgateway.ErrorMapping(Response_Code);
                        

                           var contactInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == regId);
                            var Msg = (new Described<ResponseCode>(responseCode)).ToString();
                            string Summary = $"Email: {number.Email} , MSISDN: {servicePayment.MSISDN} , reason: {Msg}(errorcode: {Response_Code})";
                        string description = "Failed to authorize the payment details of the customer.";
                        paymentgateway.AddCRMTicketWhenPaymentFailed(Response_Code.ToString(), contactNumberForCRMTicket, contactInfo.ContactNumber, number.Email, TicketCategory, SubTicketCategory, Summary, description);

                        
                    }
                    else
                    {
                        responseCode = ResponseCode.PaymentError;
                    }
                    HttpClientContext.Add("ResponseCode", "PaymentError");
                    orderID = null;
                    statusID = null;

                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.ApplePay.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

                    return result;
                }

            }
        }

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
                        ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC || p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || p.ServiceId == (int)Core.Utilites.Services.Onboarding || p.ServiceId == (int)Core.Utilites.Services.KNetOnboarding || p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard) && p.OrderID == orderId);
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

                                        }
                                    }
                                }
                            }

                        }

                        //Generat QR Code For Email 
                        HttpClientContext.Add("ResponseCode", responseCode.ToString());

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

                            var commitResult = commitReservation(bookednumber.NumberBookingCode, out responseCode);
                            var errorMsg = commitResult.Response.ErrorMessage;

                            //return commitResult;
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
                            ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || p.ServiceId == (int)Core.Utilites.Services.VerifyCC || p.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || p.ServiceId == (int)Core.Utilites.Services.Onboarding || p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard) && p.OrderID == orderId);
                            if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                            {
                                ConfirmRegisterCCWVerifyPaymentCallBackPayFort((int)servicePayment.PaymentTransactionId, orderId, ePaymentStatus.COMPLETED, out responseCode);
                            }

                            Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == 1 || x.ReservationStatus == 3) && x.ServicePaymentId == servicePayment.ID);

                            HttpClientContext.Add("Amount", servicePayment.Amount.ToString());
                            if (bookednumber != null)
                            {
                                commitReservation(bookednumber.NumberBookingCode, out responseCode);
                                HttpClientContext.Add("VanityLevel", bookednumber.VanityLevels.Description);
                                if (WithoutCountryCode)
                                    HttpClientContext.Add("MSISDN", bookednumber.BookedNumber.Remove(0, 3));
                                else
                                    HttpClientContext.Add("MSISDN", bookednumber.BookedNumber);
                            }

                            return true;
                        }
                        else if (!string.IsNullOrEmpty(Response.Processor_Response_Code))
                        {
                            var errorMappingResponseCode = paymentGateWayAPIs.ErrorMapping(int.Parse(Response.Processor_Response_Code));
                            responseCode = (int)errorMappingResponseCode;
                            ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard) && p.OrderID == orderId);
                            if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                            {

                                Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 1 || x.ReservationStatus == 3) );

                                var contactInfo=db.CustomerContactInfo.FirstOrDefault(x => x.RegId == regId);
                                var Msg = (new Described<ResponseCode>(errorMappingResponseCode)).ToString();
                                string Summary = $"Email: {bookednumber.Email} , MSISDN: {servicePayment.MSISDN} , reason: {Msg} (errorcode: {Response.Processor_Response_Code})";
                                string description = "Failed to authorize the payment details of the customer.";
                                paymentGateWayAPIs.AddCRMTicketWhenPaymentFailed(Response.Processor_Response_Code, contactNumberForCRMTicket, contactInfo.ContactNumber, bookednumber.Email, TicketCategory, SubTicketCategory, Summary, description);

                            }


                            
                            return false;
                        }
                        else
                        {
                            responseCode = -30;
                            return false;
                        }
                    }
                    else
                    {
                        var intStatus = 0;
                        if (int.TryParse(status,out intStatus) && Convert.ToInt32(status) == (int)ePaymentResponse.InsufficientFunds || Convert.ToInt32(status) == 3029)
                        {
                            responseCode = -10;
                            HttpClientContext.Add("ResponseCode", "InsufficientFunds");
                            return false;
                        }
                        else if (int.TryParse(status, out intStatus) && Convert.ToInt32(status) == (int)ePaymentResponse.TransactionBlockedByFraud)
                        {
                            responseCode = -8;
                            HttpClientContext.Add("ResponseCode", "TransactionBlockedByFraud");
                            return false;
                        }
                        else if (!string.IsNullOrEmpty(Response.Processor_Response_Code))
                        {
                            var errorMappingResponseCode = paymentGateWayAPIs.ErrorMapping(int.Parse(Response.Processor_Response_Code));
                            responseCode = (int)errorMappingResponseCode;
                            ServicePayment servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(p => p.RegId == regId && (p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || p.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard) && p.OrderID == orderId);
                            if (servicePayment != null && servicePayment.PaymentTransactionId != 0)
                            {

                                Booked_Numbers bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 1 || x.ReservationStatus == 3));


                                var contactInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == regId);
                                var Msg = (new Described<ResponseCode>(errorMappingResponseCode)).ToString();
                                string Summary = $"Email: {bookednumber.Email} , MSISDN: {servicePayment.MSISDN} , reason: {Msg} (errorcode: {Response.Processor_Response_Code})";
                                string description = "Failed to authorize the payment details of the customer.";
                                paymentGateWayAPIs.AddCRMTicketWhenPaymentFailed(Response.Processor_Response_Code, contactNumberForCRMTicket, contactInfo.ContactNumber, bookednumber.Email, TicketCategory, SubTicketCategory, Summary, description);

                            }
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
                                   
                                        decimal SpendLimit = Convert.ToDecimal(DefaultSpendLimit);
                                    pay.UpdateCardLimit(cardid.ID, Convert.ToDecimal(SpendLimit), Core.wsPaymentGateWay.eSetLimitPeriod.MONTHLY);
                                        if (oldCreditCard == null)
                                        {
                                            db.ChangeSpendingLimitLog.Add(new ChangeSpendingLimitLog() { CardId = cardid.ID, DateTime = DateTime.Now, RegId = Convert.ToInt32(paymenttransaction.RegId), OldSpendLimit = 0, NewSpendLimit = Convert.ToDecimal(SpendLimit) });
                                            db.SaveChanges();
                                        }
                                        if (oldCreditCard != null)
                                        {
                                        pay.ReplaceCreditCard(oldCreditCard.CreditID, cardid.ID);
                                            if (userselectedplan != null && (servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.KNetOnboarding || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard))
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

                                                db.SaveChanges();
                                            }
                                            responseCode = 10;
                                        }
                                        else
                                        {
                                            //double Appversion = Convert.ToDouble(HttpClientContext.Get("AppVersion"));
                                            //if (Appversion != 0 && Appversion <= 2.11) paymentsManagement.SaveCreditCard_Payfort_ForOldVirgin_(db, cardid.ID, (int)paymenttransaction.RegId, payment.CardBrand, "name");

                                            //new chnage for svaed creditcard 
                                            if (servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCC || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard)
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
                                    

                                    //new chnage for svaed creditcard 
                                    if (IsSavedCardId == false && (servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithRecharge || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCC || servicePayment.ServiceId == (int)Core.Utilites.Services.VerifyCCWithPayment || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard))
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
                                    if(servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard)
                                    {
                                        var parameterList = new List<EventParam>();
                                        var ContactNumber = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == paymenttransaction.RegId)?.ContactNumber;
                                    }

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
                                                        var donor = donorsList.FirstOrDefault(x => x.CompanyName == dict[number.BookedNumber[3].ToString()]);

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
                        if (userselectedplan != null && (servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.KNetOnboarding || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard))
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
                            if (bookednumber.ServicePaymentId == null && (servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || servicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.KNetOnboarding || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding || servicePayment.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard))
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

        private static string GetVirginBrandHeaderValue()
        {
            var fromContext = HttpClientContext.Get("Virgin-Brand");
            if (!string.IsNullOrWhiteSpace(fromContext))
                return fromContext.Trim();

            if (HttpContext.Current?.Request?.Headers == null)
                return null;

            foreach (var key in HttpContext.Current.Request.Headers.AllKeys)
            {
                if (string.IsNullOrEmpty(key))
                    continue;
                if (!key.Equals("Virgin-Brand", StringComparison.OrdinalIgnoreCase))
                    continue;
                var value = HttpContext.Current.Request.Headers[key];
                return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
            }
            return null;
        }

        private bool IsFriendiKsaMarket()
        {
            var brand = GetVirginBrandHeaderValue();
            if (string.IsNullOrEmpty(COUNTRY_CODE) || COUNTRY_CODE != "966")
                return false;
            return !string.IsNullOrEmpty(brand) && brand.Equals("friendi", StringComparison.OrdinalIgnoreCase);
        }

        public CommitResult commitReservation(string bookingCode, out int responseCode)
        {
            #region ----------- members ----------
            CommitResult commitResult = new CommitResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            CommonUtilites commonUtilites = new CommonUtilites();
            Booked_Numbers booked_numbers = null;
            string MSISDN = "";
            responseCode = 1;
            string templet = string.Empty;
            #endregion

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {

                string FatherSessionid = (string)HttpClientContext.Get("APISessionId");

                var bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));

                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == regId);

                if (bookingNumber == null)
                {
                    //bookingNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.initial);
                    //bookingCode = bookingNumber.NumberBookingCode;
                    //if (bookingNumber == null)
                    //{
                    responseCode = 2;
                    return commitResult;
                    //}

                }
                var access = db.Access.FirstOrDefault(x => x.BookedNumberID == bookingNumber.ID && x.AccessTypeID == 1);
                if (access != null || bookingNumber.RegId == regId)
                {
                    int regid = (Int32)bookingNumber.RegId;
                    var Commitnumber = registrationTbl?.Booked_Numbers.FirstOrDefault(x => (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.PromotionID != null);


                    #region ************************ fix change number error ************************

                    if (registrationTbl.ChannelID.ToUpper() == "DST" && registrationTbl.Booked_Numbers.Any(p => p.NumberBookingCode == bookingCode && p.ReservationStatus == (int)ReservationType.Termination) && registrationTbl.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1))
                    {
                        responseCode = 0;
                        HttpClientContext.Add("ResponseCode", "-1");
                        return commitResult;
                    }

                    #endregion ************************ fix change number error ************************

                    booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.RegId == regid && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination && n.ReservationStatus != MNPRejected) && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                    if (booked_numbers != null)
                    {
                        bool isSocialLogin = Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]);
                        if (registrationTbl.Password == null && !isSocialLogin && !IsFriendiKsaMarket())
                        {
                            responseCode = 14;//NOT VERFIED USER
                            return commitResult;
                        }
                        if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit).Count() >= MaximumCountOfCommitReservedNumbers)
                        {

                            responseCode = 7;
                            return commitResult;
                        }
                        #region ---------- select email template ----------


                        #endregion

                        #region ---------------- members ------------------
                        const int resType = (int)ReservationType.initial;
                        const int commitResType = (int)ReservationType.commit;
                        bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                        #endregion

                        if (booked_numbers != null && !paymentProcessed)
                        {
                            #region ----------------- if reservation status is initial ------------------
                            if (booked_numbers.ReservationStatus == resType || booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber)
                            {
                                #region ----------------- if number is free committed directly --------------------
                                Commit(booked_numbers, db, out MSISDN);
                                responseCode = 0;
                                #endregion
                            }
                            #endregion

                            #region ---------- if reservation status is not committed or initial --------
                            else
                            {
                                responseCode = 2;
                            }
                            #endregion
                        }
                        else if (paymentProcessed)
                        {
                            responseCode = 8;
                        }
                    }

                    else
                    {
                        responseCode = 2;
                        return commitResult;
                    }
                }
                else
                {
                    responseCode = 2;
                    return commitResult;
                }
                return commitResult;
            }
        }
        private void Commit(Booked_Numbers booked_numbers, WSCEntities db, out string MSISDN)
        {
            List<Service> AvailableService = null;
            VanityLevels vanitylevels = new VanityLevels();
            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
            string commitPeriod = "";
            commitPeriod = vanitylevels.CommitPeriod;
            DateTime commitexpiryDate = Intervalfun(commitPeriod);
            booked_numbers.CommitReservationTime = DateTime.Now;
            booked_numbers.BookingStatus = 0;
            booked_numbers.ReservationStatus = booked_numbers.ReservationStatus == (int)ReservationType.InitialToChangeNumber ? (int)ReservationType.commitToChangeNumber : (int)ReservationType.commit;
            booked_numbers.BookingExpiryDate = commitexpiryDate;
            string Language = HttpClientContext.Get("Lang");
            string data = null;
            string voice_LCL = null;
            string voice_INT = null;
            string data_SOCIAL = null;
            decimal totalamount = 0;
            decimal DevicePrice;
            string price = "0";
            string Premium_MSISDN = null;
            string Allowance = "0";
            if (booked_numbers.VanityLevelId != 0)
            {
                Premium_MSISDN = booked_numbers.BookedNumber;
            }

            if (Premium_MSISDN != null)
            {
                price = vanitylevels.Price.ToString();
                //price = db.VanityLevels.FirstOrDefault(x => x.VanityID == booked_numbers.VanityLevelId).Price.ToString();
            }
            string notificationResponse = "8";
            //we call the  ExternalProductAPIs to get the prodact category and the device price for the iot Account
            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {
                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductCode.ToString() == booked_numbers.ProductCode);
                if (product != null && product.ProductAttributes != null)
                {
                    if (product.ProductAttributes.FirstOrDefault(pt => pt.Key == "NotificationProductCategory") != null)
                        notificationResponse = product.ProductAttributes.FirstOrDefault(pt => pt.Key == "NotificationProductCategory").Value;
                    if (notificationResponse == "Family") HttpClientContext.Add("ResponseCode", "Family_Father");
                    else HttpClientContext.Add("ResponseCode", notificationResponse);

                }
                DevicePrice = product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice") != null ? decimal.Parse(product.ProductAttributes.FirstOrDefault(p => p.Key == "OnBoardingKitPrice").Value) : 0;
            }
            CustomerSubscriptionInfo customerSubscriptionInfo = new CustomerSubscriptionInfo();
            //we call the PlanServiceClient Api to get the plan by the MSISDN and the product code


            var plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).ToList();

            if (!(notificationResponse == "Digital"))
            {
                using (PlanServiceClient client = new PlanServiceClient())
                {
                    AvailableService = client.GetServices(new ServiceRequest { MSISDN = booked_numbers.BookedNumber, ProductCode = int.Parse(booked_numbers.ProductCode), IncludeDisabledServices = true });
                }
                foreach (var subscription in AvailableService)
                {

                    if (subscription.ServiceType.ToString() == "DATA")
                    {
                        data = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "VOICE_INT")
                    {
                        voice_INT = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "VOICE_LCL")
                    {
                        voice_LCL = subscription.Name;
                    }
                    else if (subscription.ServiceType.ToString() == "DATA_SOCIAL")
                    {
                        data_SOCIAL = subscription.Name;
                    }


                    totalamount = +subscription.CostVATExc;

                }

                if (DevicePrice != 0)
                {
                    totalamount = DevicePrice;
                }
            }


            if (notificationResponse == "Digital")
            {
                if (!db.Booked_Numbers.Any(x => x.RegId == booked_numbers.RegId && x.BookingStatus == 1))
                {
                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = null });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "NE_UserIdentifier_Email", Value = booked_numbers.Email });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });

                    HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                    HttpClientContext.Add("plans", param);
                    HttpClientContext.Add("ResponseCode", "Family_Father");
                }
                else
                {

                    var UserSelectedAddOns = db.UserSelectedAddOns.Include("UserSelectedAddOnsDetails").Where(x => x.RegID == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID && x.ProcessID == 2).ToList();

                    if (UserSelectedAddOns != null && UserSelectedAddOns.Count > 0)
                    {
                        int UserAddonsID = UserSelectedAddOns.FirstOrDefault().ID;
                        Allowance = UserSelectedAddOns.FirstOrDefault().UserSelectedAddOnsDetails.FirstOrDefault().Value;
                    }

                    List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = data });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = voice_INT });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Allowance", Value = Allowance });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "NE_UserIdentifier_Email", Value = booked_numbers.Email });
                    param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });



                    HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                    HttpClientContext.Add("plans", param);
                    HttpClientContext.Add("ResponseCode", "Family_Child");
                    HttpClientContext.Add("uniqueDeviceId", booked_numbers.BookedNumber);

                    //NotificationEngine notification = new NotificationEngine();
                    //notification.CallNotification("Number/commitReservation", booked_numbers.Email, new PostEventData() { EventParam = paramFamily }, "Family_Child").GetAwaiter().GetResult();
                }
            }
            else
            {

                var UserSelectedAddOns = db.UserSelectedAddOns.Include("UserSelectedAddOnsDetails").Where(x => x.RegID == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID && x.ProcessID == 2).ToList();

                if (UserSelectedAddOns != null && UserSelectedAddOns.Count > 0)
                {
                    int UserAddonsID = UserSelectedAddOns.FirstOrDefault().ID;
                    Allowance = UserSelectedAddOns.FirstOrDefault().UserSelectedAddOnsDetails.FirstOrDefault().Value;
                }

                List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Data", Value = data });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_International_Min", Value = voice_INT });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Allowance", Value = Allowance });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Premium_MSISDN_Price", Value = price });
                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "lang", Value = Language });


                HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                HttpClientContext.Add("plans", param);
                if (Convert.ToInt32(ClientContext.Instance["RegId"]) != booked_numbers.RegId)
                {
                    List<EventParam> paramFamily = new List<EventParam>();
                    paramFamily.Add(new EventParam { Name = "RT7_Data", Value = data });
                    paramFamily.Add(new EventParam { Name = "RT7_International_Min", Value = voice_INT });
                    paramFamily.Add(new EventParam { Name = "RT7_Local_Min", Value = voice_LCL });
                    paramFamily.Add(new EventParam { Name = "DevicePrice", Value = DevicePrice.ToString() });
                    paramFamily.Add(new EventParam { Name = "DATA_SOCIAL", Value = data_SOCIAL });
                    paramFamily.Add(new EventParam { Name = "Allowance", Value = Allowance });
                    paramFamily.Add(new EventParam { Name = "TagName", Value = booked_numbers.TagName });
                    paramFamily.Add(new EventParam { Name = "TotalAmount", Value = totalamount.ToString() });
                    paramFamily.Add(new EventParam { Name = "Premium_MSISDN", Value = Premium_MSISDN });
                    paramFamily.Add(new EventParam { Name = "Premium_MSISDN_Price", Value = price });
                    paramFamily.Add(new EventParam { Name = "lang", Value = Language });


                    NotificationEngine notification = new NotificationEngine();
                    notification.CallNotification("Number/commitReservation", booked_numbers.Email, new PostEventData() { EventParam = paramFamily }, "Family_Child").GetAwaiter().GetResult();
                };

            }






            //IF The Number Had PromoId The Expirey Date Extend To 30 Dayes

            //UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == booked_numbers.RegId && x.BookedNumberId == booked_numbers.ID);
            //if (userSelectedPlan != null && userSelectedPlan.IsPlanPaid)
            //{
            //    DateTime commitexpiryDateWithPromo = Intervalfun(CommitexpiryDateWithPromo);
            //    booked_numbers.BookingExpiryDate = commitexpiryDateWithPromo;
            //}


            LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
            Task.Run(() =>
            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = booked_numbers.Registration.CustomerID, description = "Number Commited: " + booked_numbers.BookedNumber, customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
            MSISDN = booked_numbers.BookedNumber;
            db.SaveChanges();
        }
        public DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }
    }
}


