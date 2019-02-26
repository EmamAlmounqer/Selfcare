using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.PasswordManagement;
using LP.WSC.Core.General;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.PasswordManagement.API
{
    public class ValidateVerificationCode
    {
        public booleanResult ValidateVerificationCode1(string code, string MSISDNOrEmail)
        {
            string Email = string.Empty;
            booleanResult returnParam = new booleanResult();

            var param = new Dictionary<string, object>();
            param.Add("code", code);
            var outParam = new Dictionary<string, object>();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (PasswordOperation wscOperation = new PasswordOperation())
                    {
                        returnParam.Response = wscOperation.ValidateVerificationCode(code, MSISDNOrEmail);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ValidateVerificationCode");
                        return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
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
                    LP.WSC.Core.Logs.Logs.Error(e, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return returnParam;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                }
                return returnParam;
            }
        }
    }
}