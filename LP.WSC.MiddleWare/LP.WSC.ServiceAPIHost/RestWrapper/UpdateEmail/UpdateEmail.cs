using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using LP.WSC.Micro.DataContract.UpdateEmail;

namespace LP.WSC.ServiceAPIHost.RestWrapper.UpdateEmail
{
    public class _UpdateEmail : IUpdateEmail
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IUpdateEmail";

        private Service<ISCUpdateEmail> service;
        public _UpdateEmail()
        {
            service = new Service<ISCUpdateEmail>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public booleanResult UpdateEmailRequest(string newEmail)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateEmailRequest(newEmail);
            });
            return returnData;
        }

        public booleanResult ConfirmUpdateEmail(string code, string oldEmail)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmUpdateEmail(code, oldEmail);
            });
            return returnData;
        }

        public booleanResult CancelEmailRequest(string newEmail)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CancelEmailRequest(newEmail);
            });
            return returnData;
        }

      
    }
}