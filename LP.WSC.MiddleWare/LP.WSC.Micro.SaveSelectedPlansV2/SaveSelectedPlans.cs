using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.SaveSelectedPlans;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.GetPlans;
using System.ServiceModel.Web;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.SaveSelectedPlansV2
{
    public class SaveSelectedPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string IsProductB = System.Configuration.ConfigurationManager.AppSettings["IsProductB"];
        public SaveSelectedPlanResponse SaveUserSelectedPlans(int RegID, string selectedSubscriptionTypeIDs, out int responseCode)
        {
            bool DiscountFlag = false;
            SaveSelectedPlanResponse saveSelectedPlanResponse = new SaveSelectedPlanResponse();
            string deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = 1;
                return saveSelectedPlanResponse;
            }
            using (WSCEntities db = new WSCEntities())
            {
                if (RegID != 0)
                {
                    var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == RegID.ToString());
                    if (saveBundle != null)
                    {
                        db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.RegId == RegID.ToString()).ToList());
                    }
                }
                else
                {
                    var saveBundle = db.UserSelectedBundle.FirstOrDefault(x => x.DeviceId == deviceId && x.RegId == "0");
                    if (saveBundle != null)
                    {
                        db.UserSelectedBundle.RemoveRange(db.UserSelectedBundle.Where(x => x.DeviceId == deviceId).ToList());
                    }
                }
                string free_balance_flag = db.BusinessSettings.FirstOrDefault(x => x.Key == "free_balance_flag").Value;
                if (free_balance_flag == "True")
                {
                    DiscountFlag = true;
                }
                if (RegID != 0)
                {
                    UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == RegID);
                    if (userOldPlan != null)
                    {
                        userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                        userOldPlan.IsDiscounted = DiscountFlag;
                        userOldPlan.CreationDate = DateTime.Now;
                        if (!string.IsNullOrEmpty(deviceId))
                        {
                            userOldPlan.DeviceId = deviceId;
                        }
                        userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(deviceId))
                        {
                            UserSelectedPlan userOldPlanBydeviceId = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == -1);
                            if (userOldPlanBydeviceId != null)
                            {
                                userOldPlanBydeviceId.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                                userOldPlanBydeviceId.IsDiscounted = DiscountFlag;
                                userOldPlanBydeviceId.CreationDate = DateTime.Now;
                                userOldPlanBydeviceId.RegId = RegID;
                                userOldPlanBydeviceId.IsProductB = Convert.ToBoolean(IsProductB);
                            }
                            else
                            {
                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                {
                                    CreationDate = DateTime.Now,
                                    IsDiscounted = DiscountFlag,
                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                    RegId = RegID,
                                    IsProductB = Convert.ToBoolean(IsProductB)

                                };
                                if (!string.IsNullOrEmpty(deviceId))
                                {
                                    UserSelectedPlanobj.DeviceId = deviceId;
                                }
                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                            }

                        }
                        else
                        {
                            UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                            {
                                CreationDate = DateTime.Now,
                                IsDiscounted = DiscountFlag,
                                SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                RegId = RegID,
                                IsProductB = Convert.ToBoolean(IsProductB)
                            };
                            if (!string.IsNullOrEmpty(deviceId))
                            {
                                UserSelectedPlanobj.DeviceId = deviceId;
                            }
                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                        }
                    }
                    db.SaveChanges();
                    responseCode = 0;
                }
                else if (!string.IsNullOrEmpty(deviceId))
                {
                    UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.DeviceId == deviceId && p.RegId == -1);
                    if (userOldPlan != null)
                    {
                        userOldPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
                        userOldPlan.IsDiscounted = DiscountFlag;
                        userOldPlan.CreationDate = DateTime.Now;
                        userOldPlan.IsProductB = Convert.ToBoolean(IsProductB);

                    }
                    else
                    {
                        UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                        {
                            CreationDate = DateTime.Now,
                            IsDiscounted = DiscountFlag,
                            SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                            RegId = -1,
                            DeviceId = deviceId,
                            IsProductB = Convert.ToBoolean(IsProductB)

                        };

                        db.UserSelectedPlan.Add(UserSelectedPlanobj);
                    }
                    db.SaveChanges();
                    responseCode = 0;
                }
                else
                {
                    responseCode = 3;
                    return saveSelectedPlanResponse;
                }
                if (responseCode == 0)
                {
                    string BookedNumber = string.Empty;
                    Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                    if (number != null)
                    {
                        BookedNumber = number.BookedNumber;
                        HttpClientContext.Add("BookedNumber", BookedNumber);
                        LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                        LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = number.Registration.CustomerID, description = CRMFlowStatusSavePlan(RegID), customerjourneystatus = customerjourneystatus, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                    }
                }
                if (!string.IsNullOrEmpty(deviceId))
                    HttpClientContext.Add("uniqueDeviceId", deviceId);
                return saveSelectedPlanResponse;
            }
        }
        public List<SavedPlan> GetSavedPlans(int RegID, out int responseCode)
        {
            List<int> planID;
            var userSelectedPlan = new UserSelectedPlan();
            var UserSelectedBundle = new UserSelectedBundle();
            SubscriptionType SubscriptionTypeobj = new SubscriptionType();
            SavedPlan result = new SavedPlan();
            Pricing_Services.PlanPrice planprice = null;
            List<SavedPlan> SavedPlans = new List<SavedPlan>();
            string deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                deviceId = "Virgin-Device-Id";
            }

            using (WSCEntities db = new WSCEntities())
            {

                userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID || (x.DeviceId == deviceId && RegID == -1));
                UserSelectedBundle = db.UserSelectedBundle.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID.ToString() || (x.DeviceId == deviceId && RegID == -1));
                if (userSelectedPlan != null)
                {
                    result = new SavedPlan()
                    {
                        Plans = GetAvailable(userSelectedPlan.SubscriptionTypeIDs, out planID)
                    };

                    using (Pricing_Services.PricingServiceClient Client = new Pricing_Services.PricingServiceClient())
                    {
                        var price = Client.GetPlanPrice(planID, null, out planprice);
                        if (price.ErrorCode == "000")
                        {
                            result.DiscountedPrice = (float)planprice.NetCost;
                            result.DiscountPercentage = (float)planprice.DiscountPercent;
                            result.DiscountValue = (float)planprice.DiscountAmount;
                            result.OriginalPrice = (float)planprice.TotalCost;
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-SubscribeBooster", "RegId=" + RegID + ",Code=" + price.ErrorCode + ",Message=" + price.Message + ",MessageDetails=" + price.MessageDetails);
                        }

                    }
                    result.ID = "0";
                    result.IsBundle = false;
                    SavedPlans.Add(result);
                    responseCode = 0;
                    return SavedPlans;


                }
                else if (UserSelectedBundle != null)
                {
                    var savebundle = GetPreDefinedBundles(null, UserSelectedBundle.IsDiscounted);
                    var selectedBundle = savebundle.FirstOrDefault(x => x.ID == int.Parse(UserSelectedBundle.BundleID));
                    result.Plans = new List<SubscriptionType>();
                    string response = string.Empty;
                    foreach (var item in selectedBundle.Plan)
                    {
                        var AvailablePlans = GetAvailablePlans("1,2,3,4,5,6,7,8,9", out response).AvailablePlans.First(p => p.Name == item.Name);
                        SubscriptionTypeobj = new SubscriptionType();
                        SubscriptionTypeobj.Name = item.Name;
                        SubscriptionTypeobj.Type = item.Type;
                        SubscriptionTypeobj.Value = item.Value;
                        SubscriptionTypeobj.Unit = item.Unit;
                        SubscriptionTypeobj.Validity = "N/A";
                        SubscriptionTypeobj.Price = AvailablePlans.Price;
                        SubscriptionTypeobj.ID = AvailablePlans.ID;
                        result.Plans.Add(SubscriptionTypeobj);
                    }
                    result.OriginalPrice = float.Parse(selectedBundle.OriginalPrice.ToString());
                    result.DiscountValue = float.Parse(selectedBundle.DiscountValue.ToString());
                    result.DiscountPercentage = float.Parse(selectedBundle.DiscountPercentage.ToString());
                    result.DiscountedPrice = float.Parse(selectedBundle.DiscountedPrice.ToString());
                    result.ID = selectedBundle.ID.ToString();
                    result.IsBundle = true;
                    SavedPlans.Add(result);
                    responseCode = 0;
                    return SavedPlans;
                }
                else if (RegID == 0 && deviceId == "Virgin-Device-Id")
                {
                    responseCode = 3;
                    return new List<SavedPlan>();
                }
                else
                {
                    responseCode = 0;
                    return new List<SavedPlan>();
                }
            }

        }
        public List<SubscriptionType> GetAvailable(string serviceTypes, out List<int> planID)
        {
            string responseCode = null;
            List<int> ListIDs = serviceTypes.ToIntegerList();
            ListIDs = ListIDs.Distinct().ToList();
            planID = new List<int>();
            List<SubscriptionType> plans = new List<SubscriptionType>();
            using (WSCEntities db = new WSCEntities())
            {

                var AvailablePlans = GetAvailablePlans(Plan_Type, out responseCode);
                foreach (int planTypeID in ListIDs)
                {
                    foreach (var item in AvailablePlans.AvailablePlans)
                    {
                        if (item.ID == planTypeID)
                        {
                            planID.Add(item.ID);
                            plans.Add(new SubscriptionType { Name = item.Name, Type = item.Type, Unit = item.Unit, ID = item.ID, Price = item.Price, Validity = item.Validity, Value = item.Value });
                        }

                    }
                }

            }

            return plans;
        }
        public AvailablePlansResponse GetAvailablePlans(string serviceTypes, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            VMSA.Common.ErrorHandling.ResultCode resultCode;
            List<SaveSelectedPlansV2.Plan_Services.Service> AvailableService = null;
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
                using (SaveSelectedPlansV2.Plan_Services.PlanServicesClient client = new SaveSelectedPlansV2.Plan_Services.PlanServicesClient())
                {

                    resultCode = client.GetAvailableServices(ListIDs, out AvailableService);
                    responseCode = resultCode.ErrorCode;

                }
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {

                    foreach (SaveSelectedPlansV2.Plan_Services.Service service in AvailableService)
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
                        purchasablePlan.Validity = service.DurationInDays == -1 ? "N/A" : purchasablePlan.Validity = service.DurationInDays.ToString();
                        purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? service.InitialValue : orignalSize;
                        if ((int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)service.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                        {
                            purchasablePlan.Value = string.IsNullOrEmpty(orignalUnit) ? ConvertMillisecondsToMinutes(service.InitialValue) : orignalSize;
                            purchasablePlan.Unit = "milliseconds";
                        }

                        plans.Add(purchasablePlan);
                    }

                }
                result.AvailablePlans = plans;
                return result;
            }
        }
        public List<PreDefinedBundle> GetPreDefinedBundles(string MSISDN, bool? free_balance_flag)
        {

            List<SaveSelectedPlansV2.Plan_Services.PredefinedPlan> PredefinedPlanService = null;

            List<PreDefinedBundle> PreDefinedBundle = new List<PreDefinedBundle>();
            List<PreDefinedPlan> plans = null;
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                VMSA.Common.ErrorHandling.ResultCode resultCode;

                using (SaveSelectedPlansV2.Plan_Services.PlanServicesClient client = new SaveSelectedPlansV2.Plan_Services.PlanServicesClient())
                {

                    if (free_balance_flag == true)
                    {
                        resultCode = client.GetAvailablePredefinedPlans(null, int.Parse(DiscountIdfreebalance), out PredefinedPlanService);

                    }
                    else
                    {
                        resultCode = client.GetAvailablePredefinedPlans(null, null, out PredefinedPlanService);

                    }
                }
                if (resultCode.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    foreach (SaveSelectedPlansV2.Plan_Services.PredefinedPlan service in PredefinedPlanService)
                    {
                        plans = new List<PreDefinedPlan>();
                        foreach (SaveSelectedPlansV2.Plan_Services.Service plan in service.ServiceList)
                        {
                            double orignalSize = 0;
                            string orignalUnit = string.Empty;
                            if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.DATA)
                            {
                                orignalSize = GetSizeType(plan.InitialValue).Size;
                                orignalUnit = GetSizeType(plan.InitialValue).Type;
                            }
                            if ((int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_LCL || (int)plan.ServiceType == (int)LP.WSC.Core.Utilites.PlanType.VOICE_INT)
                            {
                                orignalSize = ConvertMillisecondsToMinutes(plan.InitialValue);

                            }
                            plans.Add(new PreDefinedPlan()
                            {
                                Name = plan.ServiceNameEn,
                                Type = (int)plan.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)plan.ServiceType).Name.ToString() : plan.ServiceType.ToString(),
                                Unit = string.IsNullOrEmpty(orignalUnit) ? UnitMaping(plan.MeasurementUnit) : orignalUnit,
                                Value = string.IsNullOrEmpty(orignalSize.ToString()) ? plan.InitialValue : orignalSize
                            });

                        }
                        PreDefinedBundle.Add(
                        new PreDefinedBundle()
                        {
                            IsPopular = service.IsPopular,
                            DiscountedPrice = service.OriginalPrice - service.DiscountedPrice,
                            DiscountPercentage = service.DiscountPercentage,
                            ID = service.Id,
                            Name = service.PredefinedPlanNameEn,
                            Validity = service.Validity.Year == 9999 ? "N/A" : service.Validity.ToString(),
                            OriginalPrice = service.OriginalPrice,
                            DiscountValue = service.DiscountedPrice,
                            Plan = plans
                        });
                    }
                }
                return PreDefinedBundle;
            }

        }
        public string CRMFlowStatusSavePlan(int RegID)
        {
            int code = 0;
            string packagedetails = "";
            var saveplan = GetSavedPlans(RegID, out code);
            if (saveplan != null)
            {
                foreach (var items in saveplan)
                {
                    foreach (var item in items.Plans)
                    {
                        packagedetails = packagedetails + "ID:" + item.ID + " Name:" + item.Name + " Price:" + item.Price + " Type:" + item.Type + Environment.NewLine;
                    }
                }
            }
            return packagedetails;
        }
        public List<SaveSelectedPlansV2.Plan_Services.PackagePrice> GetPackagesPricing()
        {
            using (SaveSelectedPlansV2.Plan_Services.PlanServicesClient client = new SaveSelectedPlansV2.Plan_Services.PlanServicesClient())
            {
                List<SaveSelectedPlansV2.Plan_Services.PackagePrice> packagePriceTables;
                VMSA.Common.ErrorHandling.ResultCode Result = client.GetPackagePrices(string.Empty, out packagePriceTables);
                if (Result.ResultStatus == VMSA.Common.ErrorHandling.ResultCodeStatus.Success)
                {
                    return packagePriceTables;
                }
                return null;
            }
        }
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
        private string UnitMaping(SaveSelectedPlansV2.Plan_Services.eMeasurementUnit unit)
        {
            if (unit == SaveSelectedPlansV2.Plan_Services.eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == SaveSelectedPlansV2.Plan_Services.eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == SaveSelectedPlansV2.Plan_Services.eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }
    }
}