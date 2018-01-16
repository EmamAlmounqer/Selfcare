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

namespace LP.WSC.Micro.GetPlansV5
{
    public class GetPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string Validity = ConfigurationManager.AppSettings.Get("Validity");
        private string ServiceType = ConfigurationManager.AppSettings.Get("ServiceType");
        private string IsLastRenewalFailed = ConfigurationManager.AppSettings.Get("IsLastRenewalFailed");
        private string IsEligibleOffer = ConfigurationManager.AppSettings.Get("IsEligibleOffer");
        private int ShowRecommendedPlansInDays = Convert.ToInt32(ConfigurationManager.AppSettings.Get("ShowRecommendedPlansInDays") ?? "3");
        private List<int> ServiceIdToExcluded = ConfigurationManager.AppSettings.Get("ServiceIdToExcluded").Split(',').Select(Int32.Parse).ToList();
        private int[] UpSellingBoosterIds = Array.ConvertAll(ConfigurationManager.AppSettings.Get("UpSellingBoosterIds").Split(','), int.Parse).ToArray();
        private string ServiceTypeID = ConfigurationManager.AppSettings.Get("ServiceTypeID");
        private string PlanVanityIDs = ConfigurationManager.AppSettings.Get("PlanVanityIDs");
        private List<int> ServiceIdToExcludedPlanVanityIDs = ConfigurationManager.AppSettings.Get("ServiceIdToExcludedPlanVanityIDs").ToIntegerList();
        

        ///// <summary>
        ///// Get Package Price
        ///// </summary>
        ///// <param name="subscriptionTypeIDs"></param>
        ///// <param name="MSISDN"></param>
        ///// <param name="responseCode"></param>
        ///// <returns></returns>
        //public PackagePriceResponse GetPackagePrice(string subscriptionTypeIDs, string MSISDN, out int responseCode)
        //{
        //    PackagePriceResponse result = new PackagePriceResponse();
        //    if (string.IsNullOrEmpty(subscriptionTypeIDs) || subscriptionTypeIDs.StartsWith(",") || !(Regex.Match(subscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(subscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
        //    {
        //        responseCode = -1;
        //        return result;
        //    }
        //    List<int> ListIDs = subscriptionTypeIDs.ToIntegerList();
        //    ListIDs = ListIDs.Distinct().ToList();
        //    GetPlansV4.PricingServices.PlanPrice planPrice = null;
        //    VMSA.Common.ErrorHandling.ResultCode resultCode;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        using (GetPlansV4.PricingServices.PricingServiceClient client = new GetPlansV4.PricingServices.PricingServiceClient())
        //        {
        //            if (!string.IsNullOrEmpty(MSISDN))
        //            {
        //                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //            }
        //            string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;

        //            if (free_balance_flag == "True")
        //            {
        //                resultCode = client.GetPlanPrice(ListIDs, int.Parse(DiscountIdfreebalance), out planPrice);
        //            }
        //            else
        //            {
        //                resultCode = client.GetPlanPrice(ListIDs, null, out planPrice);
        //            }
        //        }
        //        if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
        //        {
        //            result.OriginalPrice = (float)planPrice.TotalCost;
        //            result.DiscountPercentage = (float)planPrice.DiscountPercent;
        //            result.DiscountedPrice = (float)planPrice.NetCost;
        //            result.DiscountValue = (float)planPrice.DiscountAmount;
        //            responseCode = 0;
        //        }
        //        else
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice", "MSISDN=" + MSISDN + ",subscriptionTypeIDs=" + subscriptionTypeIDs + ", Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //            responseCode = -2;
        //        }
        //    }
        //    return result;

