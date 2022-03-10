using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetUserProfile;
using System.ServiceModel.Activation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetUserProfile
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _GetUserProfile : IGetUserProfile
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetUserProfile";

        private Service<ISCGetUserProfile> service;
        public _GetUserProfile()
        {
            service = new Service<ISCGetUserProfile>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public LoginData GetUserProfile()
        {
            LoginData returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUserProfile();
            });
            return returnData;
        }
        public GetFlowStatusResponse GetFlowStatus()
        {
            GetFlowStatusResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetFlowStatus();
            });
            return returnData;
        }
    }
}