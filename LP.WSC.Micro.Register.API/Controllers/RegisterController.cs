using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.Register;
using System.ServiceModel.Activation;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.Register.API.Controllers
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    [RoutePrefix("")]
    public class RegisterController : ApiControllerMaster
    {
        private ValidationMsg validationMsg = new ValidationMsg();
        /// <summary>
        /// to verified the email address
        /// </summary>
        /// <param name="Email">email address</param>
        /// <param name="Key">code</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-200, "Invalid Email.")]
        [APIResponse(-201, "Invalid Code.")]
        #endregion
        [Route("ConfirmRegistrationEmail")]
        [HttpGet]
        public booleanResult ConfirmRegistrationEmail(string Email, string Key)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();


            param.Add("Email", Email);
            param.Add("Key", Key);


            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    RegisterOperation wscOperation = new RegisterOperation();

                    returnParam.Response = wscOperation.ConfirmRegistrationEmail(Email, Key);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "ConfirmRegistrationEmail");
                    // return returnParam;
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

        /// <summary>
        /// to register new user
        /// </summary>
        /// <param name="Email">eamil address</param>
        /// <param name="password">password</param>
        /// <param name="lang">language</param>
        /// <param name="ChannelID">ChannelID</param>
        /// <param name="DeviceID">DeviceID</param>
        /// <param name="isSocial">isSocial</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-6001, "This email already exist in CRM.")]
        [APIResponse(-101, "This Email already Exists.")]
        [APIResponse(-6000, "CRMGeneralError.")]
        [APIResponse(-29, "General error.")]
        #endregion
        [Route("Register")]
        [HttpPost]
        public booleanResult Register(string Email, string password, string lang, string ChannelID, string DeviceID, bool isSocial)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("Email", Email);
            param.Add("password", password);
            param.Add("lang", lang ?? string.Empty);
            param.Add("ChannelID", ChannelID ?? string.Empty);
            param.Add("DeviceID", DeviceID ?? string.Empty);
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    RegisterOperation wscOperation = new RegisterOperation();

                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "Register");
                    returnParam = wscOperation.Register(Email, password, lang, ChannelID, DeviceID, isSocial);
                    // return returnParam;

                }
                catch (Exception ex)

                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    //booleanResult result = new booleanResult();
                    //LP.WSC.Core.Logs.Logs.Error(ex, null);
                    //result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                    //return result;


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

        /// <summary>
        /// to send verification code
        /// </summary>
        /// <param name="Email">email address</param>
        /// <param name="RegistarionId">registration Id</param>
        /// <returns></returns>
        /// 
        #region API Validation MSG
        [APIResponse(-194, "This Email is Not registered in WSC.")]
        #endregion
        [Route("SendVerifyCodeToEmail")]
        [HttpPost]
        public booleanResult SendVerifyCodeToEmail(string Email, int? RegistarionId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("Email", Email);
            param.Add("RegistarionId", RegistarionId);
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    RegisterOperation wscOperation = new RegisterOperation();
                    returnParam.Response = wscOperation.SendVerifyCodeToEmail(Email, RegistarionId, string.Empty);
                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "SendVerifyCodeToEmail");
                    // return returnParam;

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

        //[Route("ConfirmRegistrationOTP")]
        //[HttpPost]
        //public booleanResult ConfirmRegistrationOTP(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>();
        //    param.Add("MSISDN", MSISDN);
        //    booleanResult returnParam = new booleanResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            RegisterOperation _sendregistrationOTP = new RegisterOperation();
        //            returnParam.Response = _sendregistrationOTP.ConfirmRegistrationOTP(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ConfirmRegistrationOTP");
        //            // return returnParam;

        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}

        //[Route("SendOTPCodeToMSISDN")]
        //[HttpPost]
        //public booleanResult SendOTPCodeToMSISDN(string MSISDN)
        //{
        //    var outParam = new Dictionary<string, object>();
        //    var param = new Dictionary<string, object>();
        //    param.Add("MSISDN", MSISDN);
        //    booleanResult returnParam = new booleanResult();
        //    WebAPIResponse faildresponse;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            RegisterOperation _sendregistrationOTP = new RegisterOperation();
        //            returnParam.Response = _sendregistrationOTP.SendOTPCodeToMSISDN(MSISDN);
        //            outParam.Add("returnParam", returnParam);
        //            audit.NotifyOutputParameters(outParam, "", "ConfirmRegistrationOTP");
        //            // return returnParam;

        //        }
        //        catch (FaultException ex)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);

        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = ex.Message;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.WSC.Core.Logs.Logs.Error(stoe, null);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (LoginIdExpireException)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.Unauthorized);
        //        }
        //        catch (Exception ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            LP.WSC.Core.Logs.Logs.Error(ex, null);
        //        }

        //        if (returnParam.Response.Code == 8)
        //            return SendResponse(returnParam, HttpStatusCode.OK);
        //        else
        //        {
        //            faildresponse = new WebAPIResponse();
        //            faildresponse.ErrorCode = returnParam.Response.Code;
        //            faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
        //            SendResponse(faildresponse, HttpStatusCode.InternalServerError);
        //            return returnParam;
        //        }
        //    }
        //}
        #region API Validation MSG
        [APIResponse(-1, "Phone number already registered.")]
        [APIResponse(2, "This email is registered in WSC.")]
        [APIResponse(-7112, "This MSISDN can't singup as digital customer.")]
        [APIResponse(-7076, "Verification code has been expired.")]
        [APIResponse(-29, "General error.")]
        #endregion
        [Route("RegisterByMSISDN")]
        [HttpPost]
        public ResponseResult RegisterByMSISDN(string MSISDN, string Email, string password, string OTP, string lang)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("Email", Email);
            param.Add("password", password);
            param.Add("lang", lang ?? string.Empty);
            param.Add("OTP", OTP);
            //param.Add("ChannelID", ChannelID ?? string.Empty);
            //param.Add("DeviceID", DeviceID ?? string.Empty);
            ResponseResult returnParam = new ResponseResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    RegisterOperation wscOperation = new RegisterOperation();

                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "RegisterBYMSISDN");
                    returnParam = wscOperation.RegisterByMSISDN(MSISDN, Email, password, OTP, lang);
                    // return returnParam;

                }
                catch (Exception ex)

                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam = (new ValidationMsg())[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    //booleanResult result = new booleanResult();
                    //LP.WSC.Core.Logs.Logs.Error(ex, null);
                    //result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                    //return result;


                }
                if (returnParam.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Code;
                    if (returnParam.ErrorMessage == "")
                    {
                        faildresponse.ErrorMessage = returnParam.SuccessMessage;
                    }
                    else
                    {
                        faildresponse.ErrorMessage = returnParam.ErrorMessage;
                    }
                    //faildresponse.ErrorMessage = returnParam.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }

        #region API Validation MSG
        [APIResponse(-8002, "Invalid MSISDN.")]
        #endregion
        [Route("GenerateEmailByMSISDN")]
        [HttpGet]
        public GenerateEmailByMSISDNResponse GenerateEmailByMSISDN(string MSISDN)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            GenerateEmailByMSISDNResponse returnParam = new GenerateEmailByMSISDNResponse();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    RegisterOperation wscOperation = new RegisterOperation();

                    outParam.Add("returnParam", returnParam);
                    audit.NotifyOutputParameters(outParam, "", "GenerateEmailByMSISDN");
                    returnParam = wscOperation.GenerateEmailByMSISDN(MSISDN);
                    //returnParam.Email = "966573891419@mailinator.com";
                    // returnParam.Response.Code = 8;
                    // return returnParam;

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
