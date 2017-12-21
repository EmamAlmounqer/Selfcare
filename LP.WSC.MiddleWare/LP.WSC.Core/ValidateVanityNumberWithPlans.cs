using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core
{
    public class ValidateVanityNumberWithPlans
    {
        private static int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"];
        private static string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        public static bool ValidateNumberWithPaidPlan(int regId,string msisdn)
        {
            using (WSCEntities db = new WSCEntities())
            {
                UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == regId);
                if (userOldPlan!=null&& userOldPlan.ServicePaymentId != null)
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
                UserSelectedPlan userOldPlan = db.UserSelectedPlan.FirstOrDefault(p => p.RegId == regId);
                if (userOldPlan!=null&&userOldPlan.ServicePaymentId == null)
                {
                    userOldPlan.RegId = -1;
                    db.SaveChanges();
                }
                return true;
            }
        }

    }
}
