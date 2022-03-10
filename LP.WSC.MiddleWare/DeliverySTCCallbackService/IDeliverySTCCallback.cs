using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Web.Http;
//using CallDeliveryAPIs;
//using CallDeliveryAPIs.CarryDataContracts;

namespace DeliverySTCService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IDeliveryCalls" in both code and config file together.
    [ServiceContract]
    public interface IDeliverySTCCallback
    {
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped, /*BodyStyle = WebMessageBodyStyle.WrappedRequest,*/ RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json/*, UriTemplate = "UpdateSTCDeliveryRequest"*/)]
        void UpdateSTCDeliveryRequest(string shipment_id, string status_code, string agent_first_name, string agent_last_name, string agent_mobile, string agent_national_id);
    }

}
