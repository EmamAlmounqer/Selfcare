using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Micro.DataContact.Login;
using LP.WSC.Core.General;
using System.ServiceModel;
using VMSA.Common.AuditLog;
namespace LP.WSC.Micro.Login.API.Controllers
{
    [RoutePrefix("Login")]
    public class LoginController : ApiControllerMaster
    {
        private ValidationMsg validationMsg;

        public LoginController()
        {
            validationMsg = new ValidationMsg();

        }

        [HttpPost]
        public LoginData Login([FromUri] string Email, [FromUri]string Password, [FromUri]string Lang)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email }, { "Password", (string.IsNullOrWhiteSpace(Password) ? null : CommonSecurity.EncryptPassword(Password)) } };
            LoginData returnParam = new LoginData();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (LoginOperation wscOperation = new LoginOperation())
                    {
                        returnParam = wscOperation.Login(Email, Password, Lang);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Login");
                       // return returnParam;
                        //var statusCode = returnParam.AvailableNumbers == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //return SendResponse(returnParam, statusCode);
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
        [HttpGet]
        public booleanResult LogOut(bool AllSessions)
        {
            var param = new Dictionary<string, object>();
            param.Add("AllSessions", AllSessions);
            booleanResult returnParam = new booleanResult();
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (LoginOperation wscOperation = new LoginOperation())
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "LogOut");
                        returnParam = wscOperation.LogOut(AllSessions);
                        return returnParam;
                        //var statusCode = returnParam.AvailableNumbers == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //return SendResponse(returnParam, statusCode);
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.GatewayTimeout);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.ProxyAuthenticationRequired);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
            }
        }
        [HttpGet]
        public booleanResult LogOutSession(string sessionId)
        {
            var param = new Dictionary<string, object>();
            param.Add("AllSessions", sessionId);
            booleanResult returnParam = new booleanResult();
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (LoginOperation wscOperation = new LoginOperation())
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "LogOutSession");
                        returnParam = wscOperation.LogOutSessionNotification(sessionId);
                        return returnParam;
                        //var statusCode = returnParam.AvailableNumbers == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //return SendResponse(returnParam, statusCode);
                    }

                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.GatewayTimeout);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.ProxyAuthenticationRequired);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
            }
        }
        [HttpGet]
        public booleanResult UnRegistr(string Email, string Password)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email }, { "Password", Password } };
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    Login opration = new Login();
                    returnParam = opration.UnRegistr(Email, Password);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "UnRegistr");
                    return returnParam;
                    //var statusCode = returnParam.AvailableNumbers == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                    //return SendResponse(returnParam, statusCode);
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.GatewayTimeout);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.ProxyAuthenticationRequired);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                }
            }
        }
        [HttpPost]
        public LoginData DeviceID([FromUri]string password)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Password", (string.IsNullOrWhiteSpace(password) ? null : CommonSecurity.EncryptPassword(password)) } };
            LoginData returnParam = new LoginData();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (LoginOperation wscOperation = new LoginOperation())
                    {
                        returnParam = wscOperation.LoginByDeviceID(password);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "LoginByDeviceID");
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

