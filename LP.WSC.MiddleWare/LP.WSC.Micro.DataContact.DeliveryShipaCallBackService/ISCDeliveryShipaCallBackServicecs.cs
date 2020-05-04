using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.DeliveryShipaCallBackService
{
    [ServiceContract]
    public interface SCDeliveryShipaCallBackServicecs
    {
        [OperationContract]
        Boolean ShipaCallBackService(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected);

        [OperationContract]
        DataContact.DeliveryShipaCallBackService.booleanResult UpdateDeliveryRequest(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, int cancellationReasonID, bool CODAmountCollected);
    }
}