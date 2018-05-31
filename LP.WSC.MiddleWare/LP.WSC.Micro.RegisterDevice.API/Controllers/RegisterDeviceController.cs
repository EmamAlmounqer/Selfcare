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


namespace LP.WSC.Micro.RegisterDevice.API.Controllers
{
    [RoutePrefix("RegisterDevice")]
    public class RegisterDeviceController : ApiControllerMaster
    {
        [HttpGet]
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
                        return returnParam;
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);

                        returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                        return returnParam;
                    }
                }
            }
        [HttpGet]
        public booleanResult RegisterDevice([FromUri]string Token)
            {
                string DeviceID = string.Empty;
                if (!string.IsNullOrWhiteSpace(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                {
                    DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                }
                var outParam = new Dictionary<string, object>();
                var param = new Dictionary<string, object> { { "Token", Token }, { "DeviceID", DeviceID } };

                booleanResult returnParam = new booleanResult();
                using (Audit audit = new Audit(param, () => returnParam))
                {
                    try
                    {
                        using (RegisterDeviceOperation opration = new RegisterDeviceOperation())
                        {

                            returnParam = opration.DeviceRegistration(Token, DeviceID);
                            outParam.Add("returnParam", returnParam);
                            audit.NotifyOutputParameters(outParam, "", "DeviceRegistration");
                            return returnParam;
                        }
                    }
                    catch (FaultException ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);
                        returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        return returnParam;
                    }
                    catch (SessionTimeOutException stoe)
                    {
                        LP.WSC.Core.Logs.Logs.Error(stoe, null);
                        returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                        return returnParam;
                    }
                    catch (UnAuthorizedException e)
                    {
                        LP.WSC.Core.Logs.Logs.Error(e, null);
                        returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                        return returnParam;
                    }
                    catch (LoginIdExpireException e)
                    {
                        LP.WSC.Core.Logs.Logs.Error(e, null);
                        returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                        return returnParam;
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);

                        returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                        return returnParam;
                    }
                }
            }
        [HttpGet]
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
                        return returnParam;
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, null);

                        returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                        return returnParam;
                    }
                }
            }
        }
    }

