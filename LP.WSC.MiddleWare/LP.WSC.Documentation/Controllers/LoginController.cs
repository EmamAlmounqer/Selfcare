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
    public class LoginController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// This method allows the user login to application , in order to use the APIs
        /// </summary>
        /// <param name="email">user email</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="DeviceID">unique device ID number </param>
        /// <param name="Password">user password</param>
        /// <param name="Lang">language (ar,en) - optional</param>
        /// <returns></returns>

        [HttpGet]
      [Route("Login_v1")]
        public Login_V1.LoginData Login_V1(string email, string loginId,string DeviceID, string Password=null,string Lang=null)
        {
            string sessionID = null;
            Login_V1.LoginData ObjLoginResponse = null;
            using (Login_V1.SCLoginClient client = new Login_V1.SCLoginClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjLoginResponse = client.Login(email,Password,Lang);
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// LogOut
        /// </summary>
        /// <param name="sessionID">Session Id (need to be generated first)</param>
        /// <param name="loginId">Login Id (need to be generated first)</param>
        /// <param name="AllSession">Not required</param>
        /// <returns></returns>
        [HttpGet]
        [Route("LogOut_v1")]
        public Login_V1.booleanResult LogOut(string loginId, string sessionID , bool AllSession = false )
        {
            Login_V1.booleanResult ObjLoginResponse = null;
            using (Login_V1.SCLoginClient client = new Login_V1.SCLoginClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.LogOut(AllSession);
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Email"></param>
        /// <param name="Password"></param>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("UnRegistr_v1")]
        public Login_V1.booleanResult UnRegistr(string Email,string Password,string loginId, string sessionID = null)
        {
            Login_V1.booleanResult ObjLoginResponse = null;
            using (Login_V1.SCLoginClient client = new Login_V1.SCLoginClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.UnRegistr(Email,Password);
                }
            }
            return ObjLoginResponse;
        }

    }
}