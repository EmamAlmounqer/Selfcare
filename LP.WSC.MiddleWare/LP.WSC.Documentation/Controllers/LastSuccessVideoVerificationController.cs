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
    public class LastSuccessVideoVerificationController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: LastSuccessVideoVerification
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetLastSuccessVideoVerification_v1")]
        public LastSuccessVideoVerification_V1.LastSuccessVideoVerificationResponse GetLastSuccessVideoVerification( string sessionID, string loginId)
        {
            LastSuccessVideoVerification_V1.LastSuccessVideoVerificationResponse ObjCommitResult = null;
            using (LastSuccessVideoVerification_V1.SCLastSuccessVideoVerificationClient client = new LastSuccessVideoVerification_V1.SCLastSuccessVideoVerificationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetLastSuccessVideoVerification();
                }
            }
            return ObjCommitResult;
        }
    }
}