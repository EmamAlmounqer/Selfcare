using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.Connect;
using System.ServiceModel;
using System.ServiceModel.Activation;
using VMSA.Common.AuditLog;
using System.Web;

namespace LP.WSC.Micro.Connect.API.Controllers
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    [RoutePrefix("")]
    public class ConnectController : ApiControllerMaster
    {
        /// <summary>
        /// to get LoginId
        /// </summary>
        /// <param name="UserName">UserName</param>
        /// <param name="Password">Password</param>
        /// <returns></returns>
        /// 

        #region API Validation MSG
        [APIResponse(-107, "Wrong user name or password.")]
        #endregion
        [Route("Connect")]
        [HttpGet]
        public ServicesLoginData Connect(string UserName, string Password)
        {
         
            var param = new Dictionary<string, object>();
            param.Add("UserName", UserName);
            param.Add("Password", (string.IsNullOrWhiteSpace(Password) ? null : CommonSecurity.EncryptPassword(Password)));
            var outParam = new Dictionary<string, object>();
            ServicesLoginData returnParam = new ServicesLoginData();
            WebAPIResponse faildresponse;
            
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (ConnectOperation connectOperation = new ConnectOperation())
                    {
                        returnParam = connectOperation.Connect(UserName, Password);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Connect");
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

