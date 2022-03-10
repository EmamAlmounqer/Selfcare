using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.VerifyMNPNumbers;

namespace LP.WSC.ServiceAPIHost.RestWrapper.MNPNumbers.VerifyMNPNumbers
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _VerifyMNPNumbers : IVerifyMNPNumbers
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IVerifyMNPNumbers";

        private Service<ISCVerifyMNPNumbers> service;
        public _VerifyMNPNumbers()
        {
            service = new Service<ISCVerifyMNPNumbers>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public VerifyMNPNumberResponse VerifyMNPNumber(string ExternalNumber, int Operator)
        {
            VerifyMNPNumberResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.VerifyMNPNumber(ExternalNumber,Operator);
            });
            return returnData;
        }

    }
}