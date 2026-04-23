using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.ConfirmDelivery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;


namespace LP.WSC.Micro.NBO.ConfirmDelivery.API.Controllers
{

    [RoutePrefix("")]
    public class ConfirmDeliveryController : ApiControllerMaster
    {
        /// <summary>
        /// to cancel delivery request
        /// </summary>
        /// <param name="deliverybookingID">delivery request Id</param>
        /// <param name="reason">cancel delivery reason</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-344, "Invalid Booking Id.")]
        [APIResponse(-330, "An error occurred while processing the booking, please try again in a short while.")]
        [APIResponse(-335, "You have not enough rights to cancel this booking.")]
        [APIResponse(-336, "Booking can not be cancelled. The trip has either started or ended.")]
        [APIResponse(-337, "Booking already cancelled.")]
        [APIResponse(-331, "Application can not access requested booking.")]
        [APIResponse(-345, "Booking does not exist.")]
        [APIResponse(-416, "Carry - General Error.")]
        [APIResponse(-419, "Carry - Wrong Action.")]
        [APIResponse(-420, "Carry - Empty External Id.")]
        [APIResponse(-422, "Carry - Invalid cancelation reason.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-10001, "Payment Error.")]
        [APIResponse(-360, "Spend limit reached.")]
        [APIResponse(-7011, "INSUFFICIENT FUND.")]
        [APIResponse(-7103, "Transaction blocked by fraud check.")]
        [APIResponse(-10013, "Offline Payment Failed.")]
        [APIResponse(-7249, "Invalid or missing ShipmentID.")]
        [APIResponse(-7250, "You are not authorized to perform this request.")]
        [APIResponse(-7251, "Illegal status update request.")]
        [APIResponse(-137, "Cancel delivery not allowed.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("Cancel")]
        [HttpPost]
        public ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "deliverybookingID", deliverybookingID }, { "reason", reason } };
            ConfirmdelivernowcancellationResponse returnParam = new ConfirmdelivernowcancellationResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                    {
                        returnParam = opration.ConfirmDeliverSIMNowCancellation(deliverybookingID, reason);
                        //returnParam.Response.Code = 8;
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmDeliverNowCancellation");
                        //return returnParam;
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
        /// to request delivery
        /// </summary>
        /// <param name="longitude">longitude</param>
        /// <param name="latitude">latitude</param>
        /// <param name="navigationInstruction">navigationInstruction</param>
        /// <param name="mobileNumber">mobile Number</param>
        /// <param name="customerName">customer Name</param>
        /// <param name="operation">type of operation</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-112, "Invalid OperationType.")]
        [APIResponse(-116, "this user is black list.")]
        [APIResponse(-114, "There is no delivery for this location.")]
        [APIResponse(-115, "No driver available,please try again later.")]
        [APIResponse(-7177, "There Is No Active Absher Token.")]
        [APIResponse(-400, "no driver found for delivery now. Try again later.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("DeliverSIMNow")]
        [HttpPost]
        public ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation, bool customerHasSIM)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "longitude", longitude }, { "latitude", latitude }, { "navigationInstruction", navigationInstruction }, { "mobileNumber", mobileNumber }, { "customerName", customerName }, { "operation", operation }, { "customerHasSIM", customerHasSIM } };
            ConfirmDeliveryResponse returnParam = new ConfirmDeliveryResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                    {
                        returnParam = opration.ConfirmDeliverSIMNow(longitude, latitude, navigationInstruction, mobileNumber, customerName, operation, customerHasSIM);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmDeliveryNow");
                        //return returnParam;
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
        /// Only save the delivery info in the database
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="navigationInstruction"></param>
        /// <param name="mobileNumber"></param>
        /// <param name="customerName"></param>
        /// <param name="operation"></param>
        /// <param name="customerHasSIM"></param>
        /// <param name="address"></param>
        /// <returns></returns>
        [Route("SaveDeliverSIMInfo")]
        [HttpPost]
        public SaveDeliveryInfoResponse SaveDeliverSIMInfo(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation, string address)
        {
            var returnParam = new SaveDeliveryInfoResponse();
            WebAPIResponse failedResponse;
            try
            {
                using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                {
                    returnParam = opration.SaveDeliveryInfo(longitude, latitude,
                        navigationInstruction, mobileNumber, customerName, operation, address);
                }

            }
            catch (Exception ex)
            {
                Core.Logs.Logs.Error(ex, null);
                failedResponse = new WebAPIResponse();
                failedResponse.ErrorCode = returnParam.Response.Code;
                failedResponse.ErrorMessage = ex.Message;
                SendResponse(failedResponse, HttpStatusCode.InternalServerError);
            }

            if (returnParam.Response.Code == 8)
            {
                if (string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                    HttpClientContext.Add("ResponseCode", "8");
                return SendResponse(returnParam);
            }
            else
            {
                failedResponse = new WebAPIResponse();
                failedResponse.ErrorCode = returnParam.Response.Code;
                failedResponse.ErrorMessage = returnParam.Response.ErrorMessage;
                SendResponse(failedResponse, HttpStatusCode.InternalServerError);
                return returnParam;
            }
        }
        /// <summary>
        /// cancel delivery request using online payment
        /// </summary>
        /// <param name="deliverybookingID">delivery request Id</param>
        /// <param name="CVV">CVV</param>
        /// <param name="reason">cancel delivery reason</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(10000, "Waiting Payment Identification.")]
        [APIResponse(-344, "Invalid Booking Id.")]
        [APIResponse(-345, "Booking does not exist.")]
        [APIResponse(-330, "An error occurred while processing the booking, please try again in a short while.")]
        [APIResponse(-335, "You have not enough rights to cancel this booking.")]
        [APIResponse(-336, "Booking can not be cancelled. The trip has either started or ended.")]
        [APIResponse(-337, "Booking already cancelled.")]
        [APIResponse(-331, "Application can not access requested booking.")]
        [APIResponse(-416, "Carry - General Error.")]
        [APIResponse(-419, "Carry - Wrong Action.")]
        [APIResponse(-420, "Carry - Empty External Id.")]
        [APIResponse(-422, "Carry - Invalid cancelation reason.")]
        [APIResponse(-7099, "Saved credit card not found.")]
        [APIResponse(-7100, "The credit card had been expired.")]
        [APIResponse(-10001, "Payment Error.")]
        [APIResponse(-360, "Spend limit reached.")]
        [APIResponse(-7011, "INSUFFICIENT FUND.")]
        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("CancelOnlinePayment")]
        [HttpPost]
        public CancelDeliveryOnlinePaymentResponse CancelDeliveryOnlinePayment(string deliverybookingID, string CVV, string reason)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "deliverybookingID", deliverybookingID }, { "CVV", CVV }, { "reason", reason } };


            CancelDeliveryOnlinePaymentResponse returnParam = new CancelDeliveryOnlinePaymentResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                    {
                        returnParam = opration.CancelDeliveryOnlinePayment(deliverybookingID, CVV, reason);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CancelDeliveryOnlinePayment");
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



        #region API Validation MSG

        [APIResponse(-27, "Please call login first.")]
        #endregion
        [Route("CreateOrder")]
        [HttpPost]
        public ConfirmDeliveryResponse CreateOrder(string firstName, string lastName, string contactNumber, string shortAddressCode, string city, string fullAddress)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "firstName", firstName }, { "lastName", lastName }, { "contactNumber", contactNumber }, { "shortAddressCode", shortAddressCode }, { "city", city }, { "fullAddress", fullAddress } };
            ConfirmDeliveryResponse returnParam = new ConfirmDeliveryResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConfirmDeliveryOpreation opration = new ConfirmDeliveryOpreation())
                    {
                        //returnParam = opration.ConfirmDeliverSIMNow(longitude, latitude, navigationInstruction, mobileNumber, customerName, operation, customerHasSIM);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CreateOrder");
                        //return returnParam;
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