        //}
        /// <summary>
        /// Get Available Plans With Bundles
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes, string email,int regId ,out string responseCode)
        {

            responseCode = "0";
            AvailablePlansWithBundlesResponse result = new AvailablePlansWithBundlesResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            ResultCode resultCode = null;
            List<Service> AvailableService = null;
            bool RemoveServiceIdToExcludedPlanVanityIDsFlag = false;
            if (string.IsNullOrEmpty(serviceTypes) || serviceTypes.StartsWith(",") || !(Regex.Match(serviceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(serviceTypes.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = "-1";
                return result;
            }
            List<int> ListIDs = serviceTypes.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            using (WSCEntities db = new WSCEntities())
            {
                ReadCustomerResponse response;
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
                using (POPlanServices client = new POPlanServices())
                {

                    Booked_Numbers bookedNumber = null;
                    if (!db.Booked_Numbers.Any(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                        bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    else
                        bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    
                    if (regId != -1 && CommonUtilites.GetFlowStatusLight(regId, out response) != (int)FlowStatus.SIMActivated && bookedNumber != null)
                    {
                        if (!string.IsNullOrEmpty(MSISDN))
                        {
                            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                            AvailableService = client.GetServices(new ServiceRequest { MSISDN=MSISDN}, out resultCode);
                            responseCode = resultCode.ErrorCode;
                        }
                        else
                        {
                            AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN }, out resultCode);
                            responseCode = resultCode.ErrorCode;
                        }
                    }
                    else if (regId != -1 && CommonUtilites.GetFlowStatusLight(regId, out response) == (int)FlowStatus.SIMActivated && bookedNumber != null)
                    {
                        if (!string.IsNullOrEmpty(MSISDN))
                        {
                            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                            AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN ,ServiceTypes = {} }, out resultCode);
                            responseCode = resultCode.ErrorCode;
                            RemoveServiceIdToExcludedPlanVanityIDsFlag = true;
                        }
                        else
                        {
                            AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN }, out resultCode);
                            RemoveServiceIdToExcludedPlanVanityIDsFlag = true;
                            responseCode = resultCode.ErrorCode;

                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(MSISDN))
                        {
                            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                            AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN }, out resultCode);
                        }
                        else
                        {
                            AvailableService = client.GetServices(new ServiceRequest { MSISDN = MSISDN }, out resultCode);
                            responseCode = resultCode.ErrorCode;

                        }
                    }
                }
                if (resultCode.Message == POPlanServicesDataContract.ResultCodeStatus.Success.ToString())
                {
                    List<Service> lstExcludedPlans = AvailableService.Where(p => ServiceIdToExcluded.Any(c => c == p.Id)).ToList();
                    lstExcludedPlans.ForEach(p => AvailableService.Remove(p));
                    if (RemoveServiceIdToExcludedPlanVanityIDsFlag)
                    {
                        List<Service> lstExcludedVanityPlans = AvailableService.Where(p => ServiceIdToExcludedPlanVanityIDs.Any(c => c == p.Id)).ToList();
                        lstExcludedVanityPlans.ForEach(p => AvailableService.Remove(p));
                    }
                    foreach (Service service in AvailableService)
                    {
                        double orignalSize = 0;
                        string orignalUnit = string.Empty;
                        if ((int)service.ServiceTypeId == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                        {
                            orignalSize = GetSizeType(service.InitialValue).Size;
                            orignalUnit = GetSizeType(service.InitialValue).Type;
                        }

                        PurchasablePlan purchasablePlan = new PurchasablePlan();
                        purchasablePlan.ID = service.Id;
                        purchasablePlan.Name = service.Name;
                        purchasablePlan.Price = (float)service.ServiceCost;
                        purchasablePlan.Type =  (int)service.ServiceTypeId == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceTypeId).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceTypeId).Name.ToString() : service.ServiceTypeId.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.Unit) : orignalUnit;
                        purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        if ((int)service.ServiceTypeId == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceTypeId == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }
                        plans.Add(purchasablePlan);
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAvailableServicesForExistingCustomer", "MSISDN=" + MSISDN + ",serviceTypes=" + serviceTypes + ", Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                }
                result.AvailablePlans = plans;
                result.Bundles = new List<Bundle>(); //GetBundles();
                return result;
            }
        }
        ///// <summary>
        ///// Get Next Plan Renewal Date
        ///// </summary>
        ///// <param name="MSISDN"></param>
        ///// <param name="regId"></param>
        ///// <param name="responseCode"></param>
        ///// <returns></returns>
        //public NextPlansRenewal GetNextPlanRenewal(string MSISDN, int regId, out string responseCode)
        //{
        //    NextPlansRenewal result = new NextPlansRenewal();

        //    using (WSCEntities db = new WSCEntities())
        //    {

        //        if (!string.IsNullOrEmpty(MSISDN))
        //            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;

        //        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
        //        if (bookednumber == null)
        //        {
        //            responseCode = "-2";
        //            return new NextPlansRenewal();
        //        }
        //        using (GetPlansV4.PlanServices.PlanServicesClient client = new GetPlansV4.PlanServices.PlanServicesClient())
        //        {
        //            NextRenewalDetails nextrenewaldetails;
        //            responseCode = "1000";
        //            ResultCode Result = client.GetNextRenewalDetails(MSISDN, out nextrenewaldetails);
        //            responseCode = Result.ErrorCode;
        //            bool islastrenewalfailed = nextrenewaldetails.LastRenewalStatus == RenewalStatus.Failed || nextrenewaldetails.LastRenewalStatus == RenewalStatus.FailedAndOfflinePaymentNotSupported ? true : false;
        //            bool isLastPaymentFailedDueToNonRecurringCard = nextrenewaldetails.LastRenewalStatus == RenewalStatus.FailedAndOfflinePaymentNotSupported ? true : false; ;
        //            bool IsPlanPaused = nextrenewaldetails.CurrentPlansStatus == PlansStatus.Hibernated ? true : false;
        //            if (Result.ResultStatus == ResultCodeStatus.Success)
        //            {

        //                result.Date = String.Format("{0:dd-MM-yyyy hh:mm:ss}", Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToUniversalTime().ToString()));
        //                result.IsLastRenewalFailed = IsPlanPaused ? false : islastrenewalfailed;
        //                result.isLastPaymentFailedDueToNonRecurringCard = IsPlanPaused ? false : isLastPaymentFailedDueToNonRecurringCard;
        //                result.IsPlanPaused = IsPlanPaused;
        //                result.RenewalPaymentPending = GetPendingPayments((int)eServiceTypes.RetryRenewal,regId);
        //                return result;
        //            }
        //            else
        //            {
        //                result.Date = String.Format("{0:dd-MM-yyyy hh:mm:ss}", Convert.ToDateTime("2017-02-01 12:00:00 AM"));
        //                result.IsLastRenewalFailed = IsPlanPaused == true ? false : islastrenewalfailed;
        //                result.IsPlanPaused = IsPlanPaused;
        //                responseCode = "000";
        //                if (Result.ErrorCode != "001")
        //                {
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewalDate", "ErrorCode=" + Result.ErrorCode + ",Message=" + Result.Message + ",MessageDetails=" + Result.MessageDetails);
        //                }
        //                return result;
        //            }
        //        }
        //    }
        //}
        /// <summary>
        /// Get Enabled Services
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        //public AvailablePlansResponse GetEnabledServices(string MSISDN, string serviceTypes , int regId,bool includeVanityPlan, out string responseCode)
        //{
        //    responseCode = "0";
        //    string phoneNumber = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    AvailablePlansResponse result = new AvailablePlansResponse();
        //    List<PurchasablePlan> plans = new List<PurchasablePlan>();
        //    List<int> RecommendedPlans = new List<int>();
        //    DateTime PlanRecommendationDate = DateTime.MinValue;
        //    SubscriptionRecommendedPlans subscriptionRecommendedPlans = null;
        //    ResultCode resultCode;
        //    ResultCode RecommendedPlansresultCode;
        //    List<Service> AvailableService = null;
        //    if (string.IsNullOrEmpty(serviceTypes) || serviceTypes.StartsWith(",") || !(Regex.Match(serviceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(serviceTypes.Trim(), @"([0-9]){1}$").Success))
        //    {
        //        responseCode = "-1";
        //        return result;
        //    }
        //    List<int> ListIDs = serviceTypes.ToIntegerList();
        //    if (ListIDs.Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA) || ListIDs.Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL))
        //    {
        //        ListIDs.Add((int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL);
        //        ListIDs.Add((int)LP.WSC.Core.Utilites.PlanType.DATA);

        //    }
        //    ListIDs = ListIDs.Distinct().ToList();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
        //        using (POPlanServices client = new POPlanServices())
        //        {
        //            MSISDN = string.Empty;
        //            Booked_Numbers bookedNumber = null;
        //            ReadCustomerResponse response;
        //            if (!db.Booked_Numbers.Any(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
        //                bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
        //            else
        //                bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                   
        //            if (regId != -1 && CommonUtilites.GetFlowStatusLight(regId, out response) != (int)FlowStatus.SIMActivated && bookedNumber !=null)
        //            {
        //                if (!string.IsNullOrEmpty(MSISDN))
        //                {
        //                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //                    resultCode = client.GetServices();
        //                }
        //                else
        //                {
        //                    resultCode = client.GetEnabledServices(ListIDs, bookedNumber.VanityLevelId.ToString(), out AvailableService);
        //                    responseCode = resultCode.ErrorCode;
        //                }
        //            }
        //            else if (regId != -1 && CommonUtilites.GetFlowStatusLight(regId, out response) == (int)FlowStatus.SIMActivated && bookedNumber != null)
        //            {
        //                resultCode = client.GetEnabledServices(ListIDs, PlanVanityIDs, out AvailableService);
        //                responseCode = resultCode.ErrorCode;
        //            }
        //            else
        //            {
        //                resultCode = client.GetEnabledServices(ListIDs, PlanVanityIDs, out AvailableService);
        //                responseCode = resultCode.ErrorCode;
        //            }

        //            if (db.Booked_Numbers.Any(p => p.BookedNumber == phoneNumber && p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit))
        //            {
        //                RecommendedPlansresultCode = client.GetSubscriptionRecommendedPlans(phoneNumber, out subscriptionRecommendedPlans);
        //                if (RecommendedPlansresultCode.ResultStatus == ResultCodeStatus.Success)
        //                {
        //                    if (subscriptionRecommendedPlans != null && subscriptionRecommendedPlans.RecommendedPlansIDs != null)
        //                    {
        //                        PlanRecommendationDate = subscriptionRecommendedPlans.PlanRecommendationDate;
        //                        RecommendedPlans = subscriptionRecommendedPlans.RecommendedPlansIDs.Select(p => p.RecommendedPlan).ToList();
        //                    }
        //                }
        //                else
        //                {
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-RecommendedPlans", "MSISDN=" + MSISDN + ",Code=" + RecommendedPlansresultCode.ErrorCode + ",Message=" + RecommendedPlansresultCode.Message + ",MessageDetails=" + RecommendedPlansresultCode.MessageDetails);
        //                }
        //            }
        //        }
        //        if (resultCode.ResultStatus == ResultCodeStatus.Success)
        //        {
        //            if (!includeVanityPlan)
        //            {
        //                List<GetPlansV4.PlanServices.Service> lstExcludedVanityPlans = AvailableService.Where(p => ServiceIdToExcludedPlanVanityIDs.Any(c => c == p.Id)).ToList();
        //                lstExcludedVanityPlans.ForEach(p => AvailableService.Remove(p));
        //            }

        //            if (serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA) && !serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL))
        //            {
        //                AvailableService = AvailableService.Where(p => !p.IsSocial).ToList();
        //            }
        //            if (!serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA) && serviceTypes.ToIntegerList().Any(p => p == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL))
        //            {
        //                AvailableService = AvailableService.Where(p => p.ServiceTypeId != eServiceType.DATA || p.IsSocial).ToList();
        //            }

        //            foreach (Service service in AvailableService)
        //            {
        //                double orignalSize = 0;
        //                string orignalUnit = string.Empty;
        //                if ((int)service.ServiceTypeId == (int)LP.WSC.Core.Utilites.PlanType.DATA)
        //                {
        //                    orignalSize = GetSizeType(service.InitialValue).Size;
        //                    orignalUnit = GetSizeType(service.InitialValue).Type;
        //                }

        //                PurchasablePlan purchasablePlan = new PurchasablePlan();
        //                purchasablePlan.ID = service.Id;
        //                purchasablePlan.Name = service.ServiceNameEn;
        //                purchasablePlan.Price = (float)service.Cost;
        //                purchasablePlan.Type = service.IsSocial ? plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name : (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
        //                purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.MeasurementUnit) : orignalUnit;
        //                purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
        //                purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
        //                if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
        //                {
        //                    purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
        //                    purchasablePlan.Unit = "milliseconds";
        //                }
        //                //if (service.InitialValue == 0 && service.Cost == 0)
        //                //{
        //                //    purchasablePlan.ID = -1;
        //                //}
        //                plans.Add(purchasablePlan);
        //            }
        //            if (PlanRecommendationDate != DateTime.MinValue)
        //            {
        //                if (PlanRecommendationDate.AddDays(ShowRecommendedPlansInDays) > DateTime.Now)
        //                {
        //                    result.RecommendedPlans = RecommendedPlans;
        //                }
        //            }
        //            int code = 0;
        //            result.UpSellingBooster = GetUpSellingBooster(MSISDN, out code);
        //        }
        //        else
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAvailableServices", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //        }
        //        result.AvailablePlans = plans;
        //        return result;
        //    }
        //}
        ///// <summary>
        ///// Get Available All Plans
        ///// </summary>
        ///// <param name="MSISDN"></param>
        ///// <param name="serviceTypes"></param>
        ///// <param name="responseCode"></param>
        ///// <returns></returns>
        //public AvailablePlansResponse GetAvailableAllPlans(string MSISDN,string planVanity, string serviceTypes, out string responseCode)
        //{
        //    responseCode = "0";
        //    AvailablePlansResponse result = new AvailablePlansResponse();
        //    List<PurchasablePlan> plans = new List<PurchasablePlan>();
        //    ResultCode resultCode;
        //    List<GetPlansV4.PlanServices.Service> AvailableService = null;
        //    if (string.IsNullOrEmpty(serviceTypes) || serviceTypes.StartsWith(",") || !(Regex.Match(serviceTypes.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(serviceTypes.Trim(), @"([0-9]){1}$").Success))
        //    {
        //        responseCode = "-1";
        //        return result;
        //    }
        //    List<int> ListIDs = serviceTypes.ToIntegerList();
        //    ListIDs = ListIDs.Distinct().ToList();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p => ListIDs.Contains(p.ID)).ToList();
        //        using (GetPlansV4.PlanServices.PlanServicesClient client = new GetPlansV4.PlanServices.PlanServicesClient())
        //        {
        //            MSISDN = string.Empty;
        //            if (!string.IsNullOrEmpty(MSISDN))
        //            {
        //                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //                resultCode = client.GetAvailableServices(ListIDs, planVanity, out AvailableService);
        //            }
        //            else
        //            {
        //                resultCode = client.GetAvailableServices(ListIDs, planVanity, out AvailableService);
        //                responseCode = resultCode.ErrorCode;
        //            }
        //        }
        //        if (resultCode.ResultStatus == ResultCodeStatus.Success)
        //        {
        //            foreach (GetPlansV4.PlanServices.Service service in AvailableService)
        //            {
        //                double orignalSize = 0;
        //                string orignalUnit = string.Empty;
        //                if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
        //                {
        //                    orignalSize = GetSizeType(service.InitialValue).Size;
        //                    orignalUnit = GetSizeType(service.InitialValue).Type;
        //                }

        //                PurchasablePlan purchasablePlan = new PurchasablePlan();
        //                purchasablePlan.ID = service.Id;
        //                purchasablePlan.Name = service.ServiceNameEn;
        //                purchasablePlan.Price = (float)service.Cost;
        //                purchasablePlan.Type = service.IsSocial ? plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name : (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();
        //                purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.MeasurementUnit) : orignalUnit;
        //                purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
        //                purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
        //                if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
        //                {
        //                    purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
        //                    purchasablePlan.Unit = "milliseconds";
        //                }
        //                if (service.InitialValue == 0 && service.Cost == 0 && service.EventID != 0)
        //                {
        //                    purchasablePlan.ID = -1;
        //                }
        //                plans.Add(purchasablePlan);
        //            }
        //        }
        //        else
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAvailableServices", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //        }
        //        result.AvailablePlans = plans;
        //        return result;
        //    }
        //}
        ///// <summary>
        ///// Get Packages Pricing
        ///// </summary>
        ///// <returns></returns>
        //public List<GetPlansV4.PlanServices.PackagePrice> GetPackagesPricing()
        //{
        //    using (GetPlansV4.PlanServices.PlanServicesClient client = new GetPlansV4.PlanServices.PlanServicesClient())
        //    {
        //        List<GetPlansV4.PlanServices.PackagePrice> packagePriceTables;
        //        ResultCode Result = client.GetPackagePrices(string.Empty, out packagePriceTables);
        //        if (Result.ResultStatus == ResultCodeStatus.Success)
        //        {
        //            return packagePriceTables;
        //        }
        //        return null;
        //    }
        //}
        ///// <summary>
        ///// Is Eligible For Doubling Data Offer
        ///// </summary>
        ///// <param name="MSISDN"></param>
        ///// <param name="regId"></param>
        ///// <param name="responseCode"></param>
        ///// <returns></returns>
        //public IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN, int regId, out string responseCode)
        //{

        //    bool isapplicable = false;
        //    bool isboosterApplicable = false;
        //    GetPlansV4.PlanServices.CustomerSubscription currents = null;
        //    IsEligibleForDoublingDataOffer DataOffer = new DataContract.GetPlans.IsEligibleForDoublingDataOffer();
        //    ResultCode resultCode = new ResultCode();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        if (!string.IsNullOrEmpty(MSISDN))
        //            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);

        //        if (bookednumber == null)
        //        {
        //            responseCode = "-2";
        //            return DataOffer;
        //        }
        //        using (GetPlansV4.PlanServices.PlanServicesClient client = new GetPlansV4.PlanServices.PlanServicesClient())
        //        {
        //            var task1 = System.Threading.Tasks.Task.Factory.StartNew(() =>
        //            {
        //                resultCode = client.IsApplicableForSignupDoubleData(MSISDN, out isapplicable, out isboosterApplicable);
        //            });
        //            var task2 = System.Threading.Tasks.Task.Factory.StartNew(() =>
        //            {
        //                client.GetSubscriptionPlans(MSISDN, out currents);
        //            });
        //            System.Threading.Tasks.Task.WaitAll(new System.Threading.Tasks.Task[] { task1, task2 });
        //            if (resultCode.ResultStatus == ResultCodeStatus.Success)
        //            {
        //                responseCode = resultCode.ErrorCode;
        //                DataOffer.IsEligible = isapplicable;
        //                DataOffer.IsLastRenewalWithDataDoubling = currents.CustomerServices.Any(x => x.IsBonus == true && x.ServiceType == GetPlansV4.PlanServices.eServiceType.DATA);
        //                DataOffer.IsEligibleForBoosterDataDoubling = isboosterApplicable;
        //                return DataOffer;
        //            }
        //            else
        //            {
        //                LP.WSC.Core.Logs.Logs.IntegrationError("IsEligibleForDoublingDataOffer", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //                responseCode = resultCode.ErrorCode;
        //                return DataOffer;
        //            }
        //        }
        //    }
        //}
        ///// <summary>
        ///// Get Current Plans
        ///// </summary>
        ///// <param name="MSISDN"></param>
        ///// <param name="regId"></param>
        ///// <param name="responseCode"></param>
        ///// <returns></returns>
        //public CurrentPlansResponse GetCurrentPlans(string MSISDN, int regId, out string responseCode)
        //{
        //    CurrentPlansResponse CurrentPlansResponseobj = new CurrentPlansResponse();
        //    List<SubscriptionPlan> SubscriptionPlansList = new List<SubscriptionPlan>();
        //    SubscriptionPlan subscriptionPlan = new SubscriptionPlan();
        //    List<SubscribedPlan> CurrentPlansObj = new List<SubscribedPlan>();
        //    SubscribedPlan SubscribedPlanObj = new SubscribedPlan();
        //    PurchasablePlan NextRenew = new PurchasablePlan();
        //    GetPlansV4.PricingServices.PlanPrice planPrice = null;
        //    ResultCode resultCode=new ResultCode();
        //    CustomerSubscription currents = null;
        //    List<int> IsChangeBaseList = new List<int>();
        //    List<int> terminatedlist = new List<int>();
        //    AvailablePlansResponse availableAllPlans = new AvailablePlansResponse();
        //    AvailablePlansResponse availableAllPlansVanity = new AvailablePlansResponse();
        //    bool IsChangeBase = false;
        //    bool IsPlanPaused = false;
        //    string Code=string.Empty;
        //    try
        //    {
        //        using (GetPlansV4.PlanServices.PlanServicesClient client = new GetPlansV4.PlanServices.PlanServicesClient())
        //        {
        //            if (!string.IsNullOrWhiteSpace(MSISDN))
        //            {
        //                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //                Parallel.Invoke(() =>
        //                {
        //                    availableAllPlans = GetAvailableAllPlans(MSISDN, "1", ServiceTypeID, out Code);

        //                },
        //                () =>
        //                {
        //                    resultCode = client.GetSubscriptionPlans(MSISDN, out currents);
        //                });
        //                responseCode = resultCode.ErrorCode;
        //            }
        //            else
        //            {
        //                responseCode = "-1";
        //                return new CurrentPlansResponse();
        //            }
        //        }
        //        if (resultCode.ResultStatus == ResultCodeStatus.Success)
        //        {
        //            using (WSCEntities db = new WSCEntities())
        //            {
        //                List<CustomerService> CustomerServices = new List<CustomerService>();
        //                 Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
        //                if (bookedNumber != null && bookedNumber.VanityLevelId >= (int)VanityLevelId.Bronze)
        //                {

        //                    availableAllPlansVanity = GetAvailableAllPlans(MSISDN, bookedNumber.VanityLevelId.ToString(), ServiceTypeID, out Code);
        //                    List<int> currentsListIDs = currents.CustomerServices.Where(x => !x.IsBonus && !x.IsBooster).Select(x => x.CurrentServiceID).ToList();
        //                    List<int> plansVanityListIDs = availableAllPlansVanity.AvailablePlans.Select(x => x.ID).ToList();
        //                    if (!currentsListIDs.Except(plansVanityListIDs).Any())
        //                        CurrentPlansResponseobj.PlanVanity = (int)bookedNumber.VanityLevelId;
        //                    else
        //                        CurrentPlansResponseobj.PlanVanity = (int)VanityLevelId.Free;
        //                }
        //                else
        //                {
        //                    CurrentPlansResponseobj.PlanVanity = (int)VanityLevelId.Free;
        //                }
        //                var plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).ToList();
        //                IsPlanPaused = currents.IsHibernateRequested;

        //                if (currents.FUPDetails != null)
        //                {
        //                    CurrentPlansResponseobj.IsLimitedSpeed = currents.FUPDetails.IsFUPUsageStarted;
        //                    CurrentPlansResponseobj.LimitedSpeedBalance = Convert.ToInt32(currents.FUPDetails.FUPBalance);
        //                }
        //                CurrentPlansResponseobj.AutoResumePlanDate = currents.AutomaticResumePlanDate != null ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(currents.AutomaticResumePlanDate?.ToString())) : null;
        //                CurrentPlansResponseobj.PlanPauseStartDate = currents.HibernateStartDate != null ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(currents.HibernateStartDate?.ToString())) : null;
        //                foreach (var current in currents.CustomerServices)
        //                {
        //                    if (current.IsSocial)
        //                        current.LocalPlanType = LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL;
        //                    CustomerServices.Add(current);
        //                }
        //                foreach (var planType in plantypes)
        //                {

        //                    var currentplan = CustomerServices.OrderByDescending(x => x.IsBooster).Where(x => x.LocalPlanType == (LP.WSC.Core.Utilites.PlanType)planType.ID).ToList();
        //                    foreach (var subscription in currentplan)
        //                    {
        //                        double Remaining = subscription.RemainingBalance;
        //                        string RemainingUnit = string.Empty;
        //                        double orignalSize = subscription.InitialBalance;
        //                        string orignalUnit = string.Empty;
        //                        if (subscription.ServiceStatus == GetPlansV4.PlanServices.eCustomerPlanSubscriptionStatus.TERMINATED || subscription.ServiceStatus == GetPlansV4.PlanServices.eCustomerPlanSubscriptionStatus.FAILED_TO_RESUME)
        //                            terminatedlist.Add(subscription.CurrentServiceID);
        //                        if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
        //                        {
        //                            Remaining = ConvertMillisecondsToMinutes(subscription.RemainingBalance);
        //                            RemainingUnit = "milliseconds";
        //                        }
        //                        if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL)
        //                        {
        //                            Remaining = GetSizeType(subscription.RemainingBalance).Size;
        //                            RemainingUnit = GetSizeType(subscription.RemainingBalance).Type;
        //                            orignalSize = GetSizeType(subscription.InitialBalance).Size;
        //                            orignalUnit = GetSizeType(subscription.InitialBalance).Type;
        //                        }
        //                        if ((int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
        //                        {
        //                            orignalSize = ConvertMillisecondsToMinutes(subscription.InitialBalance);
        //                        }

        //                        if (subscription.ServiceStatus == GetPlansV4.PlanServices.eCustomerPlanSubscriptionStatus.ACTIVE)
        //                        {
        //                            if (subscription.IsBonus || subscription.IsBooster)
        //                            {
        //                                IsChangeBase = false;
        //                            }
        //                            else
        //                            {
        //                                IsChangeBase = true;
        //                                IsChangeBaseList.Add(subscription.CurrentServiceID);
        //                            }
        //                        }
        //                        CurrentPlansObj.Add(new SubscribedPlan
        //                        {
        //                            ID = subscription.CurrentServiceID,
        //                            SubscriptionID = subscription.Id,
        //                            Name = subscription.ServiceNameEn,
        //                            Remaining = Remaining,
        //                            Type = planType.Name,
        //                            Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit,
        //                            RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? subscription.MeasurementUnit.ToString() : RemainingUnit,
        //                            Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString(),
        //                            Value = string.IsNullOrEmpty(orignalSize.ToString()) ? subscription.InitialBalance : orignalSize,
        //                            Price = (float)subscription.ServiceCost,
        //                            ExpiryDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(subscription.ExpiresOn.ToUniversalTime().ToString())),
        //                            IsChangeBase = (IsPlanPaused == true || subscription.ServiceStatus == GetPlansV4.PlanServices.eCustomerPlanSubscriptionStatus.FAILED_TO_RESUME) ? true : IsChangeBase,
        //                            isBooster = subscription.IsBooster
        //                        }
        //                        );
        //                        if (IsChangeBase)
        //                        {
        //                            subscriptionPlan.IsNextRenewalPlanSameToCurrent = subscription.IsNextRenewalPlanSameCurrentPlan;
        //                        }
        //                        subscriptionPlan.ServiceType = planType.Name;
        //                        if (IsChangeBase)
        //                        {


        //                            if (subscription.ServiceStatus == GetPlansV4.PlanServices.eCustomerPlanSubscriptionStatus.ACTIVE && subscription.IsBooster == false && subscription.IsBooster == false)
        //                            {
        //                                subscriptionPlan.NextRenew = new PurchasablePlan();
        //                                subscriptionPlan.NextRenew.SubscriptionID = subscription.Id;
        //                                if (subscription.CurrentServiceID != subscription.FutureServiceID)
        //                                {
        //                                    subscriptionPlan.NextRenew.ID = subscription.FutureServiceID;
        //                                    var AvailablePlans = availableAllPlans.AvailablePlans.First(p => p.ID == subscription.FutureServiceID);
        //                                    subscriptionPlan.NextRenew.Name = AvailablePlans.Name;
        //                                    subscriptionPlan.NextRenew.Price = (float)AvailablePlans.Price;
        //                                    subscriptionPlan.NextRenew.Type = AvailablePlans.Type;
        //                                    subscriptionPlan.NextRenew.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString();
        //                                    subscriptionPlan.NextRenew.Value = AvailablePlans.Value;
        //                                    subscriptionPlan.NextRenew.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
        //                                    subscriptionPlan.NextRenew.IsChangeBase = false;
        //                                }
        //                                else
        //                                {
        //                                    subscriptionPlan.NextRenew.ID = subscription.CurrentServiceID;
        //                                    subscriptionPlan.NextRenew.Name = subscription.ServiceNameEn;
        //                                    subscriptionPlan.NextRenew.Price = (float)subscription.ServiceCost;
        //                                    subscriptionPlan.NextRenew.Type = planType.Name;
        //                                    subscriptionPlan.NextRenew.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString();
        //                                    subscriptionPlan.NextRenew.Value = string.IsNullOrEmpty(orignalUnit) ? subscription.InitialBalance : orignalSize;
        //                                    subscriptionPlan.NextRenew.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
        //                                    subscriptionPlan.NextRenew.IsChangeBase = IsChangeBase;
        //                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
        //                                    {
        //                                        subscriptionPlan.NextRenew.Value = ConvertMillisecondsToMinutes(subscription.InitialBalance);
        //                                    }
        //                                }
        //                            }


        //                        }
        //                        else
        //                        {
        //                            if (currents.IsHibernateRequested || subscriptionPlan?.NextRenew == null)
        //                                subscriptionPlan.NextRenew = new PurchasablePlan();
        //                        }


        //                    }
        //                    if (CurrentPlansObj.Count > 0)
        //                    {
        //                        subscriptionPlan.CurrentPlans = CurrentPlansObj;
        //                        SubscriptionPlansList.Add(subscriptionPlan);
        //                        CurrentPlansObj = new List<SubscribedPlan>();
        //                        subscriptionPlan = new SubscriptionPlan();

        //                    }


        //                }

        //            }
        //        }
        //        else
        //        {
        //            if (resultCode.ErrorCode != "001")
        //            {
        //                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptions", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //            }
        //        }

        //        var plan = currents.CustomerServices.Where(x => x.IsBooster == false && x.IsBonus == false && x.ServiceStatus == eCustomerPlanSubscriptionStatus.ACTIVE && x.InitialBalance != 0 && (x.ServiceType == eServiceType.DATA || x.ServiceType == eServiceType.VOICE_INT || x.ServiceType == eServiceType.VOICE_LCL)).ToList();
        //        //SubscriptionPlansList.Add(GetDataSocialPlan(currents));
        //        using (GetPlansV4.PricingServices.PricingServiceClient client = new GetPlansV4.PricingServices.PricingServiceClient())
        //        {
        //            if (IsChangeBaseList.Count() == 0)
        //                IsChangeBaseList = terminatedlist;
        //            var price = client.GetPlanPrice(IsChangeBaseList, null, out planPrice);
        //            if (price.ErrorCode == "000")
        //            {
        //                CurrentPlansResponseobj.PackagePrice = planPrice.NetCost;
        //            }
        //            else
        //            {
        //                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice-in-GetCurrentPlans", "MSISDN=" + MSISDN + ",Code=" + price.ErrorCode + ",Message=" + price.Message + ",MessageDetails=" + price.MessageDetails);
        //            }
        //        }

        //        CurrentPlansResponseobj.SubscriptionPlans = SubscriptionPlansList;
        //        responseCode = resultCode.ErrorCode;
        //        CurrentPlansResponseobj.IsPlanPaused = IsPlanPaused;
        //        return CurrentPlansResponseobj;
        //    }
        //    catch (Exception ex)
        //    {
        //        LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice-in-GetCurrentPlans", "MSISDN=" + MSISDN + ",ex=" + ex);
        //        responseCode = "000";
        //        return CurrentPlansResponseobj;
        //    }
        //}
        //private SubscriptionPlan GetDataSocialPlan(CustomerSubscription socialPlan)
        //{
        //    SubscriptionPlan subscriptionplan = new SubscriptionPlan();
        //    subscriptionplan = new SubscriptionPlan
        //    {
        //        CurrentPlans = new List<SubscribedPlan>()
        //       {
        //           new SubscribedPlan()
        //           {
        //            IsChangeBase =true,
        //            Name = "QOS_DataBundle_0.25GB",
        //            Type= "DATA-SOCIAL",
        //            Unit = "bytes",
        //            Value = 2684,
        //            ID = 181,
        //            Price = 5,
        //            SubscriptionID = 5636,
        //            Validity = "7/4/2017 1:20:04 PM",
        //            ExpiryDate = "04-07-2017 09:20:04",
        //            Region=new Region(),
        //            Remaining = 0,
        //            RemainingUnit = "bytes",
        //            isBooster = false
        //           }
        //           ,
        //            new SubscribedPlan()
        //           {
        //            IsChangeBase =false,
        //            Name = "QOS_DataBundle_0.25GB",
        //            Type= "DATA-SOCIAL",
        //            Unit = "bytes",
        //            Value = 268435456,
        //            ID = 180,
        //            Price = 5,
        //            SubscriptionID = 5636,
        //            Validity = "7/4/2017 1:20:04 PM",
        //            ExpiryDate = "04-07-2017 09:20:04",
        //            Region=new Region(),
        //            Remaining = 268435456,
        //            RemainingUnit = "bytes",
        //            isBooster = true
        //           }
        //       },

        //        IsNextRenewalPlanSameToCurrent = true,
        //        NextRenew = new PurchasablePlan()
        //        {
        //            IsChangeBase = true,
        //            Name = "QOS_DataBundle_0.25GB",
        //            Type = "DATA-SOCIAL",
        //            Unit = "bytes",
        //            Value = 2684,
        //            ID = 181,
        //            Price = 5,
        //            SubscriptionID = 5636,
        //            Validity = "7/4/2017 1:20:04 PM",

        //        },
        //        ServiceType = "DATA-SOCIAL"

        //    };
        //    return subscriptionplan;
        //}
        ///// <summary>
        ///// Get Activated Number
        ///// </summary>
        ///// <param name="regId"></param>
        ///// <returns></returns>
        //private string GetActivatedNumber(int regId)
        //{
        //    string activatednumber = string.Empty;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
        //        if (bookednumber != null)
        //        {
        //            activatednumber = bookednumber.BookedNumber;
        //        }
        //    }
        //    return activatednumber;
        //}
        //#region---------UnitMaping-------------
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
        //#endregion------------------------------
        //public PurchasablePlan GetUpSellingBooster(string MSISDN, out int code)
        //{
        //    PurchasablePlan plan = null;
        //    List<PlanServices.Service> Service = new List<PlanServices.Service>();
        //    PlanServices.ResultCode resultCode;
        //    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
        //        using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
        //        {
        //            resultCode = Client.GetBoostersById(MSISDN, UpSellingBoosterIds.ToList(), out Service);
        //        }
        //        if (resultCode.ResultStatus == PlanServices.ResultCodeStatus.Success)
        //        {

        //            PlanServices.Service service = Service.FirstOrDefault(p => UpSellingBoosterIds.Contains(p.Id));
        //            if (service != null)
        //            {
        //                plan = new PurchasablePlan()
        //                {
        //                    ID = service.Id,
        //                    Name = service.ServiceNameEn,
        //                    Price = (int)service.Cost,
        //                    Type = service.IsSocial ? plantypes.FirstOrDefault(p => p.ID == (int)Core.Utilites.PlanType.DATA_SOCIAL).Name : ((int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString()),
        //                    Unit = UnitMaping(service.MeasurementUnit),
        //                    Validity = service.DurationInDays.ToString(),
        //                    Value = GetSizeType(service.InitialValue).Size
        //                };
        //            }
        //            code = 0;
        //            return plan;
        //        }
        //        else
        //        {
        //            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetBoosters", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
        //            code = -1;
        //            return plan;
        //        }
        //    }
        //}
        //public bool GetPendingPayments(int serviceType,int regId)
        //{
        //    PaymentsManagement paymentsmanagement = new PaymentsManagement();
        //    return paymentsmanagement.CheckPendingPayments(serviceType, regId, false);
        //}
    }

}
//namespace LP.WSC.Micro.GetPlansV4.PlanServices
//{
//    public partial class CustomerService
//    {
//        private int _localPlanType = 0;
//        public LP.WSC.Core.Utilites.PlanType LocalPlanType
//        {
//            get
//            {
//                if (_localPlanType == 0)
//                {
//                    return (Core.Utilites.PlanType)ServiceType;// (Core.Utilites.PlanType)this.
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
