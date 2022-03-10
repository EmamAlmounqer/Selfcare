using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class GetStarterPlanController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// This method to get starter plan.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: GetStarterPlan_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPlanData_v1")]
        public GetStarterPlanV1.PlanDataResponse GetPlanData( string loginId, string sessionID = null)
        {
            GetStarterPlanV1.PlanDataResponse ObjCheckEmailResponse = null;
            using (GetStarterPlanV1.GetPlanClient client = new GetStarterPlanV1.GetPlanClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.GetPlanData();
                }
            }
            return ObjCheckEmailResponse;

        }
    }
}