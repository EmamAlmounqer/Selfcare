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
    public class SubscribePreDefinedBundleController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: SubscribePreDefinedBundle
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="ID"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SubscribePreDefinedBundle_v1")]
        public SubscribePreDefinedBundle_V1.booleanResult SubscribePreDefinedBundle(string MSISDN, string ID, string sessionID, string loginId)
        {
            SubscribePreDefinedBundle_V1.booleanResult ObjCommitResult = null;
            using (SubscribePreDefinedBundle_V1.SubscribePreDefinedClient client = new SubscribePreDefinedBundle_V1.SubscribePreDefinedClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.SubscribePreDefinedBundle(MSISDN, ID);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="DeviceID"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SaveSelectedPreDefinedBundle_v1")]
        public SubscribePreDefinedBundle_V1.booleanResult SaveSelectedPreDefinedBundle( string ID, string loginId, string DeviceID = null, string sessionID = null)
        {
            SubscribePreDefinedBundle_V1.booleanResult ObjCommitResult = null;
            using (SubscribePreDefinedBundle_V1.SubscribePreDefinedClient client = new SubscribePreDefinedBundle_V1.SubscribePreDefinedClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId,DeviceID);
                    ObjCommitResult = client.SaveSelectedPreDefinedBundle(ID);
                }
            }
            return ObjCommitResult;
        }
    }
}