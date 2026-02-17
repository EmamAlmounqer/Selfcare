using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.V1;
using LP.WSC.Micro.Tygo.API.V1.Helpers;
using LP.WSC.Micro.DataContact.Tygo.V1.Validators;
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
using LP.WSC.Core.POPlanServices;


namespace LP.WSC.Micro.Tygo.API.V1.Controllers
{
    [RoutePrefix("api")]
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
                    var errorResponse = StandardApiResponse<AvailableNumbersStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<AvailableNumbersStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new List<AvailableNumbersStandardResponse>();
                    if (returnParam.AvailableNumbers != null)
                    {
                        foreach (var num in returnParam.AvailableNumbers)
                        {
                            standardResponse.Add(new AvailableNumbersStandardResponse
                            {
                                number = num.MSISDN,
                                vanity = new VanityStandardResponse { id = num.VanityLevel }
                            });
                        }
                    }
                    var successResponse = StandardApiResponse<AvailableNumbersStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<AvailableNumbersStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    // Validate MSISDN format at controller level (defense in depth)
                    string errorMessage;
                    if (!MSISDNValidationHelper.IsValidMSISDN(MSISDN, out errorMessage))
                    {
                        returnParam.Response = string.IsNullOrEmpty(MSISDN) 
                            ? (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result
                            : (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                        var errorResponse = StandardApiResponse<ReserveNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                        errorResponse.errorMessage = errorMessage ?? "Invalid MSISDN format";
                        return Content(HttpStatusCode.BadRequest, errorResponse);
                    }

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
                    var errorResponse = StandardApiResponse<ReserveNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<ReserveNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    // Query database for BookingExpiryDate
                    DateTime expiresAt = DateTime.Now;
                    using (LP.WSC.DataAccess.WSCEntities db = new LP.WSC.DataAccess.WSCEntities())
                    {
                        var bookedNumber = db.Booked_Numbers
                            .Where(x => x.NumberBookingCode == returnParam.BookingCode)
                            .FirstOrDefault();
                        
                        if (bookedNumber != null && bookedNumber.BookingExpiryDate.HasValue)
                        {
                            expiresAt = bookedNumber.BookingExpiryDate.Value;
                        }
                    }

                    var standardResponse = new ReserveNumberStandardResponse
                    {
                        identifier = MSISDN,
                        reservationId = returnParam.BookingCode,
                        source = "Tygo",
                        expiresAt = expiresAt
                    };
                    var successResponse = StandardApiResponse<ReserveNumberStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<ReserveNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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
                    var errorResponse = StandardApiResponse<UnreserveNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<UnreserveNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new UnreserveNumberStandardResponse
                    {
                        isSuccess = true
                    };
                    var successResponse = StandardApiResponse<UnreserveNumberStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<UnreserveNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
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
                    var errorResponse = StandardApiResponse<ExtendReservationStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<ExtendReservationStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new ExtendReservationStandardResponse
                    {
                        isSuccess = true
                    };
                    var successResponse = StandardApiResponse<ExtendReservationStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<ExtendReservationStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
                }

            }
        }
        #endregion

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
            TygoPlansOperation tygoPlansOperation = null;
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (tygoPlansOperation = new TygoPlansOperation())
                    {
                        getPreDefinedBundlesResponse = tygoPlansOperation.GetPreDefinedBundlesByProductCode(productCodes);
                        outParam.Add("returnParam", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPlans");
                    }
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message);
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    var errorResponse = StandardApiResponse<PlansStandardResponse>.ErrorFromReturnResponse(getPreDefinedBundlesResponse);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }
                if (getPreDefinedBundlesResponse.Response.Code == 8)
                {
                    var standardPlans = new List<PlansStandardResponse>();
                    if (getPreDefinedBundlesResponse.PreDefinedBundles != null)
                    {
                        foreach (var productBundle in getPreDefinedBundlesResponse.PreDefinedBundles)
                        {
                            if (productBundle.PreDefinedBundle != null)
                            {
                                foreach (var bundle in productBundle.PreDefinedBundle)
                                {
                                    standardPlans.Add(tygoPlansOperation.MapToPlansStandardResponse(bundle));
                                }
                            }
                        }
                    }
                    var successResponse = StandardApiResponse<PlansStandardResponse>.Success(standardPlans);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<PlansStandardResponse>.ErrorFromReturnResponse(getPreDefinedBundlesResponse);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, getPreDefinedBundlesResponse.Response?.Code);
                    return Content(httpStatus, errorResponse);
                }
            }
        }
        #endregion
        
        [HttpPost]
        [Route("CheckNafathRandomNumber")]
        public IHttpActionResult CheckNafathRandomNumber(string nafathTransactionId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "nafathTransactionId", nafathTransactionId } };

            CheckNafathRandomNumberResponse returnParam = new CheckNafathRandomNumberResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNafathOperation opration = new TygoNafathOperation())
                    {
                        returnParam = opration.CheckNafathRandomNumber(nafathTransactionId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Tygo.CheckNafath");
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    var errorResponse = StandardApiResponse<CheckNafathRandomNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    errorResponse.errorMessage = ex.Message;
                    return Content(HttpStatusCode.BadRequest, errorResponse);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    var errorResponse = StandardApiResponse<CheckNafathRandomNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    return Content(HttpStatusCode.InternalServerError, errorResponse);
                }

                if (returnParam.Response.Code == 8)
                {
                    var standardResponse = new CheckNafathRandomNumberStandardResponse
                    {
                        status = returnParam.status ?? ""
                    };
                    var successResponse = StandardApiResponse<CheckNafathRandomNumberStandardResponse>.Success(standardResponse);
                    return Content(HttpStatusCode.OK, successResponse);
                }
                else
                {
                    var errorResponse = StandardApiResponse<CheckNafathRandomNumberStandardResponse>.ErrorFromReturnResponse(returnParam);
                    var httpStatus = TygoHttpStatusHelper.GetStatusForError(0, returnParam.Response?.Code);
                    return Content(httpStatus, errorResponse);
                }

            }
        }
    }
}