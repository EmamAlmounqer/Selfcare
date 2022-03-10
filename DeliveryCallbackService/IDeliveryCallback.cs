using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
//using CallDeliveryAPIs;
//using CallDeliveryAPIs.CarryDataContracts;

namespace DeliveryService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IDeliveryCalls" in both code and config file together.
    [ServiceContract]
    public interface IDeliveryCallback
    {
        [OperationContract]
        void UpdateDeliveryRequest(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, int CancellationReasonID, bool CODAmountCollected);
    }

}
