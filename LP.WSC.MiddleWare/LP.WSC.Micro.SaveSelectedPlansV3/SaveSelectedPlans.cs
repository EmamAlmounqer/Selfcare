using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using LP.WSC.Micro.SaveSelectedPlansV3.Plan_Services;

namespace LP.WSC.Micro.SaveSelectedPlansV3
{
    public class SaveSelectedPlans
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private string DiscountIdfreebalance = ConfigurationManager.AppSettings.Get("DiscountIdfreebalance");
        private string customerjourneystatus = System.Configuration.ConfigurationManager.AppSettings["customerjourneystatus"];
        private string IsProductB = System.Configuration.ConfigurationManager.AppSettings["IsProductB"];
        private int NumberPlansCanBeSelectedFromUser = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberPlansCanBeSelectedFromUser"]);
        private int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private decimal MGMInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["MGMInitialValue"]);
        private string MGMUnit = System.Configuration.ConfigurationManager.AppSettings["MGMUnit"];
        private decimal RecurringInitialValue = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings["RecurringInitialValue"]);
        /// Save User Selected Plans
        /// </summary>
        /// <param name="RegID"></param>
        /// <param name="selectedSubscriptionTypeIDs"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public SaveSelectedPlanResponse SaveUserSelectedPlans(int RegID, string selectedSubscriptionTypeIDs, out int responseCode)
        {
            bool DiscountFlag = false;

            SaveSelectedPlanResponse saveSelectedPlanResponse = new SaveSelectedPlanResponse();
            string deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool vanityCheckResult = false;
            bool promoWithSocialCheckResult = false;

            vanityCheckResult = ValidateTheSelectedPlanWithTheNumberVanity(selectedSubscriptionTypeIDs, RegID);
            if (vanityCheckResult != true)
            {
                responseCode = 7;
                return saveSelectedPlanResponse;
            }
            promoWithSocialCheckResult = ValidateTheSelectedSocialPlanWithPromo(selectedSubscriptionTypeIDs, RegID);
            //if (promoWithSocialCheckResult != true)
            //{
            //    responseCode = 8;
            //    return saveSelectedPlanResponse;
            //}
            if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
            {
                responseCode = 1;
                return saveSelectedPlanResponse;
            }

            if (selectedSubscriptionTypeIDs.Split(',').Count() < NumberPlansCanBeSelectedFromUser)
            {
                responseCode = 5;
                LP.WSC.Core.Logs.Logs.Error(null, string.Format("Invalid Number Of selectedSubscriptionTypeIDs regId={0},Plans={1},deviceId={2}", RegID.ToString(), selectedSubscriptionTypeIDs, deviceId));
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
                        if (userOldPlan.ServicePaymentId == null)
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
                            responseCode = 6;
                            return saveSelectedPlanResponse;
                        }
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
                                    IsProductB = Convert.ToBoolean(IsProductB),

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
                                IsProductB = Convert.ToBoolean(IsProductB),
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
                if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                    param.Add(new @params { key = "email", value = ClientContext.Instance["Email"] });
                return saveSelectedPlanResponse;
            }
        }
        /// <summary>
        /// Get Saved Plans
        /// </summary>
        /// <param name="RegID"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public List<SavedPlan> GetSavedPlans(int RegID, out int responseCode)
        {
            List<int> planID;
            var userSelectedPlan = new UserSelectedPlan();
            var UserSelectedBundle = new UserSelectedBundle();
            SubscriptionType SubscriptionTypeobj = new SubscriptionType();
            SavedPlan result = new SavedPlan();
            result.Promotion = null;
            Pricing_Services.PlanPrice planprice = null;
            List<SavedPlan> SavedPlans = new List<SavedPlan>();
            string deviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                deviceId = "Virgin-Device-Id";
            }

            using (WSCEntities db = new WSCEntities())
            {

                userSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID);
                UserSelectedBundle = db.UserSelectedBundle.OrderByDescending(x => x.ID).FirstOrDefault(x => x.RegId == RegID.ToString());
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == RegID && (((x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.BookingExpiryDate >= DateTime.Now) || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)));
                if (bookednumber != null && bookednumber.PromotionID != null)
                    result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount);
                if (userSelectedPlan != null)
                {
                    result.Plans = GetAvailable(userSelectedPlan.SubscriptionTypeIDs, out planID);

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
                        var AvailablePlans = GetAvailablePlans(Plan_Type, out response).AvailablePlans.First(p => p.Name == item.Name);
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

                    if (bookednumber != null && bookednumber.PromotionID != null)
                        result.Promotion = GetPromotionEquation(bookednumber.PromoCode.PromoDiscount);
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
                    SavedPlans.Add(result);
                    return SavedPlans;
                }
            }

        }
        #region-----------------AvailablePlans----------------------
        /// <summary>
        /// Get Available
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="planID"></param>
        /// <returns></returns>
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
                            plans.Add(new SubscriptionType
                            {
                                Name = item.Name,
                                Type = item.Type,
                                Unit = item.Unit,
                                ID = item.ID,
                                Price = item.Price,
                                Validity = item.Validity,
                                Value = item.Value
                            });
                        }

                    }
                }

            }

            return plans;
        }
        /// <summary>
        /// GetAvailablePlans
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public AvailablePlansResponse GetAvailablePlans(string serviceTypes, out string responseCode)
        {
            responseCode = "0";
            AvailablePlansResponse result = new AvailablePlansResponse();
            List<PurchasablePlan> plans = new List<PurchasablePlan>();
            Plan_Services.ResultCode resultCode;
            List<Plan_Services.Service> AvailableService = null;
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
                using (Plan_Services.PlanServicesClient client = new Plan_Services.PlanServicesClient())
                {

                    resultCode = client.GetAvailableServices(ListIDs, null, out AvailableService);
                    responseCode = resultCode.ErrorCode;

                }
                if (resultCode.ResultStatus == Plan_Services.ResultCodeStatus.Success)
                {

                    foreach (Plan_Services.Service service in AvailableService)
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
                        purchasablePlan.Type = service.IsSocial ? plantypes.FirstOrDefault(x => x.ID == (int)LP.WSC.Core.Utilites.PlanType.DATA_SOCIAL).Name : (int)service.ServiceType == plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).ID ? plantypes.FirstOrDefault(p => p.ID == (int)service.ServiceType).Name.ToString() : service.ServiceType.ToString();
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
        #endregion
        /// <summary>
        /// Get PreDefined Bundles
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="free_balance_flag"></param>
        /// <returns></returns>
        public List<PreDefinedBundle> GetPreDefinedBundles(string MSISDN, bool? free_balance_flag)
        {

            List<Plan_Services.PredefinedPlan> PredefinedPlanService = null;

            List<PreDefinedBundle> PreDefinedBundle = new List<PreDefinedBundle>();
            List<PreDefinedPlan> plans = null;
            using (WSCEntities db = new WSCEntities())
            {
                List<LP.WSC.DataAccess.PlanType> plantypes = db.PlanType.ToList();
                Plan_Services.ResultCode resultCode;

                using (Plan_Services.PlanServicesClient client = new Plan_Services.PlanServicesClient())
                {

                    if (free_balance_flag == true)
                    {
                        resultCode = client.GetAvailablePredefinedPlans(null, int.Parse(DiscountIdfreebalance), null, out PredefinedPlanService);

                    }
                    else
                    {
                        resultCode = client.GetAvailablePredefinedPlans(null, null, null, out PredefinedPlanService);

                    }
                }
                if (resultCode.ResultStatus == Plan_Services.ResultCodeStatus.Success)
                {
                    foreach (Plan_Services.PredefinedPlan service in PredefinedPlanService)
                    {
                        plans = new List<PreDefinedPlan>();
                        foreach (Plan_Services.Service plan in service.ServiceList)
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
        /// <summary>
        /// CRMFlowStatusSavePlan: update CRM status
        /// </summary>
        /// <param name="RegID"></param>
        /// <returns></returns>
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
        /// <summary>
        /// Get Packages Pricing
        /// </summary>
        /// <returns></returns>
        public List<Plan_Services.PackagePrice> GetPackagesPricing()
        {
            using (Plan_Services.PlanServicesClient client = new Plan_Services.PlanServicesClient())
            {
                List<Plan_Services.PackagePrice> packagePriceTables;
                Plan_Services.ResultCode Result = client.GetPackagePrices(string.Empty, out packagePriceTables);
                if (Result.ResultStatus == Plan_Services.ResultCodeStatus.Success)
                {
                    return packagePriceTables;
                }
                return null;
            }
        }
        #region-------------------Converter-------------------------------
        private long ConvertMillisecondsToMinutes(double milliseconds)
        {
            return Convert.ToInt64(milliseconds);
        }
        private SizeType GetSizeType(double byteCount)
        {
            SizeType data = new SizeType() { Type = "GB", Size = 0 };
            data.Size = byteCount;
            data.Type = "bytes";
            return data;
        }
        private string UnitMaping(Plan_Services.eMeasurementUnit unit)
        {
            if (unit == Plan_Services.eMeasurementUnit.MilliSeconds)
            {
                return "milliseconds";
            }
            else if (unit == Plan_Services.eMeasurementUnit.SMSs)
            {
                return "sms";
            }
            else if (unit == Plan_Services.eMeasurementUnit.BYTES)
            {
                return "bytes";
            }
            return string.Empty;
        }
        #endregion
        /// <summary>
        /// Get Promotion Equation(Type,Value)
        /// </summary>
        /// <param name="equationId"></param>
        /// <returns></returns>
        private DataContract.SaveSelectedPlansV3.Promotion GetPromotionEquation(PromoDiscount promoDiscount)
        {
            Plan_Services.PromotionEquation promotionequation = null;
            DataContract.SaveSelectedPlansV3.Promotion promotion = new DataContract.SaveSelectedPlansV3.Promotion();
            Service service;
            switch (promoDiscount.DiscountTypeID)
            {
                case (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.RefererCode:
                    service = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
                    promotion.Type = promoDiscount.Name;
                    promotion.Value = service.InitialValue;
                    promotion.Unit = service.MeasurementUnit.ToString();
                    break;
                case (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.Recurring:
                    service = GetPlanById(Convert.ToInt32(promoDiscount.PlanID));
                    promotion.Type = promoDiscount.Name;
                    promotion.Value = service.InitialValue;
                    promotion.Unit = service.MeasurementUnit.ToString();
                    break;
                case (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.AmountDiscount:

                    using (Plan_Services.PlanServicesClient client = new Plan_Services.PlanServicesClient())
                    {
                        var resultCode = client.GetPromotionEquation((int)promoDiscount.PricingEquationID, out promotionequation);
                        if (promotionequation != null)
                        {
                            if (resultCode.ErrorCode == "000")
                            {
                                promotion.Type = promoDiscount.PromoDiscountType.DiscountType;
                                promotion.Value = Convert.ToInt32(promotionequation.Value);
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Renewal-GetPromotionEquation", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                        }
                    }
                    break;

            }
            return promotion;
        }

        
        /// <summary>
        /// Validate The Selected Plan With The Number Vanity
        /// </summary>
        /// <param name="planIds"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        private bool ValidateTheSelectedPlanWithTheNumberVanity(string planIds, int regId)
        {
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {if (regId == 0)
                {
                    return true;
                }
                else
                {
                    List<Service> availableServices = null;
                    Booked_Numbers bookedNumber;
                    if (!db.Booked_Numbers.Any(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                        bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    else
                        bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                    if (bookedNumber == null)
                    {
                        return true;
                    }
                   else
                    {
                        using (Plan_Services.PlanServicesClient client = new Plan_Services.PlanServicesClient())
                        {
                            var resultCode = client.GetEnabledServices(Plan_Type.ToIntegerList(), bookedNumber.VanityLevelId.ToString(), out availableServices);
                            if (resultCode.ErrorCode == "000")
                            {

                                var planResult = planIds.ToIntegerList().Except(availableServices.Select(x => x.Id).ToList());
                                if (planResult.Count() == 0 || (planResult.Count() == 1 && planResult.Any(x => x.Equals(UpSellingBoosterIds))))
                                {
                                    result = true;
                                }


                            }
                        }
                    }
                }
            }
            return result;
        }
        /// <summary>
        /// Validate The Selected Social Plan With Promo
        /// </summary>
        /// <param name="userselectedplan"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        private bool ValidateTheSelectedSocialPlanWithPromo(string userselectedplan, int regId)
        {
            bool result = true;
            using (WSCEntities db = new WSCEntities())
            {
                List<Service> availableServices;
                List<int> planIds = new List<int>();
                Booked_Numbers bookednumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit) && x.BookingExpiryDate >= DateTime.Now);
                if (userselectedplan != null)
                {
                    using (Plan_Services.PlanServicesClient client = new Plan_Services.PlanServicesClient())
                    {
                        if (bookednumber != null && bookednumber.PromotionID != null && bookednumber.PromoCode.PromoDiscount.DiscountTypeID == (int)DataContract.SaveSelectedPlansV3.PromoDiscountType.AmountDiscount)
                        {
                            var resultCode = client.GetEnabledServices(Plan_Type.ToIntegerList(), null, out availableServices);
                            if (resultCode.ErrorCode == "000")
                            {
                                planIds = userselectedplan.ToIntegerList();
                                bool IsSocial = false;
                                foreach (int planId in planIds)
                                {
                                    Service service = availableServices.FirstOrDefault(p => p.Id == planId);
                                    if (service != null && service.IsSocial)
                                    {
                                        IsSocial = true;
                                        break;
                                    }
                                }
                                if (IsSocial)
                                {
                                    bookednumber.PromotionID = null;
                                    bookednumber.IDNumber = null;
                                    db.SaveChanges();
                                    result = false;
                                }
                            }

                        }
                    }
                }
            }
            return result;

        }


        private Plan_Services.Service GetPlanById(int id)
        {
            List<Plan_Services.Service> lservice;
            Plan_Services.Service service = new Plan_Services.Service();
            using (Plan_Services.PlanServicesClient client = new Plan_Services.PlanServicesClient())
            {
                var result = client.GetAvailableServices(null, null, out lservice);
                if (result.ResultStatus == Plan_Services.ResultCodeStatus.Success)
                {
                    return lservice.FirstOrDefault(x => x.Id == id);
                }
            }
            return service;
        }

    }
}
