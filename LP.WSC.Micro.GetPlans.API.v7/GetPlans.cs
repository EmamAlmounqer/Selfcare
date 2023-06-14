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
                                    else if(IsKWT)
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
                                        else if(IsKWT)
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
                                if (Service.ZoneIds != null && Service.ZoneIds.Count > 0)
                                {
                                    services.Countries = new List<string>();
                                    foreach (int Zones in Service.ZoneIds)
                                    {

                                        string _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                        services.Countries.Add(_CountryCodeISO3);
                                    }
                                    //services.Countries = CountriesWithOperators.Where(x => Service.ZoneIds==x.ZoneIds).Select(x => x.CountryCodeISO3).ToList();


                                    foreach (string Countrie in services.Countries)
                                    {
                                        PacksCountries.Add(Countrie);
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
                                    Service freeService = AvailableService.FirstOrDefault(x => x.Promotions != null && x.Id == Promo.FreePlan.ID);
                                    if (freeService != null)
                                    {
                                        LP.WSC.Micro.DataContract.GetPlans.Services Freeservices = new LP.WSC.Micro.DataContract.GetPlans.Services();
                                        Freeservices.ID = freeService.Id;
                                        Freeservices.Name = freeService.Name;
                                        Freeservices.Price = 0;
                                        Freeservices.Type = freeService.ServiceType.ToString().Replace('_', '-'); ;
                                        Freeservices.PriceVATExc = 0;
                                        Freeservices.VATPercentage = 0;
                                        Freeservices.ValidityInDays = freeService.DurationInDays;
                                        Freeservices.Value = Freeservices.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(freeService.InitialValue) / 100 : freeService.InitialValue;
                                        Freeservices.Unit = UnitMaping(freeService.Unit);
                                        Freeservices.CountryCode = null;
                                        Freeservices.ChargingType = eServiceChargingType.Promotion.ToString();//Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), _freePlanService.Type);
                                        Freeservices.TimeSegment = AvailableService.FirstOrDefault(x => x.Id == freeService.Id)?.TimeSegment.ToString() ?? null; //_freePlanService.TimeSegment.ToString();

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

                            pack.ID = PredefinedPlan.Id.ToString();
                            pack.Countries = PacksCountries.Distinct().ToList();
                            pack.PackageType = PredefinedPlan.PackageType;
                            pack.Price = PredefinedPlan.PlanPrice.NetCost;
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
                                        foreach (var _freePlanServices in freePlanService)
                                        {
                                            bool IsAdded = false;
                                            foreach (var item in mappingList)
                                            {
                                                if (_freePlanServices.PromotionClass == item[0])
                                                {
                                                    AddService(_freePlanServices, AvailableService, pack, item[1]);
                                                    IsAdded = true;
                                                }
                                            }
                                            if (!IsAdded)
                                                AddService(_freePlanServices, AvailableService, pack);
                                        }


                                    }
                                }
                                //---------------------------------------------------------------------------------------------------------------------------------
                                // pack.Services.Add(services);
                                pack.ID = availableService.Id.ToString();
                                pack.Countries = PackCountries.Distinct().ToList();
                                pack.Zones = PackZones.Distinct().ToList();
                                pack.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                                pack.Price = availableService.Cost;
                                pack.ValidityInDays = availableService.DurationInDays;
                                pack.ChargingType = availableService.ChargingType.ToString();
                                pack.packCode = "Single" + "_" + availableService.Id;
                                pack.IsEligible = availableService.IsEnabled;
                                pack.Weight = availableService.Weight;
                                if (availableService.PriceDetails == null || availableService.PriceDetails.Count == 0)
                                {
                                    pack.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                                }
                                else
                                {
                                    pack.PriceDetails = availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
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
        public void AddService(PlanDTO _freePlanService, List<Service> AvailableService, availablePacks pack, string PromotionClass = "")
        {
            LP.WSC.Micro.DataContract.GetPlans.Services Freeservices = new LP.WSC.Micro.DataContract.GetPlans.Services();
            Freeservices.ID = _freePlanService.ID;
            Freeservices.Name = _freePlanService.GroupName;
            Freeservices.Price = 0;
            Freeservices.Type = _freePlanService.Type.ToString().Replace('_', '-'); ;
            Freeservices.PriceVATExc = 0;
            Freeservices.VATPercentage = 0;
            Freeservices.ValidityInDays = _freePlanService.Duration;
            Freeservices.Value = Freeservices.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(_freePlanService.Value) / 100 : _freePlanService.Value;
            Freeservices.Unit = _freePlanService.Unit;
            Freeservices.CountryCode = null;//_freePlanService.CountryCode;
                                            // add new change 
            Freeservices.ChargingType = !string.IsNullOrEmpty(PromotionClass) ? PromotionClass : eServiceChargingType.Promotion.ToString();//Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), _freePlanService.Type);

            Freeservices.TimeSegment = AvailableService.FirstOrDefault(x => x.Id == _freePlanService.ID)?.TimeSegment.ToString() ?? null; //_freePlanService.TimeSegment.ToString();

            pack.Services.Add(Freeservices);
        }
    }

}

