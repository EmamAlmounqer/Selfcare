using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ChangePlansController : ApiController
    {
        // GET: ChangePlans
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="newID"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        //[System.Web.Http.Route("ChangePlan_V1")]
        public ChangePlan_V1.ChangePlanResponse ChangePlan(string MSISDN, string newID, string sessionID, string loginId)
        {
            ChangePlan_V1.ChangePlanResponse ObjResponse = null;
            using (ChangePlan_V1.SCChangePlansClient client = new ChangePlan_V1.SCChangePlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.ChangePlan(MSISDN,newID);
                }
            }
            return ObjResponse;
        }
    }
}