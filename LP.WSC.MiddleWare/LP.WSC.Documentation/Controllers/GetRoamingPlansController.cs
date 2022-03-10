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
    public class GetRoamingPlansController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {/// <summary>
     /// 
     /// </summary>
     /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
     /// <param name="loginId">header data: Login Id (need to be generated first)</param>
     /// <param name="MSISDN"></param>
     /// <returns></returns>
        // GET: GetRoamingPlans
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route(" GetCurrentRoamingDataPlans_v1")]
        public GetRoamingPlans_V1.CurrentPlansResponse GetCurrentRoamingDataPlans_v1(string sessionID, string loginId, string MSISDN )
        {
            GetRoamingPlans_V1.CurrentPlansResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetRoamingPlans_V1.SCGetRoamingPlansClient client = new GetRoamingPlans_V1.SCGetRoamingPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetCurrentRoamingDataPlans(MSISDN);
                }
            }
            return ObjGetPreDefinedBundlesResponse;


        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetRoamingDataPlans_v1")]
        public GetRoamingPlans_V1.RomaingRatingResponse GetRoamingDataPlans_v1(string sessionID, string loginId)
        {
            GetRoamingPlans_V1.RomaingRatingResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetRoamingPlans_V1.SCGetRoamingPlansClient client = new GetRoamingPlans_V1.SCGetRoamingPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetRoamingDataPlans();
                }
            }
            return ObjGetPreDefinedBundlesResponse;


        }






        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        // GET: GetRoamingPlans
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route(" GetCurrentRoamingDataPlans_v2")]
        public GetRoamingPlans_V2.CurrentPlansResponse GetCurrentRoamingDataPlans_v2(string sessionID, string loginId, string MSISDN)
        {
            GetRoamingPlans_V2.CurrentPlansResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetRoamingPlans_V2.SCGetRoamingPlansClient client = new GetRoamingPlans_V2.SCGetRoamingPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetCurrentRoamingDataPlans(MSISDN);
                }
            }
            return ObjGetPreDefinedBundlesResponse;


        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetRoamingDataPlans_v2")]
        public GetRoamingPlans_V2.RomaingRatingResponse GetRoamingDataPlans_v2(string sessionID, string loginId)
        {
            GetRoamingPlans_V2.RomaingRatingResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetRoamingPlans_V2.SCGetRoamingPlansClient client = new GetRoamingPlans_V2.SCGetRoamingPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetRoamingDataPlans();
                }
            }
            return ObjGetPreDefinedBundlesResponse;


        }

        /////////////////////////////V3/////////////////////////////

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        // GET: GetRoamingPlans
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route(" GetCurrentRoamingDataPlans_v3")]
        public GetRoamingPlans_V3.CurrentPlansResponse GetCurrentRoamingDataPlans_v3(string sessionID, string loginId, string MSISDN)
        {
            GetRoamingPlans_V3.CurrentPlansResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetRoamingPlans_V3.SCGetRoamingPlansV3Client client = new GetRoamingPlans_V3.SCGetRoamingPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetCurrentRoamingDataPlans(MSISDN);
                }
            }
            return ObjGetPreDefinedBundlesResponse;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetRoamingDataPlans_v3")]
        public GetRoamingPlans_V3.RomaingRatingResponse GetRoamingDataPlans_v3(string sessionID, string loginId)
        {
            GetRoamingPlans_V3.RomaingRatingResponse ObjGetPreDefinedBundlesResponse = null;
            using (GetRoamingPlans_V3.SCGetRoamingPlansV3Client client = new GetRoamingPlans_V3.SCGetRoamingPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetPreDefinedBundlesResponse = client.GetRoamingDataPlans();
                }
            }
            return ObjGetPreDefinedBundlesResponse;


        }
    }
}