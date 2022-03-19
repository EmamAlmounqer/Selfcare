using LP.WSC.Micro.DataContract.DeliveryCallback;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.ServiceAPIHost.Wrapper.DeliveryProxyAPIs
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/StartTrackingOrder/V1")]
    public interface IDeliveryCallback
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "StartTrackingOrder?OrderId={OrderId}")]
        DeliveryCallbackResponse StartTrackingOrder(string OrderId);
    }
}
