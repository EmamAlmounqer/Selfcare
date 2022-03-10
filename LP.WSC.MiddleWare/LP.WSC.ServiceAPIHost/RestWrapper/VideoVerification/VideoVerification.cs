using LP.WSC.Micro.DataContract.VideoVerification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.VideoVerification
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _VideoVerification:IVideoVerification
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IVideoVerification";

        private Service<ISCVideoVerification> service;
        public _VideoVerification()
        {
            service = new Service<ISCVideoVerification>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetVideoVerificationQueueIDResponse GetVideoVerificationQueueID()
        {
            GetVideoVerificationQueueIDResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetVideoVerificationQueueID();
            });
            return returnData;
        }
    }
}