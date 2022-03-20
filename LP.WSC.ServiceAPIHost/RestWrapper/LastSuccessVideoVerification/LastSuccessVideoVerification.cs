
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.Login;
using System.Runtime.Serialization;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContract.LastSuccessVideoVerification;

namespace LP.WSC.ServiceAPIHost.RestWrapper.LastSuccessVideoVerification
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _LastSuccessVideoVerification : ILastSuccessVideoVerification
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ILastSuccessVideoVerification";
      
        private Service<ISCLastSuccessVideoVerification> service;

        public _LastSuccessVideoVerification()
        {
            service = new Service<ISCLastSuccessVideoVerification>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public  LastSuccessVideoVerificationResponse GetLastSuccessVideoVerification()
        {
            LastSuccessVideoVerificationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetLastSuccessVideoVerification();
            });
            return returnData;
        }

  
    }
}