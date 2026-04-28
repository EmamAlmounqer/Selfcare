using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using LP.WSC.Micro.SaveSelectedPlans.API.V6.StoreFrontService;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.SaveSelectedPlans.API.V6
{

    public class SaveSelectedPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string PLAN_TYPES = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string IsProductB = System.Configuration.ConfigurationManager.AppSettings["IsProductB"];
        private int NumberPlansCanBeSelectedFromUser = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberPlansCanBeSelectedFromUser"]);
        private int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private Boolean IsVanityWithPromo = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsVanityWithPromo"]);
        private Boolean ReplaceSubscriptionTypeIDsWith50 = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["ReplaceSubscriptionTypeIDsWith50"]);
        private int FiveGCategory = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["FiveGCategory"]);
        private string searchPattern = System.Configuration.ConfigurationManager.AppSettings["searchPattern"];
        private List<int> lstVanityIds = System.Configuration.ConfigurationManager.AppSettings["lstVanityIds"].ToIntegerList();
        private int pageSize = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["pageSize"]);
        private int pageIndex = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["pageIndex"]);
        private List<string> productcategoryfor5G = System.Configuration.ConfigurationManager.AppSettings["productcategoryfor5G"].ToStringList();
        private decimal vatMultipler = decimal.Parse(ConfigurationManager.AppSettings["VATPercent"]);
        private static readonly string systemName = string.IsNullOrEmpty(ConfigurationManager.AppSettings.Get("System.Name")) ? "SelfCare" : ConfigurationManager.AppSettings.Get("System.Name");




        /// Save User Selected Plans
        /// </summary>
        /// <param name="RegID"></param>
        /// <param name="selectedSubscriptionTypeIDs"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public SaveSelectedPlanResponse SaveUserSelectedPlans(int RegID, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode, bool Is5G, out int responseCode)
        {
            bool DiscountFlag = false;
            SaveSelectedPlanResponse saveSelectedPlanResponse = new SaveSelectedPlanResponse();
            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool vanityCheckResult = false;
            bool promoWithSocialCheckResult = false;

            if (RegID != 0)
            {
                if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
                {
                    responseCode = 1;
                    return saveSelectedPlanResponse;
                }

                if (NumberPlansCanBeSelectedFromUser != 0 && (selectedSubscriptionTypeIDs.Split(',').Count() != NumberPlansCanBeSelectedFromUser))
                {
                    if (!(Is5G && selectedSubscriptionTypeIDs.Split(',').Count() < NumberPlansCanBeSelectedFromUser))
                    {
                        responseCode = 5;
                        LP.WSC.Core.Logs.Logs.Error(null, string.Format("Invalid Number Of selectedSubscriptionTypeIDs regId={0},Plans={1},deviceId={2}", RegID.ToString(), selectedSubscriptionTypeIDs, deviceId));
                        return saveSelectedPlanResponse;
                    }
                }

                if (ReplaceSubscriptionTypeIDsWith50)
                {
                    if (selectedSubscriptionTypeIDs != null)
                    {
                        if (selectedSubscriptionTypeIDs == "0,10" || selectedSubscriptionTypeIDs == "10,0")
                        {
                            selectedSubscriptionTypeIDs = "50,10";
                        }
                    }
                }

                using (WSCEntities db = new WSCEntities())
                {
                    int bookedNumberId;
                    var bookednumber = db.Booked_Numbers
                        .FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == 1 ||
                        x.ReservationStatus == 3 ||
                        x.ReservationStatus == (int)ReservationType.commitToChangeNumber ||
                        x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.BookingStatus != 1);

                    bookedNumberId = bookednumber == null ? 0 : bookednumber.ID;

                    //---------------------------5G changes------------------------------ 
                    Booked_Numbers booked_number = null;
                    if (bookedNumberId != 0)
                        booked_number = db.Booked_Numbers.FirstOrDefault(x => x.ID == bookedNumberId && x.RegId == RegID);

                    if (Is5G)
                    {
                        if (bookedNumberId != 0)
                        {
                            NumberResponse numberDetails = NobillCommunicator.NumberBookingAPIs.GetNumberDetails(booked_number.BookedNumber);
                            if (numberDetails.Number.Category != FiveGCategory)
                            {
                                NobillCommunicator.NumberManagementCalls.Response Available5GNumbers;
                                Available5GNumbers = NobillCommunicator.NumberBookingAPIs.SearchNumbersWithVanity(searchPattern, lstVanityIds.ToArray(), pageSize, pageIndex);
                                if (Available5GNumbers.Code == 0 && Available5GNumbers.Numbers.Count() >= 1)
                                {
                                    responseCode = NobillCommunicator.NumberBookingAPIs.UnReserveNumber(booked_number.BookedNumber);
                                    if (responseCode == 0)
                                    {
                                        booked_number.ReservationStatus = (int)ReservationType.cancel;
                                        booked_number.CancelReservationTime = DateTime.Now;
                                        db.SaveChanges();

                                        //----------------Reserve 5G Numbers -----------------------------------------//
                                        string ChannelID = "Android";
                                        if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                                        {
                                            ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                                        }
                                        string DeviceID = string.Empty;
                                        if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                                        {
                                            DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                                        }
                                        IRestResponse response = null;
                                        RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseReservationURL"]);
                                        RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ReservationApiURL"], RestSharp.Method.POST);
                                        request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                        request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));

                                        request.AddHeader("Channelid", ChannelID);
                                        request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                        request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                        request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                        request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

                                        request.AddParameter("MSISDN", Available5GNumbers.Numbers.FirstOrDefault().Value, ParameterType.QueryString);
                                        request.AddParameter("lang", "en", ParameterType.QueryString);

                                        response = client.Execute(request);
                                        ReservationResponse reserveResult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                        //----------------Reserve 5G Numbers -----------------------------------------//

                                        booked_number = db.Booked_Numbers
                                            .FirstOrDefault(x => x.RegId == RegID &&
                                            (x.ReservationStatus == 1 ||
                                                x.ReservationStatus == 3 ||
                                                x.ReservationStatus == (int)ReservationType.commitToChangeNumber ||
                                                x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.BookingStatus != 1);

                                        if (booked_number != null)
                                            bookedNumberId = booked_number.ID;
                                    }
                                    else
                                    {
                                        responseCode = 11;
                                        return saveSelectedPlanResponse;
                                    }
                                }
                                else
                                {
                                    responseCode = 11;
                                    return saveSelectedPlanResponse;
                                }
                            }
                        }
                        else
                        {
                            NobillCommunicator.NumberManagementCalls.Response Available5GNumbers;
                            Available5GNumbers = NobillCommunicator.NumberBookingAPIs.SearchNumbersWithVanity(searchPattern, lstVanityIds.ToArray(), pageSize, pageIndex);
                            if (Available5GNumbers.Code == 0 && Available5GNumbers.Numbers.Count() >= 1)
                            {
                                //----------------Reserve 5G Numbers -----------------------------------------//
                                string ChannelID = "Android";
                                if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                                {
                                    ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                                }

                                string DeviceID = string.Empty;
                                if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                                {
                                    DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                                }

                                IRestResponse response = null;
                                RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseReservationURL"]);
                                RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ReservationApiURL"], RestSharp.Method.POST);

                                request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                                request.AddHeader("Channelid", ChannelID);
                                request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                                request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                                request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                                request.AddHeader("Userip", HttpClientContext.Get("UserIP"));

                                request.AddParameter("MSISDN", Available5GNumbers.Numbers.FirstOrDefault().Value, ParameterType.QueryString);
                                request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                                request.AddParameter("lang", "en", ParameterType.QueryString);


                                response = client.Execute(request);
                                ReservationResponse reserveResult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                booked_number = db.Booked_Numbers
                                    .FirstOrDefault(x => x.RegId == RegID &&
                                    (x.ReservationStatus == 1 ||
                                    x.ReservationStatus == 3 ||
                                    x.ReservationStatus == (int)ReservationType.commitToChangeNumber ||
                                    x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.BookingStatus != 1);

                                if (booked_number != null)
                                    bookedNumberId = booked_number.ID;

                                //----------------Reserve 5G Numbers -----------------------------------------//
                            }
                            else
                            {
                                responseCode = 11;
                                return saveSelectedPlanResponse;
                            }
                        }
                    }

                    if (!Is5G && bookedNumberId != 0)
                    {
                        NumberResponse numberDetails = NobillCommunicator.NumberBookingAPIs.GetNumberDetails(booked_number.BookedNumber);
                        if (numberDetails != null &&
                                numberDetails.Number != null &&
                                numberDetails.Number.Category == FiveGCategory &&
                                productcategoryfor5G.Contains(booked_number.ProductCode))
                        {
                            responseCode = NobillCommunicator.NumberBookingAPIs.UnReserveNumber(booked_number.BookedNumber);

                            if (responseCode == 0)
                            {
                                booked_number.ReservationStatus = (int)ReservationType.cancel;
                                booked_number.CancelReservationTime = DateTime.Now;
                                db.SaveChanges();
                            }
                        }
                    }
                    //--------------------------------------------------------------------
                    using (POPlanServices client = new POPlanServices())
                    {
                        ResultCode oResultCode = new ResultCode();
                        var serviceIds = selectedSubscriptionTypeIDs.ToIntegerList();
                        var AvailablePlans = client.GetPackagePrice(
                            new SubscribeRequest
                            {
                                ServiceIds = serviceIds,
                                CustomerInfo = new SRECustomerInfo
                                {
                                    ProductCode = Convert.ToInt32(productCode)
                                },
                                Promotion = null
                            },
                            true,
                            out oResultCode);

                        if (oResultCode != null && oResultCode.ErrorCode != "000")
                        {
                            responseCode = 10;
                            return saveSelectedPlanResponse;
                        }
                    }
                    string StrRegID = RegID.ToString();
                    if (RegID != 0)
                    {
                        var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == StrRegID);
                        if (saveBundle != null)
                        {
                            db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.RegId == StrRegID).ToList());
                        }
                    }
                    else
                    {
                        var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == "0");
                        if (saveBundle != null)
                        {
                            db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.DeviceId == deviceId).ToList());
                        }
                    }
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                    if (free_balance_flag == "True")
                    {
                        DiscountFlag = true;
                    }
                    if (RegID != 0)
                    {
                        UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == RegID);

                        if (userOldPlan != null)
                        {
                            if (userOldPlan.ServicePaymentId == null)
                            {
                                userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                                userOldPlan.IsDiscounted = DiscountFlag;
                                userOldPlan.CreationDate = DateTime.Now;

                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    userOldPlan.DeviceId = deviceId;
                                }

                                userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);
                                userOldPlan.PromotionIDs = PromotionCodes;
                                userOldPlan.ProductCode = productCode;
                            }
                            else
                            {
                                responseCode = 6;
                                return saveSelectedPlanResponse;
                            }
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(deviceId))
                            {
                                UserSelectedPlan userOldPlanBydeviceId =
                                    db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == 0);
                                if (userOldPlanBydeviceId != null)
                                {
                                    userOldPlanBydeviceId.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                                    userOldPlanBydeviceId.IsDiscounted = DiscountFlag;
                                    userOldPlanBydeviceId.CreationDate = DateTime.Now;
                                    userOldPlanBydeviceId.RegId = RegID;
                                    userOldPlanBydeviceId.IsProductB = Convert.ToBoolean(IsProductB);
                                    userOldPlan.PromotionIDs = PromotionCodes;
                                    userOldPlan.ProductCode = productCode;
                                }
                                else
                                {
                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = DiscountFlag,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        RegId = RegID,
                                        IsProductB = Convert.ToBoolean(IsProductB),
                                        BookedNumberId = bookedNumberId,

                                    };
                                    if (!string.IsNullOrEmpty(deviceId))
                                    {
                                        UserSelectedPlanobj.DeviceId = deviceId;
                                    }
                                    UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                                    UserSelectedPlanobj.ProductCode = productCode;
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                }

                            }
                            else
                            {
                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                {
                                    CreationDate = DateTime.Now,
                                    IsDiscounted = DiscountFlag,
                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                    RegId = RegID,
                                    IsProductB = Convert.ToBoolean(IsProductB),
                                    BookedNumberId = bookednumber.ID,
                                };
                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    UserSelectedPlanobj.DeviceId = deviceId;
                                }
                                UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                                UserSelectedPlanobj.ProductCode = productCode;
                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                            }
                        }
                        db.SaveChanges();
                        responseCode = 0;
                    }
                    else if (!string.IsNullOrEmpty(deviceId))
                    {
                        UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == -1);
                        if (userOldPlan != null)
                        {
                            userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                            userOldPlan.IsDiscounted = DiscountFlag;
                            userOldPlan.CreationDate = DateTime.Now;
                            userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);
                            userOldPlan.PromotionIDs = PromotionCodes;
                            userOldPlan.ProductCode = productCode;
                        }
                        else
                        {
                            UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                            {
                                CreationDate = DateTime.Now,
                                IsDiscounted = DiscountFlag,
                                SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                RegId = -1,
                                DeviceId = deviceId,
                                IsProductB = Convert.ToBoolean(IsProductB),
                                BookedNumberId = bookednumber.ID,
                                ProductCode = productCode
                            };
                            UserSelectedPlanobj.PromotionIDs = PromotionCodes;
                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                        }
                        db.SaveChanges();
                        responseCode = 0;
                    }
                    else
                    {
                        responseCode = 3;
                        return saveSelectedPlanResponse;
                    }

                    if (bookedNumberId != 0)
                    {
                        if (booked_number != null)
                        {
                            booked_number.ProductCode = productCode;
                            db.SaveChanges();
                        }
                    }

                    var registration = db.Registration.FirstOrDefault(x => x.ID == RegID);
                    if (registration != null)
                    {
                        registration.ProductCode = productCode;
                        db.SaveChanges();
                    }

                    if (!string.IsNullOrEmpty(deviceId))
                        HttpClientContext.Add("uniqueDeviceId", deviceId);
                    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                        param.Add(new @params { key = "email", value = ClientContext.Instance["Email"] });

                    return saveSelectedPlanResponse;
                }
            }
            else
            {
                responseCode = 9;
                return saveSelectedPlanResponse;
            }
        }
        private GetPopularPlansResponse GetPopularPlansConfig()
        {
            GetPopularPlansResponse configResponse = new GetPopularPlansResponse();
            string channel = HttpClientContext.Get("ChannelID");
            // calling StoreFront to get tree
            using (var client = new StoreFrontServicesClient())
            {
                using (new OperationContextScope(client.InnerChannel))
                {
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("System", "http://tempuri.org", systemName));
                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Channel", "http://tempuri.org", channel));
                    configResponse = client.GetPopularPlansList((int)Screens.Plans);
                }
            }
            return configResponse;
        }
        /// <summary>
        /// Get Saved Plans
        /// </summary>
        /// <param name="RegID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<SavedPlan> GetSavedPlans(int RegID, bool isIncludePromotion, out int responseCode)
        {
            List<int> planID;
            var userSelectedPlan = new UserSelectedPlan();
            string SRegID = RegID.ToString();
            var UserSelectedBundle = new UserSelectedBundle();
            //isPlansPaid = false;
            SubscriptionType SubscriptionTypeobj = new SubscriptionType();
            SavedPlan savedPlan = new SavedPlan();
            savedPlan.Promotion = null;
            PlanPrice planprice = null;
            List<SavedPlan> SavedPlans = new List<SavedPlan>();
            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id")/*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            string planCode = "";
            int bundleId = 0;

            if (RegID == 0 && string.IsNullOrWhiteSpace(deviceId))
            {
                responseCode = 3;
                return new List<SavedPlan>();
            }

            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == RegID);

                if (registration != null && !string.IsNullOrEmpty(registration.ProductCode))
                    savedPlan.ProductCode = registration.ProductCode;

                GetPopularPlansResponse configResponse = GetPopularPlansConfig();

                bool isCustomerHasActiveNumber =
                    db.Booked_Numbers
                        .Where(x => x.RegId == RegID &&
                            x.ReservationStatus == 3 &&
                            x.BookingStatus == 1)
                        .FirstOrDefault() != null ? true : false;

                userSelectedPlan = db.UserSelectedPlan
                    .OrderByDescending(x => x.ID)
                    .FirstOrDefault(x => x.RegId == RegID);

                UserSelectedBundle = db.UserSelectedBundle
                    .OrderByDescending(x => x.ID)
                    .FirstOrDefault(x => x.RegId == SRegID);
                //isPlansPaid = db.ServicePayment.Any(x => x.ID == userSelectedPlan.ServicePaymentId && x.PaymentStatus ==  (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed && x.IsConfirmed == true);
                //bool isCustomerHasActiveNumber = db.Booked_Numbers.Where(x => x.RegId == RegID && x.ReservationStatus == 3 && x.BookingStatus == 1).FirstOrDefault() != null ? true : false;

                if (userSelectedPlan != null &&
                        userSelectedPlan.ProductCode != null &&
                        savedPlan.ProductCode != userSelectedPlan.ProductCode &&
                        !isCustomerHasActiveNumber)
                {
                    savedPlan.ProductCode = userSelectedPlan.ProductCode;
                    registration.ProductCode = userSelectedPlan.ProductCode;
                    db.SaveChanges();
                }
                var bookednumber =
                    db.Booked_Numbers
                    .FirstOrDefault(x => x.RegId == RegID &&
                        (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));

                //if (bookednumber != null && bookednumber.PromotionID != null)
                //    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
                if (userSelectedPlan != null /*&& userSelectedPlan.IsPlanPaid==false*/)
                {
                    List<int> categoryServiceIds = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();
                    bool hasPredefinedMultiService = false;
                    List<Service> categoryServices = null;

                    savedPlan.Plans = GetAvailable(userSelectedPlan.SubscriptionTypeIDs, out planID, savedPlan.ProductCode);
                    string IsSelected = "true";
                    using (POPlanServices client = new POPlanServices())
                    {
                        var productCode = client.GetProductCode(RegID);
                        ResultCode categorySvcResult;
                        // Match GetAvailablePlans: ServiceIds only — including ProductCode can return no services from SRE for PackageType resolution
                        categoryServices = client.GetServices(new ServiceRequest { ServiceIds = categoryServiceIds }, out categorySvcResult);
                        DataContract.SaveSelectedPlansV3.Promotion promotion = new DataContract.SaveSelectedPlansV3.Promotion();
                        ResultCode priceResultCode;
                        //planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, isIncludePromotion, out priceResultCode);
                        List<OffersDetail> offersDetailsList = db.OffersDetail.ToList();
                        List<PromoCode> promoCodes = db.PromoCode.ToList();
                        List<CustomersOffers> appliedOffers = null;

                        if (bookednumber != null)
                            appliedOffers = db.CustomersOffers.Where(x => x.RegId == RegID && x.BookedNumberId == bookednumber.ID).ToList();

                        if (appliedOffers != null && appliedOffers.Count > 0)
                        {
                            Dictionary<string, string> _promotionDetails = new Dictionary<string, string>();
                            ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == RegID && x.IsValid == true);
                            List<PromotionRequest> Promotions = new List<PromotionRequest>();

                            foreach (var promo in appliedOffers)
                            {
                                OffersDetail offerDetails = offersDetailsList.FirstOrDefault(x => x.PromotionId == promo.PromotionId);

                                PromoCode promoDetails = promoCodes.FirstOrDefault(x => x.PromoID == promo.PromotionId && x.PluginCode == promo.PluginCode && x.ExpiryDate > DateTime.Now);
                                var poPromo = new PromotionRequest();
                                if (offerDetails != null)
                                {

                                    poPromo.PluginCode = offerDetails.PluginCode;
                                    poPromo.PromotionId = offerDetails.PromotionId;
                                }
                                else if (promoDetails != null)
                                {

                                    poPromo.PluginCode = promoDetails.PluginCode;
                                    poPromo.PromotionId = promoDetails.PromoID;
                                }

                                if (simDetails != null && simDetails.IsESIM == true)
                                {
                                    _promotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                }
                                else
                                {
                                    _promotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };
                                }
                                poPromo.PromotionDetails = _promotionDetails;
                                Promotions.Add(poPromo);
                            }

                            planprice = client.GetPackagePrice(
                                new SubscribeRequest
                                {
                                    ServiceIds = planID,
                                    CustomerInfo = new SRECustomerInfo
                                    {
                                        ProductCode = productCode,
                                        MSISDN = bookednumber?.BookedNumber
                                    },
                                    Promotions = Promotions
                                }, isIncludePromotion, out priceResultCode);
                        }
                        else
                        {
                            SubscribeRequest req = new SubscribeRequest();
                            req.ServiceIds = planID;
                            req.CustomerInfo = new SRECustomerInfo
                            {
                                ProductCode = productCode,
                                MSISDN = bookednumber?.BookedNumber
                            };
                            if (userSelectedPlan.PromotionId != null)
                                req.Promotion = new PromotionRequest()
                                {
                                    PromotionId = (int)userSelectedPlan.PromotionId
                                };
                            planprice = client.GetPackagePrice(req, isIncludePromotion, out priceResultCode);
                        }
                        // var lstPromotionDTOs = planprice.Promotions.FirstOrDefault(p => p.PromotionDTO != null);

                        if (priceResultCode.ErrorCode == "000")
                        {
                            try
                            {
                                List<int> ServiceIds = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();
                                ResultCode resultCode;
                                var PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest
                                {
                                    ProductCode = productCode,
                                    MSISDN = null,
                                    ServiceIds = ServiceIds
                                }, out resultCode);
                                if (PredefinedPlanService != null && PredefinedPlanService.Count > 0)
                                {
                                    var firstPlan = PredefinedPlanService[0];
                                    if (firstPlan.ServiceList != null && firstPlan.ServiceList.Count > 1)
                                        hasPredefinedMultiService = true;
                                    planCode = PredefinedPlanService.Select(x => x.PredefinedPlanNameEn).FirstOrDefault();
                                    bundleId = PredefinedPlanService.Select(x => x.Id).FirstOrDefault();

                                }
                            }
                            catch
                            {

                            }
                            ;
                            if (userSelectedPlan.PromotionId != null
                                    && userSelectedPlan.PromotionId != 0
                                    && bookednumber != null
                                    && bookednumber.VanityLevelId != 0)
                            {
                                savedPlan.DiscountedPrice = 0;
                                savedPlan.DiscountPercentage = 0;
                                savedPlan.DiscountValue = 0;
                                savedPlan.OriginalPrice = 0;
                                savedPlan.OriginalPriceVATExc = 0;
                                savedPlan.VATPercentage = 0;
                                savedPlan.DiscountedPriceVATExc = 0;
                                savedPlan.PriceDetails = null;
                                savedPlan.PlanCode = planCode;
                            }
                            else
                            {
                                savedPlan.DiscountedPrice = (float)planprice.NetCost;
                                savedPlan.DiscountPercentage = (float)planprice.DiscountPercent;
                                savedPlan.DiscountValue = (float)planprice.DiscountAmount;
                                savedPlan.PromotionDiscountValue = planprice.TotalPromotionDiscountAmount;
                                savedPlan.OriginalPrice = (float)planprice.TotalCost - (float)planprice.DiscountAmount;
                                savedPlan.OriginalPriceVATExc = Math.Round(planprice.TotalCostVATExc - planprice.DiscountAmount, 3);
                                savedPlan.OriginalVAT = Math.Round(planprice.TotalCostVATExc * vatMultipler, 3);
                                savedPlan.OriginalPriceVATInc = Math.Round(savedPlan.OriginalPriceVATExc + (vatMultipler * savedPlan.OriginalPriceVATExc), 3);
                                savedPlan.VATPercentage = planprice.VATPercentage;
                                savedPlan.DiscountedPriceVATExc = planprice.NetCostVATExc;
                                savedPlan.DiscountedVAT = Math.Round(planprice.NetCostVATExc * vatMultipler, 3);
                                savedPlan.DiscountedPriceVATInc = Math.Round(savedPlan.DiscountedPriceVATExc + savedPlan.DiscountedVAT, 3);
                                savedPlan.PriceDetails = planprice.PriceDetails == null ? null : planprice.PriceDetails.Select(x => new DataContract.SaveSelectedPlansV3.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                savedPlan.PlanCode = planCode;
                            }
                            if (planprice != null)
                                savedPlan.FeatureAttributes = LP.WSC.Core.General.TransformFeatures.ParseFeatureAttribute(planprice.FeatureAttributes);

                            var matchedPlan = configResponse.PopularPlanList.FirstOrDefault(configured =>
                      Convert.ToInt16(savedPlan.ProductCode) == int.Parse(configured.ProductCode) &&
                      savedPlan.PlanCode == configured.PlanCode
                  );

                            savedPlan.PackTag = matchedPlan?.PackTag;
                            savedPlan.SmartTags = LP.WSC.Core.General.TransformToGenericItems.ToGenericItems(matchedPlan?.SmartTags);
                            savedPlan.PlanPromotions = new List<Promotions>();
                            if (planprice.Promotions != null && planprice.Promotions.Count > 0)
                            {
                                savedPlan.PlanPromotions = new List<Promotions>();
                                List<DataContract.SaveSelectedPlansV3.SocialChannels> socialChannels = null;
                                planprice.Promotions.ForEach(p =>
                                {
                                    if (p.PromotionDTO != null)
                                    {
                                        if (p.PromotionDTO.Value != null)
                                        {
                                            try
                                            {
                                                PromotionDtoValue dto = JsonConvert.DeserializeObject<PromotionDtoValue>(p.PromotionDTO.Value);
                                                if (dto.Type.Equals(eServiceType.DATA_SOCIAL.ToString()))
                                                {
                                                    if (savedPlan.PlanCode.ToLower().StartsWith("baqah"))
                                                        socialChannels = GetSocialChannelsForBaqah();
                                                    else
                                                    {
                                                        var request = new ServiceRequest { ServiceIds = new List<int> { dto.ID } };
                                                        var services = client.GetServices(request, out var code);

                                                        bool isSuccessful = code.ErrorCode == "000";
                                                        var data = services.FirstOrDefault();

                                                        if (isSuccessful && data?.SocialChannels?.Any() == true)
                                                        {
                                                            socialChannels = new List<DataContract.SaveSelectedPlansV3.SocialChannels>();
                                                            foreach (var channel in data.SocialChannels)
                                                            {
                                                                socialChannels.Add(new DataContract.SaveSelectedPlansV3.SocialChannels()
                                                                {
                                                                    Code = channel.Code,
                                                                    IsLimited = channel.IsLimited,
                                                                });
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Core.Logs.Logs.Error(ex, ex.Message);
                                            }

                                        }
                                        if (userSelectedPlan.PromotionIDs != null)
                                        {
                                            List<string> promolist = (userSelectedPlan.PromotionIDs.ToStringList());
                                            List<string> PluginCodes = new List<string>();

                                            foreach (string promo in promolist)
                                            {
                                                string[] strList = promo.Split('_');

                                                List<string> PromoDetailsList = new List<string>();
                                                for (int i = 0; i < strList.Length; i++)
                                                {
                                                    PromoDetailsList.Add(strList[i].Trim());
                                                }
                                                PluginCodes.Add(PromoDetailsList[1]);
                                            }

                                            if (p.FreePlan != null && p.FreePlan.IsOptional && (PluginCodes.Contains(p.PluginCode) || string.IsNullOrEmpty(PluginCodes.FirstOrDefault()) || p.PluginCode == null))
                                            {
                                                //if(!userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                                //{
                                                //    IsSelected = "false";
                                                //}
                                                //else
                                                //{
                                                //    IsSelected = "true";
                                                //}
                                                if (userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                                {
                                                    savedPlan.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                                }
                                            }
                                            else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                            {
                                                string value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode;
                                                if (socialChannels != null)
                                                {
                                                    string socialChannelsJson = "\"SocialChannels\":" + JsonConvert.SerializeObject(socialChannels);

                                                    // Insert before the final closing brace of the JSON object
                                                    int insertPos = value.LastIndexOf('}');
                                                    if (insertPos > 0)
                                                    {
                                                        value = value.Insert(insertPos, "," + socialChannelsJson);
                                                    }

                                                    // We can reset socialChannels for the next promotion
                                                    socialChannels = null;
                                                }
                                                savedPlan.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = value });
                                            }
                                        }
                                        else if (appliedOffers != null && appliedOffers.Count == 1)
                                        {
                                            var promotionId = appliedOffers.FirstOrDefault().PromotionId;
                                            var PromoDetails = db.OffersDetail.FirstOrDefault(x => x.PromotionId == promotionId);
                                            if (PromoDetails != null && (p.FreePlan != null && p.FreePlan.IsOptional && (string.IsNullOrEmpty(PromoDetails.PluginCode) || PromoDetails.PluginCode.Contains(p.PluginCode) || p.PluginCode == null) && PromoDetails.PromotionId == p.PromotionId))
                                            {
                                                //if(!userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                                //{
                                                //    IsSelected = "false";
                                                //}
                                                //else
                                                //{
                                                //    IsSelected = "true";
                                                //}
                                                //if (userSelectedPlan.PromotionIDs.Contains(p.PromotionId + "_" + p.PluginCode))
                                                //{
                                                savedPlan.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                                //}
                                                if (userSelectedPlan.PromotionIDs == null)
                                                    userSelectedPlan.PromotionIDs = PromoDetails.PromotionId + "_" + PromoDetails.PluginCode;
                                                db.SaveChanges();
                                            }
                                            else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                            {
                                                string value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode;
                                                if (socialChannels != null)
                                                {
                                                    string socialChannelsJson = "\"SocialChannels\":" + JsonConvert.SerializeObject(socialChannels);

                                                    // Insert before the final closing brace of the JSON object
                                                    int insertPos = value.LastIndexOf('}');
                                                    if (insertPos > 0)
                                                    {
                                                        value = value.Insert(insertPos, "," + socialChannelsJson);
                                                    }

                                                    // We can reset socialChannels for the next promotion
                                                    socialChannels = null;
                                                }
                                                savedPlan.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = value });
                                            }
                                        }
                                        else
                                        {
                                            IsSelected = "false";
                                            if (p.FreePlan != null && !p.FreePlan.IsOptional /*&& isIncludePromotion == false*/)
                                            {
                                                string value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode;
                                                if (socialChannels != null)
                                                {
                                                    string socialChannelsJson = "\"SocialChannels\":" + JsonConvert.SerializeObject(socialChannels);

                                                    // Insert before the final closing brace of the JSON object
                                                    int insertPos = value.LastIndexOf('}');
                                                    if (insertPos > 0)
                                                    {
                                                        value = value.Insert(insertPos, "," + socialChannelsJson);
                                                    }

                                                    // We can reset socialChannels for the next promotion
                                                    socialChannels = null;
                                                }
                                                savedPlan.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = value });
                                            }
                                            //else
                                            //{
                                            //    IsSelected = false.ToString();
                                            //    if (p.FreePlan != null)
                                            //        result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",") + "IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                            //}
                                        }

                                    }
                                });
                            }

                            var PromoForLater = db.PromoForLater
                                .OrderByDescending(z => z.ID)
                                .FirstOrDefault(z => z.RegID == RegID);

                            if (PromoForLater != null)
                            {
                                List<int> serviceId = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();
                                var promoCode = db.PromoCode.FirstOrDefault(z => z.ID == PromoForLater.PromoCodeID);
                                ResultCode responseResult;

                                PromotionBenefit benefit =
                                    client.EvalutePromotion(productCode, promoCode.PromoID, promoCode.PluginCode, null, serviceId, out responseResult);
                                if (responseResult.ErrorCode == "000" && benefit.PromotionDTO != null)
                                {
                                    savedPlan.PlanPromotions.Add(
                                        new Promotions()
                                        {
                                            IsPromoCode = true,
                                            Type = benefit.PromotionDTO.Type,
                                            Value = benefit.PromotionDTO.Value.Replace("_", "-")
                                        }
                                    );
                                }
                            }
                        }
                    }
                    savedPlan.ID = "0";
                    savedPlan.IsBundle = false;
                    savedPlan.BundleId = bundleId;
                    savedPlan.PackageType = PackageTypeResolver.Resolve(
                        savedPlan.IsBundle,
                        hasPredefinedMultiService,
                        categoryServices,
                        savedPlan.Plans?.Select(p => p.Type));

                    List<Promotions> contentServices = GetContentServicesForProduct(int.Parse(savedPlan.ProductCode), savedPlan.Plans.Select(p => p.ID).ToList());
                    if (contentServices != null && contentServices.Count > 0)
                    {
                        if (savedPlan.PlanPromotions == null)
                            savedPlan.PlanPromotions = new List<Promotions>();

                        savedPlan.PlanPromotions.AddRange(contentServices);
                    }
                    SavedPlans.Add(savedPlan);
                    responseCode = 0;
                    return SavedPlans;
                }
                else if (UserSelectedBundle != null)
                {
                    var savebundle = GetPreDefinedBundles(null, UserSelectedBundle.IsDiscounted);
                    var selectedBundle = savebundle.FirstOrDefault(x => x.ID == int.Parse(UserSelectedBundle.BundleID));
                    savedPlan.Plans = new List<SubscriptionType>();
                    string response = string.Empty;

                    foreach (var item in selectedBundle.Plan)
                    {
                        var AvailablePlans = GetAvailablePlans(PLAN_TYPES, out response, savedPlan.ProductCode).AvailablePlans.First(p => p.Name == item.Name);
                        SubscriptionTypeobj = new SubscriptionType();
                        SubscriptionTypeobj.Name = item.Name;
                        SubscriptionTypeobj.Type = item.Type;
                        SubscriptionTypeobj.Value = item.Value;
                        SubscriptionTypeobj.Unit = item.Unit;
                        SubscriptionTypeobj.Validity = "N/A";
                        SubscriptionTypeobj.Price = AvailablePlans.Price;
                        SubscriptionTypeobj.ID = AvailablePlans.ID;





                        savedPlan.Plans.Add(SubscriptionTypeobj);
                    }
                    savedPlan.OriginalPrice = float.Parse(selectedBundle.OriginalPrice.ToString());
                    savedPlan.DiscountValue = float.Parse(selectedBundle.DiscountValue.ToString());
                    savedPlan.DiscountPercentage = float.Parse(selectedBundle.DiscountPercentage.ToString());
                    savedPlan.DiscountedPrice = float.Parse(selectedBundle.DiscountedPrice.ToString());
                    savedPlan.ID = selectedBundle.ID.ToString();
                    savedPlan.IsBundle = true;
                    savedPlan.PackageType = PackageTypeResolver.Mix;
                    //if (bookednumber != null && bookednumber.PromotionID != null)
                    //    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
                    SavedPlans.Add(savedPlan);
                    responseCode = 0;
                    return SavedPlans;
                }

                else
                {
                    savedPlan.PlanPromotions = new List<Promotions>();
                    POPlanServices Client = new POPlanServices();

                    var PromoForLater = db.PromoForLater
                        .OrderByDescending(z => z.ID)
                        .FirstOrDefault(z => z.RegID == RegID);

                    if (PromoForLater != null)
                    {
                        var promoCode = db.PromoCode.FirstOrDefault(z => z.ID == PromoForLater.PromoCodeID);
                        ResultCode responseResult;
                        PromotionBenefit benefit = Client.EvalutePromotion(Client.GetProductCode(RegID), promoCode.PromoID, promoCode.PluginCode, null, null, out responseResult);
                        if (responseResult.ErrorCode == "000" && benefit.PromotionDTO != null)
                            savedPlan.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-") });
                    }

                    //Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = registration.CustomerID, description = CRMFlowStatusSavePlan(RegID), customerjourneystatus = "Selected Plan", customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
                    responseCode = 0;
                    savedPlan.PackageType = string.Empty;
                    SavedPlans.Add(savedPlan);
                    return SavedPlans;
                }
            }
        }

        #region-----------------AvailablePlans----------------------
        /// <summary>
        /// Get Available
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="planIds"></param>
        /// <returns></returns>
        public List<SubscriptionType> GetAvailable(string serviceIds, out List<int> planIds, string productCode = "1")
        {
            string responseCode = null;
            List<int> serviceIdsList = serviceIds.ToIntegerList();
            serviceIdsList = serviceIdsList.Distinct().ToList();
            planIds = new List<int>();
            List<SubscriptionType> plans = new List<SubscriptionType>();
            using (WSCEntities db = new WSCEntities())
            {
                var availablePlans = GetAvailablePlans(serviceIds, out responseCode, productCode);
                foreach (int planTypeID in serviceIdsList)
                {
                    foreach (var item in availablePlans.AvailablePlans)
                    {
                        if (item.ID == planTypeID)
                        {
                            planIds.Add(item.ID);
                            plans.Add(new SubscriptionType
                            {
                                Name = item.Name,
                                Type = item.Type,
                                Unit = item.Unit,
                                ID = item.ID,
                                Price = item.Price,
                                Validity = item.Validity,
                                Value = item.Value,
                                ChargingType = item.ChargingType,
                                IsChangeBase = false,
                                SubscriptionID = 0,
                                PlanValidity = item.PlanValidity,
                                Countries = item.Countries,
                                SocialChannels = ConvertSocialChannels(item.SocialChannels)

                            });
                        }
                    }
                }
            }

            return plans;
        }

        /// <summary>
        /// GetAvailablePlans
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public AvailablePlansResponse GetAvailablePlans(string serviceIds, out string responseCode, string productCode = "1")
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<Core.ExternalProductAPIs.Country> countriesWithOperators = new List<Core.ExternalProductAPIs.Country>();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            int productCodeInt = 0;
            _ = int.TryParse(productCode, out productCodeInt) ? productCodeInt : 1;

            List<Service> availableServices = null;

            if (string.IsNullOrEmpty(serviceIds)
                || serviceIds.StartsWith(",")
                || !(Regex.Match(serviceIds.Trim(), @"([0-9],[0-9])$").Success
                || Regex.Match(serviceIds.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return result;
            }

            List<int> serviceIdsList = serviceIds.ToIntegerList();
            serviceIdsList = serviceIdsList.Distinct().ToList();

            using (WSCEntities db = new WSCEntities())
            {
                List<int> serviceTypeIds = PLAN_TYPES.ToIntegerList();
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();

                using (POPlanServices client = new POPlanServices())
                {
                    countriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_IN_ROM, productCodeInt, out resultCode);
                    availableServices = client.GetServices(new ServiceRequest { ServiceIds = serviceIdsList }, out resultCode);
                    responseCode = resultCode.ErrorCode;

                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    foreach (Service service in availableServices)
                    {
                        double orignalSize = 0;
                        string orignalUnit = string.Empty;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                        {
                            orignalSize = GetSizeType(service.InitialValue).Size;
                            orignalUnit = GetSizeType(service.InitialValue).Type;
                        }
                        PurchasablePlan purchasablePlan = new PurchasablePlan();
                        purchasablePlan.ID = service.Id;
                        purchasablePlan.Name = service.Name;
                        purchasablePlan.Price = (float)service.Cost;
                        purchasablePlan.Type =
                            (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
                        purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        purchasablePlan.PlanValidity = service.DurationInDays;
                        purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL
                            || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT
                            || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_FLEXI)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        purchasablePlan.PriceDetails =
                            service.PriceDetails == null ?
                                null :
                                service.PriceDetails
                                    .Select(x => new DataContract.GetPlans.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();

                        if (service.ZoneIds.Count > 0)
                        {
                            List<string> _countries = new List<string>();
                            if (service.ZoneIds.Count > 0)
                            {

                                foreach (int Zones in service.ZoneIds)
                                {
                                    var countryWithOperator = countriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones));
                                    if (countryWithOperator == null) continue;
                                    string _CountryCodeISO3 = countryWithOperator.CountryCodeISO3;
                                    _countries.Add(_CountryCodeISO3);
                                }
                            }
                            purchasablePlan.Countries = _countries;
                        }
                        List<DataContract.GetPlans.SocialChannels> socialChannels = new List<DataContract.GetPlans.SocialChannels>();
                        foreach (var channel in service.SocialChannels)
                        {
                            socialChannels.Add(new DataContract.GetPlans.SocialChannels()
                            {
                                Code = channel.Code,
                                IsLimited = channel.IsLimited
                            });
                        }
                        purchasablePlan.SocialChannels = socialChannels;
                        plans.Add(purchasablePlan);
                    }
                }
                result.AvailablePlans = plans;
                return result;
            }
        }
        #endregion
        /// <summary>
        /// Get PreDefined Bundles
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="free_balance_flag"></param>
        /// <returns></returns>
        public List<PreDefinedBundle> GetPreDefinedBundles(string MSISDN, bool? free_balance_flag)
        {
            return new List<PreDefinedBundle>();
        }
        /// <summary>
        /// CRMFlowStatusSavePlan: update CRM status
        /// </summary>
        /// <param name="RegID"></param>
        /// <returns></returns>
        public string CRMFlowStatusSavePlan(int RegID)
        {
            int code = 0;
            string packagedetails = "";
            bool isPlansPaid = false;
            var saveplan = GetSavedPlans(RegID, false, out code);
            if (saveplan != null)
            {
                foreach (var items in saveplan)
                {
                    if (items.Plans != null)
                        foreach (var item in items.Plans)
                        {
                            packagedetails = packagedetails + "ID:" + item.ID + " Name:" + item.Name + " Price:" + item.Price + " Type:" + item.Type + Environment.NewLine;
                        }
                }
            }
            return packagedetails;
        }

        #region-------------------Converter-------------------------------
        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);
        }
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
        private string UnitMaping(eMeasurementUnit unit)
        {
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            else if (unit == eMeasurementUnit.Seconds)
            {
                return "seconds";
            }
            else if (unit == eMeasurementUnit.Minutes)
            {
                return "minutes";
            }
            return string.Empty;
        }

        public List<DataContract.SaveSelectedPlansV3.BookedNumber> GetNumberDetails(int RegId, out List<SubscriptionType> promotions, out bool isPlanPaid)
        {
            bool IsEsim;
            List<Booked_Numbers> numbers = new List<Booked_Numbers>();
            List<DataContract.SaveSelectedPlansV3.BookedNumber> response = new List<DataContract.SaveSelectedPlansV3.BookedNumber>();

            VanityLevels vanity = new VanityLevels();
            //VanityLevelsWithNoPromo vanityWithNoPromo = new VanityLevelsWithNoPromo();

            List<SubscriptionType> plans = new List<SubscriptionType>();

            using (WSCEntities context = new WSCEntities())
            {
                //POPlanServices.ResultCode resultCode = new POPlanServices.ResultCode();
                numbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commit || x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.commitToChangeNumber) && (x.BookingExpiryDate > DateTime.Now || x.BookingExpiryDate == null)).ToList<Booked_Numbers>();
                if (context.UserSelectedPlan.Any(p => p.RegId == RegId && ((p.ServicePaymentId != null && p.ServicePaymentId != 0) || (p.IsPlanPaid))) /*|| Convert.ToBoolean(POPlanServices.GetProductByCode(Convert.ToInt32(numbers.FirstOrDefault()?.ProductCode), out resultCode)?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == FlowStatusFlags.IsPlanPaid.ToString().ToLower())?.Value)*/)
                    isPlanPaid = true;
                else
                    isPlanPaid = false;

                //externalNumbers = context.Booked_Numbers.Where(x => x.RegId == RegId && (x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.MNPInitial) && x.BookingExpiryDate > DateTime.Now).ToList();


                foreach (Booked_Numbers number in numbers)
                {
                    DataContract.SaveSelectedPlansV3.BookedNumber bookedNumber = new DataContract.SaveSelectedPlansV3.BookedNumber();

                    vanity = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == number.VanityLevelId).FirstOrDefault();
                    IsEsim = context.ESimDetails.Any(x => x.BookedNumberID == number.ID && x.RegID == number.RegId && x.IsESIM == true && x.IsValid == true);
                    bookedNumber = new DataContract.SaveSelectedPlansV3.BookedNumber()
                    {
                        MSISDN = number.BookedNumber,
                        VanityLevelID = vanity.VanityID,
                        Cateogry = vanity.VanitLevel,
                        Price = vanity.Price,
                        DiscountedPrice = VanityDiscountedPriceCalculation(RegId, vanity, Convert.ToInt16(number.ProductCode), vanity.Price),
                        PriceWithoutPlan = vanity.PriceWithoutPlan,
                        SimPrice = IsEsim ? decimal.Parse(ConfigurationManager.AppSettings["ESIMPrice"]) : vanity.PriceWithoutPlan - vanity.Price,
                        IsMNP = number.IsMNP,
                        IsEsim = IsEsim,
                        IsNumberPaid = ((number.ServicePaymentId != null && number.ServicePaymentId != 0 && number.ServicePayment.Amount >= VanityDiscountedPriceCalculation(RegId, vanity, Convert.ToInt16(number.ProductCode), vanity.Price) && number.ServicePayment.IsConfirmed == true) || number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.InitialToChangeNumber),
                    };

                    if (isPlanPaid /*&& number.VanityLevelId != 0*/ && number.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial)
                    {
                        if (context.UserSelectedPlan.Any(p => p.RegId == RegId && ((p.ServicePaymentId != null && p.ServicePaymentId != 0))) && number.ServicePaymentId != null)
                            isPlanPaid = true;

                        //else isPlanPaid = false;
                    }
                    if (vanity.PromotionID != 0)
                    {
                        using (POPlanServices planServices = new POPlanServices())
                        {
                            ResultCode code = new ResultCode();
                            List<Service> services = planServices.GetServices(new ServiceRequest { ProductCode = 1, Promotion = new PromotionRequest { PromotionId = vanity.PromotionID, PromotionDetails = new Dictionary<string, string> { { "VanityLevelID", vanity.Id.ToString() } }, } }, out code);
                            if (services != null && services.Count > 0)
                            {
                                string validty = null;
                                if (services[0].Promotions.Count > 0)
                                    validty = services[0]?.Promotions[0]?.RenewablePackage?.TotalRenewals.ToString() + " " + (services[0]?.DurationInDays == 30 ? "Month" : "Day");

                                foreach (Service service in services)
                                {

                                    SubscriptionType promotion = new SubscriptionType();
                                    string unit = "";
                                    int value = ConverterByUnit(service.Unit, service.InitialValue, out unit);
                                    promotion.ID = service.Id;
                                    promotion.Price = float.Parse(service.Cost.ToString());
                                    promotion.SubscriptionID = service.Id;
                                    promotion.Validity = validty;
                                    promotion.IsChangeBase = false;
                                    promotion.Name = service.Name;
                                    promotion.Type = service.ServiceType.ToString().Replace("_", "-");
                                    promotion.Unit = unit;
                                    promotion.Value = value;
                                    promotion.ChargingType = service.ChargingType.ToString();
                                    promotion.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new DataContract.SaveSelectedPlansV3.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                    plans.Add(promotion);
                                    //}
                                }
                            }
                        }
                    }



                    response.Add(bookedNumber);


                }

                if (numbers.Count() == 0)
                {
                    vanity = context.VanityLevels.Include("VanityLevelPromotions").Where(v => v.Id == 0).FirstOrDefault();
                    DataContract.SaveSelectedPlansV3.BookedNumber bookedNumber = new DataContract.SaveSelectedPlansV3.BookedNumber()
                    {
                        MSISDN = null,
                        VanityLevelID = vanity.VanityID,
                        Cateogry = vanity.VanitLevel,
                        Price = vanity.Price,
                        PriceWithoutPlan = vanity.PriceWithoutPlan,
                        SimPrice = vanity.PriceWithoutPlan - vanity.Price,
                        IsMNP = false
                    };
                    response.Add(bookedNumber);
                }


            }
            promotions = plans;
            return response;
        }

        private int ConverterByUnit(eMeasurementUnit unit, double size, out string Unit)
        {
            int data = 0;
            Unit = "";
            if (unit == eMeasurementUnit.MilliSeconds)
            {
                data = Convert.ToInt32(TimeSpan.FromMilliseconds(size).TotalMinutes);
                Unit = "MINUTE";
                return data;
            }
            else if (unit == eMeasurementUnit.SMSs)
            {
                data = 0;
                Unit = "SMS";
                return data;

            }
            else if (unit == eMeasurementUnit.BYTES)
            {
                //if (size >= 1073741824.0)
                //{
                data = Convert.ToInt32(size / 1073741824.0);
                Unit = "GB";
                //}
                //else if (size >= 1048576.0)
                //{
                //    data = String.Format("{0:0000}", size / 1048576.0) + " MB";
                //}
                //else if (size >= 1024.0)
                //{
                //    data = String.Format("{0:##.##}", size / 1024.0) + " KB";
                //}
                //else if (size > 0 && size < 1024.0)
                //{
                //    data = size.ToString() + " BYTES";
                //}

            }
            return data;
        }

        public decimal VanityDiscountedPriceCalculation(int regId, VanityLevels vanity, int ProductCode, decimal VanityPrice)
        {

            PromotionService.PromotionBenefit promotionBenefit = new PromotionService.PromotionBenefit();
            WSCEntities db = new WSCEntities();
            Dictionary<string, string> _promotionDetails = new Dictionary<string, string>();
            _promotionDetails.Add("VanityLevel", vanity.Id.ToString());
            List<PromoForLater> UserSelectedPromos = db.PromoForLater.Where(x => x.RegID == regId).ToList();
            List<CustomersOffers> UserSelectedOffers = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
            List<PromoCode> AvPromoCode = db.PromoCode.Where(x => x.ExpiryDate > DateTime.Now).ToList();
            List<CustomersOffers> lstCustomersOffers = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
            using (PromotionService.PromotionServiceClient client = new PromotionService.PromotionServiceClient())
            {
                foreach (var promo in UserSelectedPromos)
                {
                    PromoCode promoDetails = AvPromoCode.FirstOrDefault(x => x.ID == promo.PromoCodeID);
                    if (promoDetails.ExtraPromoCode != null && promoDetails.ExtraPromoCode.Count > 0 /*&& UserSelectedOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode)*/)
                    {
                        if (lstCustomersOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode))
                        {
                            promotionBenefit = client.EvaluatePromotion(ProductCode, Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
                            if (promotionBenefit != null && promotionBenefit.IsAllowed == true)
                            {
                                if (promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                {
                                    return vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                                else if (promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                {
                                    return vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                            }
                        }

                        foreach (var extra in promoDetails.ExtraPromoCode)
                        {
                            if (lstCustomersOffers.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                            {
                                promotionBenefit = client.EvaluatePromotion(ProductCode, Convert.ToInt16(extra.PromoID), extra.PluginCode, null, null, _promotionDetails);
                                if (promotionBenefit != null && promotionBenefit.IsAllowed == true && UserSelectedOffers.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                                {
                                    if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                    {
                                        return vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                    }
                                    else if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                    {
                                        return vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lstCustomersOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode))
                        {
                            promotionBenefit = client.EvaluatePromotion(ProductCode, Convert.ToInt16(promoDetails.PromoID), promoDetails.PluginCode, null, null, _promotionDetails);
                            if (promotionBenefit != null && promotionBenefit.IsAllowed == true /*&& UserSelectedOffers.Any(x => x.PromotionId == promoDetails.PromoID && x.PluginCode == promoDetails.PluginCode)*/)
                            {
                                if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityPercentDiscount")
                                {
                                    return vanity.Price - ((vanity.Price / 100) * Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                                else if (promotionBenefit.PromotionDTO != null && promotionBenefit.PromotionDTO.Type == "VanityAmountDiscount")
                                {
                                    return vanity.Price < Convert.ToDecimal(promotionBenefit.PromotionDTO.Value) ? 0 : vanity.Price - (Convert.ToDecimal(promotionBenefit.PromotionDTO.Value));

                                }
                            }
                        }
                    }
                }
            }

            return VanityPrice;

        }
        #endregion

        private List<DataContract.SaveSelectedPlansV3.SocialChannels> ConvertSocialChannels(List<DataContract.GetPlans.SocialChannels> socialChannels)
        {
            if (socialChannels == null)
                return new List<DataContract.SaveSelectedPlansV3.SocialChannels>();

            List<DataContract.SaveSelectedPlansV3.SocialChannels> list = new List<DataContract.SaveSelectedPlansV3.SocialChannels>();
            foreach (var sc in socialChannels)
            {
                DataContract.SaveSelectedPlansV3.SocialChannels item = new DataContract.SaveSelectedPlansV3.SocialChannels();
                item.Code = sc.Code;
                item.IsLimited = sc.IsLimited;

                list.Add(item);
            }
            return list;
        }

        private List<Promotions> GetContentServicesForProduct(int productCode, List<int> serviceIdsList)
        {
            List<Promotions> contentServices = new List<Promotions>();
            List<PredefinedPlan> bundles;

            using (POPlanServices planServices = new POPlanServices())
            {
                ResultCode resultCode;
                bundles = planServices.GetPredefinedPlans(new ServiceRequest
                {
                    ProductCode = productCode
                }, out resultCode);
            }

            if (bundles == null)
                return contentServices;


            var bundle = bundles
                .Where(b =>
                    new HashSet<int>(b.ServiceList.Select(s => s.Id))
                        .SetEquals(serviceIdsList)).FirstOrDefault();

            if (bundle == null)
                return contentServices;

            var promotions = bundle.PlanPrice.Promotions;

            var contentServicesPromotions = promotions.Where(p =>
            {
                var jsonStr = p.PromotionDTO?.Value;

                if (string.IsNullOrWhiteSpace(jsonStr))
                    return false;

                try
                {
                    var json = JObject.Parse(jsonStr);
                    var groupName = json["GroupName"]?.ToString();

                    return !string.IsNullOrEmpty(groupName)
                           && groupName.StartsWith("Content", StringComparison.OrdinalIgnoreCase);
                }
                catch
                {
                    return false;
                }
            }).ToList();

            contentServicesPromotions = contentServicesPromotions.Where(p => p.PromotionDTO != null).ToList();
            contentServicesPromotions.ForEach(p =>
                contentServices.Add(new Promotions()
                {
                    IsPromoCode = false,
                    Type = p.PromotionDTO.Type,
                    Value = p.PromotionDTO.Value.Replace("_", "-"),
                    PromotionCode = p.PromotionId + "_" + p.PluginCode
                })
            );

            return contentServices;
        }

        private List<DataContract.SaveSelectedPlansV3.SocialChannels> GetSocialChannelsForBaqah()
        {
            string socialChannelsConfig = ConfigurationManager.AppSettings["BaqahSocialChannels"];

            if (string.IsNullOrWhiteSpace(socialChannelsConfig))
                return new List<DataContract.SaveSelectedPlansV3.SocialChannels>();

            var channelCodes = socialChannelsConfig
                                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(c => c.Trim())
                                .ToList();

            var socialChannels = channelCodes.Select(code => new DataContract.SaveSelectedPlansV3.SocialChannels
            {
                Code = code,
                IsLimited = false
            }).ToList();

            return socialChannels;
        }
    }
}
