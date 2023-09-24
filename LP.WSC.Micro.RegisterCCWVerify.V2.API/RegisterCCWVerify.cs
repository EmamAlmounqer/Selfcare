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
        private string CRMOnboardingPayment = System.Configuration.ConfigurationManager.AppSettings[" CRMOnboardingPayment"];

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

        //public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool SaveCard, int regId, bool AutoTopup, out ResponseCode responseCode)
        //{
        //    string deviceId = string.Empty;
        //    string Url = string.Empty;
        //    decimal amount = 0;
        //    var paymentgateway = new PaymentGateWayAPIs();
        //    CustomerName = HttpUtility.UrlDecode(CustomerName);
        //    string userIp = (string)HttpClientContext.Get("UserIP");
        //    string emailAddresss = ClientContext.Instance["Email"];
        //    string ChannelID = (string)HttpClientContext.Get("ChannelID") ?? "Web";
        //    string PlanVanityIDs = string.Empty;
        //    PaymentClientResponse paymentresponse;
        //    Booked_Numbers initialToChangeNumber = null;
        //    POPlanServices planServices = new POPlanServices();
        //    RegisterCreditCardWithVerificationResults CreditCard = new RegisterCreditCardWithVerificationResults();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        //-----------------------------block Payment if the customer Ask for delivery 
        //        if (BlockPaymentAfterDelivery)
        //        {
        //            bool IsTripCompleted = false;
        //            LP.WSC.Micro.RegisterCCWVerify.V2.API.DeliveryCommunicator.TripInformationResponse tripInfo = new LP.WSC.Micro.RegisterCCWVerify.V2.API.DeliveryCommunicator.TripInformationResponse();
        //            DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));

        //            using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
        //            {

        //                if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
        //                {
        //                    int DeliveryOperation = 0;
        //                    try
        //                    {
        //                        IsTripCompleted = Client.IsTripCompleted(delivery.CareemBookingID, regId);
        //                        tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);

        //                        if (!IsTripCompleted && delivery != null && tripInfo != null && tripInfo.status != "CANCELED" && tripInfo.status != "TRIP_ENDED")
        //                        {

        //                            responseCode = ResponseCode.youcantpaywhilethedeliveryrequestinprogress;
        //                            return CreditCard;
        //                        }
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        delivery = null;
        //                        LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                    }


        //                }
        //            }
        //        }
        //        //----------------------------------------------------------------------------
        //        try
        //        {

        //            var userReg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
        //            Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
        //            if (number != null)
        //            {
        //                initialToChangeNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
        //            }
        //            else
        //            {
        //                responseCode = ResponseCode.NoReservedNumber;
        //                return CreditCard;
        //            }
        //            //if (db.UserCreditCard.Any(p => p.RegID == regId && p.IsActive))
        //            //{
        //            //    responseCode = ResponseCode.YourCreditCardAlreadyRegistered;
        //            //    return CreditCard;
        //            //}
        //            if (number != null)
        //            {
        //                if (initialToChangeNumber == null)
        //                    number.BookingExpiryDate = number.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
        //                else
        //                    initialToChangeNumber.BookingExpiryDate = initialToChangeNumber.BookingExpiryDate.Value.AddMinutes(ExtendBookingExpiryDate);
        //                db.SaveChanges();
        //            }
        //            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
        //            bool isPlanPaid = Convert.ToBoolean(planServices.GetProductByCode(Convert.ToInt32(userReg.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x?.Key?.ToLower() == Core.Utilites.FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value);

        //            string plansList = string.Empty;



        //            string DeviceID = string.Empty;
        //            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
        //            {
        //                DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
        //            }

        //            IRestResponse response = null;
        //            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseSelectedPlans"]);
        //            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], Method.GET);
        //            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

        //            request.AddHeader("Channelid", ChannelID);
        //            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
        //            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
        //            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
        //            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
        //            request.AddHeader("Virgin-Device-Id", DeviceID);

        //            response = client.Execute(request);
        //            var summaryResponse = JsonConvert.DeserializeObject<ConfirmationResponse>(response.Content);

        //            decimal paymentAmount = 0;
        //            var lstpayment = new List<PaymentItem>();
        //            decimal multiplier = (decimal)Math.Pow(10, 2);
        //            bool isPlansSelected = false;
        //            if (response.StatusCode == System.Net.HttpStatusCode.OK)
        //            {
        //                paymentAmount = summaryResponse.TotalAmountVatIncluded;
        //                isPlansSelected = summaryResponse.SavedPlans.Count() > 0 && summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
        //                if (summaryResponse.SavedPlans.Any(x => x.Plans != null) && summaryResponse.isPlanPaid == false)
        //                {
        //                    plansList = summaryResponse.NumberDetails.Cateogry;
        //                    plansList += "-" + string.Join("-", summaryResponse.SavedPlans[0].Plans.Select(p => p.Name).ToList());
        //                }

        //                if (summaryResponse.SavedPlans != null && summaryResponse.SavedPlans.Count > 0 && summaryResponse.isPlanPaid == false)
        //                {
        //                    decimal planCost = (decimal)summaryResponse.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
        //                    decimal planFinalCost = Math.Ceiling((planCost * multiplier)) / multiplier;
        //                    decimal plansVATAmount = Math.Ceiling(((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
        //                    decimal plansCostVatIncluded = Math.Ceiling((planFinalCost + plansVATAmount) * multiplier) / multiplier;

        //                    if (plansCostVatIncluded > 0)
        //                        lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = number.BookedNumber });
        //                }
        //                if (summaryResponse.Extras != null && summaryResponse.Extras.Count > 0)
        //                {
        //                    decimal ExtrasCost = (decimal)summaryResponse.Extras.Sum(p => p.Price);
        //                    decimal ExtrasFinalCost = Math.Ceiling((ExtrasCost * multiplier)) / multiplier;
        //                    decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
        //                    decimal ExtrasCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;

        //                    lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

        //                }
        //                if (summaryResponse.NumberDetails != null && summaryResponse.NumberDetails.Price!=0)
        //                {
        //                    decimal NumberCost = /*isPlansSelected ?*/ (decimal)summaryResponse.NumberDetails.Price; //: (decimal)summaryResponse.NumberDetails.PriceWithoutPlan;
        //                    decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
        //                    decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
        //                    decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

        //                    if (NumberCostVatIncluded > 0)
        //                        lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


        //                    decimal SIMCost = !isPlansSelected ? (decimal)summaryResponse.NumberDetails.SimPrice : 0;
        //                    if (summaryResponse.NumberDetails.IsEsim) SIMCost = (decimal)summaryResponse.NumberDetails.SimPrice;
        //                    decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
        //                    decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
        //                    decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
        //                    if (SIMCostVatIncluded > 0)
        //                        lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });
        //                }
        //            }


        //            if (string.IsNullOrEmpty(emailAddresss))
        //            {
        //                responseCode = ResponseCode.EmailIsNullOrEmpty;
        //                return CreditCard;
        //            }

        //            if (SaveCard)
        //            {
        //                if (paymentAmount <= 0 || isPlanPaid)
        //                    return RegisterCCWVerificationPayFort(regId.ToString(), ALIAS, CustomerName, out responseCode);
        //                else
        //                {
        //                    RegisterPaymentRequest paymentRequest = new RegisterPaymentRequest();
        //                    paymentRequest.CardAlias = ALIAS;

        //                    //paymentRequest.CVV = CVV;
        //                    paymentRequest.Items = lstpayment.ToArray();
        //                    paymentRequest.EmailAddresss = emailAddresss;
        //                    paymentRequest.UserIp = userIp;
        //                    paymentRequest.UID = userReg.AccountNumber;
        //                    paymentRequest.Channel = ChannelID;
        //                    paymentRequest.PaymentMethodID = eMethodID.CREDI_CARD_ONLINE;
        //                    if (string.IsNullOrWhiteSpace(plansList))
        //                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber;
        //                    else
        //                        paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.REGISTER_CREDIT_CARD.ToString() + "_" + number.BookedNumber + "_" + plansList;

        //                    paymentRequest.Benefited_UID = userReg.AccountNumber;
        //                    paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;

        //                    paymentresponse = paymentgateway.RegisterWithPayment(paymentRequest);
        //                }

        //            }
        //            else
        //            {
        //                PaymentRequest paymentRequest = new PaymentRequest();
        //                paymentRequest.CardAlias = ALIAS;
        //                paymentRequest.CVV = CVV;
        //                paymentRequest.Items = lstpayment.ToArray();
        //                paymentRequest.EmailAddresss = emailAddresss;
        //                paymentRequest.UserIp = userIp;
        //                paymentRequest.UID = userReg.AccountNumber;
        //                paymentRequest.Channel = ChannelID;
        //                paymentRequest.PaymentMethodID = eMethodID.PURCHASE;
        //                if (string.IsNullOrWhiteSpace(plansList))
        //                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + number.BookedNumber;
        //                else
        //                    paymentRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + number.BookedNumber + "_" + plansList;
        //                paymentRequest.PaymentTransActionId = -1;
        //                paymentRequest.IsOnlinePayment = true;
        //                paymentRequest.Benefited_UID = userReg.AccountNumber;
        //                paymentRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;

        //                paymentresponse = paymentgateway.Pay(paymentRequest, summaryResponse.NumberDetails.MSISDN);


        //            }

        //            int serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;
        //            if (SaveCard)
        //                serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;
        //            else
        //                serviceId = (int)LP.WSC.Core.Utilites.Services.Onboarding;

        //            var servicePayment = new ServicePayment
        //            {
        //                PaymentTransactionId = paymentresponse.PaymentTransactionsId,
        //                ServiceId = serviceId,
        //                MSISDN = number.BookedNumber,
        //                CreationDate = DateTime.Now,
        //                RegId = regId,
        //                PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
        //                Amount = paymentAmount,
        //                PAYID = paymentresponse.PAYID,
        //                OrderID = paymentresponse.OrderId
        //            };
        //            db.ServicePayment.Add(servicePayment);
        //            db.SaveChanges();

        //            if (Convert.ToInt32(paymentresponse.Status) == 0 && !string.IsNullOrEmpty(paymentresponse.HtmlAnswer))
        //            {
        //                responseCode = 0;


        //                Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString(), customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));



        //                return CreditCard;
        //            }
        //            else if (Convert.ToInt32(paymentresponse.Status) == 20)
        //            {
        //                CreditCard.HTML_ANSWER = paymentresponse.HtmlAnswer;
        //                CreditCard.OrderID = paymentresponse.OrderId;
        //                CreditCard.Status = "2";
        //                db.SaveChanges();
        //                responseCode = ResponseCode.WaitingPaymentIdentification;
        //                if (SaveCard)
        //                {
        //                    try
        //                    {

        //                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "Waiting Payment Identification.", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        LP.WSC.Core.Logs.Logs.Error(ex, "CRMRegisterCardWithRecharge");

        //                    };
        //                }

        //                return CreditCard;
        //            }
        //            else if (Convert.ToInt32(paymentresponse.Status) == 5)
        //            {
        //                CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
        //                db.SaveChanges();
        //                responseCode = ResponseCode.Thecardisalreadyinuse;

        //                if (SaveCard)
        //                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + "The card is already in use", customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));

        //                return CreditCard;
        //            }
        //            else
        //            {
        //                CreditCard.Response.ErrorMessage = paymentresponse.NCERROR;
        //                db.SaveChanges();
        //                responseCode = ResponseCode.PaymentError;
        //                HttpClientContext.Add("ResponseCode", "PaymentError");
        //                Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = userReg.CustomerID, description = "Amount paid" + paymentAmount + "Payment method" + LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort.ToString() + " Payment failure details" + paymentresponse.NCERROR, customerjourneystatus = CRMOnboardingPayment, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
        //                return CreditCard;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, "PayForPlansWithCCRegistration");
        //            responseCode = ResponseCode.FAILED;
        //            return CreditCard;
        //        }

        //    }

        //}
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

    }
}


