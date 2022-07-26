using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContract.AdvanceCredit;
using System.ServiceModel;

namespace LP.WSC.Micro.AdvanceCredit.API.Controllers
{
    [RoutePrefix("")]
    public class AdvanceCreditController : ApiControllerMaster
    {
        [Route("Subscribe")]
        [HttpPost]
        public SubscribeResponse SubscribeAdvanceCredit(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);


            var outParam = new Dictionary<string, object>();
            SubscribeResponse returnParam = new SubscribeResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AdvanceCreditOperation AdvanceCreditOperation = new AdvanceCreditOperation())
                    {
                        returnParam = AdvanceCreditOperation.SubscribeAdvance(MSISDN);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SubscribeAdvanceCredit");
                        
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
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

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
