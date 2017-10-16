using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Activation;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessServices.BusinessClasses;
using VMSA.Common.AuditLog;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ServicesContracts;
using WCF.Validation.Engine;


namespace LP.WSC.BusinessServices.WCFAPI
{
    // NOTE: You can use the "Rename" command on the "Refractor" menu to change the class name "Service1" in both code and config file together.

    [CustomInspectorBehavior]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    //[ServiceBehavior(InstanceContextMode = InstanceContextMode.PerSession)]
    public class WCFWSCAPI : IWCFWSCAPI
    {


        public WCFWSCAPI()
        {

        }
        [ParameterValidator]
        public ServicesLoginData Connect(string UserName, string Password)
        {
            var param = new Dictionary<string, object>();
            param.Add("UserName", UserName);
            param.Add("Password", Password);
            var outParam = new Dictionary<string, object>();
            ServicesLoginData returnParam = new ServicesLoginData();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Connect");
                        returnParam = wscOperation.Connect(UserName, Password);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException)
                {

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }

        [ParameterValidator]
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
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "LogOut");
                        returnParam = wscOperation.LogOut(AllSessions);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());


                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    //     resp.ErrorMessage = ex.Message;


                }
            }
            return returnParam;
        }

        [ParameterValidator]
        public booleanResult LogOutSession(string sessionId)
        {
            var param = new Dictionary<string, object>();
            param.Add("sessionId", sessionId);
            booleanResult returnParam = new booleanResult();
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "LogOutSession");
                        returnParam = wscOperation.LogOutSession(sessionId);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());


                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    //     resp.ErrorMessage = ex.Message;


                }
            }
            return returnParam;
        }

        [ParameterValidator]
        public LoginData Login(string Email, string Password)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email } };
            LoginData returnParam = new LoginData();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Login");
                        returnParam = wscOperation.Login(Email, Password);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    //          returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }



        [ParameterValidator]
        public CheckEmailResponse CheckEmail(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email } };
            CheckEmailResponse returnParam = new CheckEmailResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckEmail");
                        returnParam = wscOperation.CheckEmail(Email);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    //          returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }


        [ParameterValidator]
        public LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "token", token }, { "socialMediaType", socialMediaType }, { "lang", lang } };
            LoginData returnParam = new LoginData();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SocialLogin");
                        bool  s= wscOperation.SocialLogin(token, socialMediaType, lang);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response= (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    //          returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public ResponseResult ChangePassword(string newPassword, string oldPassword)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "newPassword", newPassword }, { "oldPassword", oldPassword }};
            ResponseResult returnParam = new ResponseResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ChangePassword");
                        returnParam = wscOperation.ChangePassword(newPassword, oldPassword);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    //          returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }


        [ParameterValidator]
        public ResponseResult ConfirmRegistrationEmail(string Email, string Key)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email }, { "Key", Key } };
            ResponseResult returnParam = new ResponseResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ConfirmRegistrationEmail");
                        returnParam = wscOperation.ConfirmRegistrationEmail(Email, Key);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
                    returnParam = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);

                    returnParam = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    //          returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }
      


        #region Register New User


        //public WSCMSISDNValidityResponse RegisteredInWSC(string MSISDN)
        //{
        //    var param = new Dictionary<string, object> { { "MSISDN", MSISDN } };
        //    WSCMSISDNValidityResponse returnParam = new WSCMSISDNValidityResponse();
        //    //   using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
        //            {

        //                returnParam = wscOperation.RegisteredInWSC(MSISDN);
        //                return returnParam;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            returnParam.Response.ErrorMessage = ex.Message;

        //            return returnParam;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(stoe);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

        //            return returnParam;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(e.Message);
        //            returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException e)
        //        {
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(ex.Message);
        //            returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            returnParam.Response.ErrorMessage = ex.Message;

        //            return returnParam;
        //        }
        //    }
        //}

        [ParameterValidator]
        public booleanResult SendLoginCode(string MSISDN, string IDNumber, string lang)
        {

            var outParam = new Dictionary<string, object>();

            var param = new Dictionary<string, object>();
            // param.Add("Email", Email);
            param.Add("IDNumber", IDNumber);

            param.Add("MSISDN", MSISDN);
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SendLoginCode");

                        returnParam = wscOperation.SendLoginCode(MSISDN, IDNumber, lang);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (Exception ex)
                {



                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
                    //    returnParam.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }

        }

        // [ParameterValidator]
        //  public ResponseResult ReSendPasswordPin(string MSISDN, string IDNumber)
        //{


        //    var param = new Dictionary<string, object>();
        //   // param.Add("Email", Email);
        //    param.Add("IDNumber", IDNumber);
        //    param.Add("MSISDN", MSISDN);
        //    ResponseResult returnParam = null;
        //    using (Audit audit = new Audit(param, () => returnParam))
        //    {
        //        try
        //        {
        //            using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
        //            {

        //                returnParam = wscOperation.ReSendPasswordPin(MSISDN, IDNumber);
        //                param.Add("MSISDN", MSISDN);
        //                return returnParam;
        //            }
        //        }
        //        catch (FaultException ex)
        //        {
        //            returnParam = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            returnParam.ErrorMessage = ex.Message;

        //            return returnParam;
        //        }
        //        catch (SessionTimeOutException stoe)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(stoe);
        //            returnParam = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

        //            return returnParam;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(e);
        //            returnParam = (new ValidationMsg())[e._ResponseCode].Result;

        //            return returnParam;
        //        }
        //        catch (LoginIdExpireException e)
        //        {
        //            returnParam = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

        //            return returnParam;
        //        }
        //        catch (Exception ex)
        //        {
        //            LP.Core.Utilities.Logging.LPLogger.Error(ex);

        //            returnParam = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            returnParam.ErrorMessage = ex.Message;

        //            return returnParam;

        //        }
        //    }
        //}

        [ParameterValidator]
        public booleanResult ValidateLoginCode(string LoginCode, string MSISDN, string IDNumber)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "LoginCode", LoginCode }, { "IDNumber", IDNumber }, { "MSISDN", MSISDN } };
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ValidateLoginCode");

                        returnParam = wscOperation.ValidateLoginCode(LoginCode, MSISDN, IDNumber);
                        //param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //   returnParam.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public RegisterResponse Register(string Email, string password, string lang)
        {
            //   LPLogger.Information(string.Format("Invoke method {0}", "RegisterNewUserAccountType1"));
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            param.Add("Email", Email);


            RegisterResponse returnParam = new RegisterResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "Register");

                        returnParam = wscOperation.Register(Email, password, lang);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //  returnParam.ErrorMessage = ex.Message;
                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public booleanResult UpdateUserProfileRegistration(string MSISDN, string Email, string IDType, string IDNumber, string Password)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();

            param.Add("MSISDN", MSISDN);
            param.Add("Email", Email);
            param.Add("IDType", IDType);
            param.Add("IDNumber", IDNumber);


            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UpdateUserProfileRegistration");

                        returnParam = wscOperation.UpdateUserProfileRegistration(MSISDN, Email, IDType, IDNumber, Password);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;


                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //  returnParam.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
            }
        }

        #endregion

        [ParameterValidator]
        public booleanResult SetPassword(string Email, string Code, string Password, string lang)
        {
            var param = new Dictionary<string, object>();
            param.Add("Email", Email);
            param.Add("Code", Code);
            param.Add("Password", Password);
            booleanResult returnParam = new booleanResult();
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SetPassword");
                        returnParam = wscOperation.SetPassword(Email, Code, Password, lang);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    returnParam.result = false;
                    //  resp.ErrorMessage = ex.Message;

                    return returnParam;//
                }
            }
        }

        [ParameterValidator]
        public booleanResult ResetOrChangePassword(string MSISDN, string newPassword, string oldPassword)
        {
            var param = new Dictionary<string, object>();
            param.Add("MSISDN", MSISDN);
            param.Add("newPassword", newPassword);
            param.Add("oldPassword", oldPassword);
            var outParam = new Dictionary<string, object>();
            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ResetOrChangePassword");
                        returnParam = wscOperation.ResetOrChangePassword(MSISDN, newPassword, oldPassword);

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;

                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //   resp.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;//
                }
            }
        }
        [ParameterValidator]
        public booleanResult UnRegister()
        {
            //   LPLogger.Information(string.Format("Invoke method {0}", "RegisterNewUserAccountType1"));
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            // param.Add("MSISDN", MSISDN);


            booleanResult returnParam = new booleanResult();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (WCFOperationAPI wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "UnRegister");
                        returnParam = wscOperation.UnRegister();

                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(stoe);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(e);
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    returnParam.result = false;
                    return returnParam;
                }
                catch (Exception ex)
                {

                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //  returnParam.ErrorMessage = ex.Message;
                    returnParam.result = false;
                    return returnParam;
                }
            }

        }

        [ParameterValidator]
        public booleanResult NotifyDeActivation(string MSISDN)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("MSISDN", MSISDN);


            booleanResult boolResult = new booleanResult();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (WCFOperationAPI operation = new WCFOperationAPI(ModelState))
                    {
                        boolResult = operation.NotifyDeActivation(MSISDN);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "DeActivateBookingNumber");
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }

        [ParameterValidator]
        public booleanResult NotifyChangeNumber(string OldMSISDN, string NewMSISDN)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("OldMSISDN", OldMSISDN);
            param.Add("NewMSISDN", NewMSISDN);


            booleanResult boolResult = new booleanResult();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (WCFOperationAPI operation = new WCFOperationAPI(ModelState))
                    {
                        boolResult = operation.NotifyChangeNumber(OldMSISDN, NewMSISDN);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "NotifyChangeNumber");
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }


        //public booleanResult RegisterDeviceNotification(int RegId, string deviceId, string accessTaken)
        //{
        //    var param = new Dictionary<string, object>();
        //    var outParam = new Dictionary<string, object>();
        //    ResponseResult returnParam = null;
        //    param.Add("RegId", RegId);
        //    param.Add("deviceId", deviceId);
        //    param.Add("accessTaken", accessTaken);

        //    var boolResult = new booleanResult();
        //    using (Audit audit = new Audit(param, () => boolResult))
        //    {
        //        try
        //        {
        //            using (WCFOperationAPI operation = new WCFOperationAPI(ModelState))
        //            {
        //                boolResult = operation.RegisterDeviceNotification(RegId, deviceId, accessTaken);
        //                outParam.Add("boolResult", boolResult);
        //                audit.NotifyOutputParameters(outParam, "", "RegisterDeviceNotification");
        //                return boolResult;
        //            }
        //        }
        //        catch (SessionTimeOutException ex)
        //        {
        //            LPLogger.Error(ex);
        //            boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

        //            return boolResult;
        //        }
        //        catch (UnAuthorizedException e)
        //        {
        //            LPLogger.Error(e);
        //            boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

        //            return boolResult;
        //        }
        //        catch (LoginIdExpireException e)
        //        {
        //            LPLogger.Error(e);
        //            boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

        //            return boolResult;
        //        }
        //        catch (FaultException ex)
        //        {
        //            boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
        //            boolResult.Response.ErrorMessage = ex.Message;

        //            return boolResult;
        //        }
        //        catch (Exception ex)
        //        {
        //            LPLogger.Error(ex);
        //            // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

        //            boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
        //            //boolResult.Response.ErrorMessage = ex.Message;

        //            return boolResult;
        //        }
        //    }
        //}

        public ModelState ModelState { get; set; }


        #region this sectin have Method for Redmption
        /**********************************************************************************/
        /*Created By    :  Osama alkhalaf [abu zaid]                                      */
        /*Creation Date  :  24/06/2014                                                    */
        /**********************************************************************************/

        [ParameterValidator]
        public RedemptionTypeCodeResult GetPromotionCode(string lang)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            var returnParam = new RedemptionTypeCodeResult();
            using (var audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (var wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetRedemptionByCode");
                        returnParam = wscOperation.GetPromotionCode(lang);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException)
                {

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public InviterDataResult GetInviterData()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            var returnParam = new InviterDataResult();
            using (var audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (var wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetInviterData");
                        returnParam = wscOperation.GetInviterData();
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException)
                {

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public InviteeDataResult GetAllInviteesMSISDN()
        {
            var param = new Dictionary<string, object>();

            var outParam = new Dictionary<string, object>();
            var returnParam = new InviteeDataResult();
            using (var audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (var wscOperation = new WCFOperationAPI(ModelState))
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetAllInviteesMSISDN");
                        returnParam = wscOperation.GetAllInviteesMSISDN();
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
                catch (SessionTimeOutException)
                {

                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;


                    return returnParam;
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException e)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.Core.Utilities.Logging.LPLogger.Error(ex);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //    returnParam.Response.ErrorMessage = ex.Message;

                    return returnParam;
                }
            }
        }

        [ParameterValidator]
        public RedemptionTypeResult RedeemPromoCode(string promocode, string lang)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();
            ResponseResult returnParam = null;
            param.Add("promocode", promocode);
            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);
            var boolResult = new RedemptionTypeResult();
            using (var audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (var operation = new WCFOperationAPI(ModelState))
                    {
                        boolResult = operation.RedeemPromoCode(promocode, lang);
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "RedeemPromoCode");
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }




        public booleanResult ResetPromoCodeRdemption()
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            var boolResult = new booleanResult();
            using (var audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (var operation = new WCFOperationAPI(ModelState))
                    {
                        boolResult = operation.ResetPromoCodeRdemption();
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "ResetPromoCodeRdemption");
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
        }



   


        public booleanResult SendResetPasswordEmail(string Email)
        {
            var param = new Dictionary<string, object>();
            var outParam = new Dictionary<string, object>();

            if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                param.Add("MSISDN", ClientContext.Instance["MSISDN"]);

            ResponseResult returnParam = null;
            var boolResult = new booleanResult();
            using (var audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (var operation = new WCFOperationAPI(ModelState))
                    {
                        boolResult = operation.ResetPromoCodeRdemption();
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "ResetPromoCodeRdemption");
                        return boolResult;
                    }
                }
                catch (SessionTimeOutException ex)
                {
                    LPLogger.Error(ex);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;

                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return boolResult;
                }
                catch (LoginIdExpireException e)
                {
                    LPLogger.Error(e);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
                catch (Exception ex)
                {
                    LPLogger.Error(ex);
                    // audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId(), param);

                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //boolResult.Response.ErrorMessage = ex.Message;

                    return boolResult;
                }
            }
            //      tes1 @example.com: sucess, test5@  : invalid email

            //Email = Email.ToLower();


            //switch (Email)
            //{
            //    case "test1@example.com":
            //        return new booleanResult()
            //        {
            //            Response = (new ValidationMsg())[ResponseCode.Success].Result
            //        };

            //    case "test2@example.com":
            //        return new booleanResult()
            //        {
            //            Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result
            //        };



            //}
            //return new booleanResult()
            //{
            //    Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result
            //};
        }

     
        #endregion




    }
}
