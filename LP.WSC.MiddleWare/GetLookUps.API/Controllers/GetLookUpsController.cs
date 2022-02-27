using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetLookUps;
using System.ServiceModel;
using VMSA.Common.AuditLog;


namespace LP.WSC.Micro.GetLookUps.API.Controllers
{
    [RoutePrefix("")]
    public class GetLookUpsController : ApiControllerMaster
    {
        /// <summary>
        ///  get all Countrys
        /// </summary>
        /// <param name="lang">language</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("Country")]
        [HttpGet]
        public GetCountryResponse Country()
        {
            var param = new Dictionary<string, object>();

            GetCountryResponse countryResponse = new GetCountryResponse();
            var outParam = new Dictionary<string, object>();
            GetCountryResponse boolResult = new GetCountryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (GetLookUpsOperation subscribePlansOperation = new GetLookUpsOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "GetCountry");

                        countryResponse = subscribePlansOperation.GetCountry();
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    countryResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = countryResponse.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    countryResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = countryResponse.Response.Code;
                    faildresponse.ErrorMessage = countryResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    countryResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = countryResponse.Response.Code;
                    faildresponse.ErrorMessage = countryResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    countryResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = countryResponse.Response.Code;
                    faildresponse.ErrorMessage = countryResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    countryResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (countryResponse.Response.Code == 8)
                    return SendResponse(countryResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = countryResponse.Response.Code;
                    faildresponse.ErrorMessage = countryResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return countryResponse;
                }
            }
        }

        /// <summary>
        /// get change number fee
        /// </summary>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("ChangeNumberFees")]
        [HttpGet]
        public GetChangeNumberFeesResponse ChangeNumberFees()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            GetChangeNumberFeesResponse ChangeNumberFees = new GetChangeNumberFeesResponse();
            GetChangeNumberFeesResponse boolResult = new GetChangeNumberFeesResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (GetLookUpsOperation getLookUpsOperation = new GetLookUpsOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "GetChangeNumberFees");
                        ChangeNumberFees = getLookUpsOperation.GetChangeNumberFees();
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ChangeNumberFees.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ChangeNumberFees.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    ChangeNumberFees.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ChangeNumberFees.Response.Code;
                    faildresponse.ErrorMessage = ChangeNumberFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    ChangeNumberFees.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ChangeNumberFees.Response.Code;
                    faildresponse.ErrorMessage = ChangeNumberFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    ChangeNumberFees.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ChangeNumberFees.Response.Code;
                    faildresponse.ErrorMessage = ChangeNumberFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ChangeNumberFees.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (ChangeNumberFees.Response.Code == 8)
                    return SendResponse(ChangeNumberFees, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ChangeNumberFees.Response.Code;
                    faildresponse.ErrorMessage = ChangeNumberFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return ChangeNumberFees;
                }
            }
        }

        /// <summary>
        /// get cancellation delivery fee
        /// </summary>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("DeliveryCancellationFees")]
        [HttpGet]
        public GetdeliveryCancellationFeesResponse DeliveryCancellationFees()
        {
            GetdeliveryCancellationFeesResponse DeliveryCancellationFees = new GetdeliveryCancellationFeesResponse();
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            GetdeliveryCancellationFeesResponse boolResult = new GetdeliveryCancellationFeesResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (GetLookUpsOperation getLookUpsOperation = new GetLookUpsOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "GetDeliveryCancellationFees");
                        DeliveryCancellationFees = getLookUpsOperation.GetDeliveryCancellationFees();
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    DeliveryCancellationFees.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = DeliveryCancellationFees.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    DeliveryCancellationFees.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = DeliveryCancellationFees.Response.Code;
                    faildresponse.ErrorMessage = DeliveryCancellationFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    DeliveryCancellationFees.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = DeliveryCancellationFees.Response.Code;
                    faildresponse.ErrorMessage = DeliveryCancellationFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    DeliveryCancellationFees.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = DeliveryCancellationFees.Response.Code;
                    faildresponse.ErrorMessage = DeliveryCancellationFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    DeliveryCancellationFees.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (DeliveryCancellationFees.Response.Code == 8)
                    return SendResponse(DeliveryCancellationFees, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = DeliveryCancellationFees.Response.Code;
                    faildresponse.ErrorMessage = DeliveryCancellationFees.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return DeliveryCancellationFees;
                }


            }
        }
        /// <summary>
        /// get server datetime
        /// </summary>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("CurrentTime")]
        [HttpGet]
        public GetCurrentDateTimeResponse Current()
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            GetCurrentDateTimeResponse getCurrentDateTimeResponse = new GetCurrentDateTimeResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getCurrentDateTimeResponse))
            {
                try
                {
                    using (GetLookUpsOperation getLookUpsOperation = new GetLookUpsOperation())
                    {

                        getCurrentDateTimeResponse = getLookUpsOperation.GetCurrentDateTime();
                        outParam.Add("getCurrentDateTimeResponse", getCurrentDateTimeResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetCurrentDateTime");
                        // return getCurrentDateTimeResponse;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (getCurrentDateTimeResponse.Response.Code == 8)
                    return SendResponse(getCurrentDateTimeResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getCurrentDateTimeResponse;
                }
            }
        }

        #region API Validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("Zones")]
        [HttpGet]
        public GetzonesResponse GetZones(string zoneIds)
        {

            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            GetzonesResponse getCurrentDateTimeResponse = new GetzonesResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getCurrentDateTimeResponse))
            {
                try
                {
                    using (GetLookUpsOperation getLookUpsOperation = new GetLookUpsOperation())
                    {

                        getCurrentDateTimeResponse = getLookUpsOperation.GetZones(zoneIds ?? null);
                        outParam.Add("getCurrentDateTimeResponse", getCurrentDateTimeResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetZones");
                        // return getCurrentDateTimeResponse;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getCurrentDateTimeResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (getCurrentDateTimeResponse.Response.Code == 8)
                    return SendResponse(getCurrentDateTimeResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getCurrentDateTimeResponse.Response.Code;
                    faildresponse.ErrorMessage = getCurrentDateTimeResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getCurrentDateTimeResponse;
                }
            }
        }
    }
}
