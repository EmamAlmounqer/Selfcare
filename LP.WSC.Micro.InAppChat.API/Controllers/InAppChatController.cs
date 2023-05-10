using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;
using LP.WSC.Micro.DataContract.InAppChat;
using VMSA.Common.AuditLog;
using Genesyslab.Configuration;


namespace LP.WSC.Micro.InAppChat.API.Controllers
{
    /// <summary>
    /// InChatAppController
    /// </summary>
    [RoutePrefix("")]
    public class InChatAppController : ApiControllerMaster
    {
        /// <summary>
        /// RequestChat
        /// </summary>
        /// <param name="firstname"></param>
        /// <param name="lastname"></param>
        /// <param name="subject"></param>
        /// <param name="nickname"></param>
        /// <param name="emailAddress"></param>
        /// 
         #region API Validation MSG
        [APIResponse(-4, "InValid Phone Number.")]
        [APIResponse(-7208, "No Agents Available.")]
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("RequestChat")]
        [HttpPost]
        public RequestChatResponse RequestChat(string nickname, string firstname, string lastname, string subject, string emailAddress, string userDataKey1, string userDataValue1,
                                               string userDataKey2, string userDataValue2)
        {
            var param = new Dictionary<string, object>();
            param.Add("firstname", firstname);
            param.Add("lastname", lastname);
            param.Add("subject", subject);
            param.Add("nickname", nickname);
            param.Add("emailAddress", emailAddress);
            param.Add("userDataKey1", userDataKey1);
            param.Add("userDataValue1", userDataValue1);
            param.Add("userDataKey2", userDataKey2);
            param.Add("userDataValue2", userDataValue2);

            var outParam = new Dictionary<string, object>();
            RequestChatResponse returnParam = new RequestChatResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (InAppChatOperation inAppChatOperation = new InAppChatOperation())
                    {
                        returnParam = inAppChatOperation.RequestChat(nickname,firstname, lastname, subject, emailAddress, userDataKey1, userDataValue1, userDataKey2, userDataValue2);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RequestChat");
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

                if (returnParam.Response.IsSuccess)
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

        /// <summary>
        /// Track
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="secureKey"></param>
        /// <param name="alias"></param>
        /// 
        #region API Validation MSG
        [APIResponse(-27, "Please call login first.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [Route("Track")]
        [HttpPost]
        public RefreshChatResponse RefreshChat(string userId, string secureKey, string alias, string chatId, int? transcriptPosition, string message)
        {
            var param = new Dictionary<string, object>();
            param.Add("userId", userId);
            param.Add("secureKey", secureKey);
            param.Add("alias", alias);
            param.Add("chatId", chatId);
            param.Add("transcriptPosition", transcriptPosition);
            param.Add("message", message);
            var outParam = new Dictionary<string, object>();
            RefreshChatResponse returnParam = new RefreshChatResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (InAppChatOperation inAppChatOperation = new InAppChatOperation())
                    {
                        returnParam = inAppChatOperation.RefreshChat(userId, secureKey, alias, chatId,  transcriptPosition,  message);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Track");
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

                if (returnParam.Response.IsSuccess)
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
        #endregion
        /// <summary>
        /// Disconnect
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="SecureKey"></param>
        /// <param name="alias"></param>
        [Route("DeleteSession")]
        [HttpPost]
        public DisconnectResponse Disconnect(string userId, string SecureKey, string alias, string chatId)
        {
            var param = new Dictionary<string, object>();
            param.Add("userId", userId);
            param.Add("SecureKey", SecureKey);
            param.Add("alias", alias);
            param.Add("chatId", chatId);
            var outParam = new Dictionary<string, object>();
            DisconnectResponse returnParam = new DisconnectResponse();
            WebAPIResponse faildresponse;

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (InAppChatOperation connectOperation = new InAppChatOperation())
                    {
                        returnParam = connectOperation.Disconnect(userId, SecureKey, alias, chatId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "DeleteSession");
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

                if (returnParam.Response.IsSuccess)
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
