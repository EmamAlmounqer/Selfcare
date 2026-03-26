using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using LP.WSC.Core.POPlanServices;
using System.Text.RegularExpressions;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using LP.WSC.Core.CRMIntegration;

namespace LP.WSC.Micro.SaveSelectedPlans.API.V5
{

    public class SaveSelectedPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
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
        private static List<string> postpaidproducts = ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();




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
            EvaluateCustomerResponse evaluateCustomerResponse = null;

            string brand = (string)HttpClientContext.Get("Virgin-Brand");
            if (brand != null && brand.ToLower() == "friendi") brand = "friendi";

            if (RegID != 0)
            {
                if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
                {
                    responseCode = 1;
                    return saveSelectedPlanResponse;
                }

                if (brand != "friendi" && NumberPlansCanBeSelectedFromUser != 0 && (selectedSubscriptionTypeIDs.Split(',').Count() != NumberPlansCanBeSelectedFromUser))
                {
                    if (!(Is5G && selectedSubscriptionTypeIDs.Split(',').Count() < NumberPlansCanBeSelectedFromUser))
                    {
                        if (!(productCode == "10" && selectedSubscriptionTypeIDs.Split(',').Count() > NumberPlansCanBeSelectedFromUser))
                        {
                            if (!(productCode == "1" && selectedSubscriptionTypeIDs.Split(',').Count() < NumberPlansCanBeSelectedFromUser))
                            {
                                responseCode = 5;
                                LP.WSC.Core.Logs.Logs.Error(null, string.Format("Invalid Number Of selectedSubscriptionTypeIDs regId={0},Plans={1},deviceId={2}", RegID.ToString(), selectedSubscriptionTypeIDs, deviceId));
                                return saveSelectedPlanResponse;
                            }
                        }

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
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.BookingStatus != 1);
                    if (bookednumber == null)
                    {
                        bookedNumberId = 0;
                    }
                    else
                    {
                        bookedNumberId = bookednumber.ID;
                    }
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
                                        ReservationResponse Reserveresult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                        //----------------Reserve 5G Numbers -----------------------------------------//

                                        booked_number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.BookingStatus != 1);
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
                                ReservationResponse Reserveresult = JsonConvert.DeserializeObject<ReservationResponse>(response.Content);

                                booked_number = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == 1 || x.ReservationStatus == 3 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.BookingStatus != 1);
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
                        if (numberDetails != null && numberDetails.Number != null && numberDetails.Number.Category == FiveGCategory && productcategoryfor5G.Contains(booked_number.ProductCode))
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
                    using (POPlanServices Client = new POPlanServices())
                    {
                        ResultCode oResultCode = new ResultCode();
                        var serviceIds = selectedSubscriptionTypeIDs.ToIntegerList();
                        var AvailablePlans = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = serviceIds, CustomerInfo = new SRECustomerInfo { ProductCode = Convert.ToInt32(productCode) }, Promotion = null }, true, out oResultCode);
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
                        Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == RegID);

                        if (userOldPlan != null)
                        {
                            if (userOldPlan.ServicePaymentId == null)
                            {
                                if (userOldPlan.ProductCode != productCode && postpaidproducts.Contains(productCode) && UserDetails.CustomerEligibililtyID != null)
                                {
                                    ResultCode resultCode;
                                    List<int> planIds = selectedSubscriptionTypeIDs.ToIntegerList();
                                    POPlanServices POclient = new POPlanServices();

                                    PredefinedPlan predefinedPlan = POclient.GetPredefinedPlans(new ServiceRequest { ProductCode = Convert.ToInt16(productCode), ServiceIds = planIds }, out resultCode).FirstOrDefault();
                                    if (resultCode.ErrorCode == "000" && predefinedPlan != null)
                                    {

                                        evaluateCustomerResponse = CRMWrapper.EvaluateCustomer(new EvaluateCustomerRequest() { CustomerIDNumber = UserDetails.CustomerEligibililty.IDNumber, MSISDN = null, PPLCode = predefinedPlan.Code, TransactionType = 1 });

                                        if (evaluateCustomerResponse == null || evaluateCustomerResponse.IsEligible == false)
                                        {
                                            responseCode = 12;
                                            return saveSelectedPlanResponse;
                                        }
                                    }
                                    else
                                    {
                                        responseCode = 5;
                                        return saveSelectedPlanResponse;
                                    }
                                }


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
                                UserSelectedPlan userOldPlanBydeviceId = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == 0);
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
            SavedPlan result = new SavedPlan();
            result.Promotion = null;
            PlanPrice planprice = null;
            List<SavedPlan> SavedPlans = new List<SavedPlan>();
            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id")/*WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            if (RegID == 0 && string.IsNullOrWhiteSpace(deviceId))
            {
                responseCode = 3;
                return new List<SavedPlan>();
            }

            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == RegID);
                if (registration != null && !string.IsNullOrEmpty(registration.ProductCode))
                    result.ProductCode = registration.ProductCode;
                userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID);
                UserSelectedBundle = db.UserSelectedBundle.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == SRegID);
                //isPlansPaid = db.ServicePayment.Any(x => x.ID == userSelectedPlan.ServicePaymentId && x.PaymentStatus ==  (int)Core.wsPaymentGateWay.PaymentStatus.PaymentConfirmed && x.IsConfirmed == true);

                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                //if (bookednumber != null && bookednumber.PromotionID != null)
                //    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
                if (userSelectedPlan != null /*&& userSelectedPlan.IsPlanPaid==false*/)
                {
                    result.Plans = GetAvailable(userSelectedPlan.SubscriptionTypeIDs, out planID);
                    string IsSelected = "true";
                    using (POPlanServices Client = new POPlanServices())
                    {
                        var productCode = Client.GetProductCode(RegID);
                        DataContract.SaveSelectedPlansV3.Promotion promotion = new DataContract.SaveSelectedPlansV3.Promotion();
                        ResultCode priceResultCode;
                        //planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, isIncludePromotion, out priceResultCode);
                        List<OffersDetail> list = db.OffersDetail.ToList();
                        List<PromoCode> PromoCodes = db.PromoCode.ToList();
                        List<CustomersOffers> ApplayedOffer = null;
                        if (bookednumber != null)
                            ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == RegID && x.BookedNumberId == bookednumber.ID).ToList();
                        if (ApplayedOffer != null && ApplayedOffer.Count > 0)
                        {
                            Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                            ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == RegID && x.IsValid == true);
                            List<PromotionRequest> Promotions = new List<PromotionRequest>();
                            foreach (var promo in ApplayedOffer)
                            {
                                OffersDetail Offerdetails = list.FirstOrDefault(x => x.PromotionId == promo.PromotionId);

                                PromoCode Promodetails = PromoCodes.FirstOrDefault(x => x.PromoID == promo.PromotionId && x.ExpiryDate > DateTime.Now);
                                var PoPromo = new PromotionRequest();
                                if (Offerdetails != null)
                                {

                                    PoPromo.PluginCode = Offerdetails.PluginCode;
                                    PoPromo.PromotionId = Offerdetails.PromotionId;
                                }
                                else if (Promodetails != null)
                                {

                                    PoPromo.PluginCode = Promodetails.PluginCode;
                                    PoPromo.PromotionId = Promodetails.PromoID;
                                }







                                if (simDetails != null && simDetails.IsESIM == true)
                                {
                                    _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                }
                                else
                                {
                                    _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };
                                }
                                PoPromo.PromotionDetails = _PromotionDetails;
                                Promotions.Add(PoPromo);
                            }

                            planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotions = Promotions }, isIncludePromotion, out priceResultCode);
                        }
                        else
                        {
                            planprice = Client.GetPackagePrice(new SubscribeRequest { ServiceIds = planID, CustomerInfo = new SRECustomerInfo { ProductCode = productCode, MSISDN = bookednumber?.BookedNumber }, Promotion = new PromotionRequest { PromotionId = userSelectedPlan.PromotionId ?? 0 } }, isIncludePromotion, out priceResultCode);
                        }
                        // var lstPromotionDTOs = planprice.Promotions.FirstOrDefault(p => p.PromotionDTO != null);

                        if (priceResultCode.ErrorCode == "000")
                        {
                            if (userSelectedPlan.PromotionId != null && userSelectedPlan.PromotionId != 0 && bookednumber != null && bookednumber.VanityLevelId != 0)
                            {
                                result.DiscountedPrice = 0;
                                result.DiscountPercentage = 0;
                                result.DiscountValue = 0;
                                result.OriginalPrice = 0;
                                result.OriginalPriceVATExc = 0;
                                result.VATPercentage = 0;
                                result.DiscountedPriceVATExc = 0;
                                result.PriceDetails = null;
                            }
                            else
                            {


                                result.DiscountedPrice = (float)planprice.NetCost;
                                result.DiscountPercentage = (float)planprice.DiscountPercent;
                                result.DiscountValue = (float)planprice.DiscountAmount;
                                result.OriginalPrice = (float)planprice.NetCost;
                                result.OriginalPriceVATExc = planprice.NetCostVATExc;
                                result.VATPercentage = planprice.VATPercentage;
                                result.DiscountedPriceVATExc = planprice.NetCostVATExc;
                                result.PriceDetails = planprice.PriceDetails == null ? null : planprice.PriceDetails.Select(x => new DataContract.SaveSelectedPlansV3.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            }

                            result.PlanPromotions = new List<Promotions>();
                            if (planprice.Promotions != null && planprice.Promotions.Count > 0)
                            {
                                result.PlanPromotions = new List<Promotions>();
                                planprice.Promotions.ForEach(p =>
                                {
                                    if (p.PromotionDTO != null)
                                    {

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
                                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                                }
                                            }
                                            else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                            {
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                            }
                                        }
                                        else if (ApplayedOffer != null && ApplayedOffer.Count == 1)
                                        {
                                            var PromoDetails = db.OffersDetail.FirstOrDefault(x => x.PromotionId == ApplayedOffer.FirstOrDefault().PromotionId);
                                            if (p.FreePlan != null && p.FreePlan.IsOptional && (string.IsNullOrEmpty(PromoDetails.PluginCode) || PromoDetails.PluginCode.Contains(p.PluginCode) || p.PluginCode == null) && PromoDetails.PromotionId == p.PromotionId)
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
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                                //}
                                                if (userSelectedPlan.PromotionIDs == null)
                                                    userSelectedPlan.PromotionIDs = PromoDetails.PromotionId + "_" + PromoDetails.PluginCode;
                                                db.SaveChanges();
                                            }
                                            else if (p.FreePlan != null && !p.FreePlan.IsOptional)
                                            {
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                            }
                                        }
                                        else
                                        {
                                            IsSelected = "false";
                                            if (p.FreePlan != null && !p.FreePlan.IsOptional /*&& isIncludePromotion == false*/)
                                            {
                                                result.PlanPromotions.Add(new Promotions() { IsPromoCode = false, Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-").Replace("}", ",").Replace(",\"IsSelected\":false", "") + "\"IsSelected\":" + IsSelected + "}", PromotionCode = p.PromotionId + "_" + p.PluginCode });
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

                            var PromoForLater = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(z => z.RegID == RegID);
                            if (PromoForLater != null)
                            {
                                List<int> serviceId = userSelectedPlan.SubscriptionTypeIDs.ToIntegerList();
                                var promoCode = db.PromoCode.FirstOrDefault(z => z.ID == PromoForLater.PromoCodeID);
                                ResultCode responseResult;
                                PromotionBenefit benefit = Client.EvalutePromotion(productCode, promoCode.PromoID, promoCode.PluginCode, null, serviceId, out responseResult);
                                if (responseResult.ErrorCode == "000")
                                    result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-") });
                            }


                        }

                    }
                    result.ID = "0";
                    result.IsBundle = false;
                    SavedPlans.Add(result);
                    responseCode = 0;
                    return SavedPlans;


                }
                else if (UserSelectedBundle != null)
                {
                    var savebundle = GetPreDefinedBundles(null, UserSelectedBundle.IsDiscounted);
                    var selectedBundle = savebundle.FirstOrDefault(x => x.ID == int.Parse(UserSelectedBundle.BundleID));
                    result.Plans = new List<SubscriptionType>();
                    string response = string.Empty;
                    foreach (var item in selectedBundle.Plan)
                    {
                        var AvailablePlans = GetAvailablePlans(Plan_Type, out response).AvailablePlans.First(p => p.Name == item.Name);
                        SubscriptionTypeobj = new SubscriptionType();
                        SubscriptionTypeobj.Name = item.Name;
                        SubscriptionTypeobj.Type = item.Type;
                        SubscriptionTypeobj.Value = item.Value;
                        SubscriptionTypeobj.Unit = item.Unit;
                        SubscriptionTypeobj.Validity = "N/A";
                        SubscriptionTypeobj.Price = AvailablePlans.Price;
                        SubscriptionTypeobj.ID = AvailablePlans.ID;
                        result.Plans.Add(SubscriptionTypeobj);
                    }
                    result.OriginalPrice = float.Parse(selectedBundle.OriginalPrice.ToString());
                    result.DiscountValue = float.Parse(selectedBundle.DiscountValue.ToString());
                    result.DiscountPercentage = float.Parse(selectedBundle.DiscountPercentage.ToString());
                    result.DiscountedPrice = float.Parse(selectedBundle.DiscountedPrice.ToString());
                    result.ID = selectedBundle.ID.ToString();
                    result.IsBundle = true;
                    //if (bookednumber != null && bookednumber.PromotionID != null)
                    //    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount, RegID);
                    SavedPlans.Add(result);
                    responseCode = 0;
                    return SavedPlans;
                }

                else
                {
                    result.PlanPromotions = new List<Promotions>();
                    POPlanServices Client = new POPlanServices();
                    var PromoForLater = db.PromoForLater.OrderByDescending(z => z.ID).FirstOrDefault(z => z.RegID == RegID);
                    if (PromoForLater != null)
                    {
                        var promoCode = db.PromoCode.FirstOrDefault(z => z.ID == PromoForLater.PromoCodeID);
                        ResultCode responseResult;
                        PromotionBenefit benefit = Client.EvalutePromotion(Client.GetProductCode(RegID), promoCode.PromoID, promoCode.PluginCode, null, null, out responseResult);
                        if (responseResult.ErrorCode == "000")
                            result.PlanPromotions.Add(new Promotions() { IsPromoCode = true, Type = benefit.PromotionDTO.Type, Value = benefit.PromotionDTO.Value.Replace("_", "-") });
                    }

                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = registration.CustomerID, description = CRMFlowStatusSavePlan(RegID), customerjourneystatus = "Selected Plan", customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") }));
                    responseCode = 0;
                    SavedPlans.Add(result);
                    return SavedPlans;
                }
            }

        }


        #region-----------------AvailablePlans----------------------
        /// <summary>
        /// Get Available
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="planID"></param>
        /// <returns></returns>
        public List<SubscriptionType> GetAvailable(string ServiceIds, out List<int> planID)
        {
            string responseCode = null;
            List<int> ListIDs = ServiceIds.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            planID = new List<int>();
            List<SubscriptionType> plans = new List<SubscriptionType>();
            using (WSCEntities db = new WSCEntities())
            {
                var AvailablePlans = GetAvailablePlans(ServiceIds, out responseCode);
                foreach (int planTypeID in ListIDs)
                {
                    foreach (var item in AvailablePlans.AvailablePlans)
                    {
                        if (item.ID == planTypeID)
                        {
                            planID.Add(item.ID);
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
                                SubscriptionID = 0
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
        public AvailablePlansResponse GetAvailablePlans(string ServiceIds, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            List<Service> AvailableService = null;
            if (string.IsNullOrEmpty(ServiceIds) || ServiceIds.StartsWith(",") || !(Regex.Match(ServiceIds.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(ServiceIds.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return result;
            }
            List<int> ListIDs = ServiceIds.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            using (WSCEntities db = new WSCEntities())
            {
                List<int> serviceTypeIds = Plan_Type.ToIntegerList();
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => serviceTypeIds.Contains(p.ID)).ToList();
                using (POPlanServices client = new POPlanServices())
                {

                    AvailableService = client.GetServices(new ServiceRequest { ServiceIds = ListIDs }, out resultCode);
                    responseCode = resultCode.ErrorCode;

                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    foreach (Service service in AvailableService)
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
                        purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
                        purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        purchasablePlan.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new DataContract.GetPlans.PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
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
            return string.Empty;
        }
        #endregion
    }
}
