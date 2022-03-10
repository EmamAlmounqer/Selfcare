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
    public class IsCustomerVerifiedController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: IsCustomerVerified
        /// <summary>
        /// CheckCustomerVerified
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CheckCustomerVerified_v1")]
        public IsCustomerVerified_V1.CheckCustomerVerifiedResponse CheckCustomerVerified(string sessionID, string loginId)
        {
            IsCustomerVerified_V1.CheckCustomerVerifiedResponse ObjServicesLoginData = null;

            using (IsCustomerVerified_V1.SCIsCustomerVerifiedClient client = new IsCustomerVerified_V1.SCIsCustomerVerifiedClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjServicesLoginData = client.CheckCustomerVerified();
                }
            }
            return ObjServicesLoginData;
        }
    }
}