using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using LP.WSC.Micro.DataContact.Tygo.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Web.Http;
using VMSA.Common.AuditLog;
using Audit = LP.WSC.Micro.Tygo.API.V1.Auditing.Audit;


namespace LP.WSC.Micro.Tygo.API.V1.Controllers
{
    [RoutePrefix("api/order")]
    public class TygoOrderController : ApiController
    {
        #region Order API Endpoints

        /// <summary>
        /// Checks customer eligibility for Tygo services
        /// </summary>
        /// <param name="request">Eligibility check request containing customer details</param>
        /// <returns>Returns eligibility status</returns>
        /// <response code="200">Eligibility check completed successfully</response>
        /// <response code="400">Invalid request parameters</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("check-eligibility")]
        public IHttpActionResult CheckEligibility(CheckEligibilityRequest checkEligibilityRequest)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "IDNumber", checkEligibilityRequest.IDNumber }, { "IDType", checkEligibilityRequest.IDType }, { "NationalityID", checkEligibilityRequest.NationalityID }, { "CityId", checkEligibilityRequest.CityId } };

            CheckEligibilityResponse returnParam = new CheckEligibilityResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate required parameters
                    if (string.IsNullOrEmpty(checkEligibilityRequest.IDNumber) || string.IsNullOrEmpty(checkEligibilityRequest.IDType) ||
                        string.IsNullOrEmpty(checkEligibilityRequest.NationalityID) || string.IsNullOrEmpty(checkEligibilityRequest.CityId))
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        faildresponse = new WebAPIResponse();
                        faildresponse.ErrorCode = returnParam.Response.Code;
                        faildresponse.ErrorMessage = "All parameters are required";
                        return Content(HttpStatusCode.BadRequest, faildresponse);
                    }

                    // Validate KSA nationality requirement for Tygo
                    if (checkEligibilityRequest.NationalityID != "113") // 113 is KSA nationality code
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        faildresponse = new WebAPIResponse();
                        faildresponse.ErrorCode = returnParam.Response.Code;
                        faildresponse.ErrorMessage = "Only KSA nationals and iqama holders are eligible for Tygo services";
                        return Content(HttpStatusCode.BadRequest, faildresponse);
                    }

                    // Extract Device-id from headers
                    //Note: Replace this with the unique Identifier per user tygo will share
                    string deviceId = string.Empty;
                    if (Request.Headers.TryGetValues("Device-id", out var device))
                    {
                        deviceId = device.FirstOrDefault();
                    }

                    if (string.IsNullOrEmpty(deviceId))
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        faildresponse = new WebAPIResponse();
                        faildresponse.ErrorCode = returnParam.Response.Code;
                        faildresponse.ErrorMessage = "Device-id header is required";
                        return Content(HttpStatusCode.Unauthorized, faildresponse);
                    }

                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = tygoOperation.CheckEligibility(checkEligibilityRequest.IDNumber, checkEligibilityRequest.IDType, checkEligibilityRequest.NationalityID, checkEligibilityRequest.CityId, deviceId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.CheckEligibility");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
            }
        }


        /// <summary>
        /// Gets the order by order ID
        /// </summary>
        /// <param name="virginOrderId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-order")]
        public async Task<IHttpActionResult> GetOrderById([FromUri]string virginOrderId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>
            {
                { "OrderId", virginOrderId }
            };

            GetOrderByIdResponse returnParam = new GetOrderByIdResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = await tygoOperation.GetOrderById(virginOrderId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.GetOrderById");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
            }
        }

        /// <summary>
        /// Places a new order for Tygo services
        /// </summary>
        /// <param name="request">Order placement request containing customer and plan details</param>
        /// <returns>Returns order details with OTP information</returns>
        /// <response code="200">Order placed successfully</response>
        /// <response code="400">Invalid request parameters</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("place-order")]
        public IHttpActionResult PlaceOrder(PlaceOrderRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> 
            { 
                { "ReservationId", request?.Number?.ReservationId }, 
                { "Identifier", request?.Number?.Identifier }, 
                { "Email", request?.Customer?.Email }, 
                { "PlanId", request?.PlanId } 
            };

            PlaceOrderResponse returnParam = new PlaceOrderResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = tygoOperation.PlaceOrder(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.PlaceOrder");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
            }
        }

        /// <summary>
        /// Verifies OTP code for order confirmation
        /// </summary>
        /// <param name="request">OTP verification request containing VirginOrderId and code</param>
        /// <returns>Returns verification status</returns>
        /// <response code="200">OTP verified successfully</response>
        /// <response code="400">Invalid OTP or request parameters</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("verify-otp")]
        public IHttpActionResult VerifyOrderOtp(VerifyOrderOtpRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>
            {
                { "VirginOrderId", request?.VirginOrderId },
                { "Code", request?.Code }
            };

            VerifyOrderOtpResponse returnParam = new VerifyOrderOtpResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = tygoOperation.VerifyOrderOtp(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.PlaceOrder");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
            }
        }

        /// <summary>
        /// Resends OTP code for order verification
        /// </summary>
        /// <param name="request">OTP resend request containing order ID and contact number</param>
        /// <returns>Returns new OTP details</returns>
        /// <response code="200">OTP resent successfully</response>
        /// <response code="400">Invalid request parameters or rate limit exceeded</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("resend-order-otp")]
        public IHttpActionResult ResendOrderOtp(ResendOrderOtpRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>
            {
                { "VirginOrderId", request?.VirginOrderId }
            };

            ResendOrderOtpResponse returnParam = new ResendOrderOtpResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = tygoOperation.ResendOrderOtp(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.ResendOrderOtp");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
            }
        }

        /// <summary>
        /// Confirms order payment and updates order status
        /// </summary>
        /// <param name="request">Payment confirmation request containing payment details</param>
        /// <returns>Returns payment confirmation status</returns>
        /// <response code="200">Payment confirmed successfully</response>
        /// <response code="400">Invalid payment details or order not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("confirm-payment")]
        public IHttpActionResult ConfirmOrderPayment(ConfirmOrderPaymentRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>
            {
                { "VirginOrderId", request?.VirginOrderId },
                { "Amount", request?.Amount },
                { "PaymentStatus", request?.PaymentStatus },
                { "TygoOrderId", request?.TygoOrderId }
            };

            ConfirmOrderPaymentResponse returnParam = new ConfirmOrderPaymentResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = tygoOperation.ConfirmOrderPayment(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.ConfirmOrderPayment");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
            }
        }

        /// <summary>
        /// Cancels an existing order and releases reserved resources
        /// </summary>
        /// <param name="request">Order cancellation request containing order details</param>
        /// <returns>Returns cancellation status</returns>
        /// <response code="200">Order cancelled successfully</response>
        /// <response code="400">Invalid order details or order cannot be cancelled</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("cancel-order")]
        public IHttpActionResult CancelOrder(CancelOrderRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> 
            { 
                { "ProviderOrderId", request?.TygoOrderId ?? string.Empty },
                { "ReservedNumber", request?.ReservedNumber ?? string.Empty },
                { "IdCardNumber", request?.IdCardNumber ?? string.Empty }
            };

            CancelOrderResponse returnParam = new CancelOrderResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoOrderOperation operation = new TygoOrderOperation())
                    {
                        returnParam = operation.CancelOrder(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.CancelOrder");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return Content(HttpStatusCode.OK, returnParam);

                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    return Content(HttpStatusCode.BadRequest, faildresponse);
                }
            }
        }

        #endregion
    }
}