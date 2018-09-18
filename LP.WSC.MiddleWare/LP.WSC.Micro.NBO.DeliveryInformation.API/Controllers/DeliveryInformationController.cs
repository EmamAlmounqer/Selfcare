using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.DeliveryInformation;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.DeliveryInformation.API.Controllers
{

    [RoutePrefix("")]
    public class DeliveryInformationController : ApiControllerMaster
    {
        /// <summary>
        /// get trip information for delivery request
        /// </summary>
        /// <param name="deliveryBookingID">delivery request Id</param>
        /// <returns></returns>
        [Route("SIMTrip")]
        [HttpGet]
        public GetDeliveryTripInformationResponse GetDeliverSIMTripInformation(string deliveryBookingID) 
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "deliveryBookingID", deliveryBookingID } };
            GetDeliveryTripInformationResponse returnParam = new GetDeliveryTripInformationResponse();
            WebAPIResponse faildresponse;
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
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        /// <summary>
        /// to get tracking information for delivery request
        /// </summary>
        /// <param name="deliveryBookingID">delivery request Id</param>
        /// <returns></returns>
        /// <returns></returns>
        [Route("SIMTripTracking")]
        [HttpGet]
        public GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking(string deliveryBookingID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "deliveryBookingID", deliveryBookingID } };
            GetDeliveryTripTrackingResponse returnParam = new GetDeliveryTripTrackingResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (DeliveryInformationOpreation opration = new DeliveryInformationOpreation())
                    {
                        returnParam = opration.GetDeliverSIMTripTracking(deliveryBookingID);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetDeliverSIMTripTracking");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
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
        [Route("ETA")]
        [HttpGet]
        public GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "longitude", longitude }, { "latitude", latitude } };


            GetnearestdriverfordelivernowResponse returnParam = new GetnearestdriverfordelivernowResponse();
            WebAPIResponse faildresponse;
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
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
    }
}
