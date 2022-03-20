using System;
using System.Collections.Generic;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.PasswordManagement;
using VMSA.Common.AuditLog;
using System.ServiceModel;

namespace LP.WSC.Micro.PasswordManagement
{
    public partial class SCPassword : ISCPasswordManagement, IPasswordMGMT
    {
        public booleanResult SetPassword(string email, string code, string newPassword, string lang)
        {
            var param = new Dictionary<string, object>();
            param.Add("email", email);
            param.Add("code", code);
            param.Add("newPassword", newPassword);
            param.Add("lang", lang);
            var outParam = new Dictionary<string, object>();
            booleanResult returnParam = new booleanResult();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PasswordOperation wscOperation = new PasswordOperation())
                    {
                        returnParam.Response = wscOperation.SetPassword(email, code, newPassword, lang);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SetPassword");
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
    }
}