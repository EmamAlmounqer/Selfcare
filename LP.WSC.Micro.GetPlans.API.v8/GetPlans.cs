using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.PelatroIntergration;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.NobillCommunicator;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;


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
        private decimal _vATPercent = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["VATPercent"]);
        private List<int> _excludedCodesFromVAT = System.Configuration.ConfigurationManager.AppSettings["ExcludedCodesFromVAT"].ToIntegerList();
        private bool DisableAllowChangePlan = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("DisableAllowChangePlan") ?? "false");
        private bool _enableNonRenewableBundle = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNonRenewableBundle") ?? "false");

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
                    //Price = message.planPriceDiscounted;
                    //OrginalPrice = message.planPriceOriginal;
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
                //if(!string.IsNullOrEmpty(Price) && !string.IsNullOrEmpty(OrginalPrice))
                //    PackDetailsResponseObj.Price =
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
    }
}

