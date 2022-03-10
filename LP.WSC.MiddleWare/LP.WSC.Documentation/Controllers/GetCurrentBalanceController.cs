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
    public class GetCurrentBalanceController : ApiController
    {
        /// <summary>
        /// This method to get user balance
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: GetCurrentBalance_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCurrentBalance_v1")]
        public GetCurrentBalance_V1.CurrentBalanceResponse GetCurrentBalance_v1(string MSISDN, string sessionID, string loginId)
        {
            GetCurrentBalance_V1.CurrentBalanceResponse ObjCheckEmailResponse = null;
            using (GetCurrentBalance_V1.SCCurrentBalanceClient client = new GetCurrentBalance_V1.SCCurrentBalanceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.GetCurrentBalance(MSISDN);
                }
            }
            return ObjCheckEmailResponse;

        }
    }

}