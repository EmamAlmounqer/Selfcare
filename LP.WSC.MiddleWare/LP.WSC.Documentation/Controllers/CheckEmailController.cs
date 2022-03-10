using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;

namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class CheckEmailController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {

        /// <summary>
        /// Check entered email if it’s already registered or not
        /// </summary>
        /// <param name="email">Email to be validated</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>

        [HttpGet]
        [System.Web.Http.Route("CheckEmail_v1")]

        public CheckEmail_V1.CheckEmailResponse CheckEmail_V1(string email, string loginId, string sessionID=null)
        {
            CheckEmail_V1.CheckEmailResponse ObjCheckEmailResponse = null;
            using (CheckEmail_V1.SCCheckEmailClient client = new CheckEmail_V1.SCCheckEmailClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.CheckEmail(email); 
                }
            }
            return ObjCheckEmailResponse;
        }

    }
}
