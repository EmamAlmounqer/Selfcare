using System.ServiceModel;

namespace LP.WSC.Micro.DataContract.DeliveryCallback
{
    [ServiceContract]
    public interface ISCDeliveryCallback
    {
        [OperationContract]
        DeliveryCallbackResponse StartTrackingOrder(string OrderId);
    }
}
