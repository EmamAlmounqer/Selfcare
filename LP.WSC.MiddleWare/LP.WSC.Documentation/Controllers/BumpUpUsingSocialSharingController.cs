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
    public class BumpUpUsingSocialSharingController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: BumpUpUsingSocialSharing_v1
        /// <summary>
        /// Bump Up Using Social Sharing
        /// </summary>
        /// <param name="SocialSharingType">
        /// Type of social sharing Represent as(
        /// Facebook Sharing = 1,
        /// Google Sharing = 2,
        /// Instagram Sharing = 7,
        /// Twitter Sharing = 8,  
        /// WhatsApp Sharing=9,
        /// Viber Sharing=10,
        /// Email Sharing=11,
        /// SMS Sharing=12,
        /// FacebookMessenger Sharing=13,
        /// SnapChat Sharing=14
        /// )
        /// </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("QueueBumpUpUsingSocialSharing_v1")]

        public BumpUpUsingSocialSharingV1.booleanResult QueueBumpUpUsingSocialSharing_V1(int SocialSharingType, string sessionID, string loginId)
        {
            BumpUpUsingSocialSharingV1.booleanResult ObjCheckEmailResponse = null;
            using (BumpUpUsingSocialSharingV1.SCSocialSharingBumpUpClient client = new BumpUpUsingSocialSharingV1.SCSocialSharingBumpUpClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.QueueBumpUpUsingSocialSharing(SocialSharingType);
                }
            }
            return ObjCheckEmailResponse;

        }
    }
}
