using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.DeliveryInformation;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.DeliveryInformation
{
    public class SCDeliveryInformation : ISCDeliveryInformation,IDeliveryInformation
    {
        /// <summary>
        /// get trip information for delivery request
        /// </summary>
        /// <param name="deliveryBookingID">delivery request Id</param>
        /// <returns></returns>
        public GetDeliveryTripInformationResponse GetDeliverSIMTripInformation(string deliveryBookingID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { {"deliveryBookingID", deliveryBookingID } };
            GetDeliveryTripInformationResponse returnParam = new GetDeliveryTripInformationResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (DeliveryInformationOpreation opration = new DeliveryInformationOpreation())
                    {
                        returnParam = opration.GetDeliverSIMTripInformation(deliveryBookingID);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetDeliveryTripInformation");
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
        /// to get tracking information for delivery request
        /// </summary>
        /// <param name="deliveryBookingID">delivery request Id</param>
        /// <returns></returns>
        public GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking(string deliveryBookingID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { {"deliveryBookingID", deliveryBookingID } };


            GetDeliveryTripTrackingResponse returnParam = new GetDeliveryTripTrackingResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (DeliveryInformationOpreation opration = new DeliveryInformationOpreation())
                    {
                        returnParam = opration.GetDeliverSIMTripTracking(deliveryBookingID);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetDeliveryTripInformation");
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
        /// to get estimated time for delivery
        /// </summary>
        /// <param name="longitude">longitude</param>
        /// <param name="latitude">latitude</param>
        /// <returns></returns>
        public GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { {"longitude", longitude }, {"latitude", latitude } };


            GetnearestdriverfordelivernowResponse returnParam = new GetnearestdriverfordelivernowResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (DeliveryInformationOpreation opration = new DeliveryInformationOpreation())
                    {
                        returnParam = opration.GetETAforDeliverSIMNow(longitude, latitude);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetETAforDeliverSIMNow");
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
    }
}