
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetPlans.API.V8.Controllers
{

    [RoutePrefix("")]
    public class GetPlansController : ApiControllerMaster
    {
       
      
        #region API Validation MSG
        [APIResponse(-35, "Incorrect Phone Number.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("PackDetails")]
        [HttpGet]
        public PackDetailsResponse PackDetails(string MSISDN, string SeviceIds, string pluginCode, int? pluginId=0, bool? includingMVIVA = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", MSISDN }, { "SeviceIds", SeviceIds }, { "pluginCode", pluginCode }, { "pluginId", pluginId }, { "includingMVIVA", includingMVIVA } };
            PackDetailsResponse returnParam = new PackDetailsResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.PackDetails(MSISDN, SeviceIds, pluginCode, pluginId??0, includingMVIVA??false);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "PackDetailsV2");
                    }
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
                    return SendResponse(returnParam, HttpStatusCode.OK);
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

        #region API Validation MSG
        [APIResponse(-206, "Invalid serviceTypes Format , please enter the serviceTypes separated by comma(,).")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("AvailablePacks")]
        [HttpPost]
        public AvailablePacksCombinedResponse AvailablePacks([FromBody] AvailablePacksRequest request)
        {
            if (request == null)
            {
                var emptyResponse = new AvailablePacksCombinedResponse();
                emptyResponse.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                return emptyResponse;
            }

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "request", request } };

            AvailablePacksCombinedResponse returnParam = new AvailablePacksCombinedResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetPlansOperation opration = new GetPlansOperation())
                    {
                        returnParam = opration.AvailablePacks(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "AvailablePacksPost");
                    }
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
                    return SendResponse(returnParam, HttpStatusCode.OK);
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
