using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.ConfirmDelivery;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.ConfirmDeliveryV2
{
    public class SCConfirmDelivery : ISCConfirmDelivery,IConfirmDelivery
    {
        /// <summary>
        /// to cancel delivery request
        /// </summary>
        /// <param name="deliverybookingID">delivery request Id</param>
        /// <param name="reason">cancel delivery reason</param>
        /// <returns></returns>
        public ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { {"deliverybookingID", deliverybookingID }, { "reason", reason  } };
            ConfirmdelivernowcancellationResponse returnParam = new ConfirmdelivernowcancellationResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                    {
                        returnParam = opration.ConfirmDeliverSIMNowCancellation(deliverybookingID, reason);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmDeliverNowCancellation");
                        return returnParam;
                    }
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
        /// <summary>
        /// to request delivery
        /// </summary>
        /// <param name="longitude">longitude</param>
        /// <param name="latitude">latitude</param>
        /// <param name="navigationInstruction">navigationInstruction</param>
        /// <param name="mobileNumber">mobile Number</param>
        /// <param name="customerName">customer Name</param>
        /// <param name="operation">type of operation</param>
        /// <returns></returns>
        public ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber,string customerName,int operation,bool customerHasSIM)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { {"longitude", longitude }, {"latitude", latitude }, {"navigationInstruction", navigationInstruction }, {"mobileNumber", mobileNumber } , {"customerName", customerName }, { "operation", operation }, { "customerHasSIM", customerHasSIM } };
            ConfirmDeliveryResponse returnParam = new ConfirmDeliveryResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                    {
                        returnParam = opration.ConfirmDeliverSIMNow(longitude, latitude, navigationInstruction, mobileNumber,customerName,operation, customerHasSIM);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmDeliveryNow");
                        return returnParam;
                    }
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
        /// <summary>
        /// cancel delivery request using online payment
        /// </summary>
        /// <param name="deliverybookingID">delivery request Id</param>
        /// <param name="CVV">CVV</param>
        /// <param name="reason">cancel delivery reason</param>
        /// <returns></returns>
        public CancelDeliveryOnlinePaymentResponse CancelDeliveryOnlinePayment(string deliverybookingID, string CVV, string reason)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "deliverybookingID", deliverybookingID }, {"CVV",CVV},{ "reason", reason } };


            CancelDeliveryOnlinePaymentResponse returnParam = new CancelDeliveryOnlinePaymentResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                    {
                        returnParam = opration.CancelDeliveryOnlinePayment(deliverybookingID,CVV, reason);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CancelDeliveryOnlinePayment");
                        return returnParam;
                    }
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
}
