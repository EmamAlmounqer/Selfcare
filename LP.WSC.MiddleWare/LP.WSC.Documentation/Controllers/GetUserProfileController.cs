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
    public class GetUserProfileController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// Get User Profile data
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [HttpGet]
        [Route("UserProfileData_v1")]
        public GetUserProfile_V1.LoginData UserProfileData(string sessionID, string loginId)
        {
            GetUserProfile_V1.LoginData ObjServicesLoginData = null;

            using (GetUserProfile_V1.SCGetUserProfileClient client = new GetUserProfile_V1.SCGetUserProfileClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjServicesLoginData = client.GetUserProfile();
                }
            }
            return ObjServicesLoginData;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetFlowStatus_v1")]
        public GetUserProfile_V1.GetFlowStatusResponse GetFlowStatus(string loginId,string sessionID=null,string DeviceId=null)
        {
            GetUserProfile_V1.GetFlowStatusResponse ObjServicesLoginData = null;

            using (GetUserProfile_V1.SCGetUserProfileClient client = new GetUserProfile_V1.SCGetUserProfileClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceId);

                    ObjServicesLoginData = client.GetFlowStatus();
                }
            }
            return ObjServicesLoginData;
        }
    }
}