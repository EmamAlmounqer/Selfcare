using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.CallMeBack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.CallMeBack.API.Controllers
{
    [RoutePrefix("")]
    public class CallMeBackController : ApiControllerMaster
    {

        [Route("DestionationNumber")]
        [HttpPost]
        public AddDestionationNumbersResponse AddDestionationNumbers(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "MSISDN", DestionationNumber } };
            AddDestionationNumbersResponse returnParam = new AddDestionationNumbersResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CallMeBackOperation opration = new CallMeBackOperation())
                    {
                        returnParam = opration.Submit(DestionationNumber);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "DestionationNumbers");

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

        [Route("History")]
        [HttpGet]
        public CallMeBackHistoryResponse CallMeBackHistory()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            CallMeBackHistoryResponse returnParam = new CallMeBackHistoryResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
            {
                using (CallMeBackOperation opration = new CallMeBackOperation())
                {
                    returnParam = opration.CallMeBackHistory();
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "DestionationNumbers");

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


        [Route("CheckLimitReached")]
        [HttpGet]
        public CheckLimitReachedResponse CheckLimitReached()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            CheckLimitReachedResponse returnParam = new CheckLimitReachedResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
            {
                using (CallMeBackOperation opration = new CallMeBackOperation())
                {
                    returnParam = opration.CheckLimitReached();
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "CheckLimitReached");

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
