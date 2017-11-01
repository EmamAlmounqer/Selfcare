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
    public class UpdateEmailController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {/// <summary>
     /// 
     /// </summary>
     /// <param name="newEmail"></param>
     /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
     /// <param name="loginId">header data: Login Id (need to be generated first)</param>
     /// <returns></returns>
        // GET: UpdateEmail
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("UpdateEmailRequest_v1")]
        public UpdateEmail_V1.booleanResult UpdateEmailRequest_v1(string newEmail, string sessionID, string loginId)
        {
            UpdateEmail_V1.booleanResult ObjCommitResult = null;
            using (UpdateEmail_V1.SCUpdateEmailClient client = new UpdateEmail_V1.SCUpdateEmailClient())

            using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
            {
                Utility.SetWSCRequestHeader(sessionID, loginId);
                ObjCommitResult = client.UpdateEmailRequest(newEmail);
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="oldEmail"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmUpdateEmail_v1")]
        public UpdateEmail_V1.booleanResult ConfirmUpdateEmail_v1(string code,string oldEmail, string loginId,string sessionID=null)
        {
            UpdateEmail_V1.booleanResult ObjCommitResult = null;
            using (UpdateEmail_V1.SCUpdateEmailClient client = new UpdateEmail_V1.SCUpdateEmailClient())

            using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
            {
                Utility.SetWSCRequestHeader(sessionID, loginId);
                ObjCommitResult = client.ConfirmUpdateEmail(code,oldEmail);
            }
            return ObjCommitResult;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="newEmail"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelEmailRequest_v1")]
        public UpdateEmail_V1.booleanResult CancelEmailRequest_v1(string newEmail, string sessionID, string loginId)
        {
            UpdateEmail_V1.booleanResult ObjCommitResult = null;
            using (UpdateEmail_V1.SCUpdateEmailClient client = new UpdateEmail_V1.SCUpdateEmailClient())

            using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
            {
                Utility.SetWSCRequestHeader(sessionID, loginId);
                ObjCommitResult = client.CancelEmailRequest(newEmail);
            }
            return ObjCommitResult;
        }


    }
}