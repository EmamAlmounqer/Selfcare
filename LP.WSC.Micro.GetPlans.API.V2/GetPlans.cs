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
                    planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } },true, out resultCode);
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
        public AvailablePlansResponse GetAvailableAllPlans(string MSISDN, string serviceTypes, int regId, out string responseCode, out List<Service> services)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            List<Service> AvailableService = null;
            if (string.IsNullOrEmpty(serviceTypes) || serviceTypes.StartsWith(",") || !(Regex.Match(serviceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(serviceTypes.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                services = null;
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
                        AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN, ServiceTypes = ListIDs, IncludeDisabledServices = true }, out resultCode);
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
                        purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                        purchasablePlan.ZoneID = service.ZoneId ?? 0;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        plans.Add(purchasablePlan);
                    }
                }
                result.AvailablePlans = plans;
                services = AvailableService;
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
        public CurrentPlansResponseV2 GetCurrentPlans(string MSISDN, int regId, out string responseCode)
        {
            CurrentPlansResponseV2 CurrentPlansResponseobj = new CurrentPlansResponseV2();
            List<SubscriptionPlan> SubscriptionPlansList = new List<SubscriptionPlan>();
            SubscriptionPlan subscriptionPlan = new SubscriptionPlan();
            List<SubscribedPlan> CurrentPlansObj = new List<SubscribedPlan>();
            SubscribedPlan SubscribedPlanObj = new SubscribedPlan();
            PurchasablePlan NextRenew = new PurchasablePlan();
            PlanPrice planPrice = null;
            ResultCode resultCode = new ResultCode();
            CustomerSubscriptionInfo currents = null;
            List<int> IsChangeBaseList = new List<int>();
            List<int> IsChangeBaseListForPricing = new List<int>();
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
            PlanPrice nextRenewalPrice = null;
            List<Service> availableServices = null;

            List<PromotionBenefit> scheduledPromotions = new List<PromotionBenefit>();
            try
            {

                using (POPlanServices client = new POPlanServices())
                {
                    if (!string.IsNullOrWhiteSpace(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        Parallel.Invoke(() =>
                        {
                            availableAllPlans = GetAvailableAllPlans(MSISDN, ServiceTypeID, regId, out Code, out availableServices);
                            //ResultCode resultResponse = null;
                            //availableServices = client.GetServices(new ServiceRequest { MSISDN = MSISDN }, out resultResponse);
                        },
                        () =>
                        {
                            currents = client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                        },
                        () =>
                        {
                            nextRenewalPrice = client.GetNextRenewablePlansPrice(MSISDN, out resultCode);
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
                        return new CurrentPlansResponseV2();
                    }
                }
                if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    using (WSCEntities db = new WSCEntities())
                    {
                        List<CustomerService> CustomerServices = new List<CustomerService>();
                        Booked_Numbers bookedNumber = db.Booked_Numbers.Include("VanityLevels").FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                        CurrentPlansResponseobj.ProductCode = Convert.ToInt32(bookedNumber?.Registration?.ProductCode);

                        if (bookedNumber != null && bookedNumber.VanityLevels.VanityID >= (int)VanityLevelId.Bronze)
                        {

                            availableAllPlansVanity = availableAllPlans;//GetAvailableAllPlans(MSISDN, bookedNumber.VanityLevelId.ToString(), ServiceTypeID, regId, out Code);
                            List<int> currentsListIDs = currents.CustomerServices.Where(x => !x.IsBonus && !x.IsBooster).Select(x => x.CurrentServiceID).ToList();
                            List<int> plansVanityListIDs = availableAllPlansVanity.AvailablePlans.Select(x => x.ID).ToList();
                            if (!currentsListIDs.Except(plansVanityListIDs).Any())
                                CurrentPlansResponseobj.PlanVanity = (int)bookedNumber.VanityLevels.VanityID;
                            else
                                CurrentPlansResponseobj.PlanVanity = (int)VanityLevelId.Free;
                        }
                        else
                        {
                            CurrentPlansResponseobj.PlanVanity = (int)VanityLevelId.Free;
                        }
                        plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL/*|| x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM*/).ToList();
                        IsPlanPaused = currents.IsHibernateRequested ? currents.IsHibernateRequested : currents.NextRenewalDetails.IsPaused;
                        if (currents.FUPDetails != null)
                        {
                            CurrentPlansResponseobj.IsLimitedSpeed = currents.FUPDetails.IsFUPUsageStarted;
                            CurrentPlansResponseobj.LimitedSpeedBalance = Convert.ToInt32(currents.FUPDetails.FUPBalance);
                        }
                        CurrentPlansResponseobj.AutoResumePlanDate = currents.AutomaticResumePlanDate?.ToWSCFormat();
                        CurrentPlansResponseobj.PlanPauseStartDate = currents.HibernateStartDate?.ToWSCFormat();
                        CurrentPlansResponseobj.RenewalStatus = (int)currents.NextRenewalDetails.CurrentPlansStatus;
                        CurrentPlansResponseobj.canBoost = IfCanBoost;
                        CurrentPlansResponseobj.FetchTime = DateTime.Now.ToWSCFormat();
                       

                        //List<PromotionDTO> lstPromotionDTOs = ListPromotion.Select(x => x.PromotionDTO).ToList();


                        //List<PromotionDTO> lstPromotionDTOs = ListPromotion.Select(x => x.PromotionDTO).ToList();

                        //if (lstPromotionDTOs != null && lstPromotionDTOs.Count > 0 && ListPromotion.Any(x => x.PromotionDTO != null))
                        //{
                        //    CurrentPlansResponseobj.Promotions = new List<PackagePromotion>();
                        //    lstPromotionDTOs.ForEach(p => CurrentPlansResponseobj.Promotions.Add(new PackagePromotion() { Type = p.Type, Value = p.Value }));

                        //}



                        //    CurrentPlansResponseobj.Promotions = new List<PackagePromotion>();
                        //    scheduledPromotions.ForEach(p => CurrentPlansResponseobj.Promotions.Add(new PackagePromotion() { Type = p.Name, Value = GetPlanById(p.FreeServiceId)?.InitialValue.ToString() }));

                        //}
                        foreach (var current in currents.CustomerServices)
                        {
                            if (current.IsSocial)
                                current.ServiceType = eServiceType.DATA_SOCIAL;
                            CustomerServices.Add(current);
                        }

                        foreach (var planType in plantypes)
                        {
                            var currentplan = currents.CustomerServices.Where(x => x.ServiceType == (eServiceType)planType.ID /*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList();
                            if (currentplan.Count == 0)
                            {
                                subscriptionPlan.IsNextRenewalPlanSameToCurrent = true;
                            }
                            foreach (var subscription in currentplan)
                            {
                                //if(availableAllPlans.AvailablePlans.Any(p => p.ID == subscription.CurrentServiceID))
                                //{ 
                                // AvailablePlansZones = availableAllPlans.AvailablePlans.First(p => p.ID == subscription.CurrentServiceID);
                                //}
                                //else
                                //{
                                //    AvailablePlansZones = new PurchasablePlan();
                                //}

                                IsChangeBase = false;
                                double Remaining = subscription.RemainingBalance;
                                string RemainingUnit = string.Empty;
                                double orignalSize = subscription.InitialBalance;
                                string orignalUnit = string.Empty;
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
                                    //IsChangeBaseListForPricing.Add(subscription.CurrentServiceID);
                                }
                                //if (subscription.ServiceChargingType == eServiceChargingType. || subscription.ServiceChargingType == eServiceChargingType.PAYG)
                                //{
                                //    IsChangeBase = true;
                                //    IsChangeBaseList.Add(subscription.CurrentServiceID);
                                //    IsChangeBaseListForPricing.Add(subscription.CurrentServiceID);
                                //}

                                if (subscription.ServiceChargingType == eServiceChargingType.Promotion)
                                {
                                    IsChangeBase = false;


                                }
                                //ifhadSubscriptionId = ServiceChargingTypeList.Any(s => s == subscription.ServiceChargingType.ToString().ToLower());
                                CurrentPlansObj.Add(new SubscribedPlan
                                {

                                    ID = subscription.CurrentServiceID,
                                    // SubscriptionID = ifhadSubscriptionId ? subscription.SubscriptionId : 0,

                                    Name = subscription.ServiceNameEn,
                                    Remaining = Remaining,
                                    Type = planType.Name,
                                    Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit,
                                    RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? subscription.MeasurementUnit.ToString() : RemainingUnit,
                                    Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString(),
                                    Value = string.IsNullOrEmpty(orignalSize.ToString()) ? subscription.InitialBalance : orignalSize,
                                    Price = (float)subscription.ServiceCost,
                                    ExpiryDate = subscription.ExpiresOn.ToWSCFormat(),
                                    IsChangeBase = IsChangeBase,
                                    isBooster = subscription.IsBooster,
                                    PriceVATExc = subscription.ServiceCostVATExc,
                                    VATPercentage = subscription.VATPercentage,
                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), (subscription.ServiceChargingType == LP.WSC.Core.POPlanServices.eServiceChargingType.StandaloneRenewable ? LP.WSC.Core.POPlanServices.eServiceChargingType.Promotion : subscription.ServiceChargingType)), //Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), subscription.ServiceChargingType),
                                    ResetDate = subscription.RenewalDate.ToWSCFormat(),
                                    ZoneID = subscription.ZoneID ?? 0,
                                    CountryCode = subscription.CountryCode,
                                    PausedRenewal = subscription.PausedRenewal,
                                    Used = subscription.UsedBalance,
                                    ServiceStatus = subscription.ServiceStatus.ToString()

                                }
                                );
                                if (IsChangeBase)
                                {
                                    subscriptionPlan.IsNextRenewalPlanSameToCurrent = subscription.IsNextRenewalPlanSameCurrentPlan;
                                }
                                subscriptionPlan.ServiceType = planType.Name;
                                if (IsChangeBase)
                                {


                                    if ((subscription.ServiceStatus == eSubscriptionStatus.Active || subscription.ServiceStatus == eSubscriptionStatus.Failed) && subscription.IsBooster == false && subscription.IsBooster == false)
                                    {
                                        subscriptionPlan.NextRenew = new PurchasablePlan();
                                        subscriptionPlan.NextRenew.SubscriptionID = subscription.Id;
                                        if (subscription.CurrentServiceID != subscription.FutureServiceID)
                                        {
                                            subscriptionPlan.NextRenew.ID = subscription.FutureServiceID;
                                            if (subscription.FutureServiceID == 0)
                                            {
                                                //POPlanServices client1 = new POPlanServices();
                                                List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
                                                AvailableService = availableServices.Where(p => p.ChargingType == eServiceChargingType.PAYG).ToList();//client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG } }, out resultCode);
                                                string _serviceType = subscriptionPlan.ServiceType.Replace("-", "_");
                                                eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);


                                                Service AvailableServiceByServiceID = AvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);

                                                subscriptionPlan.NextRenew.Name = AvailableServiceByServiceID.Name;
                                                subscriptionPlan.NextRenew.Price = (float)AvailableServiceByServiceID.Cost;
                                                subscriptionPlan.NextRenew.Type = (int)AvailableServiceByServiceID.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).Name.ToString() : AvailableServiceByServiceID.ServiceType.ToString();
                                                subscriptionPlan.NextRenew.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString();
                                                subscriptionPlan.NextRenew.Value = string.IsNullOrEmpty(orignalUnit) ? AvailableServiceByServiceID.InitialValue : orignalSize;
                                                subscriptionPlan.NextRenew.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                                subscriptionPlan.NextRenew.IsChangeBase = false;
                                                subscriptionPlan.NextRenew.VATPercentage = AvailableServiceByServiceID.VATPercentage;
                                                subscriptionPlan.NextRenew.PriceVATExc = AvailableServiceByServiceID.CostVATExc; ;
                                                subscriptionPlan.NextRenew.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), AvailableServiceByServiceID.ChargingType);
                                                NextPlansList.Add(subscription.FutureServiceID);
                                                subscriptionPlan.NextRenew.ZoneID = AvailableServiceByServiceID.ZoneId ?? 0;



                                            }



                                            else
                                            {
                                                AvailablePlans = availableAllPlans.AvailablePlans.FirstOrDefault(p => p.ID == subscription.FutureServiceID);
                                                if (AvailablePlans == null)
                                                {

                                                    //POPlanServices client1 = new POPlanServices();
                                                    List<Core.POPlanServices.Service> AvailableService = new List<Core.POPlanServices.Service>();
                                                    AvailableService = availableServices.Where(p => new List<int> { subscription.FutureServiceID }.Contains(p.Id)).ToList();//client1.GetServices(new ServiceRequest { ServiceIds = new List<int> { subscription.FutureServiceID } }, out resultCode);
                                                    if (AvailableService.Count == 0) { AvailableService = availableServices.Where(p => p.ChargingType == eServiceChargingType.PAYG).ToList();/*client1.GetServices(new ServiceRequest { ServiceChargingType = new List<eServiceChargingType>() { eServiceChargingType.PAYG } }, out resultCode);*/ }
                                                    string _serviceType = subscriptionPlan.ServiceType.Replace("-", "_");
                                                    eServiceType eserviceType = (eServiceType)Enum.Parse(typeof(eServiceType), _serviceType);
                                                    Service AvailableServiceByServiceID = AvailableService.FirstOrDefault(p => p.ServiceType == eserviceType);

                                                    subscriptionPlan.NextRenew.Name = AvailableServiceByServiceID.Name;
                                                    subscriptionPlan.NextRenew.Price = (float)AvailableServiceByServiceID.Cost;
                                                    subscriptionPlan.NextRenew.Type = (int)AvailableServiceByServiceID.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)AvailableServiceByServiceID.ServiceType).Name.ToString() : AvailableServiceByServiceID.ServiceType.ToString();
                                                    subscriptionPlan.NextRenew.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString();
                                                    subscriptionPlan.NextRenew.Value = string.IsNullOrEmpty(orignalUnit) ? AvailableServiceByServiceID.InitialValue : orignalSize;
                                                    subscriptionPlan.NextRenew.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                                    subscriptionPlan.NextRenew.IsChangeBase = false;
                                                    subscriptionPlan.NextRenew.VATPercentage = AvailableServiceByServiceID.VATPercentage;
                                                    subscriptionPlan.NextRenew.PriceVATExc = AvailableServiceByServiceID.CostVATExc; ;
                                                    subscriptionPlan.NextRenew.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), AvailableServiceByServiceID.ChargingType);
                                                    NextPlansList.Add(subscription.FutureServiceID);
                                                }
                                                else
                                                {

                                                    subscriptionPlan.NextRenew.Name = AvailablePlans.Name;
                                                    subscriptionPlan.NextRenew.Price = (float)AvailablePlans.Price;
                                                    subscriptionPlan.NextRenew.Type = AvailablePlans.Type;
                                                    subscriptionPlan.NextRenew.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString();
                                                    subscriptionPlan.NextRenew.Value = AvailablePlans.Value;
                                                    subscriptionPlan.NextRenew.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                                    subscriptionPlan.NextRenew.IsChangeBase = false;
                                                    subscriptionPlan.NextRenew.VATPercentage = AvailablePlans.VATPercentage;
                                                    subscriptionPlan.NextRenew.PriceVATExc = AvailablePlans.PriceVATExc;
                                                    subscriptionPlan.NextRenew.ChargingType = AvailablePlans.ChargingType;
                                                    NextPlansList.Add(subscription.FutureServiceID);
                                                    subscriptionPlan.NextRenew.ZoneID = AvailablePlans.ZoneID;
                                                }
                                            }

                                        }
                                        else
                                        {
                                            subscriptionPlan.NextRenew.ID = subscription.CurrentServiceID;
                                            subscriptionPlan.NextRenew.Name = subscription.ServiceNameEn;
                                            subscriptionPlan.NextRenew.Price = (float)subscription.ServiceCost;
                                            subscriptionPlan.NextRenew.Type = planType.Name;
                                            subscriptionPlan.NextRenew.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString();
                                            subscriptionPlan.NextRenew.Value = string.IsNullOrEmpty(orignalUnit) ? subscription.InitialBalance : orignalSize;
                                            subscriptionPlan.NextRenew.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                            subscriptionPlan.NextRenew.IsChangeBase = IsChangeBase;
                                            subscriptionPlan.NextRenew.VATPercentage = subscription.VATPercentage;
                                            subscriptionPlan.NextRenew.PriceVATExc = subscription.ServiceCostVATExc;
                                            subscriptionPlan.NextRenew.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), (subscription.ServiceChargingType == LP.WSC.Core.POPlanServices.eServiceChargingType.StandaloneRenewable ? LP.WSC.Core.POPlanServices.eServiceChargingType.Promotion : subscription.ServiceChargingType)); //Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), subscription.ServiceChargingType);
                                            if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                            {
                                                subscriptionPlan.NextRenew.Value = ConvertMillisecondsToMinutes(subscription.InitialBalance);
                                            }
                                            if (availableAllPlans.AvailablePlans.Any(p => p.ID == subscription.CurrentServiceID))
                                            {
                                                AvailablePlans = availableAllPlans.AvailablePlans.First(p => p.ID == subscription.CurrentServiceID);
                                            }
                                            // subscriptionPlan.NextRenew.ZoneID = AvailablePlans.ZoneID;

                                            NextPlansList.Add(subscription.CurrentServiceID);
                                        }

                                    }

                                    if (subscriptionPlan.NextRenew == null)
                                    {
                                        subscriptionPlan.NextRenew = new PurchasablePlan();
                                    }


                                }
                                else
                                {
                                    if (currents.IsHibernateRequested || subscriptionPlan?.NextRenew == null)
                                        subscriptionPlan.NextRenew = new PurchasablePlan();
                                    // subscriptionPlan.NextRenew = new PurchasablePlan();
                                }


                            }
                            if (CurrentPlansObj.Count > 0)
                            {
                                subscriptionPlan.CurrentPlans = CurrentPlansObj;
                                SubscriptionPlansList.Add(subscriptionPlan);
                                CurrentPlansObj = new List<SubscribedPlan>();
                                subscriptionPlan = new SubscriptionPlan();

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
                //SubscriptionPlansList.Add(GetDataSocialPlan(currents));
                using (POPlanServices client = new POPlanServices())
                {
                    ResultCode priceResultCode;
                    if (IsChangeBaseList.Count() == 0)
                        IsChangeBaseList = terminatedlist;

                    // A code to handle IOT will be removed later -- Adham

                    var currentCharging = currents.CustomerServices.Where(x => x.ServiceType == eServiceType.SERVICE_CHARGE/*&& (x.ServiceStatus != eSubscriptionStatus.Failed)*/).ToList();
                    foreach (var item in currentCharging)
                    {
                        IsChangeBaseList.Add(item.CurrentServiceID);
                        NextPlansList.Add(item.CurrentServiceID);
                    }

                    // end of IOT Handling Code 

                    planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = IsChangeBaseList, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } },true, out priceResultCode);
                    if (priceResultCode.ErrorCode == "000")
                    {
                        CurrentPlansResponseobj.PackagePrice = planPrice.NetCost;
                       

                    }

                    if (IsChangeBaseList.Count > 0)
                    {
                        //ResultCode renewPriceResultCode;
                        planPrice = nextRenewalPrice; //client.GetPackagePrice(new SubscribeRequest { ServiceIds = NextPlansList, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode(regId) } }, out renewPriceResultCode);
                                                      //if (priceResultCode.ErrorCode == "000")
                                                      //{
                        CurrentPlansResponseobj.NextRenewalPackagePrice = planPrice.NetCost;
                       
                        //}

                    }
                    else
                    {
                        CurrentPlansResponseobj.NextRenewalPackagePrice = CurrentPlansResponseobj.PackagePrice;
                        
                    }
                    CurrentPlansResponseobj.SubscriptionPlans = SubscriptionPlansList;
                    //check if the next renew has a free plan, that match a current month promo plan
                    if (planPrice.Promotions != null && planPrice.Promotions.Any(p => p.FreeServiceId != 0))
                    {

                        //listing the free plans promo
                        var objFreePlanPromos = planPrice.Promotions.Where(p => p.FreeServiceId != 0).ToList();
                        ResultCode resultCode4 = null;
                        var freePlansServices = client.GetServices(new ServiceRequest() { ServiceIds = objFreePlanPromos.Select(p => p.FreeServiceId).ToList() }, out resultCode); //client.GetServices(new ServiceRequest { ServiceIds =  }, out resultCode);.Where(p => objFreePlanPromos.Select(x => x.FreeServiceId).ToList().Contains(p.Id)).ToList(); //

                        foreach (var freePlanPromo in objFreePlanPromos)
                        {
                            // objFreePlanPromos.ForEach(freePlanPromo => {
                            //Get the object of the free plan
                            // var plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_ON_NET /*|| x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_ROM*/).ToList();
                            var freePlanService = freePlansServices.FirstOrDefault(p => p.Id == freePlanPromo.FreeServiceId);
                            if (freePlanService != null)
                            {
                                var orignalUnit = GetSizeType(freePlanService.InitialValue).Type;
                                //List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => freePlanService.Contains(p.ID)).ToList();
                                //check if the current plans has the same promo

                                var sameTypePlanPromo = CurrentPlansResponseobj.SubscriptionPlans.Where(p => (p.NextRenew.ChargingType == null || p.NextRenew.ChargingType != eServiceChargingType.RenewableBundle.ToString()) && p.CurrentPlans.Any(s => s.ChargingType == eServiceChargingType.Promotion.ToString() && s.Type.Replace("-", "_") == freePlanService.ServiceType.ToString())).FirstOrDefault();

                                if (sameTypePlanPromo != null)
                                {
                                    var purchasablePlan = sameTypePlanPromo.CurrentPlans.Select(x => x.Validity).FirstOrDefault();
                                    //Fill from freePlanService
                                    sameTypePlanPromo.NextRenew = new PurchasablePlan()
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
                                        ZoneID = freePlanService.ZoneId ?? 0,
                                    };
                                }
                            }
                        };
                    }
                }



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
                                var objFreePlanPromos = planPrice.Promotions.Where(p => p.FreeServiceId != 0).ToList();
                                var freePlansServices = client.GetServices(new ServiceRequest() { ServiceIds = objFreePlanPromos.Select(p => p.FreeServiceId).ToList() }, out resultCode);
                                ResultCode getServicesResult = null;
                                var services = freePlansServices.Where(p => lstPlanIDs.Contains(p.Id)).ToList();//client.GetServices(new ServiceRequest() { ServiceIds = lstPlanIDs }, out getServicesResult);

                                if (services != null && services.Count > 0)
                                {
                                    CurrentPlansResponseobj.SubscriptionPlans.ForEach(ser =>
                                    {
                                        if (ser.NextRenew != null)
                                        {
                                            ser.NextRenew.Value += services.Where(s => ser.ServiceType.Replace("-", "_") == s.ServiceType.ToString()).Sum(p => p.InitialValue);

                                        }
                                    });

                                    if (bool.Parse(ConfigurationManager.AppSettings["ShowScheduledPromosForUnsubscribedServiceTypes"]))
                                    {
                                        var existingServices = CurrentPlansResponseobj.SubscriptionPlans.Select(s => s.ServiceType).Distinct().ToList();
                                        var unAddedServices = services.Where(s => !existingServices.Contains(s.ServiceType.ToString().Replace("_", "-")));

                                        foreach (var service in unAddedServices)
                                        {
                                            CurrentPlansResponseobj.SubscriptionPlans.Add(new SubscriptionPlan
                                            {
                                                ServiceType = service.ServiceType.ToString().Replace("_", "-"),
                                                NextRenew =
                                                new PurchasablePlan()
                                                {

                                                    Name = service.Name,
                                                    Price = (float)service.Cost,
                                                    Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString().Replace("_", "-"),//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;*/
                                                    Validity = service.DurationInDays.ToString(),
                                                    Value = service.InitialValue,
                                                    Unit = UnitMaping(service.Unit),
                                                    IsChangeBase = false,
                                                    VATPercentage = service.VATPercentage,
                                                    PriceVATExc = service.CostVATExc,
                                                    ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType),
                                                    ZoneID = service.ZoneId ?? 0,
                                                },
                                                CurrentPlans = new List<SubscribedPlan> { new SubscribedPlan { Name = service.Name, Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString().Replace("_", "-"), Unit = UnitMaping(service.Unit), Validity = service.DurationInDays.ToString(),ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType),
                                                    ZoneID = service.ZoneId ?? 0, } }

                                            });
                                        }
                                    }
                                    //var groupedServices = services.GroupBy(p => p.ServiceType).ToList();
                                    //groupedServices.ForEach(s =>
                                    //{
                                    //    var currentServiceType = CurrentPlansResponseobj.SubscriptionPlans.Where(p => p.ServiceType == s.Key.ToString()).FirstOrDefault();
                                    //    if (currentServiceType != null)
                                    //    {
                                    //        currentServiceType.NextRenew.Value += groupedServices.Sum()
                                    //    };
                                    //}

                                }
                            }
                        }
                    }
                }
                responseCode = resultCode.ErrorCode;
                CurrentPlansResponseobj.IsPlanPaused = IsPlanPaused;
                return CurrentPlansResponseobj;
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
                            Value = GetSizeType(item.InitialValue).Size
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
        public List<AvailablePlansWithPackagesPricing> GetAvailablePlansByProductCodeAsync(string productCode, bool includeVanityPlan, int regId, string serviceTypes, out string responseCode)
        {
            List<AvailablePlansWithPackagesPricing> AvailablePlansWithPackagesPricingList = new List<AvailablePlansWithPackagesPricing>();

            foreach (var item in productCode.ToIntegerList())
            {
                AvailablePlansWithPackagesPricingList.Add(GetAvailablePlansByProductCode(item, includeVanityPlan, regId, serviceTypes, out responseCode));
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
        public AvailablePlansWithPackagesPricing GetAvailablePlansByProductCode(int productCode, bool includeVanityPlan, int regId, string serviceTypes, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansWithPackagesPricing result = new AvailablePlansWithPackagesPricing();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            List<int> RecommendedPlans = new List<int>();
            DateTime PlanRecommendationDate = DateTime.MinValue;
            ResultCode resultCode;
            List<PlanPrice> packagePriceTables = new List<PlanPrice>();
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
                    productCode = productCode <= 0 ? client.GetProductCode(regId) : productCode;
                    AvailableService = client.GetServices(new ServiceRequest { ServiceTypes = ListIDs, ProductCode = productCode, ServiceChargingType = new List<eServiceChargingType> { eServiceChargingType.RenewableBundle } }, out resultCode);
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
                            purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                            purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
                            purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                            purchasablePlan.VATPercentage = service.VATPercentage;
                            purchasablePlan.PriceVATExc = service.CostVATExc;
                            purchasablePlan.ChargingType = Enum.GetName(typeof(LP.WSC.Core.POPlanServices.eServiceChargingType), service.ChargingType);
                            if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                            {
                                purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                                purchasablePlan.Unit = "milliseconds";
                            }
                            plans.Add(purchasablePlan);
                        }
                    }
                    result.AvailablePlans = plans;
                    //--------------------------------------------Change To call the GetPackagePriceListByCustomer if the Customer Had Active Number ----------------------------------------------------
                    if (regId != 0)
                    {
                        Booked_Numbers CustomerBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        if (CustomerBookedNumber != null)
                        {
                            packagePriceTables = client.GetPackagePriceListByCustomer(productCode, CustomerBookedNumber.BookedNumber, out resultCode);
                        }
                        else
                        {
                            packagePriceTables = client.GetPackagePriceList(productCode,true, out resultCode);
                        }
                    }
                    else
                    {
                        packagePriceTables = client.GetPackagePriceList(productCode,true, out resultCode);
                    }

                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                    {
                        result.PackagesPricingTable = new List<PackagesPricingTable>();
                        foreach (PlanPrice item in packagePriceTables)
                        {
                            // code to fix IOT to be removed later -- Adham 

                            List<Service> services = client.GetServices(new ServiceRequest { ProductCode = productCode, ServiceTypes = new List<int> { (int)eServiceType.SERVICE_CHARGE } }, out resultCode);
                            foreach (Service service in services)
                            {
                                item.ServiceIds.Remove(service.Id);
                            }
                            // end code to fix IOT to be removed later -- Adham 

                            var packPriceTable = new PackagesPricingTable() { Plans = item.ServiceIds, Price = item.NetCost, VATPercentage = item.VATPercentage, DiscountedPriceVATExc = item.NetCostVATExc, OriginalPriceVATExc = item.TotalCostVATExc };

                            //Ala'aldin : fill promotions from PO response.
                            #region Fill Promotions 
                            if (item.Promotions != null && item.Promotions.Count > 0)
                            {
                                packPriceTable.Promotions = new List<PackagePromotion>();
                                item.Promotions.ForEach(p =>
                                {
                                    if (p.PromotionDTO != null)
                                    {
                                        packPriceTable.Promotions.Add(new PackagePromotion() { Type = p.PromotionDTO.Type, Value = p.PromotionDTO.Value.Replace("_", "-") });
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


    }

}
//namespace LP.WSC.Core.POPlanServices
//{
//    public partial class CustomerService_
//    {
//        private int _localPlanType = 0;
//        public LP.WSC.Core.Utilites.PlanType LocalPlanType
//        {
//            get
//            {
//                if (_localPlanType == 0)
//                {
//                    return (Core.Utilites.PlanType)ServiceType;
//                }
//                else
//                {
//                    return (Core.Utilites.PlanType)_localPlanType;
//                }
//            }
//            set { _localPlanType = (int)value; }
//        }
//    }
//}
