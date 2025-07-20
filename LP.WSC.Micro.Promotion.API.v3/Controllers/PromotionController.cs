using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.Promotion;

namespace LP.WSC.Micro.Promotion.API.v3.Controllers
{
    [RoutePrefix("")]
    public class PromotionController : ApiControllerMaster
    {

        #region API Validation MSG
        [APIResponse(-7129, "No Promo Code Set For User.")]
        [APIResponse(-7131, "Promo Code not valid anymore.")]
        [APIResponse(-7224, "You already generated the code.")]
        [APIResponse(-5003, "Phone Number not found.")]
        [APIResponse(-7246, "You already have this promo.")]
        [APIResponse(-4020, "Unknown Error.")]
        [APIResponse(-438, "Promo Code Not Exist Or Expired.")]
        [APIResponse(-7223, "Must Be Active From Month Ago.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [HttpGet]
        [Route("Check")]
        public List<ValidatePromoCodeV5> Check(string Code, string MSISDN = null , bool? Is5G = false)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Code", Code }, { "MSISDN", MSISDN } , { "Is5G", Is5G } };

            List<ValidatePromoCodeV5> returnParam = new List<ValidatePromoCodeV5>();
            WebAPIResponse faildresponse;
            //using (Audit audit = new Audit(param, () => returnParam))
            //{
                ResponseResult ListResult = new ResponseResult();
                try
                {
                    using (PromotionOperation opration = new PromotionOperation())
                    {
                        returnParam = opration.ValidatePromoCode(out ListResult, Is5G ?? false, MSISDN, Code);
                        outParam.Add("returnParam", returnParam);
                       // audit.NotifyOutputParameters(outParam, "", "CheckPromoCodeV2");

                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    ListResult = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    ListResult = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    ListResult = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    ListResult = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (ListResult.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = ListResult.Code;
                    faildresponse.ErrorMessage = ListResult.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        //}


    }
}
