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
        private List<int> ContentServicesId = ConfigurationManager.AppSettings.Get("ContentServicesId").ToIntegerList();
        public List<availablePacks> AvailablePacks(string MSISDN, string producCodes, string ServiceTypes, int packType, string filter, string sort, int regId, out string responseCode)
        {
            LP.WSC.Micro.DataContract.GetPlans.Services Services = new LP.WSC.Micro.DataContract.GetPlans.Services();
            List<availablePacks> AvailablePacks = new List<availablePacks>();
            List<PlanPrice> packagePriceTables = new List<PlanPrice>();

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

                    if (filter != null)
                    {

                        if (IsKSA)
                        {
                            packagePriceTables = client.GetPackagePriceList(productCodes, true, out resultCode);
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter }, out resultCode);
                            AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle }, Filters = Filter }, out resultCode);
                        }
                        else
                        {
                            packagePriceTables = client.GetPackagePriceList(productCodes, true, out resultCode);
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, Filters = Filter, PackageTypeID = 7 }, out resultCode);
                            if (MSISDN != null)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter, MSISDN = MSISDN }, out resultCode);
                            else AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, Filters = Filter }, out resultCode);
                        }

                    }
                    else
                    {



                        if (IsKSA)
                        {
                            packagePriceTables = client.GetPackagePriceList(productCodes, true, out resultCode);
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel }, out resultCode);
                            AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        }
                        else
                        {
                            packagePriceTables = client.GetPackagePriceList(productCodes, true, out resultCode);
                            PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = productCodes, ChannelID = Channel, PackageTypeID = 7 }, out resultCode);
                            if (MSISDN != null)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes, MSISDN = MSISDN }, out resultCode);
                            else AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCodes }, out resultCode);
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
                                services.IsEligible = true;
                                if (Service.ZoneIds != null)
                                {
                                    services.Countries = CountriesWithOperators.Where(x => Service.ZoneIds.Contains(x.ZoneId)).Select(x => x.CountryCodeISO3).ToList();
                                    foreach (string Countrie in services.Countries)
                                    {
                                        PacksCountries.Add(Countrie);
                                    }


                                }
                                services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ChargingType);
                                services.TimeSegment = Service.TimeSegment.ToString();
                              
                                pack.Services.Add(services);




                            }

                            pack.ID = PredefinedPlan.Id.ToString();
                            pack.Countries = PacksCountries.Distinct().ToList();
                            pack.PackageType = PredefinedPlan.PackageType;
                            pack.Price = PredefinedPlan.PlanPrice.NetCostVATExc;
                            pack.ValidityInDays = PredefinedPlan.ServiceList.Select(x => x.DurationInDays).FirstOrDefault();
                            pack.ExpiryDate = PredefinedPlan.Validity.ToWSCFormat();
                            pack.ChargingType = PredefinedPlan.ServiceList.Select(x => x.ChargingType).FirstOrDefault().ToString();
                            pack.packCode = "Mix" + "_" + PredefinedPlan.PredefinedPlanNameEn;
                           
                            AvailablePacks.Add(pack);




                        }
                    }
                    //------------------fill AvailableService------------------------------------------
                    if (packType == 0 || packType == (int)epackType.Single)
                    {
                        foreach (var availableService in AvailableService)
                        {
                            List<string> PackCountries = new List<string>();
                            List<string> PackZones = new List<string>();

                            availablePacks pack = new availablePacks();
                            pack.Services = new List<DataContract.GetPlans.Services>();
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
                            services.IsEligible = true;
                            if (availableService.ZoneIds != null)
                            {
                                services.Countries = new List<string>();
                                services.Zones = new List<string>();
                                string ISO3 = null;
                                foreach (int ZoneId in availableService.ZoneIds)
                                {


                                    List<Core.ExternalProductAPIs.Country> CountriesAndZonesDetails = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneId)).ToList();

                                    //ISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).CountryCodeISO3;
                                    //Zone = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).Zones.Select(x=>x.Name).FirstOrDefault();

                                    foreach (var Countrie in CountriesAndZonesDetails)
                                    {
                                        services.Countries.Add(Countrie.CountryCodeISO3);
                                        PackCountries.Add(Countrie.CountryCodeISO3);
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
                                List<PlanDTO> freePlanService = freePlan.Promotions.Select(x => x.FreePlan).ToList();

                                if (freePlanService != null)
                                {
                                    foreach (var _freePlanService in freePlanService)
                                    {
                                        LP.WSC.Micro.DataContract.GetPlans.Services Freeservices = new LP.WSC.Micro.DataContract.GetPlans.Services();
                                        Freeservices.ID = _freePlanService.ID;
                                        Freeservices.Name = _freePlanService.GroupName;
                                        Freeservices.Price = 0;
                                        Freeservices.Type = _freePlanService.Type.ToString().Replace('_', '-'); ;
                                        Freeservices.PriceVATExc = 0;
                                        Freeservices.VATPercentage = 0;
                                        Freeservices.ValidityInDays = _freePlanService.Duration;
                                        Freeservices.Value = _freePlanService.Value;
                                        Freeservices.Unit = _freePlanService.Unit;
                                        Freeservices.CountryCode = null;//_freePlanService.CountryCode;
                                        Freeservices.ChargingType = eServiceChargingType.Promotion.ToString();//Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), _freePlanService.Type);
                                        Freeservices.TimeSegment = AvailableService.FirstOrDefault(x=>x.Id == _freePlanService.ID).TimeSegment.ToString(); //_freePlanService.TimeSegment.ToString();
                                        Freeservices.IsEligible = true;
                                        pack.Services.Add(Freeservices);
                                    }


                                }
                            }
                            //---------------------------------------------------------------------------------------------------------------------------------
                            // pack.Services.Add(services);
                            pack.ID = availableService.Id.ToString();
                            pack.Countries = PackCountries.Distinct().ToList();
                            pack.Zones = PackZones.Distinct().ToList();
                            pack.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                            pack.Price = availableService.CostVATExc;
                            pack.ValidityInDays = availableService.DurationInDays;
                            pack.ChargingType = availableService.ChargingType.ToString();
                            pack.packCode = "Single" + "_" + availableService.Id;
                          
                            AvailablePacks.Add(pack);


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




                        responseCode = "000";
                        return SortAvailablePacks;



                    }

                }
                responseCode = "000";
                return AvailablePacks;
            }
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




    }

}

