using LP.WSC.Core.Utilites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.DeliverySTCCallBackService
{
    [ServiceContract]
    public interface SCDeliverySTCCallBackServicecs
    {
        //[OperationContract]
        //Boolean ShipaCallBackService(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected);
       
        DataContact.DeliverySTCCallBackService.booleanResult UpdateDeliveryRequest(string shipment_id, string status_code, string agent_first_name, string agent_last_name, string agent_mobile, string agent_national_id);
    }
}