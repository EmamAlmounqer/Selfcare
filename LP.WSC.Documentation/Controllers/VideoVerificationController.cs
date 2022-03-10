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
    public class VideoVerificationController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: VideoVerification
        /// <summary>
        /// 
        /// </summary>
        /// <param name="UserIP"></param>
        /// <param name="lang"></param>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("VideoVerification_v1")]
        public VideoVerification_V1.GetVideoVerificationQueueIDResponse VideoVerification_v1(string loginId, string sessionID,string lang,string UserIP )
        {
            VideoVerification_V1.GetVideoVerificationQueueIDResponse ObjGetVideoVerificationQueueIDResponse = null;
            using (VideoVerification_V1.SCVideoVerificationClient client = new VideoVerification_V1.SCVideoVerificationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId,string.Empty,lang);
                    ObjGetVideoVerificationQueueIDResponse = client.GetVideoVerificationQueueID();
                }
            }
            return ObjGetVideoVerificationQueueIDResponse;
        }
    }

}