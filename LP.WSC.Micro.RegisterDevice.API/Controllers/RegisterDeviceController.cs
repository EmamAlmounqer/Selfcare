using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.RegisterDevice;
using VMSA.Common.AuditLog;
using System.Runtime.Remoting.Messaging;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.RegisterDevice.API.Controllers
{
    [RoutePrefix("")]
    public class RegisterDeviceController : ApiControllerMaster
    {
        #region API Validation MSG
        [APIResponse(-102, "Virgin-Device-Id Or SessionID should be provided.")]
        [APIResponse(-29, "General error.")]
        #endregion
        [HttpGet]
        [Route("RevokePushNotificationPermission")]
        public booleanResult RevokePushNotificationPermission([FromUri]string Token)
            {
                RegisterDevice registerDevice = new RegisterDevice();
                var outParam = new Dictionary<string, object>();
                var param = new Dictionary<string, object> { { "Token", Token } };

                booleanResult returnParam = new booleanResult();
                using (Audit audit = new Audit(param, () => returnParam))
                {
                    try
                    {
                        if (Token != null)
                        {
                            if (registerDevice.RevokePushNotificationPermission(Token))
                            {
                                returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            }

                        }
                        else
                        {
                            returnParam.Response = (new ValidationMsg())[ResponseCode.VirginTokenshouldbeprovided].Result;
                        }
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "RevokePushNotificationPermission");
                       //return returnParam;
                       return SendResponse(returnParam, HttpStatusCode.OK);
                }
                   catch (Exception ex)
                    {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                    }
            }
            }

        #region API Validation MSG
        [APIResponse(-102, "Virgin-Device-Id Or SessionID should be provided.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [HttpPost]
        [Route("Register")]
        public booleanResult Register(string Token)
            {
                string DeviceID = string.Empty;
                if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                {
                    DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
                }
                var outParam = new Dictionary<string, object>();
                var param = new Dictionary<string, object> { { "Token", Token }, { "DeviceID", DeviceID } };

                booleanResult returnParam = new booleanResult();
                WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
                {
                    try
                    {
                        using (RegisterDeviceOperation opration = new RegisterDeviceOperation())
                        {

                            returnParam = opration.DeviceRegistration(Token, DeviceID);
                            outParam.Add("returnParam", returnParam);
                            audit.NotifyOutputParameters(outParam, "", "DeviceRegistration");
                        //// return returnParam;
                        ////var statusCode = returnParam.AvailableNumbers == null || !returnParam.AvailableNumbers.Any() ? HttpStatusCode.NoContent : HttpStatusCode.OK;
                        //return SendResponse(returnParam, HttpStatusCode.OK);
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
        #region API Validation MSG
        [APIResponse(-364, "device-id not exists.")]
        [APIResponse(-8, "Failure.")]
        [APIResponse(-180, "FAILED.")]
        #endregion
        [HttpGet]
        [Route("GetCustomerReferenceAndNotification")]
        public UserDevice GetCustomerReferenceAndNotification([FromUri]string Param, [FromUri]int ID)
            {
                RegisterDevice registerDevice = new RegisterDevice();
                var outParam = new Dictionary<string, object>();
                var param = new Dictionary<string, object> { { "Param", Param }, { "ID", ID } };
                int code = -2;
                UserDevice returnParam = new UserDevice();
                using (Audit audit = new Audit(param, () => returnParam))
                {
                    try
                    {
                        if (Param != null)
                        {
                            returnParam = registerDevice.GetCustomerReferenceAndNotification(Param, ID, out code);
                            if (returnParam.Response.IsSuccess == true)
                            {
                                returnParam.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            }
                            else if (code == -1)
                            {
                                returnParam.Response = (new ValidationMsg())[ResponseCode.deviceidnotexists].Result;
                            }
                            else
                            {
                                returnParam.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            }

                        }
                        else
                        {
                            returnParam.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                        }
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetCustomerReferenceAndNotification");
                        // return returnParam;
                        return SendResponse(returnParam, HttpStatusCode.OK);
                }
                     catch (Exception ex)
                    {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //return returnParam;
                    return SendResponse(returnParam, HttpStatusCode.InternalServerError);
                    }
              }
            }
        }
    }

