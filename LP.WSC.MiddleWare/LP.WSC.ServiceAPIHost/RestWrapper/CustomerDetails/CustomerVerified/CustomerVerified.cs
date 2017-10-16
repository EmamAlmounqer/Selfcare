using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.Connect;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContract.IsCustomerVerified;

namespace LP.WSC.ServiceAPIHost.RestWrapper.CustomerVerified
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _CustomerVerified : ICustomerVerified
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICustomerVerified";

        private Service<ISCIsCustomerVerified> service;
        public _CustomerVerified()
        {
            service = new Service<ISCIsCustomerVerified>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public Micro.DataContract.IsCustomerVerified.CheckCustomerVerifiedResponse CheckCustomerVerified()
        {
            CheckCustomerVerifiedResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.CheckCustomerVerified();
            });
            return returnData;
        }
    }
}