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

namespace LP.WSC.Micro.GetPlans
{
    public class GetPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string Validity = ConfigurationManager.AppSettings.Get("Validity");
        private string ServiceType = ConfigurationManager.AppSettings.Get("ServiceType");
        private List<int> ServiceIdToExcluded = ConfigurationManager.AppSettings.Get("ServiceIdToExcluded").Split(',').Select(Int32.Parse).ToList();
        public CurrentPlansResponse GetCurrentPlans(string MSISDN, out string responseCode)
        {
            responseCode = "0";
            CurrentPlansResponse result = new CurrentPlansResponse();
            List<SubscriptionPlan> SubscriptionPlansList = new List<SubscriptionPlan>();
            SubscriptionPlan SubscriptionPlans = new SubscriptionPlan();
            List<SubscribedPlan> CurrentPlans = new List<SubscribedPlan>();
            List<PlanServices.CustomerService> currents = null;
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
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
                        List<PlanServices.CustomerService> plans = currents.Where(p => (int)p.ServiceType == planType.ID).ToList();
                        foreach (PlanServices.CustomerService subscription in plans)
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
                                IsChangeBase = subscription.ServiceStatus == PlanServices.eCustomerPlanSubscriptionStatus.ACTIVE ? true : false
                            });
                            subscriptionPlan.ServiceType = planType.Name;
                            if (subscription.ServiceStatus == PlanServices.eCustomerPlanSubscriptionStatus.ACTIVE)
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
                                    subscriptionPlan.NextRenew.IsChangeBase = true;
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
                LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetCustomerSubscriptions", "MSISDN="+MSISDN+",Code="+ resultCode.ErrorCode+",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                result.Response.ErrorMessage = ""; //Add Error Code
            }
            result.SubscriptionPlans = SubscriptionPlansList;
            return result;
        }

        public CurrentPlansResponse GetCurrentPlansFilter(string MSISDN, int regId,out string responseCode)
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
                if(bookednumber == null)
                {
                    responseCode = "-2";
                    return  CurrentPlansResponseobj1;
                }
                CurrentPlansResponseobj = GetCurrentPlans(MSISDN, out Code);
                List<string> plantypes = db.PlanType.Where(x => x.ID==(int)LP.WSC.Core.Utilites.PlanType.DATA || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT || x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Select(x => x.Name).ToList();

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
                                    IsChangeBase = current_item.IsChangeBase


                                };
                                CurrentPlansObj.Add(SubscribedPlanObj);

                            }
                        
                                SubscriptionPlanObj = new SubscriptionPlan()
                                {
                                    CurrentPlans = CurrentPlansObj,
                                    ServiceType = plan_item.ServiceType,
                                   

                                };

                            if (plan_item.NextRenew != null)
                            {
                                NextRenew = plan_item.NextRenew;
                            }


                        }
                        SubscriptionPlanObj.NextRenew = NextRenew.ID==0?null: NextRenew;
                        SubscriptionPlansObj.Add(SubscriptionPlanObj);
                        NextRenew = new PurchasablePlan();                       
                        CurrentPlansObj = new List<SubscribedPlan>();
                    }

                }
                CurrentPlansResponseobj1.SubscriptionPlans = SubscriptionPlansObj;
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
            //if (byteCount >= 1073741824.0)
            //{
            size = String.Format("{0:000.00}", byteCount / 1048576.0) + " MB";
            data.Size = Convert.ToDouble(String.Format("{0:000.00}", byteCount / 1048576.0));
            data.Type = "MB";
            //}
            //else //if (byteCount >= 1048576.0)
            //{
            //    size = String.Format("{0:000}", byteCount / 1048576.0) + " MB";
            //    data.Size = Math.Round(Convert.ToDouble(String.Format("{0:000}", byteCount / 1048576.0)), MidpointRounding.AwayFromZero);
            //    data.Type = "MB";
            //}
            //else if (byteCount >= 1000.0)
            //{
            //    size = String.Format("{0:##.##}", byteCount / 1024.0) + " KB";
            //    data.Size = Convert.ToDouble(String.Format("{0:##.##}", byteCount / 1000.0));
            //    data.Type = "KB";
            //}
            //else if (byteCount > 0 && byteCount < 1000.0)
            //{
            //    size = byteCount.ToString() + "BYTES";
            //    data.Size = Convert.ToDouble(byteCount);
            //    data.Type = "BYTES";

            //}
            return data;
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
                        if (service.InitialValue == 0 && service.Cost == 0)
                        {
                            purchasablePlan.ID = -1;
                        }
                        plans.Add(purchasablePlan);
                    }
                    //foreach (int planTypeID in ListIDs)
                    //{
                    //switch (planTypeID)
                    //{
                    //    case (int)LP.WSC.Core.Utilites.PlanType.DATA:
                    //        PurchasablePlan Plan1 = new PurchasablePlan() { ID = 1, Name = "500 MB", Price = 50, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "MB", Validity = "N/A", Value = 500 };
                    //        Plan = new PurchasablePlan() { ID = 2, Name = "2 GB", Price = 175, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "GB", Validity = "N/A", Value = 2 };
                    //        plans.Add(Plan1);
                    //        plans.Add(new PurchasablePlan { ID = 3, Name = "1 GB", Price = 100, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "GB", Validity = "N/A", Value = 1 });
                    //        plans.Add(new PurchasablePlan { ID = 4, Name = "50 MB", Price = 20, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "MB", Validity = "N/A", Value = 50 });
                    //        plans.Add(new PurchasablePlan { ID = 5, Name = "200 MB", Price = 50, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "MB", Validity = "N/A", Value = 200 });
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, "MB"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL:
                    //        Plan = new PurchasablePlan() { ID = 6, Name = "60 min", Price = 120, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 60 };
                    //        plans.Add(new PurchasablePlan() { ID = 7, Name = "100 min", Price = 140, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 100 });
                    //        plans.Add(new PurchasablePlan() { ID = 8, Name = "250 min", Price = 180, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 250 });
                    //        plans.Add(new PurchasablePlan() { ID = 9, Name = "500 min", Price = 250, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 500 });
                    //        plans.Add(new PurchasablePlan() { ID = 10, Name = "1000 min", Price = 350, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 1000 });
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, "min"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL:
                    //        Plan = new PurchasablePlan() { ID = 11, Name = "20 sms", Price = 20, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 20 };
                    //        plans.Add(new PurchasablePlan() { ID = 12, Name = "50 sms", Price = 50, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 50 });
                    //        plans.Add(new PurchasablePlan() { ID = 13, Name = "100 sms", Price = 100, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 100 });
                    //        plans.Add(new PurchasablePlan() { ID = 14, Name = "150 sms", Price = 150, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 150 });
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, "sms"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT:
                    //        Plan = new PurchasablePlan() { ID = 15, Name = "30 min", Price = 20, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name, Unit = "min", Validity = "N/A", Value = 30 };
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name, "min"));
                    //        break;
                    //}
                    //if (Plan != null)
                    //{
                    //    plans.Add(Plan);
                    //}
                    //Plan = null;
                    // List<PlanServices.Service> AvailableServiceWithType = AvailableService.Where(p => p.ServiceTypeId == planTypeID).ToList();

                    //switch (planTypeID)
                    //{
                    //    case (int)LP.WSC.Core.Utilites.PlanType.DATA:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name,"MB"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, "min"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, "sms"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name, "min"));
                    //        break;

                    //}
                    //}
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
                        if (service.InitialValue == 0 && service.Cost == 0)
                        {
                            purchasablePlan.ID = -1;
                        }
                        plans.Add(purchasablePlan);
                    }
                    //foreach (int planTypeID in ListIDs)
                    //{
                    //switch (planTypeID)
                    //{
                    //    case (int)LP.WSC.Core.Utilites.PlanType.DATA:
                    //        PurchasablePlan Plan1 = new PurchasablePlan() { ID = 1, Name = "500 MB", Price = 50, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "MB", Validity = "N/A", Value = 500 };
                    //        Plan = new PurchasablePlan() { ID = 2, Name = "2 GB", Price = 175, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "GB", Validity = "N/A", Value = 2 };
                    //        plans.Add(Plan1);
                    //        plans.Add(new PurchasablePlan { ID = 3, Name = "1 GB", Price = 100, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "GB", Validity = "N/A", Value = 1 });
                    //        plans.Add(new PurchasablePlan { ID = 4, Name = "50 MB", Price = 20, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "MB", Validity = "N/A", Value = 50 });
                    //        plans.Add(new PurchasablePlan { ID = 5, Name = "200 MB", Price = 50, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, Unit = "MB", Validity = "N/A", Value = 200 });
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name, "MB"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL:
                    //        Plan = new PurchasablePlan() { ID = 6, Name = "60 min", Price = 120, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 60 };
                    //        plans.Add(new PurchasablePlan() { ID = 7, Name = "100 min", Price = 140, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 100 });
                    //        plans.Add(new PurchasablePlan() { ID = 8, Name = "250 min", Price = 180, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 250 });
                    //        plans.Add(new PurchasablePlan() { ID = 9, Name = "500 min", Price = 250, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 500 });
                    //        plans.Add(new PurchasablePlan() { ID = 10, Name = "1000 min", Price = 350, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, Unit = "min", Validity = "N/A", Value = 1000 });
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, "min"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL:
                    //        Plan = new PurchasablePlan() { ID = 11, Name = "20 sms", Price = 20, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 20 };
                    //        plans.Add(new PurchasablePlan() { ID = 12, Name = "50 sms", Price = 50, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 50 });
                    //        plans.Add(new PurchasablePlan() { ID = 13, Name = "100 sms", Price = 100, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 100 });
                    //        plans.Add(new PurchasablePlan() { ID = 14, Name = "150 sms", Price = 150, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, Unit = "sms", Validity = "N/A", Value = 150 });
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, "sms"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT:
                    //        Plan = new PurchasablePlan() { ID = 15, Name = "30 min", Price = 20, Type = plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name, Unit = "min", Validity = "N/A", Value = 30 };
                    //        plans.Add(getOplan(plantype.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name, "min"));
                    //        break;
                    //}
                    //if (Plan != null)
                    //{
                    //    plans.Add(Plan);
                    //}
                    //Plan = null;
                    // List<PlanServices.Service> AvailableServiceWithType = AvailableService.Where(p => p.ServiceTypeId == planTypeID).ToList();

                    //switch (planTypeID)
                    //{
                    //    case (int)LP.WSC.Core.Utilites.PlanType.DATA:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA).Name,"MB"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL).Name, "min"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.SMS_LCL).Name, "sms"));
                    //        break;
                    //    case (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT:
                    //        plans.Add(getOplan(plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT).Name, "min"));
                    //        break;

                    //}
                    //}
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetAvailableServices", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                }
                result.AvailablePlans = plans;
                return result;
            }
        }

        private string UnitMaping(LP.WSC.Micro.GetPlans.PlanServices.eMeasurementUnit unit)
        {
            if (unit == LP.WSC.Micro.GetPlans.PlanServices.eMeasurementUnit.MilliSeconds)
            {
                return "sec";
            }
            else if (unit == LP.WSC.Micro.GetPlans.PlanServices.eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == LP.WSC.Micro.GetPlans.PlanServices.eMeasurementUnit.BYTES)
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
            PricingServices.PlanPrice planPrice = null;
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            using (WSCEntities db = new WSCEntities())
            {
                using (PricingServices.PricingServiceClient client = new PricingServices.PricingServiceClient())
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
                    LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPlanPrice", "MSISDN=" + MSISDN + ",subscriptionTypeIDs="+subscriptionTypeIDs + ", Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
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

        //public void current(string MSISDN)
        //{
        //    VMSA.Common.ErrorHandling.ResultCode resultCode;
        //    List<PlanServices.CustomerService> currents = null;
        //    SubscriptionPlan bundle = new SubscriptionPlan();
        //    List<SubscriptionPlan> currentList = new List<SubscriptionPlan>();
        //    using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        //    {
        //        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //        resultCode = client.GetCustomerSubscriptions(MSISDN, out currents);
        //    }
        //    if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
        //            foreach (LP.WSC.DataAccess.PlanType planType in plantypes)
        //            {
        //                List<PlanServices.CustomerService> plans = currents.Where(p => p.ServiceTypeId == planType.ID).ToList();
        //                foreach (PlanServices.CustomerService subscription in plans)
        //                {
        //                    SubscriptionPlan subscriptionPlan = new SubscriptionPlan();
        //                    subscriptionPlan.CurrentPlans = new List<SubscribedPlan>();
        //                    subscriptionPlan.NextRenew = new PurchasablePlan();
        //                    subscriptionPlan.CurrentPlans.Add(new SubscribedPlan()
        //                    {
        //                        ID = subscription.Id,
        //                        Name = subscription.ServiceNameEn,
        //                        Remaining = subscription.RemainingBalance,
        //                        Type = planType.Name,
        //                        //Unit=subscription.
        //                        Validity = subscription.ExpiresOn.ToString(),
        //                      //  Value = subscription.InitialBalance
        //                        //Price
        //                    });
        //                    subscriptionPlan.ServiceType = planType.Name;
        //                    if (subscription.ServiceStatus == PlanServices.eCustomerPlanStatus.ACTIVATED)
        //                    {
        //                        subscriptionPlan.NextRenew.ID = subscription.Id;
        //                        subscriptionPlan.NextRenew.Name = subscription.ServiceNameEn;
        //                       // subscriptionPlan.NextRenew.Price=subscription
        //                        subscriptionPlan.NextRenew.Type = planType.Name;
        //                        // subscriptionPlan.NextRenew.Validity = Convert.ToDateTime(subscription.ExpiresOn)..ToString();
        //                       // subscriptionPlan.NextRenew.Value = subscription.InitialBalance;
        //                        //Unit=subscription.
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        //public void available(string MSISDN, List<int> serviceTypeIdList)
        //{
        //    VMSA.Common.ErrorHandling.ResultCode resultCode;
        //    List<PlanServices.Service> AvailableService = null;
        //    SubscriptionPlan bundle = new SubscriptionPlan();
        //    List<PurchasablePlan> AvailableList = new List<PurchasablePlan>();
        //    using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
        //    {
        //        MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
        //        resultCode = client.GetAvailableServices(serviceTypeIdList, out AvailableService);
        //    }
        //    if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {
        //            List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.Where(p =>serviceTypeIdList.Contains(p.ID)).ToList();
        //            foreach (LP.WSC.DataAccess.PlanType planType in plantypes)
        //            {
        //                foreach (PlanServices.Service service in AvailableService)
        //                {
        //                    PurchasablePlan purchasablePlan = new PurchasablePlan();
        //                    purchasablePlan.ID = service.Id;
        //                    purchasablePlan.Name = service.ServiceNameEn;
        //                    purchasablePlan.Price = (float)service.Cost;
        //                    purchasablePlan.Type=planType.Name;
        //                    purchasablePlan.Unit = service.MeasurementUnit.ToString();
        //                    //purchasablePlan.Validity = "";
        //                    purchasablePlan.Value = service.InitialValue;
        //                }
        //            }
        //        }
        //    }
        //}


        public AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles(string MSISDN, string serviceTypes, out string responseCode)
        {

            responseCode = "0";
            AvailablePlansWithBundlesResponse result = new AvailablePlansWithBundlesResponse();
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
                    List<PlanServices.Service> lstExcludedPlans = AvailableService.Where(p => ServiceIdToExcluded.Any(c => c == p.Id)).ToList();
                    lstExcludedPlans.ForEach(p => AvailableService.Remove(p));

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
                        if (service.InitialValue == 0 && service.Cost == 0)
                        {
                            purchasablePlan.ID = -1;
                        }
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
                result.Bundles = GetBundles();
                return result;
            }
        }

        public List<Bundle> GetBundles()
        {
            var ListServiceType= ServiceType.ToStringList();
            List<PlanServices.PredefinedPlan> PredefinedPlanService = null;
            List<Bundle> Bundles =new List<Bundle>() ;
            var ListPlans=new List<Plans>();
            var Plans = new Plans();
            Bundle Bundle = new Bundle();
            string response;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                var resultCode = client.GetAvailablePredefinedPlans(null, null, out PredefinedPlanService);
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    foreach (var item in PredefinedPlanService)
                    {
                        Bundle.Name = item.PredefinedPlanNameEn;
                        foreach (var plan in item.ServiceList)
                        {
                            var AvailablePlans = GetAvailableAllPlans(null,"1,2,3,4,5,6,7,8,9", out response).AvailablePlans.First(p => p.Name == plan.ServiceNameEn);

                            Plans = new Plans
                            {
                                ID = AvailablePlans.ID,
                                Type = AvailablePlans.Type
                            };
                            ListPlans.Add(Plans);
                        }
                        foreach(var type in ListServiceType)
                        {
                            if (!ListPlans.Any(x => x.Type==type))
                            {
                                Plans = new Plans
                                {
                                    ID = -1,
                                    Type = type
                                };
                                ListPlans.Add(Plans);
                            }
                        }
                        Bundle.Plans =ListPlans ;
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
    }
}