using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    public class GetPreDefinedBundlesController : ApiController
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
        public GetPreDefinedBundles_v1.GetPreDefinedBundlesResponse GetPreDefinedBundles_v1(string sessionID, string loginId,string msisdn =null)
        {
            GetPreDefinedBundles_v1.GetPreDefinedBundlesResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetPreDefinedBundles_v1.SCGetPreDefinedBundleClient client = new GetPreDefinedBundles_v1.SCGetPreDefinedBundleClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetPreDefinedBundles(msisdn);
                }
            }
            return ObjGetPreDefinedBundlesResponse;


        }

        // GET: GetPreDefinedBundles
        /// <summary>
        /// To get predefined bundles
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN">Phone Number</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPreDefinedBundles_v3")]
        public GetPreDefinedBundle_V3.GetPreDefinedBundlesResponse GetPreDefinedBundles_v3(string sessionID, string loginId, string msisdn = null)
        {
            GetPreDefinedBundle_V3.GetPreDefinedBundlesResponse objGetPreDefinedBundlesResponse = null;
            using (GetPreDefinedBundle_V3.SCGetPreDefinedBundleV3Client client = new GetPreDefinedBundle_V3.SCGetPreDefinedBundleV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    objGetPreDefinedBundlesResponse = client.GetPreDefinedBundles(msisdn);
                }
            }
            return objGetPreDefinedBundlesResponse;
        }

        // GET: GetPreDefinedBundles
        /// <summary>
        /// to get predefined bundles
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN">Phone Number</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPreDefinedBundles_v4")]
        public GetPreDefinedBundle_V4.GetPreDefinedBundlesResponse GetPreDefinedBundles_v4(string sessionID, string loginId, string msisdn = null)
        {
            GetPreDefinedBundle_V4.GetPreDefinedBundlesResponse objGetPreDefinedBundlesResponse = null;
            using (GetPreDefinedBundle_V4.SCGetPreDefinedBundleV3Client client = new GetPreDefinedBundle_V4.SCGetPreDefinedBundleV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    objGetPreDefinedBundlesResponse = client.GetPreDefinedBundles(msisdn);
                }
            }
            return objGetPreDefinedBundlesResponse;
        }
    }
}