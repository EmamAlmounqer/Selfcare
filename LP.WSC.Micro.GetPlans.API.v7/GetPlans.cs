using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Core.Utilites;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using LP.WSC.Core.CRMIntegration;
using System.Threading.Tasks;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.wsPaymentGateWay;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Collections;

namespace LP.WSC.Micro.GetPlans.API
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

        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private bool EnableNewPoService = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableNewPoService"]);
        private bool IsKuwait = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKuwait"]);
        private string StreamingServiceAddOn = ConfigurationManager.AppSettings["StreamingServiceAddOn"];
        private string SmartBundlePluginCode = ConfigurationManager.AppSettings["SmartBundlePluginCode"];
        private string PromotionContentPromotionClass = ConfigurationManager.AppSettings["PromotionContentPromotionClass"];
        private static List<string> GCCzones = ConfigurationManager.AppSettings["GCCzones"]?.Split(',').ToList();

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

        public List<availablePacks> AvailablePacks(string MSISDN, string producCodes, string ServiceTypes, int packType, string filter, string sort, int regId, out string responseCode)
        {
            LP.WSC.Micro.DataContract.GetPlans.Services Services = new LP.WSC.Micro.DataContract.GetPlans.Services();
            List<availablePacks> AvailablePacks = new List<availablePacks>();
            List<PlanPrice> packagePriceTables = new List<PlanPrice>();
            var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));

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
                    var CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, out ResultCode);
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
                                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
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


                                    //ISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).CountryCodeISO3;
                                    //Zone = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).Zones.Select(x=>x.Name).FirstOrDefault();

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
                                pack.Services.Add(services);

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
                                    }
                                    if (Promo.PluginCode == SmartBundlePluginCode && Promo.PromotionDTO != null)
                                    {
                                        //pack.AutoRenewDiscountPercentage = Convert.ToDecimal(Promo.PromotionDTO.Value);
                                        pack.AutoRenewDiscountPercentage = decimal.Parse(Promo.PromotionDTO.Value);
                                    }
                                }
                            }
                            if (PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.IsSmartBundle)
                            {
                                var PredefinedPlanIDs = PredefinedPlan.ServiceList.Select(x => x.Id).ToList();
                                pack.PausedRenewal = !client.CheckAutoRenewForLastSubscribtion(MSISDN, PredefinedPlanIDs, out resultCode);
                            }

                            //pack.PausedRenewal = true;
                            pack.ID = PredefinedPlan.Id.ToString();
                            pack.Countries = PacksCountries.Distinct().ToList();
                            pack.PackageType = PredefinedPlan.PackageType;
                            pack.Price = PredefinedPlan.PlanPrice.NetCost;
                            pack.OriginalPrice = PredefinedPlan.PlanPrice.MonthlyNetCost;
                            pack.EligibleToAutoRenew = (PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.IsSmartBundle);
                            if (pack.EligibleToAutoRenew)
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
                            }
                            else
                            {
                                pack.PriceDetails = PredefinedPlan.PlanPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            }
                            pack.Services = pack.Services.OrderBy(x => x.Weight).ToList();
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
                                        List<Core.ExternalProductAPIs.Country> CountriesAndZonesDetails = new List<Core.ExternalProductAPIs.Country>();
                                    foreach (int ZoneId in availableService.ZoneIds)
                                    {
                                            List<Core.ExternalProductAPIs.Country> CountriesAndZonesDetail = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId)).ToList();
                                            CountriesAndZonesDetails.AddRange(CountriesAndZonesDetail);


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
                                PlanPrice freePlan = packagePriceTables.FirstOrDefault(x => x.Promotions != null && x.ServiceIds.Contains(availableService.Id));
                                if (freePlan != null)
                                {
                                    var freeContentPromotion = packagePriceTables.FirstOrDefault(x => x.ServiceIds.Contains(availableService.Id)).Promotions?.FirstOrDefault(x => x.FreePlan?.PromotionClass == PromotionContentPromotionClass);
                                    List<PlanDTO> freePlanService = freePlan.Promotions.Select(x => x.FreePlan).ToList();

                                    if (freePlanService != null)
                                    {
                                        //freePlanService = freePlanService.Where(item => item != null);
                                        var filteredList = freePlanService.Where(item => item != null).ToList();

                                        foreach (var _freePlanServices in filteredList)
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
                                    if (freePlan.Promotions.Any(x => x.PluginCode == SmartBundlePluginCode))
                                    {
                                        pack.AutoRenewDiscountPercentage = Convert.ToDecimal(freePlan.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                                        //pack.AutoRenewDiscountPercentage = freePlan.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value.Decimal;
                                    }
                                }

                                var SmartBundle = packagePriceTables.FirstOrDefault(x => x.ServiceIds.Contains(availableService.Id));

                                //---------------------------------------------------------------------------------------------------------------------------------
                                //pack.PausedRenewal = true;
                                pack.ID = availableService.Id.ToString();
                                pack.Countries = PackCountries.Distinct().ToList();
                                pack.Zones = PackZones.Distinct().ToList();
                                pack.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                                pack.Price = freePlan != null ? freePlan.NetCost : availableService.Cost;
                                pack.OriginalPrice = availableService.CostVATExc;
                                pack.EligibleToAutoRenew = (SmartBundle != null && SmartBundle.IsSmartBundle);
                                if (pack.EligibleToAutoRenew)
                                {
                                    if (availableService.Promotions.Count > 0 && SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode) != null)
                                        pack.AutoRenewDiscountPercentage = decimal.Parse(SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                                }
                                if ((freePlan != null && freePlan.IsSmartBundle) || pack.AutoRenewDiscountPercentage > 0)
                                {
                                    //pack.OriginalPrice = SmartBundle.NetCostVATExc;
                                    pack.PausedRenewal = !client.CheckAutoRenewForLastSubscribtion(MSISDN, new List<int>() { availableService.Id }, out resultCode);
                                }
                                pack.ValidityInDays = availableService.DurationInDays;
                                pack.ChargingType = availableService.ChargingType.ToString();
                                pack.packCode = "Single" + "_" + availableService.Id;
                                pack.IsEligible = availableService.IsEnabled;
                                pack.Weight = availableService.Weight;
                                if (pack.EligibleToAutoRenew)
                                {
                                    pack.PriceDetails = SmartBundle.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();

                                }
                                else if (availableService.PriceDetails == null || availableService.PriceDetails.Count == 0)
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                                }
                                else
                                {
                                    pack.PriceDetails = availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                }
                                pack.Services = pack.Services.OrderBy(x => x.Weight).ToList();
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
            if (Service != null)
            {
                Freeservices.Weight = Service.Weight;
                if (Service.ServiceType.ToString() == "DATA_SOCIAL" && Service.SocialChannels != null)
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
            List<PlanPrice> packagePriceTables = new List<PlanPrice>();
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
                        foreach (PlanPrice item in packagePriceTables)
                        {
                            // code to fix IOT to be removed later -- Adham 

                            foreach (Service service in services)
                            {
                                item.ServiceIds.Remove(service.Id);
                            }
                            var packPriceTable = new PackagesPricingTable() { Plans = item.ServiceIds, Price = item.NetCost, VATPercentage = item.VATPercentage, DiscountedPriceVATExc = item.NetCost, OriginalPriceVATExc = (item.TotalCost - item.DiscountAmount), MonthlyNetCost = item.MonthlyNetCost, simType = _simType };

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
            if (freeService != null)
            {
                Freeservices.Weight = freeService.Weight;
                if (freeService.ServiceType.ToString() == "DATA_SOCIAL" && freeService.SocialChannels != null)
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
            }
            var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
            foreach (var item in mappingList)
            {
                if (Promo.FreePlan.PromotionClass == item[0])
                {
                    Freeservices.ChargingType = item[1];
                }
            }

            pack.Services.Add(Freeservices);

        }
    }

}

