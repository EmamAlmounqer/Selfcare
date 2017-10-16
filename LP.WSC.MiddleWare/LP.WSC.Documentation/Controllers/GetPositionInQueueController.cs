using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    public class GetPositionInQueueController : ApiController 
    {
        /// <summary>
        /// This method to get the user position in queue.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>


        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPositionInQueue_v1")]
        public GetPositionInQueueV1.PositionInQueueResult GetPositionInQueue_V1(string sessionID, string loginId )
        {
            GetPositionInQueueV1.PositionInQueueResult ObjCheckEmailResponse = null;
            using (GetPositionInQueueV1.SCGetPositionInQueueClient client = new GetPositionInQueueV1.SCGetPositionInQueueClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.GetPositionInQueue();
                }
            }
            return ObjCheckEmailResponse;
           

        }

      
    }
}