using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{/// <summary>
/// 
/// </summary>
    public class PlanPauseController : ApiController
    {
        // GET: PlanPause
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SchedulePausePlan_v1")]
        public PlanPause_V1.booleanResult SchedulePausePlan(string sessionID, string loginId)
        {
            PlanPause_V1.booleanResult ObjbooleanResult = null;
            using (PlanPause_V1.SCPlanPauseClient client = new PlanPause_V1.SCPlanPauseClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.SchedulePausePlan();
                }
            }
            return ObjbooleanResult;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelSchedulePausePlan_v1")]
        public PlanPause_V1.booleanResult CancelSchedulePausePlan(string sessionID, string loginId)
        {
            PlanPause_V1.booleanResult ObjbooleanResult = null;
            using (PlanPause_V1.SCPlanPauseClient client = new PlanPause_V1.SCPlanPauseClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.CancelSchedulePausePlan();
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="planIDs">you can passing this parameter like : 1,2</param>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ResumePausedPlan_v1")]
        public PlanPause_V1.ResumePausedPlanResponse ResumePausedPlan(string planIDs,string MSISDN,string sessionID, string loginId)
        {
            PlanPause_V1.ResumePausedPlanResponse ObjbooleanResult = null;
            using (PlanPause_V1.SCPlanPauseClient client = new PlanPause_V1.SCPlanPauseClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.ResumePausedPlan(planIDs,MSISDN);
                }
            }
            return ObjbooleanResult;
        }

    }
}