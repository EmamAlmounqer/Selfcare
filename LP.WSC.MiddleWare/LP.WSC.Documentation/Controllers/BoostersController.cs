using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{/// <summary>
/// 
/// </summary>
    public class BoostersController : ApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: Boosters
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetBoosters_V1")]
        public Boosters_V1.GetBoostersResponse GetBoosters(string MSISDN, string serviceType, string sessionID, string loginId)
        {
            Boosters_V1.GetBoostersResponse ObjResponse = null;
            using (Boosters_V1.SCBoosterClient client = new Boosters_V1.SCBoosterClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {

                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetBoosters(MSISDN, serviceType);
                }
            }
            return ObjResponse;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetRecommendedBooster_V1")]
        public Boosters_V1.GetRecommendedBoosterResponse GetRecommendedBooster(string MSISDN, string serviceType, string sessionID, string loginId)
        {
            Boosters_V1.GetRecommendedBoosterResponse ObjResponse = null;
            using (Boosters_V1.SCBoosterClient client = new Boosters_V1.SCBoosterClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetRecommendedBooster(MSISDN, serviceType);
                }
            }
            return ObjResponse;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ServiceTypesLowBalanceLevels_V1")]
        public Boosters_V1.ServiceTypesLowBalanceLevelsResponse ServiceTypesLowBalanceLevels(string MSISDN, string sessionID, string loginId)
        {
            Boosters_V1.ServiceTypesLowBalanceLevelsResponse ObjResponse = null;
            using (Boosters_V1.SCBoosterClient client = new Boosters_V1.SCBoosterClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.ServiceTypesLowBalanceLevels(MSISDN);
                }
            }
            return ObjResponse;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="planId"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SubscribeBooster_V1")]
        public Boosters_V1.SubscribeBoosterResponse SubscribeBooster(string MSISDN, string planId, string sessionID, string loginId)
        {
            Boosters_V1.SubscribeBoosterResponse ObjCheckEmailResponse = null;
            using (Boosters_V1.SCBoosterClient client = new Boosters_V1.SCBoosterClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.SubscribeBooster(MSISDN, planId);
                }
            }
            return ObjCheckEmailResponse;
        }

        //////////////////////////////V2//////////////////////////////

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: Boosters
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetBoosters_V2")]
        public Boosters_V2.GetBoostersResponse GetBoosters_V2(string MSISDN, string serviceType, string sessionID, string loginId)
        {
            Boosters_V2.GetBoostersResponse ObjResponse = null;
            using (Boosters_V2.SCBoosterV2Client client = new Boosters_V2.SCBoosterV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetBoosters(MSISDN, serviceType);
                }
            }
            return ObjResponse;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceType">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetRecommendedBooster_V2")]
        public Boosters_V2.GetRecommendedBoosterResponse GetRecommendedBooster_v2(string MSISDN, string serviceType, string sessionID, string loginId)
        {
            Boosters_V2.GetRecommendedBoosterResponse ObjResponse = null;
            using (Boosters_V2.SCBoosterV2Client client = new Boosters_V2.SCBoosterV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.GetRecommendedBooster(MSISDN, serviceType);
                }
            }
            return ObjResponse;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ServiceTypesLowBalanceLevels_V2")]
        public Boosters_V2.ServiceTypesLowBalanceLevelsResponse ServiceTypesLowBalanceLevels_v2(string MSISDN, string sessionID, string loginId)
        {
            Boosters_V2.ServiceTypesLowBalanceLevelsResponse ObjResponse = null;
            using (Boosters_V2.SCBoosterV2Client client = new Boosters_V2.SCBoosterV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResponse = client.ServiceTypesLowBalanceLevels(MSISDN);
                }
            }
            return ObjResponse;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="planId"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SubscribeBooster_V2")]
        public Boosters_V2.SubscribeBoosterResponse SubscribeBooster_V2(string MSISDN, string planId, string sessionID, string loginId)
        {
            Boosters_V2.SubscribeBoosterResponse ObjCheckEmailResponse = null;
            using (Boosters_V2.SCBoosterV2Client client = new Boosters_V2.SCBoosterV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.SubscribeBooster(MSISDN, planId);
                }
            }
            return ObjCheckEmailResponse;
        }

        /// <summary>
        /// To get booster by plan ids
        /// </summary>
        /// <param name="planIds">list of plans Ids separated by commas</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetBoosterByIDs_V2")]
        public Boosters_V2.GetBoostersResponse GetBoosterByIDs_V2(string planIds, string sessionID, string loginId)
        {
            Boosters_V2.GetBoostersResponse ObjGetBoostersResponse = null;
            using (Boosters_V2.SCBoosterV2Client client = new Boosters_V2.SCBoosterV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjGetBoostersResponse = client.GetBoosterByIDs(planIds);
                }
            }
            return ObjGetBoostersResponse;
        }

        /// <summary>
        /// To get upselling booster
        /// </summary>
        /// <param name="msisdn"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetUpSellingBooster_V2_V2")]
        public Boosters_V2.GetUpSellingBoosterResponse GetUpSellingBooster_V2(string msisdn, string sessionID, string loginId)
        {
            Boosters_V2.GetUpSellingBoosterResponse objGetUpSellingBoosterResponse = null;
            using (Boosters_V2.SCBoosterV2Client client = new Boosters_V2.SCBoosterV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    objGetUpSellingBoosterResponse = client.GetUpSellingBooster(msisdn);
                }
            }
            return objGetUpSellingBoosterResponse;
        }
    }
}