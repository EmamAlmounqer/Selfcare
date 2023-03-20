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

namespace LP.WSC.Micro.Ads.v2.API
{
    public class AdsOperation : OperationBase
    {
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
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

        public GetListOfAdSResponse GetAds(string MSISDN)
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

                List<int> consumedAds = db.CustomerAdsConsumption.Where(conAds => conAds.RegID == RegId && conAds.BookedNumberID == number.ID).Select(p => p.ProAdID).ToList();
                List<PromotionalAds> ads = db.PromotionalAds.Include("ProAdsParams").Where(p => p.EndDate > DateTime.Now & p.StartDate <= DateTime.Now && !consumedAds.Contains(p.ID) && p.Brand == brand).OrderByDescending(p => p.ID).ToList();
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
                //-----------------------------------------------------------------------------------------------
                using (POPlanServices POclient = new POPlanServices())
                {
                    CurrentsServices = POclient.GetCustomerSubscriptionInfo(MSISDN, out SREresultCode);
                    serviceId = CurrentsServices.CustomerServices.Where(y => y.ServiceChargingType == eServiceChargingType.RenewableBundle).Select(x => x.CurrentServiceID).ToList();
                }
                if (ads != null && ads.Count >= 1)
                {
                    foreach (PromotionalAds ad in ads)
                    {
                        if (ad.PromotionId != null)
                        {
                            ESimDetails SimTypeDetail = db.ESimDetails.FirstOrDefault(x => x.BookedNumberID == number.ID && x.IsValid == true);
                            System.Collections.Generic.Dictionary<string, string> promotionDetails = new Dictionary<string, string>();
                            if (SimTypeDetail != null)
                            {
                                promotionDetails = new Dictionary<string, string> { { "SimType", SimTypeDetail.IsESIM == true ? "eSim" : "Normal" } };
                            }
                            try
                            {
                                using (new OperationContextScope(client.InnerChannel))
                                {
                                    OperationContext.Current.OutgoingMessageHeaders.Add(MessageHeader.CreateHeader("Source", "http://tempuri.org", "SC"));
                                    promotion = client.EvaluatePromotion(productCode, ad.PromotionId.Value, ad.PluginCode, MSISDN, serviceId.ToArray(), promotionDetails);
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

                                        Results.ListOfAds.Add(oGetAdS);
                                    }
                                }
                            }
                        }
                        else if(ad.ID == 18 || ad.ID == 17)
                        {
                            Params = new Dictionary<string, string>();
                            foreach (ProAdsParams Param in ad.ProAdsParams)
                            {
                                Params.Add(Param.ParamKey, Param.ParamValue);
                            }
                            GetAdS _listOfAds = new GetAdS();

                            _listOfAds.UID = ad.ID;
                            _listOfAds.Action = ad.Action;
                            _listOfAds.Extras = Params;
                            _listOfAds.DTO = "{\"ID\":342,\"Type\":\"Promotion\",\"Unit\":\"BYTES\",\"Value\":10000,\"Duration\":30.0,\"planId\":576,792}";

                            Results.ListOfAds.Add(_listOfAds);
                        }
                        else
                        {
                            Params = new Dictionary<string, string>();
                            foreach (ProAdsParams Param in ad.ProAdsParams)
                            {
                                Params.Add(Param.ParamKey, Param.ParamValue);
                            }
                            GetAdS _listOfAds = new GetAdS();

                            _listOfAds.UID = ad.ID;
                            _listOfAds.Action = ad.Action;
                            _listOfAds.Extras = Params;
                            _listOfAds.DTO = "{\"ID\":342,\"Type\":\"Promotion\",\"Unit\":\"BYTES\",\"Value\":10000,\"Duration\":30.0,\"planId\":576,792}";

                            Results.ListOfAds.Add(_listOfAds);
                        }
                    }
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
    }
}
