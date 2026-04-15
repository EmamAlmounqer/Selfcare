using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPlans;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using eServiceType = LP.WSC.Core.POPlanServices.POPlanServicesDataContract.eServiceType;

namespace LP.WSC.Micro.GetPlans.API.V8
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
        private bool SkipCheckContentInNextPlan = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("SkipCheckContentInNextPlan"));
        private List<int> ContentServicesId = ConfigurationManager.AppSettings.Get("ContentServicesId").ToIntegerList();
        private bool EnablePreProdOffers = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnablePreProdOffers"]);
        private bool EnableNewPoService = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableNewPoService"]);
        private bool IsKuwait = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsKuwait"]);
        private string SRE_PromotionClass = ConfigurationManager.AppSettings["SRE_PromotionClass"];
        private string RepurchaseBonusChargingType = ConfigurationManager.AppSettings["RepurchaseBonusChargingType"];
        private string RepurchaseBonusPromotionClass = ConfigurationManager.AppSettings["RepurchaseBonusPromotionClass"];
        private string PromotionContentPromotionClass = ConfigurationManager.AppSettings["PromotionContentPromotionClass"];
        private string Reward_ChargingType = ConfigurationManager.AppSettings["Reward.ChargingType"];
        private string Reward_PromotionClass = ConfigurationManager.AppSettings["Reward.PromotionClass"];
        private string ServiceContentCategory = ConfigurationManager.AppSettings["ServiceContentCategory"];
        private string SRE_ChargingType = ConfigurationManager.AppSettings["SRE_ChargingType"];
        private bool IncludeZonesInPack = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IncludeZonesInPack") ?? "true");
        private string SmartBundlePluginCode = ConfigurationManager.AppSettings["SmartBundlePluginCode"];
        private static List<string> GCCzones = ConfigurationManager.AppSettings["GCCzones"]?.Split(',').ToList();
        private string LineValidityStatus = ConfigurationManager.AppSettings["LineValidityStatus"];
        /// <summary>Whole-number VAT percent from appSettings (e.g. 15 for 15%). Used for AvailablePacks PriceVATIncl.</summary>
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"] ?? "0", System.Globalization.CultureInfo.InvariantCulture);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();
        private bool DisableAllowChangePlan = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("DisableAllowChangePlan") ?? "false");
        private bool _enableNonRenewableBundle = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNonRenewableBundle") ?? "false");

        private string FriendiCommitment = ConfigurationManager.AppSettings["FriendiCommitment"];
        private bool EnableOnNet = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableOnNet"));
        private bool EnableRenewableBundle = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableRenewableBundle"));
        private bool IsKWT = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IsKWT"));
        private string StreamingServiceAddOn = ConfigurationManager.AppSettings["StreamingServiceAddOn"];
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

        public PackDetailsResponse GetPackDetails(string MSISDN, string SeviceIds, int regId, string ProductCode, string pluginCode, int pluginId, bool includingMVIVA, out string responseCode)
        {
            PackDetailsResponse PackDetailsResponseObj = new PackDetailsResponse();
            string MVIVAOffersResponse = "";
            List<PackagePromotion> Promotion = null;

            using (POPlanServices client = new POPlanServices())
            {
                if (!string.IsNullOrWhiteSpace(MSISDN))
                {
                    var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                    ResultCode ResultCode;
                    ResultCode AvailableServiceResultCode;
                    List<PromotionRequest> Promotions = new List<PromotionRequest>();
                    var CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, 1, out ResultCode);

                    if (pluginId == 0)
                    {
                        if (includingMVIVA)
                        {
                            MVIVAOffersResponse = MVIVAOffers(MSISDN, SeviceIds);
                        }
                        if (SeviceIds.Contains(','))
                        {
                            List<int> ServicesIDs = SeviceIds.ToIntegerList();
                            var AvailableService = client.GetServices(new ServiceRequest { ServiceIds = ServicesIDs }, out AvailableServiceResultCode);

                            ResultCode resultCode;
                            List<PredefinedPlan> PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { MSISDN = MSISDN, ProductCode = client.GetProductCode(regId), ServiceIds = ServicesIDs, PackageTypeID = 7, ChannelID = 99 }, out resultCode);

                            PredefinedPlan PredefinedPlan = PredefinedPlanService.FirstOrDefault();
                            PackDetailsResponseObj.PausedRenewal = true;
                            if (PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.IsSmartBundle)
                            {
                                var PredefinedPlanIDs = PredefinedPlan.ServiceList.Select(x => x.Id).ToList();
                                PackDetailsResponseObj.PausedRenewal = !client.CheckAutoRenewForLastSubscribtion(MSISDN, PredefinedPlanIDs, out resultCode);
                            }
                            List<string> PacksCountries = new List<string>();
                            PackDetailsResponseObj.ID = PredefinedPlan.Id.ToString();
                            PackDetailsResponseObj.PackageType = PredefinedPlan.PackageType;
                            PackDetailsResponseObj.Price = PredefinedPlan.PlanPrice.NetCost;
                            PackDetailsResponseObj.ValidityInDays = PredefinedPlan.ServiceList.Select(x => x.DurationInDays).FirstOrDefault();
                            PackDetailsResponseObj.ExpiryDate = PredefinedPlan.Validity.ToWSCFormat();
                            PackDetailsResponseObj.ChargingType = PredefinedPlan.ServiceList.Select(x => x.ChargingType).FirstOrDefault().ToString();
                            PackDetailsResponseObj.packCode = "Mix" + "_" + PredefinedPlan.PredefinedPlanNameEn;
                            PackDetailsResponseObj.Zones = new List<string>();
                            if (PredefinedPlan.PlanPrice?.PriceDetails == null)
                                PackDetailsResponseObj.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = PredefinedPlan.PlanPrice.NetCost } };
                            else
                                PackDetailsResponseObj.PriceDetails = PredefinedPlan.PlanPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            if (PredefinedPlan.PlanPrice.PromotionDiscountAmount > 0)
                                PackDetailsResponseObj.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = PredefinedPlan.PlanPrice.PromotionDiscountAmount });
                            PackDetailsResponseObj.EligibleToAutoRenew = PackDetailsResponseObj.ChargingType == eServiceChargingType.StandaloneRenewable.ToString() || PackDetailsResponseObj.ChargingType == eServiceChargingType.RenewableBundle.ToString();
                            PackDetailsResponseObj.OriginalPrice = PredefinedPlan.PlanPrice.MonthlyNetCost;
                            PackDetailsResponseObj.DiscountAmount = PredefinedPlan.PlanPrice.PromotionDiscountAmount;


                            if (PackDetailsResponseObj.EligibleToAutoRenew)
                            {
                                PackDetailsResponseObj.AutoRenewDiscountPercentage = Convert.ToDecimal(PredefinedPlan.PlanPrice.Promotions.FirstOrDefault(x => x.PluginCode == "SmartBundleDiscount")?.PromotionDTO.Value);
                            }


                            if (IsKSA)
                            {
                                PackDetailsResponseObj.EligibleToAutoRenew = false;
                                PackDetailsResponseObj.PausedRenewal = false;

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
                                                RemainingCycleOfGetThirdFree= Convert.ToDecimal(p.ExtraPromotionDetails?.FirstOrDefault(x => x.Type == "RemainingCycleOfGetThirdFree")?.Value ?? "0")
                                            });

                                            if (Promotion != null && Promotion.Any(x => x.Type == "PercentDiscount") && PackDetailsResponseObj.AutoRenewDiscountPercentage != 0)
                                            {
                                                PackDetailsResponseObj.AutoRenewDiscountPercentage = 0;
                                                if (PackDetailsResponseObj.PriceDetails != null)
                                                {
                                                    var discountItem = PackDetailsResponseObj.PriceDetails.FirstOrDefault(x => x.Type == "Discount");
                                                    if (discountItem != null)
                                                    {
                                                        PackDetailsResponseObj.PriceDetails.Remove(discountItem);
                                                    }
                                                }

                                                if (Promotion != null && Promotion.Any(x => x.Type == "PercentDiscount") && PackDetailsResponseObj.AutoRenewDiscountPercentage != 0)
                                                {
                                                    PackDetailsResponseObj.AutoRenewDiscountPercentage = 0;
                                                    if (PackDetailsResponseObj.PriceDetails != null)
                                                    {
                                                        var discountItem = PackDetailsResponseObj.PriceDetails.FirstOrDefault(x => x.Type == "Discount");
                                                        if (discountItem != null)
                                                        {
                                                            PackDetailsResponseObj.PriceDetails.Remove(discountItem);
                                                        }
                                                    }

                                                }
                                            }
                                        }

                                    });

                                    PackDetailsResponseObj.Promotions = Promotion;

                                }


                            }

                            PackDetailsResponseObj.Services = new List<DataContract.GetPlans.Services>();
                            foreach (var Service in PredefinedPlan.ServiceList)
                            {
                                DataContract.GetPlans.Services services = new DataContract.GetPlans.Services();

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
                                services.Countries = new List<string>();
                                services.Zones = new List<string>();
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
                                if (Service != null && Service.ServiceType.ToString() == "DATA_SOCIAL" && Service.SocialChannels != null)
                                {
                                    services.SocialChannels = new List<SocialChannels>();
                                    foreach (var Channel in Service.SocialChannels)
                                    {
                                        SocialChannels SChannel = new SocialChannels()
                                        {
                                            Code = Channel.Code,
                                            IsLimited = Channel.IsLimited
                                        };
                                        services.SocialChannels.Add(SChannel);
                                    }
                                }
                                services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ChargingType);
                                services.TimeSegment = Service.TimeSegment.ToString();
                                if (AvailableService != null && PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.Promotions != null)
                                {
                                    foreach (PromotionBenefit Promo in PredefinedPlan.PlanPrice.Promotions)
                                    {
                                        if (Promo.FreePlan != null)
                                        {
                                            Service freeService = AvailableService.FirstOrDefault(x => x.Promotions != null && x.Id == Promo.FreePlan.ID);
                                            if (freeService != null && !PackDetailsResponseObj.Services.Any(x => x.ID == freeService.Id))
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
                                                foreach (var item in mappingList)
                                                {
                                                    if (Promo.FreePlan.PromotionClass == item[0])
                                                    {
                                                        Freeservices.ChargingType = item[1];
                                                    }
                                                }
                                                PackDetailsResponseObj.Services.Add(Freeservices);
                                            }
                                        }
                                    }
                                }
                                PackDetailsResponseObj.Services.Add(services);
                            }
                            if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                            {
                                AddCVMBonuses(MVIVAOffersResponse, PackDetailsResponseObj);
                            }
                            //if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                            //{
                            //    List<string> allCountries = PackDetailsResponseObj.Services
                            //   .Where(service => service.Countries != null)
                            //   .SelectMany(service => service.Countries)
                            //   .Where(country => !string.IsNullOrEmpty(country))
                            //   .Distinct()
                            //   .ToList();
                            //    PacksCountries.AddRange(allCountries);

                            //}
                            PackDetailsResponseObj.Countries = PacksCountries.Distinct().ToList();
                            responseCode = "000";
                            return PackDetailsResponseObj;
                        }
                        else
                        {
                            ResultCode resultCode;

                            List<Service> AvailableService = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { int.Parse(SeviceIds) } }, out resultCode);
                            var planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = new List<int> { int.Parse(SeviceIds) }, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId), MSISDN = MSISDN } }, true, out resultCode);

                            Service availableService = AvailableService.FirstOrDefault();
                            PackDetailsResponseObj.Services = new List<DataContract.GetPlans.Services>();
                            DataContract.GetPlans.Services services = new DataContract.GetPlans.Services();
                            services.ID = availableService.Id;
                            //services.IsChangeBase = ;
                            services.Name = availableService.Name;
                            //services.PausedRenewal = Service.;
                            services.Price = planPrice.NetCost;
                            services.Type = availableService.ServiceType.ToString().Replace('_', '-');
                            //services.Used = Service.;
                            //services.Validity = Service.DurationInDays.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                            //services.ResetDate = Service..ToWSCFormat();
                            services.PriceVATExc = availableService.CostVATExc;
                            services.VATPercentage = availableService.VATPercentage;
                            services.ValidityInDays = availableService.DurationInDays;
                            services.Value = availableService.InitialValue;
                            services.Unit = UnitMaping(availableService.Unit);
                            //services.SubscriptionID = Service.SubscriptionId;
                            //services.RemainingUnit = Service.MeasurementUnit.ToString();
                            //services.Remaining = Remaining;
                            //services.Ordinal = Service.;
                            //services.NextRenewalDate = nextrenewaldetails.NextRenewalDate.ToWSCFormat();
                            //Services.Countries=Service.ZoneID
                            services.CountryCode = availableService.CountryCode;
                            //services.ExpiryDate = Service.ExpiresOn.ToWSCFormat();
                            services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), availableService.ChargingType);
                            services.TimeSegment = availableService.TimeSegment.ToString();
                            services.Zones = new List<string>();
                            if (availableService.ZoneIds != null)
                            {
                                services.Countries = new List<string>();

                                List<string> ISO3 = null;

                                foreach (int ZoneId in availableService.ZoneIds)
                                {
                                    //if (availableService.Zones != null)
                                    //{
                                    //    ISO3 = availableService.Zones.Select(x => x.Name).FirstOrDefault();
                                    //    services.Countries.Add(ISO3);
                                    //}
                                    //else
                                    //{
                                    var Countries = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId));
                                    ISO3 = Countries.Select(x => x.CountryCodeISO3).ToList();
                                    services.Countries.AddRange(ISO3);
                                    //}
                                }
                            }
                            PackDetailsResponseObj.Services.Add(services);
                            //------------------------------------Free plans -------------------------------------------------------------
                            var packagePriceTables = client.GetAllPackagePriceListByCustomer(Convert.ToInt32(ProductCode), true, MSISDN, out resultCode);
                            PlanPrice freePlan = packagePriceTables.FirstOrDefault(x => x.Promotions != null && x.ServiceIds.Contains(availableService.Id));
                            if (freePlan != null)
                            {
                                List<PlanDTO> freePlanService = freePlan.Promotions.Select(x => x.FreePlan).ToList();
                                var filteredList = freePlanService.Where(item => item != null).ToList();
                                if (filteredList != null)
                                {
                                    foreach (var _freePlanServices in filteredList)
                                    {
                                        bool IsAdded = false;
                                        foreach (var item in mappingList)
                                        {
                                            if (_freePlanServices.PromotionClass == item[0])
                                            {
                                                AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID } }, out resultCode), PackDetailsResponseObj, item[1]);
                                                IsAdded = true;
                                            }
                                        }
                                        if (!IsAdded)
                                            AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID } }, out resultCode), PackDetailsResponseObj);
                                    }
                                    if ((freePlan != null && freePlan.IsSmartBundle))
                                    {
                                        //pack.OriginalPrice = SmartBundle.NetCostVATExc;
                                        PackDetailsResponseObj.PausedRenewal = !client.CheckAutoRenewForLastSubscribtion(MSISDN, new List<int>() { availableService.Id }, out resultCode);
                                    }
                                }
                            }
                            //---------------------------------------------------------------------------------------------------------------------------------
                            var SmartBundle = packagePriceTables.FirstOrDefault(x => x.ServiceIds.Contains(availableService.Id));
                            PackDetailsResponseObj.ID = availableService.Id.ToString();
                            PackDetailsResponseObj.Code = "Single" + "_" + availableService.Id;
                            PackDetailsResponseObj.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                            PackDetailsResponseObj.Price = planPrice.NetCost;
                            PackDetailsResponseObj.ValidityInDays = availableService.DurationInDays;
                            //pack.ExpiryDate = availableService.va.ToWSCFormat();
                            PackDetailsResponseObj.ChargingType = availableService.ChargingType.ToString();
                            PackDetailsResponseObj.packCode = "Single" + "_" + availableService.Id;
                            PackDetailsResponseObj.Countries = new List<string>();
                            PackDetailsResponseObj.Zones = new List<string>();
                            if (planPrice.PriceDetails == null || planPrice.PriceDetails.Count == 0)
                                PackDetailsResponseObj.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = planPrice.NetCost } };
                            else
                                PackDetailsResponseObj.PriceDetails = planPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            if (planPrice.TotalPromotionDiscountAmount > 0)
                            {
                                PackDetailsResponseObj.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = planPrice.TotalPromotionDiscountAmount });
                            }


                            PackDetailsResponseObj.DiscountAmount = planPrice.TotalPromotionDiscountAmount;
                            PackDetailsResponseObj.OriginalPrice = availableService.CostVATExc;
                            PackDetailsResponseObj.EligibleToAutoRenew = (SmartBundle != null && SmartBundle.IsSmartBundle);
                            if (PackDetailsResponseObj.EligibleToAutoRenew)
                            {
                                if (availableService.Promotions.Count > 0 && SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode) != null)
                                    PackDetailsResponseObj.AutoRenewDiscountPercentage = decimal.Parse(SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                            }
                            if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                            {
                                AddCVMBonuses(MVIVAOffersResponse, PackDetailsResponseObj);
                            }
                            //if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                            //{
                            //    List<string> allCountries = PackDetailsResponseObj.Services
                            //   .Where(service => service.Countries != null)
                            //   .SelectMany(service => service.Countries)
                            //   .Where(country => !string.IsNullOrEmpty(country))
                            //   .Distinct()
                            //   .ToList();
                            //    PackDetailsResponseObj.Countries.AddRange(allCountries);
                            //}
                            responseCode = "000";
                            return PackDetailsResponseObj;
                        }
                    }
                    else
                    {
                        int[] Serviceid = new int[0];
                        LP.WSC.Micro.GetPlans.API.V8.PromotionService.PromotionBenefit results = new PromotionService.PromotionBenefit();
                        using (PromotionService.PromotionServiceClient promoClient = new PromotionService.PromotionServiceClient())
                        {
                            results = promoClient.HasPromotion(Convert.ToInt16(ProductCode), pluginId, pluginCode, MSISDN, Serviceid, null);

                            if (results != null && results.ExtraPromotionDetails != null)
                            {
                                LP.WSC.Micro.GetPlans.API.V8.PromotionService.PromotionDTO[] dTOs = results.ExtraPromotionDetails;
                                if (dTOs.FirstOrDefault(x => x.Type == "AllowedPackages") != null)
                                {
                                    string raw = dTOs.FirstOrDefault(x => x.Type == "AllowedPackages").Value;

                                    List<int> serviceIds = new List<int>();

                                    if (!string.IsNullOrWhiteSpace(raw))
                                    {
                                        // remove outer [ ] brackets
                                        raw = raw.Trim();

                                        // remove all [ ] so we only have numbers and commas
                                        raw = raw.Replace("[", "").Replace("]", "");

                                        // split by comma and parse numbers
                                        serviceIds = raw
                                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                            .Select(x => int.Parse(x.Trim()))
                                            .ToList();
                                    }
                                    else
                                    {
                                        responseCode = "-3";  // need mape error
                                        return PackDetailsResponseObj;
                                    }


                                    string Planserviceid = string.Join(",", serviceIds);

                                    List<int> intPServicesID = Planserviceid.ToIntegerList();

                                    var AvailableService = client.GetServices(new ServiceRequest { ServiceIds = intPServicesID }, out AvailableServiceResultCode);

                                    ResultCode resultCode;
                                    List<PredefinedPlan> PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { MSISDN = MSISDN, ProductCode = client.GetProductCode(regId), ServiceIds = intPServicesID, PackageTypeID = 7, ChannelID = 99 }, out resultCode);

                                    PredefinedPlan PredefinedPlan = PredefinedPlanService.FirstOrDefault();
                                    PackDetailsResponseObj.PausedRenewal = true;
                                    if (PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.IsSmartBundle)
                                    {
                                        var PredefinedPlanIDs = PredefinedPlan.ServiceList.Select(x => x.Id).ToList();
                                        PackDetailsResponseObj.PausedRenewal = !client.CheckAutoRenewForLastSubscribtion(MSISDN, PredefinedPlanIDs, out resultCode);
                                    }
                                    List<string> PacksCountries = new List<string>();
                                    PackDetailsResponseObj.ID = PredefinedPlan.Id.ToString();
                                    PackDetailsResponseObj.PackageType = PredefinedPlan.PackageType;
                                    PackDetailsResponseObj.Price = PredefinedPlan.PlanPrice.NetCost;
                                    PackDetailsResponseObj.ValidityInDays = PredefinedPlan.ServiceList.Select(x => x.DurationInDays).FirstOrDefault();
                                    PackDetailsResponseObj.ExpiryDate = PredefinedPlan.Validity.ToWSCFormat();
                                    PackDetailsResponseObj.ChargingType = PredefinedPlan.ServiceList.Select(x => x.ChargingType).FirstOrDefault().ToString();
                                    PackDetailsResponseObj.packCode = "Mix" + "_" + PredefinedPlan.PredefinedPlanNameEn;
                                    PackDetailsResponseObj.Zones = new List<string>();
                                    if (PredefinedPlan.PlanPrice?.PriceDetails == null)
                                        PackDetailsResponseObj.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = PredefinedPlan.PlanPrice.NetCost } };
                                    else
                                        PackDetailsResponseObj.PriceDetails = PredefinedPlan.PlanPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                    if (PredefinedPlan.PlanPrice.PromotionDiscountAmount > 0)
                                        PackDetailsResponseObj.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = PredefinedPlan.PlanPrice.PromotionDiscountAmount });
                                    PackDetailsResponseObj.EligibleToAutoRenew = PackDetailsResponseObj.ChargingType == eServiceChargingType.StandaloneRenewable.ToString() || PackDetailsResponseObj.ChargingType == eServiceChargingType.RenewableBundle.ToString();
                                    PackDetailsResponseObj.OriginalPrice = PredefinedPlan.PlanPrice.MonthlyNetCost;
                                    PackDetailsResponseObj.DiscountAmount = PredefinedPlan.PlanPrice.PromotionDiscountAmount;


                                    if (PackDetailsResponseObj.EligibleToAutoRenew)
                                    {
                                        PackDetailsResponseObj.AutoRenewDiscountPercentage = Convert.ToDecimal(PredefinedPlan.PlanPrice.Promotions.FirstOrDefault(x => x.PluginCode == "SmartBundleDiscount")?.PromotionDTO.Value);
                                    }


                                    if (IsKSA)
                                    {
                                        PackDetailsResponseObj.EligibleToAutoRenew = false;
                                        PackDetailsResponseObj.PausedRenewal = false;
                                    }

                                    PackDetailsResponseObj.Services = new List<DataContract.GetPlans.Services>();
                                    foreach (var Service in PredefinedPlan.ServiceList)
                                    {
                                        DataContract.GetPlans.Services services = new DataContract.GetPlans.Services();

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
                                        services.Countries = new List<string>();
                                        services.Zones = new List<string>();
                                        if (Service != null && Service.ServiceType.ToString() == "DATA_SOCIAL" && Service.SocialChannels != null)
                                        {
                                            services.SocialChannels = new List<SocialChannels>();
                                            foreach (var Channels in Service.SocialChannels)
                                            {
                                                SocialChannels SChannel = new SocialChannels()
                                                {
                                                    Code = Channels.Code,
                                                    IsLimited = Channels.IsLimited
                                                };
                                                services.SocialChannels.Add(SChannel);
                                            }
                                        }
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

                                        services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ChargingType);
                                        services.TimeSegment = Service.TimeSegment.ToString();
                                        if (AvailableService != null && PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.Promotions != null)
                                        {
                                            foreach (PromotionBenefit Promo in PredefinedPlan.PlanPrice.Promotions)
                                            {
                                                if (Promo.FreePlan != null)
                                                {
                                                    Service freeService = AvailableService.FirstOrDefault(x => x.Promotions != null && x.Id == Promo.FreePlan.ID);
                                                    if (freeService != null && !PackDetailsResponseObj.Services.Any(x => x.ID == freeService.Id))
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
                                                        foreach (var item in mappingList)
                                                        {
                                                            if (Promo.FreePlan.PromotionClass == item[0])
                                                            {
                                                                Freeservices.ChargingType = item[1];
                                                            }
                                                        }
                                                        PackDetailsResponseObj.Services.Add(Freeservices);
                                                    }
                                                }
                                            }
                                        }
                                        PackDetailsResponseObj.Services.Add(services);
                                    }
                                    if (!string.IsNullOrEmpty(MVIVAOffersResponse))
                                    {
                                        AddCVMBonuses(MVIVAOffersResponse, PackDetailsResponseObj);
                                    }

                                    PackDetailsResponseObj.Countries = PacksCountries.Distinct().ToList();
                                    responseCode = "000";
                                    return PackDetailsResponseObj;



                                }
                                else
                                {
                                    responseCode = "-3";  // need mape error
                                    return PackDetailsResponseObj;
                                }

                            }
                            else
                            {
                                responseCode = "-3";  // need mape error
                                return PackDetailsResponseObj;
                            }
                        }


                    }
                }
                else
                {
                    responseCode = "-1";
                    return PackDetailsResponseObj;
                }


            }
        }

        public void AddService(PlanDTO _freePlanService, List<Service> AvailableService, PackDetailsResponse pack, string PromotionClass = "")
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


        static bool HasActiveContentServiceWithSameSubscriptionId(dynamic contentService, IEnumerable<dynamic> allContentServices)
        {
            // Check if there is another active content service with the same SubscriptionId
            return allContentServices.Any(cs =>
                (cs.CurrentPlans[0].ServiceStatus == "Active" || cs.CurrentPlans[0].ServiceStatus == "InActive") &&
                cs.CurrentPlans[0].SubscriptionID == contentService.CurrentPlans[0].SubscriptionID &&
                cs != contentService
            );
        }

        public EvaluateContentServicesResponse IsEligibleForLineValidity(string MSISDN, out string responseCode)
        {
            EvaluateContentServicesResponse oEvaluateContentServicesResponse = new EvaluateContentServicesResponse();
            try
            {
                using (POPlanServices client = new POPlanServices())
                {
                    responseCode = "000";
                    Core.POPlanServices.ResultCode resultCode;
                    var IsEligibleResponse = false;/*client.IsEligibleToPurchaseAddOnService(MSISDN, eServiceType.LineValidity, out resultCode);*/
                    oEvaluateContentServicesResponse.IsEligible = /*IsEligibleResponse.IsEligible;*/false;
                    return oEvaluateContentServicesResponse;
                }
            }
            catch (Exception)
            {
                responseCode = "-999";
                oEvaluateContentServicesResponse.IsEligible = false;
                return oEvaluateContentServicesResponse;
            }
        }


        public string MVIVAOffers(string MSISDN, string SeviceIds)
        {
            int response = 0;
            string APPlanguage = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";
            int nResponseCode = 0;
            // Get mVivaOffers from third-party service
            var mVivaOffersReponse = LP.WSC.Core.PelatroIntergration.PelatroWrapper.GetMvivaInAppOffers(MSISDN, "", APPlanguage,out nResponseCode);
            if (mVivaOffersReponse == null)
                return "";

            string json = mVivaOffersReponse.Content; // complete JSON here


            if (string.IsNullOrEmpty(mVivaOffersReponse.Content))
                return "";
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

        public void AddCVMBonuses(string MVIVAOffersResponse, PackDetailsResponse PackDetailsResponseObj)
        {
            if (!string.IsNullOrEmpty(MVIVAOffersResponse))
            {

                var root = JsonConvert.DeserializeObject<RootObject>(MVIVAOffersResponse);
                string Price = "";
                string OrginalPrice = "";
                string blueStrip = "";
                string blueStrip2 = "";
                string blueStripIconsUrl1 = "";
                string blueStripIconsUrl2 = "";
                string offerStartDate = root.mVivaOffers.offers.FirstOrDefault()?.offerStartDate ?? "";
                string offerEndDate = root.mVivaOffers.offers.FirstOrDefault()?.offerEndDate ?? "";
                string navigationId5 = "";
                var allServices = new List<DataContract.GetPlans.Services>();
                foreach (var offer in root.mVivaOffers.offers)
                {
                    if (offer.channels?.primaryMessage?.Count == 0) continue;

                    var message = offer.channels.primaryMessage[0].message;                   
                    blueStrip = message.blueStrip1;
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
                            var predefinedRequest = new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter };
                            if (packType == 0 || packType == (int)epackType.Mix)
                                predefinedRequest.PackageTypeID = 7;
                            PredefinedPlanService = client.GetPredefinedPlans(predefinedRequest, out resultCode);

                            if (productCodes == 5 || ProdcutCodes.Any(x => x.ProductId == productCodes))
                            {
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle, eServiceChargingType.Promotion, eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            }
                            else
                            {
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                            }                            
                        }
                        else
                        {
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
                                    else 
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
                        }
                        else
                        {                            
                            packagePriceTables = client.GetAllPackagePriceListByCustomer(productCodes, true, MSISDN, out resultCode);
                            if (!string.IsNullOrEmpty(MSISDN))
                            {


                                PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter, PackageTypeID = 7, MSISDN = MSISDN }, out resultCode);
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs }, out resultCode);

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
                           
                            pack.ProductCode = productCodes;
                            pack.ID = PredefinedPlan.Id.ToString();
                            pack.Countries = PacksCountries.Distinct().ToList();
                            pack.PackageType = PredefinedPlan.PackageType;
                            pack.Price = PredefinedPlan.PlanPrice.NetCost;
                            ApplyPriceVatInclusive(pack);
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
                                    pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount });
                                }
                            }
                            else
                            {
                                pack.PriceDetails = PredefinedPlan.PlanPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                if (PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount > 0)
                                {
                                    pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = PredefinedPlan.PlanPrice.TotalPromotionDiscountAmount });
                                }
                            }
                            pack.Services = pack.Services.OrderBy(x => x.Weight).ToList();                           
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
                               
                                pack.ProductCode = productCodes;
                                pack.ID = availableService.Id.ToString();
                                pack.Countries = PackCountries.Distinct().ToList();
                                pack.Zones = PackZones.Distinct().ToList();
                                pack.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                                pack.Price = freePlan != null ? freePlan.NetCost : availableService.Cost;
                                ApplyPriceVatInclusive(pack);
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
                                        pack.PriceDetails.Add(new PriceDetailsObj { Type = "Discount", Value = freePlan.PromotionDiscountAmount });
                                    }
                                }
                                else
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                                    pack.PriceDetails = availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                    if (freePlan != null && freePlan.PromotionDiscountAmount > 0)
                                    {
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

        /// <summary>Sets <see cref="availablePacks.PriceVATIncl"/> from <see cref="availablePacks.Price"/> using <see cref="_vATPercent"/> (whole %); if unset or zero, uses 15%.</summary>
        private void ApplyPriceVatInclusive(availablePacks pack)
        {
            if (pack == null) return;
            decimal pct = _vATPercent > 0 ? _vATPercent : 15m;
            pack.PriceVATIncl = Math.Round(pack.Price * (1 + pct / 100m), 2, MidpointRounding.AwayFromZero);
        }

        public List<availablePacks> ApplyFilters(List<availablePacks> packs, AvailablePacksRequest request)
        {
            if (packs == null) return new List<availablePacks>();
            if (request == null) return packs;

            var f = request.PlanSearchFilters;
            decimal? minPrice = f?.MinPrice;
            decimal? maxPrice = f?.MaxPrice;
            decimal? minData = f?.MinData;
            decimal? maxData = f?.MaxData;
            int? minCallMin = f?.MinCallMin;
            int? maxCallMin = f?.MaxCallMin;
            List<double> validityDays = f?.Validity;
            List<string> callingDestinations = f?.CallingDestinations;
            string sort = request.Sort;

            var filtered = packs.AsEnumerable();

            if (minPrice.HasValue)
                filtered = filtered.Where(p => p.Price >= minPrice.Value);
            if (maxPrice.HasValue && maxPrice.Value >= 0)
                filtered = filtered.Where(p => p.Price <= maxPrice.Value);

            if (validityDays != null && validityDays.Count > 0)
                filtered = filtered.Where(p => validityDays.Contains(p.ValidityInDays));

            if (minData.HasValue || (maxData.HasValue && maxData.Value >= 0))
            {
                filtered = filtered.Where(pack =>
                {
                    decimal totalDataGB = GetTotalDataInGB(pack);
                    if (totalDataGB < 0)
                    {
                        if (maxData.HasValue && maxData.Value >= 0) return false;
                        return true;
                    }
                    if (minData.HasValue && totalDataGB < (decimal)minData.Value) return false;
                    if (maxData.HasValue && maxData.Value >= 0 && totalDataGB > (decimal)maxData.Value) return false;
                    return true;
                });
            }

            if (minCallMin.HasValue || (maxCallMin.HasValue && maxCallMin.Value >= 0))
            {
                filtered = filtered.Where(pack =>
                {
                    decimal totalMinutes = GetTotalCallMinutes(pack);
                    if (totalMinutes < 0)
                    {
                        if (maxCallMin.HasValue && maxCallMin.Value >= 0) return false;
                        return true;
                    }
                    if (minCallMin.HasValue && totalMinutes < minCallMin.Value) return false;
                    if (maxCallMin.HasValue && maxCallMin.Value >= 0 && totalMinutes > maxCallMin.Value) return false;
                    return true;
                });
            }

            if (callingDestinations != null && callingDestinations.Count > 0)
            {
                var destinations = callingDestinations.Select(c => c?.Trim().ToUpperInvariant()).Where(c => !string.IsNullOrEmpty(c)).ToList();
                if (destinations.Count > 0)
                {
                    filtered = filtered.Where(pack =>
                    {
                        var packCountries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        if (pack.Countries != null)
                            foreach (var c in pack.Countries)
                                if (!string.IsNullOrEmpty(c)) packCountries.Add(c.Trim().ToUpperInvariant());
                        if (pack.Services != null)
                            foreach (var s in pack.Services)
                                if (s.Countries != null)
                                    foreach (var c in s.Countries)
                                        if (!string.IsNullOrEmpty(c)) packCountries.Add(c.Trim().ToUpperInvariant());
                        return destinations.Any(d => packCountries.Contains(d));
                    });
                }
            }

            var result = filtered.ToList();

            if (!string.IsNullOrWhiteSpace(sort))
            {
                if (sort == esort.price_desc.ToString())
                    result = result.OrderByDescending(x => x.Price).ToList();
                else if (sort == esort.price_asc.ToString())
                    result = result.OrderBy(x => x.Price).ToList();
                else if (sort == esort.validity_asc.ToString())
                    result = result.OrderBy(x => x.ValidityInDays).ToList();
                else if (sort == esort.validity_desc.ToString())
                    result = result.OrderByDescending(x => x.ValidityInDays).ToList();
                else if (sort == esort.weight_desc.ToString())
                    result = result.OrderByDescending(x => x.Weight ?? 0).ToList();
                else if (sort == esort.weight_asc.ToString())
                    result = result.OrderBy(x => x.Weight ?? 0).ToList();
            }

            return result;
        }

        private static decimal GetTotalDataInGB(availablePacks pack)
        {
            if (pack?.Services == null) return 0;
            decimal totalBytes = 0;
            foreach (var s in pack.Services)
            {
                if (s == null) continue;
                var type = (s.Type ?? "").Trim();
                if (!DataServiceTypes.Contains(type)) continue;
                if (s.Value < 0) return -1;
                var unit = (s.Unit ?? "").ToUpperInvariant();
                if (unit == "GB")
                    totalBytes += s.Value * 1024m * 1024m * 1024m;
                else if (unit == "MB")
                    totalBytes += s.Value * 1024m * 1024m;
                else
                    totalBytes += s.Value;
            }
            return totalBytes / (1024m * 1024m * 1024m);
        }

        private static decimal GetTotalCallMinutes(availablePacks pack)
        {
            if (pack?.Services == null) return 0;
            decimal totalMs = 0;
            foreach (var s in pack.Services)
            {
                if (s == null) continue;
                var type = (s.Type ?? "").Trim();
                if (!CallingServiceTypes.Contains(type)) continue;
                if (s.Value < 0) return -1;
                var unit = (s.Unit ?? "").ToUpperInvariant();
                if (unit == "MILLISECONDS" || unit == "MS")
                    totalMs += s.Value;
                else if (unit == "SECONDS" || unit == "S")
                    totalMs += s.Value * 1000m;
                else if (unit == "MINUTES" || unit == "MIN")
                    totalMs += s.Value * 60000m;
                else
                    totalMs += s.Value;
            }
            return totalMs / 60000m;
        }

        /// <summary>
        /// Computes filter bounds (price, data, minutes, validity, countries) from a list of packs.
        /// Used by Predefined/PlanFilters API for Friendi in-memory filter derivation.
        /// </summary>
        public static FilterBoundsFromPacksResult ComputeFilterBoundsFromPacks(List<availablePacks> packs)
        {
            var result = new FilterBoundsFromPacksResult();
            if (packs == null || packs.Count == 0)
                return result;

            var prices = new List<decimal>();
            var dataGbList = new List<decimal>();
            var minutesList = new List<decimal>();
            var validityDaysSet = new HashSet<double>();
            var countriesSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool hasUnlimitedData = false;
            bool hasUnlimitedMinutes = false;

            foreach (var pack in packs)
            {
                if (pack == null) continue;
                if (pack.Price > 0)
                    prices.Add(pack.Price);
                if (pack.ValidityInDays > 0)
                    validityDaysSet.Add(pack.ValidityInDays);
                if (pack.Countries != null)
                    foreach (var c in pack.Countries)
                        if (!string.IsNullOrWhiteSpace(c))
                            countriesSet.Add(c.Trim());
                if (pack.Services != null)
                {
                    foreach (var s in pack.Services)
                        if (s?.Countries != null)
                            foreach (var c in s.Countries)
                                if (!string.IsNullOrWhiteSpace(c))
                                    countriesSet.Add(c.Trim());
                }
                decimal dataGb = GetTotalDataInGB(pack);
                if (dataGb < 0)
                    hasUnlimitedData = true;
                else if (dataGb > 0)
                    dataGbList.Add(dataGb);
                decimal minutes = GetTotalCallMinutes(pack);
                if (minutes < 0)
                    hasUnlimitedMinutes = true;
                else if (minutes > 0)
                    minutesList.Add(minutes);
            }

            result.MinPrice = prices.Count > 0 ? (int)prices.Min() : 0;
            result.MaxPrice = prices.Count > 0 ? (int)Math.Ceiling(prices.Max()) : 0;
            result.MinDataGB = dataGbList.Count > 0 ? (int)dataGbList.Min() : 0;
            result.MaxDataGB = dataGbList.Count > 0 ? (int)Math.Ceiling(dataGbList.Max()) : 0;
            result.HasUnlimitedData = hasUnlimitedData;
            result.MinMinutes = minutesList.Count > 0 ? (int)minutesList.Min() : 0;
            result.MaxMinutes = minutesList.Count > 0 ? (int)Math.Ceiling(minutesList.Max()) : 0;
            result.HasUnlimitedMinutes = hasUnlimitedMinutes;
            result.ValidityDays = validityDaysSet.OrderBy(x => x).ToList();
            result.Countries = countriesSet.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            return result;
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

        private static readonly HashSet<string> DataServiceTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            POPlanServicesDataContract.eServiceType.DATA.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.DATA_SOCIAL.ToString().Replace('_', '-')
        };

        private static readonly HashSet<string> CallingServiceTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CALL",
            POPlanServicesDataContract.eServiceType.VOICE_LCL.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_INT.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_IN_ROM.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_OUT_ROM.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_OUT_ROM_LOCAL.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_OUT_ROM_HOME.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_OUT_ROM_INT.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_INT_OFF_PEAK.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_ON_NET.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_FLEXI.ToString().Replace('_', '-'),
            POPlanServicesDataContract.eServiceType.VOICE_CAPPED.ToString().Replace('_', '-')
        };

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
    }

    /// <summary>
    /// Result of computing filter bounds from a list of packs. Used by Predefined/PlanFilters for Friendi.
    /// </summary>
    public class FilterBoundsFromPacksResult
    {
        public int MinPrice { get; set; }
        public int MaxPrice { get; set; }
        public int MinDataGB { get; set; }
        public int MaxDataGB { get; set; }
        public bool HasUnlimitedData { get; set; }
        public int MinMinutes { get; set; }
        public int MaxMinutes { get; set; }
        public bool HasUnlimitedMinutes { get; set; }
        public List<double> ValidityDays { get; set; }
        public List<string> Countries { get; set; }
    }
}

