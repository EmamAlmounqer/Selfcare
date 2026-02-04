using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.Activations;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using RestSharp;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using Newtonsoft.Json;
using LP.WSC.Core.Utilites;
using System.Threading.Tasks;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.wsPaymentGateWay;
using System.Reflection.Emit;
using ResponseResult = LP.WSC.Core.General.ResponseResult;
using System.Diagnostics.SymbolStore;
using Microsoft.Ajax.Utilities;
using PaymentStatus = LP.WSC.Core.Utilites.PaymentStatus;
using LP.WSC.Core.AbsherIntegration;

namespace LP.WSC.Micro.Activation.API
{
    public class ActivationOperation : OperationBase
    {
        private static string _confirmationAPIURL = ConfigurationManager.AppSettings["ConfirmationAPIURL"];

        private static string _creditCardInfoAPIURL = ConfigurationManager.AppSettings["CreditCardInfoAPIURL"];
        private static int ExpectedTimeOfDelivery = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTimeOfDeliveryInMin"]);
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static double ExpectedExpiryTimeOfAbsherInMin = Convert.ToDouble(ConfigurationManager.AppSettings["ExpectedExpiryTimeOfAbsherInMin"]);
        private static string ratePlan = ConfigurationManager.AppSettings["RatePlan"];
        private static string CRMSIMType = ConfigurationManager.AppSettings["CRMSIMType"];
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private string TicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureTicketCategory"];
        private string SubTicketCategory = System.Configuration.ConfigurationManager.AppSettings["PaymentFailureSubTicketCategory"];

        public DataContract.Activations.booleanResult token(string Token, string CreationDate)
        {
            DateTime ExpiryDate = Convert.ToDateTime(CreationDate).ToUniversalTime();
            ExpiryDate = ExpiryDate.AddSeconds(ExpectedExpiryTimeOfAbsherInMin);
            DataContract.Activations.booleanResult tokenResult = new DataContract.Activations.booleanResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {

                    AbsherDetails AbsherDetail = (new AbsherDetails
                    {
                        RegID = regId,
                        Token = Token,
                        ExpiryTime = ExpiryDate,
                        IsValid = true
                    });
                    db.AbsherDetails.Add(AbsherDetail);
                    db.SaveChanges();
                    tokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                }

                return tokenResult;

            }

            else
            {
                tokenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return tokenResult;
            }
            return tokenResult;
        }

