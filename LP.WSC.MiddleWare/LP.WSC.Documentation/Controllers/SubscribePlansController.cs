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
    public class SubscribePlansController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: SubscribePlans_v1
        /// <summary>
        /// This method allows the user to subscribe plan.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID">you can passing this parameter like : 1,2</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("Subscribe_v1")]
        public SubscribePlansV1.booleanResult Subscribe(string MSISDN,string ID, string sessionID, string loginId)
        {
            SubscribePlansV1.booleanResult ObjCommitResult = null;
            using (SubscribePlansV1.SubscribePlansClient client = new SubscribePlansV1.SubscribePlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.Subscribe(MSISDN,ID);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method allows the user to upgrade and downgrade subscription plan.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="newID"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ChangePlan_v1")]
        public SubscribePlansV1.booleanResult ChangePlan(string MSISDN, int newID, string sessionID, string loginId)
        {
            SubscribePlansV1.booleanResult ObjCommitResult = null;
            using (SubscribePlansV1.SubscribePlansClient client = new SubscribePlansV1.SubscribePlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.ChangePlan(MSISDN, newID);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method allows the user to stop renewal the subscription plan.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID"> you can passing this parameter like : 1,2 </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("Unsubscribe_v1")]
        public SubscribePlansV1.booleanResult Unsubscribe(string MSISDN, string ID, string sessionID, string loginId)
        {
            SubscribePlansV1.booleanResult ObjCommitResult = null;
            using (SubscribePlansV1.SubscribePlansClient client = new SubscribePlansV1.SubscribePlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.Unsubscribe(MSISDN, ID);
                }
            }
            return ObjCommitResult;
        }


        // GET: SubscribePlans_v1
        /// <summary>
        /// This method allows the user to subscribe plan.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID">you can passing this parameter like : 1,2</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("Subscribe_v2")]
        public SubscribePlansV2.SubscribeResponse Subscribe_v2(string MSISDN, string ID, string sessionID, string loginId)
        {
            SubscribePlansV2.SubscribeResponse ObjCommitResult = null;
            using (SubscribePlansV2.SubscribePlansClient client = new SubscribePlansV2.SubscribePlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.Subscribe(MSISDN, ID);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method allows the user to upgrade and downgrade subscription plan.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="newID"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ChangePlan_v2")]
        public SubscribePlansV2.ChangePlanResponse ChangePlan_v2(string MSISDN, int newID, string sessionID, string loginId)
        {
            SubscribePlansV2.ChangePlanResponse ObjCommitResult = null;
            using (SubscribePlansV2.SubscribePlansClient client = new SubscribePlansV2.SubscribePlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.ChangePlan(MSISDN, newID);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method allows the user to stop renewal the subscription plan.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID"> you can passing this parameter like : 1,2 </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("Unsubscribe_v2")]
        public SubscribePlansV2.booleanResult Unsubscribe_v2(string MSISDN, string ID, string sessionID, string loginId)
        {
            SubscribePlansV2.booleanResult ObjCommitResult = null;
            using (SubscribePlansV2.SubscribePlansClient client = new SubscribePlansV2.SubscribePlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.Unsubscribe(MSISDN, ID);
                }
            }
            return ObjCommitResult;
        }
    }
}