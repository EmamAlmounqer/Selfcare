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
    public class ConnectController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// Connect to the service and start a new session for the client
        /// </summary>
        /// <param name="username">Api connect username</param>
        /// <param name="password">Api connect password </param>
        /// <returns></returns>
        [HttpGet]
        [Route("Connect_v1")]
        public Connect_V1.ServicesLoginData Connect(string username, string password)
        {
            Connect_V1.ServicesLoginData ObjServicesLoginData = null;
            using (Connect_V1.SCConnectClient client = new Connect_V1.SCConnectClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(string.Empty, string.Empty);
                    ObjServicesLoginData = client.Connect(username, password);
                }
            }
            return ObjServicesLoginData;
        }
    }
}
