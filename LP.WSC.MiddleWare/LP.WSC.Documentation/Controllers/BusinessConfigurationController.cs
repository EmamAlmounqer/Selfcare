using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{/// <summary>
/// 
/// </summary>
    public class BusinessConfigurationController : ApiController
    {   /// <summary>
        /// This method to get Business Configuration
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first) optional. </param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: Settings_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetBusinessConfiguration_v1")]
        public BusinessConfiguration_V1.SettingsResponse GetBusinessConfiguration_v1( string loginId, string sessionID=null)
        {
            BusinessConfiguration_V1.SettingsResponse ObjCheckEmailResponse = null;
            using (BusinessConfiguration_V1.SCBusinessSettingsClient client = new BusinessConfiguration_V1.SCBusinessSettingsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.GetBusinessConfiguration();
                }
            }
            return ObjCheckEmailResponse;

        }
    }
}