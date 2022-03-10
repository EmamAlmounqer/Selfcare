using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Web.Http;
//using CallDeliveryAPIs;
//using CallDeliveryAPIs.CarryDataContracts;

namespace DeliverySTCService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "DeliveryCalls" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select DeliveryCalls.svc or DeliveryCalls.svc.cs at the Solution Explorer and start debugging.
    public class DeliverySTCCalls : IDeliverySTCCallback
    {
       
        void IDeliverySTCCallback.UpdateSTCDeliveryRequest(string shipment_id, string status_code, string agent_first_name, string agent_last_name, string agent_mobile, string agent_national_id)
        {
            using (DeliverySTCCallBackService.SCDeliverySTCCallBackServicecsClient client = new DeliverySTCCallBackService.SCDeliverySTCCallBackServicecsClient())
            {
                int ETA = -1;
                int.TryParse("0", out ETA);
                 client.UpdateDeliveryRequest(shipment_id, status_code, agent_first_name, agent_last_name, agent_mobile, agent_mobile);
            }
        }
    }
}
