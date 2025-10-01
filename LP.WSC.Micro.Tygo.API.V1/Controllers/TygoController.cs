using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.Plans.V1;
using LP.WSC.Micro.DataContact.Tygo.V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using VMSA.Common.AuditLog;


namespace LP.WSC.Micro.Tygo.API.V1.Controllers
{
    [RoutePrefix("")]
    public class TygoController : ApiController
    {
        // GET: Tygo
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

        [HttpPost]
        [Route("Numbers/ReserveNumber")]
        public IHttpActionResult ReserveNumber(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            string deviceId = string.Empty;

            if (Request.Headers.TryGetValues("Device-id", out var device))
            {
                deviceId = device.FirstOrDefault();
            }

            ReserveNumberResponse returnParam = new ReserveNumberResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNumberOperation opration = new TygoNumberOperation())
                    {
                        returnParam = opration.ReserveNumber(MSISDN, deviceId);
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


        [HttpPost]
        [Route("Numbers/UnreserveNumber")]
        public IHttpActionResult UnreserveNumber(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            string deviceId = string.Empty;

            if (Request.Headers.TryGetValues("Device-id", out var device))
            {
                deviceId = device.FirstOrDefault();
            }

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNumberOperation opration = new TygoNumberOperation())
                    {
                        returnParam = opration.UnReserveNumber(MSISDN, deviceId);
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

        [HttpPost]
        [Route("Numbers/ExtendNumberReservation")]
        public IHttpActionResult ExtendNumberReservation(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            string deviceId = string.Empty;

            if (Request.Headers.TryGetValues("Device-id", out var device))
            {
                deviceId = device.FirstOrDefault();
            }

            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TygoNumberOperation opration = new TygoNumberOperation())
                    {
                        returnParam = opration.ExtendNumberReservation(MSISDN, deviceId);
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



        // GET: /tygo/v1/Plans
        [Route("v1/Plans")]
        [HttpGet]
        public IHttpActionResult GetPlans(string productCodes = "1")
        {
            GetTygoPreDefinedBundlesByProductCodeResponse getPreDefinedBundlesResponse = new GetTygoPreDefinedBundlesByProductCodeResponse();
            WebAPIResponse faildresponse;
            var outParam = new Dictionary<string, object>();
            try
            {
                using (TygoPlansOperation getPreDefinedBundleOperation = new TygoPlansOperation())
                {
                    getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundlesByProductCode(productCodes);

                    // getPreDefinedBundlesResponse.Response.Code = 8;
                    outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                }
            }
            catch (Exception ex)
            {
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
}