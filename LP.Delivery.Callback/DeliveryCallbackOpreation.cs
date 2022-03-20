using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.DeliveryCallback;

namespace LP.Delivery.Callback
{
    public class CheckDeliveryStatusOpreation
    {
        public DeliveryCallbackResponse StartTrackingOrder(string OrderId)
        {
            DeliveryCallbackResponse response = new DeliveryCallbackResponse();
            DeliveryCallback DeliveryCallbackObj = new DeliveryCallback();
         
                if (DeliveryCallbackObj.StartTrackingOrder(OrderId))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Invalidorderid].Result;
                }
            return response;
        }
    }
}