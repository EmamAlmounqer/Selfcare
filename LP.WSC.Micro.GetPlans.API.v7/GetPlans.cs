using LP.Utilities;
using LP.WSC.Core.ActvationService;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.PelatroIntergration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.PricingServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.NobillCommunicator;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Filters;
using static LP.WSC.Core.General.TransformFeatures;


namespace LP.WSC.Micro.GetPlans.API.V7
{
    public class GetPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private bool AggregateFreePlanPromotionWithNextRenew = Convert.ToBoolean(ConfigurationManager.AppSettings["AggregateFreePlanPromotionWithNextRenew"]);
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string Validity = ConfigurationManager.AppSettings.Get("Validity");
        private string ServiceType = ConfigurationManager.AppSettings.Get("ServiceType");
        private string IsLastRenewalFailed = ConfigurationManager.AppSettings.Get("IsLastRenewalFailed");
        private string IsEligibleOffer = ConfigurationManager.AppSettings.Get("IsEligibleOffer");
        private int ShowRecommendedPlansInDays = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ShowRecommendedPlansInDays") ?? "3");
        private List<int> ServiceIdToExcluded = ConfigurationManager.AppSettings.Get("ServiceIdToExcluded").Split(',').Select(Int32.Parse).ToList();
        private List<int> UpSellingBoosterIds = ConfigurationManager.AppSettings.Get("UpSellingBoosterIds").ToIntegerList();
        private string ServiceTypeID = ConfigurationManager.AppSettings.Get("ServiceTypeID");
        private string PlanVanityIDs = ConfigurationManager.AppSettings.Get("PlanVanityIDs");
        private int DoubleDataID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DoubleDataID"));
        private int BoostreDoubleID = Convert.ToInt32(ConfigurationManager.AppSettings.Get("BoostreDoubleID"));
        private List<int> ServiceIdToExcludedPlanVanityIDs = ConfigurationManager.AppSettings.Get("ServiceIdToExcludedPlanVanityIDs").ToIntegerList();
        private bool IsApplicableForDoubleData = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsApplicableForDoubleData"));
        private static List<string> ServiceChargingTypeList = ConfigurationManager.AppSettings["ServiceChargingTypeList"]?.Split(',').ToList();
        private bool AggregateRoamingVoiceServices = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("AggregateRoamingVoiceServices"));
        private bool IsKSA = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsKSA"));
        private bool IsKWT = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsKWT"));
        private bool EnableOnNet = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableOnNet"));
        private List<int> ContentServicesId = ConfigurationManager.AppSettings.Get("ContentServicesId").ToIntegerList();
        private string SRE_PromotionClass = ConfigurationManager.AppSettings["SRE_PromotionClass"];
        private string FriendiCommitment = ConfigurationManager.AppSettings["FriendiCommitment"];
        private bool EnableRenewableBundle = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableRenewableBundle"));

        private bool DisableAllowChangePlan = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["DisableAllowChangePlan"]);
        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private bool EnableNewPoService = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableNewPoService"]);
        private bool IsKuwait = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKuwait"]);
        private string StreamingServiceAddOn = ConfigurationManager.AppSettings["StreamingServiceAddOn"];
        private string SmartBundlePluginCode = ConfigurationManager.AppSettings["SmartBundlePluginCode"];
        private string PromotionContentPromotionClass = ConfigurationManager.AppSettings["PromotionContentPromotionClass"];
        private static List<string> _PostPaidProductCode = ConfigurationManager.AppSettings["PostPaidProductCode"].ToStringList();

        private int _CanBoostPercentage = Convert.ToInt32(ConfigurationManager.AppSettings.Get("CanBoostPercentage"));
        private int _EnablePAYGPercentage = Convert.ToInt32(ConfigurationManager.AppSettings.Get("EnablePAYGPercentage"));

        private int _UpgraegeplanPercentage = Convert.ToInt32(ConfigurationManager.AppSettings.Get("UpgraegeplanPercentage"));
        private int _DaysofDowngraegeplan = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DaysofDowngraegeplan"));
        private int _DowngeplanPercentage = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DowngeplanPercentage"));

        private static List<string> SocialChannelsForPostpaid = ConfigurationManager.AppSettings["SocialChannelsForPostpaid"]?.Split(',').ToList();
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();
        private static List<string> GCCzones = ConfigurationManager.AppSettings["GCCzones"]?.Split(',').ToList();
        private string _MvivabaseUrl = System.Configuration.ConfigurationManager.AppSettings["MvivabaseUrl"];
        private string TestNumber = System.Configuration.ConfigurationManager.AppSettings["TestNumber"];
        private string _offerCategory = System.Configuration.ConfigurationManager.AppSettings["offerCategory"];
        private string _channel_name = System.Configuration.ConfigurationManager.AppSettings["channel_name"];
        private bool EnableTestNumber = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableTestNumber"] ?? "false");
        private List<int> PAYGIds = System.Configuration.ConfigurationManager.AppSettings["PAYGIds"].ToIntegerList();
        private static List<string> DiscountsPromotionClass = ConfigurationManager.AppSettings["DiscountsPromotionClass"]?.Split(',').ToList();

        /// <summary>
        /// Get Package Price
        /// </summary>
        /// <param name="subscriptionTypeIDs"></param>
        /// <param name="MSISDN"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>

      
        /// <summary>
        /// Get Activated Number
        /// </summary>
        /// <param name="regId"></param>
        /// <returns></returns>
        private string GetActivatedNumber(int regId)
        {
            string activatednumber = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (bookednumber != null)
                {
                    activatednumber = bookednumber.BookedNumber;
                }
            }
            return activatednumber;
        }
        #region---------UnitMaping-------------
        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);//Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(milliseconds).TotalSeconds));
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
        #endregion------------------------------

        public PurchasablePlan GetUpSellingBooster(string MSISDN, int regId, out int code)
        {
            PurchasablePlan plan = null;
            List<Service> service = new List<Service>();
            ResultCode resultCode;
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (POPlanServices Client = new POPlanServices())
                {
                    service = Client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.Booster }, ProductCode = Client.GetProductCode(regId) }, out resultCode);
                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {

                    foreach (var item in service.Where(p => p.Id == UpSellingBoosterIds[0]))
                    {
                        plan = new PurchasablePlan()
                        {
                            ID = item.Id,
                            Name = item.Name,
                            Price = (int)item.Cost,
                            Type = ((int)item.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)item.ServiceType).Name.ToString() : item.ServiceType.ToString()),
                            Unit = UnitMaping(item.Unit),
                            Validity = item.DurationInDays.ToString(),
                            Value = GetSizeType(item.InitialValue).Size
                        };
                        break;
                    }

                }
                code = 0;
                return plan;
            }
        }

        public List<availablePacks> AvailablePacks(string MSISDN, string producCodes, string ServiceTypes, int packType, string filter, string sort, int regId, bool IsEligibleForMviva, out string responseCode)
        {
            LP.WSC.Micro.DataContract.GetPlans.Services Services = new LP.WSC.Micro.DataContract.GetPlans.Services();
            List<availablePacks> AvailablePacks = new List<availablePacks>();
            List<Core.POPlanServices.PlanPrice> packagePriceTables = new List<Core.POPlanServices.PlanPrice>();
            var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
            string MVIVAOffersResponse = "";
            List<PromotionRequest> Promotions = new List<PromotionRequest>();
            List<PackagePromotion> Promotion = null;
            string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
            responseCode = "0";

            List<PredefinedPlan> PredefinedPlanService = null;
            ResultCode resultCode;
            List<Service> AvailableService = null;
            int Channel = 1;
            if (string.IsNullOrEmpty(ServiceTypes) || ServiceTypes.StartsWith(",") || !(Regex.Match(ServiceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(ServiceTypes.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return AvailablePacks;
            }
            List<int> ListIDs = ServiceTypes.ToIntegerList();

            if (ListIDs.Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA) || ListIDs.Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL))
            {
                ListIDs.Add((int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL);
                ListIDs.Add((int)LP.WSC.Core.Utilites.PlanType.DATA);
            }
            ListIDs = ListIDs.Distinct().ToList();

            using (WSCEntities db = new WSCEntities())
            {
                if (MSISDN != null)
                {
                    Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (NumberDetails != null && NumberDetails.BookingStatus == 1)
                    {
                        if (IsEligibleForMviva)
                        {
                            int nReponseCode = 0;
                            var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, "", APPlanguage, out nReponseCode);
                            if (mVivaOffersReponse == null)
                                MVIVAOffersResponse = string.Empty;
                            else
                                MVIVAOffersResponse = mVivaOffersReponse.Content;
                        }
                        Channel = 4;
                    }
                    else
                    {
                        Channel = 1;
                    }

                }
                Dictionary<string, string> Filter = new Dictionary<string, string>();
                if (filter == "hot_offers")
                    filter = ServiceFilter.HotOffers.ToString();
                if (filter == "best_value")
                    filter = ServiceFilter.BestValue.ToString();
                if (filter == "best_seller")
                    filter = ServiceFilter.BestSellers.ToString();

                Filter["Category"] = filter;
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
                using (POPlanServices client = new POPlanServices())
                {
                    int productCodes = Convert.ToInt16(producCodes);

                    ResultCode ResultCode;
                    Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                    int productCodeForCountriesWithOperator = string.IsNullOrWhiteSpace(MSISDN) ? productCodes : int.Parse(NumberDetails.ProductCode);
                    var CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, productCodeForCountriesWithOperator, out ResultCode);
                    var ProdcutCodes = client.GetProductsByCategory(FriendiCommitment);
                    if (filter != null)
                    {

                        if (IsKSA || EnableOnNet)
                        {
                            packagePriceTables = client.GetAllPackagePriceListByCustomer(productCodes, true, MSISDN, out resultCode);
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter }, out resultCode);
                            if (productCodes == 5 || ProdcutCodes.Any(x => x.ProductId == productCodes))
                            {
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            }
                            else
                            {
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                            }
                            //AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle }, Filters = Filter }, out resultCode);
                        }
                        else
                        {
                            //if (MSISDN != null)
                            //    packagePriceTables = client.GetPackagePriceListByCustomer(productCodes, MSISDN, out resultCode);
                            //else

                            packagePriceTables = client.GetAllPackagePriceListByCustomer(productCodes, true, MSISDN, out resultCode);
                            if (!string.IsNullOrEmpty(MSISDN))
                            {
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter, PackageTypeID = 7, MSISDN = MSISDN }, out resultCode);
                                if (productCodes == 5 || ProdcutCodes.Any(x => x.ProductId == productCodes))
                                {
                                    if (EnableRenewableBundle)
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                    else if (IsKWT)
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                    else // requsted by bahaa for KWT
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable, eServiceChargingType.NonRenewableBundle } }, out resultCode);
                                }
                                else
                                {
                                    AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, MSISDN = MSISDN }, out resultCode);
                                }

                            }
                            else
                            {
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter, PackageTypeID = 7 }, out resultCode);
                                if (productCodes == 5 || ProdcutCodes.Any(x => x.ProductId == productCodes))
                                {
                                    if (EnableRenewableBundle)
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, MSISDN = MSISDN, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                    else if (IsKWT)
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, MSISDN = MSISDN, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                    else
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, MSISDN = MSISDN, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);

                                }
                                else
                                {
                                    AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, MSISDN = MSISDN }, out resultCode);
                                }

                            }

                        }

                    }
                    else
                    {



                        if (IsKSA || EnableOnNet)
                        {
                            packagePriceTables = client.GetAllPackagePriceListByCustomer(productCodes, true, MSISDN, out resultCode);
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel }, out resultCode);

                            if (productCodes == 5 || ProdcutCodes.Any(x => x.ProductId == productCodes))
                            {
                                if (EnableRenewableBundle)
                                    AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                else if (IsKWT)
                                    AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                else
                                    AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            }
                            else
                            {
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                            }
                            //AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        }
                        else
                        {
                            //if (MSISDN != null)
                            //    packagePriceTables = client.GetPackagePriceListByCustomer(productCodes, MSISDN, out resultCode);
                            //else
                            packagePriceTables = client.GetAllPackagePriceListByCustomer(productCodes, true, MSISDN, out resultCode);
                            if (!string.IsNullOrEmpty(MSISDN))
                            {


                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter, PackageTypeID = 7, MSISDN = MSISDN }, out resultCode);
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs/*, ProductCode = productCodes*/ }, out resultCode);

                                if (productCodes == 5 || ProdcutCodes.Any(x => x.ProductId == productCodes))
                                {
                                    if (EnableRenewableBundle)
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable }, ProductCode = productCodes }, out resultCode);
                                    else if (IsKWT)
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable }, ProductCode = productCodes }, out resultCode);
                                    else
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable }, ProductCode = productCodes }, out resultCode);

                                }
                                else
                                {
                                    AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes }, out resultCode);
                                }
                            }
                            else
                            {
                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter, PackageTypeID = 7 }, out resultCode); if (MSISDN != null)
                                    //AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, MSISDN = MSISDN }, out resultCode);
                                    if (productCodes == 5 || ProdcutCodes.Any(x => x.ProductId == productCodes))
                                    {
                                        if (EnableRenewableBundle)
                                            AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                        else if (IsKWT)
                                            AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                        else
                                            AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                    }
                                    else
                                    {
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, MSISDN = MSISDN }, out resultCode);
                                    }
                            }
                        }
                    }

                    //--------------------fill the PredefinedPlan -------------------------------------
                    if (packType == 0 || packType == (int)epackType.Mix)
                    {
                        foreach (var PredefinedPlan in PredefinedPlanService)
                        {
                            List<string> PacksCountries = new List<string>();
                            availablePacks pack = new availablePacks();
                            pack.Services = new List<DataContract.GetPlans.Services>();
                            pack.ContentServices = new List<SubscriptionPlanV2>();
                            SubscriptionPlanV2 SubscriptionContentService = new SubscriptionPlanV2();
                            SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                            foreach (var Service in PredefinedPlan.ServiceList)
                            {
                                LP.WSC.Micro.DataContract.GetPlans.Services services = new LP.WSC.Micro.DataContract.GetPlans.Services();

                                services.ID = Service.Id;
                                services.Name = Service.Name;
                                services.Price = Service.Cost;
                                services.Type = Service.ServiceType.ToString().Replace('_', '-');
                                services.PriceVATExc = Service.CostVATExc;
                                services.VATPercentage = Service.VATPercentage;
                                services.ValidityInDays = Service.DurationInDays;
                                services.Value = Service.InitialValue;
                                services.Unit = UnitMaping(Service.Unit);
                                services.CountryCode = Service.CountryCode;
                                services.IsEligible = Service.IsEnabled;
                                services.PausedRenewal = Service.ChargingType == eServiceChargingType.NonRenewableBundle;

                                if (Service.Zones != null && Service.Zones.Count > 0)
                                {
                                    bool isGCC = false;
                                    isGCC = Service.Zones.Any(x => GCCzones.Contains(x.Name));
                                    services.IsGCC = isGCC;
                                }
                                if (Service.ZoneIds != null && Service.ZoneIds.Count > 0)
                                {
                                    services.Countries = new List<string>();
                                    services.Zones = new List<string>();
                                    List<Core.ExternalProductAPIs.Country> CountriesAndZonesDetails = new List<Core.ExternalProductAPIs.Country>();
                                    foreach (int zone in Service.ZoneIds)
                                    {
                                        List<Core.ExternalProductAPIs.Country> CountriesAndZonesDetail = CountriesWithOperators.Where(x => x.ZoneIds.Contains(zone)).ToList();
                                        CountriesAndZonesDetails.AddRange(CountriesAndZonesDetail);

                                    }
                                    //services.Countries = CountriesWithOperators.Where(x => Service.ZoneIds==x.ZoneIds).Select(x => x.CountryCodeISO3).ToList();

                                    foreach (var Countrie in CountriesAndZonesDetails)
                                    {
                                        services.Countries.Add(Countrie.CountryCodeISO3);
                                        PacksCountries.Add(Countrie.CountryCodeISO3);
                                    }
                                    foreach (var Zones in CountriesAndZonesDetails)
                                    {
                                        services.Zones.Add(Zones.Zones.Select(x => x.Name).FirstOrDefault());
                                    }
                                    // Move "OMN" to the first position if it exists
                                    if (services.Countries.Contains("OMN"))
                                    {
                                        services.Countries.Remove("OMN"); // Remove "OMN" from its current position
                                        services.Countries.Insert(0, "OMN"); // Insert "OMN" at the first position
                                    }
                                    if (PacksCountries.Contains("OMN"))
                                    {
                                        PacksCountries.Remove("OMN"); // Remove "OMN" from its current position
                                        PacksCountries.Insert(0, "OMN"); // Insert "OMN" at the first position
                                    }

                                }
                                if (Service.QuotaInfo != null)
                                {
                                    services.QuotaInfo = new DataContract.GetPlans.QuotaInfo()
                                    {
                                        Frequency = Service.QuotaInfo.Frequency,
                                        Limit = Service.QuotaInfo.Limit,
                                    };
                                }

                                services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ChargingType);
                                services.TimeSegment = Service.TimeSegment.ToString();
                                //    pack.Services.Add(services);
                                var freePlan = AvailableService.FirstOrDefault(x => x.Promotions != null && x.Id == Convert.ToInt16(Service.Id));
                                if (freePlan != null)
                                {
                                    List<PlanDTO> freePlanService = freePlan.Promotions.Select(x => x.FreePlan).ToList();

                                    if (freePlanService != null)
                                    {
                                        foreach (var _freePlanService in freePlanService)
                                        {
                                            AddService(_freePlanService, AvailableService, pack);
                                        }
                                    }
                                }
                                else if (Service.SocialChannels != null && Service.SocialChannels.Count > 0 && Service.ServiceType.ToString() == "DATA_SOCIAL")
                                {
                                    services.SocialChannels = new List<SocialChannels>();
                                    foreach (var SocialChannel in Service.SocialChannels)
                                    {
                                        SocialChannels SChannel = new SocialChannels()
                                        {
                                            Code = SocialChannel.Code,
                                            IsLimited = SocialChannel.IsLimited
                                        };
                                        services.SocialChannels.Add(SChannel);
                                    }

                                }
                                pack.Services.Add(services);


                            }
                            if (PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.Promotions != null)
                            {
                                foreach (PromotionBenefit Promo in PredefinedPlan.PlanPrice.Promotions)
                                {
                                    if (Promo.FreePlan != null)
                                    {
                                        Service freeService = AvailableService.FirstOrDefault(x => x.Promotions != null && x.Id == Promo.FreePlan.ID);
                                        if (freeService != null && Promo.FreePlan.PromotionClass == StreamingServiceAddOn)
                                        {
                                            SubscribedPlan subscribedPlan = new SubscribedPlan();
                                            subscribedPlan.Price = (float)freeService.Cost;
                                            subscribedPlan.Name = freeService.Name;
                                            subscribedPlan.ChargingType = Promo.FreePlan.PromotionClass;
                                            subscribedPlan.CountryCode = freeService.CountryCode;
                                            subscribedPlan.ID = freeService.Id;
                                            subscribedPlan.isBooster = false;
                                            subscribedPlan.ExpiryDate = DateTime.Now.AddDays(freeService.DurationInDays).ToWSCFormat();
                                            subscribedPlan.PausedRenewal = false;
                                            subscribedPlan.PriceVATExc = freeService.CostVATExc;
                                            subscribedPlan.ZoneID = freeService.ZoneId ?? 0;
                                            subscribedPlan.Type = freeService.ServiceType.ToString().Replace('_', '-');
                                            subscribedPlan.Unit = UnitMaping(freeService.Unit);
                                            subscribedPlan.Validity = freeService.DurationInDays.ToString();
                                            subscribedPlan.VATPercentage = freeService.VATPercentage;
                                            subscribedPlan.Value = Promo.FreePlan.Value;
                                            subscribedPlan.IsChangeBase = false;
                                            subscribedPlan.Commitment = 1;
                                            SubscriptionContentService.ServiceType = freeService.ServiceType.ToString().Replace('_', '-');
                                            SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
                                            pack.ContentServices.Add(SubscriptionContentService); ;
                                        }
                                        else if (freeService != null)
                                        {
                                            AddFreeservices(freeService, Promo, AvailableService, pack);
                                        }
                                        else
                                        {
                                            var PromoService = client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { Promo.FreePlan.ID }, ProductCode = productCodes, MSISDN = MSISDN }, out resultCode);
                                            if (PromoService != null && PromoService.Count > 0)
                                            {
                                                AddFreeservices(PromoService.FirstOrDefault(), Promo, AvailableService, pack);
                                            }
                                        }
                                        if (Promo.FreePlan.Type == "PercentDiscount")
                                        {
                                            pack.AutoRenewDiscountPercentage = Promo.FreePlan.DiscountAmount;
                                        }
                                    }
                                    if (Promo.PluginCode == SmartBundlePluginCode && Promo.PromotionDTO != null && !IsKSA)
                                    {
                                        pack.AutoRenewDiscountPercentage = decimal.Parse(Promo.PromotionDTO.Value);
                                    }

                                }
                            }
                            if (PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.IsSmartBundle)
                            {
                                var PredefinedPlanIDs = PredefinedPlan.ServiceList.Select(x => x.Id).ToList();
                                pack.PausedRenewal = !client.CheckAutoRenewForLastSubscribtion(MSISDN, PredefinedPlanIDs, out resultCode);
                            }
                            else
                            {
                                pack.PausedRenewal = PredefinedPlan.ServiceList.Any(x => x.ChargingType == eServiceChargingType.NonRenewableBundle);
                            }

                            //pack.PausedRenewal = true;
                            pack.ID = PredefinedPlan.Id.ToString();
                            pack.Countries = PacksCountries.Distinct().ToList();
                            pack.PackageType = PredefinedPlan.PackageType;
                            pack.Price = PredefinedPlan.PlanPrice.NetCost;
                            pack.OriginalPrice = PredefinedPlan.PlanPrice.MonthlyNetCost;
                            pack.DiscountAmount = PredefinedPlan.PlanPrice.PromotionDiscountAmount;
                            pack.EligibleToAutoRenew = (PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.IsSmartBundle);
                            if (pack.EligibleToAutoRenew && !IsKSA)
                            {
                                if (PredefinedPlan.PlanPrice.Promotions.Count > 0 && PredefinedPlan.PlanPrice.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode) != null)
                                    pack.AutoRenewDiscountPercentage = decimal.Parse(PredefinedPlan.PlanPrice.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                            }
                            pack.ValidityInDays = PredefinedPlan.ServiceList.Select(x => x.DurationInDays).FirstOrDefault();
                            pack.ExpiryDate = PredefinedPlan.Validity.ToWSCFormat();
                            pack.ChargingType = PredefinedPlan.ServiceList.Select(x => x.ChargingType).FirstOrDefault().ToString();
                            pack.Weight = PredefinedPlan.ServiceList.Select(x => x.Weight).FirstOrDefault();
                            pack.packCode = "Mix" + "_" + PredefinedPlan.PredefinedPlanNameEn;
                            pack.IsEligible = PredefinedPlan.ServiceList.Select(x => x.IsEnabled).FirstOrDefault();
                            if (PredefinedPlan.PlanPrice?.PriceDetails == null)
                            {
                                pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = PredefinedPlan.PlanPrice.NetCost } };
                                if (PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount > 0)
                                {
                                    //pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = PredefinedPlan.PlanPrice.NetCost+ PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount } };
                                    pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount });
                                }
                            }
                            else
                            {
                                pack.PriceDetails = PredefinedPlan.PlanPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                if (PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount > 0)
                                {
                                    //pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = PredefinedPlan.PlanPrice.NetCost + PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount } };
                                    pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount });
                                }
                            }
                            pack.Services = pack.Services.OrderBy(x => x.Weight).ToList();
                            //var Ids = PredefinedPlan.ServiceList.Select(x => x.Id).ToList();
                            string Ids = string.Join(",", PredefinedPlan.ServiceList.Select(x => x.Id).ToList());
                            if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                            {
                                string FilterResponse = FilterMVIVAOffers(MVIVAOffersResponse, Ids);
                                AddCVMBonuses(FilterResponse, pack);
                            }
                            Promotion = new List<PackagePromotion>();

                            if (PredefinedPlan.PlanPrice.Promotions != null && PredefinedPlan.PlanPrice.Promotions.Count > 0)
                            {

                                PredefinedPlan.PlanPrice.Promotions.ForEach(p =>
                                {
                                    if (p.IsAllowed && p.PromotionDTO != null)
                                    {
                                        Promotion.Add(new PackagePromotion()
                                        {
                                            Type = p.PromotionDTO?.Type,
                                            Value = p.PromotionDTO?.Value == null ? null : p.PromotionDTO.Value.Replace("_", "-"),
                                            PromotionCode = p.PromotionId + "_" + p.PluginCode,
                                            IsMetrics = p.FreePlan?.IsMetrics ?? false,
                                            Validity = Convert.ToInt16(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "PromotionValidity" || x.Type == "PromotionValidity ")?.Value),
                                            ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0,
                                            CustomerPromotionDurationCurrentCycle = Convert.ToDecimal(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "CustomerPromotionDurationCurrentCycle")?.Value ?? "0"),
                                            RemainingCycleOfGetThirdFree = Convert.ToDecimal(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "RemainingCycleOfGetThirdFree")?.Value ?? "0")
                                        });
                                        if (Promotion != null && Promotion.Any(x => x.Type == "PercentDiscount") && pack.AutoRenewDiscountPercentage != 0)
                                        {
                                            if (DiscountsPromotionClass.Contains(p.FreePlan.PromotionClass))
                                            {
                                                if (p.FreePlan.IsCVM == true)
                                                    pack.AutoRenewDiscountPercentage = 0;
                                            }
                                            else
                                                pack.AutoRenewDiscountPercentage = 0;


                                        }
                                    }

                                });

                                pack.Promotions = Promotion;

                            }
                            AvailablePacks.Add(pack);
                        }
                    }

                    //------------------fill AvailableService------------------------------------------
                    if (packType == 0 || packType == (int)epackType.Single)
                    {
                        foreach (var availableService in AvailableService)
                        {
                            if (availableService.ChargingType != eServiceChargingType.Promotion)
                            {

                                List<string> PackCountries = new List<string>();
                                List<string> PackZones = new List<string>();

                                availablePacks pack = new availablePacks();
                                pack.Services = new List<DataContract.GetPlans.Services>();
                                pack.ContentServices = new List<SubscriptionPlanV2>();
                                SubscriptionPlanV2 SubscriptionContentService = new SubscriptionPlanV2();
                                SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                LP.WSC.Micro.DataContract.GetPlans.Services services = new LP.WSC.Micro.DataContract.GetPlans.Services();
                                services.ID = availableService.Id;
                                services.Name = availableService.Name;
                                services.Price = availableService.Cost;
                                services.Type = availableService.ServiceType.ToString().Replace('_', '-');
                                services.PriceVATExc = availableService.CostVATExc;
                                services.VATPercentage = availableService.VATPercentage;
                                services.ValidityInDays = availableService.DurationInDays;
                                services.Value = availableService.InitialValue;
                                services.Unit = UnitMaping(availableService.Unit);
                                services.CountryCode = availableService.CountryCode;
                                services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), availableService.ChargingType);
                                services.TimeSegment = availableService.TimeSegment.ToString();
                                services.IsEligible = availableService.IsEnabled;
                                services.PausedRenewal = availableService.ChargingType == eServiceChargingType.NonRenewableBundle;

                                if (availableService.PriceDetails == null || availableService.PriceDetails.Count == 0)
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                                }
                                else
                                {
                                    pack.PriceDetails = availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                }
                                if (availableService.QuotaInfo != null)
                                {
                                    services.QuotaInfo = new DataContract.GetPlans.QuotaInfo()
                                    {
                                        Frequency = availableService.QuotaInfo.Frequency,
                                        Limit = availableService.QuotaInfo.Limit,
                                    };
                                }
                                if (availableService.Zones != null && availableService.Zones.Count > 0)
                                {
                                    Services.IsGCC = availableService.Zones.Any(x => GCCzones.Contains(x.Name));
                                }
                                if (availableService.ZoneIds != null)
                                {
                                    services.Countries = new List<string>();
                                    services.Zones = new List<string>();
                                    string ISO3 = null;
                                    if (availableService.Zones != null && availableService.Zones.Count > 0)
                                    {
                                        Services.IsGCC = availableService.Zones.Any(x => GCCzones.Contains(x.Name));
                                    }
                                    foreach (int ZoneId in availableService.ZoneIds)
                                    {


                                        List<Core.ExternalProductAPIs.Country> CountriesAndZonesDetails = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId)).ToList();
                                        CountriesAndZonesDetails.AddRange(CountriesAndZonesDetails);
                                        //ISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).CountryCodeISO3;
                                        //Zone = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).Zones.Select(x=>x.Name).FirstOrDefault();

                                        foreach (var Countrie in CountriesAndZonesDetails)
                                        {
                                            services.Countries.Add(Countrie.CountryCodeISO3);
                                            PackCountries.Add(Countrie.CountryCodeISO3);
                                        }
                                        // Move "OMN" to the first position if it exists
                                        if (services.Countries.Contains("OMN"))
                                        {
                                            services.Countries.Remove("OMN"); // Remove "OMN" from its current position
                                            services.Countries.Insert(0, "OMN"); // Insert "OMN" at the first position
                                        }
                                        if (PackCountries.Contains("OMN"))
                                        {
                                            PackCountries.Remove("OMN"); // Remove "OMN" from its current position
                                            PackCountries.Insert(0, "OMN"); // Insert "OMN" at the first position
                                        }


                                        foreach (var Zones in CountriesAndZonesDetails)
                                        {
                                            services.Zones.Add(Zones.Zones.Select(x => x.Name).FirstOrDefault());
                                            PackZones.Add(Zones.Zones.Select(x => x.Name).FirstOrDefault());

                                        }
                                        //ISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneId)).CountryCodeISO3;
                                        //services.Countries.Add(ISO3);
                                        //PacksCountries.Add(ISO3);


                                    }

                                }
                                pack.Services.Add(services);
                                //------------------------------------Free plans -------------------------------------------------------------
                                Core.POPlanServices.PlanPrice freePlan = packagePriceTables.FirstOrDefault(x => x.Promotions != null && x.ServiceIds.Contains(availableService.Id));
                                if (freePlan != null)
                                {
                                    var freeContentPromotion = packagePriceTables.FirstOrDefault(x => x.ServiceIds.Contains(availableService.Id)).Promotions?.FirstOrDefault(x => x.FreePlan?.PromotionClass == PromotionContentPromotionClass);
                                    List<PlanDTO> freePlanService = freePlan.Promotions.Select(x => x.FreePlan).ToList();
                                    if (freePlanService != null)
                                    {
                                        foreach (var _freePlanServices in freePlanService)
                                        {
                                            bool IsAdded = false;
                                            foreach (var item in mappingList)
                                            {
                                                if (_freePlanServices.PromotionClass == item[0])
                                                {
                                                    if (_freePlanServices.PromotionClass == StreamingServiceAddOn)
                                                    {
                                                        AddContentService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = productCodes, MSISDN = MSISDN }, out resultCode), SubscriptionContentService, item[1]);
                                                        pack.ContentServices.Add(SubscriptionContentService);
                                                        IsAdded = true;
                                                    }
                                                    else
                                                    {
                                                        AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = productCodes, MSISDN = MSISDN }, out resultCode), pack, freeContentPromotion, item[1]);
                                                        IsAdded = true;
                                                    }
                                                }
                                            }
                                            if (!IsAdded)
                                                AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = productCodes, MSISDN = MSISDN }, out resultCode), pack, freeContentPromotion);
                                        }
                                    }
                                    if (freePlan.Promotions.Any(x => x.PluginCode == SmartBundlePluginCode) && !IsKSA)
                                    {
                                        pack.AutoRenewDiscountPercentage = Convert.ToDecimal(freePlan.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                                    }
                                }

                                var SmartBundle = packagePriceTables.FirstOrDefault(x => x.ServiceIds.Contains(availableService.Id));
                                var CVMDiscountPromotion = client.GetPackagePrice(new SubscribeRequest { ServiceIds = new List<int>() { availableService.Id }, CustomerInfo = new SRECustomerInfo { MSISDN = MSISDN, ProductCode = productCodes } }, true, out resultCode);
                                if (CVMDiscountPromotion != null && CVMDiscountPromotion.Promotions != null && CVMDiscountPromotion.Promotions.Count > 0)
                                {
                                    var DiscountPromotion = CVMDiscountPromotion.Promotions.FirstOrDefault(x => x.FreePlan?.Type == "PercentDiscount");
                                    if (DiscountPromotion != null && DiscountPromotion.FreePlan != null)
                                        pack.AutoRenewDiscountPercentage = DiscountPromotion.FreePlan?.DiscountAmount ?? 0;
                                }

                                //-------------------------s--------------------------------------------------------------------------------------------------------
                                // pack.Services.Add(services);
                                //pack.PausedRenewal = true;
                                pack.ID = availableService.Id.ToString();
                                pack.Countries = PackCountries.Distinct().ToList();
                                pack.Zones = PackZones.Distinct().ToList();
                                pack.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                                pack.Price = freePlan != null ? freePlan.NetCost : availableService.Cost;
                                pack.OriginalPrice = freePlan != null ? freePlan.MonthlyNetCost : availableService.Cost;
                                pack.DiscountAmount = freePlan != null ? freePlan.PromotionDiscountAmount : 0;
                                pack.EligibleToAutoRenew = (SmartBundle != null && SmartBundle.IsSmartBundle);
                                if (pack.EligibleToAutoRenew && !IsKSA)
                                {
                                    if (availableService.Promotions.Count > 0 && SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode) != null)
                                        pack.AutoRenewDiscountPercentage = decimal.Parse(SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                                }
                                if ((freePlan != null && freePlan.IsSmartBundle) || pack.AutoRenewDiscountPercentage > 0)
                                {
                                    pack.PausedRenewal = !client.CheckAutoRenewForLastSubscribtion(MSISDN, new List<int>() { availableService.Id }, out resultCode);
                                }
                                else
                                {
                                    pack.PausedRenewal = availableService.ChargingType == eServiceChargingType.NonRenewableBundle;
                                }
                                pack.ValidityInDays = availableService.DurationInDays;
                                pack.ChargingType = availableService.ChargingType.ToString();
                                pack.packCode = "Single" + "_" + availableService.Id;
                                pack.IsEligible = availableService.IsEnabled;
                                pack.Weight = availableService.Weight;
                                if (pack.EligibleToAutoRenew)
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                                    pack.PriceDetails = SmartBundle.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                    if (freePlan != null && freePlan.PromotionDiscountAmount > 0)
                                    {
                                        pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = freePlan.PromotionDiscountAmount });
                                    }
                                }
                                else if (availableService.PriceDetails == null || availableService.PriceDetails.Count == 0)
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                                    if (freePlan != null && freePlan.PromotionDiscountAmount > 0)
                                    {
                                        //pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost + freePlan.PromotionDiscountAmount } };
                                        pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = freePlan.PromotionDiscountAmount });
                                    }
                                }
                                else
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                                    pack.PriceDetails = availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                    if (freePlan != null && freePlan.PromotionDiscountAmount > 0)
                                    {
                                        //pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost + freePlan.PromotionDiscountAmount } };
                                        pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = freePlan.PromotionDiscountAmount });
                                    }
                                }
                                pack.Services = pack.Services.OrderBy(x => x.Weight).ToList();
                                pack.Services = pack.Services.OrderBy(x => x.Weight).ToList();
                                if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                                {
                                    string FilterResponse = FilterMVIVAOffers(MVIVAOffersResponse, availableService.Id.ToString());
                                    AddCVMBonuses(FilterResponse, pack);
                                }
                                AvailablePacks.Add(pack);
                            }
                        }
                    }

                    if (sort != null && sort != string.Empty)
                    {
                        List<availablePacks> SortAvailablePacks = new List<availablePacks>();



                        if (sort == esort.price_desc.ToString())
                            SortAvailablePacks = AvailablePacks.OrderByDescending(x => x.Price).ToList();



                        if (sort == esort.price_asc.ToString())
                            SortAvailablePacks = AvailablePacks.OrderBy(x => x.Price).ToList();



                        if (sort == esort.validity_asc.ToString())
                            SortAvailablePacks = AvailablePacks.OrderBy(x => x.ValidityInDays).ToList();



                        if (sort == esort.validity_desc.ToString())
                            SortAvailablePacks = AvailablePacks.OrderByDescending(x => x.ValidityInDays).ToList();


                        if (sort == esort.weight_desc.ToString())
                            SortAvailablePacks = AvailablePacks.OrderByDescending(x => x.Weight).ToList();



                        if (sort == esort.weight_asc.ToString())
                            SortAvailablePacks = AvailablePacks.OrderBy(x => x.Weight).ToList();


                        responseCode = "000";
                        return SortAvailablePacks;



                    }

                }
                responseCode = "000";
                return AvailablePacks;
            }
        }
        public void AddService(PlanDTO _freePlanService, List<Service> AvailableService, availablePacks pack, PromotionBenefit promotionBenefit = null, string PromotionClass = "")
        {
            LP.WSC.Micro.DataContract.GetPlans.Services Freeservices = new LP.WSC.Micro.DataContract.GetPlans.Services();
            Freeservices.ID = _freePlanService.ID;
            Freeservices.Name = _freePlanService.GroupName;
            Freeservices.Price = 0;
            Freeservices.Type = _freePlanService.Type.ToString().Replace('_', '-');
            Freeservices.PriceVATExc = 0;
            Freeservices.VATPercentage = 0;
            Freeservices.ValidityInDays = _freePlanService.Duration;
            Freeservices.Value = Freeservices.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(_freePlanService.Value) / 100 : _freePlanService.Value;
            Freeservices.Unit = _freePlanService.Unit;
            Freeservices.PromotionCode = promotionBenefit != null && !string.IsNullOrEmpty(promotionBenefit.PluginCode) ? promotionBenefit.PromotionId + "_" + promotionBenefit.PluginCode : "";
            Freeservices.CountryCode = null;//_freePlanService.CountryCode;
                                            // add new change 
            Freeservices.ChargingType = !string.IsNullOrEmpty(PromotionClass) ? PromotionClass : eServiceChargingType.Promotion.ToString();//Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), _freePlanService.Type);
            Freeservices.TimeSegment = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID)?.TimeSegment.ToString() ?? null;
            var Service = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID);
            if (Service != null && Service.ServiceType.ToString() == "DATA_SOCIAL" && Service.SocialChannels != null)
            {
                Freeservices.SocialChannels = new List<SocialChannels>();
                foreach (var Channel in Service.SocialChannels)
                {
                    SocialChannels SChannel = new SocialChannels()
                    {
                        Code = Channel.Code,
                        IsLimited = Channel.IsLimited
                    };
                    Freeservices.SocialChannels.Add(SChannel);
                }
            }

            pack.Services.Add(Freeservices);
        }

        public void AddContentService(PlanDTO _freePlanService, List<Service> AvailableService, SubscriptionPlanV2 ContentServices, string PromotionClass = "")
        {
            SubscribedPlan subscribedPlan = new SubscribedPlan();
            subscribedPlan.Price = (float)AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID).Cost;
            subscribedPlan.Name = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID).Name;
            subscribedPlan.ChargingType = _freePlanService.PromotionClass;
            subscribedPlan.ID = _freePlanService.ID;
            subscribedPlan.isBooster = false;
            subscribedPlan.ExpiryDate = DateTime.Now.AddDays(_freePlanService.Duration).ToWSCFormat();
            subscribedPlan.PausedRenewal = false;
            subscribedPlan.PriceVATExc = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID).CostVATExc;
            subscribedPlan.Type = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID).ServiceType.ToString().Replace('_', '-');
            subscribedPlan.Unit = _freePlanService.Unit;
            subscribedPlan.Validity = _freePlanService.Duration.ToString();
            subscribedPlan.VATPercentage = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID).VATPercentage;
            subscribedPlan.Value = _freePlanService.Value;
            subscribedPlan.IsChangeBase = false;
            subscribedPlan.Commitment = 1;
            ContentServices.ServiceType = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID).ServiceType.ToString().Replace('_', '-');
            ContentServices.CurrentPlans.Add(subscribedPlan);
        }


        public List<AvailablePlansWithPackagesPricing> GetAvailablePlansByProductCodeAsync(string productCode, bool includeVanityPlan, int regId, string serviceTypes, string MSISDN, bool Is5G, bool isIncludePromotion, out string responseCode)
        {
            List<AvailablePlansWithPackagesPricing> AvailablePlansWithPackagesPricingList = new List<AvailablePlansWithPackagesPricing>();

            foreach (var item in productCode.ToIntegerList())
            {
                AvailablePlansWithPackagesPricingList.Add(GetAvailablePlansByProductCode(item, includeVanityPlan, regId, serviceTypes, MSISDN, Is5G, isIncludePromotion, out responseCode));
            }
            responseCode = "000";
            return AvailablePlansWithPackagesPricingList;
        }
        public AvailablePlansWithPackagesPricing GetAvailablePlansByProductCode(int productCode, bool includeVanityPlan, int regId, string serviceTypes, string MSISDN, bool Is5G, bool isIncludePromotion, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansWithPackagesPricing result = new AvailablePlansWithPackagesPricing();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            List<int> RecommendedPlans = new List<int>();
            DateTime PlanRecommendationDate = DateTime.MinValue;
            ResultCode resultCode;
            List<Core.POPlanServices.PlanPrice> packagePriceTables = new List<Core.POPlanServices.PlanPrice>();
            List<Service> AvailableService = null;
            List<Service> AvailableAngamiService = null;
            List<Service> AvailableSTARZPLAYService = null;
            List<Service> AvailableOSNService = null;
            List<Service> AvailableUFCService = null;
            List<Service> AvailableDiscoveryService = null;
            List<Service> AvailableBluTVService = null;
            bool ExtractStandAllownServesis = true;
            if (string.IsNullOrEmpty(serviceTypes) || serviceTypes.StartsWith(",") || !(Regex.Match(serviceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(serviceTypes.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return result;
            }
            List<int> ListIDs = serviceTypes.ToIntegerList();



            if (ListIDs.Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA) || ListIDs.Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL))
            {
                ListIDs.Add((int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL);
                ListIDs.Add((int)LP.WSC.Core.Utilites.PlanType.DATA);
            }
            ListIDs = ListIDs.Distinct().ToList();
            using (WSCEntities db = new WSCEntities())
            {
                POPlanServices POclient = new POPlanServices();
                var productDetails = POclient.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ProductId = productCode.ToString() });

                string _simType = "both";
                var eligiblityrules = productDetails.ProductAttributes.FirstOrDefault(x => x.Key.ToLower() == "eligiblityrules");
                if (eligiblityrules != null)
                {
                    _simType = eligiblityrules.Value.Replace("{\"SimType\":\"", "").Replace("\"}", "");
                    if (_simType == "ESim,physicalSim")
                        _simType = "both";
                }
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
                using (POPlanServices client = new POPlanServices())
                {
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;

                    if (!ListIDs.Contains((int)eServiceType.ANGHAMI) && !ListIDs.Contains((int)eServiceType.STARZPLAY) && !ListIDs.Contains((int)eServiceType.OSN) && !ListIDs.Contains((int)eServiceType.UFC) && !ListIDs.Contains((int)eServiceType.Discovery) && !ListIDs.Contains((int)eServiceType.BluTV))
                    {
                        if (productCode == 5)
                        {
                            AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle } }, out resultCode);
                        }
                        else
                        {
                            if (IsKuwait)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = null, ProductCode = productCode, ServiceChargingType = null }, out resultCode);
                            else
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        }
                        //AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                    }
                    else
                    {
                        LP.WSC.Core.POPlanServices.ContentSubscriptionStatus contentSubscriptionStatus = new LP.WSC.Core.POPlanServices.ContentSubscriptionStatus();
                        contentSubscriptionStatus = client.GetContentSubscriptionStatus(MSISDN, LP.WSC.Core.POPlanServices.eServiceType.ANGHAMI, out resultCode);
                        if (productCode == 5)
                        {
                            AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle } }, out resultCode);
                        }
                        else
                        {
                            if (IsKuwait)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = null, ProductCode = productCode, ServiceChargingType = null }, out resultCode);
                            else
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        }
                        //AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        if (ListIDs.Contains((int)eServiceType.ANGHAMI))
                        {
                            AvailableAngamiService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.ANGHAMI }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            foreach (Service AngamiService in AvailableAngamiService)
                            {
                                if (contentSubscriptionStatus.IsEligibleForTrialPeriod != false)
                                {
                                    AvailableService.Add(AngamiService);
                                }
                                else
                                {
                                    if (AngamiService.Id != 181) AvailableService.Add(AngamiService);

                                }
                            }
                        }
                        if (ListIDs.Contains((int)eServiceType.STARZPLAY))
                        {
                            AvailableSTARZPLAYService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.STARZPLAY }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            foreach (var STARZPLAY in AvailableSTARZPLAYService)
                            {
                                AvailableService.Add(STARZPLAY);
                            }

                        }

                        if (ListIDs.Contains((int)eServiceType.OSN))
                        {
                            AvailableOSNService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.OSN }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            foreach (var OSN in AvailableOSNService)
                            {
                                AvailableService.Add(OSN);
                            }

                        }


                        if (ListIDs.Contains((int)eServiceType.UFC))
                        {
                            AvailableUFCService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.UFC }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            foreach (var UFC in AvailableUFCService)
                            {
                                AvailableService.Add(UFC);
                            }

                        }

                        if (ListIDs.Contains((int)eServiceType.Discovery))
                        {
                            AvailableDiscoveryService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.Discovery }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            foreach (var Discovery in AvailableDiscoveryService)
                            {
                                AvailableService.Add(Discovery);
                            }

                        }

                        if (ListIDs.Contains((int)eServiceType.BluTV))
                        {
                            AvailableBluTVService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.BluTV }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            foreach (var BluTV in AvailableBluTVService)
                            {
                                AvailableService.Add(BluTV);
                            }

                        }



                    }
                    responseCode = resultCode.ErrorCode;

                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        if (!includeVanityPlan)
                        {
                            List<Service> lstExcludedVanityPlans = AvailableService.Where(p => ServiceIdToExcludedPlanVanityIDs.Any(c => c == p.Id)).ToList();
                            lstExcludedVanityPlans.ForEach(p => AvailableService.Remove(p));
                        }
                        if (serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA) && !serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL))
                        {
                            AvailableService = AvailableService.Where(p => p.ServiceType != eServiceType.DATA_SOCIAL).ToList();
                        }
                        if (!serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA) && serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL))
                        {
                            AvailableService = AvailableService.Where(p => p.ServiceType != eServiceType.DATA || p.ServiceType != eServiceType.DATA_SOCIAL).ToList();
                        }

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
                            purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType)?.ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType)?.Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                            purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
                            purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                            purchasablePlan.VATPercentage = service.VATPercentage;
                            purchasablePlan.PriceVATExc = service.CostVATExc;
                            purchasablePlan.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                            if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                            {
                                purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                                purchasablePlan.Unit = "milliseconds";
                            }


                            //if(service.Promotions.Count>0)
                            //{
                            //    purchasablePlan.PromotionCode = service.Promotions.Select(x => x.PromotionId).FirstOrDefault() + "_" + service.Promotions.Select(x => x.PluginCode).FirstOrDefault();
                            //}

                            purchasablePlan.Commitment = 1;
                            purchasablePlan.isEligible = service.IsEnabled;
                            purchasablePlan.simType = _simType;

                            plans.Add(purchasablePlan);
                        }
                    }
                    result.AvailablePlans = plans;
                    //--------------------------------------------Change To call the GetPackagePriceListByCustomer if the Customer Had Active Number ----------------------------------------------------
                    if (MSISDN != null)
                    {

                        packagePriceTables = client.GetPackagePriceListByCustomer(productCode, MSISDN, out resultCode);

                    }
                    else
                    {
                        List<OfferListOb> OffersList = new List<OfferListOb>();
                        if (EnablePreProdOffers)
                        {
                            List<OffersDetail> dboffer = db.OffersDetail.ToList();
                            //List<OffersDetail_preprod> dboffer_preprod = db.OffersDetail_preprod.ToList();

                            foreach (var offer in dboffer)
                            {
                                OfferListOb oboffer = new OfferListOb()
                                {
                                    Id = offer.Id,
                                    PromotionId = offer.PromotionId,
                                    PluginCode = offer.PluginCode,
                                    OfferType = offer.OfferType,
                                    NavigationKey = offer.NavigationKey,
                                    PreRequisite = offer.PreRequisite,
                                    GroupName = offer.GroupName,
                                    IsAdvertising = offer.IsAdvertising
                                };
                                OffersList.Add(oboffer);
                            }

                            //foreach (var offer in dboffer_preprod)
                            //{
                            //    OfferListOb oboffer = new OfferListOb()
                            //    {
                            //        Id = offer.Id,
                            //        PromotionId = offer.PromotionId,
                            //        PluginCode = offer.PluginCode,
                            //        OfferType = offer.OfferType,
                            //        NavigationKey = offer.NavigationKey,
                            //        PreRequisite = offer.PreRequisite,
                            //        GroupName = offer.GroupName,
                            //        IsAdvertising = offer.IsAdvertising
                            //    };
                            //    OffersList.Add(oboffer);
                            //}

                        }
                        else
                        {
                            List<OffersDetail> DBOffer = db.OffersDetail.ToList();
                            foreach (var Offer in DBOffer)
                            {
                                OfferListOb ObOffer = new OfferListOb()
                                {
                                    Id = Offer.Id,
                                    PromotionId = Offer.PromotionId,
                                    PluginCode = Offer.PluginCode,
                                    OfferType = Offer.OfferType,
                                    NavigationKey = Offer.NavigationKey,
                                    PreRequisite = Offer.PreRequisite,
                                    GroupName = Offer.GroupName,
                                    IsAdvertising = Offer.IsAdvertising
                                };
                                OffersList.Add(ObOffer);
                            }
                        }

                        List<PromoCode> BTLList = db.PromoCode.ToList();
                        List<PromoForLater> BTLPromotion = null;
                        List<CustomersOffers> ApplayedOffer = null;
                        List<PromotionRequest> PoPromoList = new List<PromotionRequest>();
                        BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && /*x.BookedNumberID == NumberDetails.ID &&*/ x.IsReserved == true).ToList();
                        ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId /*&& x.BookedNumberId == null*/).ToList();
                        if ((ApplayedOffer != null && ApplayedOffer.Count > 0) /*|| (BTLPromotion != null && BTLPromotion.Count > 0)*/)
                        {
                            if (ApplayedOffer != null && ApplayedOffer.Count > 0)
                            {
                                foreach (var offre in ApplayedOffer)
                                {
                                    PromotionRequest PoPromo = new PromotionRequest();
                                    var Offerdetails = OffersList.FirstOrDefault(x => x.PromotionId == offre.PromotionId);
                                    Dictionary<string, string> _PromotionDetails = new Dictionary<string, string>();
                                    if (Offerdetails != null)
                                    {
                                        PoPromo.PluginCode = Offerdetails.PluginCode;
                                        PoPromo.PromotionId = Offerdetails.PromotionId;
                                    }
                                    else
                                    {
                                        var PromoDetails = BTLList.FirstOrDefault(x => x.PromoID == offre.PromotionId && x.PluginCode == offre.PluginCode && x.ExpiryDate > DateTime.Now);
                                        if (PromoDetails != null)
                                        {
                                            PoPromo.PluginCode = PromoDetails.PluginCode;
                                            PoPromo.PromotionId = PromoDetails.PromoID;
                                        }
                                    }

                                    ESimDetails simDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid == true);
                                    if (simDetails != null && simDetails.IsESIM == true)
                                    {
                                        _PromotionDetails = new Dictionary<string, string> { { "SimType", "esim" } };
                                    }
                                    else
                                    {
                                        _PromotionDetails = new Dictionary<string, string> { { "SimType", "Normal" } };
                                    }
                                    PoPromo.PromotionDetails = _PromotionDetails;
                                    PoPromoList.Add(PoPromo);
                                }
                            }


                            packagePriceTables = client.GetPackagePriceListV2(new ServiceRequest { ProductCode = productCode, Promotions = PoPromoList, IncludeOptionalServices = isIncludePromotion }, out resultCode);
                        }
                        else
                        {
                            packagePriceTables = client.GetPackagePriceList(productCode, isIncludePromotion, out resultCode);
                        }
                    }
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        result.PackagesPricingTable = new List<PackagesPricingTable>();

                        List<Service> services = client.GetServices(new ServiceRequest { ProductCode = productCode, ServiceTypes = new List<int> { (int)eServiceType.SERVICE_CHARGE } }, out resultCode);
                        foreach (Core.POPlanServices.PlanPrice item in packagePriceTables)
                        {
                            // code to fix IOT to be removed later -- Adham 

                            foreach (Service service in services)
                            {
                                item.ServiceIds.Remove(service.Id);
                            }
                            var packPriceTable = new PackagesPricingTable()
                            {
                                Plans = item.ServiceIds,
                                Price = item.NetCost,
                                VATPercentage = item.VATPercentage,
                                DiscountedPriceVATExc = item.NetCost,
                                OriginalPriceVATExc = (item.TotalCost - item.DiscountAmount),
                                MonthlyNetCost = item.MonthlyNetCost,
                                simType = _simType
                              ,
                                DiscountedPriceVATIncl = (float)item.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : ((float)item.NetCost * (float)_vATPercent)),
                                OriginalPriceVATIncl = (float)(item.TotalCost - item.DiscountAmount) + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : ((float)(item.TotalCost - item.DiscountAmount) * (float)_vATPercent)),
                                MonthlyNetCostIncl = (float)item.NetCost + (_excludedCodesFromVAT.Any(x => x == productCode) ? 0 : ((float)item.NetCost * (float)_vATPercent))


                            };

                            //Ala'aldin : fill promotions from PO response.
                            #region Fill Promotions 
                            if (item.Promotions != null && item.Promotions.Count > 0)
                            {
                                packPriceTable.Promotions = new List<PackagePromotion>();
                                item.Promotions.ForEach(p =>
                                {
                                    if (p.PromotionDTO != null)
                                    {
                                        packPriceTable.Promotions.Add(new PackagePromotion() { Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-"), PromotionCode = p.PromotionId + "_" + p.PluginCode, ExtendedValidity = p.FreePlan?.ExtensionPeriodInDays ?? 0 }); ;
                                    }
                                    else if (p.PluginCode != null && p.PluginCode.ToLower().Contains("merchant"))
                                    {
                                        packPriceTable.Promotions.Add(new PackagePromotion() { Type = null, Value = null, PromotionCode = p.PromotionId + "_" + p.PluginCode });
                                    }

                                });
                                #endregion
                            }
                            result.PackagesPricingTable.Add(packPriceTable);

                        }
                    }
                    result.ProductCode = productCode;
                }
                return result;
            }

        }


        public EnableOPTinResponse OPTinCustomer(string MSISDN, int regId, out string responseCode)
        {
            responseCode = "0";
            EnableOPTinResponse result = new EnableOPTinResponse();
            ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (oBooked_Numbers != null)
                {
                    POPlanServices POclient = new POPlanServices();
                    using (POPlanServices client = new POPlanServices())
                    {
                        bool IsSuccess = client.OptInCustomer(MSISDN, out resultCode);
                        responseCode = IsSuccess ? resultCode.ErrorCode : "-999";
                    }
                }
                else
                    responseCode = "-1";
                return result;
            }

        }

        public void AddFreeservices(Service freeService, PromotionBenefit Promo, List<Service> AvailableService, availablePacks pack)
        {
            LP.WSC.Micro.DataContract.GetPlans.Services Freeservices = new LP.WSC.Micro.DataContract.GetPlans.Services();
            Freeservices.ID = freeService.Id;
            Freeservices.Name = freeService.Name;
            Freeservices.Price = 0;
            Freeservices.Type = freeService.ServiceType.ToString().Replace('_', '-'); ;
            Freeservices.PriceVATExc = 0;
            Freeservices.VATPercentage = 0;
            Freeservices.ValidityInDays = freeService.DurationInDays;
            Freeservices.Value = Promo.IsFreeVolumePlan ? Convert.ToDecimal(Promo.FreePlan.Value) : Freeservices.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(freeService.InitialValue) / 100 : freeService.InitialValue;
            Freeservices.Unit = UnitMaping(freeService.Unit);
            Freeservices.PromotionCode = !string.IsNullOrEmpty(Promo.PluginCode) ? Promo.PromotionId + "_" + Promo.PluginCode : "";
            Freeservices.CountryCode = null;
            Freeservices.ChargingType = eServiceChargingType.Promotion.ToString();//Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), _freePlanService.Type);
            Freeservices.TimeSegment = AvailableService.FirstOrDefault(x => x.Id == freeService.Id)?.TimeSegment.ToString() ?? null; //_freePlanService.TimeSegment.ToString();
            if (freeService != null && freeService.ServiceType.ToString() == "DATA_SOCIAL" && freeService.SocialChannels != null)
            {
                Freeservices.SocialChannels = new List<SocialChannels>();
                foreach (var Channels in freeService.SocialChannels)
                {
                    SocialChannels SChannel = new SocialChannels()
                    {
                        Code = Channels.Code,
                        IsLimited = Channels.IsLimited
                    };
                    Freeservices.SocialChannels.Add(SChannel);
                }
            }
            var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
            foreach (var item in mappingList)
            {
                if (Promo.FreePlan.PromotionClass == item[0])
                {
                    Freeservices.ChargingType = item[1];
                }
            }

        }



        public LocalResponse GetCurrentPlans(string MSISDN, int regId, bool IncludeExpiredPromo, bool isIncludePromotion, out string responseCode)
        {
            LocalResponse CurrentPlansResponseobj = new LocalResponse();
            List<SubscriptionPlanV2> SubscriptionPlansList = new List<SubscriptionPlanV2>();
            SubscriptionPlanV2 subscriptionPlan = new SubscriptionPlanV2();
            List<SubscribedPlan> CurrentPlansObj = new List<SubscribedPlan>();
            SubscribedPlan SubscribedPlanObj = new SubscribedPlan();
            PurchasablePlan NextRenew = new PurchasablePlan();
            Core.POPlanServices.PlanPrice planPrice = null;
            ResultCode resultCode = new ResultCode();
            CustomerSubscriptionInfo currents = null;
            List<int> IsChangeBaseList = new List<int>();
            List<int> NextPlansList = new List<int>();
            List<int> terminatedlist = new List<int>();
            AvailablePlansResponse availableAllPlans = new AvailablePlansResponse();
            AvailablePlansResponse availableAllPlansVanity = new AvailablePlansResponse();
            List<Core.ExternalProductAPIs.Country> CountriesWithOperators = new List<Core.ExternalProductAPIs.Country>();
            bool IsChangeBase = false;
            bool IsPlanPaused = false;
            string Code = string.Empty;
            PurchasablePlan AvailablePlansZones = null;
            PurchasablePlan AvailablePlans = null;
            bool IfCanBoost = false;
            bool ifhadSubscriptionId;
            List<DataAccess.PlanType> plantypes = null;
            string RemainingUnit = string.Empty;
            string orignalUnit = string.Empty;
            Core.POPlanServices.PlanPrice nextRenewalPrice = null;
            string _simType = "both";
            List<PromotionBenefit> scheduledPromotions = new List<PromotionBenefit>();
            List<LP.WSC.Core.POPlanServices.PredefinedPlan> PredefinedPlanService = null;
            string value;
            string ProductCode = "1";
            int PropertyValue = NobillCustomerDetails.GetPropertyValue(MSISDN, "ProductCode", out value);
            if (value != null)
                ProductCode = value;

            if (!_PostPaidProductCode.Contains(ProductCode))
            {
                try
                {
                    using (POPlanServices client = new POPlanServices())
                    {
                        var productDetails = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ProductId = Convert.ToString(client.GetProductCodeByMSISDN(regId, MSISDN)) });

                        var eligiblityrules = productDetails.ProductAttributes.FirstOrDefault(x => x.Key.ToLower() == "eligiblityrules");
                        if (eligiblityrules != null)
                        {
                            _simType = eligiblityrules.Value.Replace("{\"SimType\":\"", "").Replace("\"}", "");
                            if (_simType == "ESim,physicalSim")
                                _simType = "both";
                        }

                        if (!string.IsNullOrWhiteSpace(MSISDN))
                        {
                            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                            Parallel.Invoke(() =>
                            {
                                availableAllPlans = GetAvailableAllPlans(MSISDN, "1", ServiceTypeID, regId, out Code);

                            },
                            () =>
                            {
                                currents = client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                            },
                            () =>
                            {
                                nextRenewalPrice = client.GetNextRenewablePlansPriceWithOptions(MSISDN, IncludeExpiredPromo, isIncludePromotion, out resultCode);
                                if (nextRenewalPrice != null) scheduledPromotions = nextRenewalPrice.Promotions;
                            },
                            () =>
                            {
                                IfCanBoost = client.CanBoost(MSISDN, out resultCode);
                            },
                            () =>
                            {
                                CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, 1, out resultCode);
                            });

                            responseCode = resultCode.ErrorCode;
                        }
                        else
                        {
                            responseCode = "-1";
                            return new LocalResponse();
                        }
                    }
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        using (WSCEntities db = new WSCEntities())
                        {
                            CurrentPlansResponseobj.Local = new CurrentPlansResponseV3();
                            List<CustomerService> CustomerServices = new List<CustomerService>();
                            Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                            CurrentPlansResponseobj.Local.ProductCode = Convert.ToInt32(bookedNumber?.ProductCode);
                            CurrentPlansResponseobj.Local.HasBasePlan = false;
                            CurrentPlansResponseobj.Local.EnablePAYG = false;

                            if (currents.SuspensionDetails != null)
                            {

                                CurrentPlansResponseobj.Local.PlanSuspension = new PlanSuspension()
                                {
                                    StartDate = currents.SuspensionDetails.StartDate.ToWSCFormat() ?? null,
                                    ExpiryDate = currents.SuspensionDetails.EndDate.ToWSCFormat() ?? null,
                                    RemaningSuspenssionsCount = currents.SuspensionDetails.RemainingSuspensions,
                                    Status = currents.SuspensionDetails.Status,
                                    Cost = Convert.ToDecimal(currents.SuspensionDetails.Cost),
                                    Duration = currents.SuspensionDetails.Duration,

                                };

                                if (currents.SuspensionDetails.Extension != null)
                                {
                                    CurrentPlansResponseobj.Local.PlanSuspension.Extension = new Extension()
                                    {
                                        ExtensionExpiryDate = currents.SuspensionDetails.Extension.EndDate.ToWSCFormat() ?? null,
                                        ExtensionStartDate = currents.SuspensionDetails.Extension.StartDate.ToWSCFormat() ?? null,
                                    };

                                }
                                else
                                {
                                    CurrentPlansResponseobj.Local.PlanSuspension.Extension = null;
                                }
                            }
                            else
                            {
                                CurrentPlansResponseobj.Local.PlanSuspension = null;
                            }


                            CurrentPlansResponseobj.Local.PlanVanity = (int)bookedNumber.VanityLevels.VanityID;

                            plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL/*|| x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM*/ || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_FLEXI || x.ID == (int)LP.WSC.Core.Utilites.PlanType.Line_Validity || x.ID == (int)LP.WSC.Core.Utilites.PlanType.Kidzonet).ToList();
                            IsPlanPaused = currents.IsHibernateRequested ? currents.IsHibernateRequested : currents.NextRenewalDetails.IsPaused;
                            if (currents.FUPDetails != null)
                            {
                                CurrentPlansResponseobj.Local.IsLimitedSpeed = currents.FUPDetails.IsFUPUsageStarted;
                                CurrentPlansResponseobj.Local.LimitedSpeedBalance = Convert.ToInt32(currents.FUPDetails.FUPBalance);
                            }
                            CurrentPlansResponseobj.Local.AutoResumePlanDate = currents.AutomaticResumePlanDate?.ToWSCFormat();
                            CurrentPlansResponseobj.Local.PlanPauseStartDate = currents.HibernateStartDate?.ToWSCFormat();
                            CurrentPlansResponseobj.Local.RenewalStatus = (int)currents.NextRenewalDetails.CurrentPlansStatus;
                            CurrentPlansResponseobj.Local.canBoost = IfCanBoost;



                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails = new NextPlansRenewalDetails();
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.IsPlanPaused = currents.NextRenewalDetails.IsPaused;
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.RenewalDate = currents.NextRenewalDetails.NextRenewalDate.ToWSCFormat();
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PaymentDate = currents.NextRenewalDetails.NextPaymentDate.ToWSCFormat();
                            CurrentPlansResponseobj.Local.PackName = currents.CustomerServices.Where(y => y.ServiceChargingType == eServiceChargingType.RenewableBundle).Select(x => x.PackCode).FirstOrDefault();

                            CurrentPlansResponseobj.Local.AllowChangePlan = currents.NextRenewalDetails.AllowChangePlan;
                            CurrentPlansResponseobj.Local.AllowChangePlan = DisableAllowChangePlan == true ? true : currents.NextRenewalDetails.AllowChangePlan;

                            foreach (var current in currents.CustomerServices)
                            {
                                if (current.IsSocial)
                                    current.ServiceType = eServiceType.DATA_SOCIAL;
                                CustomerServices.Add(current);
                            }

                            foreach (var planType in plantypes)
                            {
                                var currentplan = currents.CustomerServices.Where(x => x.ServiceType == (eServiceType)planType.ID).ToList();


                                if (currentplan.Count == 0)
                                {
                                    subscriptionPlan.IsNextRenewalPlanSameToCurrent = true;
                                }
                                foreach (var subscription in currentplan)
                                {
                                    List<int> listOfServices = new List<int>();
                                    IsChangeBase = false;
                                    double Remaining = subscription.RemainingBalance;
                                    RemainingUnit = string.Empty;
                                    double orignalSize = subscription.InitialBalance;
                                    orignalUnit = string.Empty;
                                    if (subscription.ServiceStatus == eSubscriptionStatus.Terminated)
                                        terminatedlist.Add(subscription.CurrentServiceID);
                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET)
                                    {
                                        Remaining = ConvertMillisecondsToMinutes(subscription.RemainingBalance);
                                        RemainingUnit = "milliseconds";
                                    }
                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                                    {
                                        Remaining = GetSizeType(subscription.RemainingBalance).Size;
                                        RemainingUnit = GetSizeType(subscription.RemainingBalance).Type;
                                        orignalSize = GetSizeType(subscription.InitialBalance).Size;
                                        orignalUnit = GetSizeType(subscription.InitialBalance).Type;
                                    }
                                    if ((int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                    {
                                        orignalSize = ConvertMillisecondsToMinutes(subscription.InitialBalance);
                                    }

                                    if (subscription.ServiceChargingType == eServiceChargingType.RenewableBundle || subscription.ServiceChargingType == eServiceChargingType.PAYG)
                                    {
                                        IsChangeBase = true;
                                        IsChangeBaseList.Add(subscription.CurrentServiceID);
                                    }
                                    if (subscription.ServiceChargingType == eServiceChargingType.Promotion)
                                    {
                                        if (subscription.FutureServiceID != 0 && subscription.FutureServiceID != subscription.CurrentServiceID)
                                            IsChangeBase = true;
                                        else if (planType.Name == "DATA-SOCIAL" && subscription.FutureServiceID != 0)
                                            IsChangeBase = true;

                                        else IsChangeBase = false;


                                    }
                                    listOfServices.Add(subscription.CurrentServiceID);
                                    //CanBoostByServes = client.CanBoostForServiceTypes(MSISDN, listOfServices,out resultCode);
                                    //bool _canBoost = CanBoostByServes.FirstOrDefault(item => item.Key==subscription.CurrentServiceID).Value;
                                    List<string> _countries = new List<string>();
                                    if (subscription.ZoneIds.Count > 0)
                                    {
                                        //List<string> _countries = new List<string>();
                                        if (subscription.ZoneIds.Count > 0)
                                        {

                                            foreach (int Zones in subscription.ZoneIds)
                                            {

                                                string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                                _countries.Add(_CountryCodeISO3);
                                            }
                                        }


                                    }


                                    CurrentPlansObj.Add(new SubscribedPlan
                                    {
                                        IsCVMPromotion = subscription.FreePlan?.IsCVM ?? false,
                                        ID = subscription.CurrentServiceID,
                                        Name = subscription.ServiceNameEn,
                                        Remaining = Remaining,
                                        Type = planType.Name,
                                        Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit,
                                        RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? subscription.MeasurementUnit.ToString() : RemainingUnit,
                                        Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToWSCFormat(),
                                        Value = string.IsNullOrEmpty(orignalSize.ToString()) ? subscription.InitialBalance : orignalSize,
                                        Price = (float)subscription.ServiceCost,
                                        ExpiryDate = subscription.ExpiresOn.ToWSCFormat(),
                                        IsChangeBase = IsChangeBase,
                                        isBooster = subscription.IsBooster,
                                        PriceVATExc = subscription.ServiceCostVATExc,
                                        VATPercentage = subscription.VATPercentage,
                                        ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), subscription.ServiceChargingType),
                                        ResetDate = subscription.RenewalDate.ToWSCFormat(),
                                        ZoneID = subscription.ZoneID ?? 0,
                                        CountryCode = subscription.CountryCode,
                                        PausedRenewal = subscription.PausedRenewal,
                                        Used = subscription.UsedBalance,
                                        ServiceStatus = subscription.ServiceStatus.ToString(),
                                        CanSwitch = subscription.CanSwitch,
                                        IsScheduled = subscription.IsScheduled,
                                        simType = _simType,
                                        PlanValidity = subscription.DurationInDays,
                                        SubscriptionID = subscription.SubscriptionId,
                                        canBoost = planType.Name == "VOICE-FLEXI" ? false : IfCanBoost,
                                        Countries = _countries,
                                        TimeSegment = subscription.TimeSegment.ToString(),

                                    }

                                    );

                                    if (planType.Name == "DATA-SOCIAL" && subscription.SocialChannels != null)
                                    {
                                        subscriptionPlan.SocialChannels = new List<SocialChannels>();
                                        foreach (var SocialChannel in subscription.SocialChannels)
                                        {
                                            var _SocialChannel = new SocialChannels();
                                            _SocialChannel.Code = SocialChannel.Code;
                                            _SocialChannel.IsLimited = SocialChannel.IsLimited;
                                            subscriptionPlan.SocialChannels.Add(_SocialChannel);

                                        }


                                    }

                                    if (IsChangeBase)
                                    {
                                        if (subscription.FutureServiceID != 0 && subscription.FutureServiceID != subscription.CurrentServiceID)
                                            subscriptionPlan.IsNextRenewalPlanSameToCurrent = false;
                                        else
                                            subscriptionPlan.IsNextRenewalPlanSameToCurrent = true;
                                    }
                                    subscriptionPlan.ServiceType = planType.Name;
                                    if (IsChangeBase)
                                    {

                                        if ((subscription.ServiceStatus == eSubscriptionStatus.Active || subscription.ServiceStatus == eSubscriptionStatus.Failed || subscription.ServiceStatus == eSubscriptionStatus.Suspended) && subscription.IsBooster == false && subscription.IsBooster == false)
                                        {
                                            subscriptionPlan.NextRenew = new List<PurchasablePlan>();
                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                            ObjPurchasablePlan.SubscriptionID = subscription.Id;
                                            if (subscription.CurrentServiceID != subscription.FutureServiceID)
                                            {
                                                ObjPurchasablePlan.ID = subscription.FutureServiceID;
                                                if (subscription.FutureServiceID == 0)
                                                {
                                                    if (!PAYGIds.Any(x => nextRenewalPrice.ServiceIds.Contains(x)))
                                                    {
                                                        POPlanServices client1 = new POPlanServices();
                                                        List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
                                                        AvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG } }, out resultCode);
                                                        string _serviceType = subscriptionPlan.ServiceType.Replace("-", "_");
                                                        eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);


                                                        Service AvailableServiceByServiceID = AvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);
                                                        if (AvailableServiceByServiceID != null)
                                                        {
                                                            ObjPurchasablePlan.Name = AvailableServiceByServiceID.Name;
                                                            ObjPurchasablePlan.Price = (float)AvailableServiceByServiceID.Cost;
                                                            ObjPurchasablePlan.Type = (int)AvailableServiceByServiceID.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).Name.ToString() : AvailableServiceByServiceID.ServiceType.ToString();
                                                            ObjPurchasablePlan.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToWSCFormat();
                                                            ObjPurchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? AvailableServiceByServiceID.InitialValue : orignalSize;
                                                            ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                                            ObjPurchasablePlan.IsChangeBase = false;
                                                            ObjPurchasablePlan.VATPercentage = AvailableServiceByServiceID.VATPercentage;
                                                            ObjPurchasablePlan.PriceVATExc = AvailableServiceByServiceID.CostVATExc; ;
                                                            ObjPurchasablePlan.PriceDetails = AvailableServiceByServiceID.PriceDetails == null ? null : AvailableServiceByServiceID.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                                            ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), AvailableServiceByServiceID.ChargingType);
                                                            NextPlansList.Add(subscription.FutureServiceID);
                                                            ObjPurchasablePlan.ZoneID = AvailableServiceByServiceID.ZoneId ?? 0;
                                                            ObjPurchasablePlan.simType = _simType;
                                                            ObjPurchasablePlan.PlanValidity = AvailableServiceByServiceID.DurationInDays;

                                                            if (AvailableServiceByServiceID.ZoneIds.Count > 0 && ObjPurchasablePlan != new PurchasablePlan())
                                                            {

                                                                if (AvailableServiceByServiceID.ZoneIds.Count > 0)
                                                                {

                                                                    foreach (int Zones in AvailableServiceByServiceID.ZoneIds)
                                                                    {

                                                                        string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                                                        _countries.Add(_CountryCodeISO3);
                                                                    }
                                                                }
                                                                ObjPurchasablePlan.Countries = _countries;

                                                            }
                                                            subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);
                                                        }


                                                    }
                                                }



                                                else
                                                {
                                                    AvailablePlans = availableAllPlans.AvailablePlans.FirstOrDefault(p => p.ID == subscription.FutureServiceID);
                                                    if (AvailablePlans == null)
                                                    {

                                                        POPlanServices client1 = new POPlanServices();
                                                        List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
                                                        AvailableService = client1.GetServices(new ServiceRequest { ServiceIds = new List<int> { subscription.FutureServiceID } }, out resultCode);
                                                        if (AvailableService.Count == 0) { AvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG } }, out resultCode); }
                                                        string _serviceType = subscriptionPlan.ServiceType.Replace("-", "_");
                                                        eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);
                                                        Service AvailableServiceByServiceID = AvailableService.FirstOrDefault(p => p.Id == subscription.FutureServiceID);

                                                        ObjPurchasablePlan.Name = AvailableServiceByServiceID.Name;
                                                        ObjPurchasablePlan.Price = (float)AvailableServiceByServiceID.Cost;
                                                        ObjPurchasablePlan.Type = (int)AvailableServiceByServiceID.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).Name.ToString() : AvailableServiceByServiceID.ServiceType.ToString();
                                                        ObjPurchasablePlan.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToWSCFormat();
                                                        ObjPurchasablePlan.Value = /*string.IsNullOrEmpty(orignalUnit) ?*/ AvailableServiceByServiceID.InitialValue;/*: orignalSize;*/
                                                        ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                                        ObjPurchasablePlan.IsChangeBase = false;
                                                        ObjPurchasablePlan.VATPercentage = AvailableServiceByServiceID.VATPercentage;
                                                        ObjPurchasablePlan.PriceVATExc = AvailableServiceByServiceID.CostVATExc; ;
                                                        ObjPurchasablePlan.PriceDetails = AvailableServiceByServiceID.PriceDetails == null ? null : AvailableServiceByServiceID.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                                        ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), AvailableServiceByServiceID.ChargingType);
                                                        NextPlansList.Add(subscription.FutureServiceID);
                                                        ObjPurchasablePlan.simType = _simType;
                                                        ObjPurchasablePlan.PlanValidity = AvailableServiceByServiceID.DurationInDays;

                                                        if (AvailableServiceByServiceID.ZoneIds.Count > 0 && ObjPurchasablePlan != new PurchasablePlan())
                                                        {

                                                            if (AvailableServiceByServiceID.ZoneIds.Count > 0)
                                                            {

                                                                foreach (int Zones in AvailableServiceByServiceID.ZoneIds)
                                                                {

                                                                    string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                                                    _countries.Add(_CountryCodeISO3);
                                                                }
                                                            }
                                                            ObjPurchasablePlan.Countries = _countries;

                                                        }

                                                        subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);

                                                    }
                                                    else
                                                    {

                                                        ObjPurchasablePlan.Name = AvailablePlans.Name;
                                                        ObjPurchasablePlan.Price = (float)AvailablePlans.Price;
                                                        ObjPurchasablePlan.Type = AvailablePlans.Type;
                                                        ObjPurchasablePlan.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToWSCFormat();
                                                        ObjPurchasablePlan.Value = AvailablePlans.Value;
                                                        ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                                        ObjPurchasablePlan.IsChangeBase = false;
                                                        ObjPurchasablePlan.VATPercentage = AvailablePlans.VATPercentage;
                                                        ObjPurchasablePlan.PriceVATExc = AvailablePlans.PriceVATExc;
                                                        ObjPurchasablePlan.PriceDetails = AvailablePlans.PriceDetails == null ? null : AvailablePlans.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                                        ObjPurchasablePlan.ChargingType = AvailablePlans.ChargingType;
                                                        NextPlansList.Add(subscription.FutureServiceID);
                                                        ObjPurchasablePlan.ZoneID = AvailablePlans.ZoneID;
                                                        ObjPurchasablePlan.simType = AvailablePlans.simType;
                                                        ObjPurchasablePlan.PlanValidity = Convert.ToInt16(AvailablePlans?.Validity ?? "0");




                                                        subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);


                                                    }

                                                    //   subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);

                                                }

                                            }
                                            else
                                            {
                                                ObjPurchasablePlan.ID = subscription.CurrentServiceID;
                                                ObjPurchasablePlan.Name = subscription.ServiceNameEn;
                                                ObjPurchasablePlan.Price = (float)subscription.ServiceCost;
                                                ObjPurchasablePlan.Type = planType.Name;
                                                ObjPurchasablePlan.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToWSCFormat();
                                                ObjPurchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? subscription.InitialBalance : orignalSize;
                                                ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                                ObjPurchasablePlan.IsChangeBase = IsChangeBase;
                                                ObjPurchasablePlan.VATPercentage = subscription.VATPercentage;
                                                ObjPurchasablePlan.PriceVATExc = subscription.ServiceCostVATExc;
                                                ObjPurchasablePlan.simType = _simType;
                                                ObjPurchasablePlan.PlanValidity = subscription.DurationInDays;

                                                ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), (subscription.ServiceChargingType == LP.WSC.Core.POPlanServices.eServiceChargingType.StandaloneRenewable ? LP.WSC.Core.POPlanServices.eServiceChargingType.Promotion : subscription.ServiceChargingType)); //Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), subscription.ServiceChargingType);
                                                if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                                {
                                                    ObjPurchasablePlan.Value = ConvertMillisecondsToMinutes(subscription.InitialBalance);
                                                }
                                                if (availableAllPlans.AvailablePlans.Any(p => p.ID == subscription.CurrentServiceID))
                                                {
                                                    AvailablePlans = availableAllPlans.AvailablePlans.First(p => p.ID == subscription.CurrentServiceID);
                                                }

                                                if (subscription.ZoneIds.Count > 0 && ObjPurchasablePlan != new PurchasablePlan())
                                                {

                                                    if (subscription.ZoneIds.Count > 0)
                                                    {

                                                        foreach (int Zones in subscription.ZoneIds)
                                                        {

                                                            string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                                            _countries.Add(_CountryCodeISO3);
                                                        }
                                                    }
                                                    ObjPurchasablePlan.Countries = _countries;

                                                }

                                                NextPlansList.Add(subscription.CurrentServiceID);
                                                subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);
                                            }

                                        }


                                        if (subscriptionPlan.NextRenew == null)
                                        {
                                            subscriptionPlan.NextRenew = new List<PurchasablePlan>();
                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                            subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);
                                        }


                                    }
                                    else
                                    {
                                        if (currents.IsHibernateRequested || subscriptionPlan?.NextRenew == null)
                                        {
                                            subscriptionPlan.NextRenew = new List<PurchasablePlan>();
                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();

                                        }

                                    }




                                }
                                if (CurrentPlansObj.Count > 0)
                                {
                                    subscriptionPlan.CurrentPlans = CurrentPlansObj;
                                    SubscriptionPlansList.Add(subscriptionPlan);
                                    if (subscriptionPlan.CurrentPlans.Any(x => x.ChargingType == eServiceChargingType.RenewableBundle.ToString()))
                                    {
                                        CurrentPlansResponseobj.Local.HasBasePlan = true;

                                    }
                                    if (!CurrentPlansResponseobj.Local.HasBasePlan || (CurrentPlansResponseobj.Local.RenewalStatus == 4 || CurrentPlansResponseobj.Local.RenewalStatus == 3) || (CurrentPlansResponseobj.Local.PlanSuspension != null && CurrentPlansResponseobj.Local.PlanSuspension.Status == "Active"))
                                        CurrentPlansResponseobj.Local.EnablePAYG = true;
                                    else
                                        CurrentPlansResponseobj.Local.EnablePAYG = false;

                                    CurrentPlansObj = new List<SubscribedPlan>();
                                    subscriptionPlan = new SubscriptionPlanV2();

                                }


                            }



                        }
                    }
                    else
                    {
                        if (resultCode.ErrorCode != "001")
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptions", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        }
                    }


                    var plan = currents.CustomerServices.Where(x => x.IsBooster == false && x.IsBonus == false && x.ServiceStatus == eSubscriptionStatus.Active && x.InitialBalance != 0 && (x.ServiceType == eServiceType.DATA || x.ServiceType == eServiceType.VOICE_INT || x.ServiceType == eServiceType.VOICE_LCL)).ToList();
                    using (POPlanServices client = new POPlanServices())
                    {
                        ResultCode priceResultCode;
                        if (IsChangeBaseList.Count() == 0)
                            IsChangeBaseList = terminatedlist;

                        // A code to handle IOT will be removed later -- Adham


                        var currentCharging = currents.CustomerServices.Where(x => x.ServiceChargingType == eServiceChargingType.RenewableBundle && !IsChangeBaseList.Any(i => i == x.CurrentServiceID)).ToList();//IsBooster == false && x.ServiceChargingType != eServiceChargingType.NonRenewableBundle && x.ServiceChargingType != eServiceChargingType.PAYG && x.ServiceChargingType != eServiceChargingType.Promotion && x.IsBonus == false).ToList();                                                                                                                                                    //var currentCharging = currents.CustomerServices.Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList(); 

                        foreach (var item in currentCharging)
                        {
                            IsChangeBaseList.Add(item.CurrentServiceID);
                            NextPlansList.Add(item.CurrentServiceID);
                            IsChangeBaseList = IsChangeBaseList.Distinct().ToList();
                        }

                        // end of IOT Handling Code 


                        if (EnableNewPoService)
                        {
                            if (IsKuwait)
                                planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = 1 } }, isIncludePromotion, out priceResultCode);//DK-22844
                            else
                                planPrice = client.GetLastSubscriptionPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCodeByMSISDN(regId, MSISDN), MSISDN = MSISDN } }, isIncludePromotion, out priceResultCode);//DK-22844
                        }
                        else
                        {
                            planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCodeByMSISDN(regId, MSISDN), MSISDN = MSISDN } }, isIncludePromotion, out priceResultCode);//DK-22844
                        }

                        if (priceResultCode.ErrorCode == "000")
                        {
                            CurrentPlansResponseobj.Local.PackagePrice = planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                            CurrentPlansResponseobj.Local.DiscountedPrice = planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                            CurrentPlansResponseobj.Local.PlanPrice = planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                            CurrentPlansResponseobj.Local.FeatureAttributes = LP.WSC.Core.General.TransformFeatures.ParseFeatureAttribute(planPrice.FeatureAttributes);


                        }

                        if (IsChangeBaseList.Count > 0)
                        {

                            planPrice = nextRenewalPrice;
                            CurrentPlansResponseobj.Local.NextRenewalPackagePrice = IsKuwait ? planPrice.NetCost : planPrice.NetCost + planPrice.PromotionDiscountAmount;
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PlanPrice = IsKuwait ? planPrice.MonthlyNetCost : planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PackagePrice = IsKuwait ? planPrice.MonthlyNetCost : planPrice.NetCost + -planPrice.PromotionDiscountAmount;
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.DiscountedPrice = IsKuwait ? planPrice.NetCost : planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                            //CurrentPlansResponseobj.Local.DiscountedPrice = planPrice.NetCost + planPrice.DiscountAmount;


                            //}
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.FeatureAttributes = LP.WSC.Core.General.TransformFeatures.ParseFeatureAttribute(nextRenewalPrice.FeatureAttributes);


                        }
                        else
                        {
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PlanPrice = CurrentPlansResponseobj.Local.PlanPrice;
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PackagePrice = CurrentPlansResponseobj.Local.PackagePrice;
                            CurrentPlansResponseobj.Local.NextPlansRenewalDetails.DiscountedPrice = CurrentPlansResponseobj.Local.DiscountedPrice;
                            CurrentPlansResponseobj.Local.NextRenewalPackagePrice = CurrentPlansResponseobj.Local.PackagePrice;



                        }
                        CurrentPlansResponseobj.Local.SubscriptionPlans = SubscriptionPlansList;



                        //check if the next renew has a free plan , that match a current month promo plan
                        if (planPrice.Promotions != null && planPrice.Promotions.Any(p => p.FreeServiceId != 0))
                        {
                            //WSCEntities db = new WSCEntities();
                            //plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA /*|| x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT*/ || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL/*|| x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM*/|| x.ID == (int)LP.WSC.Core.Utilites.PlanType.ANGHAMI).ToList();
                            //listing the free plans promo
                            var objFreePlanPromos = planPrice.Promotions.Where(p => p.FreeServiceId != 0).ToList();
                            ResultCode resultCode4 = null;
                            var freePlansServices = client.GetServices(new ServiceRequest() { ServiceIds = objFreePlanPromos.Select(p => p.FreeServiceId).ToList(), MSISDN = MSISDN }, out resultCode4);
                            if (freePlansServices != null && freePlansServices.Count > 0)
                            {
                                foreach (var freePlanPromo in objFreePlanPromos)
                                {
                                    var freePlanService = freePlansServices.First(p => p.Id == freePlanPromo.FreeServiceId);
                                    orignalUnit = GetSizeType(freePlanService.InitialValue).Type;
                                    //check if the current plans has the same promo
                                    //var sameTypePlanPromo = CurrentPlansResponseobj.Local.SubscriptionPlans.Where(p => (p.NextRenew.ChargingType == null || p.NextRenew.ChargingType != eServiceChargingType.RenewableBundle.ToString()) && p.CurrentPlans.Any(s => s.ChargingType == eServiceChargingType.Promotion.ToString() && s.Type.Replace("-", "_") == freePlanService.ServiceType.ToString())).FirstOrDefault();
                                    if (!CurrentPlansResponseobj.Local.SubscriptionPlans.Select(x => x.ServiceType).Contains(freePlanService.ServiceType.ToString().Replace("_", "-")) && freePlanService.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() && freePlanService.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() && freePlanService.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.BluTV.ToString() && freePlanService.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.Discovery.ToString() && freePlanService.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.UFC.ToString() && freePlanService.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.OSN.ToString() && freePlanService.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.STC.ToString())
                                    {
                                        var sameTypePlanPromo = CurrentPlansResponseobj.Local.SubscriptionPlans.Where(p => (p.NextRenew.Select(x => x.ChargingType) == null || p.NextRenew.Select(x => x.ChargingType).ToString() != eServiceChargingType.RenewableBundle.ToString()) && p.CurrentPlans != null && p.CurrentPlans.Any(s => s.ChargingType == eServiceChargingType.Promotion.ToString() && s.Type.Replace("-", "_") == freePlanService.ServiceType.ToString())).FirstOrDefault();
                                        if (freePlanPromo != null && sameTypePlanPromo == null && freePlanPromo.FreePlan.Type != "OSN")
                                        {
                                            sameTypePlanPromo = new SubscriptionPlanV2();
                                            sameTypePlanPromo.CurrentPlans = new List<SubscribedPlan>();
                                            sameTypePlanPromo.ServiceType = (int)freePlanService.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)freePlanService.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)freePlanService.ServiceType).Name.ToString() : freePlanService.ServiceType.ToString();
                                            CurrentPlansResponseobj.Local.SubscriptionPlans.Add(sameTypePlanPromo);

                                        }
                                        string purchasablePlan = null;

                                        if (sameTypePlanPromo != null)
                                            purchasablePlan = sameTypePlanPromo.CurrentPlans.Select(x => x.Validity).FirstOrDefault();

                                        if (sameTypePlanPromo != null)
                                        {
                                            if (sameTypePlanPromo.CurrentPlans.Select(x => x.ID).Contains(freePlanService.Id))
                                                sameTypePlanPromo.IsNextRenewalPlanSameToCurrent = true;
                                            else sameTypePlanPromo.IsNextRenewalPlanSameToCurrent = false;

                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                            //Fill from freePlanService
                                            //sameTypePlanPromo.NextRenew = new List<PurchasablePlan>();
                                            if (!sameTypePlanPromo.NextRenew.Select(x => x.ID).Contains(freePlanService.Id))
                                            {
                                                if (sameTypePlanPromo.NextRenew == null) sameTypePlanPromo.NextRenew = new List<PurchasablePlan>();
                                                sameTypePlanPromo.NextRenew.Add(new PurchasablePlan()
                                                {
                                                    Name = freePlanService.Name,
                                                    Price = (float)freePlanService.Cost,
                                                    Type = (int)freePlanService.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)freePlanService.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)freePlanService.ServiceType).Name.ToString() : freePlanService.ServiceType.ToString(),//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;*/
                                                    Validity = freePlanService.DurationInDays == -1 ? Validity : purchasablePlan = freePlanService.DurationInDays.ToString(),
                                                    Value = freePlanService.InitialValue,
                                                    Unit = UnitMaping(freePlanService.Unit),
                                                    IsChangeBase = false,
                                                    VATPercentage = freePlanService.VATPercentage,
                                                    PriceVATExc = freePlanService.CostVATExc,
                                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), freePlanService.ChargingType),
                                                    ID = freePlanService.Id,
                                                    ZoneID = freePlanService.ZoneId ?? 0,
                                                    PriceDetails = freePlanService.PriceDetails == null ? null : freePlanService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList()
                                                });
                                            }


                                        }
                                    }
                                }
                                ;
                            }
                        }
                    }
                    #region checking nextrenew


                    if (nextRenewalPrice.ServiceIds.Count > currents.CustomerServices.Count)
                    {
                        var readyNextIds = CurrentPlansResponseobj.Local.SubscriptionPlans
        .SelectMany(x => x.NextRenew)
        .Select(renew => renew.ID)
        .ToList();


                        POPlanServices planServices = new POPlanServices();
                        List<Service> list = planServices.GetServices(new ServiceRequest { ServiceIds = nextRenewalPrice.ServiceIds }, out resultCode);
                        // comparing service types

                        var servicesToBeAdded = nextRenewalPrice.ServiceIds.Except(readyNextIds).ToList();
                        List<Service> newList = planServices.GetServices(new ServiceRequest { ServiceIds = servicesToBeAdded }, out resultCode);



                        SubscriptionPlanV2 newPlan = new SubscriptionPlanV2();
                        SubscribedPlan nextCurrent = new SubscribedPlan();
                        PurchasablePlan newNext = new PurchasablePlan();
                        foreach (var service in newList)
                        {

                            if (!PAYGIds.Any(x => nextRenewalPrice.ServiceIds.Contains(x)))
                            {
                                //POPlanServices client1 = new POPlanServices();
                                //List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
                                //AvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG } }, out resultCode);
                                //Service AvailableServiceByServiceID = AvailableService.FirstOrDefault(p => p.ServiceType == service.ServiceType);


                                newNext.Name = service.Name;
                                newNext.Price = (float)service.Cost;
                                newNext.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();
                                newNext.IsChangeBase = true;
                                newNext.VATPercentage = service.VATPercentage;
                                newNext.PriceVATExc = service.CostVATExc; ;
                                newNext.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                newNext.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                                newNext.ZoneID = service.ZoneId ?? 0;
                                newNext.simType = _simType;
                                newNext.IsChangeBase = true;

                                newNext.ID = service.Id;
                                newNext.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : service.InitialValue;
                                newNext.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;

                                if (CurrentPlansResponseobj?.Local?.SubscriptionPlans != null)
                                {
                                    var Cservice = CurrentPlansResponseobj.Local.SubscriptionPlans
                                        .FirstOrDefault(x =>
                                            x.CurrentPlans != null &&
                                            x.CurrentPlans.Any(current => current.ChargingType == "RenewableBundle")
                                        );

                                    if (Cservice != null)
                                    {
                                        newNext.Validity = Cservice.CurrentPlans.FirstOrDefault().Validity;
                                    }
                                    else
                                    {
                                        newNext.Validity = null;
                                    }
                                }
                                else
                                {
                                    newNext.Validity = null;
                                }


                                newPlan.ServiceType = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();
                                //TimeSegment = subscription.TimeSegment.ToString();
                                newPlan.NextRenew = new List<PurchasablePlan>();
                                newPlan.NextRenew.Add(newNext);
                            }

                        }


                        CurrentPlansResponseobj.Local.SubscriptionPlans.Add(newPlan);

                    }
                    #endregion

                    #region AggregateFreePlanPromotionWithNextRenew
                    if (AggregateFreePlanPromotionWithNextRenew)
                    {
                        if (scheduledPromotions != null && scheduledPromotions.Count > 0)
                        {
                            //Get list of services
                            List<int> lstPlanIDs = scheduledPromotions.Select(p => p.FreeServiceId).Distinct().ToList();
                            if (lstPlanIDs.Count > 0)
                            {
                                using (POPlanServices client = new POPlanServices())
                                {
                                    ResultCode getServicesResult = null;
                                    var Services = client.GetServices(new ServiceRequest() { ServiceIds = lstPlanIDs }, out getServicesResult);
                                    if (Services != null && Services.Count > 0)
                                    {
                                        List<string> groupedServicesKey = new List<string>();
                                        var groupedServices = Services.GroupBy(p => p.ServiceType).ToList();
                                        foreach (var gService in groupedServices)
                                        {
                                            groupedServicesKey.Add(gService.Key.ToString().Replace("_", "-"));
                                        }
                                        List<SubscriptionPlanV2> Currents = CurrentPlansResponseobj.Local.SubscriptionPlans;
                                        foreach (SubscriptionPlanV2 current in Currents)
                                        {
                                            if (groupedServicesKey.Contains(current.ServiceType))
                                            {
                                                if (current.CurrentPlans != null && current.CurrentPlans.Count > 0)
                                                {
                                                    foreach (var service in Services)
                                                    {
                                                        if (service.ServiceType.ToString().Replace("_", "-") == current.ServiceType && !current.NextRenew.Select(x => x.ID).Contains(service.Id))
                                                        {
                                                            bool IsCVMPromotion = scheduledPromotions.FirstOrDefault(x => x.FreeServiceId == service.Id)?.FreePlan?.IsCVM ?? false;
                                                            current.NextRenew.Add(new PurchasablePlan()
                                                            {
                                                                ID = service.Id,
                                                                Name = service.Name,
                                                                IsCVMPromotion = IsCVMPromotion,
                                                                Price = (float)service.Cost,
                                                                Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString(),//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;*/
                                                                Validity = service.DurationInDays.ToString(),
                                                                Value = service.InitialValue,
                                                                Unit = UnitMaping(service.Unit),
                                                                IsChangeBase = false,
                                                                VATPercentage = service.VATPercentage,
                                                                PriceVATExc = service.CostVATExc,
                                                                ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType),
                                                                ZoneID = service.ZoneId ?? 0,
                                                                simType = _simType,
                                                                PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList()


                                                            });


                                                        }
                                                    }
                                                    var Currentids = current.CurrentPlans.Where(x => x.ChargingType != eServiceChargingType.Promotion.ToString() && x.ChargingType != eServiceChargingType.Booster.ToString()).ToList();
                                                    var NextRenewids = current.NextRenew.Where(x => x.ChargingType != eServiceChargingType.Promotion.ToString() && x.ChargingType != eServiceChargingType.Booster.ToString()).ToList();
                                                    var diff = Currentids.Select(x => x.ID).Except(NextRenewids.Select(x => x.ID)).Concat(NextRenewids.Select(x => x.ID).Except(Currentids.Select(x => x.ID)));
                                                    current.IsNextRenewalPlanSameToCurrent = diff.ToList().Count() == 0;


                                                }
                                            }
                                        }
                                        if (bool.Parse(ConfigurationManager.AppSettings["ShowScheduledPromosForUnsubscribedServiceTypes"]))
                                        {
                                            var existingServices = CurrentPlansResponseobj.Local.SubscriptionPlans.Select(s => s.ServiceType).Distinct().ToList();
                                            var unAddedServices = Services.Where(s => !existingServices.Contains(s.ServiceType.ToString().Replace("_", "-")));

                                            foreach (var service in unAddedServices)
                                            {
                                                if (service.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() && service.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() && service.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.OSN.ToString() && service.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.UFC.ToString() && service.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.Discovery.ToString() && service.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.BluTV.ToString() && service.ServiceType.ToString() != LP.WSC.Core.Utilites.PlanType.STC.ToString())
                                                {
                                                    CurrentPlansResponseobj.Local.SubscriptionPlans.Add(new SubscriptionPlanV2
                                                    {
                                                        ServiceType = service.ServiceType.ToString().Replace("_", "-"),
                                                        NextRenew = new List<PurchasablePlan> {new PurchasablePlan {Name = service.Name,
                                                    Price = (float)service.Cost,
                                                    Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString(),//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;*/
                                                    Validity = service.DurationInDays.ToString(),
                                                    Value = service.InitialValue,
                                                    Unit = UnitMaping(service.Unit),
                                                    IsChangeBase = false,
                                                    VATPercentage = service.VATPercentage,
                                                    PriceVATExc = service.CostVATExc,
                                                    PriceDetails = service.PriceDetails == null ? null: service.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType),
                                                    ZoneID = service.ZoneId ?? 0, } },
                                                        CurrentPlans = new List<SubscribedPlan> { new SubscribedPlan { Name = service.Name, Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString().Replace("_", "-"), Unit = UnitMaping(service.Unit), Validity = service.DurationInDays.ToString(),ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType),
                                                    ZoneID = service.ZoneId ?? 0,
                                                    simType = _simType,
                                                    canBoost= IfCanBoost
                                                    } }

                                                    });
                                                }
                                            }
                                        }



                                    }

                                }
                            }
                        }
                    }
                    #endregion
                    responseCode = resultCode.ErrorCode;
                    CurrentPlansResponseobj.Local.IsPlanPaused = IsPlanPaused;





                    return CurrentPlansResponseobj;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice-in-GetCurrentPlans", "MSISDN=" + MSISDN + ",ex=" + ex);
                    responseCode = "000";
                    return CurrentPlansResponseobj;
                }
            }
            else
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(MSISDN))
                    {
                        bool enablepayg = false;
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        GetSubscriptionDataResponse PostPaidCurrent = new GetSubscriptionDataResponse();
                        POPlanServices client = new POPlanServices();
                        Parallel.Invoke(() =>
                        {
                            if (_PostPaidProductCode.Contains(ProductCode))
                                PostPaidCurrent = CRMWrapper.GetSubscriptionDataByMSISDN(new GetSubscriptionDataRequest() { MSISDN = MSISDN });

                        },
                        () =>
                        {
                            currents = client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                        },
                        () =>
                        {

                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = Convert.ToInt16(ProductCode), MSISDN = MSISDN }, out resultCode);
                        }
                        );
                        double DATAorignalSize = 0;
                        double DataUsed = 0;
                        if (PostPaidCurrent != null)
                        {
                            using (WSCEntities db = new WSCEntities()) 
                            {
                                plantypes = db.PlanType.ToList();
                                CurrentPlansResponseobj.Local = new CurrentPlansResponseV3();
                                List<CustomerService> CustomerServices = new List<CustomerService>();
                                Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                                CurrentPlansResponseobj.Local.ProductCode = Convert.ToInt16(ProductCode);
                                CurrentPlansResponseobj.Local.HasBasePlan = false;
                                CurrentPlansResponseobj.Local.EnablePAYG = false;
                                CurrentPlansResponseobj.Local.PlanSuspension = null;
                                CurrentPlansResponseobj.Local.PlanVanity = (int)bookedNumber.VanityLevels.VanityID;

                                PredefinedPlan predefinedPlanDetails = PredefinedPlanService.FirstOrDefault(x => x.PlanPrice.NetCost == PostPaidCurrent.MonthlySubFees);

                                foreach (BundleDetails bundle in PostPaidCurrent.BundleDetails)
                                {

                                    string Servicetype = MapNobillPlanType(bundle.Type);
                                    if (Servicetype == "UNKNOWN")
                                        continue;

                                    var planType = plantypes.FirstOrDefault(x => x.Name == Servicetype);
                                    double Used = bundle.Used == "Unlimited" ? -1 : Convert.ToDouble(bundle.Used);
                                    double Remaining = bundle.Remaining == "Unlimited" ? -1 : Convert.ToDouble(bundle.Remaining);
                                    RemainingUnit = string.Empty;
                                    double orignalSize = bundle.Value == "Unlimited" ? -1 : Convert.ToDouble(bundle.Value);
                                    orignalUnit = string.Empty;
                                    LP.WSC.Core.POPlanServices.Service serviceDetails = new Service();
                                    serviceDetails = predefinedPlanDetails.ServiceList.FirstOrDefault(x => (int)x.ServiceType == planType.ID);
                                    if (serviceDetails == null)
                                    {
                                        serviceDetails = predefinedPlanDetails.ServiceList.FirstOrDefault(x => x.ServiceType.ToString() == "VOICE_IN_ROM");

                                    }
                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET)
                                    {
                                        Used = ConvertMillisecondsToMinutes(bundle.Used == "Unlimited" ? -1 : Convert.ToDouble(bundle.Used)); ;
                                        Remaining = ConvertMillisecondsToMinutes(bundle.Remaining == "Unlimited" ? -1 : Convert.ToDouble(bundle.Remaining));
                                        RemainingUnit = "milliseconds";
                                        orignalUnit = "milliseconds";
                                    }
                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                                    {
                                        // double remaining =  Convert.ToDouble(bundle.Remaining);
                                        Remaining = bundle.Remaining == "Unlimited" ? -1 : Convert.ToInt64(Convert.ToDouble(bundle.Remaining)) * 1048576;
                                        // double used = Convert.ToDouble(bundle.Used);
                                        Used = bundle.Used == "Unlimited" ? -1 : Convert.ToInt64(Convert.ToDouble(bundle.Used)) * 1048576;
                                        RemainingUnit = GetSizeType(bundle.Remaining == "Unlimited" ? -1 : Convert.ToDouble(Convert.ToDouble(bundle.Used))).Type;
                                        orignalSize = bundle.Value == "Unlimited" ? -1 : Convert.ToInt64(Convert.ToDouble(bundle.Value)) * 1048576;
                                        orignalUnit = GetSizeType(bundle.Value == "Unlimited" ? -1 : Convert.ToDouble(bundle.Value)).Type;

                                        if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                                        {
                                            DATAorignalSize = orignalSize;
                                            DataUsed = Used;
                                        }
                                    }
                                    if ((int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || (int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_IN_ROM)
                                    {
                                        orignalSize = ConvertMillisecondsToMinutes(bundle.Remaining == "Unlimited" ? -1 : Convert.ToDouble(bundle.Value));
                                    }
                                    if ((int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL || (int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_INT)
                                    {
                                        orignalSize = bundle.Remaining == "Unlimited" ? -1 : Convert.ToDouble(bundle.Value);
                                        Remaining = bundle.Remaining == "Unlimited" ? -1 : Convert.ToDouble(bundle.Remaining);
                                        orignalUnit = "SMS";
                                        Used = bundle.Used == "Unlimited" ? -1 : Convert.ToDouble(bundle.Used);
                                        RemainingUnit = "SMS";

                                    }
                                    if (bundle.Value != "Unlimited")
                                    {
                                        enablepayg = EnablePAYG(bundle.Value, bundle.Remaining);
                                    }





                                    CurrentPlansObj.Add(new SubscribedPlan
                                    {

                                        ID = serviceDetails.Id,
                                        Name = null,
                                        Remaining = Remaining,//bundle.Remaining == "Unlimited" ? -1 : Convert.ToDouble(bundle.Remaining),
                                        Type = Servicetype,//bundle.Type,
                                        Unit = orignalUnit,//bundle.Unit,
                                        RemainingUnit = RemainingUnit,//bundle.Unit,
                                        Validity = bundle.PlanValidity,
                                        Value = orignalSize,//bundle.Value == "Unlimited" ? -1 : Convert.ToDouble(bundle.Value),
                                        Price = 0,
                                        ExpiryDate = bundle.PlanValidity,
                                        IsChangeBase = false,
                                        isBooster = false,
                                        PriceVATExc = 0,
                                        VATPercentage = 0,
                                        ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), serviceDetails.ChargingType),
                                        ResetDate = null,
                                        ZoneID = 0,
                                        CountryCode = null,
                                        PausedRenewal = false,
                                        Used = Used,//bundle.Used == "Unlimited" ? -1 : Convert.ToDouble(bundle.Used),
                                        ServiceStatus = PostPaidCurrent.SubscriptionStatus,
                                        CanSwitch = false,
                                        IsScheduled = false,
                                        simType = _simType,
                                        PlanValidity = serviceDetails.DurationInDays,
                                        SubscriptionID = 0,
                                        canBoost = bundle.Value == "Unlimited" ? false : PostPaidCanBoost(bundle.Value, bundle.Remaining)


                                    }



                                   );



                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                                    {
                                        subscriptionPlan.SocialChannels = new List<SocialChannels>();
                                        foreach (var SocialChannel in SocialChannelsForPostpaid)
                                        {
                                            var _SocialChannel = new SocialChannels();
                                            _SocialChannel.Code = SocialChannel;
                                            _SocialChannel.IsLimited = false;
                                            subscriptionPlan.SocialChannels.Add(_SocialChannel);

                                        }


                                    }
                                    subscriptionPlan.NextRenew = new List<PurchasablePlan>();
                                    PurchasablePlan ObjPurchasablePlan = null;
                                    subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);
                                    subscriptionPlan.ServiceType = Servicetype;
                                    subscriptionPlan.CurrentPlans = CurrentPlansObj;
                                    SubscriptionPlansList.Add(subscriptionPlan);


                                    CurrentPlansObj = new List<SubscribedPlan>();
                                    subscriptionPlan = new SubscriptionPlanV2();

                                }



                                if (currents.CustomerServices != null && currents.CustomerServices.Count() > 0)
                                {
                                    foreach (LP.WSC.Core.POPlanServices.CustomerService POBundle in currents.CustomerServices)
                                    {


                                        if (POBundle.ServiceChargingType != eServiceChargingType.PAYG)
                                        {
                                            var planType = plantypes.FirstOrDefault(x => x.ID == (int)POBundle.ServiceType);

                                            if (planType != null)
                                            {
                                                SubscriptionPlanV2 currentPlanToModify = SubscriptionPlansList
                                                    .FirstOrDefault(plan => plan.CurrentPlans
                                                        .Any(p => string.Equals(p.Type, planType.Name, StringComparison.OrdinalIgnoreCase)));



                                                if (currentPlanToModify != null)
                                                {
                                                    double Remaining = POBundle.RemainingBalance;
                                                    RemainingUnit = string.Empty;
                                                    double orignalSize = POBundle.InitialBalance;
                                                    orignalUnit = string.Empty;
                                                    if (POBundle.ServiceStatus == eSubscriptionStatus.Terminated)
                                                        terminatedlist.Add(POBundle.CurrentServiceID);
                                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET)
                                                    {
                                                        Remaining = ConvertMillisecondsToMinutes(POBundle.RemainingBalance);
                                                        RemainingUnit = "milliseconds";
                                                    }
                                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                                                    {
                                                        Remaining = GetSizeType(POBundle.RemainingBalance).Size;
                                                        RemainingUnit = GetSizeType(POBundle.RemainingBalance).Type;
                                                        orignalSize = GetSizeType(POBundle.InitialBalance).Size;
                                                        orignalUnit = GetSizeType(POBundle.InitialBalance).Type;
                                                    }
                                                    if ((int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                                    {
                                                        orignalSize = ConvertMillisecondsToMinutes(POBundle.InitialBalance);
                                                    }
                                                    currentPlanToModify.CurrentPlans.Add(new SubscribedPlan
                                                    {
                                                        ID = POBundle.CurrentServiceID,
                                                        Name = POBundle.ServiceNameEn,
                                                        Remaining = Remaining,
                                                        Type = planType.Name,
                                                        Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(POBundle.MeasurementUnit) : orignalUnit,
                                                        RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? POBundle.MeasurementUnit.ToString() : RemainingUnit,
                                                        Validity = POBundle.ExpiresOn.Year == 9999 ? Validity : POBundle.ExpiresOn.ToWSCFormat(),
                                                        Value = string.IsNullOrEmpty(orignalSize.ToString()) ? POBundle.InitialBalance : orignalSize,
                                                        Price = (float)POBundle.ServiceCost,
                                                        ExpiryDate = POBundle.ExpiresOn.ToWSCFormat(),
                                                        IsChangeBase = IsChangeBase,
                                                        isBooster = POBundle.IsBooster,
                                                        PriceVATExc = POBundle.ServiceCostVATExc,
                                                        VATPercentage = POBundle.VATPercentage,
                                                        ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), POBundle.ServiceChargingType),
                                                        ResetDate = POBundle.RenewalDate.ToWSCFormat(),
                                                        ZoneID = POBundle.ZoneID ?? 0,
                                                        CountryCode = POBundle.CountryCode,
                                                        PausedRenewal = POBundle.PausedRenewal,
                                                        Used = POBundle.UsedBalance,
                                                        ServiceStatus = POBundle.ServiceStatus.ToString(),
                                                        CanSwitch = POBundle.CanSwitch,
                                                        IsScheduled = POBundle.IsScheduled,
                                                        simType = _simType,
                                                        PlanValidity = POBundle.DurationInDays,
                                                        SubscriptionID = POBundle.SubscriptionId
                                                    });
                                                }
                                                else
                                                {
                                                    double Remaining = POBundle.RemainingBalance;
                                                    RemainingUnit = string.Empty;
                                                    double orignalSize = POBundle.InitialBalance;
                                                    orignalUnit = string.Empty;
                                                    if (POBundle.ServiceStatus == eSubscriptionStatus.Terminated)
                                                        terminatedlist.Add(POBundle.CurrentServiceID);
                                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET)
                                                    {
                                                        Remaining = ConvertMillisecondsToMinutes(POBundle.RemainingBalance);
                                                        RemainingUnit = "milliseconds";
                                                    }
                                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                                                    {
                                                        Remaining = GetSizeType(POBundle.RemainingBalance).Size;
                                                        RemainingUnit = GetSizeType(POBundle.RemainingBalance).Type;
                                                        orignalSize = GetSizeType(POBundle.InitialBalance).Size;
                                                        orignalUnit = GetSizeType(POBundle.InitialBalance).Type;
                                                    }
                                                    if ((int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                                    {
                                                        orignalSize = ConvertMillisecondsToMinutes(POBundle.InitialBalance);
                                                    }
                                                    CurrentPlansObj.Add(new SubscribedPlan
                                                    {

                                                        ID = POBundle.CurrentServiceID,
                                                        Name = POBundle.ServiceNameEn,
                                                        Remaining = Remaining,
                                                        Type = planType.Name,
                                                        Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(POBundle.MeasurementUnit) : orignalUnit,
                                                        RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? POBundle.MeasurementUnit.ToString() : RemainingUnit,
                                                        Validity = POBundle.ExpiresOn.Year == 9999 ? Validity : POBundle.ExpiresOn.ToWSCFormat(),
                                                        Value = string.IsNullOrEmpty(orignalSize.ToString()) ? POBundle.InitialBalance : orignalSize,
                                                        Price = (float)POBundle.ServiceCost,
                                                        ExpiryDate = POBundle.ExpiresOn.ToWSCFormat(),
                                                        IsChangeBase = IsChangeBase,
                                                        isBooster = POBundle.IsBooster,
                                                        PriceVATExc = POBundle.ServiceCostVATExc,
                                                        VATPercentage = POBundle.VATPercentage,
                                                        ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), POBundle.ServiceChargingType),
                                                        ResetDate = POBundle.RenewalDate.ToWSCFormat(),
                                                        ZoneID = POBundle.ZoneID ?? 0,
                                                        CountryCode = POBundle.CountryCode,
                                                        PausedRenewal = POBundle.PausedRenewal,
                                                        Used = POBundle.UsedBalance,
                                                        ServiceStatus = POBundle.ServiceStatus.ToString(),
                                                        CanSwitch = POBundle.CanSwitch,
                                                        IsScheduled = POBundle.IsScheduled,
                                                        simType = _simType,
                                                        PlanValidity = POBundle.DurationInDays,
                                                        SubscriptionID = POBundle.SubscriptionId
                                                    });
                                                }
                                            }
                                        }
                                    }
                                }

                                CurrentPlansResponseobj.Local.SubscriptionPlans = SubscriptionPlansList;




                            }
                            CurrentPlansResponseobj.Local.PackagePrice = PostPaidCurrent.MonthlySubFees;
                            CurrentPlansResponseobj.Local.NextRenewalPackagePrice = 0;
                            CurrentPlansResponseobj.Local.PackName = PostPaidCurrent.PricePlanCode;
                            CurrentPlansResponseobj.Local.PlanPrice = PostPaidCurrent.MonthlySubFees; //Convert.ToDecimal(PostPaidCurrent.PricePlanName);
                            CurrentPlansResponseobj.Local.HasBasePlan = true;
                            CurrentPlansResponseobj.Local.EnablePAYG = enablepayg;

                            CurrentPlansResponseobj.Local.MonthlySubFees = PostPaidCurrent.MonthlySubFees;
                            CurrentPlansResponseobj.Local.UsageSubFee = PostPaidCurrent.UsageSubFee;
                            CurrentPlansResponseobj.Local.SubscriptionStatus = PostPaidCurrent.SubscriptionStatus;
                            CurrentPlansResponseobj.Local.BilledDues = PostPaidCurrent.BilledDues;
                            CurrentPlansResponseobj.Local.AdvancePaymentBalance = PostPaidCurrent.AdvancePaymentBalance;
                            CurrentPlansResponseobj.Local.UnpaidBillsNo = PostPaidCurrent.UnpaidBillsNo;



                            string dateFormat = "dd/MM/yyyy";
                            DateTime? nextBillDate = null;

                            if (PostPaidCurrent.NextBillDate != null)
                                nextBillDate = DateTime.ParseExact(PostPaidCurrent.NextBillDate, dateFormat, CultureInfo.InvariantCulture);


                            DateTime? billDueDate = null;
                            if (PostPaidCurrent.BillDueDate != null)
                                billDueDate = DateTime.ParseExact(PostPaidCurrent.BillDueDate, dateFormat, CultureInfo.InvariantCulture);


                            DateTime? lastInvoiceDate = null;
                            if (PostPaidCurrent.LastInvoiceDate != null)
                                lastInvoiceDate = DateTime.ParseExact(PostPaidCurrent.LastInvoiceDate, dateFormat, CultureInfo.InvariantCulture);



                            CurrentPlansResponseobj.Local.BillDueDate = billDueDate?.ToWSCFormat();
                            CurrentPlansResponseobj.Local.BillDueAction = PostPaidCurrent.BillDueAction;
                            CurrentPlansResponseobj.Local.NextBillDate = nextBillDate?.ToWSCFormat();
                            CurrentPlansResponseobj.Local.LastInvoiceDate = lastInvoiceDate?.ToWSCFormat();

                            if (DATAorignalSize != 0)
                                if (PostPaidCanUpgraedPlan(Convert.ToDecimal(DATAorignalSize), Convert.ToDecimal(DataUsed)))
                                {

                                    CurrentPlansResponseobj.UpgradePlanDetails = new UpgradePlanDetails();
                                    PredefinedPlan predefinedPlanDetails = PredefinedPlanService.FirstOrDefault(x => x.PlanPrice.NetCost == PostPaidCurrent.MonthlySubFees);
                                    PredefinedPlan NextpredefinedPlan = GetNextHigherPlan(PredefinedPlanService, predefinedPlanDetails.PlanPrice.NetCost);

                                    if (NextpredefinedPlan != null)
                                    {
                                        CurrentPlansResponseobj.UpgradePlanDetails.nextPlanName = NextpredefinedPlan.PlanPrice.MonthlyNetCost.ToString();
                                        CurrentPlansResponseobj.UpgradePlanDetails.amountToBePaid = (NextpredefinedPlan.PlanPrice.MonthlyNetCost - PostPaidCurrent.MonthlySubFees);
                                        CurrentPlansResponseobj.UpgradePlanDetails.nextPPLCode = NextpredefinedPlan.Code;
                                        List<BundelDetails> BundelDetail = new List<BundelDetails>();
                                        foreach (var Service in NextpredefinedPlan.ServiceList)
                                        {
                                            if (Service.ServiceCategory != eServiceCategory.Content)
                                            {
                                                var planType = plantypes.FirstOrDefault(x => x.ID == (int)Service.ServiceType);
                                                BundelDetails bundel = new BundelDetails();
                                                bundel.ID = Service.Id;
                                                bundel.Value = Service.InitialValue;
                                                bundel.Unit = UnitMaping(Service.Unit);
                                                bundel.Type = planType.Name;//Service.ServiceCategory.ToString();

                                                BundelDetail.Add(bundel);
                                            }
                                        }
                                        CurrentPlansResponseobj.UpgradePlanDetails.BundelDetail = BundelDetail;

                                    }
                                    else
                                    {
                                        CurrentPlansResponseobj.UpgradePlanDetails.nextPlanName = PostPaidCurrent.MonthlySubFees.ToString();
                                        CurrentPlansResponseobj.UpgradePlanDetails.amountToBePaid = 0;
                                    }


                                }

                            CurrentPlansResponseobj.NeedToDowngradeplan = false;//PostPaidCanDowngraedPlan(PostPaidCurrent.BillDueDate, PostPaidCurrent.MonthlySubFees, PostPaidCurrent.UsageSubFee);

                            responseCode = "000";
                            return CurrentPlansResponseobj;

                        }
                        else
                        {
                            responseCode = "000";
                            return CurrentPlansResponseobj;
                        }
                    }
                    else
                    {
                        responseCode = "-1";
                        return new LocalResponse();
                    }

                }

                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice-in-GetCurrentPlans", "MSISDN=" + MSISDN + ",ex=" + ex);
                    responseCode = "000";
                    return CurrentPlansResponseobj;
                }
            }
        }
        public bool EnablePAYG(string Value, string Remaining)
        {
            // Parse the string properties to numeric values
            //if (decimal.TryParse(Value, out decimal totalValue) && decimal.TryParse(Remaining, out decimal remainingValue))
            //{
            // Calculate the used amount
            decimal usedValue = Convert.ToDecimal(Value) - Convert.ToDecimal(Remaining);

            // Calculate the percentage used
            decimal percentageUsed = (usedValue / Convert.ToDecimal(Value)) * 100;

            // Check if the used percentage is 80% or more
            return percentageUsed >= _EnablePAYGPercentage;
            //}


        }



        public bool PostPaidCanBoost(string Value, string Remaining)
        {
            // Parse the string properties to numeric values
            //if (decimal.TryParse(Value, out decimal totalValue) && decimal.TryParse(Remaining, out decimal remainingValue))
            //{
            // Calculate the used amount
            decimal usedValue = Convert.ToDecimal(Value) - Convert.ToDecimal(Remaining);

            // Calculate the percentage used
            decimal percentageUsed = (usedValue / Convert.ToDecimal(Value)) * 100;

            // Check if the used percentage is 80% or more
            return percentageUsed >= _CanBoostPercentage;
            //}


        }
        public bool PostPaidCanUpgraedPlan(decimal MonthlySubFees, decimal Usagebasedsubscriptionfees)
        {
            // Parse the string properties to numeric values

            // Calculate the used amount
            decimal usedValue = Usagebasedsubscriptionfees;

            // Calculate the percentage used
            decimal percentageUsed = (usedValue / MonthlySubFees) * 100;

            // Check if the used percentage is 80% or more
            return percentageUsed >= _UpgraegeplanPercentage;


            // Handle the case where parsing fails

        }

        public bool PostPaidCanDowngraedPlan(string BillDueDate, decimal MonthlySubFees, decimal Usagebasedsubscriptionfees)
        {
            if (BillDueDate != null)
            {
                string dateFormat = "dd/MM/yyyy";
                DateTime Date = DateTime.ParseExact(BillDueDate, dateFormat, CultureInfo.InvariantCulture);
                // DateTime Date = Convert.ToDateTime(BillDueDate).AddDays(_DaysofDowngraegeplan);
                if (Date >= DateTime.Now)
                {
                    decimal usedValue = Usagebasedsubscriptionfees;

                    // Calculate the percentage used
                    decimal percentageUsed = (usedValue / MonthlySubFees) * 100;

                    // Check if the used percentage is 80% or more
                    return percentageUsed < _DowngeplanPercentage;
                }
                else
                    return false;

            }
            else
                return false;
        }

        public string MapNobillPlanType(string ServiceType)
        {
            switch (ServiceType)
            {
                case "505":
                    return "DATA";
                case "517":
                    return "VOICE-LCL";
                case "518":
                    return "SMS-LCL";
                case "519":
                    return "DATA-SOCIAL";
                case "503":
                    return "VOICE-IN-ROM";
                // You can add more cases here if needed
                default:
                    return "UNKNOWN";
            }
        }

        public AvailablePlansResponse GetAvailableAllPlans(string MSISDN, string planVanity, string serviceTypes, int regId, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            List<Service> AvailableService = null;
            string _simType = "both";
            if (string.IsNullOrEmpty(serviceTypes) || serviceTypes.StartsWith(",") || !(Regex.Match(serviceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(serviceTypes.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return result;
            }
            List<int> ListIDs = serviceTypes.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
                using (POPlanServices client = new POPlanServices())
                {
                    var productDetails = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ProductId = Convert.ToString(client.GetProductCodeByMSISDN(regId, MSISDN)) });

                    var eligiblityrules = productDetails.ProductAttributes.FirstOrDefault(x => x.Key.ToLower() == "eligiblityrules");
                    if (eligiblityrules != null)
                    {
                        _simType = eligiblityrules.Value.Replace("{\"SimType\":\"", "").Replace("\"}", "");
                        if (_simType == "ESim,physicalSim")
                            _simType = "both";
                    }
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        Dictionary<string, string> filters = new Dictionary<string, string>();
                        filters.Add("IncludeNextServices", "true");
                        AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceTypes = ListIDs, ProductCode = client.GetProductCode(regId), IncludeDisabledServices = true, Filters = filters }, out resultCode);
                        responseCode = resultCode.ErrorCode;
                    }
                    else
                    {
                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = client.GetProductCode(regId), IncludeDisabledServices = true }, out resultCode);
                        responseCode = resultCode.ErrorCode;

                    }
                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {

                    List<Service> lstExcludedPlans = AvailableService.Where(p => ServiceIdToExcluded.Any(c => c == p.Id)).ToList();
                    lstExcludedPlans.ForEach(p => AvailableService.Remove(p));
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
                        purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        purchasablePlan.VATPercentage = service.VATPercentage;
                        purchasablePlan.PriceVATExc = service.CostVATExc;
                        purchasablePlan.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                        purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                        purchasablePlan.ZoneID = service.ZoneId ?? 0;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        purchasablePlan.simType = _simType;

                        plans.Add(purchasablePlan);
                    }
                }
                result.AvailablePlans = plans;
                return result;
            }
        }


        public OutOfBundelResponse GetOutOfBundlePlan(string MSISDN, int regId, bool IncludeExpiredPromo, bool isIncludePromotion, out string responseCode)
        {
            OutOfBundelResponse CurrentPlansResponseobj = new OutOfBundelResponse();
            List<SubscriptionPlanV2> SubscriptionPlansList = new List<SubscriptionPlanV2>();
            SubscriptionPlanV2 subscriptionPlan = new SubscriptionPlanV2();
            List<SubscribedPlan> CurrentPlansObj = new List<SubscribedPlan>();
            SubscribedPlan SubscribedPlanObj = new SubscribedPlan();
            PurchasablePlan NextRenew = new PurchasablePlan();
            //PlanPrice planPrice = null;
            ResultCode resultCode = new ResultCode();
            CustomerSubscriptionInfo currents = null;
            List<int> IsChangeBaseList = new List<int>();
            List<int> NextPlansList = new List<int>();
            List<int> terminatedlist = new List<int>();
            AvailablePlansResponse availableAllPlans = new AvailablePlansResponse();
            AvailablePlansResponse availableAllPlansVanity = new AvailablePlansResponse();
            bool IsChangeBase = false;
            bool IsPlanPaused = false;
            string Code = string.Empty;
            PurchasablePlan AvailablePlansZones = null;
            PurchasablePlan AvailablePlans = null;
            bool IfCanBoost = false;
            bool ifhadSubscriptionId;
            List<DataAccess.PlanType> plantypes = null;
            string RemainingUnit = string.Empty;
            string orignalUnit = string.Empty;
            Core.POPlanServices.PlanPrice nextRenewalPrice = null;
            string _simType = "both";
            ResultCode _resultCode;
            try
            {

                #region Content Services

                //----------------------------------------------------------------------Content Services Changes -----------------------------------
                WSCEntities context = new WSCEntities();
                Booked_Numbers numberdetails = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.BookingStatus == 1 && x.ReservationStatus == 3);
                if (numberdetails == null)
                {
                    responseCode = "000";
                    return CurrentPlansResponseobj;
                }

                List<DataAccess.PlanType> planTypes = context.PlanType.ToList();
                List<Core.POPlanServices.Service> ListOfAvailableServiceThatLeft = new List<Core.POPlanServices.Service>();
                List<string> plantypesName = planTypes.Where(x => ContentServicesId.Contains(x.ID)).Select(x => x.Name).ToList();
                if (plantypesName.Count > 0)
                {
                    ResultCode ResultCode = null;
                    ResultCode priceResultCode;

                    POPlanServices client1 = new POPlanServices();
                    currents = client1.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                    //if (EnableNewPoService)
                    //{
                    //    if (IsKuwait)
                    //        planPrice = client1.GetPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = 1 } }, isIncludePromotion, out priceResultCode);//DK-22844
                    //    else
                    //        planPrice = client1.GetLastSubscriptionPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = client1.GetProductCodeByMSISDN(regId, MSISDN), MSISDN = MSISDN } }, isIncludePromotion, out priceResultCode);//DK-22844
                    //}
                    //else
                    //{
                    //    planPrice = client1.GetPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = client1.GetProductCodeByMSISDN(regId, MSISDN), MSISDN = MSISDN } }, isIncludePromotion, out priceResultCode);//DK-22844
                    //}
                    List<LP.WSC.Core.POPlanServices.CustomerService> ListOfContentServices = new List<LP.WSC.Core.POPlanServices.CustomerService>();
                    ListOfContentServices = currents.CustomerServices.Where(x => plantypesName.Contains(x.ServiceType.ToString())).ToList<CustomerService>();

                    List<Core.POPlanServices.Service> ListOfAvailableService = new List<Core.POPlanServices.Service>();
                    ListOfAvailableService = client1.GetServices(new ServiceRequest { MSISDN = MSISDN, ProductCode = client1.GetProductCodeByMSISDN(regId, MSISDN), ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.StandaloneRenewable, eServiceChargingType.RenewableBundle } }, out resultCode);
                    ListOfAvailableService = ListOfAvailableService.Where(x => plantypesName.Contains(x.ServiceType.ToString()) && x.ServiceCategory == eServiceCategory.Content).ToList();

                    //--------------------Angami As Promation ---------------------------------------------------------
                    //var planPriceForContentServices = client1.GetPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = client1.GetProductCode(regId), MSISDN = MSISDN } }, out priceResultCode);
                    //var objFreePlanPromos = planPrice.Promotions.Where(p => p.FreeServiceId != 0).ToList();
                    //List<Service> freePlansServices = new List<Core.POPlanServices.Service>();


                    if (numberdetails.ProductCode == "10" || numberdetails.ProductCode == "11")
                    {
                        var PostPaidCurrent = CRMWrapper.GetSubscriptionDataByMSISDN(new GetSubscriptionDataRequest() { MSISDN = MSISDN });

                        nextRenewalPrice = client1.GetPackagePrice(new SubscribeRequest() { CustomerInfo = new SRECustomerInfo() { MSISDN = MSISDN, ProductCode = 10 }, PackCode = PostPaidCurrent.PricePlanCode }, true, out _resultCode);

                    }
                    else
                        nextRenewalPrice = client1.GetNextRenewablePlansPriceWithOptions(MSISDN, IncludeExpiredPromo, isIncludePromotion, out resultCode);

                    LP.WSC.Core.POPlanServices.PlanPrice freePlansServicesWithExpiredPromo = new LP.WSC.Core.POPlanServices.PlanPrice();

                    /* if (IncludeExpiredPromo)*/
                    freePlansServicesWithExpiredPromo = nextRenewalPrice;//client1.GetNextRenewablePlansPriceWithOptions(MSISDN, IncludeExpiredPromo, isIncludePromotion, out ResultCode);
                                                                         //else freePlansServices = client1.GetServices(new ServiceRequest() { ServiceIds = objFreePlanPromos.Select(p => p.FreeServiceId).ToList(), MSISDN = MSISDN }, out ResultCode);


                    CurrentPlansResponseobj.ContentServices = new List<SubscriptionPlanV2>();
                    SubscriptionPlanV2 SubscriptionContentService = new SubscriptionPlanV2();
                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();

                    if (ListOfContentServices.Count > 0)
                    {

                        foreach (CustomerService ContentService in ListOfContentServices)
                        {
                            var oContentService = CurrentPlansResponseobj.ContentServices.FirstOrDefault(x => x.CurrentPlans.Any(y => y.ChargingType == ContentService.ServiceChargingType.ToString() && y.Type == ContentService.ServiceType.ToString()) /*&& x.ServiceType == ContentService.ServiceType.ToString()*/);
                            if (CurrentPlansResponseobj.ContentServices.Any(x => x.CurrentPlans.Any(y => y.Type == ContentService.ServiceType.ToString())) && oContentService != null)
                            {
                                var CurrentPlan = oContentService.CurrentPlans;

                                SubscriptionContentService = new SubscriptionPlanV2();
                                SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                SubscriptionContentService.NextRenew = new List<PurchasablePlan>();


                                SubscribedPlan subscribedPlan = new SubscribedPlan();
                                subscribedPlan.IsCVMPromotion = ContentService.FreePlan?.IsCVM ?? false;
                                subscribedPlan.Price = (float)ContentService.ServiceCost;
                                subscribedPlan.Name = ContentService.ServiceNameEn;
                                subscribedPlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), ContentService.ServiceChargingType);
                                subscribedPlan.CountryCode = ContentService.CountryCode;
                                subscribedPlan.ID = ContentService.CurrentServiceID;
                                subscribedPlan.isBooster = ContentService.IsBooster;
                                subscribedPlan.ExpiryDate = ContentService.ExpiresOn.ToWSCFormat();
                                subscribedPlan.PausedRenewal = ContentService.PausedRenewal;
                                subscribedPlan.PriceVATExc = ContentService.ServiceCostVATExc;
                                subscribedPlan.ZoneID = ContentService.ZoneID ?? 0;
                                subscribedPlan.Remaining = ContentService.RemainingBalance;
                                subscribedPlan.RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? ContentService.MeasurementUnit.ToString() : RemainingUnit;
                                subscribedPlan.ResetDate = ContentService.RenewalDate.ToWSCFormat();
                                subscribedPlan.SubscriptionID = ContentService.SubscriptionId;
                                subscribedPlan.Type = ContentService.ServiceType.ToString();
                                subscribedPlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(ContentService.MeasurementUnit) : orignalUnit;
                                subscribedPlan.Used = ContentService.UsedBalance;
                                subscribedPlan.Validity = ContentService.ExpiresOn.Year == 9999 ? Validity : ContentService.ExpiresOn.ToWSCFormat();
                                subscribedPlan.VATPercentage = ContentService.VATPercentage;
                                subscribedPlan.Value = string.IsNullOrEmpty(ContentService.InitialBalance.ToString()) ? ContentService.InitialBalance : ContentService.InitialBalance;
                                subscribedPlan.IsChangeBase = IsChangeBase;
                                subscribedPlan.ServiceStatus = ContentService.ServiceStatus.ToString();
                                subscribedPlan.Commitment = 1;
                                subscribedPlan.simType = _simType;
                                subscribedPlan.PromotionCode = ContentService.PromotionId.ToString() + '_'; /*+ ContentService.PluginCode;*/
                                subscribedPlan.CanSwitch = ContentService.CanSwitch;
                                subscribedPlan.IsScheduled = ContentService.IsScheduled;
                                if (ContentService.FreePlan != null) subscribedPlan.PromotionDuration = ContentService.FreePlan.PromotionDuration;
                                subscribedPlan.PromotionExpiryDate = ContentService.ExpiresOn.ToWSCFormat();
                                subscribedPlan.IsNeedTopUp = ContentService.IsNeedTopup;


                                CurrentPlan.Add(subscribedPlan);

                            }
                            else
                            {


                                SubscriptionContentService = new SubscriptionPlanV2();
                                SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                //SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();

                                SubscribedPlan subscribedPlan = new SubscribedPlan();
                                subscribedPlan.IsCVMPromotion = ContentService.FreePlan?.IsCVM ?? false;
                                subscribedPlan.Price = (float)ContentService.ServiceCost;
                                subscribedPlan.Name = ContentService.ServiceNameEn;
                                subscribedPlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), ContentService.ServiceChargingType);
                                subscribedPlan.CountryCode = ContentService.CountryCode;
                                subscribedPlan.ID = ContentService.CurrentServiceID;
                                subscribedPlan.isBooster = ContentService.IsBooster;
                                subscribedPlan.ExpiryDate = ContentService.ExpiresOn.ToWSCFormat();
                                subscribedPlan.PausedRenewal = ContentService.PausedRenewal;
                                subscribedPlan.PriceVATExc = ContentService.ServiceCostVATExc;
                                subscribedPlan.ZoneID = ContentService.ZoneID ?? 0;
                                subscribedPlan.Remaining = ContentService.RemainingBalance;
                                subscribedPlan.RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? ContentService.MeasurementUnit.ToString() : RemainingUnit;
                                subscribedPlan.ResetDate = ContentService.RenewalDate.ToWSCFormat();
                                subscribedPlan.SubscriptionID = ContentService.SubscriptionId;
                                subscribedPlan.Type = ContentService.ServiceType.ToString();
                                subscribedPlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(ContentService.MeasurementUnit) : orignalUnit;
                                subscribedPlan.Used = ContentService.UsedBalance;
                                subscribedPlan.Validity = ContentService.ExpiresOn.Year == 9999 ? Validity : ContentService.ExpiresOn.ToWSCFormat();
                                subscribedPlan.VATPercentage = ContentService.VATPercentage;
                                subscribedPlan.Value = string.IsNullOrEmpty(ContentService.InitialBalance.ToString()) ? ContentService.InitialBalance : ContentService.InitialBalance;
                                subscribedPlan.IsChangeBase = IsChangeBase;
                                subscribedPlan.ServiceStatus = ContentService.ServiceStatus.ToString();
                                subscribedPlan.Commitment = 1;
                                subscribedPlan.simType = _simType;
                                subscribedPlan.CanSwitch = ContentService.CanSwitch;
                                subscribedPlan.IsScheduled = ContentService.IsScheduled;
                                if (ContentService.FreePlan != null) subscribedPlan.PromotionDuration = ContentService.FreePlan.PromotionDuration;
                                subscribedPlan.PromotionExpiryDate = ContentService.ExpiresOn.ToWSCFormat();
                                SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
                                subscribedPlan.IsNeedTopUp = ContentService.IsNeedTopup;

                                ListOfAvailableServiceThatLeft = ListOfAvailableService;
                                foreach (Service AvailableService in ListOfAvailableService)
                                {

                                    //if (SubscriptionContentService.CurrentPlans != null && SubscriptionContentService.CurrentPlans.Count == 1 && SubscriptionContentService.CurrentPlans.FirstOrDefault(x => x.ChargingType == "Promotion") != null)
                                    //{
                                    //    //ListOfAvailableServiceThatLeft.Remove(AvailableService);
                                    //}
                                    /*else*/
                                    if (AvailableService.ServiceType.ToString() == SubscriptionContentService.CurrentPlans.Select(x => x.Type).FirstOrDefault())
                                    {
                                        //if (SkipCheckContentInNextPlan || nextRenewalPrice.ServiceIds.Contains(AvailableService.Id))
                                        //{
                                        PurchasablePlan purchasablePlan = new PurchasablePlan();
                                        //SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                        bool IsCVMPromotion = freePlansServicesWithExpiredPromo?.Promotions?.FirstOrDefault(x => x.FreeServiceId == AvailableService.Id)?.FreePlan?.IsCVM ?? false;
                                        purchasablePlan.IsCVMPromotion = IsCVMPromotion;
                                        purchasablePlan.Name = AvailableService.Name;
                                        purchasablePlan.Price = (float)AvailableService.Cost;
                                        purchasablePlan.CountryCode = AvailableService.CountryCode;
                                        purchasablePlan.Type = (int)AvailableService.ServiceType == planTypes.FirstOrDefault(p => p.ID == (int)AvailableService.ServiceType).ID ? planTypes.FirstOrDefault(p => p.ID == (int)AvailableService.ServiceType).Name.ToString() : AvailableService.ServiceType.ToString();
                                        purchasablePlan.Validity = ListOfContentServices.FirstOrDefault().ExpiresOn.Year == 9999 ? Validity : ListOfContentServices.FirstOrDefault().ExpiresOn.ToWSCFormat();
                                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? AvailableService.InitialValue : ListOfContentServices.FirstOrDefault().InitialBalance;
                                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(ListOfContentServices.FirstOrDefault().MeasurementUnit) : orignalUnit;
                                        purchasablePlan.IsChangeBase = false;
                                        purchasablePlan.VATPercentage = AvailableService.VATPercentage;
                                        purchasablePlan.PriceVATExc = AvailableService.CostVATExc;
                                        purchasablePlan.PriceDetails = AvailableService.PriceDetails == null ? null : AvailableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                        purchasablePlan.ZoneID = AvailableService.ZoneId ?? 0;
                                        purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), AvailableService.ChargingType);
                                        purchasablePlan.ID = AvailableService.Id;
                                        purchasablePlan.simType = _simType;
                                        purchasablePlan.ServiceStatus = "NextRenew";

                                        SubscriptionContentService.NextRenew.Add(purchasablePlan);
                                        SubscriptionContentService.ServiceType = purchasablePlan.Type;//(int)AvailableService.ServiceType == planTypes.FirstOrDefault(p => p.ID == (int)AvailableService.ServiceType).ID ? planTypes.FirstOrDefault(p => p.ID == (int)AvailableService.ServiceType).Name.ToString() : AvailableService.ServiceType.ToString();
                                                                                                      // ListOfAvailableServiceThatLeft.Remove(AvailableService);
                                                                                                      //}
                                    }
                                }
                                if (SubscriptionContentService.ServiceType == null)
                                {
                                    SubscriptionContentService.ServiceType = subscribedPlan.Type;
                                }
                                subscriptionPlan.IsNextRenewalPlanSameToCurrent = true;

                                CurrentPlansResponseobj.ContentServices.Add(SubscriptionContentService);
                            }
                        }
                        //}
                    }

                    if (freePlansServicesWithExpiredPromo.Promotions != null)
                    {
                        if (CurrentPlansResponseobj.ContentServices.Count > 0)
                        {
                            try
                            {
                                foreach (var ContentService in CurrentPlansResponseobj.ContentServices)
                                {
                                    foreach (var freePlansService in freePlansServicesWithExpiredPromo.Promotions)
                                    {

                                        if (freePlansService.FreePlan != null && (freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.OSN.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.UFC.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.Discovery.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.BluTV.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.STC.ToString()))
                                        {

                                            List<Service> freePlansServices = new List<Core.POPlanServices.Service>();
                                            freePlansServices = client1.GetServices(new ServiceRequest() { ServiceIds = new List<int> { freePlansService.FreePlan.ID }, MSISDN = MSISDN }, out ResultCode);
                                            var PlansService = freePlansServices.FirstOrDefault();
                                            if (ContentService.CurrentPlans.Count == 0 || (CurrentPlansResponseobj.ContentServices.Any(x => x.CurrentPlans.Select(y => y.Type == freePlansService.FreePlan.Type.ToString()) != null)))
                                            {
                                                SubscriptionContentService = new SubscriptionPlanV2();
                                            }
                                            if (SubscriptionContentService.CurrentPlans == null)
                                            {
                                                SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                                SubscriptionContentService.ServiceType = freePlansService.FreePlan.Type.ToString();
                                                if (SubscriptionContentService?.CurrentPlans == null || SubscriptionContentService?.CurrentPlans.Count == 0) SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                                if (SubscriptionContentService != null)
                                                {
                                                    if (SubscriptionContentService.IsNextRenewalPlanSameToCurrent != false)
                                                    {
                                                        if (SubscriptionContentService.CurrentPlans.Select(x => x.ID).Contains(freePlansService.FreePlan.ID)) SubscriptionContentService.IsNextRenewalPlanSameToCurrent = true;
                                                        else SubscriptionContentService.IsNextRenewalPlanSameToCurrent = false;
                                                    }

                                                    PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                                    //Fill from freePlanService
                                                    var purchasablePlan = SubscriptionContentService.CurrentPlans.Select(x => x.Validity).FirstOrDefault();
                                                    if (SubscriptionContentService.NextRenew == null) SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                                    DateTime? promotionExpiryDate = null;

                                                    if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.InActive && freePlansService.IsAllowed)
                                                    {
                                                        SubscriptionContentService.CurrentPlans.Add(new SubscribedPlan()
                                                        {
                                                            IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                            Name = PlansService.Name,
                                                            Price = (float)PlansService.Cost,
                                                            Type = freePlansService.FreePlan.Type,
                                                            Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                            Value = PlansService.InitialValue,
                                                            Unit = UnitMaping(PlansService.Unit),
                                                            IsChangeBase = false,
                                                            VATPercentage = PlansService.VATPercentage,
                                                            PriceVATExc = PlansService.CostVATExc,
                                                            PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                            ID = freePlansService.FreeServiceId,
                                                            ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                            Commitment = freePlansService.FreePlan.Commitment,
                                                            PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                            ZoneID = PlansService.ZoneId ?? 0,
                                                            PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                            PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode,
                                                            simType = _simType,


                                                        });
                                                    }
                                                    else
                                                    {
                                                        SubscriptionContentService.NextRenew.Add(new PurchasablePlan()
                                                        {
                                                            IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                            Name = PlansService.Name,
                                                            Price = (float)PlansService.Cost,
                                                            Type = freePlansService.FreePlan.Type,
                                                            Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                            Value = PlansService.InitialValue,
                                                            Unit = UnitMaping(PlansService.Unit),
                                                            IsChangeBase = false,
                                                            VATPercentage = PlansService.VATPercentage,
                                                            PriceVATExc = PlansService.CostVATExc,
                                                            PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                            ID = freePlansService.FreeServiceId,
                                                            ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                            Commitment = freePlansService.FreePlan.Commitment,
                                                            PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                            ZoneID = PlansService.ZoneId ?? 0,
                                                            simType = _simType,
                                                            PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                            PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode


                                                        });
                                                    }


                                                }
                                                //if (SubscriptionContentService.CurrentPlans.Count == 0)
                                                CurrentPlansResponseobj.ContentServices.Add(SubscriptionContentService);

                                                if (SubscriptionContentService.CurrentPlans.FirstOrDefault(x => x.ID == freePlansService.FreeServiceId) != null)
                                                {
                                                    SubscriptionContentService.IsNextRenewalPlanSameToCurrent = true;
                                                }
                                            }
                                            else if (ContentService.CurrentPlans.Select(x => x.Type).FirstOrDefault() == freePlansService.FreePlan.Type.ToString())
                                            {
                                                ContentService.ServiceType = freePlansService.FreePlan.Type.ToString();
                                                if (ContentService?.CurrentPlans == null || ContentService?.CurrentPlans.Count == 0) ContentService.CurrentPlans = new List<SubscribedPlan>();
                                                if (ContentService != null)
                                                {
                                                    if (ContentService.IsNextRenewalPlanSameToCurrent != false)
                                                    {
                                                        if (ContentService.CurrentPlans.Select(x => x.ID).Contains(freePlansService.FreePlan.ID)) SubscriptionContentService.IsNextRenewalPlanSameToCurrent = true;
                                                        else ContentService.IsNextRenewalPlanSameToCurrent = false;
                                                    }

                                                    PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                                    //Fill from freePlanService
                                                    var purchasablePlan = ContentService.CurrentPlans.Select(x => x.Validity).FirstOrDefault();
                                                    if (ContentService.NextRenew == null) SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                                    DateTime? promotionExpiryDate = null;
                                                    if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.InActive && freePlansService.IsAllowed)
                                                    {
                                                        ContentService.CurrentPlans.Add(new SubscribedPlan()
                                                        {
                                                            IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                            Name = PlansService.Name,
                                                            Price = (float)PlansService.Cost,
                                                            Type = freePlansService.FreePlan.Type,
                                                            Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                            Value = PlansService.InitialValue,
                                                            Unit = UnitMaping(PlansService.Unit),
                                                            IsChangeBase = false,
                                                            VATPercentage = PlansService.VATPercentage,
                                                            PriceVATExc = PlansService.CostVATExc,
                                                            PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                            ID = freePlansService.FreeServiceId,
                                                            ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                            Commitment = freePlansService.FreePlan.Commitment,
                                                            PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                            ZoneID = PlansService.ZoneId ?? 0,
                                                            PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                            PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode,
                                                            simType = _simType

                                                        });
                                                    }
                                                    else
                                                    {
                                                        ContentService.NextRenew.Add(new PurchasablePlan()
                                                        {
                                                            IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                            Name = PlansService.Name,
                                                            Price = (float)PlansService.Cost,
                                                            Type = freePlansService.FreePlan.Type,
                                                            Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                            Value = PlansService.InitialValue,
                                                            Unit = UnitMaping(PlansService.Unit),
                                                            IsChangeBase = false,
                                                            VATPercentage = PlansService.VATPercentage,
                                                            PriceVATExc = PlansService.CostVATExc,
                                                            PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                            ID = freePlansService.FreeServiceId,
                                                            ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                            Commitment = freePlansService.FreePlan.Commitment,
                                                            PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                            ZoneID = PlansService.ZoneId ?? 0,
                                                            simType = _simType,
                                                            PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                            PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode


                                                        });

                                                    }



                                                }
                                                if (ContentService.CurrentPlans.Count == 0)
                                                    CurrentPlansResponseobj.ContentServices.Add(SubscriptionContentService);

                                                if (ContentService.CurrentPlans.FirstOrDefault(x => x.ID == freePlansService.FreeServiceId) != null)
                                                {
                                                    ContentService.IsNextRenewalPlanSameToCurrent = true;
                                                }
                                            }


                                        }

                                    }
                                }
                            }
                            catch (Exception exp) { }
                        }
                        else
                        {
                            foreach (var freePlansService in freePlansServicesWithExpiredPromo.Promotions)
                            {

                                if (freePlansService.FreePlan != null && (freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.ANGHAMI.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.STARZPLAY.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.OSN.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.UFC.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.Discovery.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.BluTV.ToString() || freePlansService.FreePlan.Type.ToString() == LP.WSC.Core.Utilites.PlanType.STC.ToString()))
                                {

                                    List<Service> freePlansServices = new List<Core.POPlanServices.Service>();
                                    freePlansServices = client1.GetServices(new ServiceRequest() { ServiceIds = new List<int> { freePlansService.FreePlan.ID }, MSISDN = MSISDN }, out ResultCode);
                                    var PlansService = freePlansServices.FirstOrDefault();
                                    if (SubscriptionContentService.CurrentPlans.Count == 0 || !(CurrentPlansResponseobj.ContentServices.Any(x => x.CurrentPlans.Select(y => y.Type == freePlansService.FreePlan.Type.ToString()) != null)))
                                    {
                                        SubscriptionContentService = new SubscriptionPlanV2();
                                    }
                                    if (SubscriptionContentService.CurrentPlans == null)
                                    {
                                        SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                        SubscriptionContentService.ServiceType = freePlansService.FreePlan.Type.ToString();
                                        if (SubscriptionContentService?.CurrentPlans == null || SubscriptionContentService?.CurrentPlans.Count == 0) SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                        if (SubscriptionContentService != null)
                                        {
                                            if (SubscriptionContentService.IsNextRenewalPlanSameToCurrent != false)
                                            {
                                                if (SubscriptionContentService.CurrentPlans.Select(x => x.ID).Contains(freePlansService.FreePlan.ID)) SubscriptionContentService.IsNextRenewalPlanSameToCurrent = true;
                                                else SubscriptionContentService.IsNextRenewalPlanSameToCurrent = false;
                                            }

                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                            //Fill from freePlanService
                                            var purchasablePlan = SubscriptionContentService.CurrentPlans.Select(x => x.Validity).FirstOrDefault();
                                            if (SubscriptionContentService.NextRenew == null) SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                            DateTime? promotionExpiryDate = null;
                                            if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.InActive && freePlansService.IsAllowed)
                                            {
                                                SubscriptionContentService.CurrentPlans.Add(new SubscribedPlan()
                                                {
                                                    IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                    Name = PlansService.Name,
                                                    Price = (float)PlansService.Cost,
                                                    Type = freePlansService.FreePlan.Type,
                                                    Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                    Value = PlansService.InitialValue,
                                                    Unit = UnitMaping(PlansService.Unit),
                                                    IsChangeBase = false,
                                                    VATPercentage = PlansService.VATPercentage,
                                                    PriceVATExc = PlansService.CostVATExc,
                                                    PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                    ID = freePlansService.FreeServiceId,
                                                    ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                    Commitment = freePlansService.FreePlan.Commitment,
                                                    PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                    ZoneID = PlansService.ZoneId ?? 0,
                                                    simType = _simType,
                                                    PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                    PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode


                                                });

                                            }
                                            else
                                            {

                                                SubscriptionContentService.NextRenew.Add(new PurchasablePlan()
                                                {
                                                    IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                    Name = PlansService.Name,
                                                    Price = (float)PlansService.Cost,
                                                    Type = freePlansService.FreePlan.Type,
                                                    Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                    Value = PlansService.InitialValue,
                                                    Unit = UnitMaping(PlansService.Unit),
                                                    IsChangeBase = false,
                                                    VATPercentage = PlansService.VATPercentage,
                                                    PriceVATExc = PlansService.CostVATExc,
                                                    PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                    ID = freePlansService.FreeServiceId,
                                                    ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                    Commitment = freePlansService.FreePlan.Commitment,
                                                    PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                    ZoneID = PlansService.ZoneId ?? 0,
                                                    simType = _simType,
                                                    PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                    PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode


                                                });
                                            }


                                        }


                                        CurrentPlansResponseobj.ContentServices.Add(SubscriptionContentService);

                                        if (SubscriptionContentService.CurrentPlans.FirstOrDefault(x => x.ID == freePlansService.FreeServiceId) != null)
                                        {
                                            SubscriptionContentService.IsNextRenewalPlanSameToCurrent = true;
                                            SubscriptionContentService = new SubscriptionPlanV2();
                                            SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                            SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                        }
                                    }
                                    else if (SubscriptionContentService.CurrentPlans.Select(x => x.Type).FirstOrDefault() == freePlansService.FreePlan.Type.ToString())
                                    {
                                        SubscriptionContentService.ServiceType = freePlansService.FreePlan.Type.ToString();
                                        if (SubscriptionContentService?.CurrentPlans == null || SubscriptionContentService?.CurrentPlans.Count == 0) SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                        if (SubscriptionContentService != null)
                                        {
                                            if (SubscriptionContentService.IsNextRenewalPlanSameToCurrent != false)
                                            {
                                                if (SubscriptionContentService.CurrentPlans.Select(x => x.ID).Contains(freePlansService.FreePlan.ID)) SubscriptionContentService.IsNextRenewalPlanSameToCurrent = true;
                                                else SubscriptionContentService.IsNextRenewalPlanSameToCurrent = false;
                                            }

                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                            //Fill from freePlanService
                                            var purchasablePlan = SubscriptionContentService.CurrentPlans.Select(x => x.Validity).FirstOrDefault();
                                            if (SubscriptionContentService.NextRenew == null) SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                            DateTime? promotionExpiryDate = null;
                                            if (freePlansService.SchedulingType == ScheduledCustomerPromotionType.InActive && freePlansService.IsAllowed)
                                            {
                                                SubscriptionContentService.CurrentPlans.Add(new SubscribedPlan()
                                                {
                                                    IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                    Name = PlansService.Name,
                                                    Price = (float)PlansService.Cost,
                                                    Type = freePlansService.FreePlan.Type,
                                                    Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                    Value = PlansService.InitialValue,
                                                    Unit = UnitMaping(PlansService.Unit),
                                                    IsChangeBase = false,
                                                    VATPercentage = PlansService.VATPercentage,
                                                    PriceVATExc = PlansService.CostVATExc,
                                                    PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                    ID = freePlansService.FreeServiceId,
                                                    ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                    Commitment = freePlansService.FreePlan.Commitment,
                                                    PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                    ZoneID = PlansService.ZoneId ?? 0,
                                                    simType = _simType,
                                                    PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                    PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode


                                                });
                                            }
                                            else
                                            {

                                                SubscriptionContentService.NextRenew.Add(new PurchasablePlan()
                                                {
                                                    IsCVMPromotion = freePlansService.FreePlan?.IsCVM ?? false,
                                                    Name = PlansService.Name,
                                                    Price = (float)PlansService.Cost,
                                                    Type = freePlansService.FreePlan.Type,
                                                    Validity = PlansService.DurationInDays == -1 ? Validity : purchasablePlan = PlansService.DurationInDays.ToString(),
                                                    Value = PlansService.InitialValue,
                                                    Unit = UnitMaping(PlansService.Unit),
                                                    IsChangeBase = false,
                                                    VATPercentage = PlansService.VATPercentage,
                                                    PriceVATExc = PlansService.CostVATExc,
                                                    PriceDetails = PlansService.PriceDetails == null ? null : PlansService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList(),
                                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), PlansService.ChargingType),
                                                    ID = freePlansService.FreeServiceId,
                                                    ServiceStatus = freePlansService.SchedulingType.ToString(),
                                                    Commitment = freePlansService.FreePlan.Commitment,
                                                    PromotionDuration = freePlansService.FreePlan.PromotionDuration,
                                                    ZoneID = PlansService.ZoneId ?? 0,
                                                    simType = _simType,
                                                    PromotionExpiryDate = freePlansService.ExpiryDate.ToWSCFormat(),
                                                    PromotionCode = freePlansService.PromotionId.ToString() + '_' + freePlansService.PluginCode


                                                });
                                            }


                                        }

                                        CurrentPlansResponseobj.ContentServices.Add(SubscriptionContentService);

                                        if (SubscriptionContentService.CurrentPlans.FirstOrDefault(x => x.ID == freePlansService.FreeServiceId) != null)
                                        {
                                            SubscriptionContentService.IsNextRenewalPlanSameToCurrent = true;
                                            SubscriptionContentService = new SubscriptionPlanV2();
                                            SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                            SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                        }

                                    }


                                }

                            }
                        }
                    }

                }
                #endregion
                #region International and Roming
                //--------------------------Add International and Roming Object ------------------------------------------------

                float AggregateRoamingUsed = 0;
                List<DataAccess.PlanType> RomingandInternationalplantypes = null;
                //List<PredefinedPlan> PredefinedRoamingPlanList = new List<PredefinedPlan>();
                //List<PredefinedPlan> PredefinedInternationalPlanList = new List<PredefinedPlan>();
                List<Core.ExternalProductAPIs.Zone> zones = new List<Core.ExternalProductAPIs.Zone>();
                Core.ExternalProductAPIs.ExternalProductAPIsClient clientExternal = new Core.ExternalProductAPIs.ExternalProductAPIsClient();
                List<string> Splantypes = new List<string>();
                SubscripedPack RoamingPack = new SubscripedPack();
                SubscripedPack InternationalPack = new SubscripedPack();
                List<SubscripedPack> RoamingPacks = new List<SubscripedPack>();
                List<SubscripedPack> InternationalPacks = new List<SubscripedPack>();
                CustomerSubscriptionInfo _customerSubscriptionInfo = new CustomerSubscriptionInfo();
                List<LP.WSC.Core.POPlanServices.CustomerService> ListOfRomingCustomerServices = new List<LP.WSC.Core.POPlanServices.CustomerService>();
                List<LP.WSC.Core.POPlanServices.CustomerService> ListOfInternationalCustomerServices = new List<LP.WSC.Core.POPlanServices.CustomerService>();
                SubscripedPLan Service = new SubscripedPLan();
                List<SubscripedPLan> services = new List<SubscripedPLan>();
                CurrentPlansResponseobj.roaming = new SubscripedPacks();
                CurrentPlansResponseobj.international = new SubscripedPacks();
                CurrentPlansResponseobj.international.SubscripedPack = new List<SubscripedPack>();
                CurrentPlansResponseobj.roaming.SubscripedPack = new List<SubscripedPack>();
                using (POPlanServices CurrentServicesclient = new POPlanServices())
                {

                    _customerSubscriptionInfo = CurrentServicesclient.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                    //------------------RomingServes--------------------------------------------------------------------------------
                    if (AggregateRoamingVoiceServices)
                    {
                        ListOfRomingCustomerServices = _customerSubscriptionInfo.CustomerServices.Where(x => x.ServiceType == eServiceType.VOICE_OUT_ROM_LOCAL || x.ServiceType == eServiceType.VOICE_OUT_ROM_HOME || x.ServiceType == eServiceType.VOICE_OUT_ROM_INT || x.ServiceType == eServiceType.DATA_ROM || x.ServiceType == eServiceType.VOICE_IN_ROM).ToList<CustomerService>();
                        foreach (var CustomerServices in ListOfRomingCustomerServices)
                        {
                            if (CustomerServices.ServiceType != eServiceType.DATA_ROM)
                            {
                                AggregateRoamingUsed += CustomerServices.UsedBalance;
                            }
                        }

                        ListOfRomingCustomerServices = ListOfRomingCustomerServices.Where(x => /*x.ServiceType == eServiceType.VOICE_OUT_ROM_LOCAL || x.ServiceType == eServiceType.VOICE_OUT_ROM_HOME || x.ServiceType == eServiceType.VOICE_OUT_ROM_INT || */x.ServiceType == eServiceType.DATA_ROM || x.ServiceType == eServiceType.VOICE_IN_ROM).ToList<CustomerService>();
                    }

                    else ListOfRomingCustomerServices = _customerSubscriptionInfo.CustomerServices.Where(x => x.ServiceType == eServiceType.VOICE_OUT_ROM_LOCAL || x.ServiceType == eServiceType.VOICE_OUT_ROM_HOME || x.ServiceType == eServiceType.VOICE_OUT_ROM_INT || x.ServiceType == eServiceType.DATA_ROM || x.ServiceType == eServiceType.VOICE_IN_ROM).ToList<CustomerService>();
                    List<int> RomingplanIds = ListOfRomingCustomerServices.Select(x => x.CurrentServiceID).ToList();
                    //PredefinedRoamingPlanList = CurrentServicesclient.GetPredefinedPlans(new ServiceRequest { PackageTypeID = (int)PackageTypeID.Roming, ProductCode = CurrentServicesclient.GetProductCodeByMSISDN(regId, MSISDN) }, out resultCode);
                    //PredefinedRoamingPlanList = PredefinedRoamingPlanList.Where(x => x.ServiceList.Any(z => RomingplanIds.Contains(z.Id))).ToList();
                    //-----------------------------------------------------------------------------------------------------------------
                    //----------------------InternationalServes------------------------------------------------------------------------
                    ListOfInternationalCustomerServices = _customerSubscriptionInfo.CustomerServices.Where(x => x.ServiceType == eServiceType.VOICE_INT && (Convert.ToBoolean(ConfigurationManager.AppSettings["IncludeInternationalPAYG"]) == true || (x.ServiceChargingType != eServiceChargingType.PAYG && x.ServiceChargingType != eServiceChargingType.InternationalPAYG))).ToList<CustomerService>();
                    List<int> InternationalplanIds = ListOfInternationalCustomerServices.Select(x => x.CurrentServiceID).ToList();
                    //PredefinedInternationalPlanList = CurrentServicesclient.GetPredefinedPlans(new ServiceRequest { PackageTypeID = (int)PackageTypeID.International, ProductCode = CurrentServicesclient.GetProductCodeByMSISDN(regId, MSISDN) }, out resultCode);
                    //PredefinedInternationalPlanList = PredefinedInternationalPlanList.Where(x => x.ServiceList.Any(z => InternationalplanIds.Contains(z.Id))).ToList();
                    //-----------------------------------------------------------------------------------------------------------------
                    //WSCEntities context = new WSCEntities();
                    RomingandInternationalplantypes = context.PlanType.ToList();
                }
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                    zones = clientExternal.GetZones(null, int.Parse(NumberDetails.ProductCode));
                }
                if (ListOfRomingCustomerServices.Count != 0)
                {
                    string _ServiceStatus = null;
                    orignalUnit = string.Empty;
                    CurrentPlansResponseobj.roaming.SubscripedPack.Add(new SubscripedPack());
                    //foreach (var PredefinedPlan in PredefinedRoamingPlanList)
                    //{

                    foreach (var CustomerService in ListOfRomingCustomerServices)
                    {
                        _ServiceStatus = CustomerService.ServiceStatus.ToString();
                        //var preplanIds = PredefinedPlan.ServiceList.Select(x => x.Id);


                        //if (preplanIds.Contains(CustomerService.CurrentServiceID))
                        //{
                        if (CustomerService.ServiceType == eServiceType.DATA_ROM || CustomerService.ServiceType == eServiceType.DATA)
                        {
                            orignalUnit = GetSizeType(CustomerService.InitialBalance).Type;
                            RemainingUnit = GetSizeType(CustomerService.RemainingBalance).Type;
                        }
                        else
                        {
                            CustomerService.RemainingBalance = ConvertMillisecondsToMinutes(CustomerService.RemainingBalance);
                            RemainingUnit = "milliseconds";
                        }


                        double orignalSize = CustomerService.InitialBalance;
                        Service = new SubscripedPLan
                        {
                            IsCVMPromotion = CustomerService.FreePlan?.IsCVM ?? false,
                            Price = (float)CustomerService.ServiceCost,
                            Name = CustomerService.ServiceNameEn,
                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), (CustomerService.ServiceChargingType == LP.WSC.Core.POPlanServices.eServiceChargingType.StandaloneRenewable ? LP.WSC.Core.POPlanServices.eServiceChargingType.Promotion : CustomerService.ServiceChargingType)),
                            CountryCode = CustomerService.CountryCode ?? null,
                            ID = CustomerService.CurrentServiceID,
                            isBooster = CustomerService.IsBooster,
                            ExpiryDate = CustomerService.ExpiresOn.ToWSCFormat(),
                            PausedRenewal = CustomerService.PausedRenewal,
                            PriceVATExc = CustomerService.ServiceCostVATExc,
                            ZoneID = CustomerService.ZoneID ?? 0,
                            Remaining = CustomerService.RemainingBalance,
                            RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? CustomerService.MeasurementUnit.ToString() : RemainingUnit,
                            ResetDate = CustomerService.RenewalDate.ToWSCFormat(),
                            SubscriptionID = CustomerService.SubscriptionId,
                            Type = (int)CustomerService.ServiceType == RomingandInternationalplantypes.FirstOrDefault(p => p.ID == (int)CustomerService.ServiceType).ID ? RomingandInternationalplantypes.FirstOrDefault(p => p.ID == (int)CustomerService.ServiceType).Name.ToString().Replace("_", "-") : CustomerService.ServiceType.ToString().Replace("_", "-"),
                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(CustomerService.MeasurementUnit) : orignalUnit,
                            Used = CustomerService.UsedBalance,
                            Validity = CustomerService.ExpiresOn.ToWSCFormat(),
                            VATPercentage = CustomerService.VATPercentage,
                            Value = string.IsNullOrEmpty(orignalSize.ToString()) ? CustomerService.InitialBalance : orignalSize,
                            IsChangeBase = false

                        };
                        if (CustomerService.ServiceType != eServiceType.DATA_ROM && AggregateRoamingVoiceServices)
                        {
                            Service.Used = AggregateRoamingUsed;
                        }
                        services.Add(Service);
                        orignalUnit = string.Empty;
                        //}



                        //};
                        //---------------------------------package status-----------------------------------------------------
                        int PackageStatus = 0;
                        if (Convert.ToDateTime(Service.Validity) <= DateTime.Now)
                        {
                            PackageStatus = (int)Packagestatus.Expired;
                        }
                        else if (Convert.ToDateTime(Service.Validity) >= DateTime.Now)
                        {
                            PackageStatus = (int)Packagestatus.Added;
                        }
                        else
                        {
                            PackageStatus = (int)Packagestatus.Pending;
                        }

                        List<int> ZoneIds = CustomerService.ZoneIds;

                        foreach (var service in services)
                        {
                            if (service.ExpiryDate == "0001-01-01T00:00:00Z") service.ExpiryDate = null;
                        }
                        RoamingPack = new SubscripedPack
                        {
                            IsCVMPromotion = CustomerService.FreePlan?.IsCVM ?? false,
                            Code = CustomerService.ServiceNameEn,
                            Countries = zones.Where(x => ZoneIds.Contains(x.Id)).SelectMany(z => z.Countries).Select(z => z.CountryCodeISO3).ToList(),
                            ExpiryDate = services.FirstOrDefault().ExpiryDate,//PredefinedPlan.Validity.ToWSCFormat(),
                            Validity = services.FirstOrDefault().ExpiryDate,
                            Price = CustomerService.ServiceCost,
                            ZonesIDs = CustomerService.ZoneIds,
                            Services = services,
                            packagestatus = PackageStatus,
                            ServiceStatus = _ServiceStatus

                        };
                        RoamingPacks.Add(RoamingPack);
                        services = new List<SubscripedPLan>();
                    }

                    CurrentPlansResponseobj.roaming = new SubscripedPacks();
                    CurrentPlansResponseobj.roaming.SubscripedPack = RoamingPacks;
                    responseCode = "000";

                }
                if (ListOfInternationalCustomerServices.Count != 0)
                {
                    string _ServiceStatus = null;
                    orignalUnit = string.Empty;
                    CurrentPlansResponseobj.international.SubscripedPack.Add(new SubscripedPack());
                    //foreach (var PredefinedPlan in PredefinedInternationalPlanList)
                    //{

                    foreach (var CustomerService in ListOfInternationalCustomerServices)
                    {
                        _ServiceStatus = CustomerService.ServiceStatus.ToString();

                        CustomerService.RemainingBalance = ConvertMillisecondsToMinutes(CustomerService.RemainingBalance);
                        RemainingUnit = "milliseconds";
                        //}


                        double orignalSize = CustomerService.InitialBalance;
                        Service = new SubscripedPLan
                        {
                            IsCVMPromotion = CustomerService.FreePlan?.IsCVM ?? false,
                            Price = (float)CustomerService.ServiceCost,
                            Name = CustomerService.ServiceNameEn,
                            ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), (CustomerService.ServiceChargingType == LP.WSC.Core.POPlanServices.eServiceChargingType.StandaloneRenewable ? LP.WSC.Core.POPlanServices.eServiceChargingType.Promotion : CustomerService.ServiceChargingType)),
                            CountryCode = CustomerService.CountryCode ?? null,
                            ID = CustomerService.CurrentServiceID,
                            isBooster = CustomerService.IsBooster,
                            ExpiryDate = CustomerService.ExpiresOn.ToWSCFormat(),
                            PausedRenewal = CustomerService.PausedRenewal,
                            PriceVATExc = CustomerService.ServiceCostVATExc,
                            ZoneID = CustomerService.ZoneID ?? 0,
                            Remaining = CustomerService.RemainingBalance,
                            RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? CustomerService.MeasurementUnit.ToString() : RemainingUnit,
                            ResetDate = CustomerService.RenewalDate.ToWSCFormat(),
                            SubscriptionID = CustomerService.SubscriptionId,
                            Type = (int)CustomerService.ServiceType == RomingandInternationalplantypes.FirstOrDefault(p => p.ID == (int)CustomerService.ServiceType).ID ? RomingandInternationalplantypes.FirstOrDefault(p => p.ID == (int)CustomerService.ServiceType).Name.ToString().Replace("_", "-") : CustomerService.ServiceType.ToString().Replace("_", "-"),
                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(CustomerService.MeasurementUnit) : orignalUnit,
                            Used = CustomerService.UsedBalance,
                            Validity = CustomerService.ExpiresOn.ToWSCFormat(),
                            VATPercentage = CustomerService.VATPercentage,
                            Value = string.IsNullOrEmpty(orignalSize.ToString()) ? CustomerService.InitialBalance : orignalSize,
                            IsChangeBase = false

                        };
                        services.Add(Service);
                        orignalUnit = string.Empty;

                        int PackageStatus = 0;
                        if (Convert.ToDateTime(Service.Validity) <= DateTime.Now)
                        {
                            PackageStatus = (int)Packagestatus.Expired;
                        }
                        else if (Convert.ToDateTime(Service.Validity) >= DateTime.Now)
                        {
                            PackageStatus = (int)Packagestatus.Added;
                        }
                        else
                        {
                            PackageStatus = (int)Packagestatus.Pending;
                        }

                        List<int> ZoneIds = CustomerService.ZoneIds;
                        InternationalPack = new SubscripedPack
                        {
                            IsCVMPromotion = CustomerService.FreePlan?.IsCVM ?? false,
                            Code = CustomerService.ServiceNameEn,
                            Countries = zones.Where(x => ZoneIds.Contains(x.Id)).SelectMany(z => z.Countries).Select(z => z.CountryCodeISO3).ToList(),
                            ExpiryDate = services.FirstOrDefault().ExpiryDate,
                            Validity = services.FirstOrDefault().ExpiryDate,
                            Price = CustomerService.ServiceCost,
                            ZonesIDs = CustomerService.ZoneIds,
                            Services = services,
                            packagestatus = PackageStatus,
                            ServiceStatus = _ServiceStatus

                        };
                        InternationalPacks.Add(InternationalPack);
                        services = new List<SubscripedPLan>();


                    }
                    CurrentPlansResponseobj.international = new SubscripedPacks();
                    CurrentPlansResponseobj.international.SubscripedPack = InternationalPacks;

                    responseCode = "000";
                    return CurrentPlansResponseobj;

                }
                responseCode = "000";
                return CurrentPlansResponseobj;


                #endregion



            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice-in-GetCurrentPlans", "MSISDN=" + MSISDN + ",ex=" + ex);
                responseCode = "000";
                return CurrentPlansResponseobj;
            }

        }

        static PredefinedPlan GetNextHigherPlan(List<PredefinedPlan> plans, decimal currentPrice)
        {
            PredefinedPlan nextHigherPlan = plans
            .Where(plan => plan.PlanPrice.MonthlyNetCost > currentPrice)
            .OrderBy(plan => plan.PlanPrice.MonthlyNetCost)
            .FirstOrDefault();

            return nextHigherPlan ?? null;
        }

        public string FilterMVIVAOffers(string MvivaInAppOffers, string SeviceIds)
        {

            try
            {

                string json = MvivaInAppOffers; // complete JSON here

                // Define the target planIdEventId values
                var targetPlanIds = SeviceIds;

                // Parse the JSON
                var root = JObject.Parse(json);
                var mVivaOffers = root["mVivaOffers"] as JObject;
                var originalOffers = mVivaOffers["offers"] as JArray;

                // Filter offers while keeping the full structure
                var filteredOffers = new JArray();
                foreach (var offer in originalOffers)
                {
                    var primaryMessages = offer["channels"]?["primaryMessage"] as JArray;
                    if (primaryMessages == null) continue;

                    bool hasMatch = false;
                    foreach (var message in primaryMessages)
                    {
                        var planIdEventId = message["message"]?["planIdEventId"]?.ToString();
                        if (planIdEventId != null)
                        {
                            var lstplanIdEventId = planIdEventId.ToStringList();
                            var lstSeviceIds = SeviceIds.ToStringList();
                            if (lstSeviceIds.All(x => lstplanIdEventId.Contains(x)))
                            {
                                hasMatch = true;
                                break; // No need to check other messages for this offer
                            }
                        }
                    }

                    if (hasMatch)
                    {
                        // Add the complete offer object
                        filteredOffers.Add(offer.DeepClone());
                    }
                }

                // Create the filtered result with all original fields
                var filteredResult = new JObject
                {
                    ["mVivaOffers"] = new JObject
                    {
                        ["lookbackPeriodInDays"] = mVivaOffers["lookbackPeriodInDays"],
                        ["offers"] = filteredOffers,
                        ["msisdn"] = mVivaOffers["msisdn"]
                    }
                };

                return filteredResult.ToString();
            }
            catch (Exception ex)
            {

                return "";
            }
        }

        public string GetMvivaInAppOffers(string MSISDN, string APPlanguage)
        {

            try
            {
                // 1. Validate and format MSISDN
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }
                if (EnableTestNumber)
                    MSISDN = TestNumber;

                // 2. Prepare API request
                var client = new RestClient(_MvivabaseUrl);
                var request = new RestRequest("Pelatro/MvivaInAppOffers", Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(new
                {
                    owner = MSISDN,
                    channel_name = _channel_name,
                    language = GetLanguageName(APPlanguage)
                    //offerCategory = _offerCategory
                });

                // 3. Execute request
                var response = client.Execute(request);

                if (!response.IsSuccessful)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("MvivaInAppOffers", "ErrorCode: " + response.StatusCode + " message: " + response.ErrorMessage);
                    return "";
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("MvivaInAppOffers", response.Content);
                }

                return response.Content;


            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("SC GetMvivaInAppOffers", "Exception: " + ex.InnerException + " message: " + ex.Message);
                return "";

            }
        }
        string GetLanguageName(string code)
        {
            switch (code)
            {
                case "en":
                    return "English";
                case "ar":
                    return "Arabic";
                case "hi":
                    return "Hindi";
                case "bn":
                    return "Bengali";
                default:
                    return "English";
            }
        }

        public static DataContract.GetPlans.Services FromBonusItem(BonusItem bonus)
        {
            var Service = new DataContract.GetPlans.Services
            {
                Validity = bonus.validity,
                Name = bonus.text,
                Unit = bonus.unit,
                TimeSegment = !string.IsNullOrEmpty(bonus.timeSegment) ? bonus.timeSegment : "All",
                Value = !string.IsNullOrEmpty(bonus.value) ? Convert.ToDecimal(bonus.value) : 0,
                Type = bonus.icon?.ToUpper() ?? string.Empty,
                Countries = bonus.flags ?? new List<string>(),
                ValidityInDays = Convert.ToDouble(ParseValidityToDays(bonus.validity)),
                ChargingType = "Promotion"
            };

            if (bonus.social != null)
            {
                Service.SocialChannels = new List<SocialChannels>();
                foreach (var socialCode in bonus.social)
                {
                    Service.SocialChannels.Add(new SocialChannels { Code = socialCode.ToUpper(), IsLimited = true });
                }
            }


            return Service;
        }

        private static decimal ParseValidityToDays(string validity)
        {
            decimal days;
            if (string.IsNullOrEmpty(validity))
                return 0;

            var match = System.Text.RegularExpressions.Regex.Match(
                validity,
                @"(\d+)\s*(?:day|days)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            return match.Success && decimal.TryParse(match.Groups[1].Value, out days)
                ? days
                : 0;
        }

        private static void ProcessBonusJson(string json, List<DataContract.GetPlans.Services> servicesList)
        {
            if (string.IsNullOrWhiteSpace(json)) return;
            json = json.Replace('“', '"').Replace('”', '"');
            try
            {
                if (json.Trim().StartsWith("["))
                {
                    var bonuses = JsonConvert.DeserializeObject<List<BonusItem>>(json);
                    foreach (var bonus in bonuses)
                    {
                        servicesList.Add(FromBonusItem(bonus));
                    }
                }
                else
                {
                    var bonus = JsonConvert.DeserializeObject<BonusItem>(json);
                    servicesList.Add(FromBonusItem(bonus));
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void AddCVMBonuses(string MVIVAOffersResponse, availablePacks PackDetailsResponseObj)
        {
            try
            {
                if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                {
                    var root = JsonConvert.DeserializeObject<RootObject>(MVIVAOffersResponse);

                    var allServices = new List<DataContract.GetPlans.Services>();
                    string blueStrip = "";
                    string blueStrip2 = "";
                    string blueStripIconsUrl1 = "";
                    string blueStripIconsUrl2 = "";
                    string offerStartDate = root.mVivaOffers.offers.FirstOrDefault()?.offerStartDate ?? "";
                    string offerEndDate = root.mVivaOffers.offers.FirstOrDefault()?.offerEndDate ?? "";
                    string navigationId5 = "";
                    foreach (var offer in root.mVivaOffers.offers)
                    {
                        if (offer.channels?.primaryMessage?.Count == 0) continue;

                        var message = offer.channels.primaryMessage[0].message;
                        blueStrip = message.blueStrip1;
                        blueStrip2 = message.blueStrip2;
                        blueStripIconsUrl1 = message.blueStripIconsUrl1;
                        blueStripIconsUrl2 = message.blueStripIconsUrl2;
                        navigationId5 = message.navigationId5;
                        // Process bonusContentDescription
                        ProcessBonusJson(message.bonusContentDescription, allServices);

                        // Process bonusAllowanceDataSocialData
                        ProcessBonusJson(message.bonusAllowanceDataSocialData, allServices);

                        // Process bonusAllowanceMin
                        ProcessBonusJson(message.bonusAllowanceMin, allServices);

                        ProcessBonusJson(message.bonusAllowanceDiscount, allServices);

                    }
                    if (allServices.Count > 0)
                        PackDetailsResponseObj.Services.AddRange(allServices);

                    PackDetailsResponseObj.MVIVAblueStrip = blueStrip ?? "";
                    PackDetailsResponseObj.MVIVAblueStrip2 = blueStrip2 ?? "";
                    PackDetailsResponseObj.MVIVAblueStripIconsUrl1 = blueStripIconsUrl1 ?? "";
                    PackDetailsResponseObj.MVIVAblueStripIconsUrl2 = blueStripIconsUrl2 ?? "";
                    PackDetailsResponseObj.MVIVAofferStartDate = offerStartDate;
                    PackDetailsResponseObj.MVIVAofferEndDate = offerEndDate;
                    PackDetailsResponseObj.MVIVAnavigationId5 = navigationId5 ?? "";
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("AddCVMBonuses", "Error: " + ex.Message);
            }
        }
    }
}

