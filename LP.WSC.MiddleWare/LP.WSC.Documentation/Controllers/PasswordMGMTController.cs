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
    public class PasswordMGMTController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {

        /// <summary>
        /// This method validates the Verification Code. That send to user email , and this code use to set password 
        /// </summary>
        /// <param name="code">code to verify user email</param>
        /// <param name="email"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [HttpGet]
        [Route("ValidateVerificationCode_v1")]
        public PasswordMGMT_V1.booleanResult ValidateVerificationCode(string code, string loginId, string email=null, string sessionID=null)
        {
            PasswordMGMT_V1.booleanResult ObjbooleanResult = null;
            using (PasswordMGMT_V1.SCPasswordManagementClient client = new PasswordMGMT_V1.SCPasswordManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.ValidateVerificationCode(code,email);
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// This method to set user password.
        /// </summary>
        /// <param name="email">user email</param>
        /// <param name="code">code to verify user email</param>
        /// <param name="newPassword">user password</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="lang">language</param>
        /// <returns></returns>
        [HttpGet]
        [Route("SetPassword_v1")]
        public PasswordMGMT_V1.booleanResult SetPassword(string email, string code, string newPassword, string loginId, string sessionID , string lang = null)
        {
            PasswordMGMT_V1.booleanResult ObjbooleanResult = null;
            using (PasswordMGMT_V1.SCPasswordManagementClient client = new PasswordMGMT_V1.SCPasswordManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.SetPassword(email, code, newPassword, lang);
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// This method to send Verification Code. 
        /// </summary>
        /// <param name="email">user email to send Verification Code </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [HttpGet]
        [Route("SendResetPasswordEmail_V1")]
        public PasswordMGMT_V1.booleanResult SendResetPasswordEmail(string email, string loginId, string sessionID = null)
        {
            PasswordMGMT_V1.booleanResult ObjbooleanResult = null;
            using (PasswordMGMT_V1.SCPasswordManagementClient client = new PasswordMGMT_V1.SCPasswordManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.SendResetPasswordEmail(email);
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// To Change current User Password
        /// </summary>
        /// <param name="newPassword">user new password</param>
        /// <param name="oldPassword">user password</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>

        [HttpGet]
        [Route("ChangePassword_V1")]
        public PasswordMGMT_V1.booleanResult ChangePassword(string newPassword, string oldPassword, string loginId, string sessionID)
        {
            PasswordMGMT_V1.booleanResult ObjbooleanResult = null;
            using (PasswordMGMT_V1.SCPasswordManagementClient client = new PasswordMGMT_V1.SCPasswordManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.ChangePassword(newPassword, oldPassword);
                }
            }
            return ObjbooleanResult;
        }


        /// <summary>
        /// This method to Verify Password
        /// </summary>
        /// <param name="Password">Password to Verify</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [HttpGet]
        [Route("VerifyPassword_V1")]
        public PasswordMGMT_V1.booleanResult VerifyPassword(string Password, string loginId, string sessionID)
        {
            PasswordMGMT_V1.booleanResult ObjbooleanResult = null;
            using (PasswordMGMT_V1.SCPasswordManagementClient client = new PasswordMGMT_V1.SCPasswordManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.VerifyPassword(Password);
                }
            }
            return ObjbooleanResult;
        }
    }
}