using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetPreDefinedBundle.v3.API.Controllers
{
    [RoutePrefix("")]
    public class GetPreDefinedBundleV3Controller : ApiControllerMaster
    {

        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("PreDefined")]
        [HttpGet]
        public GetPreDefinedBundlesByProductCodeV3Response PreDefined(string productCodes, string MSISDN, bool? isIncludePromotion = false, bool? IsEligibleForMviva = false, bool? IsMvivaTab = false, bool? iS5GPlan = false, string plugins = null)
        {
            var param = new Dictionary<string, object>();
            param.Add(ApiConstants.QueryParams.ProductCodes, productCodes);
            param.Add(ApiConstants.QueryParams.MSISDN, MSISDN);
            param.Add(ApiConstants.QueryParams.IsEligibleForMviva, IsEligibleForMviva);
            param.Add(ApiConstants.QueryParams.Plugins, plugins);
 


            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesByProductCodeV3Response getPreDefinedBundlesResponse = new GetPreDefinedBundlesByProductCodeV3Response();
            WebAPIResponse faildresponse =  null;
            using (Audit audit = new Audit(param, () => getPreDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        getPreDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundlesByProductCode(productCodes, MSISDN, plugins, (bool)IsEligibleForMviva, (bool)IsMvivaTab);

                        // getPreDefinedBundlesResponse.Response.Code = 8;
                        outParam.Add("getPreDefinedBundlesResponse", getPreDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "GetPreDefinedBundlesByProductCodeV3");
                        //return getPreDefinedBundlesResponse;
                    }
                }
                catch (Exception ex)
                {
                    HandleException(ex, ref getPreDefinedBundlesResponse, ref faildresponse);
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
       
    


        [Route("UpsellingPlan")]
        [HttpGet]
        public GetUpsellingPlanResponse Upselling(int ProductCodes, string MSISDN, bool? isIncludePromotion = false)
        {
            var param = new Dictionary<string, object>();
            param.Add(ApiConstants.QueryParams.ProductCodes, ProductCodes);
            param.Add(ApiConstants.QueryParams.MSISDN, MSISDN);
            param.Add(ApiConstants.QueryParams.IsIncludePromotion, isIncludePromotion);


            var outParam = new Dictionary<string, object>();
            GetUpsellingPlanResponse oGetUpsellingPlan = new GetUpsellingPlanResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => oGetUpsellingPlan))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        oGetUpsellingPlan = getPreDefinedBundleOperation.Upselling(ProductCodes, MSISDN);
                        outParam.Add("GetUpsellingPlan", oGetUpsellingPlan);
                        audit.NotifyOutputParameters(outParam, "", "GetUpsellingPlan");

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    oGetUpsellingPlan.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }



                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (oGetUpsellingPlan.Response.Code == 8)
                    return SendResponse(oGetUpsellingPlan, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return oGetUpsellingPlan;
                }

            }
        }



        [Route("PreDefinedByID")]
        [HttpGet]
        public GetPreDefinedBundlesByProductCodeV3Response PreDefinedByID(int productCode, string MSISDN, string SeviceIds, bool? IsEligibleForMviva = false)
        {
            var param = new Dictionary<string, object>();

            param.Add("productCode", productCode);
            param.Add("MSISDN", MSISDN);
            param.Add("SeviceIds", SeviceIds);
            param.Add("IsEligibleForMviva", IsEligibleForMviva);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesByProductCodeV3Response oGetUpsellingPlan = new GetPreDefinedBundlesByProductCodeV3Response();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => oGetUpsellingPlan))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        oGetUpsellingPlan = getPreDefinedBundleOperation.PreDefinedByID(productCode, MSISDN, SeviceIds, (bool)IsEligibleForMviva);
                        outParam.Add("GetUpsellingPlan", oGetUpsellingPlan);
                        audit.NotifyOutputParameters(outParam, "", "PreDefinedByID");

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    oGetUpsellingPlan.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }



                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (oGetUpsellingPlan.Response.Code == 8)
                    return SendResponse(oGetUpsellingPlan, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return oGetUpsellingPlan;
                }

            }
        }



        [Route("PreDefinedByID")]
        [HttpGet]
        public GetPreDefinedBundlesByProductCodeV3Response PreDefinedByID(int productCode, string MSISDN, string SeviceIds, bool IsEligibleForMviva)
        {
            var param = new Dictionary<string, object>();

            param.Add("productCode", productCode);
            param.Add("MSISDN", MSISDN);
            param.Add("SeviceIds", SeviceIds);
            var outParam = new Dictionary<string, object>();
            GetPreDefinedBundlesByProductCodeV3Response oGetUpsellingPlan = new GetPreDefinedBundlesByProductCodeV3Response();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => oGetUpsellingPlan))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        oGetUpsellingPlan = getPreDefinedBundleOperation.PreDefinedByID(productCode, MSISDN, SeviceIds,  IsEligibleForMviva);
                        outParam.Add("GetUpsellingPlan", oGetUpsellingPlan);
                        audit.NotifyOutputParameters(outParam, "", "PreDefinedByID");

                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    oGetUpsellingPlan.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }



                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    oGetUpsellingPlan.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (oGetUpsellingPlan.Response.Code == 8)
                    return SendResponse(oGetUpsellingPlan, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = oGetUpsellingPlan.Response.Code;
                    faildresponse.ErrorMessage = oGetUpsellingPlan.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return oGetUpsellingPlan;
                }

            }
        }
    }
}



