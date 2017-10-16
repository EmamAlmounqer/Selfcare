using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    public class GetPackagesPricingController : ApiController
    {
        // GET: GetPackagesPricing
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPackagesPricing_V1")]
        public GetPackagesPricing_V1.GetPackagesData GetPackagesPricing(string MSISDN, string sessionID, string loginId)
        {
            GetPackagesPricing_V1.GetPackagesData ObjResponse = null;
            using (GetPackagesPricing_V1.SCGetPackagesPricingClient client = new GetPackagesPricing_V1.SCGetPackagesPricingClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetPackagesPricing(MSISDN);
                }
            }
            return ObjResponse;
        }
    }
}