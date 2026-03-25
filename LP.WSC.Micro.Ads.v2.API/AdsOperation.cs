using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Ads;
using VMSA.Common.ErrorHandling;
using LP.WSC.Micro.DataContract.Promotion;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.POPlanServices;
using System.ServiceModel;
using System.ServiceModel.Channels;
using LP.WSC.Micro.Ads.v2.API.PromotionService;
using Microsoft.Ajax.Utilities;
using RestSharp;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using RestSharp.Serialization.Json;
using PromotionBenefit = LP.WSC.Micro.Ads.v2.API.PromotionService.PromotionBenefit;

namespace LP.WSC.Micro.Ads.v2.API
{
    public class AdsOperation : OperationBase
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static string CVM5GPromoNature = ConfigurationManager.AppSettings["CVM5GPromoNature"];
        private static bool IsKuwait = Convert.ToBoolean(ConfigurationManager.AppSettings["IsKuwait"]);

        private static bool AllowedPreprodEvent = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowedPreprodEvent"]);
        private static bool IsDynamicTWT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsDynamicTWT"] ?? "false");
        private static bool CheckVirginBrand = Convert.ToBoolean(ConfigurationManager.AppSettings["CheckVirginBrand"] ?? "true");
        private static string _TWTbaseAddress = ConfigurationManager.AppSettings["TWTbaseAddress"] ?? "";
        private string TWTeligibilityService = System.Configuration.ConfigurationManager.AppSettings["TWTeligibilityServiceURL"] ?? "";
        private static string TWTUserNameAndPassword = ConfigurationManager.AppSettings["TWTUserNameAndPassword"] ?? "";
        private List<string> productcategoryfor5G = (System.Configuration.ConfigurationManager.AppSettings["productcategoryfor5G"]).ToStringList() ?? null;
        private List<int> FiveGPromoIDs = (System.Configuration.ConfigurationManager.AppSettings["5GPromoIDs"]).ToIntegerList();
        private List<string> postpaidproducts = (System.Configuration.ConfigurationManager.AppSettings["postpaidproducts"]).ToStringList() ?? null;
        private bool AllowMultipleRedeemed = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["AllowMultipleRedeemed"] ?? "false");

        public DismissAdSResponse Dismiss(string MSISDN, int UID)
        {
            DismissAdSResponse Results = new DismissAdSResponse();
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (MSISDN != null)
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                return Results;
            }

            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(b => b.BookedNumber == MSISDN & b.RegId == RegId & b.BookingStatus == 1);
                if (number == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                    return Results;
                }

                PromotionalAds ad = db.PromotionalAds.FirstOrDefault(p => p.ID == UID);
                if (ad == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
                    return Results;
                }

                CustomerAdsConsumption consumedAd = db.CustomerAdsConsumption.FirstOrDefault(p => p.BookedNumberID == number.ID & p.RegID == RegId & p.ProAdID == UID);
                if (consumedAd == null)
                {
                    db.CustomerAdsConsumption.Add(new CustomerAdsConsumption
                    {
                        RegID = RegId,
                        ProAdID = UID,
                        BookedNumberID = number.ID,
                        ConsumptionTime = DateTime.Now
                    });

                    db.SaveChanges();
                }

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }


        }

        public GetListOfAdSResponse GetAds(string MSISDN, bool IsEligibleForTWT, bool IsEligibleForMviva)
        {
            string brand = HttpClientContext.Get("Virgin-Brand");

            if (brand != null && brand.ToLower() == "friendi")
                brand = "friendi";
            else
                brand = "Virgin";


            int RegId = 0;
            GetListOfAdSResponse Results = new GetListOfAdSResponse();

            try { RegId = Convert.ToInt32(ClientContext.Instance["RegId"]); }
            catch
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
            if (MSISDN != null)
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                return Results;
            }
            Dictionary<string, string> Params = new Dictionary<string, string>();
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(b => b.BookedNumber == MSISDN & b.RegId == RegId & b.BookingStatus == 1);
                if (number == null)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Invalidmobilenumber].Result;
                    return Results;
                }
                LP.WSC.Micro.Ads.v2.API.PromotionService.PromotionDetails[] _promotionDetails = null;
                List<int> consumedAds = db.CustomerAdsConsumption.Where(conAds => conAds.RegID == RegId && conAds.BookedNumberID == number.ID).Select(p => p.ProAdID).ToList();
                List<PromotionalAds> ads = null;


                if (productcategoryfor5G.Contains(number.ProductCode))
                    ads = db.PromotionalAds.Include("ProAdsParams").Where(p => p.EndDate > DateTime.Now & p.StartDate <= DateTime.Now && !consumedAds.Contains(p.ID) && p.Brand == brand && (p.PlanType == "Both" || p.PlanType == "5G")).OrderByDescending(p => p.ID).ToList();
                else if (postpaidproducts.Contains(number.ProductCode))
                    ads = db.PromotionalAds.Include("ProAdsParams").Where(p => p.EndDate > DateTime.Now & p.StartDate <= DateTime.Now && !consumedAds.Contains(p.ID) && p.Brand == brand && (p.PlanType == "Both" || p.PlanType == "PostPaid")).OrderByDescending(p => p.ID).ToList();
                else
                    ads = db.PromotionalAds.Include("ProAdsParams").Where(p => p.EndDate > DateTime.Now & p.StartDate <= DateTime.Now && !consumedAds.Contains(p.ID) && p.Brand == brand && (p.PlanType == "Both" || p.PlanType == "NormalPlan")).OrderByDescending(p => p.ID).ToList();


                Dictionary<string, string> NextRenewalParams = new Dictionary<string, string>();
                Results.ListOfAds = new List<GetAdS>();
                var productCode = GetProductCodeByRegId(RegId);
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                CustomerSubscriptionInfo currents = null;

                bool HasFailedPlan = false;
                LP.WSC.Micro.Ads.v2.API.PromotionService.PromotionBenefit promotion = new LP.WSC.Micro.Ads.v2.API.PromotionService.PromotionBenefit();
                PromotionServiceClient client = new PromotionServiceClient();
                CustomerSubscriptionInfo CurrentsServices = null;
                Core.POPlanServices.ResultCode SREresultCode = new Core.POPlanServices.ResultCode();
                List<int> serviceId = new List<int>();
                List<PromoCode> promocode = db.PromoCode.ToList();
                List<PromoForLater> promoForLater = db.PromoForLater.Where(x => x.RegID == RegId && x.IsReserved == true).ToList();
                //-----------------------------------------------------------------------------------------------
                if (!postpaidproducts.Contains(number.ProductCode))
                {
                    using (POPlanServices POclient = new POPlanServices())
                    {
                        CurrentsServices = POclient.GetCustomerSubscriptionInfo(MSISDN, out SREresultCode);
                        if (CurrentsServices != null && CurrentsServices.CustomerServices != null)
                            serviceId = CurrentsServices.CustomerServices.Where(y => y.ServiceChargingType == eServiceChargingType.RenewableBundle).Select(x => x.CurrentServiceID).ToList();
                    }
                }
                if (IsKuwait)
                {
                    _promotionDetails = client.GetCustomerPendingPromotions(MSISDN);
                }


                if (ads != null && ads.Count >= 1)
                {

                    var customerAgeRangeSubRegIds = db.CustomerAgeRange.Where(x => x.MainRegId == RegId).Select(x => x.SubRegId).ToList();
                    var PromoCodeIDs = db.RedeemedPromotion.Where(x => customerAgeRangeSubRegIds.Contains(x.RegID)).Select(p => p.PromoCodeID).ToList();
                    var HavePromocode = db.PromoCode.Where(x => PromoCodeIDs.Contains(x.ID)).Any(p => FiveGPromoIDs.Contains(p.PromoID));

                    foreach (PromotionalAds ad in ads)
                    {
                        if (ad.PromoNature?.Trim() == "MVIVACVM")
                        {
                            int response = 0;
                            if (!IsEligibleForMviva)
                                continue;
                            string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";

                            // Get mVivaOffers from third-party service
                            var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, "", APPlanguage,out response); // Implement this method to call the third-party service
                            if (mVivaOffersReponse == null)
                                continue;
                            // 4. Process successful response
                            var deserializer = new JsonDeserializer();
                            var thirdPartyResponse = deserializer.Deserialize<LP.WSC.Core.PelatroIntergration.ThirdPartyResponse>(mVivaOffersReponse);

                            // 5. Group offers by category
                            if (thirdPartyResponse != null && thirdPartyResponse.mVivaOffers != null && thirdPartyResponse.mVivaOffers.offers != null && thirdPartyResponse.mVivaOffers.offers.Count > 0)
                            {
                                // Filter offers where bannerFlag == "YES"
                                var filteredOffers = thirdPartyResponse.mVivaOffers.offers
                                    .Where(o => o.channels?.primaryMessage?
                                        .Any(pm => pm.message?.bannerFlag?.ToUpper() == "YES") ?? false)
                                    .ToList();

                                foreach (var offer in filteredOffers)
                                {
                                    var primaryMessage = offer.channels?.primaryMessage?.FirstOrDefault();
                                    var message = primaryMessage?.message;

                                    if (message == null) continue;

                                    string action = offer.offerCategory ?? "CVMOfferDetailsPopUp";
                                    switch (offer.offerCategory?.ToLower())
                                    {
                                        case "recharge":
                                            action = "CVMRechargeOffer";
                                            break;
                                        case "plan":
                                            action = "CVMPlanOffer";
                                            break;
                                    }
                                    var MvivaAds = new GetAdS
                                    {
                                        UID = offer.campaignId,
                                        Action = action,
                                        MVivaOffer = new LP.WSC.Micro.DataContract.Ads.MappedOffer
                                        {
                                            Id = offer.Id,
                                            campaignId = offer.campaignId,
                                            priority = offer.priority,
                                            cardStyle = message.cardStyle,
                                            onlyBanner = string.Equals(message.cardStyle, "bannerOnly", StringComparison.OrdinalIgnoreCase),
                                            imageIdUrl = message.imageIdUrl,
                                            header = message.header,
                                            text = message.text,
                                            buttonText = message.buttonText,
                                            buttonFunction = message.buttonFunction,
                                            validity = message.validityPlan,
                                            remainingEffort = message.remainingEffort,
                                            blueStrip = message.blueStrip1,
                                            blueStrip2 = message.blueStrip2,
                                            offerCategory = offer.offerCategory,
                                            offerSubCategory = offer.offerSubCategory ?? "Default",
                                            categoryName = message.categoryName,
                                            offerName = offer.offerName,
                                            offerStartDate = offer.offerStartDate,
                                            offerEndDate = offer.offerEndDate,
                                            planPriceDiscounted = message.planPriceDiscounted,
                                            planPriceOriginal = message.planPriceOriginal,
                                            bonusAllowanceDataSocialData = message.bonusAllowanceDataSocialData,
                                            bonusAllowanceMin = message.bonusAllowanceMin,
                                            bonusValidity = message.bonusValidity,
                                            bonusContentDescription = message.bonusContentDescription,
                                            planIdEventId = message.planIdEventId,
                                            blueStripIconsUrl1 = message.blueStripIconsUrl1,
                                            blueStripIconsUrl2 = message.blueStripIconsUrl2,
                                            navigationId5 = message.navigationId5,
                                            deepLink = message.navigationId1 ?? string.Empty
                                        }
                                    };

                                    Results.ListOfAds.Add(MvivaAds);

                                    //// Handle duplicate UIDs for same offerCategory
                                    //var sameCategoryOffers = filteredOffers
                                    //    .Where(o => o.offerCategory == offer.offerCategory && o.campaignId != offer.campaignId)
                                    //    .ToList();

                                    //foreach (var duplicateOffer in sameCategoryOffers)
                                    //{
                                    //    var duplicateAd = new GetAdS
                                    //    {
                                    //        UID = offer.campaignId, // Same UID as the original
                                    //        Action = action,
                                    //        MVivaOffer = new LP.WSC.Micro.DataContract.Ads.MappedOffer
                                    //        {
                                    //            Id = offer.Id,
                                    //            campaignId = offer.campaignId,
                                    //            priority = offer.priority,
                                    //            cardStyle = message.cardStyle,
                                    //            imageIdUrl = message.imageIdUrl,
                                    //            header = message.header,
                                    //            text = message.text,
                                    //            buttonText = message.buttonText,
                                    //            buttonFunction = message.buttonFunction,
                                    //            validity = message.validityPlan,
                                    //            remainingEffort = message.remainingEffort,
                                    //            blueStrip = message.blueStrip1,
                                    //            blueStrip2 = message.blueStrip2,
                                    //            offerCategory = offer.offerCategory,
                                    //            categoryName = message.categoryName,
                                    //            offerName = offer.offerName,
                                    //            offerStartDate = offer.offerStartDate,
                                    //            offerEndDate = offer.offerEndDate,
                                    //            planPriceDiscounted = message.planPriceDiscounted,
                                    //            planPriceOriginal = message.planPriceOriginal,
                                    //            bonusAllowanceDataSocialData = message.bonusAllowanceDataSocialData,
                                    //            bonusAllowanceMin = message.bonusAllowanceMin,
                                    //            bonusValidity = message.bonusValidity,
                                    //            bonusContentDescription = message.bonusContentDescription,
                                    //            planIdEventId = message.planIdEventId,
                                    //            blueStripIconsUrl1 = message.blueStripIconsUrl1,
                                    //            blueStripIconsUrl2 = message.blueStripIconsUrl2,
                                    //            navigationId5 = message.navigationId5
                                    //        }
                                    //    };
                                    //    Results.ListOfAds.Add(duplicateAd);
                                    //}
                                }
                            }
                        }
                        promotion = null;
                        if (ad.PromotionId != null && ad.PromoNature != "Platro")
                        {
                            ESimDetails SimTypeDetail = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == number.ID && x.IsValid == true);
                            System.Collections.Generic.Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
                            if (SimTypeDetail != null)
                            {
                                promotionDetails = new Dictionary<string, string> { { "SimType", SimTypeDetail.IsESIM == true ? "eSim" : "Normal" } };
                            }
                            try
                            {
                                if (ad.PromoNature == "CVM" || ((AllowMultipleRedeemed || !HavePromocode) && ad.PromoNature == CVM5GPromoNature))
                                {
                                    if (_promotionDetails != null && _promotionDetails.Count() > 0)
                                    {
                                        foreach (var promodDetails in _promotionDetails)
                                        {
                                            promotion = promodDetails.PromotionBenefit;

                                            if (promotion != null && promotion.PromotionId == ad.PromotionId.Value && ad.PluginCode == promotion.PluginCode && promotion.IsAllowed)
                                            {
                                                break;

                                            }
                                            else
                                            {
                                                promotion = null;
                                                continue;
                                            }



                                        }
                                    }
                                }
                                else if (!string.IsNullOrEmpty(ad.PromoNature) && ad.PromoNature.Replace(" ", "") == "Warba")
                                {
                                    if (promoForLater != null && promoForLater.Count > 0)
                                    {
                                        foreach (var _promo in promoForLater)
                                        {
                                            var promoDetails = promocode.FirstOrDefault(x => x.ID == _promo.PromoCodeID);

                                            if (promoDetails != null && promoDetails.PluginCode == ad.PluginCode && promoDetails.PromoID == ad.PromotionId)
                                            {
                                                using (PromotionService.PromotionServiceClient POclient = new PromotionService.PromotionServiceClient())
                                                {
                                                    /*PromotionService.PromotionBenefit*/
                                                    promotion = POclient.GetPromotionDetails(productCode, ad.PromotionId ?? 0, ad.PluginCode).PromotionBenefit;

                                                }
                                            }
                                            else
                                                continue;
                                        }

                                    }

                                }
                                else if (ad.PromoNature != CVM5GPromoNature)
                                {

                                    using (new OperationContextScope(client.InnerChannel))
                                    {
                                        OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                        promotion = client.EvaluatePromotion(productCode, ad.PromotionId.Value, ad.PluginCode, MSISDN, serviceId.ToArray(), promotionDetails);
                                    }
                                }

                                if (promotion == null || (promotion != null && !promotion.IsAllowed))
                                    continue;

                            }
                            catch (Exception)
                            {
                                continue;
                            }
                        }
                        string ParamsValue = ConfigurationManager.AppSettings["CVMProAdsParamsValue"];
                        if (ad.ProAdsParams.Any(x => x.ParamValue == ParamsValue))
                        {
                            using (POPlanServices POPlanServicesclient = new POPlanServices())
                            {
                                currents = POPlanServicesclient.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                                {
                                    string PlansIDs = "";
                                    foreach (var current in currents.CustomerServices)
                                    {
                                        if (current.ServiceStatus == eSubscriptionStatus.Failed && current.ServiceChargingType == eServiceChargingType.RenewableBundle)
                                        {
                                            HasFailedPlan = true;
                                            PlansIDs += current.CurrentServiceID.ToString() + ",";
                                        }
                                    }
                                    if (HasFailedPlan)
                                    {
                                        NextRenewalParams.Add(ad.ProAdsParams.FirstOrDefault(x => x.ProAdID == ad.ID).ParamKey, PlansIDs.TrimEnd(','));
                                        GetAdS oGetAdS = new GetAdS();

                                        oGetAdS.UID = ad.ID;
                                        oGetAdS.Action = ad.Action;
                                        oGetAdS.Extras = NextRenewalParams;
                                        if (promotion != null && promotion.PromotionDTO != null)
                                            oGetAdS.DTO = promotion.PromotionDTO.Value;
                                        Results.ListOfAds.Add(oGetAdS);
                                    }
                                }
                            }
                        }
                        else if (ad.Action != "CVMOfferDetailsPopUp")
                        {
                            if ((ad.Action == "PlanPause" || ad.Action == "DataShare") && CurrentsServices != null && ((CurrentsServices.SuspensionDetails != null && CurrentsServices.SuspensionDetails.Status == "Active") || (CurrentsServices.CustomerServices.Any(x => x.ServiceChargingType == eServiceChargingType.PAYG)) || CurrentsServices.IsHibernateRequested || CurrentsServices.CustomerServices.Any(x => x.ServiceStatus == eSubscriptionStatus.Failed)))
                            {
                                continue;
                            }

                            if ((ad.Action == "DataShare" && CurrentsServices != null && CurrentsServices.CustomerServices.Any(x => x.ServiceChargingType == eServiceChargingType.PAYG)))
                            {
                                continue;
                            }
                            string TwtDTO = "";

                            if (ad.Action == "DynamicTWT" || ad.Action == "DynamicTWTAction")
                            {
                                if (!IsEligibleForTWT)
                                    continue;
                                string DTO = GetTWTDTO(MSISDN);
                                if (string.IsNullOrEmpty(DTO))
                                    continue;
                                else
                                    TwtDTO = DTO;
                            }
                            if (ad.Action == "TWT" && !IsEligibleForTWT)
                            {
                                //if (!IsEligibleForTWT || !GetTWTeligibility(MSISDN))
                                //{
                                continue;
                                //}
                            }


                            if (ad.PromoNature == "Platro")
                            {
                                int[] Serviceid = new int[0];
                                PromotionBenefit results = new PromotionService.PromotionBenefit();
                                using (PromotionService.PromotionServiceClient promoClient = new PromotionService.PromotionServiceClient())
                                {
                                    results = promoClient.HasPromotion(Convert.ToInt16(number.ProductCode), ad.PromotionId ?? 0, ad.PluginCode, MSISDN, Serviceid, null);
                                    if (results == null || results.ExtraPromotionDetails==null)
                                    {
                                        continue;
                                    }

                                }
                            }



                            Params = new Dictionary<string, string>();
                            foreach (ProAdsParams Param in ad.ProAdsParams)
                            {
                                Params.Add(Param.ParamKey, Param.ParamValue);
                            }

                            GetAdS _listOfAds = new GetAdS();

                            _listOfAds.UID = ad.ID;
                            _listOfAds.Action = ad.Action;
                            _listOfAds.Extras = Params;
                            if ((ad.Action == "DynamicTWT" || ad.Action == "DynamicTWTAction") && IsDynamicTWT)
                                _listOfAds.DTO = TwtDTO;
                            if (promotion != null && promotion.PromotionDTO != null)
                            {
                                if (!string.IsNullOrEmpty(ad.PromoNature) && ad.PromoNature.Replace(" ", "") == "Warba" && (promotion.PromotionDTO.Type == "VanityPercentDiscount" || promotion.PromotionDTO.Type == "PercentDiscount"))
                                    _listOfAds.DTO = promotion.PromotionDTO.Value + "%";

                                else
                                    _listOfAds.DTO = promotion.PromotionDTO.Value;
                            }

                            //if (promotion != null && promotion.PromotionDTO != null)
                            //    _listOfAds.DTO = promotion.PromotionDTO.Value;

                            Results.ListOfAds.Add(_listOfAds);
                        }
                    }
                    //}
                }


            }

            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Results;

        }
        public int GetProductCodeByRegId(int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (registration != null && registration.ProductCode != null)
                    return Convert.ToInt32(registration.ProductCode);
                else
                    return 1;
            }
        }


        string GetTWTDTO(string msisdn)
        {
            string language = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";

            GetTWTBannerRequest oGetTWTBannerRequest = new GetTWTBannerRequest()
            {
                msisdn = msisdn,
                transactionID = Guid.NewGuid().ToString(),
                transactionTimestamp = GetTimestamp(DateTime.Now),
                language = language
            };
            var client = new RestClient($"{_TWTbaseAddress}api/v1/twt/getBanner");
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(TWTUserNameAndPassword)));
            request.AddJsonBody(oGetTWTBannerRequest);
            //request.AddParameter(JsonConvert.SerializeObject(oGetWPUrlRequest), ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                if (!string.IsNullOrEmpty(response.Content))
                {
                    return response.Content;

                }
                else
                {
                    Core.Logs.Logs.IntegrationError("TWTgetBanner", "TWT Response: " + response.StatusCode);
                    return "";
                }
            }
            else
            {
                Core.Logs.Logs.IntegrationError("TWTgetBanner", "TWT Response: " + response.StatusCode);
                return "";
            }
        }

        public bool GetTWTeligibility(string msisdn)
        {
            var client = new RestClient(string.Format(TWTeligibilityService, msisdn));
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(TWTUserNameAndPassword)));
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var statusCode = JsonConvert.DeserializeObject<dynamic>(response.Content).statusCode;
                if (statusCode == 0)
                {
                    Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
                    return JsonConvert.DeserializeObject<dynamic>(response.Content).eligibleForGame;
                }
                else
                {
                    Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
                    return false;
                }
            }
            else
            {
                Core.Logs.Logs.IntegrationError("GetTWTeligibility", "TWT Response: " + response.Content);
                return false;
            }

        }

        public static String GetTimestamp(DateTime value)
        {
            return value.ToString("yyyyMMddHHmmssffff");
        }
    }
}
