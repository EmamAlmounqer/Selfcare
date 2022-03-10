using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.SubscribePreDefinedBundle;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Bundles.SubscribePreDefinedBundle
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _SubscribePreDefined : ISubscribePreDefined
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ISubscribePreDefined";

        private Service<LP.WSC.Micro.DataContract.SubscribePreDefinedBundle.ISubscribePreDefined> service;

        public _SubscribePreDefined()
        {
            service = new Service<LP.WSC.Micro.DataContract.SubscribePreDefinedBundle.ISubscribePreDefined>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }



        public booleanResult SubscribePreDefinedBundle(string MSISDN, string ID)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SubscribePreDefinedBundle(MSISDN, ID);
            });
            return returnData;
        }

        public booleanResult SaveSelectedPreDefinedBundle(string ID)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SaveSelectedPreDefinedBundle( ID);
            });
            return returnData;
        }
    }
}