        public TokenResponse GetToken()
        {
            TokenResponse GettokenResult = new TokenResponse();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var AbsherDetails = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid);
                    if (AbsherDetails != null)
                    {
                        GettokenResult.Token = AbsherDetails.Token;
                        GettokenResult.ExpiryDate = AbsherDetails.ExpiryTime.ToWSCFormat();

                        GettokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GettokenResult;
                    }
                    else
                    {
                        GettokenResult.Token = null;
                        GettokenResult.ExpiryDate = null;

                        GettokenResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GettokenResult;
                        //GettokenResult.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                        //return GettokenResult;
                    }
                }



            }

            else
            {
                GettokenResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return GettokenResult;
            }

        }

        public DataContract.Activations.booleanResult SIM(bool IsESIM, string IMSI)
        {
            ActivationService.ValidateSimCardResponse Result = new ActivationService.ValidateSimCardResponse();
            int ValidateSimCardResponse = 0;
            DataContract.Activations.booleanResult SIMResult = new DataContract.Activations.booleanResult();
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {

                using (WSCEntities db = new WSCEntities())
                {
                    string strListOfPlanIds;
                    UserSelectedPlan UserPlan = new UserSelectedPlan();
                    Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == regId);
                    Booked_Numbers UserBookedNumber = UserRegistration.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0)) && x.BookingExpiryDate > DateTime.Now);
                    if (UserBookedNumber == null)
                    {
                        UserBookedNumber = new Booked_Numbers();
                        UserBookedNumber.ID = 0;
                    }
                    using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                    {
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                        {
                            string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                            string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                            client.ClientCredentials.UserName.UserName = _activationUsername;
                            client.ClientCredentials.UserName.Password = _activationPassword;
                        }

                        if (!IsESIM && IMSI != null)
                        {
                            Result = client.ValidateSimCard(new ActivationService.ValidateSimCardRequest { Brand = ActivationService.BrandsEnum.Virgin, SIM = IMSI, ProductCode = !string.IsNullOrEmpty(UserRegistration.ProductCode) ? UserRegistration.ProductCode : "1" });
                            ValidateSimCardResponse = Result.ResponseCode;

                            if (UserBookedNumber.ID == 0 && ValidateSimCardResponse == 0 && Result.IsValid && Result.Promotion.PromotionID == 0)
                            {
                                SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMHasNoPromo].Result;
                                //return SIMResult;
                            }
                        }

                        List<ESimDetails> usereSimDetails = db.ESimDetails.Where(x => x.RegID == regId).ToList();


                        usereSimDetails.ForEach(x => x.IsValid = false);
                        db.SaveChanges();
                        if (IMSI != null && IMSI != null && IMSI != string.Empty)
                        {
                            bool IMSIUsed = db.ESimDetails.Any(x => x.IMSI == IMSI && x.IsValid == true);
                            if (IMSIUsed)
                            {
                                SIMResult.Response = (new ValidationMsg())[ResponseCode.IMSIUsed].Result;
                                return SIMResult;
                            }
                        }
                        if (IsESIM == true && IMSI == null)
                        {
                            ESimDetails eSimDetails = (new ESimDetails
                            {
                                RegID = regId,
                                //IMSI = IMSI,
                                IsValid = true,
                                IsESIM = IsESIM,
                                BookedNumberID = UserBookedNumber.ID
                            });
                            db.ESimDetails.Add(eSimDetails);
                            db.SaveChanges();

                        }
                        else if (IsESIM == false && IMSI != null)
                        {
                            ESimDetails eSimDetails = (new ESimDetails
                            {
                                RegID = regId,
                                IMSI = IMSI,
                                IsValid = true,
                                IsESIM = IsESIM,
                                BookedNumberID = UserBookedNumber.ID
                            });
                            if (ValidateSimCardResponse == 0 && Result.IsValid)
                            {
                                if (Result.Promotion.PromotionID != 0)
                                {
                                    List<int> IntListOfPlanIds = Result.Promotion.Services.ToList();
                                    if (IntListOfPlanIds.Count >= 2)
                                    {
                                        strListOfPlanIds = string.Join(",", IntListOfPlanIds);
                                    }
                                    else
                                    {
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.InvalidPlan].Result;
                                        return SIMResult;
                                    }
                                    if (UserBookedNumber.ID != 0) UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == UserBookedNumber.ID && x.RegId == regId);
                                    else UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                                    if (UserPlan != null)
                                    {
                                        if (UserPlan.SubscriptionTypeIDs == "1,2" || UserPlan.PromotionId != null)
                                        {
                                            UserPlan.RegId = regId;
                                            UserPlan.CreationDate = DateTime.Now;
                                            UserPlan.SubscriptionTypeIDs = strListOfPlanIds;//wait for ValidateSimCard to return the Supscribtion IDs
                                            UserPlan.PromotionId = Result.Promotion.PromotionID; // wait for ValidateSimCard to return the PromotionId ID
                                            UserPlan.IsPlanPaid = true;
                                            eSimDetails.IsQSA = true;
                                            SIMResult.IsQSA = true;

                                            if (UserPlan.SubscriptionTypeIDs == "1,2")
                                            {
                                                eSimDetails.IsQSA = false;
                                                SIMResult.IsQSA = false;
                                                UserPlan.IsPlanPaid = false;
                                            }

                                        }
                                        else
                                        {
                                            SIMResult.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                            return SIMResult;
                                        }

                                    }
                                    else
                                    {
                                        UserPlan = new UserSelectedPlan();
                                        UserPlan.RegId = regId;
                                        UserPlan.CreationDate = DateTime.Now;
                                        UserPlan.SubscriptionTypeIDs = strListOfPlanIds;
                                        UserPlan.PromotionId = Result.Promotion.PromotionID;
                                        UserPlan.BookedNumberId = UserBookedNumber.ID;
                                        UserPlan.IsPlanPaid = true;
                                        eSimDetails.IsQSA = true;
                                        SIMResult.IsQSA = true;

                                        if (strListOfPlanIds == "1,2" || strListOfPlanIds == "2,1")
                                        {
                                            UserPlan.IsPlanPaid = false;
                                            eSimDetails.IsQSA = false;
                                            SIMResult.IsQSA = false;
                                        }
                                        db.UserSelectedPlan.Add(UserPlan);
                                    }
                                }
                                db.ESimDetails.Add(eSimDetails);
                                db.SaveChanges();
                            }
                            else
                            {
                                switch (ValidateSimCardResponse)
                                {
                                    case 1:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.EmptySIM].Result;
                                        return SIMResult;
                                    case 2:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsNotAssociated].Result;
                                        return SIMResult;
                                    case 3:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.InValidSIMFormat].Result;
                                        return SIMResult;
                                    case 4:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMIsActive].Result;
                                        return SIMResult;
                                    case 5:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.SIMNotAllocatedForSelfActivation].Result;
                                        return SIMResult;
                                    default:
                                        SIMResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                        return SIMResult;

                                }
                            }
                        }
                        else if (IsESIM == false && IMSI == null)
                        {

                            usereSimDetails.ForEach(x => x.IsValid = false);
                            db.SaveChanges();
                        }

                        if (SIMResult.Response.Code == 0)
                        {
                            try
                            {
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = UserRegistration.CustomerID.ToString(), customerjourneystatus = CRMSIMType, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = IsESIM ? "eSIM" : "normal SIM" });
                            }
                            catch (Exception e)
                            {

                            }

                            SIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }

                    }

                }

                return SIMResult;
            }
            else
            {
                SIMResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return SIMResult;
            }

        }

        public SIMResponse GetSIM()
        {
            ResultCode resultCode;
            PlanPrice price;
            int regId = 0;
            SIMResponse GetSIMResult = new SIMResponse();
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                GetSIMResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return GetSIMResult;
            }
            if (regId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var usereSimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                    Booked_Numbers UserbookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                    UserSelectedPlan userplanIds = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                    if (usereSimDetails != null)
                    {

                        GetSIMResult.IMSI = usereSimDetails.IMSI;
                        GetSIMResult.IsESIM = usereSimDetails.IsESIM ?? false;
                        GetSIMResult.SimPrice = GetSIMResult.IsESIM ? decimal.Parse(ConfigurationManager.AppSettings["ESIMPrice"]) : 0;
                        if (userplanIds == null || userplanIds.SubscriptionTypeIDs == "2,1" || userplanIds.SubscriptionTypeIDs == "1,2")
                            GetSIMResult.IsQSA = false;
                        else GetSIMResult.IsQSA = usereSimDetails.IsQSA;

                        if (usereSimDetails.IsESIM == true)
                        {


                            if (UserbookedNumber == null)
                            {
                                GetSIMResult.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                                GetSIMResult.IMSI = null;
                                GetSIMResult.IsESIM = false;
                                GetSIMResult.SimPrice = decimal.Parse(ConfigurationManager.AppSettings["ESIMPrice"]);
                                GetSIMResult.promotedEsim = false;
                                GetSIMResult.PlanName = null;
                                GetSIMResult.IsQSA = usereSimDetails.IsQSA;
                                GetSIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return GetSIMResult;
                            }
                            //Registration UserRegistration = UserbookedNumber.Registration.FirstOrDefault(x => x.ID == regId);
                            if (usereSimDetails.BookedNumberID != UserbookedNumber.ID)
                            {
                                usereSimDetails.BookedNumberID = UserbookedNumber.ID;
                                db.SaveChanges();
                            }
                            if (userplanIds != null)
                            {
                                List<int> ListIDs = userplanIds.SubscriptionTypeIDs.ToIntegerList();
                                using (POPlanServices Client = new POPlanServices())
                                {
                                    price = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { MSISDN = null, ProductCode = Convert.ToInt16(UserbookedNumber.ProductCode) } }, true, out resultCode);
                                    if (price.Promotions != null)
                                    {
                                        var Promotion = price.Promotions.Where(x => x.PromotionDTO != null).ToList() ?? null;

                                        PromotionBenefit esimPromo = Promotion.FirstOrDefault(x => x.PromotionDTO.Type == "FreeSim" && x.PromotionDTO.Value == "eSIM");
                                        if (esimPromo != null)
                                        {
                                            GetSIMResult.promotedEsim = true;
                                            GetSIMResult.PlanName = esimPromo.PromotionDTO.Type;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                GetSIMResult.promotedEsim = false;
                                GetSIMResult.PlanName = null;
                            }
                        }
                        else
                        {
                            if (usereSimDetails.BookedNumberID != null && usereSimDetails.BookedNumberID != 0 && (UserbookedNumber != null && usereSimDetails.BookedNumberID != UserbookedNumber.ID))
                            {
                                usereSimDetails.BookedNumberID = UserbookedNumber.ID;
                                db.SaveChanges();
                            }
                        }

                        GetSIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GetSIMResult;
                    }
                    else
                    {
                        GetSIMResult.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                        GetSIMResult.IMSI = null;
                        GetSIMResult.IsESIM = false;
                        GetSIMResult.SimPrice = decimal.Parse(ConfigurationManager.AppSettings["ESIMPrice"]);
                        if (userplanIds != null && UserbookedNumber != null)
                        {
                            List<int> ListIDs = userplanIds.SubscriptionTypeIDs.ToIntegerList();
                            using (POPlanServices Client = new POPlanServices())
                            {
                                price = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { MSISDN = null, ProductCode = Convert.ToInt16(UserbookedNumber.ProductCode) } }, true, out resultCode);
                                if (price.Promotions != null)
                                {
                                    var Promotion = price.Promotions.Where(x => x.PromotionDTO != null).ToList() ?? null;

                                    PromotionBenefit esimPromo = Promotion.FirstOrDefault(x => x.PromotionDTO.Type == "FreeSim" && x.PromotionDTO.Value == "eSIM");
                                    if (esimPromo != null)
                                    {
                                        GetSIMResult.promotedEsim = true;
                                        GetSIMResult.PlanName = esimPromo.PromotionDTO.Type;
                                    }
                                }
                                else
                                {
                                    GetSIMResult.promotedEsim = false;
                                    GetSIMResult.PlanName = null;
                                }
                            }
                        }
                        else
                        {
                            GetSIMResult.promotedEsim = false;
                            GetSIMResult.PlanName = null;
                        }

                        GetSIMResult.IsQSA = GetSIMResult.IsQSA;
                        GetSIMResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return GetSIMResult;
                    }
                }



            }

            else
            {
                GetSIMResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return GetSIMResult;
            }

        }

        public ModulesResponse Modules(bool IncludeCustomerData)
        {
            AbsherDetails AbsherDetail = null;
            ESimDetails EsimDetail = null;
            List<FulfillmentPreRequisites> ListOfFulfillmentPreRequisites = new List<FulfillmentPreRequisites>();
            int DeliveryOperation = 0;
            POPlanServices POPlanServices = new POPlanServices();
            ResultCode resultCode = new ResultCode();
            ConfirmationResponse ConfirmationResult = null;
            CreditCardInfo CreditCardInfo = null;
            List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
            List<Fulfuilments> listOfFulfuilmentsTest = new List<Fulfuilments>();
            List<modules> listOfModules = new List<modules>();
            ModulesResponse modules = new ModulesResponse();
            bool isfulfilledForSim = false;
            int mandatoryCounter = 0;
            bool isfulfilledForAbsher = false;
            bool isPlansPaid = false;
            int userServicePaymentId = 0;
            bool isValidToken = true;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                if (IncludeCustomerData)
                {
                    var confirmationClient = new RestClient(_confirmationAPIURL);
                    var confirmationRequest = new RestRequest(Method.GET);
                    confirmationRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    confirmationRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    confirmationRequest.AddHeader("Content-Type", "application/json");
                    confirmationRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    confirmationRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    confirmationRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    confirmationRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    IRestResponse confirmationResponse = confirmationClient.Execute(confirmationRequest);
                    if (confirmationResponse.IsSuccessful)
                    {
                        ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
                    }
                    else
                    {
                        ConfirmationResult = new ConfirmationResponse();
                        ConfirmationResult.TotalAmountVatIncluded = 0;
                    }

                    var creditCardInfoclient = new RestClient(_creditCardInfoAPIURL);
                    var creditCardInforequest = new RestRequest(Method.GET);
                    creditCardInforequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    creditCardInforequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    creditCardInforequest.AddHeader("Content-Type", "application/json");
                    creditCardInforequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    creditCardInforequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    creditCardInforequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    creditCardInforequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    IRestResponse creditCardInfoResponse = creditCardInfoclient.Execute(creditCardInforequest);
                    if (creditCardInfoResponse.IsSuccessful)
                    {
                        CreditCardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<CreditCardInfo>(creditCardInfoResponse.Content);
                    }
                    else
                    {
                        CreditCardInfo = new CreditCardInfo();
                    }

                    using (WSCEntities db = new WSCEntities())
                    {
                        bool IsTripEnded = false;
                        DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                        DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == 2 || p.RequestStatus == 3) && !string.IsNullOrEmpty(p.CareemBookingID));
                        using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                                //delivery = null;
                                if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                                {
                                    try
                                    {
                                        IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
                                        tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
                                    }
                                    catch (Exception ex)
                                    {
                                        delivery = null;
                                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                                    }
                                }
                        }

                        var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.ServicePaymentId != null);

                        if (ifUserHadServicePaymentId != null)
                        {
                            userServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.ServicePayment != null).ServicePaymentId ?? 0;
                            isPlansPaid = db.ServicePayment.Any(x => x.ID == userServicePaymentId && /*x.PaymentStatus == 4*/ x.IsConfirmed == true);
                        }
                        ListOfFulfillmentPreRequisites = db.FulfillmentPreRequisites.Select(x => x).ToList<FulfillmentPreRequisites>();
                        Registration user = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);

                        List<Booked_Numbers> userbookedNumber = user.Booked_Numbers.Where(x => x.RegId == user.ID).ToList<Booked_Numbers>();
                        if (IsTripEnded && tripInfo != null && tripInfo.status == "TRIP_ENDED") DeliveryOperation = (int)DataContract.Activations.eDelivery.SIMDelivered;

                        else if (!IsTripEnded && delivery != null && tripInfo != null && tripInfo.status != "CANCELED") DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryInProgress;
                        else DeliveryOperation = (int)DataContract.Activations.eDelivery.NoDelivery;
                        EsimDetail = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                        AbsherDetail = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid && x.ExpiryTime > DateTime.Now);
                    }

                }
                using (WSCEntities db = new WSCEntities())
                {
                    //List<bool> ListOfMandatory = new List<bool>();
                    List<ActivationModules> _activationModules;

                    if (bool.Parse(ConfigurationManager.AppSettings["PayInStoreOnly"]) == true)
                        _activationModules = new List<ActivationModules>() { new ActivationModules { Code = "Store", ID = 3, IsActive = true, Name = "Pick up at store", ProcessName = "store_pickup_activation" } };
                    else
                        _activationModules = db.ActivationModules.Select(x => x).ToList();

                    _activationModules = _activationModules.Where(x => x.IsActive == true).ToList();

                    List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.Select(x => x).ToList();
                    List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.Select(x => x).ToList<ActivationModuleFulfuilments>();
                    if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
                    else { isfulfilledForSim = true; }
                    if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
                    else { isfulfilledForAbsher = true; }

                    foreach (var _activationModule in _activationModules)
                    {
                        LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
                        _modules.Code = _activationModule.Code;
                        _modules.Name = _activationModule.Name;
                        _modules.ID = _activationModule.ID;
                        _modules.ProcessName = _activationModule.ProcessName;
                        _modules.IsFulfilled = false;

                        foreach (var _processFulfuilments in processFulfuilments)
                        {
                            bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID);
                            if (_activationModule.ID == 2 && _processFulfuilments.ID == 4) IfRequiredFulfuilment = false;
                            if (IfRequiredFulfuilment)
                            {
                                LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
                                _fulfuilments.Id = _processFulfuilments.ID;
                                _fulfuilments.Key = _processFulfuilments.Key;
                                _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(x => x.ProcessFulfuilmentID == _processFulfuilments.ID && x.ActivationModuleID == _modules.ID).IsMandotry;

                                if (IncludeCustomerData)
                                {
                                    if (_fulfuilments.Id == (int)eFulfilment.Sim)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;
                                            //_modules.IsFulfilled = isfulfilledForSim;
                                            //ListOfMandatory.Add(isfulfilledForSim);

                                        }
                                        _fulfuilments.IsFulfilled = isfulfilledForSim;
                                        _fulfuilments.Data =
                                         new data
                                         {
                                             IsESimSelected = EsimDetail.IsESIM ?? false,
                                             IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI
                                         };

                                        if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;

                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;
                                            // _modules.IsFulfilled = isPlansPaid;
                                            //ListOfMandatory.Add(isPlansPaid);
                                        }
                                        _fulfuilments.IsFulfilled = isPlansPaid;
                                        _fulfuilments.Data =
                                        new data
                                        {
                                            TotalCost = ConfirmationResult.TotalAmountVatIncluded,
                                            CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO,
                                            CardExpiry = CreditCardInfo.ExpiryDate ?? "",
                                            IsPaid = isPlansPaid
                                        };
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Absher)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;
                                            //_modules.IsFulfilled = isfulfilledForAbsher;
                                            //ListOfMandatory.Add(isfulfilledForAbsher);
                                        }
                                        _fulfuilments.IsFulfilled = isfulfilledForAbsher;
                                        _fulfuilments.Data =
                                        new data
                                        {
                                            Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token,
                                            ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "",
                                            IsValid = isValidToken,
                                        };
                                        if (isfulfilledForAbsher && !(AbsherDetail.ExpiryTime <= DateTime.Now) && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        // else if(AbsherDetail.ExpiryTime <= DateTime.Now && (AbsherDetail.Token != null&& AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Expired;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;

                                    }

                                    else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery)
                                    {
                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;
                                            //if (DeliveryOperation == 3)
                                            //{
                                            //    //_modules.IsFulfilled = true;
                                            //    _fulfuilments.ModuleState = (int)eModuleState.Completed;


                                            //}

                                            // else _modules.IsFulfilled = false;
                                        }
                                        if (DeliveryOperation == 3)
                                        {

                                            _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                            _fulfuilments.IsFulfilled = true;
                                        }
                                        else if (DeliveryOperation == 2)
                                        {
                                            _fulfuilments.IsFulfilled = false;
                                            _fulfuilments.ModuleState = (int)eModuleState.InProgress;
                                        }
                                        else
                                        {
                                            _fulfuilments.IsFulfilled = false;
                                            _fulfuilments.ModuleState = (int)eModuleState.Disabled;
                                        }
                                        _fulfuilments.Data = new data
                                        {
                                            Operation = (int)Core.Utilites.OperationType.ActivationSIM
                                        };



                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery)
                                    {


                                        if (_fulfuilments.Mandatory)
                                        {
                                            mandatoryCounter = +1;

                                            //if (DeliveryOperation == 3) _modules.IsFulfilled = true;
                                            //else _modules.IsFulfilled = false;
                                        }

                                        if (DeliveryOperation == 3)
                                        {

                                            _fulfuilments.IsFulfilled = true;
                                            _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        }
                                        else if (DeliveryOperation == 2)
                                        {
                                            _fulfuilments.IsFulfilled = false;
                                            _fulfuilments.ModuleState = (int)eModuleState.InProgress;
                                        }
                                        else
                                        {
                                            _fulfuilments.IsFulfilled = false;
                                            _fulfuilments.ModuleState = (int)eModuleState.Disabled;
                                        }
                                        _fulfuilments.Data = new data
                                        {
                                            Operation = (int)Core.Utilites.OperationType.SIMOnly
                                        };



                                    }
                                }
                                else
                                {
                                    _fulfuilments.Data = new data();

                                    if (_fulfuilments.Id == (int)eFulfilment.Sim)
                                    {
                                        if (isfulfilledForSim) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }

                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }

                                    else if (_fulfuilments.Id == (int)eFulfilment.Payment)
                                    {
                                        if (isPlansPaid) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.Absher)
                                    {
                                        if (isfulfilledForAbsher && !(AbsherDetail.ExpiryTime <= DateTime.Now) && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Completed;
                                        // else if (AbsherDetail.ExpiryTime <= DateTime.Now && (AbsherDetail.Token != null && AbsherDetail.Token != "")) _fulfuilments.ModuleState = (int)eModuleState.Expired;
                                        else _fulfuilments.ModuleState = (int)eModuleState.Enabled;

                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.ActivationDelivery && _activationModule.Code != "HomeDelivery" && _activationModule.ID != 2)
                                    {
                                        _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }
                                    else if (_fulfuilments.Id == (int)eFulfilment.SIMDelivery && _activationModule.Code != "HomeDelivery" && _activationModule.ID != 2)
                                    {
                                        _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                    }

                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;

                                        isfulfilledForSim = _modules.IsFulfilled;


                                    };
                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +1;
                                        isPlansPaid = _modules.IsFulfilled;

                                    };

                                    if (_fulfuilments.Mandatory)

                                    {
                                        mandatoryCounter = +1;
                                        isfulfilledForAbsher = _modules.IsFulfilled;
                                    };
                                }

                                listOfFulfuilments.Add(_fulfuilments);

                            }

                        }
                        if (mandatoryCounter == 0) _modules.IsFulfilled = true;
                        else
                        {
                            if (_modules.ID == 1)
                                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            _modules.IsFulfilled = !(listOfFulfuilments.Any(x => x.IsFulfilled == false && x.Mandatory == true));

                        }
                        _modules.Fulfilments = listOfFulfuilments;
                        listOfModules.Add(_modules);
                        if (listOfFulfuilments.Count != 0)
                        {
                            List<FulfillmentPreRequisites> PreRequisites = ListOfFulfillmentPreRequisites.Where(x => x.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();
                            if (PreRequisites != null || PreRequisites.Count != 0)
                            {
                                int PreRequisiteCounter = 0;
                                foreach (var _preRequisite in PreRequisites)
                                {

                                    var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
                                    var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
                                    if (preRequisites != null && Fulfillment != null)
                                    {

                                        if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId && PreRequisiteCounter == 0)
                                        {
                                            if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;

                                        }
                                        else
                                        {
                                            PreRequisiteCounter += 1;
                                            if (Fulfillment.ModuleState != (int)eModuleState.Completed) Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
                                        }
                                    }

                                }
                            }
                        }
                        listOfFulfuilments = new List<Fulfuilments>();
                        mandatoryCounter = 0;
                    }

                }
                modules.Modules = listOfModules;
                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return modules;
            }
            else
            {
                modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return modules;
            }
        }

        public SelfActivationResponse Activation()
        {
            SelfActivationResponse selfActivation = new SelfActivationResponse();
            string userIMSI;
            bool isESIM = false;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            ResultCode resultCode = new ResultCode();
            POPlanServices POPlanServices = new POPlanServices();
            int userServicePaymentId = 0;
            bool isPlansPaid = false;
            string absherToken;
            string NewAbsherToken = null;
            using (WSCEntities db = new WSCEntities())
            {
                Registration UserRegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                Booked_Numbers UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (((x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.BookingStatus == 0) || (x.ReservationStatus == 1) || (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)) && x.BookingExpiryDate >= DateTime.Now);
                CustomerEligibililty customerEligibililtyDetails = UserRegistrationDetails.CustomerEligibililty;

                if (customerEligibililtyDetails != null)
                {
                    if (UserCommitNumber != null)
                    {
                        if (UserCommitNumber.IsMNP == true && UserCommitNumber.MNPStatusID == 6 && UserCommitNumber.ReservationStatus == 3)
                        {
                            selfActivation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return selfActivation;
                        }
                        //string absherToken = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid)?.Token ?? "";
                        var CheckIdentity = CheckUserIdentity(regId);

                        if (/*absherToken != ""*/CheckIdentity.Response.IsSuccess == true && CheckIdentity.Response.Code == 8)
                        {
                            ESimDetails _eSimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                            if (_eSimDetails != null)
                            {
                                userIMSI = _eSimDetails.IMSI;
                                isESIM = _eSimDetails.IsESIM ?? false;

                                var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID/*&& x.ServicePaymentId != null*/);


                                if (ifUserHadServicePaymentId != null)
                                {
                                    // Confirmation Api For Cheking The Payment 

                                    if (ifUserHadServicePaymentId.ServicePayment != null)
                                    {
                                        userServicePaymentId = ifUserHadServicePaymentId.ServicePaymentId ?? 0;
                                        isPlansPaid = db.ServicePayment.Any(x => x.ID == userServicePaymentId && x.IsConfirmed == true && x.RegId == UserRegistrationDetails.ID);
                                    }
                                    else
                                    {
                                        if (ifUserHadServicePaymentId.PromotionId != null && ifUserHadServicePaymentId.PromotionId != 0)
                                        {
                                            isPlansPaid = true;
                                        }
                                    }



                                    if (isPlansPaid)
                                    {

                                        using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                                        {

                                            if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                                            {
                                                string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                                                string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                                                client.ClientCredentials.UserName.UserName = _activationUsername;
                                                client.ClientCredentials.UserName.Password = _activationPassword;
                                            }



                                            ActivationService.EngineLanguage language;
                                            string lang = HttpClientContext.Get("Lang").ToLower();
                                            if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                                            else language = ActivationService.EngineLanguage.Local;
                                            absherToken = CheckIdentity.AbsherToken;
                                            bool isAbsher = false;
                                            if (!string.IsNullOrEmpty(CheckIdentity.transactionId))
                                            {
                                                NewAbsherToken = absherToken;
                                                absherToken = null;
                                                isAbsher = true;
                                            }
                                            if (postpaidproducts.Contains(UserCommitNumber.ProductCode) && UserCommitNumber.ProductCode == "10")
                                            {
                                                ratePlan = "postpaid";
                                            }
                                            else
                                            {
                                                ratePlan = "prepaid";
                                            }

                                            var Results = client.ActivateByIAMToken(new ActivationService.ActivateByIAMTokenRequest
                                            {
                                                Email = UserRegistrationDetails.Email,
                                                ParentCRMAccountId = UserRegistrationDetails.AccountNumber,
                                                Process = ActivationService.SelfActivationProcess.Normal,
                                                IDNumber = customerEligibililtyDetails.IDNumber,
                                                IDTypeCode = customerEligibililtyDetails.IDType,
                                                CountryCode = customerEligibililtyDetails.NationalityID,
                                                MSISDN = UserCommitNumber.BookedNumber,
                                                IAMToken = absherToken,
                                                IsESIMActivation = isESIM,
                                                Brand = ActivationService.BrandsEnum.Virgin,
                                                CityID = Convert.ToInt32(customerEligibililtyDetails.CityID),
                                                Address = string.Empty,
                                                RatePlan = ratePlan,
                                                IsDefaultSubscription = true,
                                                Language = language,
                                                KitID = userIMSI ?? null,
                                                AbsherToken = NewAbsherToken,
                                                MNPPortIn = UserCommitNumber.IsMNP ? new ActivationService.MNPPortIn
                                                {
                                                    ContactNumber = UserCommitNumber.MNPContactNumber,
                                                    MSISDN = UserCommitNumber.BookedNumber,
                                                    OperatorID = UserCommitNumber.OperatorId ?? 0,
                                                    IsPortIn = true
                                                } : new ActivationService.MNPPortIn()
                                            });
                                            if (Results.IsSuccess == true)
                                            {
                                                if (isAbsher)
                                                {
                                                    AbsherProxy.UpdateMobileNumberForAbsherAsync(UserCommitNumber.BookedNumber, CheckIdentity.transactionId);
                                                }
                                                if (isESIM)
                                                {
                                                    selfActivation.SMDP_URL = Results.ESIMData.SMDP_URL;

                                                }
                                                else
                                                {
                                                    selfActivation.SMDP_URL = string.Empty;
                                                }
                                            }
                                            else
                                            {

                                                //selfActivation.Response.SuccessMessage = "";

                                                selfActivation.Response = ActivationMapedResponseError(Convert.ToInt16(Results.ResponseCode));
                                                //LP.WSC.Core.Logs.Logs.IntegrationError("Activation", "ErrorMessage=" + Results.ResponseMessage + "" + "ResponseCode=" + Results.ResponseCode, null);
                                                if (Results.ResponseCode == ConfigurationManager.AppSettings["AbsherInvalidTokenResponseCode"])
                                                {
                                                    var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
                                                    if (absherToken != null)
                                                    {
                                                        db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.Token == absherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                                        db.SaveChanges();
                                                    }
                                                    else if (isAbsher)
                                                    {
                                                        db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.AbsherToken == NewAbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                                        db.SaveChanges();
                                                    }
                                                }

                                                return selfActivation;
                                            }
                                        }

                                        selfActivation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return selfActivation;
                                    }
                                    else
                                    {
                                        selfActivation.Response = (new ValidationMsg())[ResponseCode.PlansNotPaid].Result;
                                        return selfActivation;
                                    }

                                }
                                else
                                {
                                    selfActivation.Response = (new ValidationMsg())[ResponseCode.PlansNotPaid].Result;
                                    return selfActivation;

                                }
                                //}

                            }
                            else
                            {
                                selfActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                                return selfActivation;
                            }
                        }
                        else
                        {
                            selfActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                            selfActivation.Response = CheckIdentity.Response;
                            return selfActivation;
                        }
                    }
                    else
                    {
                        selfActivation.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                        return selfActivation;
                    }
                }
                else
                {
                    selfActivation.Response = (new ValidationMsg())[ResponseCode.ValidateMSISDNFirst].Result;
                    return selfActivation;
                }
            }

        }

        public ModulesResponse NewModules(bool IncludeCustomerData)
        {
            AbsherDetails AbsherDetail = null;
            ESimDetails EsimDetail = null;
            ConfirmationResponse ConfirmationResult = null;
            CreditCardInfo CreditCardInfo = null;
            ModulesResponse modules = new ModulesResponse();
            List<Fulfuilments> listOfFulfuilments = new List<Fulfuilments>();
            List<modules> listOfModules = new List<modules>();
            bool isfulfilledForSim = false;
            bool isfulfilledForAbsher = false;
            bool isPlansPaid = false;
            bool isValidToken = true;
            int DeliveryOperation = 0;
            int mandatoryCounter = 0;
            int userServicePaymentId = 0;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId != 0)
            {
                if (IncludeCustomerData)
                {
                    IRestResponse confirmationResponse = null;
                    if (FillHeaders(_confirmationAPIURL, Method.GET, out confirmationResponse))
                        ConfirmationResult = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(confirmationResponse.Content);
                    else
                    {
                        ConfirmationResult = new ConfirmationResponse();
                        ConfirmationResult.TotalAmountVatIncluded = 0;
                    }

                    IRestResponse creditCardInfoResponse = null;
                    if (FillHeaders(_creditCardInfoAPIURL, Method.GET, out creditCardInfoResponse))
                        CreditCardInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<CreditCardInfo>(creditCardInfoResponse.Content);
                    else
                        CreditCardInfo = new CreditCardInfo();

                    GetDelivaeryOperation(regId, out DeliveryOperation);
                }

                using (WSCEntities db = new WSCEntities())
                {
                    var userSelectedPlanWithPayment = db.UserSelectedPlan.FirstOrDefault(userPlan => userPlan.RegId == regId && userPlan.ServicePaymentId != null);
                    if (userSelectedPlanWithPayment != null)
                    {
                        userServicePaymentId = userSelectedPlanWithPayment.ServicePaymentId ?? 0;
                        isPlansPaid = db.ServicePayment.Any(payment => payment.ID == userServicePaymentId && payment.IsConfirmed == true);
                    }

                    List<ActivationModules> _activationModules = db.ActivationModules.Where(module => module.IsActive == true).ToList();
                    List<ProcessFulfuilments> processFulfuilments = db.ProcessFulfuilments.ToList();
                    List<ActivationModuleFulfuilments> _activationModuleFulfuilments = db.ActivationModuleFulfuilments.ToList();

                    EsimDetail = db.ESimDetails.FirstOrDefault(details => details.RegID == regId && details.IsValid == true);
                    AbsherDetail = db.AbsherDetails.FirstOrDefault(details => details.RegID == regId && details.ExpiryTime >= DateTime.Now && details.IsValid);
                    if (EsimDetail == null) { EsimDetail = new ESimDetails(); isValidToken = false; }
                    else { isfulfilledForSim = true; }
                    if (AbsherDetail == null) { AbsherDetail = new AbsherDetails(); }
                    else { isfulfilledForAbsher = true; }

                    foreach (var _activationModule in _activationModules)
                    {
                        LP.WSC.Micro.DataContract.Activations.modules _modules = new LP.WSC.Micro.DataContract.Activations.modules();
                        _modules.Code = _activationModule.Code;
                        _modules.Name = _activationModule.Name;
                        _modules.ID = _activationModule.ID;
                        _modules.ProcessName = _activationModule.ProcessName;
                        _modules.IsFulfilled = false;

                        foreach (var _processFulfuilments in processFulfuilments)
                        {
                            bool IfRequiredFulfuilment = _activationModuleFulfuilments.Any(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID);
                            if (IfRequiredFulfuilment)
                            {
                                LP.WSC.Micro.DataContract.Activations.Fulfuilments _fulfuilments = new LP.WSC.Micro.DataContract.Activations.Fulfuilments();
                                _fulfuilments.Id = _processFulfuilments.ID;
                                _fulfuilments.Key = _processFulfuilments.Key;
                                _fulfuilments.Mandatory = _activationModuleFulfuilments.FirstOrDefault(mfulfill => mfulfill.ProcessFulfuilmentID == _processFulfuilments.ID && mfulfill.ActivationModuleID == _modules.ID).IsMandotry;

                                if (IncludeCustomerData)
                                {
                                    IsFulfilledAndData isFulfilledAndData = new IsFulfilledAndData();
                                    data _Data = new data();
                                    switch (_fulfuilments.Id)
                                    {
                                        case (int)eFulfilment.Sim:
                                            _Data.IsESimSelected = EsimDetail.IsESIM ?? false;
                                            _Data.IMSI = string.IsNullOrEmpty(EsimDetail.IMSI) ? "" : EsimDetail.IMSI;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForSim, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.Payment:
                                            _Data.TotalCost = ConfirmationResult.TotalAmountVatIncluded;
                                            _Data.CardNumber = string.IsNullOrEmpty(CreditCardInfo.CARDNO) ? "" : CreditCardInfo.CARDNO;
                                            _Data.CardExpiry = CreditCardInfo.ExpiryDate ?? "";
                                            _Data.IsPaid = isPlansPaid;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isPlansPaid, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.Absher:
                                            _Data.Token = string.IsNullOrEmpty(AbsherDetail.Token) ? "" : AbsherDetail.Token;
                                            _Data.ExpiryDate = (AbsherDetail.ExpiryTime).ToWSCFormat() ?? "";
                                            _Data.IsValid = isValidToken;

                                            isFulfilledAndData = new IsFulfilledAndData { IsFulfilled = isfulfilledForAbsher, Data = _Data };
                                            UpdateFulfuilmentDetails(_fulfuilments.Mandatory, isFulfilledAndData, ref _modules, ref _fulfuilments, ref mandatoryCounter);
                                            break;

                                        case (int)eFulfilment.ActivationDelivery:
                                        case (int)eFulfilment.SIMDelivery:
                                            if (_fulfuilments.Mandatory) mandatoryCounter = +1;

                                            if (DeliveryOperation == (int)DataContract.Activations.eDelivery.SIMDelivered) _modules.IsFulfilled = true;
                                            else _modules.IsFulfilled = false;
                                            _fulfuilments.Data = new data
                                            {
                                                Operation = DeliveryOperation
                                            };
                                            _fulfuilments.ModuleState = (int)eModuleState.Disabled;
                                            break;
                                    }
                                }
                                else
                                {
                                    _fulfuilments.Data = new data();

                                    switch (_fulfuilments.Id)
                                    {
                                        case (int)eFulfilment.Sim:
                                            _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForSim, _fulfuilments.ModuleState);
                                            break;
                                        case (int)eFulfilment.Payment:
                                            _fulfuilments.ModuleState = UpdateModuleState(isPlansPaid, _fulfuilments.ModuleState);
                                            break;
                                        case (int)eFulfilment.Absher:
                                            _fulfuilments.ModuleState = UpdateModuleState(isfulfilledForAbsher, _fulfuilments.ModuleState);
                                            break;

                                        case (int)eFulfilment.ActivationDelivery:
                                        case (int)eFulfilment.SIMDelivery:
                                            _fulfuilments.ModuleState = (int)eModuleState.Enabled;
                                            break;
                                    }

                                    if (_fulfuilments.Mandatory)
                                    {
                                        mandatoryCounter = +3;
                                        isfulfilledForSim = _modules.IsFulfilled;
                                        isPlansPaid = _modules.IsFulfilled;
                                        isfulfilledForAbsher = _modules.IsFulfilled;
                                    };
                                }
                                listOfFulfuilments.Add(_fulfuilments);
                            }
                        }

                        if (mandatoryCounter == 0) _modules.IsFulfilled = true;
                        _modules.Fulfilments = listOfFulfuilments;
                        listOfModules.Add(_modules);
                        if (listOfFulfuilments.Count != 0)
                        {
                            List<FulfillmentPreRequisites> PreRequisites = db.FulfillmentPreRequisites.Where(preRequisite => preRequisite.PreRequisitesModuleFulfillmentId != null).ToList<FulfillmentPreRequisites>();

                            if (PreRequisites != null || PreRequisites.Count != 0)
                            {
                                int PreRequisiteCounter = 0;
                                foreach (var _preRequisite in PreRequisites)
                                {
                                    var preRequisites = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.PreRequisitesModuleFulfillmentId);
                                    var Fulfillment = listOfFulfuilments.FirstOrDefault(x => x.Id == _preRequisite.ModuleFulfillmentId);
                                    if (preRequisites != null && Fulfillment != null)
                                    {
                                        if (preRequisites.ModuleState == _preRequisite.PreRequisitesStateId && PreRequisiteCounter == 0)
                                        {
                                            Fulfillment.ModuleState = _preRequisite.ActionStateId ?? 0;
                                        }
                                        else
                                        {
                                            PreRequisiteCounter += 1;
                                            Fulfillment.ModuleState = _preRequisite.InitialStateId ?? 0;
                                        }
                                    }
                                }
                            }
                        }
                        listOfFulfuilments = new List<Fulfuilments>();
                        mandatoryCounter = 0;
                    }
                }
                modules.Modules = listOfModules;
                modules.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return modules;
            }
            else
            {
                modules.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return modules;
            }
        }

        public bool FillHeaders(string ApiUrl, Method MethodVerb, out IRestResponse RestResponseAsJSON)
        {
            var client = new RestClient(ApiUrl);
            var request = new RestRequest(MethodVerb);

            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
            request.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

            RestResponseAsJSON = client.Execute(request);

            return RestResponseAsJSON.IsSuccessful;
        }

        public void GetDelivaeryOperation(int regId, out int DeliveryOperation)
        {
            using (WSCEntities db = new WSCEntities())
            {
                bool IsTripEnded = false;
                DeliveryCommunicator.TripInformationResponse tripInfo = new DeliveryCommunicator.TripInformationResponse();
                DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(deliveryRequest => deliveryRequest.RequestDateTime)
                    .FirstOrDefault(deliveryRequest => deliveryRequest.RegID == regId && (deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.WaitingToAssignToDelivery || deliveryRequest.RequestStatus == (int)eDeliveryRequestStatus.Confirmed) && !string.IsNullOrEmpty(deliveryRequest.CareemBookingID));

                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                        delivery = null;
                    if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                    {
                        try
                        {
                            IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
                            tripInfo = Client.GetTripInformation(delivery.CareemBookingID, regId);
                        }
                        catch (Exception ex)
                        {
                            delivery = null;
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                        }
                    }
                }
                Registration user = db.Registration.FirstOrDefault(reg => reg.ID == regId && reg.IsActive);
                bool IsAnyNumberChanged = user.Booked_Numbers.Where(bookedNo => bookedNo.RegId == user.ID).Any(bookedNo => bookedNo.BookingStatus == (int)eBookingStatus.NumberChanged);

                if (tripInfo != null && tripInfo.status != null)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.SIMDelivered;
                else if (tripInfo.status != null && (tripInfo.status.ToUpper() == "UPCOMING") && !IsAnyNumberChanged)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryRequested;
                else if (!IsTripEnded && delivery != null && !IsAnyNumberChanged)
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.DeliveryInProgress;
                else
                    DeliveryOperation = (int)DataContract.Activations.eDelivery.NoDelivery;
            }
        }

        public void UpdateFulfuilmentDetails(bool mandatory, IsFulfilledAndData isFulfilledAndData, ref modules modules, ref Fulfuilments fulfuilments, ref int mandatoryCounter)
        {
            if (mandatory)
            {
                mandatoryCounter = +1;
                modules.IsFulfilled = isFulfilledAndData.IsFulfilled;
            }

            fulfuilments.IsFulfilled = isFulfilledAndData.IsFulfilled;
            fulfuilments.Data = isFulfilledAndData.Data;

            fulfuilments.ModuleState = UpdateModuleState(isFulfilledAndData.IsFulfilled, fulfuilments.ModuleState);
        }

        public int UpdateModuleState(bool isfulfilled, int _ModuleStates)
        {
            if (isfulfilled)
                _ModuleStates = (int)eModuleState.Completed;
            else
                _ModuleStates = (int)eModuleState.Enabled;

            return _ModuleStates;
        }

        public ResponseResult ActivationMapedResponseError(int ErrorCode)
        {
            ResponseResult _activationMapedResponseError = new ResponseResult();

            switch (ErrorCode)
            {
                case 1:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return _activationMapedResponseError;
                case 3:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotValidInNobill].Result;
                    return _activationMapedResponseError;
                case 13:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.IMSINotValidInNobill].Result;
                    return _activationMapedResponseError;
                case 15:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidCustomerId].Result;
                    return _activationMapedResponseError;
                case 16:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.Kitalreadyactivated].Result;
                    return _activationMapedResponseError;
                case 21:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableNumbersAtNobill].Result;
                    return _activationMapedResponseError;
                case 22:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.FailedToGetAvailableNumbersFromNobill].Result;
                    return _activationMapedResponseError;
                case 24:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SimSubscriptionTypeIsNotFound].Result;
                    return _activationMapedResponseError;
                case 25:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MaxNumberOfSubscriptionsReached].Result;
                    return _activationMapedResponseError;
                case 34:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.PreAssignedMsisdnNIsNotAvailable].Result;
                    return _activationMapedResponseError;
                case 60:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.IDNotFoundInNIC].Result;
                    return _activationMapedResponseError;
                case 61:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.DeviceIdNotRegistered].Result;
                    return _activationMapedResponseError;
                case 62:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotMatchNIC].Result;
                    return _activationMapedResponseError;
                case 65:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SematiRequestError].Result;
                    return _activationMapedResponseError;
                case 70:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIdDigits].Result;
                    return _activationMapedResponseError;
                case 103:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIDType].Result;
                    return _activationMapedResponseError;
                case 105:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSIMNumber].Result;
                    return _activationMapedResponseError;
                case 106:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileAlreadyActivated].Result;
                    return _activationMapedResponseError;
                case 107:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileNumberNotFound].Result;
                    return _activationMapedResponseError;
                case 108:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MobileNumberActivatedWithDifferentID].Result;
                    return _activationMapedResponseError;
                case 109:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoActiveSIMFoundForMobileNumber].Result;
                    return _activationMapedResponseError;
                case 110:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.MinimumOneActiveSIMShouldRemain].Result;
                    return _activationMapedResponseError;
                case 111:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ActivationAlreadyInProgress].Result;
                    return _activationMapedResponseError;
                case 112:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotValidVirginKit].Result;
                    return _activationMapedResponseError;
                case 119:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidGeoLocation].Result;
                    return _activationMapedResponseError;
                case 131:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.RestrictedIdType].Result;
                    return _activationMapedResponseError;
                case 150:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ExpiredSematiToken].Result;
                    return _activationMapedResponseError;
                case 151:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSematiGeofence].Result;
                    return _activationMapedResponseError;
                case 159:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ActivationBlockedForSameIDNumber].Result;
                    return _activationMapedResponseError;
                case 163:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.SematiNoExceptionCaseForDiplomatic].Result;
                    return _activationMapedResponseError;
                case 166:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NotEligible].Result;
                    return _activationMapedResponseError;
                case 167:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSematiOTP].Result;
                    return _activationMapedResponseError;
                case 173:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidSubscriptionType].Result;
                    return _activationMapedResponseError;
                case 181:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableNumbers].Result;
                    return _activationMapedResponseError;
                case 191:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoBookingAvailable].Result;
                    return _activationMapedResponseError;
                case 220:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.PaymentIsNotCompleted].Result;
                    return _activationMapedResponseError;
                case 221:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.InvalidIAMToken].Result;
                    return _activationMapedResponseError;
                case 222:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ExpiredIAMToken].Result;
                    return _activationMapedResponseError;
                case 224:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.NoAvailableESIM].Result;
                    return _activationMapedResponseError;
                case 225:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.AuthenticationMethodExceededTheLimit].Result;
                    return _activationMapedResponseError;
                default:
                    _activationMapedResponseError = (new ValidationMsg())[ResponseCode.GeneralErrorFromCAS].Result;
                    return _activationMapedResponseError;

            }
            _activationMapedResponseError = (new ValidationMsg())[ResponseCode.ValidateMSISDNFirst].Result;

            return _activationMapedResponseError;
        }

        public RequestActivation RequestActivation()
        {

            RequestActivation requestActivation = new RequestActivation();
            string userIMSI;
            bool isESIM = false;
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            ResultCode resultCode = new ResultCode();
            POPlanServices POPlanServices = new POPlanServices();
            int userServicePaymentId = 0;
            int PaymentTransactionId = 0;
            string PAYID = "";
            bool isPlansPaid = false;
            string absherToken;
            using (WSCEntities db = new WSCEntities())
            {
                Registration UserRegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                //Booked_Numbers UserCommitNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && ((x.ReservationStatus == 3 && x.BookingStatus == 0) || (x.ReservationStatus == 1)) && x.BookingExpiryDate >= DateTime.Now);
                //Booked_Numbers UserCommitNumber = UserRegistrationDetails.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && /*(*//*(*/x.ReservationStatus == 3 && x.BookingStatus == 0/*)*/ /*|| (x.ReservationStatus == 1)*//*)*/ && x.BookingExpiryDate >= DateTime.Now);
                Booked_Numbers UserCommitNumber = UserRegistrationDetails.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber) && x.BookingStatus == 0 && x.BookingExpiryDate >= DateTime.Now);

                CustomerEligibililty customerEligibililtyDetails = UserRegistrationDetails.CustomerEligibililty;

                if (customerEligibililtyDetails != null && customerEligibililtyDetails.IsEligibile == true)
                {
                    if (UserCommitNumber != null)
                    {
                        if ((UserCommitNumber.IsMNP == true && UserCommitNumber.MNPStatusID == 6 && UserCommitNumber.ReservationStatus == 3)
                            || (UserCommitNumber.RedemptionTime!=null && UserCommitNumber.ActivationState!=3))
                        {
                            requestActivation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return requestActivation;
                        }

                        //string absherTo
                        //ken = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime >= DateTime.Now && x.IsValid)?.Token ?? "";
                        var CheckIdentity = CheckUserIdentity(regId);

                        if (/*absherToken != ""*/ CheckIdentity.Response.IsSuccess == true && CheckIdentity.Response.Code == 8)
                        {
                            ESimDetails _eSimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                            if (_eSimDetails != null)
                            {
                                userIMSI = _eSimDetails.IMSI;
                                isESIM = _eSimDetails.IsESIM ?? false;

                                var ifUserHadServicePaymentId = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID/*&& x.ServicePaymentId != null*/);

                                if (ifUserHadServicePaymentId != null)
                                {
                                    // Confirmation Api For Cheking The Payment 

                                    if (ifUserHadServicePaymentId.ServicePayment != null)
                                    {
                                        userServicePaymentId = ifUserHadServicePaymentId.ServicePaymentId ?? 0;
                                        isPlansPaid = db.ServicePayment.Any(x => x.ID == userServicePaymentId && x.IsConfirmed == true && x.RegId == UserRegistrationDetails.ID);
                                        if (isPlansPaid)
                                        {
                                            var servicePayment = db.ServicePayment.FirstOrDefault(x => x.ID == userServicePaymentId && x.IsConfirmed == true && x.RegId == UserRegistrationDetails.ID && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard));
                                            if (servicePayment != null)
                                            {
                                                PaymentTransactionId = servicePayment.PaymentTransactionId ?? 0;
                                                PAYID = servicePayment.PAYID;
                                                var paymentgateway = new PaymentGateWayAPIs();
                                                var PaymentStatus = paymentgateway.CheckPaymentStatusV3(PaymentTransactionId);
                                                if (PaymentStatus.Status == 21)
                                                {
                                                    isPlansPaid = false;
                                                    servicePayment.PaymentStatus = (int)Core.Utilites.PaymentStatus.Void;

                                                    UserCommitNumber.ReservationStatus = (int)ReservationType.cancel;
                                                    UserCommitNumber.CancelReservationTime = DateTime.Now;

                                                    db.UserSelectedPlan.RemoveRange(db.UserSelectedPlan.Where(x => x.RegId == regId && x.BookedNumberId == UserCommitNumber.ID).AsEnumerable());
                                                    db.SaveChanges();
                                                    requestActivation.Response = (new ValidationMsg())[ResponseCode.PaymentAuthorizedIsExpired].Result;
                                                    return requestActivation;
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if ((ifUserHadServicePaymentId.PromotionId != null && ifUserHadServicePaymentId.PromotionId != 0) || ifUserHadServicePaymentId.IsPlanPaid)
                                        {
                                            isPlansPaid = true;
                                        }
                                    }

                                    if (isPlansPaid)
                                    {
                                        UserCommitNumber.ActivationState = 1;

                                        db.SaveChanges();

                                        absherToken = CheckIdentity.AbsherToken;

                                        Task.Run(() => ActivationServiceClient(UserRegistrationDetails, customerEligibililtyDetails, UserCommitNumber, absherToken, CheckIdentity.transactionId, isESIM, userIMSI, regId, PAYID));
                                        requestActivation.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                                        if (UserCommitNumber.IsMNP)
                                        {
                                            UserCommitNumber.MNPStatusID = (int)MNPStatus.Pending;
                                            UserCommitNumber.ActivationState = 1;
                                        }
                                        db.SaveChanges();
                                        return requestActivation;
                                    }
                                    else
                                    {
                                        requestActivation.Response = (new ValidationMsg())[ResponseCode.PlansNotPaid].Result;
                                        return requestActivation;
                                    }

                                }
                                else
                                {
                                    requestActivation.Response = (new ValidationMsg())[ResponseCode.PlansNotPaid].Result;
                                    return requestActivation;

                                }
                                //}

                            }
                            else
                            {
                                requestActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                                return requestActivation;
                            }
                        }
                        else
                        {
                            //requestActivation.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                            requestActivation.Response = CheckIdentity.Response;
                            return requestActivation;
                        }
                    }
                    else
                    {
                        requestActivation.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                        return requestActivation;
                    }
                }
                else
                {
                    requestActivation.Response = (new ValidationMsg())[ResponseCode.ValidateMSISDNFirst].Result;
                    return requestActivation;
                }
            }
        }

        public void ActivationServiceClient(Registration UserRegistrationDetails, CustomerEligibililty customerEligibililtyDetails, Booked_Numbers UserCommitNumber, string absherToken, string absherTransactionID, bool isESIM, string userIMSI, int regId, string PAYID)
        {
            string NewAbsherToken = null;
            bool IsAbsher = false;
            if (!string.IsNullOrEmpty(absherTransactionID))
            {
                NewAbsherToken = absherToken;
                absherToken = null;
                IsAbsher = true;
            }
            try
            {
                RequestActivation requestActivation = new RequestActivation();
                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                {
                    if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableActivationServiceCredentials")))
                    {
                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                        client.ClientCredentials.UserName.UserName = _activationUsername;
                        client.ClientCredentials.UserName.Password = _activationPassword;
                    }

                    ActivationService.EngineLanguage language;
                    string lang = HttpClientContext.Get("Lang").ToLower();
                    if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                    else language = ActivationService.EngineLanguage.Local;
                    if (postpaidproducts.Contains(UserCommitNumber.ProductCode) && UserCommitNumber.ProductCode == "10")
                    {
                        ratePlan = "postpaid";
                    }
                    else
                    {
                        ratePlan = "prepaid";
                    }
                    using (WSCEntities db = new WSCEntities())
                    {
                       if (UserCommitNumber != null && UserCommitNumber.RetryActivationCount==0)
                        {
                            var servicePayment = db.ServicePayment.Where(x => x.RegId == regId).OrderByDescending(x => x.ID).FirstOrDefault(pt => pt.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || pt.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard);
                            if (servicePayment != null)
                            {
                                var contactInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == regId);
                                string Summary = $"MSISDN: {UserCommitNumber.BookedNumber}, Email: {UserCommitNumber?.Email}, PaymentAuthorizationCode:{servicePayment.PAYID}, ContactNumber: {contactInfo.ContactNumber}";
                                string desc = "Activation has failed, and the payment was not captured.";
                                
                                AddTicketResponse AddTicket = CRMWrapper.AddTicket(new AddTicketRequest()
                                {
                                    PhoneNo = UserCommitNumber.BookedNumber,
                                    Summary = Summary,
                                    Description = desc,
                                    Group_ID = "",
                                    Priorty = "",
                                    Status = "",
                                    TicketType = "",
                                    TicketCategory = TicketCategory,//"Other",
                                    SubTicketCategory = SubTicketCategory,// "Other",
                                    Attachment = "",
                                    ContactPhone = contactInfo.ContactNumber,
                                    PendingFor = "",
                                    Source = "",
                                    numberLimit = "",
                                    FileName = "",
                                    Brand = 2,
                                    Email = UserCommitNumber?.Email
                                });
                            }
                        }
                    }

                        var Results = client.ActivateByIAMToken(new ActivationService.ActivateByIAMTokenRequest
                    {
                        Email = UserRegistrationDetails.Email,
                        ParentCRMAccountId = UserRegistrationDetails.AccountNumber,
                        Process = ActivationService.SelfActivationProcess.Normal,
                        IDNumber = customerEligibililtyDetails.IDNumber,
                        IDTypeCode = customerEligibililtyDetails.IDType,
                        CountryCode = customerEligibililtyDetails.NationalityID,
                        MSISDN = UserCommitNumber.BookedNumber,
                        IAMToken = absherToken,
                        IsESIMActivation = isESIM,
                        Brand = ActivationService.BrandsEnum.Virgin,
                        CityID = Convert.ToInt32(customerEligibililtyDetails.CityID),
                        Address = string.Empty,
                        RatePlan = ratePlan,
                        IsDefaultSubscription = true,
                        Language = language,
                        KitID = userIMSI ?? null,
                        AbsherToken = NewAbsherToken,
                        MNPPortIn = UserCommitNumber.IsMNP ? new ActivationService.MNPPortIn
                        {
                            ContactNumber = UserCommitNumber.MNPContactNumber,
                            MSISDN = UserCommitNumber.BookedNumber,
                            OperatorID = UserCommitNumber.OperatorId ?? 0,
                            IsPortIn = true
                        } : new ActivationService.MNPPortIn()
                    });
                    // LP.WSC.Core.Logs.Logs.Information("RequestActivationV1", "RatePlan=" + ratePlan + "" + "Email=" + UserRegistrationDetails.Email, null);
                    using (WSCEntities db = new WSCEntities())
                    {
                        if (Results.IsSuccess == true)
                        {
                            if (IsAbsher)
                            {
                                AbsherProxy.UpdateMobileNumberForAbsherAsync(UserCommitNumber.BookedNumber, absherTransactionID);
                            }
                            var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && ((x.ReservationStatus == 3) || (x.ReservationStatus == 1)) && x.BookingExpiryDate >= DateTime.Now);
                            if (BookedNumber != null)
                            {
                                BookedNumber.RetryActivationCount = (BookedNumber.RetryActivationCount == null ? 0 : (BookedNumber.RetryActivationCount + 1));
                                try
                                {
                                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = UserRegistrationDetails.CustomerID.ToString(), customerjourneystatus = CRMSIMType, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = isESIM ? "eSIM" : "normal SIM" });
                                }
                                catch { };
                                if (!BookedNumber.IsMNP)
                                    BookedNumber.ActivationState = 2;
                                //else
                                //{
                                //    BookedNumber.ActivationState = 1;
                                //    BookedNumber.MNPStatusID = (int)MNPStatus.Pending;
                                //}
                                var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
                                if (absherToken != null)
                                {
                                    db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.Token == absherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                }
                                else if (IsAbsher)
                                {
                                    db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.AbsherToken == NewAbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                }
                                db.SaveChanges();

                                //#region Capturepayment
                                //if (!string.IsNullOrEmpty(PAYID))
                                //{
                                //    PaymentGateWayAPIs paymentgateway = new PaymentGateWayAPIs();
                                //    UpdateAuthorizeTransactionsRequest UpdateAuthorizeRequest = new UpdateAuthorizeTransactionsRequest();

                                //    UpdateAuthorizeTransactionsResponse UpdateAuthorizeResponse = new UpdateAuthorizeTransactionsResponse();
                                //    UpdateAuthorizeRequest.AuthID = PAYID;
                                //    UpdateAuthorizeRequest.Subscribername = null;
                                //    UpdateAuthorizeRequest.UserIp = "10.10.10.10";
                                //    UpdateAuthorizeRequest.Channel = null;
                                //    UpdateAuthorizeRequest.COM = Core.wsPaymentGateWay.eServiceTypes.OneTimeRecharge.ToString() + "_" + BookedNumber.BookedNumber + "_Charge";
                                //    UpdateAuthorizeRequest.Ownertelno = null;
                                //    UpdateAuthorizeRequest.Ownertown = null;
                                //    UpdateAuthorizeRequest.Device = null;
                                //    UpdateAuthorizeRequest.PaymentChannelID = ePaymentChannelID.CreditCardPayFort;
                                //    UpdateAuthorizeRequest.IsSuccess = true;


                                //    UpdateAuthorizeResponse = paymentgateway.UpdateAuthorizeTransactions(UpdateAuthorizeRequest);
                                //    var AuthPayment = db.ServicePayment.FirstOrDefault(x => x.PAYID == PAYID && x.RegId == regId && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard));
                                //    if (UpdateAuthorizeResponse.response.IsSuccess)
                                //    {
                                //        var strData = JsonConvert.DeserializeObject<dynamic>(UpdateAuthorizeResponse.response.SuccessMessage);
                                //        var servicePayment = new ServicePayment
                                //        {
                                //            PaymentTransactionId = strData.PaymentTransactionsId,
                                //            ServiceId = (int)LP.WSC.Core.Utilites.Services.CaptureForOnboarding,
                                //            MSISDN = AuthPayment.MSISDN,
                                //            CreationDate = DateTime.Now,
                                //            RegId = regId,
                                //            PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                                //            Amount = AuthPayment.Amount,
                                //            PAYID = PAYID,
                                //            OrderID = strData.OrderId,
                                //            IsConfirmed = true,
                                //            IsServiceDelivered = true,
                                //            PaymentStatus = (int)PaymentStatus.PaymentConfirmed,
                                //        };
                                //        db.ServicePayment.Add(servicePayment);
                                //        db.SaveChanges();
                                //        //service payment
                                //    }
                                //    else
                                //    {
                                //        var PaymentStatus = paymentgateway.CheckPaymentStatusV3((int)AuthPayment.PaymentTransactionId);
                                //        var strData = JsonConvert.DeserializeObject<dynamic>(UpdateAuthorizeResponse.response.ErrorMessage);
                                //        var servicePayment = new ServicePayment
                                //        {
                                //            PaymentTransactionId = strData.PaymentTransactionsId,
                                //            ServiceId = (int)LP.WSC.Core.Utilites.Services.CaptureForOnboarding,
                                //            MSISDN = AuthPayment.MSISDN,
                                //            CreationDate = DateTime.Now,
                                //            RegId = regId,
                                //            PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.CreditCardPayfort,
                                //            Amount = AuthPayment.Amount,
                                //            PAYID = PAYID,
                                //            OrderID = strData.OrderId,
                                //            PaymentStatus = PaymentStatus.Status
                                //        };
                                //        db.ServicePayment.Add(servicePayment);
                                //        db.SaveChanges();
                                //        //add new table to retry capture
                                //    }
                                //}
                                //#endregion
                            }
                        }
                        else
                        {
                            var BookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && ((x.ReservationStatus == 3) || (x.ReservationStatus == 1)) && x.BookingExpiryDate >= DateTime.Now);
                            if (BookedNumber != null)
                            {
                                BookedNumber.ActivationState = 3;
                                BookedNumber.RetryActivationCount = (BookedNumber.RetryActivationCount == null ? 0 : (BookedNumber.RetryActivationCount + 1));
                                var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
                                if (absherToken != null)
                                {

                                    db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.Token == absherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                }
                                else if (IsAbsher)
                                {
                                    db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.AbsherToken == NewAbsherToken && (x.Category == AbsherCategory.ID || x.Category == null)).IsValid = false;
                                }
                                db.SaveChanges();
                                requestActivation.Response = ActivationMapedResponseError(Convert.ToInt16(Results.ResponseCode));
                                LP.WSC.Core.Logs.Logs.IntegrationError("RequestActivationV1", "ErrorMessage=" + requestActivation.Response.ErrorMessage + "" + "ResponseCode=" + requestActivation.Response.Code, null);
                            }
                        }






                    }

                }
            }
            catch (Exception e)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("RequestActivationV1", "ErrorMessage=" + e /*+ "" + "ResponseCode=" + requestActivation.Response.Code*/, null);
            }
        }

        public submitCustomerContact submitCustomerContact(string Name, string ContactNumber)
        {
            submitCustomerContact Results = new DataContract.Activations.submitCustomerContact();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

            if (regId != 0)
            {

                using (WSCEntities db = new WSCEntities())
                {
                    //Registration UserDetail = db.Registration.FirstOrDefault(x => x.ID == regId);
                    CustomerContactInfo info = new CustomerContactInfo
                    {
                        RegId = regId,
                        ContactNumber = ContactNumber,
                        Name = Name,
                        SubmitTime = DateTime.Now

                    };
                    db.CustomerContactInfo.Add(info);
                    db.SaveChanges();

                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Results;

        }

        public DataContract.Activations.UserIdentity CheckUserIdentity(int RegId)
        {
            DataContract.Activations.UserIdentity _userIdentity = new DataContract.Activations.UserIdentity();
            using (WSCEntities db = new WSCEntities())
            {
                var AbsherCategory = db.AbsherCategory.FirstOrDefault(x => x.Category.ToLower() == "activation");
                AbsherDetails AbsherToken = db.AbsherDetails.FirstOrDefault(x => x.RegID == RegId && x.IsValid == true && x.ExpiryTime >= DateTime.Now && (x.Category == AbsherCategory.ID || x.Category == null));
                if (AbsherToken != null)
                {
                    _userIdentity.AbsherToken = AbsherToken.Token;
                    if (!string.IsNullOrEmpty(AbsherToken.transactionId))
                    {
                        _userIdentity.transactionId = AbsherToken.transactionId;
                        _userIdentity.AbsherToken = AbsherToken.AbsherToken;
                    }

                    _userIdentity.IsValid = true;
                    _userIdentity.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (db.UserIdentity.Any(x => x.RegId == RegId))
                {
                    DataAccess.UserIdentity _userIdentityDetails = db.UserIdentity.FirstOrDefault(x => x.RegId == RegId);
                    IdentityImages image = _userIdentityDetails.IdentityImages.FirstOrDefault(x => x.UserIdentityID == _userIdentityDetails.ID && x.Type == (int)IdentityImageType.UserSignature);
                    if (image != null)
                    {
                        _userIdentity.IsValid = true;
                        _userIdentity.AbsherToken = null;
                        _userIdentity.Response = (new ValidationMsg())[ResponseCode.Success].Result;



                    }
                    else
                    {
                        _userIdentity.IsValid = false;
                        _userIdentity.AbsherToken = null;
                        _userIdentity.Response = (new ValidationMsg())[ResponseCode.NoUserSignatureData].Result;
                    }



                }
                else
                {
                    _userIdentity.IsValid = false;
                    _userIdentity.AbsherToken = null;
                    _userIdentity.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                }



            }



            return _userIdentity;
        }





    }


}
