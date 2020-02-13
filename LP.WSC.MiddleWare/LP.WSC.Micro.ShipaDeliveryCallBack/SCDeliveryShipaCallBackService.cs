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
using System.ServiceModel.Description;

namespace LP.WSC.Micro.DeliveryShipaCallBackService
{

    public class SCDeliveryShipaCallBackService : SCDeliveryShipaCallBackServicecs
    {


        public Boolean ShipaCallBackService(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected)
        {
            using (cs.DeliveryCallBack.DeliveryCallbackClient client = new cs.DeliveryCallBack.DeliveryCallbackClient())
            {
                client.ClientCredentials.UserName.UserName = "Shipa";
                client.ClientCredentials.UserName.Password = "$=9u,F#v";
                client.UpdateDeliveryRequest(deliverybookingID, status, eta, Longitude, Latitude, CancellationReason, CODAmountCollected);
            }
            return true;

        }
    }
}
