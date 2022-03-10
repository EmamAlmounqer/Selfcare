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
    public class GetUsageHistoryController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// This method to get summary of Usage history.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="planTypes">planTypes : ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1,2</param>
        /// <param name="MSISDN">MSISDN</param>
        /// <param name="fromDate">fromDate (unix time stamp format)</param>
        /// <param name="toDate">toDate(unix time stamp format)</param>
        /// <returns></returns>
        // GET: GetUsageHistory_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetUsageHistorySummary_v1")]
        public GetUsageHistory_V1.UsageHistorySummaryResponse GetUsageHistorySummary(string sessionID, string loginId, string MSISDN, string fromDate, string toDate,string planTypes=null)
        {
            GetUsageHistory_V1.UsageHistorySummaryResponse ObjUsageHistorySummaryResponse = null;
            using (GetUsageHistory_V1.SCGetUsageHistoryClient client = new GetUsageHistory_V1.SCGetUsageHistoryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjUsageHistorySummaryResponse = client.GetUsageHistorySummary(planTypes,MSISDN,fromDate,toDate);
                }
            }
            return ObjUsageHistorySummaryResponse;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <param name="planTypes"></param>
        /// <param name="MSISDN"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetUsageHistorySummary_v2")]
        public GetUsageHistory_V2.UsageHistorySummaryResponse GetUsageHistorySummary_v2(string sessionID, string loginId, string planTypes, string MSISDN, string fromDate, string toDate)
        {
            GetUsageHistory_V2.UsageHistorySummaryResponse ObjUsageHistorySummaryResponse = null;
            using (GetUsageHistory_V2.SCGetUsageHistoryClient client = new GetUsageHistory_V2.SCGetUsageHistoryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjUsageHistorySummaryResponse = client.GetUsageHistorySummary(planTypes, MSISDN, fromDate, toDate);
                }
            }
            return ObjUsageHistorySummaryResponse;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <param name="planTypes"></param>
        /// <param name="MSISDN"></param>
        /// <param name="filterId"> filterId =1 Last month, filterId=2 Current month ,filterId=3 All Times</param>

        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetUsageHistorySummary_v3")]
        public GetUsageHistory_V3.UsageHistorySummaryResponse GetUsageHistorySummary_v3(string sessionID, string loginId, string planTypes, string MSISDN,int filterId)
        {
            GetUsageHistory_V3.UsageHistorySummaryResponse ObjUsageHistorySummaryResponse = null;
            using (GetUsageHistory_V3.SCGetUsageHistoryV3Client client = new GetUsageHistory_V3.SCGetUsageHistoryV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjUsageHistorySummaryResponse = client.GetUsageHistorySummary(planTypes, MSISDN, filterId);
                }
            }
            return ObjUsageHistorySummaryResponse;

        }
    }
}
