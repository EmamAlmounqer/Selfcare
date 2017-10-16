using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.Connect;
using System.ServiceModel.Activation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Connect
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _Connect : IConnect
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IConnect";

        private Service<ISCConnect> service;
        public _Connect()
        {
            service = new Service<ISCConnect>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        ServicesLoginData IConnect.Connect(string UserName, string Password)
        {
            ServicesLoginData returnData = null;
            service.Use(client =>
            {
                returnData = client.Connect(UserName, Password);
            });
            return returnData;
        }

      
    }
}