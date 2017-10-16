using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.DeliveryCallback;
using System;
using System.Collections.Generic;
using System.ServiceModel;

namespace LP.Delivery.Callback
{
    public class SCDeliveryCallback : ISCDeliveryCallback
    {
        public DeliveryCallbackResponse StartTrackingOrder(string OrderId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "OrderId", OrderId } };
            DeliveryCallbackResponse returnParam = new DeliveryCallbackResponse();
            try
            {
                CheckDeliveryStatusOpreation opration = new CheckDeliveryStatusOpreation();
                returnParam = opration.StartTrackingOrder(OrderId);
                return returnParam;
            }
            catch (FaultException ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                return returnParam;
            }
            catch (SessionTimeOutException stoe)
            {
                LP.WSC.Core.Logs.Logs.Error(stoe, null);
                returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                return returnParam;
            }
            catch (UnAuthorizedException e)
            {
                LP.WSC.Core.Logs.Logs.Error(e, null);
                returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                return returnParam;
            }
            catch (LoginIdExpireException)
            {
                returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                return returnParam;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);

                returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return returnParam;
            }
        }
    }
}
