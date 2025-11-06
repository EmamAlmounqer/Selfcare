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


        [HttpPost]
        [Route("CheckNafathRandomNumber")]
        public IHttpActionResult CheckNafathRandomNumber(string nafathTransactionId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "nafathTransactionId", nafathTransactionId } };

            CheckNafathRandomNumberResponse returnParam = new CheckNafathRandomNumberResponse();
            WebAPIResponse faildresponse;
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
    }
}