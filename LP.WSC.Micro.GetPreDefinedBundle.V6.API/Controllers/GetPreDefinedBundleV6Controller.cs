using System;
using System.Collections.Generic;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;
using System.Net;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetPreDefinedBundle.V6.API.Controllers
{
    [RoutePrefix("")]
    public class GetPreDefinedBundleV6Controller : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("PreDefined")]
        [HttpPost]
        public PreDefinedBundleResponse PreDefined([FromBody] PlansRequest request)
        {
            var param = new Dictionary<string, object>();

            param.Add("request", request);            
            var outParam = new Dictionary<string, object>();
            PreDefinedBundleResponse preDefinedBundlesResponse = new PreDefinedBundleResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => preDefinedBundlesResponse))
            {
                try
                {
                    using (GetPreDefinedBundleOperation getPreDefinedBundleOperation = new GetPreDefinedBundleOperation())
                    {
                        preDefinedBundlesResponse = getPreDefinedBundleOperation.GetPreDefinedBundlesByProductCode(request);
                        outParam.Add("preDefinedBundlesResponse", preDefinedBundlesResponse);
                        audit.NotifyOutputParameters(outParam, "", "preDefinedBundlesResponse");
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    preDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = preDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = preDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    preDefinedBundlesResponse.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = preDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = preDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    preDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = preDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = preDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    preDefinedBundlesResponse.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }
                if (preDefinedBundlesResponse.Response.Code == 8)
                    return SendResponse(preDefinedBundlesResponse, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = preDefinedBundlesResponse.Response.Code;
                    faildresponse.ErrorMessage = preDefinedBundlesResponse.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return preDefinedBundlesResponse;
                }

            }
        }
    }
}