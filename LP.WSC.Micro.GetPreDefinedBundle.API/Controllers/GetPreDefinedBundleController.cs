using System;
using System.Collections.Generic;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using VMSA.Common.AuditLog;
using System.Net;
using System.Linq;

namespace LP.WSC.Micro.GetPreDefinedBundle.API.Controllers
{
    [RoutePrefix("")]
    public class GetPreDefinedBundleController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("Bundles")]
        [HttpGet]
        public GetPreDefinedBundlesResponse Bundles([FromUri]string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundles(MSISDN);
                        outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPreDefinedBundles");
                        // return getPreDefinedBundlesResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (getPreDefinedBundlesResponse.Response.Code == 8)
                    return SendResponse(getPreDefinedBundlesResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getPreDefinedBundlesResponse;
                }
            }
        }

        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("PreDefined")]
        [HttpGet]
        public GetPreDefinedBundlesByProductCodeResponse PreDefined(string productCodes, string MSISDN )
        {
            var param = new Dictionary<string, object>();

            param.Add("productCode", productCodes);
            param.Add("MSISDN", MSISDN);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesByProductCodeResponse getPreDefinedBundlesResponse = new GetPreDefinedBundlesByProductCodeResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundlesByProductCode(productCodes,MSISDN);
                        outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPreDefinedBundlesByProductCode");
                      //  return getPreDefinedBundlesResponse;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    getPreDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (getPreDefinedBundlesResponse.Response.Code == 8)
                    return SendResponse(getPreDefinedBundlesResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = getPreDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = getPreDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return getPreDefinedBundlesResponse;
                }

            }
        }

        [Route("PlanFilters")]
        [HttpGet]
        public PlanFiltersResponse GetPlanFilters([FromUri] string productCode = null)
        {
            var param = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(productCode))
                param.Add("productCode", productCode);
            var outParam = new Dictionary<string, object>();
            PlanFiltersResponse response = new PlanFiltersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => response))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        response.PlanFilters = getPreDefinedBundleOperation.GetPlanFilters(productCode);
                        outParam.Add("planFiltersResponse", response);
                        audit.NotifyOutputParameters(outParam, "", "GetPlanFilters");
                        return response;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    response.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    response.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (response.Response.Code == 8)
                    return SendResponse(response, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return response;
                }

            }
        }

        [Route("PlanBanners")]
        [HttpGet]
        public PlanBannersResponse GetPlanBanners()
        {
            var param = new Dictionary<string, object>();

            var outParam = new Dictionary<string, object>();
            PlanBannersResponse response = new PlanBannersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => response))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        response.PlanBannerList = getPreDefinedBundleOperation.GetPlanBanners();
                        outParam.Add("planBannersResponse", response);
                        audit.NotifyOutputParameters(outParam, "", "GetPlanBanners");
                        return response;
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    response.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    response.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    response.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (response.Response.Code == 8)
                    return SendResponse(response, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = response.Response.Code;
                    faildresponse.ErrorMessage = response.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return response;
                }

            }
        }
    }
}


