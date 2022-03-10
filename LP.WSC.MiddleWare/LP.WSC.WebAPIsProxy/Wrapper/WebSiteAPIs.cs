using DataContract.WebSiteAPIs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace LP.WSC.ServiceAPIHost.Wrapper.WebSiteAPIs
{

    public class _WebSiteAPIs : IWebSiteAPIs
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IWebSiteAPIs";

        private Service<ISCWebSiteAPIs> service;

        public _WebSiteAPIs()
        {
            service = new Service<ISCWebSiteAPIs>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetPlansAndPricingTableResponse GetPlansAndPricingTable()
        {
            GetPlansAndPricingTableResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPlansAndPricingTable();
            });
            return returnData;
        }

        public booleanResult SendDirectLink(string phoneNumber, string email)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SendDirectLink(phoneNumber, email);
            });
            return returnData;
        }
    }
}