using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.ExternalApis;
using VMSA.Common.AuditLog;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using System.Linq;
using RestSharp;
using System.Configuration;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContact.DeliveryShipaCallBackService;

namespace LP.WSC.Micro.DeliveryShipaCallBackService
{

    public class SCDeliveryShipaCallBackService : SCDeliveryShipaCallBackServicecs
    {
        public Boolean ShipaCallBackService(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected)
        {
            BasicHttpBinding binding = new BasicHttpBinding();

            binding.SendTimeout = TimeSpan.FromSeconds(25);

            binding.Security.Mode = BasicHttpSecurityMode.Transport;
            binding.Security.Transport.ClientCredentialType =
                                          HttpClientCredentialType.Basic;

            EndpointAddress address = new EndpointAddress("https://apwat.friendisaudi.com/DeliveryCallback.UAT/DeliveryCallBack.svc");

            ChannelFactory<cs.DeliveryCallBack.IDeliveryCallback> factory = new ChannelFactory<cs.DeliveryCallBack.IDeliveryCallback>(binding, address);

            cs.DeliveryCallBack.IDeliveryCallback proxy = factory.CreateChannel();

            //proxy.ClientCredentials.UserName.UserName = "Shipa";
            //proxy.ClientCredentials.UserName.Password = "$=9u,F#v";

            proxy.UpdateDeliveryRequest(deliverybookingID, status, eta, Longitude, Latitude, CancellationReason, CODAmountCollected);
            //using (cs.DeliveryCallBack.DeliveryCallbackClient client = new cs.DeliveryCallBack.DeliveryCallbackClient())
            //{
            //    client.ClientCredentials.UserName.UserName = @"Shipa";
            //    client.ClientCredentials.UserName.Password = @"$= 9u,F#v";

            //    client.UpdateDeliveryRequest(deliverybookingID, status, eta, Longitude, Latitude, CancellationReason, CODAmountCollected);
            //}
            return true;

        }
    }
}
