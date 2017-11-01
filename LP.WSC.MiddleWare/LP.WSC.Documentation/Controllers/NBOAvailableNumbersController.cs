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
    public class NBOAvailableNumbersController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// Get default available numbers
        /// </summary>
        /// <param name="pageSize">pageSize(Count of Available Numbers to return)</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: NBOAvailableNumbers
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("NBOAvailableNumbers_v1")]
        public NBOAvailableNumbers_V1.AvailableNumbersResponse NBOAvailableNumbers(int pageSize, string loginId, string sessionID = null)
        {
            NBOAvailableNumbers_V1.AvailableNumbersResponse ObjLoginResponse = null;
            using (NBOAvailableNumbers_V1.SCAvailableNumbersClient client = new NBOAvailableNumbers_V1.SCAvailableNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetAvailableNumbers(pageSize);
                }
            }
            return ObjLoginResponse;
        }
    }

}