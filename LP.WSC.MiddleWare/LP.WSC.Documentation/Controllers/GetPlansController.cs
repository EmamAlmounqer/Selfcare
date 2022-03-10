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
    public class GetPlansController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// This method to get the Available Plans for specific MSISDN.
        /// </summary>
        /// <param name="serviceTypes">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1,2</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// /// <param name="MSISDN">the phone number</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: GetPlans_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAvailablePlans_v1")]
        public GetPlansV1.AvailablePlansResponse AvailablePlans(string serviceTypes, string sessionID, string loginId,string MSISDN =null)
        {
            GetPlansV1.AvailablePlansResponse ObjCommitResult = null;
            using (GetPlansV1.SCGetPlansClient client = new GetPlansV1.SCGetPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAvailablePlans(MSISDN,serviceTypes);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        ///This method to get the subscribed Plans for specific MSISDN.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCurrentPlans_v1")]
        public GetPlansV1.CurrentPlansResponse CurrentPlans(string MSISDN, string sessionID, string loginId)
        {
            GetPlansV1.CurrentPlansResponse ObjCommitResult = null;
            using (GetPlansV1.SCGetPlansClient client = new GetPlansV1.SCGetPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetCurrentPlans(MSISDN);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        ///  This method to get the price for package that user selected.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="subscriptionTypeIDs">the IDs of services that user selected</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPackagePrice_v1")]
        public GetPlansV1.PackagePriceResponse GetPackagePrice(string MSISDN,string subscriptionTypeIDs, string sessionID, string loginId)
        {
            GetPlansV1.PackagePriceResponse ObjCommitResult = null;
            using (GetPlansV1.SCGetPlansClient client = new GetPlansV1.SCGetPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetPackagePrice(MSISDN,subscriptionTypeIDs);
                }
            }
            return ObjCommitResult;
        }


        /// <summary>
        /// This method to get the Available Plans for specific MSISDN.
        /// </summary>
        /// <param name="serviceTypes">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1,2</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// /// <param name="MSISDN">the phone number</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: GetPlans_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAvailablePlans_v2")]
        public GetPlans_V2.AvailablePlansResponse AvailablePlans_v2(string serviceTypes, string sessionID, string loginId, string MSISDN = null)
        {
            GetPlans_V2.AvailablePlansResponse ObjCommitResult = null;
            using (GetPlans_V2.SCGetPlansClient client = new GetPlans_V2.SCGetPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAvailablePlans(MSISDN, serviceTypes);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        ///This method to get the subscribed Plans for specific MSISDN.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCurrentPlans_v2")]
        public GetPlans_V2.CurrentPlansResponse CurrentPlans_v2(string MSISDN, string sessionID, string loginId)
        {
            GetPlans_V2.CurrentPlansResponse ObjCommitResult = null;
            using (GetPlans_V2.SCGetPlansClient client = new GetPlans_V2.SCGetPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetCurrentPlans(MSISDN);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        ///  This method to get the price for package that user selected.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="subscriptionTypeIDs">the IDs of services that user selected</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPackagePrice_v2")]
        public GetPlans_V2.PackagePriceResponse GetPackagePrice_v2(string MSISDN, string subscriptionTypeIDs, string sessionID, string loginId)
        {
            GetPlans_V2.PackagePriceResponse ObjCommitResult = null;
            using (GetPlans_V2.SCGetPlansClient client = new GetPlans_V2.SCGetPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetPackagePrice(MSISDN, subscriptionTypeIDs);
                }
            }
            return ObjCommitResult;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="serviceTypes"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAvailablePlansWithBundles_v2")]
        public GetPlans_V2.AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles_v2(string serviceTypes, string sessionID, string loginId, string MSISDN = null)
        {
            GetPlans_V2.AvailablePlansWithBundlesResponse ObjCommitResult = null;
            using (GetPlans_V2.SCGetPlansClient client = new GetPlans_V2.SCGetPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
                }
            }
            return ObjCommitResult;
        }





        /// <summary>
        /// This method to get the Available Plans for specific MSISDN.
        /// </summary>
        /// <param name="serviceTypes">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1,2</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// /// <param name="MSISDN">the phone number</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: GetPlans_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAvailablePlans_v3")]
        public GetPlans_V3.AvailablePlansResponse AvailablePlans_V3(string serviceTypes, string sessionID, string loginId, string MSISDN = null)
        {
            GetPlans_V3.AvailablePlansResponse ObjCommitResult = null;
            using (GetPlans_V3.SCGetPlansV3Client client = new GetPlans_V3.SCGetPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAvailablePlans(MSISDN, serviceTypes);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method to get the Available Plans for specific MSISDN.
        /// </summary>
        /// <param name="serviceTypes">service Type:  ( VOICE-LCL = 1,SMS-LCL = 2,DATA=3,VOICE-INT=4,SMS-INT = 5,DATA-ROM = 6,SMS-ROM = 7,VOICE-IN-ROM = 8,VOICE-OUT-ROM = 9 ) you can passing this parameter like : 1,2</param>
        /// <param name="includeVanityPlan">to include vanity plans (true/false)</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: GetPlans_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAvailablePlans_v4")]
        public GetPlans_V4.AvailablePlansResponse AvailablePlans_V4(string serviceTypes, string sessionID, string loginId, string MSISDN = null,bool includeVanityPlan= false)
        {
            GetPlans_V4.AvailablePlansResponse ObjCommitResult = null;
            using (GetPlans_V4.SCGetPlansV4Client client = new GetPlans_V4.SCGetPlansV4Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAvailablePlans(MSISDN, serviceTypes, includeVanityPlan);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        ///This method to get the subscribed Plans for specific MSISDN.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCurrentPlans_v3")]
        public GetPlans_V3.CurrentPlansResponse CurrentPlans_V3(string MSISDN, string sessionID, string loginId)
        {
            GetPlans_V3.CurrentPlansResponse ObjCommitResult = null;
            using (GetPlans_V3.SCGetPlansV3Client client = new GetPlans_V3.SCGetPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetCurrentPlans(MSISDN);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        ///This method to get the subscribed Plans for specific MSISDN.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCurrentPlans_v4")]
        public GetPlans_V4.CurrentPlansResponse CurrentPlans_V4(string MSISDN, string sessionID, string loginId)
        {
            GetPlans_V4.CurrentPlansResponse ObjCommitResult = null;
            using (GetPlans_V4.SCGetPlansV4Client client = new GetPlans_V4.SCGetPlansV4Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetCurrentPlans(MSISDN);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        ///  This method to get the price for package that user selected.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="subscriptionTypeIDs">the IDs of services that user selected</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPackagePrice_v3")]
        public GetPlans_V3.PackagePriceResponse GetPackagePrice_V3(string MSISDN, string subscriptionTypeIDs, string sessionID, string loginId)
        {
            GetPlans_V3.PackagePriceResponse ObjCommitResult = null;
            using (GetPlans_V3.SCGetPlansV3Client client = new GetPlans_V3.SCGetPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetPackagePrice(MSISDN, subscriptionTypeIDs);
                }
            }
            return ObjCommitResult;
        }


        /// <summary>
        ///  This method to get the price for package that user selected.
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="subscriptionTypeIDs">the IDs of services that user selected</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPackagePrice_v4")]
        public GetPlans_V4.PackagePriceResponse GetPackagePrice_V4(string MSISDN, string subscriptionTypeIDs, string sessionID, string loginId)
        {
            GetPlans_V4.PackagePriceResponse ObjCommitResult = null;
            using (GetPlans_V4.SCGetPlansV4Client client = new GetPlans_V4.SCGetPlansV4Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetPackagePrice(MSISDN, subscriptionTypeIDs);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAvailablePlansWithBundles_v3")]
        public GetPlans_V3.AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles_V3(string MSISDN, string serviceTypes, string sessionID, string loginId)
        {
            GetPlans_V3.AvailablePlansWithBundlesResponse ObjCommitResult = null;
            using (GetPlans_V3.SCGetPlansV3Client client = new GetPlans_V3.SCGetPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="serviceTypes"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAvailablePlansWithBundles_v4")]
        public GetPlans_V4.AvailablePlansWithBundlesResponse GetAvailablePlansWithBundles_V4(string MSISDN, string serviceTypes, string sessionID, string loginId)
        {
            GetPlans_V4.AvailablePlansWithBundlesResponse ObjCommitResult = null;
            using (GetPlans_V4.SCGetPlansV4Client client = new GetPlans_V4.SCGetPlansV4Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAvailablePlansWithBundles(MSISDN, serviceTypes);
                }
            }
            return ObjCommitResult;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetNextPlanRenewal_v3")]
        public GetPlans_V3.NextPlansRenewal GetNextPlanRenewal_V3(string MSISDN, string sessionID, string loginId)
        {
            GetPlans_V3.NextPlansRenewal ObjCommitResult = null;
            using (GetPlans_V3.SCGetPlansV3Client client = new GetPlans_V3.SCGetPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetNextPlanRenewal(MSISDN);
                }
            }
            return ObjCommitResult;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetNextPlanRenewal_v4")]
        public GetPlans_V4.NextPlansRenewal GetNextPlanRenewal_V4(string MSISDN, string sessionID, string loginId)
        {
            GetPlans_V4.NextPlansRenewal ObjCommitResult = null;
            using (GetPlans_V4.SCGetPlansV4Client client = new GetPlans_V4.SCGetPlansV4Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetNextPlanRenewal(MSISDN);
                }
            }
            return ObjCommitResult;
        }


        /// <summary>
        /// /
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("IsEligibleForDoublingDataOffer_v3")]
        public GetPlans_V3.IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer_V3(string MSISDN, string sessionID, string loginId)
        {
            GetPlans_V3.IsEligibleForDoublingDataOffer ObjResult = null;
            using (GetPlans_V3.SCGetPlansV3Client client = new GetPlans_V3.SCGetPlansV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResult = client.IsEligibleForDoublingDataOffer(MSISDN);
                }
            }
            return ObjResult;
        }

 /// <summary>
        /// /
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("IsEligibleForDoublingDataOffer_v4")]
        public GetPlans_V4.IsEligibleForDoublingDataOffer IsEligibleForDoublingDataOffer_V4(string MSISDN, string sessionID, string loginId)
        {
            GetPlans_V4.IsEligibleForDoublingDataOffer ObjResult = null;
            using (GetPlans_V4.SCGetPlansV4Client client = new GetPlans_V4.SCGetPlansV4Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjResult = client.IsEligibleForDoublingDataOffer(MSISDN);
                }
            }
            return ObjResult;
        }


    }
}