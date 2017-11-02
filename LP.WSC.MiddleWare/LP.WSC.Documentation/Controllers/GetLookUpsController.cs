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
    public class GetLookUpsController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {/// <summary>
    /// 
    /// </summary>
    /// <param name="sessionID"></param>
    /// <param name="loginId"></param>
    /// <param name="lang"></param>
    /// <returns></returns>
        // GET: GetLookUps
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCountry_v1")]
        public GetLookUps.GetCountryResponse GetCountry_v1( string loginId, string sessionID = null, string lang="en")
        {
            GetLookUps.GetCountryResponse ObjCheckEmailResponse = null;
            using (GetLookUps.GetLookUpsClient client = new GetLookUps.GetLookUpsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.GetCountry(lang);
                }
            }
            return ObjCheckEmailResponse;

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetChangeNumberFees_v1")]
        public GetLookUps.GetChangeNumberFeesResponse GetChangeNumberFees_v1(string loginId, string sessionID )
        {
            GetLookUps.GetChangeNumberFeesResponse ObjChangeNumberFeesResponse = null;
            using (GetLookUps.GetLookUpsClient client = new GetLookUps.GetLookUpsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjChangeNumberFeesResponse = client.GetChangeNumberFees();
                }
            }
            return ObjChangeNumberFeesResponse;

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetdeliveryCancellationFees_v1")]
        public GetLookUps.GetdeliveryCancellationFeesResponse GetdeliveryCancellationFees_v1(string loginId, string sessionID)
        {
            GetLookUps.GetdeliveryCancellationFeesResponse ObjChangeNumberFeesResponse = null;
            using (GetLookUps.GetLookUpsClient client = new GetLookUps.GetLookUpsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjChangeNumberFeesResponse = client.GetdeliveryCancellationFees();
                }
            }
            return ObjChangeNumberFeesResponse;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCurrentDateTime_v1")]
        public GetLookUps.GetCurrentDateTimeResponse GetCurrentDateTime_v1(string loginId, string sessionID=null)
        {
            GetLookUps.GetCurrentDateTimeResponse ObjChangeNumberFeesResponse = null;
            using (GetLookUps.GetLookUpsClient client = new GetLookUps.GetLookUpsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjChangeNumberFeesResponse = client.GetCurrentDateTime();
                }
            }
            return ObjChangeNumberFeesResponse;

        }
    }
}