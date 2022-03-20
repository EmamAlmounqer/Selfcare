using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.BusinessSettings;


namespace LP.WSC.ServiceAPIHost.RestWrapper.Settings
{

    public class _BusinessSettings : IBusinessSettings
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IBusinessSettings";

        private Service<ISCBusinessSettings> service;

        public _BusinessSettings()
        {
            service = new Service<ISCBusinessSettings>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public SettingsResponse GetBusinessConfiguration()
        {
            SettingsResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetBusinessConfiguration();
            });
            return returnData;
        }

        
    }
}