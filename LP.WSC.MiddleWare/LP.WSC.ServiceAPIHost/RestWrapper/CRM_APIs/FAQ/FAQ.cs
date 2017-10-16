using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.FAQ;

namespace LP.WSC.ServiceAPIHost.RestWrapper.CRM_APIs.FAQ
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _FAQ:IFAQ 
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IFAQ";

        private Service<ISCFAQ> service;
        public _FAQ()
        {
            service = new Service<ISCFAQ>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
  

        public CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code)
        {
            CreateTroubleTicketResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CreateTroubleTicket(email,description,code);
            });
            return returnData;
        }
    }

    public class _FAQ_V2 : IFAQ_V2
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IFAQ_V2";

        private Service<ISCFAQ_V2> service;
        public _FAQ_V2()
        {
            service = new Service<ISCFAQ_V2>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }


        public CreateTroubleTicketResult CreateTroubleTicket(string email, string description, string code, string appversion, string devicemodel, string deviceosversion)
        {
            CreateTroubleTicketResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CreateTroubleTicket(email, description, code, appversion, devicemodel, deviceosversion);
            });
            return returnData;
        }
    }

}