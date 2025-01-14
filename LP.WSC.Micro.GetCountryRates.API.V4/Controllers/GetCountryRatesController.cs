using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetCountryRates;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using Newtonsoft.Json;
using System.Text;
using LP.WSC.Core.SessionsManagement;
using System.Web;

namespace LP.WSC.Micro.GetCountryRates.API.V4.Controllers
{
    [RoutePrefix("")]
    public class GetCountryRatesController : ApiControllerMaster
    {
        /// <summary>
        /// Get list of Countries Rates With ISO3 Comma Separated.
        /// </summary>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-413, "Invalid ISO3.")]
        [APIResponse(7200, "Use Device Cache.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("CountriesRates")]
        [HttpGet]
        public GetCountriesRatesv4Response CountriesRates(string isoCodes)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "iso3", isoCodes } };
            GetCountriesRatesv4Response returnParam = new GetCountriesRatesv4Response();
            WebAPIResponse faildresponse;
            GetCountryRatesV4Response CountiesRates;
            Int32 timeStamp = 0;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetCountryRatesOperation opration = new GetCountryRatesOperation())
                    {
                        returnParam = opration.GetCountriesRates(isoCodes, out timeStamp);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetCountryRates_v4");
                        // return returnParam;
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
                {
                    HttpContext.Current.Response.AppendHeader("Last-Modified", timeStamp.ToString());
                    SendResponse(returnParam, HttpStatusCode.OK);
                    return returnParam;
                }
                else if (returnParam.Response.Code == 7200)
                {
                    var cacheResponse = new WebAPIResponse();
                    cacheResponse.ErrorCode = returnParam.Response.Code;
                    cacheResponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    SendResponse(cacheResponse, HttpStatusCode.NotModified);
                    return returnParam;
                }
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
        /// Get list of Countries With Zero Rates With ISO3 Comma Separated.
        /// </summary>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-413, "Invalid ISO3.")]
        [APIResponse(7200, "Use Device Cache.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("CountriesForZeroRates")]
        [HttpGet]
        public GetCountriesForZeroRatesResponse CountriesForZeroRates(string isoCodes)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "iso3", isoCodes } };
            GetCountriesForZeroRatesResponse returnParam = new GetCountriesForZeroRatesResponse();
            WebAPIResponse faildresponse;
            GetCountryRatesV4Response CountiesRates;
            Int32 timeStamp = 0;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetCountryRatesOperation opration = new GetCountryRatesOperation())
                    {
                        returnParam = opration.GetCountriesForZeroRates(isoCodes, out timeStamp);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetCountriesForZeroRates");
                        // return returnParam;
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
                {
                    HttpContext.Current.Response.AppendHeader("Last-Modified", timeStamp.ToString());
                    SendResponse(returnParam, HttpStatusCode.OK);
                    return returnParam;
                }
                else if (returnParam.Response.Code == 7200)
                {
                    var cacheResponse = new WebAPIResponse();
                    cacheResponse.ErrorCode = returnParam.Response.Code;
                    cacheResponse.ErrorMessage = returnParam.Response.SuccessMessage;
                    SendResponse(cacheResponse, HttpStatusCode.NotModified);
                    return returnParam;
                }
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
