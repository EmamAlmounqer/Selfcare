using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.Connect;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContract.RegisterDevice;

namespace LP.WSC.ServiceAPIHost.RestWrapper.RegisterDevice
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _RegisterDevice : IRegisterDevice
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRegisterDevice";

        private Service<ISCRegisterDevice> service;
        public _RegisterDevice()
        {
            service = new Service<ISCRegisterDevice>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public UserDevice GetCustomerReferenceAndNotification(string Param, int ID)
        {
            UserDevice returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCustomerReferenceAndNotification(Param,ID);
            });
            return returnData; ;
        }

        public booleanResult RevokePushNotificationPermission(string Token)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.RevokePushNotificationPermission(Token);
            });
            return returnData; ;
        }

        booleanResult IRegisterDevice.RegisterDevice(string Token)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.RegisterDevice(Token);
            });
            return returnData;
        }

    }
}