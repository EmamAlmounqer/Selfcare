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
    public class GetScheduledActionsController : ApiController
    {

        /// <summary>
        ///  GetScheduledActions  :  Termination = 1 , Hibernation = 2
        /// </summary>
        /// <returns></returns>
        // GET: GetScheduledActions_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetScheduledActions_v1")]
        public GetScheduledActions_V1.ScheduledActions GetScheduledActions_V1(string sessionID, string loginId)
        {
            GetScheduledActions_V1.ScheduledActions ObjCheckEmailResponse = null;
            using (GetScheduledActions_V1.SCGetScheduledActionsClient client = new GetScheduledActions_V1.SCGetScheduledActionsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.GetScheduledActions();
                }
            }
            return ObjCheckEmailResponse;

        }
    }
}