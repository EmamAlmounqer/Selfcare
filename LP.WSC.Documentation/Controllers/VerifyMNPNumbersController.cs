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
    public class VerifyMNPNumbersController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: VerifyMNPNumbers
        /// <summary>
        /// 
        /// </summary>
        /// <param name="ExternalNumber"></param>
        /// <param name="Operator"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("VerifyMNPNumber_v1")]
        public VerifyMNPNumbers_V1.VerifyMNPNumberResponse VerifyMNPNumber(string ExternalNumber, int Operator, string loginId, string sessionID=null)
        {
            VerifyMNPNumbers_V1.VerifyMNPNumberResponse ObjCommitResult = null;
            using (VerifyMNPNumbers_V1.SCVerifyMNPNumbersClient client = new VerifyMNPNumbers_V1.SCVerifyMNPNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.VerifyMNPNumber(ExternalNumber, Operator);
                }
            }
            return ObjCommitResult;
        }
    }
}