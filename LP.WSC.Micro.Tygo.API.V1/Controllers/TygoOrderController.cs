using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using LP.WSC.Micro.DataContact.Tygo.V1;
using LP.WSC.Micro.Tygo.API.V1.Helpers;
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

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate model using data annotations
                    if (!ModelState.IsValid)
                    {
                        var firstError = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                            .FirstOrDefault();

                        string errorMessage = !string.IsNullOrEmpty(firstError) ? firstError : "Validation error occurred";

                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        var errorResponse = StandardApiResponse<CheckEligibilityStandardResponse>.Error(
                            returnParam.Response.Code,
                            errorMessage
                        );
                        // CheckEligibility requires additional returnData for error response
                        //CheckEligibility couldn't use the generic HandleInvalidModelState<T> method and kept its own implementation 
                        //it needs to add the returnData object that other endpoints don't require.
                        errorResponse.returnData.Add(new CheckEligibilityStandardResponse { isEligible = false });
                        return Content(HttpStatusCode.BadRequest, errorResponse);
                    }

                    // Validate required parameters
                    if (string.IsNullOrEmpty(checkEligibilityRequest.IDNumber) || string.IsNullOrEmpty(checkEligibilityRequest.IDType) ||
                        string.IsNullOrEmpty(checkEligibilityRequest.NationalityID))
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        var errorResponse = StandardApiResponse<CheckEligibilityStandardResponse>.Error(
                            returnParam.Response.Code,
                            "All parameters are required"
                        );
                        errorResponse.returnData.Add(new CheckEligibilityStandardResponse { isEligible = false });
                        return Content(HttpStatusCode.BadRequest, errorResponse);
                    }

                    // Tygo: allow KSA nationals (113) or Iqama holders (IDType "2" per TygoIdTypeCode). CAS performs final eligibility.
                    bool isKsaNational = string.Equals(checkEligibilityRequest.NationalityID, "113", StringComparison.Ordinal);
                    bool isIqamaHolder = string.Equals(checkEligibilityRequest.IDType, "2", StringComparison.Ordinal);
                    if (!isKsaNational && !isIqamaHolder)
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        var errorResponse = StandardApiResponse<CheckEligibilityStandardResponse>.Error(
                            returnParam.Response.Code,
                            "Only KSA nationals and iqama holders are eligible for Tygo services"
                        );
                        errorResponse.returnData.Add(new CheckEligibilityStandardResponse { isEligible = false });
                        return Content(HttpStatusCode.BadRequest, errorResponse);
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
                        var errorResponse = StandardApiResponse<CheckEligibilityStandardResponse>.Error(
                            returnParam.Response.Code,
                            "Device-id header is required"
                        );
                        errorResponse.returnData.Add(new CheckEligibilityStandardResponse { isEligible = false });
                        return Content(HttpStatusCode.BadRequest, errorResponse);
                    }

                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = tygoOperation.CheckEligibility(checkEligibilityRequest.IDNumber, checkEligibilityRequest.IDType, checkEligibilityRequest.NationalityID, "1", deviceId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.CheckEligibility");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    var errorResponse = StandardApiResponse<CheckEligibilityStandardResponse>.Error(
                        returnParam.Response.Code,
                        ex.Message
                    );
                    errorResponse.returnData.Add(new CheckEligibilityStandardResponse { isEligible = false });
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<CheckEligibilityStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.returnData.Add(new CheckEligibilityStandardResponse { isEligible = false });
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new CheckEligibilityStandardResponse
                    {
                        isEligible = returnParam.IsEligible
                    };
                    var successResponse = StandardApiResponse<CheckEligibilityStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<CheckEligibilityStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.returnData.Add(new CheckEligibilityStandardResponse { isEligible = false });
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Not updated the model validation as it will impact the api contract shared with tygo
                    // Note: Using manual validation for primitive [FromUri] parameters
                    // as ModelState.IsValid doesn't work reliably with primitive URI parameters
                    if (string.IsNullOrEmpty(virginOrderId))
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                        var errorResponse = StandardApiResponse<GetOrderByIdStandardResponse>.Error(
                            returnParam.Response.Code,
                            "OrderId is required"
                        );
                        return Content(HttpStatusCode.BadRequest, errorResponse);
                    }

                    // Extract Device-id from headers
                    string deviceId = string.Empty;
                    if (Request.Headers.TryGetValues("Device-id", out var device))
                    {
                        deviceId = device.FirstOrDefault();
                    }

                    if (string.IsNullOrEmpty(deviceId))
                    {
                        returnParam.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                        var errorResponse = StandardApiResponse<GetOrderByIdStandardResponse>.Error(
                            returnParam.Response.Code,
                            "Device-id header is required"
                        );
                        return Content(HttpStatusCode.Unauthorized, errorResponse);
                    }

                    using (TygoOrderOperation tygoOperation = new TygoOrderOperation())
                    {
                        returnParam = await tygoOperation.GetOrderById(virginOrderId, deviceId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.GetOrderById");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    var errorResponse = StandardApiResponse<GetOrderByIdStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<GetOrderByIdStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new GetOrderByIdStandardResponse
                    {
                        orderId = returnParam.ReturnData?.OrderId ?? "",
                        checkoutId = returnParam.ReturnData?.CheckoutId ?? "",
                        simType = returnParam.ReturnData?.SimType ?? "",
                        orderStatus = returnParam.ReturnData?.OrderStatus ?? "",
                        Number = returnParam.ReturnData?.Number,
                        ESim = returnParam.ReturnData?.ESim
                    };
                    var successResponse = StandardApiResponse<GetOrderByIdStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<GetOrderByIdStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate model using data annotations
                    if (!ModelState.IsValid)
                    {
                        return HandleInvalidModelState<PlaceOrderStandardResponse>(returnParam);
                    }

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
                    var errorResponse = StandardApiResponse<PlaceOrderStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<PlaceOrderStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new PlaceOrderStandardResponse
                    {
                        ProviderOrderId = returnParam.VirginOrderId,
                        ProviderCheckoutId = returnParam.VirginCheckoutId,
                        CurrentState = returnParam.CurrentState,
                        SimTypeId = returnParam.SimTypeId,
                        ExpiresAt = returnParam.ExpiresAt,
                        Fees = returnParam.Fees,
                        otp = returnParam.Otp != null ? new OtpStandardResponse
                        {
                            id = returnParam.Otp.Id,
                            otp_for = returnParam.Otp.OtpFor
                        } : null
                    };
                    var successResponse = StandardApiResponse<PlaceOrderStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<PlaceOrderStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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
                { "OtpId", request?.OtpId },
                { "Code", request?.Code }
            };

            VerifyOrderOtpResponse returnParam = new VerifyOrderOtpResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate model using data annotations
                    if (!ModelState.IsValid)
                    {
                        return HandleInvalidModelState<VerifyOtpStandardResponse>(returnParam);
                    }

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
                    var errorResponse = StandardApiResponse<VerifyOtpStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<VerifyOtpStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new VerifyOtpStandardResponse
                    {
                        Message = returnParam.Message ?? "OTP verified successfully"
                    };
                    var successResponse = StandardApiResponse<VerifyOtpStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<VerifyOtpStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate model using data annotations
                    if (!ModelState.IsValid)
                    {
                        return HandleInvalidModelState<ResendOtpStandardResponse>(returnParam);
                    }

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
                    var errorResponse = StandardApiResponse<ResendOtpStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<ResendOtpStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new ResendOtpStandardResponse
                    {
                        id = returnParam.Otp?.Id.ToString() ?? "",
                        otp_for = returnParam.Otp?.OtpFor ?? ""
                    };
                    var successResponse = StandardApiResponse<ResendOtpStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<ResendOtpStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate model using data annotations
                    if (!ModelState.IsValid)
                    {
                        return HandleInvalidModelState<ConfirmPaymentStandardResponse>(returnParam);
                    }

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
                    var errorResponse = StandardApiResponse<ConfirmPaymentStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<ConfirmPaymentStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new ConfirmPaymentStandardResponse
                    {
                        ProviderOrderId = returnParam.VirginOrderId,
                        TygoOrderId = returnParam.TygoOrderId,
                        IsConfirm = returnParam.IsConfirm
                    };
                    var successResponse = StandardApiResponse<ConfirmPaymentStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<ConfirmPaymentStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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
                    var errorResponse = StandardApiResponse<CancelOrderStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<CancelOrderStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new CancelOrderStandardResponse
                    {
                        OrderId = returnParam.OrderId,
                        BookedNumber = returnParam.BookedNumber,
                        IdCardNumber = returnParam.IdCardNumber,
                        IsCancelled = returnParam.IsCancelled
                    };
                    var successResponse = StandardApiResponse<CancelOrderStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<CancelOrderStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
                }
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Handles invalid model state validation by extracting error messages and returning standardized error response
        /// </summary>
        /// <typeparam name="T">The response type for the standard API response</typeparam>
        /// <param name="returnParam">Return parameter object containing response information</param>
        /// <returns>BadRequest response with validation error details</returns>
        private IHttpActionResult HandleInvalidModelState<T>(ReturnResponse returnParam)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault();

            string errorMessage = !string.IsNullOrEmpty(firstError) ? firstError : "Validation error occurred";

            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
            var errorResponse = StandardApiResponse<T>.Error(
                returnParam.Response.Code,
                errorMessage
            );
            return Content(HttpStatusCode.BadRequest, errorResponse);
        }

        #endregion
    }
}
