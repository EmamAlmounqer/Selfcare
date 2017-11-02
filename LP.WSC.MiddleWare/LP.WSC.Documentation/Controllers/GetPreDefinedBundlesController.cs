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
    public class GetPreDefinedBundlesController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: GetPreDefinedBundles
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPreDefinedBundles_v1")]
        public GetPreDefinedBundles_v1.GetPreDefinedBundlesResponse GetPreDefinedBundles_v1(string sessionID, string loginId,string MSISDN =null)
        {
            GetPreDefinedBundles_v1.GetPreDefinedBundlesResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetPreDefinedBundles_v1.SCGetPreDefinedBundleClient client = new GetPreDefinedBundles_v1.SCGetPreDefinedBundleClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetPreDefinedBundles(MSISDN);
                }
            }
            return ObjGetPreDefinedBundlesResponse;


        }
    }
}