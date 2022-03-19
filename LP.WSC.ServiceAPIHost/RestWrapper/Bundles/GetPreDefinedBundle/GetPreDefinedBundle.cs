using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;


namespace LP.WSC.ServiceAPIHost.RestWrapper.Bundles.GetPreDefinedBundle
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _GetPreDefinedBundle : IGetPreDefinedBundle
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetPreDefinedBundle";

        private Service<LP.WSC.Micro.DataContract.GetPreDefinedBundle.ISCGetPreDefinedBundle> service;

        public _GetPreDefinedBundle()
        {
            service = new Service<LP.WSC.Micro.DataContract.GetPreDefinedBundle.ISCGetPreDefinedBundle>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }



        public GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN)
        {
            GetPreDefinedBundlesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPreDefinedBundles(MSISDN);
            });
            return returnData;
        }
    }
}