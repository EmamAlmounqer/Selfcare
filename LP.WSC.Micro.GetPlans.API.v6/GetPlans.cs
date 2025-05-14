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
using LP.WSC.NobillCommunicator;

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
        private string PromotionContentPromotionClass = ConfigurationManager.AppSettings["PromotionContentPromotionClass"];
        private string Reward_PromotionClass = ConfigurationManager.AppSettings["Reward.PromotionClass"];
        private string ServiceContentCategory = ConfigurationManager.AppSettings["ServiceContentCategory"];
        private string SRE_ChargingType = ConfigurationManager.AppSettings["SRE_ChargingType"];
        private bool IncludeZonesInPack = Convert.ToBoolean(ConfigurationManager.AppSettings.Get("IncludeZonesInPack") ?? "true");
        private string ServiceContentCategory = ConfigurationManager.AppSettings["ServiceContentCategory"];
        private string SRE_ChargingType = ConfigurationManager.AppSettings["SRE_ChargingType"];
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
        public PackagePriceResponse GetPackagePrice(string subscriptionTypeIDs, int regId, out int responseCode)
        {
            PackagePriceResponse result = new PackagePriceResponse();
            if (string.IsNullOrEmpty(subscriptionTypeIDs) || subscriptionTypeIDs.StartsWith(",") || !(Regex.Match(subscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(subscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = -1;
                return result;
            }
            List<int> ListIDs = subscriptionTypeIDs.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            responseCode = -1;
            PlanPrice planPrice = null;
            ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                using (POPlanServices client = new POPlanServices())
                {
                    planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } }, true, out resultCode);
                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    result.OriginalPrice = (float)planPrice.TotalCost;
                    result.DiscountPercentage = (float)planPrice.DiscountPercent;
                    result.DiscountedPrice = (float)planPrice.NetCost;
                    result.DiscountValue = (float)planPrice.DiscountAmount;
                    result.OriginalPriceVATExc = planPrice.TotalCostVATExc;
                    result.VATPercentage = planPrice.VATPercentage;
                    result.DiscountedPriceVATExc = planPrice.NetCostVATExc;
                    result.PriceDetails = planPrice.PriceDetails == null ? null : planPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                    List<PromotionDTO> lstPromotionDTOs = planPrice.Promotions.Where(p => p.PromotionDTO != null).Select(x => x.PromotionDTO).ToList();

                    if (lstPromotionDTOs != null && lstPromotionDTOs.Count > 0)
                    {
                        result.Promotions = new List<PackagePromotion>();
                        lstPromotionDTOs.ForEach(p => result.Promotions.Add(new PackagePromotion() { Type = p.Type, Value = p.Value.Replace("_", "-") }));

                    }
                    responseCode = 0;
                }
            }
            return result;

        }
        /// <summary>
        /// Get Available Plans With Bundles
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes, string email, int regId, out string responseCode)
        {

            responseCode = "0";
            AvailablePlansWithBundlesResponse result = new AvailablePlansWithBundlesResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            List<Service> AvailableService = null;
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
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceTypes = ListIDs, ProductCode = client.GetProductCode(regId) }, out resultCode);
                    }
                    else
                    {
                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = client.GetProductCode(regId) }, out resultCode);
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
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        plans.Add(purchasablePlan);
                    }
                }
                result.AvailablePlans = plans;
                result.Bundles = new List<Bundle>(); //GetBundles();
                return result;
            }
        }
        /// <summary>
        /// Get Next Plan Renewal Date
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public NextPlansRenewal GetNextPlanRenewal(string MSISDN, int regId, out string responseCode)
        {
            NextPlansRenewal result = new NextPlansRenewal();
            List<int> IsChangeBaseList = new List<int>();
            PlanPrice planPrice = null;

            using (WSCEntities db = new WSCEntities())
            {

                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    responseCode = "-2";
                    return new NextPlansRenewal();
                }
                using (POPlanServices client = new POPlanServices())
                {
                    NextRenewalDetails nextrenewaldetails;
                    responseCode = "1000";
                    ResultCode resultCode = new ResultCode();
                    nextrenewaldetails = client.GetNextRenewalDetails(MSISDN, 0, out resultCode);
                    responseCode = resultCode.ErrorCode;
                    bool islastrenewalfailed = nextrenewaldetails.CurrentPlansStatus == eSubscriptionStatus.Failed || nextrenewaldetails.CardPaymentSupport == eCardPaymentSupport.OfflineNotSupported ? true : false;
                    bool isLastPaymentFailedDueToNonRecurringCard = nextrenewaldetails.CardPaymentSupport == eCardPaymentSupport.OfflineNotSupported ? true : false;
                    bool IsPlanPaused = nextrenewaldetails.IsPaused == true ? true : false;
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {

                        result.Date = nextrenewaldetails.NextRenewalDate.ToWSCFormat();
                        result.IsLastRenewalFailed = IsPlanPaused ? false : islastrenewalfailed;
                        result.isLastPaymentFailedDueToNonRecurringCard = IsPlanPaused ? false : isLastPaymentFailedDueToNonRecurringCard;
                        result.IsPlanPaused = IsPlanPaused;
                        result.RenewalPaymentPending = GetPendingPayments((int)eServiceTypes.RetryRenewal, regId);
                        result.NextPaymentDate = nextrenewaldetails?.NextPaymentDate.ToWSCFormat();
                        result.NextRenewalProductCode = nextrenewaldetails.NextRenewalProductCode;

                        //using (POPlanServices POclient = new POPlanServices())
                        //{
                        //    ResultCode priceResultCode;

                        //    planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = , CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } }, out priceResultCode);
                        //    if (priceResultCode.ErrorCode == "000")
                        //    {
                        //        result.PackagePrice = planPrice.NetCost;
                        //    }
                        //}
                        return result;
                    }
                    else
                    {
                        result.Date = Convert.ToDateTime("2017-02-01 12:00:00 AM").ToWSCFormat();
                        result.IsLastRenewalFailed = IsPlanPaused == true ? false : islastrenewalfailed;
                        result.IsPlanPaused = IsPlanPaused;
                        responseCode = "000";
                        return result;
                    }
                }
            }
        }
        /// <summary>
        /// Get Enabled Services
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public AvailablePlansResponse GetEnabledServices(string MSISDN, string serviceTypes, int regId, bool includeVanityPlan, out string responseCode)
        {
            responseCode = "0";
            string phoneNumber = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            List<int> RecommendedPlans = new List<int>();
            DateTime PlanRecommendationDate = DateTime.MinValue;
            SubscriptionRecommendedPlans subscriptionRecommendedPlans = null;
            ResultCode resultCode;
            ResultCode RecommendedPlansresultCode;
            List<Service> AvailableService = null;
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
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
                using (POPlanServices client = new POPlanServices())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceTypes = ListIDs, ProductCode = client.GetProductCode(regId), ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        responseCode = resultCode.ErrorCode;
                    }
                    else
                    {
                        AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = client.GetProductCode(regId), ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        responseCode = resultCode.ErrorCode;

                    }
                    if (db.Booked_Numbers.Any(p => p.BookedNumber == phoneNumber && p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit))
                    {
                        subscriptionRecommendedPlans = client.GetSubscriptionRecommendedPlans(phoneNumber, out RecommendedPlansresultCode);
                        if (RecommendedPlansresultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                        {
                            if (subscriptionRecommendedPlans != null && subscriptionRecommendedPlans.RecommendedPlansIDs != null)
                            {
                                PlanRecommendationDate = subscriptionRecommendedPlans.PlanRecommendationDate;
                                RecommendedPlans = subscriptionRecommendedPlans.RecommendedPlansIDs;
                            }
                        }
                    }
                }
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
                        purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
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
                        plans.Add(purchasablePlan);
                    }
                    if (PlanRecommendationDate != DateTime.MinValue)
                    {
                        if (PlanRecommendationDate.AddDays(ShowRecommendedPlansInDays) > DateTime.Now)
                        {
                            result.RecommendedPlans = RecommendedPlans;
                        }
                    }
                    int code = 0;
                    result.UpSellingBooster = GetUpSellingBooster(MSISDN, regId, out code);
                }
                result.AvailablePlans = plans;
                return result;
            }
        }
        /// <summary>
        /// Get Available All Plans
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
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
                        AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceTypes = ListIDs, ProductCode = client.GetProductCode(regId), IncludeDisabledServices = true }, out resultCode);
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

        /// <summary>
        /// Is Eligible For Doubling Data Offer
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN, int regId, out string responseCode)
        {
            using (POPlanServices client = new POPlanServices())
            {
                responseCode = "000";
                Core.POPlanServices.ResultCode resultCode;
                var checkAbilityForDoubleDataPromotion = client.CheckAbilityForPromotion(client.GetProductCode(regId), DoubleDataID, MSISDN, new List<int>(), out resultCode);
                return new DataContract.GetPlans.IsEligibleForDoublingDataOffer
                {
                    IsEligible = checkAbilityForDoubleDataPromotion.IsAllowed,
                    IsEligibleForBoosterDataDoubling = client.CheckAbilityForPromotion(client.GetProductCode(regId), BoostreDoubleID, MSISDN, new List<int>(), out resultCode).IsAllowed,
                    IsLastRenewalWithDataDoubling = checkAbilityForDoubleDataPromotion.AppliedForLastRenewal
                };
            }
        }
        /// <summary>
        /// Get Current Plans 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public LocalAndRoamingAndInternationalResponse GetCurrentPlans(string MSISDN, int regId, bool IncludeExpiredPromo, bool isIncludePromotion, out string responseCode)
        {
            LocalAndRoamingAndInternationalResponse CurrentPlansResponseobj = new LocalAndRoamingAndInternationalResponse();
            List<SubscriptionPlanV2> SubscriptionPlansList = new List<SubscriptionPlanV2>();
            SubscriptionPlanV2 subscriptionPlan = new SubscriptionPlanV2();
            List<SubscribedPlan> CurrentPlansObj = new List<SubscribedPlan>();
            SubscribedPlan SubscribedPlanObj = new SubscribedPlan();
            PurchasablePlan NextRenew = new PurchasablePlan();
            PlanPrice planPrice = null;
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
            PlanPrice nextRenewalPrice = null;
            string _simType = "both";
            // Dictionary<int, bool> CanBoostByServes = new Dictionary<int, bool>(); 


            List<PromotionBenefit> scheduledPromotions = new List<PromotionBenefit>();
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
                        });

                        responseCode = resultCode.ErrorCode;
                    }
                    else
                    {
                        responseCode = "-1";
                        return new LocalAndRoamingAndInternationalResponse();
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

                        if (bookedNumber != null && bookedNumber.VanityLevels.VanityID >= (int)VanityLevelId.Bronze)
                        {

                            availableAllPlansVanity = GetAvailableAllPlans(MSISDN, bookedNumber.VanityLevelId.ToString(), ServiceTypeID, regId, out Code);
                            List<int> currentsListIDs = currents.CustomerServices.Where(x => !x.IsBonus && !x.IsBooster).Select(x => x.CurrentServiceID).ToList();
                            List<int> plansVanityListIDs = availableAllPlansVanity.AvailablePlans.Select(x => x.ID).ToList();
                            if (!currentsListIDs.Except(plansVanityListIDs).Any())
                                CurrentPlansResponseobj.Local.PlanVanity = (int)bookedNumber.VanityLevels.VanityID;
                            else
                                CurrentPlansResponseobj.Local.PlanVanity = (int)VanityLevelId.Free;
                        }
                        else
                        {
                            CurrentPlansResponseobj.Local.PlanVanity = (int)VanityLevelId.Free;
                        }
                        plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL/*|| x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM*/).ToList();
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
                        CurrentPlansResponseobj.Local.AllowChangePlan = DisableAllowChangePlan == true ? true : currents.NextRenewalDetails.AllowChangePlan;
                        //CurrentPlansResponseobj.Local.AllowRenewNow = currents.NextRenewalDetails.AllowChangePlan;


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
                                    IsChangeBase = false;


                                }
                                listOfServices.Add(subscription.CurrentServiceID);
                                //CanBoostByServes = client.CanBoostForServiceTypes(MSISDN, listOfServices,out resultCode);
                                //bool _canBoost = CanBoostByServes.FirstOrDefault(item => item.Key==subscription.CurrentServiceID).Value;
                                CurrentPlansObj.Add(new SubscribedPlan
                                {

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
                                    SubscriptionID = subscription.SubscriptionId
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

                                if (IsChangeBase /*|| (subscription.ServiceChargingType == eServiceChargingType.Promotion && IsChangeBase==false)*/)
                                {
                                    subscriptionPlan.IsNextRenewalPlanSameToCurrent = subscription.IsNextRenewalPlanSameCurrentPlan;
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
                                                POPlanServices client1 = new POPlanServices();
                                                List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
                                                AvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG } }, out resultCode);
                                                string _serviceType = subscriptionPlan.ServiceType.Replace("-", "_");
                                                eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);


                                                Service AvailableServiceByServiceID = AvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);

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
                                                subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);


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
                                                    Service AvailableServiceByServiceID = AvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);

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

                                                }

                                                subscriptionPlan.NextRenew.Add(ObjPurchasablePlan);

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

                                            ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), (subscription.ServiceChargingType == LP.WSC.Core.POPlanServices.eServiceChargingType.StandaloneRenewable ? LP.WSC.Core.POPlanServices.eServiceChargingType.Promotion : subscription.ServiceChargingType)); //Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), subscription.ServiceChargingType);
                                            if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                            {
                                                ObjPurchasablePlan.Value = ConvertMillisecondsToMinutes(subscription.InitialBalance);
                                            }
                                            if (availableAllPlans.AvailablePlans.Any(p => p.ID == subscription.CurrentServiceID))
                                            {
                                                AvailablePlans = availableAllPlans.AvailablePlans.First(p => p.ID == subscription.CurrentServiceID);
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

                    //var currentCharging = currents.CustomerServices.Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList();// commented out by adham .Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList(); //.Where(x => x.IsBooster == false && x.ServiceChargingType != eServiceChargingType.Promotion && x.IsBonus==false);
                    //var currentCharging = currents.CustomerServices.Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList(); 
                    //if (IncludeContentServer)
                    var currentCharging = currents.CustomerServices.Where(x => x.ServiceChargingType == eServiceChargingType.RenewableBundle && !IsChangeBaseList.Any(i => i == x.CurrentServiceID)).ToList();//IsBooster == false && x.ServiceChargingType != eServiceChargingType.NonRenewableBundle && x.ServiceChargingType != eServiceChargingType.PAYG && x.ServiceChargingType != eServiceChargingType.Promotion && x.IsBonus == false).ToList();                                                                                                                                                    //var currentCharging = currents.CustomerServices.Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList(); 
                    //else
                    //    currentCharging = currents.CustomerServices.Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList();// commented out by adham .Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList(); //.Where(x => x.IsBooster == false && x.ServiceChargingType != eServiceChargingType.Promotion && x.IsBonus==false);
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


                        CurrentPlansResponseobj.Local.PackagePrice = planPrice.NetCost + planPrice.PromotionDiscountAmount;
                        CurrentPlansResponseobj.Local.DiscountedPrice = planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                        CurrentPlansResponseobj.Local.PlanPrice = planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;


                    }

                    if (IsChangeBaseList.Count > 0)
                    {
                        //ResultCode renewPriceResultCode;
                        planPrice = nextRenewalPrice; //client.GetPackagePrice(new SubscribeRequest { ServiceIds = NextPlansList, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } }, out renewPriceResultCode);
                                                      //if (priceResultCode.ErrorCode == "000")
                                                      //{
                        CurrentPlansResponseobj.Local.NextRenewalPackagePrice = IsKuwait ? planPrice.NetCost : planPrice.NetCost + planPrice.PromotionDiscountAmount;
                        CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PlanPrice = IsKuwait && currents.NextRenewalDetails.ContractRemainingRenewal == 0 ? planPrice.NetCost : IsKuwait ? planPrice.MonthlyNetCost : planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                        CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PackagePrice = IsKuwait ? planPrice.MonthlyNetCost : planPrice.NetCost + -planPrice.PromotionDiscountAmount;
                        CurrentPlansResponseobj.Local.NextPlansRenewalDetails.DiscountedPrice = IsKuwait ? planPrice.NetCost : planPrice.MonthlyNetCost - planPrice.PromotionDiscountAmount;
                        //CurrentPlansResponseobj.Local.DiscountedPrice = planPrice.NetCost + planPrice.DiscountAmount;


                        //}

                    }
                    else
                    {
                        CurrentPlansResponseobj.Local.NextPlansRenewalDetails.PlanPrice = IsKuwait && currents.NextRenewalDetails.ContractRemainingRenewal == 0 ? planPrice.NetCost : CurrentPlansResponseobj.Local.PlanPrice;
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
                                        if (sameTypePlanPromo.CurrentPlans.Select(x => x.ID).Contains(freePlanService.Id)) sameTypePlanPromo.IsNextRenewalPlanSameToCurrent = true;
                                        else sameTypePlanPromo.IsNextRenewalPlanSameToCurrent = false;

                                        PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                        //Fill from freePlanService
                                        //sameTypePlanPromo.NextRenew = new List<PurchasablePlan>();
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
                            };
                        }
                    }
                }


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
                                                    if (service.ServiceType.ToString().Replace("_", "-") == current.ServiceType)
                                                    {
                                                        current.NextRenew.Add(new PurchasablePlan()
                                                        {
                                                            ID = service.Id,
                                                            Name = service.Name,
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
                                                            // PromotionCode= service.Promotions.PromotionId + "_" + service.PluginCode

                                                        });

                                                        //if (current.CurrentPlans.Select(x => x.ID).Contains(service.Id)) current.IsNextRenewalPlanSameToCurrent = true;
                                                        //else current.IsNextRenewalPlanSameToCurrent = false;
                                                    }
                                                }
                                                var Currentids = current.CurrentPlans.Where(x => x.ChargingType != eServiceChargingType.Promotion.ToString() && x.ChargingType != eServiceChargingType.Booster.ToString()).ToList();
                                                var NextRenewids = current.NextRenew.Where(x => x.ChargingType != eServiceChargingType.Promotion.ToString() && x.ChargingType != eServiceChargingType.Booster.ToString()).ToList();
                                                var diff = Currentids.Select(x => x.ID).Except(NextRenewids.Select(x => x.ID)).Concat(NextRenewids.Select(x => x.ID).Except(Currentids.Select(x => x.ID)));
                                                current.IsNextRenewalPlanSameToCurrent = diff.ToList().Count() == 0;

                                                //if (Currentids.Select(x => x.ID) == NextRenewids.Select(x => x.ID)) current.IsNextRenewalPlanSameToCurrent = true;
                                                //else current.IsNextRenewalPlanSameToCurrent = false;
                                                //var CurrentResult = Currentids.Where(p => !NextRenewids.Any(l => p.ID == l.ID)).ToList();
                                                // if (CurrentResult.Count() == 0)
                                                // {
                                                //     var NextResult = NextRenewids.Where(p => !Currentids.Any(l => p.ID == l.ID)).ToList();
                                                //     if (NextResult.Count() != 0 && NextResult.Count() == 1)
                                                //     {
                                                //         current.IsNextRenewalPlanSameToCurrent = NextResult.FirstOrDefault().ChargingType == eServiceChargingType.Promotion.ToString();
                                                //     }
                                                //     else if (NextResult.Count() > 1)
                                                //     {
                                                //         current.IsNextRenewalPlanSameToCurrent = false;
                                                //     }
                                                // }
                                                // else if (CurrentResult.Count() == 1)
                                                // {
                                                //     current.IsNextRenewalPlanSameToCurrent = CurrentResult.FirstOrDefault().ChargingType == eServiceChargingType.Promotion.ToString();
                                                // }
                                                // else if (CurrentResult.Count() > 1)
                                                // {
                                                //     current.IsNextRenewalPlanSameToCurrent = false;
                                                // }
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
                                                    simType = _simType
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

                #region Content Services

                //----------------------------------------------------------------------Content Services Changes -----------------------------------
                WSCEntities context = new WSCEntities();
                List<DataAccess.PlanType> planTypes = context.PlanType.ToList();
                List<Core.POPlanServices.Service> ListOfAvailableServiceThatLeft = new List<Core.POPlanServices.Service>();
                List<string> plantypesName = planTypes.Where(x => ContentServicesId.Contains(x.ID)).Select(x => x.Name).ToList();
                if (plantypesName.Count > 0)
                {
                    ResultCode ResultCode = null;
                    ResultCode priceResultCode;

                    POPlanServices client1 = new POPlanServices();
                    List<LP.WSC.Core.POPlanServices.CustomerService> ListOfContentServices = new List<LP.WSC.Core.POPlanServices.CustomerService>();
                    ListOfContentServices = currents.CustomerServices.Where(x => plantypesName.Contains(x.ServiceType.ToString())).ToList<CustomerService>();

                    List<Core.POPlanServices.Service> ListOfAvailableService = new List<Core.POPlanServices.Service>();
                    ListOfAvailableService = client1.GetServices(new ServiceRequest { MSISDN = MSISDN, ProductCode = client1.GetProductCodeByMSISDN(regId, MSISDN), ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.StandaloneRenewable, eServiceChargingType.RenewableBundle } }, out resultCode);
                    ListOfAvailableService = ListOfAvailableService.Where(x => plantypesName.Contains(x.ServiceType.ToString()) && x.ServiceCategory == eServiceCategory.Content).ToList();

                    //--------------------Angami As Promation ---------------------------------------------------------
                    //var planPriceForContentServices = client1.GetPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = client1.GetProductCode(regId), MSISDN = MSISDN } }, out priceResultCode);
                    var objFreePlanPromos = planPrice.Promotions.Where(p => p.FreeServiceId != 0).ToList();
                    //List<Service> freePlansServices = new List<Core.POPlanServices.Service>();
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
                    string ProductCode = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId).ProductCode;

                    zones = clientExternal.GetZones(null, int.Parse(ProductCode));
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
                        //var preplanIds = PredefinedPlan.ServiceList.Select(x => x.Id);


                        //if (preplanIds.Contains(CustomerService.CurrentServiceID))
                        //{
                        //if (CustomerService.ServiceType == eServiceType.VOICE_INT )
                        //{
                        //    orignalUnit = GetSizeType(CustomerService.InitialBalance).Type;
                        //    RemainingUnit = GetSizeType(CustomerService.RemainingBalance).Type;
                        //}
                        //else
                        //{
                        CustomerService.RemainingBalance = ConvertMillisecondsToMinutes(CustomerService.RemainingBalance);
                        RemainingUnit = "milliseconds";
                        //}


                        double orignalSize = CustomerService.InitialBalance;
                        Service = new SubscripedPLan
                        {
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
                        //}

                        //};

                    }
                    CurrentPlansResponseobj.international = new SubscripedPacks();
                    CurrentPlansResponseobj.international.SubscripedPack = InternationalPacks;

                    responseCode = "000";

                }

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
                            Value = GetSizeType(item.InitialValue).Size,
                            PriceDetails = item.PriceDetails == null ? null : item.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList()
                        };
                        break;
                    }

                }
                code = 0;
                return plan;
            }
        }

        public bool GetPendingPayments(int serviceType, int regId)
        {
            PaymentsManagement paymentsmanagement = new PaymentsManagement();
            return paymentsmanagement.CheckPendingPayments(serviceType, regId, false);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="productCode"></param>
        /// <param name="includeVanityPlan"></param>
        /// <param name="regId"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<AvailablePlansWithPackagesPricing> GetAvailablePlansByProductCodeAsync(string productCode, bool includeVanityPlan, int regId, string serviceTypes, string MSISDN, bool isIncludePromotion, out string responseCode)
        {
            List<AvailablePlansWithPackagesPricing> AvailablePlansWithPackagesPricingList = new List<AvailablePlansWithPackagesPricing>();
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            foreach (var item in productCode.ToIntegerList())
            {
                AvailablePlansWithPackagesPricingList.Add(GetAvailablePlansByProductCode(item, includeVanityPlan, regId, serviceTypes, MSISDN, isIncludePromotion, out responseCode));
            }
            responseCode = "000";
            return AvailablePlansWithPackagesPricingList;
        }

        /// <summary>
        /// GetAvailablePlansByProductCode
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>

        public AvailablePlansWithPackagesPricing GetAvailablePlansByProductCode(int productCode, bool includeVanityPlan, int regId, string serviceTypes, string MSISDN, bool isIncludePromotion, out string responseCode)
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
            List<Service> AvailableSTCService = null;
            bool ExtractStandAllownServesis = true;
            if (string.IsNullOrEmpty(serviceTypes) || serviceTypes.StartsWith(",") || !(Regex.Match(serviceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(serviceTypes.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return result;
            }
            List<int> ListIDs = serviceTypes.ToIntegerList();

            bool isLineValidity = ListIDs.Count == 1 && ListIDs.FirstOrDefault() == (int)eServiceType.LineValidity;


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

                    if (!ListIDs.Contains((int)eServiceType.ANGHAMI) && !ListIDs.Contains((int)eServiceType.STARZPLAY) && !ListIDs.Contains((int)eServiceType.OSN) && !ListIDs.Contains((int)eServiceType.UFC) && !ListIDs.Contains((int)eServiceType.Discovery) && !ListIDs.Contains((int)eServiceType.BluTV) && !ListIDs.Contains((int)eServiceType.STC))
                    {
                        if (productCode == 5)
                        {
                            if (isLineValidity)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle } }, out resultCode);
                            else
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle } }, out resultCode);
                        }
                        else
                        {
                            if (isLineValidity)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle } }, out resultCode);
                            else if (IsKuwait)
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
                            if (isLineValidity)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle } }, out resultCode);
                            else
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle, eServiceChargingType.NonRenewableBundle } }, out resultCode);
                        }
                        else
                        {
                            if (isLineValidity)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.NonRenewableBundle } }, out resultCode);
                            else if (IsKuwait)
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = null, ProductCode = productCode, ServiceChargingType = null }, out resultCode);
                            else
                                AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        }
                        //AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
                        if (ListIDs.Contains((int)eServiceType.ANGHAMI))
                        {
                            AvailableAngamiService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.ANGHAMI }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { _enableNonRenewableBundle ? eServiceChargingType.NonRenewableBundle : eServiceChargingType.StandaloneRenewable } }, out resultCode);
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
                            AvailableSTARZPLAYService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.STARZPLAY }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { _enableNonRenewableBundle ? eServiceChargingType.NonRenewableBundle : eServiceChargingType.StandaloneRenewable } }, out resultCode);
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
                        if (ListIDs.Contains((int)eServiceType.STC))
                        {
                            AvailableSTCService = client.GetServices(new ServiceRequest { ServiceTypes = new List<int> { (int)eServiceType.STC }, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                            foreach (var STC in AvailableSTCService)
                            {
                                AvailableService.Add(STC);
                            }

                        }



                    }
                    responseCode = resultCode.ErrorCode;

                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        DateTime ExtendedValidityDate = DateTime.Now;
                        if (isLineValidity)
                        {
                            if (!string.IsNullOrEmpty(MSISDN))
                            {
                                NobillCommunicator.VMNobillAPIs.SubscribtionData subscribtionDetails = new NobillCommunicator.VMNobillAPIs.SubscribtionData();
                                NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                                if (subscribtionDetails.status.ToString().ToLower() == LineValidityStatus)
                                    ExtendedValidityDate = subscribtionDetails.expiry_date;
                            }
                        }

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

                            purchasablePlan.PlanValidity = service.DurationInDays;

                            //if(service.Promotions.Count>0)
                            //{
                            //    purchasablePlan.PromotionCode = service.Promotions.Select(x => x.PromotionId).FirstOrDefault() + "_" + service.Promotions.Select(x => x.PluginCode).FirstOrDefault();
                            //}

                            purchasablePlan.Commitment = 1;
                            purchasablePlan.isEligible = service.IsEnabled;
                            purchasablePlan.simType = _simType;
                            if (isLineValidity)
                            {
                                purchasablePlan.ExtendedValidityDate = ExtendedValidityDate.AddDays(service.DurationInDays).ToWSCFormat();
                            }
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
                            List<OffersDetail_preprod> dboffer_preprod = db.OffersDetail_preprod.ToList();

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

                            foreach (var offer in dboffer_preprod)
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
                        CustomerAgeRange oCustomerAgeRange = null;
                        List<PromoCode> BTLList = db.PromoCode.ToList();
                        List<PromoForLater> BTLPromotion = null;
                        List<CustomersOffers> ApplayedOffer = null;
                        List<PromotionRequest> PoPromoList = new List<PromotionRequest>();



                        POPlanServices POClient = new POPlanServices();
                        var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                        oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == regId);
                        bool isDifferentEmail = false;
                        var lstproductcodes = POFamilyProdact.ConvertAll<int>(y => y.ProductCode);
                        if (lstproductcodes.Contains(productCode))
                            isDifferentEmail = lstproductcodes.Contains(productCode);
                        if (oCustomerAgeRange != null && isDifferentEmail)
                        {
                            BTLPromotion = db.PromoForLater.Where(x => x.RegID == oCustomerAgeRange.SubRegId && /*x.BookedNumberID == NumberDetails.ID &&*/ x.IsReserved == true).ToList();
                            ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == oCustomerAgeRange.SubRegId /*&& x.BookedNumberId == null*/).ToList();
                        }
                        else if (oCustomerAgeRange != null && !isDifferentEmail)
                        {
                            BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.BookedNumberID == oCustomerAgeRange.BookedNumberId && x.IsReserved == true).ToList();
                            if (BTLPromotion != null && BTLPromotion.Count > 0)
                                ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId && x.BookedNumberId == oCustomerAgeRange.BookedNumberId).ToList();
                        }
                        else
                        {
                            BTLPromotion = db.PromoForLater.Where(x => x.RegID == regId && x.IsReserved == true).ToList();
                            ApplayedOffer = db.CustomersOffers.Where(x => x.RegId == regId).ToList();
                        }
                        if ((ApplayedOffer != null && ApplayedOffer.Count > 0) && BTLPromotion != null /*|| (BTLPromotion != null && BTLPromotion.Count > 0)*/)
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

                            //if (BTLPromotion != null && BTLPromotion.Count > 0)
                            //{
                            //    foreach (var BTLpromo in BTLPromotion)
                            //    {
                            //        PromotionRequest poPromo = new PromotionRequest();
                            //        var PromoDetails = BTLList.FirstOrDefault(x => x.ID == BTLpromo.PromoCodeID && x.ExpiryDate > DateTime.Now);
                            //        if (PromoDetails != null && !PoPromoList.Any(x => x.PromotionId == PromoDetails.PromoID && x.PluginCode == PromoDetails.PluginCode))
                            //        {
                            //            poPromo.PromotionId = PromoDetails.PromoID;
                            //            poPromo.PluginCode = PromoDetails.PluginCode;
                            //            PoPromoList.Add(poPromo);
                            //        }
                            //        if (PromoDetails.ExtraPromoCode != null)
                            //        {
                            //            foreach (var extra in PromoDetails.ExtraPromoCode)
                            //            {
                            //                PromotionRequest ExtrapoPromo = new PromotionRequest();
                            //                if (PromoDetails.ExtraPromoCode.Count() > 0 && !PoPromoList.Any(x => x.PromotionId == extra.PromoID && x.PluginCode == extra.PluginCode))
                            //                {
                            //                    ExtrapoPromo.PromotionId = extra.PromoID ?? 0;
                            //                    ExtrapoPromo.PluginCode = extra.PluginCode;
                            //                    PoPromoList.Add(ExtrapoPromo);
                            //                }
                            //            }
                            //        }
                            //    }
                            //}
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
                            var packPriceTable = new PackagesPricingTable()
                            {
                                Plans = item.ServiceIds,
                                Price = item.NetCost,
                                VATPercentage = item.VATPercentage,
                                DiscountedPriceVATExc = item.NetCost,
                                OriginalPriceVATExc = (item.TotalCost - item.DiscountAmount),
                                MonthlyNetCost = item.MonthlyNetCost,
                                simType = _simType,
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
        public List<PurchasablePlan> GetRecommendedPlans(string MSISDN, int regId, out ResponseCode responseCode)
        {
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            DateTime PlanRecommendationDate = DateTime.MinValue;
            SubscriptionRecommendedPlans subscriptionRecommendedPlans = null;
            ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {

                if (string.IsNullOrEmpty(MSISDN))
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);
                    if (string.IsNullOrEmpty(bookednumber?.BookedNumber))
                    {
                        responseCode = ResponseCode.Success;
                        return plans;
                    }
                    MSISDN = bookednumber.BookedNumber;
                }
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                using (POPlanServices client = new POPlanServices())
                {
                    subscriptionRecommendedPlans = client.GetSubscriptionRecommendedPlans(MSISDN, out resultCode);
                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        if (subscriptionRecommendedPlans != null && subscriptionRecommendedPlans.RecommendedPlansIDs != null)
                        {
                            PlanRecommendationDate = subscriptionRecommendedPlans.PlanRecommendationDate;
                            if (PlanRecommendationDate != DateTime.MinValue)
                            {
                                if (PlanRecommendationDate.AddDays(ShowRecommendedPlansInDays) > DateTime.Now)
                                {
                                    foreach (var service in client.GetServices(new ServiceRequest { ServiceIds = subscriptionRecommendedPlans.RecommendedPlansIDs }, out resultCode))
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
                                        purchasablePlan.Type = ((int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString());
                                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
                                        purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                                        purchasablePlan.VATPercentage = service.VATPercentage;
                                        purchasablePlan.PriceVATExc = service.CostVATExc;
                                        purchasablePlan.PriceDetails = service.PriceDetails == null ? null : service.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                        {
                                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                                        }
                                        plans.Add(purchasablePlan);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            responseCode = ResponseCode.Success;
            return plans;
        }

        private Service GetPlanById(int id)
        {
            List<Service> lservice;
            Service service = new Service();
            ResultCode resultCode = new ResultCode();
            using (POPlanServices client = new POPlanServices())
            {
                lservice = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { id } }, out resultCode);

                service = lservice.FirstOrDefault();

            }
            return service;
        }
        public CurrentPacksResponse GetCurrentPacks(string MSISDN, int regId, bool isIncludePromotion, out string responseCode)
        {
            NextRenewalDetails nextrenewaldetails = new NextRenewalDetails();
            CurrentPacksResponse CurrentPacksResponseobj = new CurrentPacksResponse();
            CurrentPacksResponseobj.Packs = new List<Pack>();
            CurrentPacksResponseobj.ContentServices = new List<SubscriptionPlanV2>();
            List<PlanPrice> packagePriceTables = new List<PlanPrice>();
            List<PredefinedPlan> FullPredefinedPlanService = new List<PredefinedPlan>();
            List<Service> GetServices = new List<Service>();
            CustomerSubscriptionInfo currents = null;
            ResultCode resultCode = new ResultCode();
            bool IfCanBoost = false;
            bool IsChangeBase = false;
            List<Core.ExternalProductAPIs.Country> CountriesWithOperators = new List<Core.ExternalProductAPIs.Country>();


            using (POPlanServices client = new POPlanServices())
            {
                if (!string.IsNullOrWhiteSpace(MSISDN))
                {
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    Parallel.Invoke(() =>

                    {
                        currents = client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                    },

                    () =>
                    {
                        IfCanBoost = client.CanBoost(MSISDN, out resultCode);
                    },
                    () =>
                    {
                        nextrenewaldetails = client.GetNextRenewalDetails(MSISDN, 0, out resultCode);
                    },
                      () =>
                      {
                          GetServices = client.GetServices(new ServiceRequest { ProductCode = client.GetProductCodeByMSISDN(regId, MSISDN), MSISDN = MSISDN, ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.NonRenewableBundle, eServiceChargingType.RenewableBundle, eServiceChargingType.Booster, eServiceChargingType.PAYG, eServiceChargingType.Promotion, eServiceChargingType.Other, eServiceChargingType.StandaloneRenewable, eServiceChargingType.RoamingPAYG, eServiceChargingType.InternationalPAYG, eServiceChargingType.ConsumptionBasedRenewable, eServiceChargingType.ConsumptionBasedOnetime, eServiceChargingType.DoublePlanPromotion, eServiceChargingType.DoublePlanCVMPromotion, eServiceChargingType.SharedData, eServiceChargingType.PausePlan, eServiceChargingType.Rollover } }, out resultCode);
                      },
                    () =>
                    {
                        packagePriceTables = client.GetAllPackagePriceListByCustomer(1, true, MSISDN, out resultCode);
                    () =>
                    {
                        packagePriceTables = client.GetAllPackagePriceListByCustomer(5, true, MSISDN, out resultCode);
                    },
                    () =>
                    {
                        FullPredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { ProductCode = 5, ChannelID = 4, Filters = null, PackageTypeID = 7, MSISDN = MSISDN }, out resultCode);
                    },
                    () =>
                    {

                        using (WSCEntities db = new WSCEntities())
                        {
                            var productcode = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId).ProductCode;

                            CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, int.Parse(productcode), out resultCode);
                        }
                    });

                    responseCode = resultCode.ErrorCode;
                }
                else
                {
                    responseCode = "-1";
                    return new CurrentPacksResponse();
                }
            }


            if (currents.CustomerServices != null && currents.CustomerServices.Count > 0)
            {
                CurrentPacksResponseobj.showBuyAndEarn = currents.ShowOptIn;
                var GroubServeses = currents.CustomerServices.Where(y => y.SubscriptionServiceId != 0 && y.ServiceType != eServiceType.AIRTIME).GroupBy(x => x.SubscriptionId).ToList();

                var ServiceWith0sub = currents.CustomerServices.Where(y => y.SubscriptionServiceId == 0).GroupBy(p => p.CurrentServiceID).ToList();
                if (ServiceWith0sub != null)
                {
                    GroubServeses.AddRange(ServiceWith0sub);
                }
                GroubServeses = GroubServeses.ToList();
                foreach (var group in GroubServeses)
                {
                    string promotionClass = string.Empty;
                    List<int> CurrentServiceIDs = new List<int>();
                    Pack packs = new Pack();
                    List<string> PackCountries = new List<string>();
                    List<string> PackZones = new List<string>();
                    POPlanServices client1 = new POPlanServices();
                    packs.Services = new List<DataContract.GetPlans.Services>();
                    List<PredefinedPlan> PredefinedPlanService = new List<PredefinedPlan>();
                    List<Service> AvailableService = new List<Service>();
                    if (group.Any(x => x.PackCode != null))
                    {
                        List<int> serviceid;
                        serviceid = group.Select(x => x.CurrentServiceID).ToList();
                        PredefinedPlanService = FullPredefinedPlanService.Where(plan => plan.ServiceList.Any(service => serviceid.Contains(service.Id))).ToList();
                    }
                    else
                    {
                        List<int> serviceid;
                        serviceid = group.Select(x => x.CurrentServiceID).ToList();
                        AvailableService = GetServices.Where(x => serviceid.Contains(x.Id)).ToList();
                    }
                    try
                    {
                        bool AddContentService = true;
                        foreach (var Service in group)
                        {

                            LP.WSC.Micro.DataContract.GetPlans.Services Services = new LP.WSC.Micro.DataContract.GetPlans.Services();
                            double Remaining = Service.RemainingBalance;
                            string RemainingUnit = string.Empty;
                            double orignalSize = Service.InitialBalance;
                            string orignalUnit = string.Empty;

                            if (Service.CurrentServiceID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || Service.CurrentServiceID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || Service.CurrentServiceID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET)
                            {
                                Remaining = ConvertMillisecondsToMinutes(Service.RemainingBalance);
                                RemainingUnit = "milliseconds";
                            }
                            if (Service.CurrentServiceID == (int)LP.WSC.Core.Utilites.PlanType.DATA || Service.CurrentServiceID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
                            {
                                Remaining = GetSizeType(Service.RemainingBalance).Size;
                                RemainingUnit = GetSizeType(Service.RemainingBalance).Type;
                                orignalSize = GetSizeType(Service.InitialBalance).Size;
                                orignalUnit = GetSizeType(Service.InitialBalance).Type;
                            }



                            Services.ID = Service.CurrentServiceID;
                            CurrentServiceIDs.Add(Service.CurrentServiceID);
                            Services.isBooster = Service.IsBooster;
                            if (Service.ServiceChargingType == eServiceChargingType.RenewableBundle || Service.ServiceChargingType == eServiceChargingType.PAYG)
                            {
                                IsChangeBase = true;

                            }
                            if (Service.ServiceChargingType == eServiceChargingType.Promotion)
                            {
                                IsChangeBase = false;


                            }
                            Services.IsChangeBase = IsChangeBase;
                            Services.Name = Service.ServiceNameEn;
                            Services.PausedRenewal = Service.PausedRenewal;
                            Services.Price = Service.ServiceCost;
                            Services.Type = Service.ServiceType.ToString().Replace('_', '-');
                            Services.Used = Service.UsedBalance;
                            Services.Validity = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat();
                            Services.ResetDate = Service.RenewalDate.ToWSCFormat();
                            Services.PriceVATExc = Service.ServiceCostVATExc;
                            Services.VATPercentage = Service.VATPercentage;
                            //Services.PromotionEndDate = Service.FreePlanSubscription != null ? Service.FreePlanSubscription.PromotionExpiryDate.ToWSCFormat() : string.Empty;
                            //Services.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = Service.ServiceCost } };
                            if (AvailableService == null || AvailableService.Count == 0)
                            {
                                Services.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = Service.ServiceCost } };
                            }
                            else
                            {
                                if (AvailableService.Count > 1)
                                    Services.PriceDetails = AvailableService.FirstOrDefault(x => x.ChargingType != eServiceChargingType.Promotion).PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                                else
                                    Services.PriceDetails = AvailableService.FirstOrDefault().PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            }
                            if (Service.PackCode != null /*&& PredefinedPlanService != null && PredefinedPlanService.Count > 0*/)
                            {

                                Services.ValidityInDays = Service.AccurateDurationInDays;


                            }
                            else
                            {

                                Services.ValidityInDays = AvailableService.Where(x => x.Id == Service.CurrentServiceID).Select(x => x.DurationInDays).FirstOrDefault();
                                if (Services.ValidityInDays == 0 && currents.CustomerServices.FirstOrDefault(x => x.SubscriptionId == Service.SubscriptionId) != null)
                                {
                                    // var currentValue = currents.CustomerServices.FirstOrDefault(x => x.SubscriptionId == Service.SubscriptionId);
                                    Services.ValidityInDays = Service.AccurateDurationInDays;

                                }
                            }

                            Services.Value = Service.InitialBalance;
                            Services.Unit = UnitMaping(Service.MeasurementUnit);
                            Services.SubscriptionID = Service.SubscriptionId;
                            Services.RemainingUnit = Service.MeasurementUnit.ToString();
                            Services.Remaining = Remaining;
                            Services.Ordinal = Service.Ordinal;
                            Services.NextRenewalDate = nextrenewaldetails.NextRenewalDate.ToWSCFormat();
                            Services.Countries = new List<string>();
                            if (Service.Zones != null && Service.Zones.Count > 0)
                            {
                                Services.IsGCC = Service.Zones.Any(x => GCCzones.Contains(x.Name));
                            }
                            if (Service.ZoneIds != null && Service.ZoneIds.Count > 0 || (AvailableService.Select(x => x.ZoneIds).FirstOrDefault() != null))
                            {
                                string ISO3 = null;
                                string Zone = null;
                                Services.Zones = new List<string>();
                                if (Service.ZoneIds != null && Service.ZoneIds.Count > 0)
                                {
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
                                        Services.Countries.Add(Countrie.CountryCodeISO3);
                                        PackCountries.Add(Countrie.CountryCodeISO3);
                                    }
                                    if (Services.Countries.Contains("OMN"))
                                    {
                                        Services.Countries.Remove("OMN"); // Remove "OMN" from its current position
                                        Services.Countries.Insert(0, "OMN"); // Insert "OMN" at the first position
                                    }
                                    if (PackCountries.Contains("OMN"))
                                    {
                                        PackCountries.Remove("OMN"); // Remove "OMN" from its current position
                                        PackCountries.Insert(0, "OMN"); // Insert "OMN" at the first position
                                    }
                                    foreach (var Zones in CountriesAndZonesDetails)
                                    {
                                        Services.Zones.Add(Zones.Zones.Select(x => x.Name).FirstOrDefault());
                                        PackZones.Add(Zones.Zones.Select(x => x.Name).FirstOrDefault());
                                    }


                                    //ISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Service.ZoneID ?? 0)).CountryCodeISO3;

                                    //Zone = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Service.ZoneID??0)).Zones.Select(x => x.Name).FirstOrDefault();
                                    //Services.Countries.Add(ISO3);
                                    //Services.Zones.Add(Zone);
                                    //PackCountries.Add(ISO3);
                                    //PackZones.Add(Zone);
                                }
                                else
                                {
                                    List<int> zoneIds = AvailableService.Select(x => x.ZoneIds).FirstOrDefault().ToList();
                                    foreach (int ZoneID in zoneIds)
                                    {
                                        List<Core.ExternalProductAPIs.Country> CountriesAndZonesDetails = CountriesWithOperators.Where(x => x.ZoneIds.Contains(ZoneID)).ToList();

                                        //ISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).CountryCodeISO3;
                                        //Zone = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(ZoneID)).Zones.Select(x=>x.Name).FirstOrDefault();

                                        foreach (var Countrie in CountriesAndZonesDetails)
                                        {
                                            Services.Countries.Add(Countrie.CountryCodeISO3);
                                            PackCountries.Add(Countrie.CountryCodeISO3);
                                        }

                                        foreach (var Zones in CountriesAndZonesDetails)
                                        {
                                            Services.Zones.Add(Zones.Zones.Select(x => x.Name).FirstOrDefault());
                                            PackZones.Add(Zones.Zones.Select(x => x.Name).FirstOrDefault());
                                        }



                                    }
                                }



                            }
                            SubscriptionPlanV2 SubscriptionContentService = new SubscriptionPlanV2();
                            SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                            SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                            if (Service.ServiceCategory.ToString() == ServiceContentCategory)
                            {
                                AddContentService = false;
                                SubscribedPlan subscribedPlan = new SubscribedPlan();
                                subscribedPlan.Price = (float)Service.ServiceCost;
                                subscribedPlan.Name = Service.ServiceNameEn;
                                subscribedPlan.ChargingType = Service.ServiceChargingType.ToString();
                                subscribedPlan.CountryCode = Service.CountryCode;
                                subscribedPlan.ID = Service.CurrentServiceID;
                                subscribedPlan.isBooster = false;
                                subscribedPlan.ExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat(); ;
                                subscribedPlan.PromotionExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat(); ;
                                subscribedPlan.PausedRenewal = Service.PausedRenewal;
                                subscribedPlan.PriceVATExc = Service.ServiceCostVATExc;
                                subscribedPlan.ZoneID = 0;
                                subscribedPlan.Remaining = Service.RemainingBalance;
                                subscribedPlan.ResetDate = Service.RenewalDate == null ? null : Service.RenewalDate.ToWSCFormat();
                                subscribedPlan.SubscriptionID = Service.SubscriptionId;
                                subscribedPlan.Type = Service.ServiceType.ToString();
                                subscribedPlan.Unit = UnitMaping(Service.MeasurementUnit);
                                subscribedPlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                subscribedPlan.VATPercentage = Services.VATPercentage;
                                subscribedPlan.IsChangeBase = IsChangeBase;
                                subscribedPlan.ServiceStatus = Service.ServiceStatus.ToString();
                                subscribedPlan.Commitment = 1;
                                subscribedPlan.IsNeedTopUp = Service.IsNeedTopup;
                                var ChargingTypeList = SRE_ChargingType.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                                foreach (var item in ChargingTypeList)
                                {
                                    if (Service.ServiceChargingType.ToString().ToLower() == item[0].ToLower())
                                    {
                                        subscribedPlan.SubscriptionType = item[1].ToString();
                                    }
                                }
                                SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
                                SubscriptionContentService.ServiceType = Service.ServiceType.ToString();
                                //Service.PausedRenewal == true >> havent next renew
                                CurrentPacksResponseobj.ContentServices.Add(SubscriptionContentService);

                                if ((Service.ServiceStatus == eSubscriptionStatus.Active || Service.ServiceStatus == eSubscriptionStatus.Failed))
                                {
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                    ObjPurchasablePlan.SubscriptionID = Service.Id;
                                    if (!Service.PausedRenewal)
                                    {
                                        ObjPurchasablePlan.ID = Service.FutureServiceID;

                                        //POPlanServices POclient = new POPlanServices();
                                        //List<Core.POPlanServices.Service> POAvailableService = new List<Core.POPlanServices.Service>();
                                        //POAvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                        //string _serviceType = Service.ServiceType.ToString().Replace("-", "_");
                                        //eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);



                            }
                            SubscriptionPlanV2 SubscriptionContentService = new SubscriptionPlanV2();
                            SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                            SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                            if (Service.ServiceCategory.ToString() == ServiceContentCategory)
                            {
                                AddContentService = false;
                                SubscribedPlan subscribedPlan = new SubscribedPlan();
                                subscribedPlan.Price = (float)Service.ServiceCost;
                                subscribedPlan.Name = Service.ServiceNameEn;
                                subscribedPlan.ChargingType = Service.ServiceChargingType.ToString();
                                subscribedPlan.CountryCode = Service.CountryCode;
                                subscribedPlan.ID = Service.CurrentServiceID;
                                subscribedPlan.isBooster = false;
                                subscribedPlan.ExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat(); ;
                                subscribedPlan.PromotionExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat(); ;
                                subscribedPlan.PausedRenewal = Service.PausedRenewal;
                                subscribedPlan.PriceVATExc = Service.ServiceCostVATExc;
                                subscribedPlan.ZoneID = 0;
                                subscribedPlan.Remaining = Service.RemainingBalance;
                                subscribedPlan.ResetDate = Service.RenewalDate == null ? null : Service.RenewalDate.ToWSCFormat();
                                subscribedPlan.SubscriptionID = Service.SubscriptionId;
                                subscribedPlan.Type = Service.ServiceType.ToString().Replace('_', '-');
                                subscribedPlan.Unit = UnitMaping(Service.MeasurementUnit);
                                subscribedPlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                subscribedPlan.VATPercentage = Services.VATPercentage;
                                subscribedPlan.IsChangeBase = IsChangeBase;
                                subscribedPlan.ServiceStatus = Service.ServiceStatus.ToString();
                                subscribedPlan.Commitment = 1;
                                subscribedPlan.IsNeedTopUp = Service.IsNeedTopup;
                                var ChargingTypeList = SRE_ChargingType.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                                foreach (var item in ChargingTypeList)
                                {
                                    if (Service.ServiceChargingType.ToString().ToLower() == item[0].ToLower())
                                    {
                                        subscribedPlan.SubscriptionType = item[1].ToString();
                                    }
                                }
                                SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
                                SubscriptionContentService.ServiceType = Service.ServiceType.ToString().Replace('_', '-');
                                //Service.PausedRenewal == true >> havent next renew
                                CurrentPacksResponseobj.ContentServices.Add(SubscriptionContentService);

                                if ((Service.ServiceStatus == eSubscriptionStatus.Active || Service.ServiceStatus == eSubscriptionStatus.Failed))
                                {
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                    ObjPurchasablePlan.SubscriptionID = Service.Id;
                                    if (!Service.PausedRenewal)
                                    {
                                        ObjPurchasablePlan.ID = Service.FutureServiceID;
                                        ObjPurchasablePlan.Name = Service.ServiceNameEn;
                                        ObjPurchasablePlan.Price = (float)Service.ServiceCost;
                                        ObjPurchasablePlan.Type = Service.ServiceType.ToString().Replace('_', '-');
                                        ObjPurchasablePlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                        ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(Service.MeasurementUnit) : orignalUnit;
                                        ObjPurchasablePlan.IsChangeBase = false;
                                        ObjPurchasablePlan.VATPercentage = Service.VATPercentage;
                                        ObjPurchasablePlan.PriceVATExc = Service.ServiceCostVATExc; ;
                                        ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ServiceChargingType);
                                        ObjPurchasablePlan.ZoneID = Service.ZoneID ?? 0;
                                        SubscriptionContentService.NextRenew.Add(ObjPurchasablePlan);
                                        //Service AvailableServiceByServiceID = POAvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);

                                    }
                                }

                            }

                            Services.CountryCode = Service.CountryCode;
                            if (Services.Zones != null && Services.Zones.Count > 0)
                                Services.Zones = Services.Zones.Distinct().ToList();
                            else Services.Zones = new List<string>();
                            Services.ExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat();
                            Services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ServiceChargingType);
                            Services.TimeSegment = Service.TimeSegment.ToString();
                                    }
                                    SubscriptionPlanV2 SubscriptionContentService = new SubscriptionPlanV2();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    if (Service.ServiceCategory.ToString() == ServiceContentCategory)
                                    {
                                        AddContentService = false;
                                        SubscribedPlan subscribedPlan = new SubscribedPlan();
                                        subscribedPlan.Price = (float)Service.ServiceCost;
                                        subscribedPlan.Name = Service.ServiceNameEn;
                                        subscribedPlan.ChargingType = Service.ServiceChargingType.ToString();
                                        subscribedPlan.CountryCode = Service.CountryCode;
                                        subscribedPlan.ID = Service.CurrentServiceID;
                                        subscribedPlan.isBooster = false;
                                        subscribedPlan.ExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat(); ;
                                        subscribedPlan.PromotionExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat(); ;
                                        subscribedPlan.PausedRenewal = Service.PausedRenewal;
                                        subscribedPlan.PriceVATExc = Service.ServiceCostVATExc;
                                        subscribedPlan.ZoneID = 0;
                                        subscribedPlan.Remaining = Service.RemainingBalance;
                                        subscribedPlan.ResetDate = Service.RenewalDate == null ? null : Service.RenewalDate.ToWSCFormat();
                                        subscribedPlan.SubscriptionID = Service.SubscriptionId;
                                        subscribedPlan.Type = Service.ServiceType.ToString();
                                        subscribedPlan.Unit = UnitMaping(Service.MeasurementUnit);
                                        subscribedPlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                        subscribedPlan.VATPercentage = Services.VATPercentage;
                                        subscribedPlan.IsChangeBase = IsChangeBase;
                                        subscribedPlan.ServiceStatus = Service.ServiceStatus.ToString();
                                        subscribedPlan.Commitment = 1;
                                        subscribedPlan.IsNeedTopUp = Service.IsNeedTopup;
                                        var ChargingTypeList = SRE_ChargingType.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                                        foreach (var item in ChargingTypeList)
                                        {
                                            if (Service.ServiceChargingType.ToString().ToLower() == item[0].ToLower())
                                            {
                                                subscribedPlan.SubscriptionType = item[1].ToString();
                                            }
                                        }
                                        SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
                                        SubscriptionContentService.ServiceType = Service.ServiceType.ToString();
                                        //Service.PausedRenewal == true >> havent next renew
                                        CurrentPacksResponseobj.ContentServices.Add(SubscriptionContentService);

                                        if ((Service.ServiceStatus == eSubscriptionStatus.Active || Service.ServiceStatus == eSubscriptionStatus.Failed))
                                        {
                                            SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                            ObjPurchasablePlan.SubscriptionID = Service.Id;
                                            if (!Service.PausedRenewal)
                                            {
                                                ObjPurchasablePlan.ID = Service.FutureServiceID;

                                                //POPlanServices POclient = new POPlanServices();
                                                //List<Core.POPlanServices.Service> POAvailableService = new List<Core.POPlanServices.Service>();
                                                //POAvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                                //string _serviceType = Service.ServiceType.ToString().Replace("-", "_");
                                                //eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);


                                                //Service AvailableServiceByServiceID = POAvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);

                                                ObjPurchasablePlan.Name = Service.ServiceNameEn;
                                                ObjPurchasablePlan.Price = (float)Service.ServiceCost;
                                                ObjPurchasablePlan.Type = Service.ServiceType.ToString();
                                                ObjPurchasablePlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                                ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(Service.MeasurementUnit) : orignalUnit;
                                                ObjPurchasablePlan.IsChangeBase = false;
                                                ObjPurchasablePlan.VATPercentage = Service.VATPercentage;
                                                ObjPurchasablePlan.PriceVATExc = Service.ServiceCostVATExc; ;
                                                ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ServiceChargingType);
                                                ObjPurchasablePlan.ZoneID = Service.ZoneID ?? 0;
                                                SubscriptionContentService.NextRenew.Add(ObjPurchasablePlan);

                                            }
                                        }

                                    }

                                    Services.CountryCode = Service.CountryCode;
                                    if (Services.Zones != null && Services.Zones.Count > 0)
                                        Services.Zones = Services.Zones.Distinct().ToList();
                                    else Services.Zones = new List<string>();
                                    Services.ExpiryDate = Service.ExpiresOn == new DateTime() ? null : Service.ExpiresOn.ToWSCFormat();
                                    Services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ServiceChargingType);
                                    Services.TimeSegment = Service.TimeSegment.ToString();

                            var lstPredefinedPlanService = FullPredefinedPlanService.Where(x => x.ServiceList.Any(e => e.Id == Services.ID) && x.PlanPrice.Promotions.Any(e => e.FreePlan?.PromotionClass == RepurchaseBonusPromotionClass || e.FreePlan?.PromotionClass == PromotionContentPromotionClass)).ToList();
                            ////var lstServiceList = FullPredefinedPlanService.SelectMany(x => x.ServiceList.Where(x => x.Id == Service.Id));
                            ////lstServiceList = lstServiceList.Where(x => x.Id == Service.Id);
                            var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                            RepurchaseBonus oRepurchaseBonus = new RepurchaseBonus();
                            oRepurchaseBonus.Details = new List<RepurchaseBonusDetails>();

                            bool isMixPlan = false;
                                    var lstPredefinedPlanService = FullPredefinedPlanService.Where(x => x.ServiceList.Any(e => e.Id == Services.ID) && x.PlanPrice.Promotions.Any(e => e.FreePlan.PromotionClass == RepurchaseBonusPromotionClass || e.FreePlan.PromotionClass == PromotionContentPromotionClass));
                                    ////var lstServiceList = FullPredefinedPlanService.SelectMany(x => x.ServiceList.Where(x => x.Id == Service.Id));
                                    ////lstServiceList = lstServiceList.Where(x => x.Id == Service.Id);
                                    var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                                    RepurchaseBonus oRepurchaseBonus = new RepurchaseBonus();
                                    oRepurchaseBonus.Details = new List<RepurchaseBonusDetails>();
                                    SubscriptionPlanV2 SubscriptionContentService = new SubscriptionPlanV2();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    SubscriptionContentService.CurrentPlans = new List<SubscribedPlan>();
                                    SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                    bool isMixPlan = false;


                            if (lstPredefinedPlanService != null && lstPredefinedPlanService.Count() > 0)
                            {
                                foreach (PredefinedPlan plan in lstPredefinedPlanService)
                                {
                                    foreach (PromotionBenefit oService in plan.PlanPrice.Promotions)
                                    {
                                        if (oService.FreePlan.PromotionClass == RepurchaseBonusPromotionClass)
                                        {
                                            RepurchaseBonusDetails oRepurchaseBonusDetails = new RepurchaseBonusDetails();
                                            int RepurchaseBounsinDay = Convert.ToInt32(oService.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "ActivePlanSinceDays")?.Value);
                                            oRepurchaseBonusDetails.Type = oService.FreePlan.Type.Replace('_', '-');
                                            oRepurchaseBonusDetails.ValidityInDays = RepurchaseBounsinDay;
                                            oRepurchaseBonusDetails.ChargingType = RepurchaseBonusChargingType;
                                            oRepurchaseBonusDetails.ID = oService.FreePlan.ID;
                                            oRepurchaseBonusDetails.TimeSegment = Service.TimeSegment.ToString();
                                            oRepurchaseBonusDetails.Value = oRepurchaseBonusDetails.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(oService.FreePlan.Value) / 100 : oService.FreePlan.Value;
                                            oRepurchaseBonusDetails.Unit = oService.FreePlan.Unit;
                                            oRepurchaseBonus.Details.Add(oRepurchaseBonusDetails);
                                            isMixPlan = true;
                                            oRepurchaseBonus.PromotionEndDate = Service.CreationDate.AddDays(RepurchaseBounsinDay).ToWSCFormat();
                                        }
                                        else if (Services.ChargingType != eServiceChargingType.Promotion.ToString() && oService.FreePlan.PromotionClass == PromotionContentPromotionClass && AddContentService)
                                        {
                                            isMixPlan = true;
                                            AddContentService = false;
                                            AddContentPromotion(CurrentPacksResponseobj, IsChangeBase, Service, SubscriptionContentService, oService);
                                        }
                                    }
                                }
                            }
                            Services.RepurchaseBonus = oRepurchaseBonus;
                                    foreach (PredefinedPlan plan in lstPredefinedPlanService)
                                    {
                                        foreach (PromotionBenefit oService in plan.PlanPrice.Promotions)
                                        {
                                            if (oService.FreePlan.PromotionClass == RepurchaseBonusPromotionClass)
                                            {
                                                RepurchaseBonusDetails oRepurchaseBonusDetails = new RepurchaseBonusDetails();
                                                int RepurchaseBounsinDay = Convert.ToInt32(oService.ExtraPromotionDetails.FirstOrDefault(x => x.Type == "ActivePlanSinceDays")?.Value);
                                                oRepurchaseBonusDetails.Type = oService.FreePlan.Type.Replace('_', '-');
                                                oRepurchaseBonusDetails.ValidityInDays = RepurchaseBounsinDay;
                                                oRepurchaseBonusDetails.ChargingType = RepurchaseBonusChargingType;
                                                oRepurchaseBonusDetails.ID = oService.FreePlan.ID;
                                                oRepurchaseBonusDetails.TimeSegment = Service.TimeSegment.ToString();
                                                oRepurchaseBonusDetails.Value = oRepurchaseBonusDetails.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(oService.FreePlan.Value) / 100 : oService.FreePlan.Value;
                                                oRepurchaseBonusDetails.Unit = oService.FreePlan.Unit;
                                                oRepurchaseBonus.Details.Add(oRepurchaseBonusDetails);
                                                isMixPlan = true;
                                                oRepurchaseBonus.PromotionEndDate = Service.CreationDate.AddDays(RepurchaseBounsinDay).ToWSCFormat();
                                            }
                                            else if (Services.ChargingType != eServiceChargingType.Promotion.ToString() && oService.FreePlan.PromotionClass == PromotionContentPromotionClass && AddContentService)
                                            {
                                                isMixPlan = true;
                                                AddContentService = false;
                                                AddContentPromotion(CurrentPacksResponseobj, IsChangeBase, Service, SubscriptionContentService, oService);
                                            }
                                        }
                                    }
                                    Services.RepurchaseBonus = oRepurchaseBonus;


                                    if (!isMixPlan)
                                    {
                                        PlanPrice freePlan = packagePriceTables.FirstOrDefault(x => x.Promotions != null && x.ServiceIds.Contains(Services.ID));
                                        if (freePlan != null)
                                        {
                                            List<PlanDTO> freePlanService = freePlan.Promotions.Select(x => x.FreePlan).ToList();

                                    if (freePlanService != null)
                                    {
                                        foreach (var _freePlanService in freePlanService)
                                        {
                                            if (_freePlanService != null)
                                            {

                                                if (_freePlanService.PromotionClass == RepurchaseBonusPromotionClass)
                                                {
                                                    RepurchaseBonusDetails oRepurchaseBonusDetails = new RepurchaseBonusDetails();
                                                    int RepurchaseBounsinDay = Convert.ToInt32(freePlan.Promotions.FirstOrDefault(x => x.FreeServiceId == _freePlanService.ID).ExtraPromotionDetails.FirstOrDefault(x => x.Type == "ActivePlanSinceDays")?.Value);
                                                    oRepurchaseBonusDetails.Type = _freePlanService.Type.Replace('_', '-');
                                                    oRepurchaseBonusDetails.ValidityInDays = RepurchaseBounsinDay;
                                                    oRepurchaseBonusDetails.ChargingType = RepurchaseBonusChargingType;
                                                    oRepurchaseBonusDetails.ID = _freePlanService.ID;
                                                    oRepurchaseBonusDetails.TimeSegment = Service.TimeSegment.ToString();
                                                    oRepurchaseBonusDetails.Value = oRepurchaseBonusDetails.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(_freePlanService.Value) / 100 : _freePlanService.Value;
                                                    oRepurchaseBonusDetails.Unit = _freePlanService.Unit;
                                                    oRepurchaseBonus.Details.Add(oRepurchaseBonusDetails);
                                                    oRepurchaseBonus.PromotionEndDate = Service.CreationDate.AddDays(RepurchaseBounsinDay).ToWSCFormat();
                                                }
                                                else if (_freePlanService.PromotionClass == PromotionContentPromotionClass && AddContentService)
                                                {
                                                    var freePlans = freePlan.Promotions.FirstOrDefault(x => x.FreePlan.PromotionClass == PromotionContentPromotionClass);
                                                    if (freePlans != null && Services.ChargingType != eServiceChargingType.Promotion.ToString())
                                                    {
                                                        AddContentService = false;
                                                        AddContentPromotion(CurrentPacksResponseobj, IsChangeBase, Service, SubscriptionContentService, freePlans);
                                                    }
                                                }

                                            }
                                        }
                                        Services.RepurchaseBonus = oRepurchaseBonus;
                                    }
                                }
                            }
                            if (Service.FreePlan != null)
                            {
                                Services.WalletTopupTriggerValue = Service.FreePlan.WalletTopupTriggerValue ?? null;
                                Services.WalletTopupTriggerValueV2 = Service.FreePlan.WalletTopupTriggerValueV2 ?? null;
                                Services.PromotionClass = Service.FreePlan.PromotionClass;
                                foreach (var item in mappingList)
                                {
                                    if (Service.FreePlan.PromotionClass == item[0])
                                    {
                                        promotionClass = item[0];
                                        Services.ChargingType = item[1];
                                    }
                                }
                            }
                            if (Service.ServiceType.ToString() == "DATA_SOCIAL" && Service.SocialChannels != null)
                            {
                                Services.SocialChannels = new List<SocialChannels>();
                                foreach (var Channel in Service.SocialChannels)
                                {
                                    SocialChannels SChannel = new SocialChannels()
                                    {
                                        Code = Channel.Code,
                                        IsLimited = Channel.IsLimited
                                    };
                                    Services.SocialChannels.Add(SChannel);
                                }
                                            if (freePlanService != null)
                                            {
                                                foreach (var _freePlanService in freePlanService)
                                                {
                                                    if (_freePlanService != null)
                                                    {

                                                        if (_freePlanService.PromotionClass == RepurchaseBonusPromotionClass)
                                                        {
                                                            RepurchaseBonusDetails oRepurchaseBonusDetails = new RepurchaseBonusDetails();
                                                            int RepurchaseBounsinDay = Convert.ToInt32(freePlan.Promotions.FirstOrDefault(x => x.FreeServiceId == _freePlanService.ID).ExtraPromotionDetails.FirstOrDefault(x => x.Type == "ActivePlanSinceDays")?.Value);
                                                            oRepurchaseBonusDetails.Type = _freePlanService.Type.Replace('_', '-');
                                                            oRepurchaseBonusDetails.ValidityInDays = RepurchaseBounsinDay;
                                                            oRepurchaseBonusDetails.ChargingType = RepurchaseBonusChargingType;
                                                            oRepurchaseBonusDetails.ID = _freePlanService.ID;
                                                            oRepurchaseBonusDetails.TimeSegment = Service.TimeSegment.ToString();
                                                            oRepurchaseBonusDetails.Value = oRepurchaseBonusDetails.Type.ToUpper() == "AIRTIME" ? Convert.ToDecimal(_freePlanService.Value) / 100 : _freePlanService.Value;
                                                            oRepurchaseBonusDetails.Unit = _freePlanService.Unit;
                                                            oRepurchaseBonus.Details.Add(oRepurchaseBonusDetails);
                                                            oRepurchaseBonus.PromotionEndDate = Service.CreationDate.AddDays(RepurchaseBounsinDay).ToWSCFormat();
                                                        }
                                                        else if (_freePlanService.PromotionClass == PromotionContentPromotionClass && AddContentService)
                                                        {
                                                            var freePlans = freePlan.Promotions.FirstOrDefault(x => x.FreePlan.PromotionClass == PromotionContentPromotionClass);
                                                            if (freePlans != null && Services.ChargingType != eServiceChargingType.Promotion.ToString())
                                                            {
                                                                AddContentService = false;
                                                                AddContentPromotion(CurrentPacksResponseobj, IsChangeBase, Service, SubscriptionContentService, freePlans);
                                                            }
                                                        }

                                                    }
                                                }
                                                Services.RepurchaseBonus = oRepurchaseBonus;
                                            }
                                        }
                                    }
                                    if (Service.FreePlan != null)
                                    {
                                        Services.WalletTopupTriggerValue = Service.FreePlan.WalletTopupTriggerValue ?? null;
                                        Services.WalletTopupTriggerValueV2 = Service.FreePlan.WalletTopupTriggerValueV2 ?? null;
                                        Services.PromotionClass = Service.FreePlan.PromotionClass;
                                        foreach (var item in mappingList)
                                        {
                                            if (Service.FreePlan.PromotionClass == item[0])
                                            {
                                                promotionClass = item[0];
                                                Services.ChargingType = item[1];
                                            }
                                        }
                                    }
                                    if (Service.ServiceType.ToString() == "DATA_SOCIAL" && Service.SocialChannels != null)
                                    {
                                        Services.SocialChannels = new List<SocialChannels>();
                                        foreach (var Channel in Service.SocialChannels)
                                        {
                                            SocialChannels SChannel = new SocialChannels()
                                            {
                                                Code = Channel.Code,
                                                IsLimited = Channel.IsLimited
                                            };
                                            Services.SocialChannels.Add(SChannel);
                                        }

                                    }
                                    ////////////////////////////
                                    if (Service.VoucherType != null)
                                    {

                                        Services.IsVocherPlan = true;

                                    }


                            if (Service.QuotaInfo != null)
                            {
                                Services.QuotaInfo = new DataContract.GetPlans.QuotaInfo()
                                {
                                    Frequency = Service.QuotaInfo.Frequency,
                                    Limit = Service.QuotaInfo.Limit,
                                };
                            }
                                    if (Service.QuotaInfo != null)
                                    {
                                        Services.QuotaInfo = new DataContract.GetPlans.QuotaInfo()
                                        {
                                            Frequency = Service.QuotaInfo.Frequency,
                                            Limit = Service.QuotaInfo.Limit,
                                        };
                                    }



                            packs.Services.Add(Services);
                                    if (Service.ServiceCategory.ToString() == "Content")
                                    {
                                        SubscribedPlan subscribedPlan = new SubscribedPlan();
                                        subscribedPlan.Price = (float)Service.ServiceCost;
                                        subscribedPlan.Name = Service.ServiceNameEn;
                                        subscribedPlan.ChargingType = Service.ServiceChargingType.ToString();
                                        subscribedPlan.CountryCode = Service.CountryCode;
                                        subscribedPlan.ID = Service.Id;
                                        subscribedPlan.isBooster = false;
                                        subscribedPlan.ExpiryDate = Service.ExpiresOn.ToWSCFormat();
                                        subscribedPlan.PausedRenewal = false;
                                        subscribedPlan.PriceVATExc = Service.ServiceCostVATExc;
                                        subscribedPlan.ZoneID = 0;
                                        subscribedPlan.Remaining = Service.RemainingBalance;
                                        subscribedPlan.ResetDate = Service.RenewalDate.ToWSCFormat(); ;
                                        subscribedPlan.SubscriptionID = Service.SubscriptionId;
                                        subscribedPlan.Type = Service.ServiceType.ToString();
                                        subscribedPlan.Unit = UnitMaping(Service.MeasurementUnit);
                                        subscribedPlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                        subscribedPlan.VATPercentage = Services.VATPercentage;
                                        subscribedPlan.IsChangeBase = IsChangeBase;
                                        subscribedPlan.ServiceStatus = Service.ServiceStatus.ToString();
                                        subscribedPlan.Commitment = 1;
                                        SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
                                        SubscriptionContentService.ServiceType = Service.ServiceType.ToString();
                                        //Service.PausedRenewal == true >> havent next renew
                                        CurrentPacksResponseobj.ContentServices.Add(SubscriptionContentService);

                                        if ((Service.ServiceStatus == eSubscriptionStatus.Active || Service.ServiceStatus == eSubscriptionStatus.Failed))
                                        {
                                            SubscriptionContentService.NextRenew = new List<PurchasablePlan>();
                                            PurchasablePlan ObjPurchasablePlan = new PurchasablePlan();
                                            ObjPurchasablePlan.SubscriptionID = Service.Id;
                                            if (!Service.PausedRenewal)
                                            {
                                                ObjPurchasablePlan.ID = Service.FutureServiceID;

                                                //POPlanServices POclient = new POPlanServices();
                                                //List<Core.POPlanServices.Service> POAvailableService = new List<Core.POPlanServices.Service>();
                                                //POAvailableService = client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.StandaloneRenewable } }, out resultCode);
                                                //string _serviceType = Service.ServiceType.ToString().Replace("-", "_");
                                                //eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);


                                                //Service AvailableServiceByServiceID = POAvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);

                                                ObjPurchasablePlan.Name = Service.ServiceNameEn;
                                                ObjPurchasablePlan.Price = (float)Service.ServiceCost;
                                                ObjPurchasablePlan.Type = Service.ServiceType.ToString();
                                                ObjPurchasablePlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                                ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(Service.MeasurementUnit) : orignalUnit;
                                                ObjPurchasablePlan.IsChangeBase = false;
                                                ObjPurchasablePlan.VATPercentage = Service.VATPercentage;
                                                ObjPurchasablePlan.PriceVATExc = Service.ServiceCostVATExc; ;
                                                ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ServiceChargingType);
                                                ObjPurchasablePlan.ZoneID = Service.ZoneID ?? 0;

                                                //ObjPurchasablePlan.Name = !string.IsNullOrEmpty(Service.FreePlan?.PromotionClass) ? AvailableServiceByServiceID.Name;
                                                //ObjPurchasablePlan.Price = (float)AvailableServiceByServiceID.Cost;
                                                //ObjPurchasablePlan.Type = AvailableServiceByServiceID.ServiceType.ToString();
                                                //ObjPurchasablePlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                                //ObjPurchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? AvailableServiceByServiceID.InitialValue : orignalSize;
                                                //ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(Service.MeasurementUnit) : orignalUnit;
                                                //ObjPurchasablePlan.IsChangeBase = false;
                                                //ObjPurchasablePlan.VATPercentage = AvailableServiceByServiceID.VATPercentage;
                                                //ObjPurchasablePlan.PriceVATExc = AvailableServiceByServiceID.CostVATExc; ;
                                                //ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), AvailableServiceByServiceID.ChargingType);
                                                //ObjPurchasablePlan.ZoneID = AvailableServiceByServiceID.ZoneId ?? 0;
                                                SubscriptionContentService.NextRenew.Add(ObjPurchasablePlan);

                                            }
                                        }
                                    }


                                    //ObjPurchasablePlan.Name = !string.IsNullOrEmpty(Service.FreePlan?.PromotionClass) ? AvailableServiceByServiceID.Name;
                                    //ObjPurchasablePlan.Price = (float)AvailableServiceByServiceID.Cost;
                                    //ObjPurchasablePlan.Type = AvailableServiceByServiceID.ServiceType.ToString();
                                    //ObjPurchasablePlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
                                    //ObjPurchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? AvailableServiceByServiceID.InitialValue : orignalSize;
                                    //ObjPurchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(Service.MeasurementUnit) : orignalUnit;
                                    //ObjPurchasablePlan.IsChangeBase = false;
                                    //ObjPurchasablePlan.VATPercentage = AvailableServiceByServiceID.VATPercentage;
                                    //ObjPurchasablePlan.PriceVATExc = AvailableServiceByServiceID.CostVATExc; ;
                                    //ObjPurchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), AvailableServiceByServiceID.ChargingType);
                                    //ObjPurchasablePlan.ZoneID = AvailableServiceByServiceID.ZoneId ?? 0;
                                    SubscriptionContentService.NextRenew.Add(ObjPurchasablePlan);

                                }
                            }
                        }

                        packs.Services.Add(Services);



                    }
                        if (group.Any(x => x.ServiceType != group.Select(p => p.ServiceType).FirstOrDefault()))
                        packs.PackageType = "Mix";
                    else
                        packs.PackageType = group.Select(p => p.ServiceType).FirstOrDefault().ToString().Replace("_", "-");


                }
                    catch
                    {
                    List<int> serviceid;
                    serviceid = group.Select(x => x.CurrentServiceID).ToList();
                }




                packs.PausedRenewal = group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.PausedRenewal).FirstOrDefault();
                decimal prices = 0;
                foreach (var price in group)
                {
                    prices += price.ServiceCost;

                }

                    packs.packagestatus = group.OrderBy(p => p.ServiceChargingType).Select(x => x.ServiceStatus).FirstOrDefault().ToString();
                    //packs.ValidityInDays = ((group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.ExpiresOn).FirstOrDefault()).Day - (group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.CreationDate).FirstOrDefault().Day));
                    if (group.Select(x => x.PackCode).FirstOrDefault() != null)
                    {
                        //    if (PredefinedPlanService.Any(x => x.PredefinedPlanNameEn == group.Select(t => t.PackCode).FirstOrDefault()))
                        //{
                        packs.ValidityInDays = group.Select(t => t.AccurateDurationInDays).FirstOrDefault();
                        //}
                        packs.Price = prices;//PredefinedPlanService.Select(x => x.PlanPrice).FirstOrDefault().NetCost;
                        packs.packCode = "Pack" + "_" + group.Select(t => t.PackCode).FirstOrDefault(); //PredefinedPlanService.Where(o => o.PredefinedPlanNameEn == group.Select(t => t.PackCode).FirstOrDefault()).FirstOrDefault().PredefinedPlanNameEn;
                    }
                    else
                    {
                        packs.ValidityInDays = group.Select(x => x.AccurateDurationInDays).FirstOrDefault();
                        packs.Price = prices;//AvailableService.Select(x => x.Cost).FirstOrDefault(); 
                        if (AvailableService.Where(x => x.ChargingType != eServiceChargingType.Promotion).Select(x => x.Id).FirstOrDefault() != 0)
                            packs.packCode = "Single" + "_" + AvailableService.Where(x => x.ChargingType != eServiceChargingType.Promotion).Select(x => x.Id).FirstOrDefault();
                        else packs.packCode = "Single" + "_" + CurrentServiceIDs.Distinct().FirstOrDefault();
                packs.packagestatus = group.OrderBy(p => p.ServiceChargingType).Select(x => x.ServiceStatus).FirstOrDefault().ToString();
                //packs.ValidityInDays = ((group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.ExpiresOn).FirstOrDefault()).Day - (group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.CreationDate).FirstOrDefault().Day));
                if (group.Where(x => !string.IsNullOrEmpty(x.PackCode)).Select(t => t.PackCode).FirstOrDefault() != null)
                {
                    //    if (PredefinedPlanService.Any(x => x.PredefinedPlanNameEn == group.Select(t => t.PackCode).FirstOrDefault()))
                    //{
                    packs.ValidityInDays = group.Select(t => t.AccurateDurationInDays).FirstOrDefault();
                    //}
                    packs.Price = prices;//PredefinedPlanService.Select(x => x.PlanPrice).FirstOrDefault().NetCost;
                    packs.packCode = "Pack" + "_" + group.Where(x => !string.IsNullOrEmpty(x.PackCode)).Select(t => t.PackCode).FirstOrDefault(); //PredefinedPlanService.Where(o => o.PredefinedPlanNameEn == group.Select(t => t.PackCode).FirstOrDefault()).FirstOrDefault().PredefinedPlanNameEn;
                }
                else
                {
                    packs.ValidityInDays = group.Select(x => x.AccurateDurationInDays).FirstOrDefault();
                    packs.Price = prices;//AvailableService.Select(x => x.Cost).FirstOrDefault(); 
                    if (AvailableService.Where(x => x.ChargingType != eServiceChargingType.Promotion).Select(x => x.Id).FirstOrDefault() != 0)
                        packs.packCode = "Single" + "_" + AvailableService.Where(x => x.ChargingType != eServiceChargingType.Promotion).Select(x => x.Id).FirstOrDefault();
                    else packs.packCode = "Single" + "_" + CurrentServiceIDs.Distinct().FirstOrDefault();

                    }
                    if (AvailableService == null || AvailableService.Count == 0)
                    {
                        packs.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = packs.Price } };
                    }
                }
                if (AvailableService == null || AvailableService.Count == 0)
                    var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                {
                    ResultCode AvailableServiceResultCode;
                    packs.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = packs.Price } };
                }
                    else
                    {
                        packs.PriceDetails = AvailableService.FirstOrDefault(y => y.ChargingType != eServiceChargingType.Promotion)?.PriceDetails?.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                    }
                    packs.Validity = group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.ExpiresOn).FirstOrDefault() == new DateTime() ? null : group.Select(x => x.ExpiresOn).FirstOrDefault().ToWSCFormat();
                    packs.ExpiryDate = group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.ExpiresOn).FirstOrDefault() == new DateTime() ? null : group.Select(x => x.ExpiresOn).FirstOrDefault().ToWSCFormat();
                    packs.Code = group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.PackCode).FirstOrDefault();
                    if (packs.Code == null) packs.Code = packs.packCode;
                {
                }
                var AvailableService = client.GetServices(new ServiceRequest { ServiceIds = ServicesIDs, ProductCode = Convert.ToInt32(ProductCode) }, out AvailableServiceResultCode);
                packs.ExpiryDate = group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.ExpiresOn).FirstOrDefault() == new DateTime() ? null : group.Select(x => x.ExpiresOn).FirstOrDefault().ToWSCFormat();
                ResultCode resultCode;
                List<PredefinedPlan> PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { MSISDN = MSISDN, ProductCode = client.GetProductCode(regId), ServiceIds = ServicesIDs, PackageTypeID = 7 }, out resultCode);

                packs.Code = group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.PackCode).FirstOrDefault();
                if (packs.Code == null) packs.Code = packs.packCode;

                    packs.ChargingType = promotionClass == Reward_PromotionClass ? Reward_ChargingType : Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.ServiceChargingType).FirstOrDefault());
                    packs.SubscriptionId = group.Select(x => x.SubscriptionId).FirstOrDefault();
                    packs.EligibleToAutoRenew = packs.ChargingType == eServiceChargingType.StandaloneRenewable.ToString() || packs.ChargingType == eServiceChargingType.RenewableBundle.ToString();
                    var planPrice = FullPredefinedPlanService.Where(x => x.ServiceList.Any(e => e.Id == group.FirstOrDefault().CurrentServiceID)).ToList().Select(x => x.PlanPrice).FirstOrDefault();
                    if (packs.EligibleToAutoRenew && group.Select(x => x.PackCode).FirstOrDefault() != null)
                    {
                        if (planPrice != null)
                        {
                            packs.AutoRenewDiscountPercentage = Convert.ToDecimal(PredefinedPlanService.Select(x => x.PlanPrice)?.FirstOrDefault()?.Promotions.FirstOrDefault(x => x.PluginCode == "SmartBundleDiscount")?.PromotionDTO.Value);
                            packs.Price = client1.GetSubscriptionPackagePriceById(MSISDN, packs.SubscriptionId, true, out resultCode).NetCost;
                            if (planPrice?.PriceDetails == null)
                            {
                                packs.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = planPrice.NetCostVATExc } };
                            }
                            else
                            {
                                packs.PriceDetails = planPrice.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                            }
                            packs.OriginalPrice = planPrice.MonthlyNetCost;
                            packs.CanBuyAgain = planPrice.IsSmartBundle != true;
                        }
                    }
                    else if (packs.EligibleToAutoRenew)
                    {
                        packs.Price = client1.GetSubscriptionPackagePriceById(MSISDN, packs.SubscriptionId, true, out resultCode).NetCost;

                        PlanPrice SmartBundle = packagePriceTables.FirstOrDefault(x => x.Promotions != null && x.ServiceIds.Contains(packs.Services.FirstOrDefault().ID));
                        if (SmartBundle != null && SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode) != null)
                        {
                            packs.CanBuyAgain = false;
                            packs.AutoRenewDiscountPercentage = decimal.Parse(SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                        }

                    }
                    else if (!packs.EligibleToAutoRenew)
                    {
                        if (group.Any(x => x.ServiceChargingType != eServiceChargingType.Promotion) && group.Any(x => x.PackCode != null))
                        {
                            List<Service> lstService = PredefinedPlanService.SelectMany(x => x.ServiceList).ToList();
                            foreach (var Services in group)
                            {
                                bool BuyAgain = false;
                                if (group.Any(x => x.PackCode != null))
                                    BuyAgain = lstService.Any(x => x.Id == Services.CurrentServiceID && x.ChargingType != eServiceChargingType.Promotion);
                                else
                                    BuyAgain = AvailableService.Any(x => x.Id == Services.CurrentServiceID && x.ChargingType != eServiceChargingType.Promotion);
                                if (BuyAgain)
                                {
                                    packs.CanBuyAgain = true;
                                    break;
                                }
                                else
                                    packs.CanBuyAgain = false;
                            }
                packs.ChargingType = promotionClass == Reward_PromotionClass ? Reward_ChargingType : Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), group.Where(p => p.ServiceChargingType != eServiceChargingType.Promotion).Select(x => x.ServiceChargingType).FirstOrDefault());
                packs.SubscriptionId = group.Select(x => x.SubscriptionId).FirstOrDefault();

                if (group.Any(x => x.ServiceChargingType != eServiceChargingType.Promotion) && group.Any(x => x.PackCode != null))
                {
                    List<Service> lstService = PredefinedPlanService.SelectMany(x => x.ServiceList).ToList();
                    foreach (var Services in group)
                    {
                        bool BuyAgain = false;
                        if (group.Any(x => x.PackCode != null))
                            BuyAgain = lstService.Any(x => x.Id == Services.CurrentServiceID && x.ChargingType != eServiceChargingType.Promotion);
                        else
                            BuyAgain = AvailableService.Any(x => x.Id == Services.CurrentServiceID && x.ChargingType != eServiceChargingType.Promotion);
                        if (BuyAgain)
                        {
                            packs.CanBuyAgain = true;
                            break;
                        }
                        else
                            packs.CanBuyAgain = false;
                    }


                        }
                        else if (group.Any(x => x.ServiceChargingType != eServiceChargingType.Promotion))
                        {
                            foreach (var Services in group)
                            {
                                bool BuyAgain = false;
                                BuyAgain = AvailableService.Any(x => x.Id == Services.CurrentServiceID);
                                if (BuyAgain)
                                {
                                    packs.CanBuyAgain = true;
                                    break;
                                }
                                else
                                    packs.CanBuyAgain = false;
                            }
                        }
                        else packs.CanBuyAgain = false;
                    }
                    packs.Countries = new List<string>();
                    if (PackCountries.Count > 0 && IncludeZonesInPack)
                    {
                        packs.Countries = PackCountries.Distinct().ToList();
                    }
                    packs.Zones = new List<string>();
                    if (PackZones.Count > 0 && IncludeZonesInPack)
                    {
                        packs.Zones = PackZones.Distinct().ToList();
                    }
                    CurrentPacksResponseobj.Packs.Add(packs);

                }
                else if (group.Any(x => x.ServiceChargingType != eServiceChargingType.Promotion))
                {
                    foreach (var Services in group)
                    {
                        bool BuyAgain = false;
                        BuyAgain = AvailableService.Any(x => x.Id == Services.CurrentServiceID);
                        if (BuyAgain)
                        {
                            packs.CanBuyAgain = true;
                            break;
                        }
                        else
                            packs.CanBuyAgain = false;
                    }
                }
                else packs.CanBuyAgain = false;
                packs.Countries = new List<string>();
                if (PackCountries.Count > 0 && IncludeZonesInPack)
                {
                    packs.Countries = PackCountries.Distinct().ToList();
                }
                packs.Zones = new List<string>();
                if (PackZones.Count > 0 && IncludeZonesInPack)
                {
                    packs.Zones = PackZones.Distinct().ToList();
                }
                CurrentPacksResponseobj.Packs.Add(packs);

                }
                var activePlans = CurrentPacksResponseobj.ContentServices.SelectMany(cs => cs.CurrentPlans.Where(cp => cp.ServiceStatus == "Active")).ToList();


                var filteredContentServices = CurrentPacksResponseobj.ContentServices
     .Where(cs => cs.CurrentPlans[0].ServiceStatus != "InActive" || !HasActiveContentServiceWithSameSubscriptionId(cs, CurrentPacksResponseobj.ContentServices))
     .ToList();


                CurrentPacksResponseobj.ContentServices = new List<SubscriptionPlanV2>();
                CurrentPacksResponseobj.ContentServices = filteredContentServices;



            }
            }
            var activePlans = CurrentPacksResponseobj.ContentServices.SelectMany(cs => cs.CurrentPlans.Where(cp => cp.ServiceStatus == "Active")).ToList();


            var filteredContentServices = CurrentPacksResponseobj.ContentServices
 .Where(cs => cs.CurrentPlans[0].ServiceStatus != "InActive" || !HasActiveContentServiceWithSameSubscriptionId(cs, CurrentPacksResponseobj.ContentServices))
 .ToList();


            CurrentPacksResponseobj.ContentServices = new List<SubscriptionPlanV2>();
            CurrentPacksResponseobj.ContentServices = filteredContentServices;



        }



        responseCode = "000";
            return CurrentPacksResponseobj;
        }

        private void AddContentPromotion(CurrentPacksResponse CurrentPacksResponseobj, bool IsChangeBase, CustomerService Service, SubscriptionPlanV2 SubscriptionContentService, PromotionBenefit freePlans)
        {
            SubscribedPlan subscribedPlan = new SubscribedPlan();
            subscribedPlan.Price = 0;
            subscribedPlan.Name = freePlans.Name;
            subscribedPlan.ChargingType = eServiceChargingType.Promotion.ToString();
            subscribedPlan.CountryCode = Service.CountryCode;
            subscribedPlan.ID = freePlans.FreeServiceId;
            subscribedPlan.isBooster = false;
            subscribedPlan.ExpiryDate = Service.RenewalDate.ToWSCFormat();
            subscribedPlan.PromotionExpiryDate = Service.ExpiresOn.ToWSCFormat();
            subscribedPlan.PausedRenewal = Service.PausedRenewal;
            subscribedPlan.PriceVATExc = 0;
            subscribedPlan.ZoneID = 0;
            subscribedPlan.Remaining = 0;
            subscribedPlan.ResetDate = Service.RenewalDate == null ? null : Service.RenewalDate.ToWSCFormat();
            subscribedPlan.SubscriptionID = Service.SubscriptionId;
            subscribedPlan.Type = freePlans.FreePlan.Type.ToString();
            subscribedPlan.Unit = "";
            subscribedPlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
            subscribedPlan.VATPercentage = Service.VATPercentage;
            subscribedPlan.IsChangeBase = IsChangeBase;
            subscribedPlan.ServiceStatus = eSubscriptionStatus.InActive.ToString();
            subscribedPlan.Commitment = 1;
            subscribedPlan.PromotionCode = freePlans.PromotionId + "_" + freePlans.PluginCode;
            SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
            SubscriptionContentService.ServiceType = freePlans.FreePlan.Type.ToString();
            subscribedPlan.SubscriptionType = Service.ServiceChargingType.ToString();
            //Service.PausedRenewal == true >> havent next renew
            CurrentPacksResponseobj.ContentServices.Add(SubscriptionContentService);
        }

        public PackDetailsResponse GetPackDetails(string MSISDN, string SeviceIds, int regId, string ProductCode, out string responseCode)
        {
            PackDetailsResponse PackDetailsResponseObj = new PackDetailsResponse();
    private void AddContentPromotion(CurrentPacksResponse CurrentPacksResponseobj, bool IsChangeBase, CustomerService Service, SubscriptionPlanV2 SubscriptionContentService, PromotionBenefit freePlans)
    {
        SubscribedPlan subscribedPlan = new SubscribedPlan();
        subscribedPlan.Price = 0;
        subscribedPlan.Name = freePlans.Name;
        subscribedPlan.ChargingType = eServiceChargingType.Promotion.ToString();
        subscribedPlan.CountryCode = Service.CountryCode;
        subscribedPlan.ID = freePlans.FreeServiceId;
        subscribedPlan.isBooster = false;
        subscribedPlan.ExpiryDate = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat(); ;
        subscribedPlan.PromotionExpiryDate = Service.ExpiresOn.ToWSCFormat();
        subscribedPlan.PausedRenewal = Service.PausedRenewal;
        subscribedPlan.PriceVATExc = 0;
        subscribedPlan.ZoneID = 0;
        subscribedPlan.Remaining = 0;
        subscribedPlan.ResetDate = Service.RenewalDate == null ? null : Service.RenewalDate.ToWSCFormat();
        subscribedPlan.SubscriptionID = Service.SubscriptionId;
        subscribedPlan.Type = freePlans.FreePlan.Type.ToString();
        subscribedPlan.Unit = "";
        subscribedPlan.Validity = Service.ExpiresOn.Year == 9999 ? Validity : Service.ExpiresOn.ToWSCFormat();
        subscribedPlan.VATPercentage = Service.VATPercentage;
        subscribedPlan.IsChangeBase = IsChangeBase;
        subscribedPlan.ServiceStatus = eSubscriptionStatus.InActive.ToString();
        subscribedPlan.Commitment = 1;
        subscribedPlan.PromotionCode = freePlans.PromotionId + "_" + freePlans.PluginCode;
        SubscriptionContentService.CurrentPlans.Add(subscribedPlan);
        SubscriptionContentService.ServiceType = freePlans.FreePlan.Type.ToString();
        subscribedPlan.SubscriptionType = eServiceChargingType.Promotion.ToString();
        //Service.PausedRenewal == true >> havent next renew
        CurrentPacksResponseobj.ContentServices.Add(SubscriptionContentService);
    }

    public PackDetailsResponse GetPackDetails(string MSISDN, string SeviceIds, int regId, string ProductCode, out string responseCode)
    {
        PackDetailsResponse PackDetailsResponseObj = new PackDetailsResponse();

        using (POPlanServices client = new POPlanServices())
        {
            if (!string.IsNullOrWhiteSpace(MSISDN))
            {
                var mappingList = SRE_PromotionClass.Split(new[] { ',' }).Select(s => s.Split(new[] { '|' }));
                ResultCode ResultCode;
                ResultCode AvailableServiceResultCode;
                var productcode = "";
                using (WSCEntities db = new WSCEntities())
                {
                    productcode = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId).ProductCode;
                }
                var CountriesWithOperators = client.GetCountriesWithOperators(Core.ExternalProductAPIs.eServiceType.VOICE_OUT_ROM, int.Parse(productcode), out ResultCode);

                if (SeviceIds.Contains(','))
                {
                    List<int> ServicesIDs = SeviceIds.ToIntegerList();
                    var AvailableService = client.GetServices(new ServiceRequest { ServiceIds = ServicesIDs, ProductCode = Convert.ToInt32(ProductCode) }, out AvailableServiceResultCode);

                    ResultCode resultCode;
                    List<PredefinedPlan> PredefinedPlanService = client.GetPredefinedPlans(new ServiceRequest { MSISDN = MSISDN, ProductCode = client.GetProductCode(regId), ServiceIds = ServicesIDs, PackageTypeID = 7 }, out resultCode);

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
                    PredefinedPlan PredefinedPlan = PredefinedPlanService.FirstOrDefault();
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

                    PackDetailsResponseObj.EligibleToAutoRenew = PackDetailsResponseObj.ChargingType == eServiceChargingType.StandaloneRenewable.ToString() || PackDetailsResponseObj.ChargingType == eServiceChargingType.RenewableBundle.ToString();
                    PackDetailsResponseObj.OriginalPrice = PredefinedPlan.PlanPrice.MonthlyNetCost;
                    if (PackDetailsResponseObj.EligibleToAutoRenew)
                    {
                        PackDetailsResponseObj.AutoRenewDiscountPercentage = Convert.ToDecimal(PredefinedPlan.PlanPrice.Promotions.FirstOrDefault(x => x.PluginCode == "SmartBundleDiscount")?.PromotionDTO.Value);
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
                        //------------------------------------Free plans -------------------------------------------------------------
                        var packagePriceTables = client.GetAllPackagePriceListByCustomer(Convert.ToInt32(ProductCode), true, MSISDN, out resultCode);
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
                                            AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = Convert.ToInt32(ProductCode), MSISDN = MSISDN }, out resultCode), PackDetailsResponseObj, item[1]);
                                            IsAdded = true;
                                        }
                                    }
                                    if (!IsAdded)
                                        AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = Convert.ToInt32(ProductCode), MSISDN = MSISDN }, out resultCode), PackDetailsResponseObj);
                                }


                            }
                        }
                        //---------------------------------------------------------------------------------------------------------------------------------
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
                        if (Service.ZoneIds != null)
                        {
                            foreach (int Zones in Service.ZoneIds)
                            {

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
                            //if (Service.ZoneIds != null)
                            //{
                            //    foreach (int Zones in Service.ZoneIds)
                            //    {

                            //        var _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                            //        services.Countries.Add(_CountryCodeISO3);
                            //    }
                            //    foreach (string Countrie in services.Countries)
                            //    {
                            //        PacksCountries.Add(Countrie);
                            //    }
                            //}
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
                                var _CountryCodeISO3 = CountriesWithOperators.FirstOrDefault(x => x.ZoneIds.Contains(Zones)).CountryCodeISO3;
                                services.Countries.Add(_CountryCodeISO3);
                            }
                            foreach (string Countrie in services.Countries)
                            {
                                PacksCountries.Add(Countrie);
                            }
                        }
                        services.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), Service.ChargingType);
                        services.TimeSegment = Service.TimeSegment.ToString();
                        if (AvailableService != null && PredefinedPlan.PlanPrice != null && PredefinedPlan.PlanPrice.Promotions != null)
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

                        PackDetailsResponseObj.Services.Add(services);
                    }

                    PackDetailsResponseObj.Countries = PacksCountries.Distinct().ToList();
                    responseCode = "000";
                    return PackDetailsResponseObj;
                }
                else
                {
                    ResultCode resultCode;
                    List<Service> AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN, ProductCode = client.GetProductCode(regId), ServiceIds = new List<int> { int.Parse(SeviceIds) } }, out resultCode);

                        Service availableService = AvailableService.FirstOrDefault();
                                          PackDetailsResponseObj.Services = new List<DataContract.GetPlans.Services>();
                        DataContract.GetPlans.Services services = new DataContract.GetPlans.Services();
                        services.ID = availableService.Id;
                        //services.IsChangeBase = ;
                        services.Name = availableService.Name;
                        //services.PausedRenewal = Service.;
                        services.Price = availableService.Cost;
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
                    Service availableService = AvailableService.FirstOrDefault();



                    pack.Services.Add(Freeservices);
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
                                            AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = Convert.ToInt32(ProductCode), MSISDN = MSISDN }, out resultCode), PackDetailsResponseObj, item[1]);
                                            IsAdded = true;
                                        }
                                    }
                                    if (!IsAdded)
                                        AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = Convert.ToInt32(ProductCode), MSISDN = MSISDN }, out resultCode), PackDetailsResponseObj);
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
                        PackDetailsResponseObj.Price = availableService.CostVATExc;
                        PackDetailsResponseObj.ValidityInDays = availableService.DurationInDays;
                        //pack.ExpiryDate = availableService.va.ToWSCFormat();
                        PackDetailsResponseObj.ChargingType = availableService.ChargingType.ToString();
                        PackDetailsResponseObj.packCode = "Single" + "_" + availableService.Id;
                        PackDetailsResponseObj.Countries = new List<string>();
                        PackDetailsResponseObj.Zones = new List<string>();
                        if (availableService.PriceDetails == null || availableService.PriceDetails.Count == 0)
                            PackDetailsResponseObj.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                        else
                            PackDetailsResponseObj.PriceDetails = availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();

                        PackDetailsResponseObj.OriginalPrice = availableService.CostVATExc;
                        PackDetailsResponseObj.EligibleToAutoRenew = (SmartBundle != null && SmartBundle.IsSmartBundle);
                        if (PackDetailsResponseObj.EligibleToAutoRenew)
                        {
                            if (availableService.Promotions.Count > 0 && SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode) != null)
                                PackDetailsResponseObj.AutoRenewDiscountPercentage = decimal.Parse(SmartBundle.Promotions.FirstOrDefault(x => x.PluginCode == SmartBundlePluginCode).PromotionDTO.Value);
                        }


                        responseCode = "000";
                        return PackDetailsResponseObj;
                    }
                }
                else
                {
                    responseCode = "-1";
                    return PackDetailsResponseObj;
                }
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
                        if (freePlanService != null)
                        {
                            foreach (var _freePlanServices in freePlanService)
                            {
                                bool IsAdded = false;
                                foreach (var item in mappingList)
                                {
                                    if (_freePlanServices.PromotionClass == item[0])
                                    {
                                        AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = Convert.ToInt32(ProductCode), MSISDN = MSISDN }, out resultCode), PackDetailsResponseObj, item[1]);
                                        IsAdded = true;
                                    }
                                }
                                if (!IsAdded)
                                    AddService(_freePlanServices, client.GetServices(new ServiceRequest { ServiceIds = new List<int>() { _freePlanServices.ID }, ProductCode = Convert.ToInt32(ProductCode), MSISDN = MSISDN }, out resultCode), PackDetailsResponseObj);
                            }


                        }
                    }
                    //---------------------------------------------------------------------------------------------------------------------------------
                    PackDetailsResponseObj.ID = availableService.Id.ToString();
                    PackDetailsResponseObj.Code = "Single" + "_" + availableService.Id;
                    PackDetailsResponseObj.PackageType = availableService.ServiceType.ToString().Replace("_", "-"); ;
                    PackDetailsResponseObj.Price = availableService.CostVATExc;
                    PackDetailsResponseObj.ValidityInDays = availableService.DurationInDays;
                    //pack.ExpiryDate = availableService.va.ToWSCFormat();
                    PackDetailsResponseObj.ChargingType = availableService.ChargingType.ToString();
                    PackDetailsResponseObj.packCode = "Single" + "_" + availableService.Id;
                    PackDetailsResponseObj.Countries = new List<string>();
                    PackDetailsResponseObj.Zones = new List<string>();
                    if (availableService.PriceDetails == null || availableService.PriceDetails.Count == 0)
                        PackDetailsResponseObj.PriceDetails = new List<PriceDetailsObj>() { new PriceDetailsObj { Type = "Plan", Value = availableService.Cost } };
                    else
                        PackDetailsResponseObj.PriceDetails = availableService.PriceDetails.Select(x => new PriceDetailsObj { Type = x.Type, Value = x.Value }).ToList();
                    responseCode = "000";
                    return PackDetailsResponseObj;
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
           cs.CurrentPlans[0].ServiceStatus == "Active" &&
           cs.CurrentPlans[0].SubscriptionID == contentService.CurrentPlans[0].SubscriptionID &&
           cs != contentService
       );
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
                var IsEligibleResponse = client.IsEligibleToPurchaseAddOnService(MSISDN, eServiceType.LineValidity, out resultCode);
                oEvaluateContentServicesResponse.IsEligible = IsEligibleResponse.IsEligible;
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

}
}