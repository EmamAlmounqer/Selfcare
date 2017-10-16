using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.CheckEmail;
using System.ServiceModel.Activation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.CheckEmail
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _CheckEmail : ICheckEmail
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICheckEmail";

        private Service<ISCCheckEmail> service;
        public _CheckEmail()
        {
            service = new Service<ISCCheckEmail>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public CheckEmailResponse CheckEmail(string Email)
        {
            CheckEmailResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.CheckEmail(Email);
            });
            return returnData;
        }
    }
}