using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.V1;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.Tygo.API.V1.Auditing;
using Audit = LP.WSC.Micro.Tygo.API.V1.Auditing.Audit;


namespace LP.WSC.Micro.Tygo.API.V1.Controllers
{
    [RoutePrefix("")]
    public class TygoController : ApiController
    {

        #region Number API Endpoints
        /// <summary>
        /// Retrieves a list of available phone numbers with vanity level filtering and pagination
        /// </summary>
        /// <param name="pageNumber">Page number for pagination</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="vanityLevelIDs">Comma-separated list of vanity level IDs</param>
        /// <returns>Returns a list of available numbers with their vanity levels</returns>
        /// <response code="200">Successfully retrieved available numbers</response>
        /// <response code="500">Internal server error occurred</response>
        /// <example>
        /// GET /Tygo/Numbers/AvailableNumbers?pageNumber=1&pageSize=10&vanityLevelIDs=1,2,3
        /// </example>
   
       [HttpGet]
       [Route("Numbers/AvailableNumbers")]
        public IHttpActionResult GetAvailableNumbers(int pageNumber, int pageSize, string vanityLevelIDs)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "pageNumber", pageNumber }, { "pageSize", pageSize }, { "vanityLevelIDs", vanityLevelIDs } };

            AvailableNumbersWithVanityLevelResponse returnParam = new AvailableNumbersWithVanityLevelResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNumberOperation opration = new TygoNumberOperation())
                    {
                        returnParam = opration.GetAvailableNumbersByVanityId(pageNumber, pageSize, vanityLevelIDs);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.AvailableNumbers");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.Unauthorized, faildresponse);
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
        /// Reserves a specific phone number for a device
        /// </summary>
        /// <param name="MSISDN">The phone number to reserve</param>
        /// <returns>Returns booking code and reservation date if successful</returns>
        /// <response code="200">Number successfully reserved</response>
        /// <response code="401">Invalid MSISDN or reservation failed</response>
        /// <response code="500">Internal server error occurred</response>
        /// <example>
        /// POST /Tygo/Numbers/ReserveNumber
        /// Content-Type: application/x-www-form-urlencoded
        /// Device-id: device123
        /// 
        /// MSISDN=966501234567
        /// </example>
        [HttpPost]
        [Route("Numbers/ReserveNumber")]
        public IHttpActionResult ReserveNumber(string MSISDN)
        {
           
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
        
            ReserveNumberResponse returnParam = new ReserveNumberResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNumberOperation opration = new TygoNumberOperation())
                    {
                        returnParam = opration.ReserveNumber(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.Reserve");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.Unauthorized, faildresponse);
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
        /// Removes the reservation for a specific phone number
        /// </summary>
        /// <param name="MSISDN">The phone number to unreserve</param>
        /// <returns>Returns success status if unreservation is successful</returns>
        /// <response code="200">Number successfully unreserved</response>
        /// <response code="500">Internal server error occurred</response>
        /// <example>
        /// POST /Tygo/Numbers/UnreserveNumber
        /// Content-Type: application/x-www-form-urlencoded
        /// Device-id: device123
        /// 
        /// MSISDN=966501234567
        /// </example>
        [HttpPost]
        [Route("Numbers/UnreserveNumber")]
        public IHttpActionResult UnreserveNumber(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
           

                      booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNumberOperation opration = new TygoNumberOperation())
                    {
                        returnParam = opration.UnReserveNumber(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.UnReserve");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.Unauthorized, faildresponse);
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
        /// Extends the reservation period for a specific phone number
        /// </summary>
        /// <param name="MSISDN">The phone number to extend reservation for</param>
        /// <returns>Returns success status if extension is successful</returns>
        /// <response code="200">Reservation successfully extended</response>
        /// <response code="500">Internal server error occurred</response>
        /// <example>
        /// POST /Tygo/Numbers/ExtendNumberReservation
        /// Content-Type: application/x-www-form-urlencoded
        /// Device-id: device123
        /// 
        /// MSISDN=966501234567
        /// </example>
        [HttpPost]
        [Route("Numbers/ExtendNumberReservation")]
        public IHttpActionResult ExtendNumberReservation(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNumberOperation opration = new TygoNumberOperation())
                    {
                        returnParam = opration.ExtendNumberReservation(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.ExtendReservation");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.Unauthorized, faildresponse);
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
        #endregion

        [HttpPost]
        [Route("Register")]
        public IHttpActionResult Register()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoRegistrationOperation opration = new TygoRegistrationOperation())
                    {
                        returnParam = opration.Register();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.Register");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    return Content(HttpStatusCode.Unauthorized, faildresponse);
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


        #region Get Plans API Endpoint

        /// <summary>
        /// Retrieves predefined plans/bundles for specific product codes
        /// </summary>
        /// <param name="productCodes">Comma-separated list of product codes (default: "1")</param>
        /// <returns>Returns a list of predefined bundles with pricing, validity, and plan details</returns>
        /// <response code="200">Successfully retrieved plans</response>
        /// <response code="500">Internal server error occurred</response>
        /// <example>
        /// GET /Tygo/v1/Plans?productCodes=1,2,3
        /// </example>
        // GET: /tygo/v1/Plans
        [Route("Plans")]
        [HttpGet]
        public IHttpActionResult GetPlans(string productCodes = "1")
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "productCodes", productCodes } };
            GetTygoPreDefinedBundlesByProductCodeResponse getPreDefinedBundlesResponse = new GetTygoPreDefinedBundlesByProductCodeResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (TygoPlansOperation getPreDefinedBundleOperation = new TygoPlansOperation())
                    {
                        getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundlesByProductCode(productCodes);
                        outParam.Add("returnParam", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPlans");
                    }
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message);
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return InternalServerError(ex);
                }
                if (getPreDefinedBundlesResponse.Response.Code == 8)
                    return Ok(getPreDefinedBundlesResponse);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    return Content(HttpStatusCode.InternalServerError, faildresponse);
                }
            }
        }
        #endregion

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
        [Route("Order/CheckEligibility")]
        public IHttpActionResult CheckEligibility(CheckEligibilityRequest request)
        {
            //NOTE: This is a placeholder implementation. Replace with actual eligibility logic.
            return Ok();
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
        [Route("Order/PlaceOrder")]
        public IHttpActionResult PlaceOrder(PlaceOrderRequest request)
        {
            //NOTE: This is a placeholder implementation. Replace with actual order placement logic.
            return Ok();
        }

        /// <summary>
        /// Verifies OTP code for order confirmation
        /// </summary>
        /// <param name="request">OTP verification request containing OTP ID and code</param>
        /// <returns>Returns verification status</returns>
        /// <response code="200">OTP verified successfully</response>
        /// <response code="400">Invalid OTP or request parameters</response>
        /// <response code="500">Internal server error occurred</response>
        [HttpPost]
        [Route("Order/verifyOTP")]
        public IHttpActionResult VerifyOrderOtp(VerifyOrderOtpRequest request)
        {
            //NOTE: This is a placeholder implementation. Replace with actual OTP verification logic.
            return Ok();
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
        [Route("Order/ResendOrderOtp")]
        public IHttpActionResult ResendOrderOtp(ResendOrderOtpRequest request)
        {
            //NOTE: This is a placeholder implementation. Replace with actual OTP resend logic.
            return Ok();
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
        [Route("Order/confirmPayment")]
        public IHttpActionResult ConfirmOrderPayment(ConfirmOrderPaymentRequest request)
        {
            //NOTE: This is a placeholder implementation. Replace with actual payment confirmation logic.
            return Ok();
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
        [Route("Order/CancelOrder")]
        public IHttpActionResult CancelOrder(CancelOrderRequest request)
        {
            //NOTE: This is a placeholder implementation. Replace with actual order cancellation logic.
            return Ok();
        }

        #endregion

    }
}