using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
namespace LP.WSC.Core
{
    public class ValidateVanityNumberWithPlans
    {
        private static int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"];
        private static string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private static int BusinessSettingsIDforTheGoldPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheGoldPlanIDs"]);
        private static int BusinessSettingsIDforTheSilverPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheSilverPlanIDs"]);
        private static bool IsProductB = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsProductB"]);

        public static bool ValidateNumberWithPaidPlan(int regId, string msisdn)
        {
            using (WSCEntities db = new WSCEntities())
            {
                UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == regId);
                if (userOldPlan != null && userOldPlan.ServicePaymentId != null)
                {
                    NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(msisdn);
                    if (numberResponse.Message != Response_Code)
                    {

                        //numberResponse.Number.Category
                        List<Core.PlanServices.Service> services;
                        Core.PlanServices.PlanServices planServices = new Core.PlanServices.PlanServices();
                        var resultCode = planServices.GetEnabledServices(Plan_Type.ToIntegerList(), numberResponse.Number.Category.ToString(), out services);
                        if (resultCode.ErrorCode == "000")
                        {
                            var planResult = userOldPlan.SubscriptionTypeIDs.ToIntegerList().Except(services.Select(x => x.Id).ToList());
                            if (planResult.Count() == 0 || (planResult.Count() == 1 && planResult.Any(x => x.Equals(UpSellingBoosterIds))))
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                return true;
            }
        }

        public static bool CancelUserSelectedPlan(int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                UserSelectedPlan userOldPlan = db.UserSelectedPlan.OrderByDescending(x=> x.CreationDate).FirstOrDefault(p => p.RegId == regId && p.PromotionId != null);
                int? promoID = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).VanityLevels.PromotionID;
                if (userOldPlan != null && userOldPlan.ServicePaymentId == null && (userOldPlan.PromotionId != null && userOldPlan?.PromotionId == promoID))
                {
                    db.UserSelectedPlan.Remove(userOldPlan);
                    db.SaveChanges();
                }
                return true;
            }
        }



        /// <summary>
        /// Save Plan For The Vanity Number
        /// </summary>
        /// <param name="vanityLevel"></param>
        /// <returns></returns>
        public static bool SavePlanForTheVanityNumber(int vanityLevel)
        {
            string PlanIDs = string.Empty;
            if (vanityLevel == (int)VanityLevelId.Gold)
                PlanIDs = CommonUtilites.GetBusinessSettingsByID(BusinessSettingsIDforTheGoldPlanIDs).Value ?? "";
            else if (vanityLevel == (int)VanityLevelId.Silver)
                PlanIDs = CommonUtilites.GetBusinessSettingsByID(BusinessSettingsIDforTheSilverPlanIDs).Value ?? "";
            using (SaveSelectedPlans.SCSaveSelectedPlansClient client = new SaveSelectedPlans.SCSaveSelectedPlansClient())
            {
                string SessionID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionID"] ?? "";
                string SecTokn = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] ?? "";
                string UserIP = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["UserIP"] ?? "";
                string LoginId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["LoginId"] ?? "";
                string DeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"] ?? "";
                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                {
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionID", SessionID);
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceId);
                    return client.SaveSelectedPlans(PlanIDs).Response.IsSuccess;
                }
            }
        }



        public static bool POSavePlanForTheVanityNumber(string productCode, string msisdn, int regId, WSCEntities db, string deviceId = "", bool isVip = false, int vanityLevel = 0)
        {
            POPlanServices.ResultCode resultCode;
            List<Service> services = new List<Service>();
            using (POPlanServices.POPlanServices POPlanServices = new POPlanServices.POPlanServices())
            {
                services = POPlanServices.GetServices(new Core.POPlanServices.ServiceRequest { ProductCode = Convert.ToInt32(productCode), MSISDN = msisdn }, out resultCode);
                string planIds = string.Empty;
                if (isVip)
                {
                    if (vanityLevel == (int)VanityLevelId.Gold)
                        planIds = CommonUtilites.GetBusinessSettingsByID(BusinessSettingsIDforTheGoldPlanIDs).Value ?? "";
                    else if (vanityLevel == (int)VanityLevelId.Silver)
                        planIds = CommonUtilites.GetBusinessSettingsByID(BusinessSettingsIDforTheSilverPlanIDs).Value ?? "";
                }
                else
                {
                    planIds = string.Join(",", string.Join(",", services.DistinctBy(x => x.ServiceCategory).Select(n => n.Id).ToList()));
                }
                if ((resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() && services.Count > 0) || !string.IsNullOrEmpty(planIds))
                {
                    UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                    if (userSelectedPlan == null)
                    {
                        userSelectedPlan = new UserSelectedPlan
                        {
                            RegId = regId,
                            CreationDate = DateTime.Now,
                            DeviceId = deviceId,
                            IsProductB = IsProductB,
                            IsDiscounted = true,
                            SubscriptionTypeIDs = planIds //string.Join(",", string.Join(",", services.DistinctBy(x => x.ServiceCategory).Select(n => n.Id).ToList()))
                        };
                        db.UserSelectedPlan.Add(userSelectedPlan);
                    }
                    else
                    {
                        userSelectedPlan.SubscriptionTypeIDs = planIds;//string.Join(",", services.DistinctBy(x => x.ServiceCategory).Select(n => n.Id).ToList());
                    }
                    db.SaveChanges();
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
    }
}
