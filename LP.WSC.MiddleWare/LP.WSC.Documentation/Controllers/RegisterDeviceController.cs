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
    public class RegisterDeviceController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {   /// <summary>
        /// Register Device 
        /// </summary>
        /// <param name="Token">is an identifier for the  Push Notification System</param>
        /// <param name="DeviceID">unique device ID number </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: RegisterDevice_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RegisterDevice_v1")]
        public RegisterDevice_V1.booleanResult RegisterDevice(string Token, string DeviceID, string loginId, string sessionID = null)
        {
            RegisterDevice_V1.booleanResult ObjLoginResponse = null;

            using (RegisterDevice_V1.SCRegisterDeviceClient client = new RegisterDevice_V1.SCRegisterDeviceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjLoginResponse = client.RegisterDevice(Token);
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// Revoke Push Notification Permission
        /// </summary>
        /// <param name="Token">is an identifier for the  Push Notification System</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RevokePushNotificationPermission_v1")]
        public RegisterDevice_V1.booleanResult RevokePushNotificationPermission(string Token)
        {
            RegisterDevice_V1.booleanResult ObjLoginResponse = null;

            using (RegisterDevice_V1.SCRegisterDeviceClient client = new RegisterDevice_V1.SCRegisterDeviceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                  
                    ObjLoginResponse = client.RevokePushNotificationPermission(Token);
                }
            }
            return ObjLoginResponse;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="email">email</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCustomerReferenceAndNotification_v1")]
        public RegisterDevice_V1.UserDevice GetCustomerReferenceAndNotification(string email)
        {
            RegisterDevice_V1.UserDevice ObjLoginResponse = null;

            using (RegisterDevice_V1.SCRegisterDeviceClient client = new RegisterDevice_V1.SCRegisterDeviceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {

                    ObjLoginResponse = client.GetCustomerReferenceAndNotification(email, 3);
                }
            }
            return ObjLoginResponse;
        }
    }
}