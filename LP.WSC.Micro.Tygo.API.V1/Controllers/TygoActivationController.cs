using LP.Core.Utilities.CheckEligibility;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.Tygo.V1;
using LP.WSC.Micro.Tygo.API.V1.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;
using Audit = LP.WSC.Micro.Tygo.API.V1.Auditing.Audit;

namespace LP.WSC.Micro.Tygo.API.V1.Controllers
{

    /// <summary>
    /// Activation controller for Tygo orders
    /// Note: Activation targets specific TygoOrders record (per booking)
    /// Each order has its own ESimDetails record, so activation does not affect other connections
    /// This supports multiple bookings per Registration (family account)
    /// </summary>
    [RoutePrefix("api/Activation")]
    public class TygoActivationController : ApiController
    {
        

        [HttpPost]
        [Route("NafathLogin")]
        public IHttpActionResult NafathLogin([FromBody] NafathLoginRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "nationality_id_number", request?.nationality_id_number }, { "service", request?.service } };
            NafathLoginResponse returnParam = new NafathLoginResponse();

            // Validate model using data annotations
            if (!ModelState.IsValid)
            {
                return HandleInvalidModelState<NafathLoginStandardResponse>(returnParam);
            }

            var iqamaOrSaudi = IdentifyIqamaOrSaudiId.IdentifyIdTypeFromIdNumber(request.nationality_id_number, "U"); //"U" means unknown, so user is neither Saudi national snor Iqama holder

            if (iqamaOrSaudi != "S" && iqamaOrSaudi != "I")
            {
                returnParam.Response = (new ValidationMsg())[ResponseCode.CustomerNotSaudiOrIqmaHolder].Result;
                var errorResponse = StandardApiResponse<NafathLoginStandardResponse>.ErrorFromReturnResponse(returnParam);
                return Content(HttpStatusCode.BadRequest, errorResponse);
            }

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNafathOperation opration = new TygoNafathOperation())
                    {
                        returnParam = opration.NafathLogin(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.NafathLogin");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    var errorResponse = StandardApiResponse<NafathLoginStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<NafathLoginStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new NafathLoginStandardResponse
                    {
                        nafathTransactionId = returnParam.transId,
                        random = returnParam.random
                    };
                    var successResponse = StandardApiResponse<NafathLoginStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<NafathLoginStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
                }

            }
        }
        
        /// <summary>
        /// Activates a Tygo order by calling CAS activation endpoint
        /// </summary>
        /// <param name="request">Activation request containing IAMToken, iccid, tygoOrderID, VirginOrderID</param>
        /// <returns>Activation response with activation details</returns>
        /// <response code="200">Activation completed successfully</response>
        /// <response code="400">Invalid request parameters or order not in correct status</response>
        /// <response code="404">Order not found</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("CheckoutActivation")]
        public IHttpActionResult CheckoutActivation([FromBody] CheckoutActivationRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>
            {
                { "IAMToken", request?.IAMToken ?? string.Empty },
                { "iccid", request?.iccid ?? string.Empty },
                { "tygoOrderID", request?.tygoOrderID ?? string.Empty },
                { "VirginOrderID", request?.VirginOrderID ?? string.Empty }
            };

            CheckoutActivationResponse returnParam = new CheckoutActivationResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate model using data annotations
                    if (!ModelState.IsValid)
                    {
                        return HandleInvalidModelState<CheckoutActivationStandardResponse>(returnParam);
                    }

                    using (TygoOrderOperation operation = new TygoOrderOperation())
                    {
                        returnParam = operation.CheckoutActivation(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.CheckoutActivation");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    var errorResponse = StandardApiResponse<CheckoutActivationStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<CheckoutActivationStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8 && returnParam.isSucceeded && returnParam.returnData != null)
                {
                    var standardResponse = new CheckoutActivationStandardResponse
                    {
                        isSuccess = returnParam.returnData.isSuccess,
                        completed = returnParam.returnData.completed,
                        is_registered = returnParam.returnData.is_registered,
                        esim_profile_link = returnParam.returnData.esim_profile_link,
                        qr_code_url = returnParam.returnData.qr_code_url
                    };
                    var successResponse = StandardApiResponse<CheckoutActivationStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    int? errorCode = returnParam.apiStatusCode != 0 ? returnParam.apiStatusCode : returnParam.Response.Code;
                    string errorMessage = !string.IsNullOrEmpty(returnParam.errorMessage) ? returnParam.errorMessage : returnParam.Response.ErrorMessage;
                    var errorResponse = StandardApiResponse<CheckoutActivationStandardResponse>.Error(errorCode, errorMessage);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(returnParam.apiStatusCode, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
                }
            }
        }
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
