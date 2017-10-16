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
using LP.WSC.Micro.GetPlansV3.PlanServices;

namespace LP.WSC.Micro.GetPlansV3
{
    public class GetPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string Validity = ConfigurationManager.AppSettings.Get("Validity");
        private string ServiceType = ConfigurationManager.AppSettings.Get("ServiceType");
        private string IsLastRenewalFailed = ConfigurationManager.AppSettings.Get("IsLastRenewalFailed");
        private string IsEligibleOffer = ConfigurationManager.AppSettings.Get("IsEligibleOffer");
        private List<int> ServiceIdToExcluded = ConfigurationManager.AppSettings.Get("ServiceIdToExcluded").Split(',').Select(Int32.Parse).ToList();
        public CurrentPlansResponse GetCurrentPlans(string MSISDN, out string responseCode)
        {
            responseCode = "0";
            CurrentPlansResponse result = new CurrentPlansResponse();
            List<SubscriptionPlan> SubscriptionPlansList = new List<SubscriptionPlan>();
            SubscriptionPlan SubscriptionPlans = new SubscriptionPlan();
            List<SubscribedPlan> CurrentPlans = new List<SubscribedPlan>();
            List<GetPlansV3.PlanServices.CustomerService> currents = null;
            GetPlansV3.PricingServices.PlanPrice planPrice = null;
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            bool IsChangeBase = false;
            using (GetPlansV3.PlanServices.PlanServicesClient client = new GetPlansV3.PlanServices.PlanServicesClient())
            {
                if (!string.IsNullOrWhiteSpace(MSISDN))
                {
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    resultCode = client.GetCustomerSubscriptions(MSISDN, out currents);
                    responseCode = resultCode.ErrorCode;
                }
                else
                {
                    responseCode = "-1";
                    return new CurrentPlansResponse();
                }
            }
            if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    var PlanType = db.PlanType.ToList();
                    foreach (LP.WSC.DataAccess.PlanType planType in PlanType)
                    {
                        List<GetPlansV3.PlanServices.CustomerService> plans = currents.Where(p => (int)p.ServiceType == planType.ID).ToList();
                        foreach (GetPlansV3.PlanServices.CustomerService subscription in plans)
                        {
                            SubscriptionPlan subscriptionPlan = new SubscriptionPlan();
                            subscriptionPlan.CurrentPlans = new List<SubscribedPlan>();
                            subscriptionPlan.NextRenew = null;
                            double Remaining = subscription.RemainingBalance;
                            string RemainingUnit = string.Empty;
                            double orignalSize = subscription.InitialBalance;
                            string orignalUnit = string.Empty;
                            if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                            {
                                Remaining = ConvertMillisecondsToMinutes(subscription.RemainingBalance);
                                RemainingUnit = "sec";
                            }
                            if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA)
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

                            if (subscription.ServiceStatus == GetPlansV3.PlanServices.eCustomerPlanSubscriptionStatus.ACTIVE)
                            {
                                if (subscription.IsBonus || subscription.IsBooster)
                                {
                                    IsChangeBase = false;
                                }
                                else
                                {
                                    IsChangeBase = true;
                                }
                            }

                            subscriptionPlan.CurrentPlans.Add(new SubscribedPlan()
                            {
                                ID = subscription.CurrentServiceID,
                                SubscriptionID = subscription.Id,
                                Name = subscription.ServiceNameEn,
                                Remaining = Remaining,
                                Type = planType.Name,
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit,
                                RemainingUnit = string.IsNullOrEmpty(RemainingUnit) ? subscription.MeasurementUnit.ToString() : RemainingUnit,
                                Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString(),
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? subscription.InitialBalance : orignalSize,
                                Price = (float)subscription.ServiceCost,
                                ExpiryDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(subscription.ExpiresOn.ToUniversalTime().ToString())),
                                IsChangeBase = IsChangeBase,
                                isBooster = subscription.IsBooster


                            });
                            subscriptionPlan.ServiceType = planType.Name;
                            subscriptionPlan.IsNextRenewalPlanSameToCurrent = subscription.IsNextRenewalPlanSameCurrentPlan;
                            if (subscription.ServiceStatus == GetPlansV3.PlanServices.eCustomerPlanSubscriptionStatus.ACTIVE)
                            {
                                subscriptionPlan.NextRenew = new PurchasablePlan();
                                subscriptionPlan.NextRenew.SubscriptionID = subscription.Id;
                                if (subscription.CurrentServiceID != subscription.FutureServiceID)
                                {
                                    subscriptionPlan.NextRenew.ID = subscription.FutureServiceID;
                                    var AvailablePlans = GetAvailableAllPlans(MSISDN, "1,2,3,4,5,6,7,8,9", out responseCode).AvailablePlans.First(p => p.ID == subscription.FutureServiceID);
                                    subscriptionPlan.NextRenew.Name = AvailablePlans.Name;
                                    subscriptionPlan.NextRenew.Price = (float)AvailablePlans.Price;
                                    subscriptionPlan.NextRenew.Type = AvailablePlans.Type;
                                    subscriptionPlan.NextRenew.Validity = subscription.ExpiresOn.Year == 9999 ? Validity : subscription.ExpiresOn.ToString();
                                    subscriptionPlan.NextRenew.Value = AvailablePlans.Value;
                                    subscriptionPlan.NextRenew.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(subscription.MeasurementUnit) : orignalUnit;
                                    subscriptionPlan.NextRenew.IsChangeBase = false;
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
                                    if (planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || planType.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                                    {
                                        subscriptionPlan.NextRenew.Value = ConvertMillisecondsToMinutes(subscription.InitialBalance);
                                    }
                                }
                            }
                            SubscriptionPlansList.Add(subscriptionPlan);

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

            var plan = currents.Where(x => x.IsBooster == false && x.IsBonus == false && x.ServiceStatus == eCustomerPlanSubscriptionStatus.ACTIVE && x.InitialBalance != 0 &&( x.ServiceType==eServiceType.DATA || x.ServiceType == eServiceType.VOICE_INT || x.ServiceType == eServiceType.VOICE_LCL)).ToList();
            using (GetPlansV3.PricingServices.PricingServiceClient client = new GetPlansV3.PricingServices.PricingServiceClient())
            {
                var price = client.GetPlanPrice(plan.Select(x => x.CurrentServiceID).ToList(), null,out planPrice);
                result.PackagePrice = planPrice.NetCost;
            }
             result.SubscriptionPlans = SubscriptionPlansList;
            return result;
        }

        public CurrentPlansResponse GetCurrentPlansFilter(string MSISDN, int regId, out string responseCode)
        {
            string Code;
            CurrentPlansResponse CurrentPlansResponseobj = new CurrentPlansResponse();
            CurrentPlansResponse CurrentPlansResponseobj1 = new CurrentPlansResponse();
            List<SubscriptionPlan> SubscriptionPlansObj = new List<SubscriptionPlan>();
            SubscriptionPlan SubscriptionPlanObj = new SubscriptionPlan();
            List<SubscribedPlan> CurrentPlansObj = new List<SubscribedPlan>();
            SubscribedPlan SubscribedPlanObj = new SubscribedPlan();
            PurchasablePlan NextRenew = new PurchasablePlan();


            using (WSCEntities db = new WSCEntities())
            {


                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    responseCode = "-2";
                    return CurrentPlansResponseobj1;
                }

                CurrentPlansResponseobj = GetCurrentPlans(MSISDN, out Code);
                List<string> plantypes = db.PlanType.Where(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Select(x => x.Name).ToList();

                foreach (var item in plantypes)
                {
                    var plan = CurrentPlansResponseobj.SubscriptionPlans.Where(x => x.ServiceType == item).ToList();
                    if (plan.Count > 0)
                    {
                        foreach (var plan_item in plan)
                        {

                            foreach (var current_item in plan_item.CurrentPlans)
                            {

                                SubscribedPlanObj = new SubscribedPlan()
                                {
                                    ID = current_item.ID,
                                    ExpiryDate = current_item.ExpiryDate,
                                    Name = current_item.Name,
                                    Price = current_item.Price,
                                    Region = current_item.Region,
                                    Remaining = current_item.Remaining,
                                    RemainingUnit = current_item.RemainingUnit,
                                    SubscriptionID = current_item.SubscriptionID,
                                    Type = current_item.Type,
                                    Unit = current_item.Unit,
                                    Validity = current_item.Validity,
                                    Value = current_item.Value,
                                    IsChangeBase = current_item.isBooster ? false : current_item.IsChangeBase,
                                    isBooster = current_item.isBooster


                                };

                                CurrentPlansObj.Add(SubscribedPlanObj);

                            }

                            SubscriptionPlanObj = new SubscriptionPlan()
                            {
                                CurrentPlans = CurrentPlansObj,
                                ServiceType = plan_item.ServiceType,
                                IsNextRenewalPlanSameToCurrent = plan_item.IsNextRenewalPlanSameToCurrent,


                            };

                            if (plan_item.NextRenew != null)
                            {
                                NextRenew = plan_item.NextRenew;
                            }


                        }
                        SubscriptionPlanObj.NextRenew = NextRenew.ID == 0 ? null : NextRenew;
                        SubscriptionPlansObj.Add(SubscriptionPlanObj);
                        NextRenew = new PurchasablePlan();
                        CurrentPlansObj = new List<SubscribedPlan>();
                    }

                }
                CurrentPlansResponseobj1.SubscriptionPlans = SubscriptionPlansObj;
                CurrentPlansResponseobj1.PackagePrice = CurrentPlansResponseobj.PackagePrice;
                CurrentPlansResponseobj1.Response = CurrentPlansResponseobj.Response;
                responseCode = Code;
                return CurrentPlansResponseobj1;
            }
        }

        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(System.Math.Floor(TimeSpan.FromMilliseconds(milliseconds).TotalSeconds));
        }

        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            string size = "0 Bytes";
            size = String.Format("{0:000.00}", byteCount / 1048576.0) + " MB";
            data.Size = Convert.ToDouble(String.Format("{0:000.00}", byteCount / 1048576.0));
            data.Type = "MB";
            return data;
        }

        private string UnitMaping(GetPlansV3.PlanServices.eMeasurementUnit unit)
        {
            if (unit == GetPlansV3.PlanServices.eMeasurementUnit.MilliSeconds)
            {
                return "sec";
            }
            else if (unit == GetPlansV3.PlanServices.eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == GetPlansV3.PlanServices.eMeasurementUnit.BYTES)
            {
                return "BYTES";
            }
            return string.Empty;
        }

        public PackagePriceResponse GetPackagePrice(string subscriptionTypeIDs, string MSISDN, out int responseCode)
        {
            PackagePriceResponse result = new PackagePriceResponse();
            if (string.IsNullOrEmpty(subscriptionTypeIDs) || subscriptionTypeIDs.StartsWith(",") || !(Regex.Match(subscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(subscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = -1;
                return result;
            }
            List<int> ListIDs = subscriptionTypeIDs.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            GetPlansV3.PricingServices.PlanPrice planPrice = null;
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                using (GetPlansV3.PricingServices.PricingServiceClient client = new GetPlansV3.PricingServices.PricingServiceClient())
                {
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                    }
                    string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;

                    if (free_balance_flag == "True")
                    {
                        resultCode = client.GetPlanPrice(ListIDs, int.Parse(DiscountIdfreebalance), out planPrice);
                    }
                    else
                    {
                        resultCode = client.GetPlanPrice(ListIDs, null, out planPrice);
                    }
                }
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    result.OriginalPrice = (float)planPrice.TotalCost;
                    result.DiscountPercentage = (float)planPrice.DiscountPercent;
                    result.DiscountedPrice = (float)planPrice.NetCost;
                    result.DiscountValue = (float)planPrice.DiscountAmount;
                    responseCode = 0;
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice", "MSISDN=" + MSISDN + ",subscriptionTypeIDs=" + subscriptionTypeIDs + ", Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                    responseCode = -2;
                }
            }
            return result;

        }

        public PurchasablePlan getOplan(string type, string Unit)
        {
            PurchasablePlan Plan1 = new PurchasablePlan() { ID = -1, Name = "0", Price = 0, Type = type, Unit = Unit, Validity = "0", Value = 0 };
            return Plan1;
        }

        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes, out string responseCode)
        {

            responseCode = "0";
            AvailablePlansWithBundlesResponse result = new AvailablePlansWithBundlesResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            List<GetPlansV3.PlanServices.Service> AvailableService = null;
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
                using (GetPlansV3.PlanServices.PlanServicesClient client = new GetPlansV3.PlanServices.PlanServicesClient())
                {
                    MSISDN = string.Empty;
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        resultCode = client.GetAvailableServicesForExistingCustomer(MSISDN, ListIDs, out AvailableService);
                    }
                    else
                    {
                        resultCode = client.GetAvailableServices(ListIDs, out AvailableService);
                        responseCode = resultCode.ErrorCode;
                    }
                }
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    List<GetPlansV3.PlanServices.Service> lstExcludedPlans = AvailableService.Where(p => ServiceIdToExcluded.Any(c => c == p.Id)).ToList();
                    lstExcludedPlans.ForEach(p => AvailableService.Remove(p));

                    foreach (GetPlansV3.PlanServices.Service service in AvailableService)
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
                        purchasablePlan.Name = service.ServiceNameEn;
                        purchasablePlan.Price = (float)service.Cost;
                        purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.MeasurementUnit) : orignalUnit;
                        purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "sec";
                        }
                        //if (service.InitialValue == 0 && service.Cost == 0)
                        //{
                        //    purchasablePlan.ID = -1;
                        //}
                        plans.Add(purchasablePlan);
                    }
                    int RegId = -1;
                    string DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                    Registration registrationTbl = null;
                    if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                    {
                        RegId = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                        registrationTbl = db.Registration.FirstOrDefault(x => x.ID == RegId);
                    }
                    else
                    {
                        registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID);
                    }
                    if (registrationTbl != null)
                    {
                        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == registrationTbl.ID && p.BookingExpiryDate > DateTime.Now && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                        if (number != null)
                        {
                            HttpClientContext.Add("BookingCode", number.NumberBookingCode);
                            HttpClientContext.Add("BookedNumber", number.BookedNumber);
                        }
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

        public List<Bundle> GetBundles()
        {
            var ListServiceType = ServiceType.ToStringList();
            List<GetPlansV3.PlanServices.PredefinedPlan> PredefinedPlanService = null;
            List<Bundle> Bundles = new List<Bundle>();
            var ListPlans = new List<Plans>();
            var Plans = new Plans();
            Bundle Bundle = new Bundle();
            string response;
            using (GetPlansV3.PlanServices.PlanServicesClient client = new GetPlansV3.PlanServices.PlanServicesClient())
            {
                var resultCode = client.GetAvailablePredefinedPlans(null, null, out PredefinedPlanService);
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    foreach (var item in PredefinedPlanService)
                    {
                        Bundle.Name = item.PredefinedPlanNameEn;
                        foreach (var plan in item.ServiceList)
                        {
                            var AvailablePlans = GetEnabledServices(null, "1,2,3,4,5,6,7,8,9", out response).AvailablePlans.First(p => p.Name == plan.ServiceNameEn);

                            Plans = new Plans
                            {
                                ID = AvailablePlans.ID,
                                Type = AvailablePlans.Type
                            };
                            ListPlans.Add(Plans);
                        }
                        foreach (var type in ListServiceType)
                        {
                            if (!ListPlans.Any(x => x.Type == type))
                            {
                                Plans = new Plans
                                {
                                    ID = -1,
                                    Type = type
                                };
                                ListPlans.Add(Plans);
                            }
                        }
                        Bundle.Plans = ListPlans;
                        Bundles.Add(Bundle);
                        ListPlans = new List<Plans>();
                        Bundle = new Bundle();
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("GetAvailablePredefinedPlans", resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                }
            }
            return Bundles;
        }

        public NextPlansRenewal GetNextPlanRenewal(string MSISDN,int regId, out string responseCode)
        {
            NextPlansRenewal result = new NextPlansRenewal();
            using (WSCEntities db = new WSCEntities())
            {
                if (!string.IsNullOrEmpty(MSISDN))
                    MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    responseCode = "-1";
                    return new NextPlansRenewal();
                }
                using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                {
                    DateTime NextRenewalDate;
                    bool IsLastRenewalFailed;
                    responseCode = "1000";

                    VMSA.Common.ErrorHandling.ResultCode Result = client.GetNextRenewalDate(MSISDN, out IsLastRenewalFailed, out NextRenewalDate);
                    responseCode = Result.ErrorCode;
                    if (Result.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                    {

                        result.Date = String.Format("{0:dd-MM-yyyy hh:mm:ss}", Convert.ToDateTime(NextRenewalDate.ToUniversalTime().ToString()));
                        result.IsLastRenewalFailed = !IsLastRenewalFailed;
                        return result;
                    }
                    else
                    {
                        if (Result.ErrorCode != "001")
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetNextRenewalDate", "ErrorCode=" + Result.ErrorCode + ",Message=" + Result.Message + ",MessageDetails=" + Result.MessageDetails);
                        }
                        return new NextPlansRenewal();
                    }
                }
            }
        }

        public AvailablePlansResponse GetEnabledServices(string MSISDN, string serviceTypes, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            List<PlanServices.Service> AvailableService = null;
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
                using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                {
                    MSISDN = string.Empty;
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        resultCode = client.GetAvailableServicesForExistingCustomer(MSISDN, ListIDs, out AvailableService);
                    }
                    else
                    {
                        resultCode = client.GetEnabledServices(ListIDs, out AvailableService);
                        responseCode = resultCode.ErrorCode;
                    }
                }
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    foreach (PlanServices.Service service in AvailableService)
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
                        purchasablePlan.Name = service.ServiceNameEn;
                        purchasablePlan.Price = (float)service.Cost;
                        purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.MeasurementUnit) : orignalUnit;
                        purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "sec";
                        }
                        //if (service.InitialValue == 0 && service.Cost == 0)
                        //{
                        //    purchasablePlan.ID = -1;
                        //}
                        plans.Add(purchasablePlan);
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAvailableServices", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                }
                result.AvailablePlans = plans;
                return result;
            }
        }

        public AvailablePlansResponse GetAvailableAllPlans(string MSISDN, string serviceTypes, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            List<PlanServices.Service> AvailableService = null;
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
                using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                {
                    MSISDN = string.Empty;
                    if (!string.IsNullOrEmpty(MSISDN))
                    {
                        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                        resultCode = client.GetAvailableServices(ListIDs, out AvailableService);
                    }
                    else
                    {
                        resultCode = client.GetAvailableServices(ListIDs, out AvailableService);
                        responseCode = resultCode.ErrorCode;
                    }
                }
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    foreach (PlanServices.Service service in AvailableService)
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
                        purchasablePlan.Name = service.ServiceNameEn;
                        purchasablePlan.Price = (float)service.Cost;
                        purchasablePlan.Type = (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();//plantypes.FirstOrDefault(p => p.ID == planTypeID).Name;
                        purchasablePlan.Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(service.MeasurementUnit) : orignalUnit;
                        purchasablePlan.Validity = service.DurationInDays == -1 ? Validity : purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "sec";
                        }
                        if (service.InitialValue == 0 && service.Cost == 0 && service.EventID != 0)
                        {
                            purchasablePlan.ID = -1;
                        }
                        plans.Add(purchasablePlan);
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAvailableServices", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                }
                result.AvailablePlans = plans;
                return result;
            }
        }

        public List<PlanServices.PackagePrice> GetPackagesPricing()
        {
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                List<PlanServices.PackagePrice> packagePriceTables;
                VMSA.Common.ErrorHandling.ResultCode Result = client.GetPackagePrices(string.Empty, out packagePriceTables);
                if (Result.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    return packagePriceTables;
                }
                return null;
            }
        }

        public IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer(string MSISDN,int regId, out string responseCode)
        {

            bool isapplicable;
            List<GetPlansV3.PlanServices.CustomerService> currents = null;
            IsEligibleForDoublingDataOffer DataOffer = new DataContract.GetPlans.IsEligibleForDoublingDataOffer();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            if (!string.IsNullOrEmpty(MSISDN))
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    responseCode = "-2";
                    return DataOffer;
                }
                using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                {
                    resultCode = client.IsApplicableForSignupDoubleData(MSISDN, out isapplicable);
                    client.GetCustomerSubscriptions(MSISDN, out currents);
                    if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                    {
                        responseCode = resultCode.ErrorCode;
                        DataOffer.IsEligible = isapplicable;
                        DataOffer.IsLastRenewalWithDataDoubling = currents.Any(x => x.IsBonus == true && x.ServiceType == PlanServices.eServiceType.DATA);
                        return DataOffer;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("IsEligibleForDoublingDataOffer", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        responseCode = resultCode.ErrorCode;
                        return DataOffer;
                    }
                }
            }
        }
    }

}