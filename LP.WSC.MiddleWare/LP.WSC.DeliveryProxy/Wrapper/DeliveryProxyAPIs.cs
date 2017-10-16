using LP.WSC.Micro.DataContract.DeliveryCallback;

namespace LP.WSC.ServiceAPIHost.Wrapper.DeliveryProxyAPIs
{
    public class _DeliveryProxyAPIs : IDeliveryCallback
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IDeliveryProxyAPIs";

        private Service<ISCDeliveryCallback> service;

        public _DeliveryProxyAPIs()
        {
            service = new Service<ISCDeliveryCallback>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public DeliveryCallbackResponse StartTrackingOrder(string OrderId)
        {
            DeliveryCallbackResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.StartTrackingOrder(OrderId);
            });
            return returnData;
        } 
    }
}