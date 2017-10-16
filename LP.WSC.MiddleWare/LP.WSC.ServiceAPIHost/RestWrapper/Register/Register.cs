using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.Register;
using System.ServiceModel.Activation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Register
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _Register : IRegister
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRegister";

        private Service<ISCRegister> service;
        public _Register()
        {
            service = new Service<ISCRegister>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public booleanResult ConfirmRegistrationEmail(string Email, string Key)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmRegistrationEmail(Email, Key);
            });
            return returnData;
        }
    }
}