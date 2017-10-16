using LP.WSC.Core.SessionsManagement;
using System;
using System.Collections.Generic;
using LP.WSC.Micro.DataContact.PasswordManagement;
using LP.WSC.Core.General;
using System.ServiceModel.Activation;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.PasswordManagement
{
    [CustomInspectorBehavior]
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public partial class SCPassword : ISCPasswordManagement, IPasswordMGMT
    {
        private ValidationMsg validationMsg;

        public SCPassword()
        {
            validationMsg = new ValidationMsg();
        }
        public booleanResult ChangePassword(string newPassword, string oldPassword)
        {
            var param = new Dictionary<string, object>();
            param.Add("newPassword", newPassword);
            param.Add("oldPassword", oldPassword);
            var outParam = new Dictionary<string, object>();
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PasswordOperation wscOperation = new PasswordOperation())
                    {
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ChangePassword");
                        returnParam.Response = wscOperation.ChangePassword(newPassword, oldPassword);
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;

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
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;

                    return returnParam;
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;

                    return returnParam;
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }

        public booleanResult VerifyPassword(string Password)
        {
            var param = new Dictionary<string, object>();
            param.Add("Password", Password);
            var outParam = new Dictionary<string, object>();
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PasswordOperation wscOperation = new PasswordOperation())
                    {
                        returnParam.Response = wscOperation.VerifyPassword(Password);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "VerifyPassword");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    returnParam.Response.ErrorMessage = ex.Message;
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
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return returnParam;
                }
            }
        }
    }
}