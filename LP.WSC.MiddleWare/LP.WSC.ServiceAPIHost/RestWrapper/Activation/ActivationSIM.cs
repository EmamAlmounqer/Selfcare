using LP.WSC.Micro.DataContract.ActivationSIM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Activation
{
   
    public class _ActivationSIM : IActivationSIM
    {
       

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IActivationSIM";

        private Service<ISCActivationSIM> service;

        public _ActivationSIM()
        {
            service = new Service<ISCActivationSIM>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public ActivationResult ActivationSIM(string bookingcode, string SIMnumber)
        {
            ActivationResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ActivationSIM(bookingcode, SIMnumber);
            });
            return returnData;
        }

        public booleanResult DeactivateSIM(string MSISDN, string reason)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.DeactivateSIM(MSISDN, reason);
            });
            return returnData;
        }

        public IsActivated IsActivated(string bookingcode)
        {
            IsActivated returnData = null;
            service.Use(client =>
            {
                returnData = client.IsActivated(bookingcode);
            });
            return returnData;
        }
    }    
}