using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.TWT;

namespace LP.WSC.Micro.TWT.API.Controllers
{
    [RoutePrefix("")]
    public class TWTController : ApiControllerMaster
    {
        /// <summary>
        /// This API will confirm the wining and provide the details of the wining prize
        /// </summary>
        [APIResponse(-29, "General error.")]
        [APIResponse(-3, "RewardTypeNotExist.")]
        [Route("GetWPUrl")]
        [HttpGet]
        public GetWPUrlResponse TWTWebUrl(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            GetWPUrlResponse returnParam = new GetWPUrlResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TWTOperation Operation = new TWTOperation())
                    {
                        //returnParam.webviewUrl = "https://eadaps-apigw.timwe.com/";
                        //returnParam.Response.IsSuccess = true;
                        //returnParam.Response = new ValidationMsg()[ResponseCode.Success].Result;
                        returnParam = Operation.GetTWTWebUrl(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetWPUrl");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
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
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }



        /// <summary>
        /// This API will confirm the wining and provide the details of the wining prize
        /// </summary>
        [APIResponse(-29, "General error.")]
        [APIResponse(-3, "RewardTypeNotExist.")]
        [Route("GetWPPrizeHistoryUrl")]
        [HttpGet]
        public GetWPUrlResponse WPUrlPrizeHistory(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            GetWPUrlResponse returnParam = new GetWPUrlResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TWTOperation Operation = new TWTOperation())
                    {

                        returnParam = Operation.getWPUrlPrizeHistory(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetWPPrizeHistoryUrl");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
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
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }


        /// <summary>
        /// This API will confirm the wining and provide the details of the wining prize
        /// </summary>
        [APIResponse(-29, "General error.")]
        [APIResponse(-3, "RewardTypeNotExist.")]
        [Route("GetTWTeligibility")]
        [HttpGet]
        public GetTWTeligibilityResponse GetTWTeligibility(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
            GetTWTeligibilityResponse returnParam = new GetTWTeligibilityResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (TWTOperation Operation = new TWTOperation())
                    {

                        returnParam = Operation.GetTWTeligibility(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetTWTeligibility");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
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
                    faildresponse = new WebAPIResponse() { ErrorCode = returnParam.Response.Code, ErrorMessage = returnParam.Response.ErrorMessage };
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
    }
}
