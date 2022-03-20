using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using LP.WSC.Micro.DataContact.CheckEmail;

namespace LP.WSC.Micro.CheckEmail
{

    public class SCCheckEmail : ISCCheckEmail, ICheckEmail
    {
        /// <summary>
        /// to verify email address
        /// </summary>
        /// <param name="email">email address</param>
        /// <returns></returns>
        public CheckEmailResponse CheckEmail(string email)
        {
            var param = new Dictionary<string, object>();
            param.Add("email", email);
            var outParam = new Dictionary<string, object>();
            CheckEmailResponse returnParam = new CheckEmailResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (CheckEmailOpreation checkEmailOpreation = new CheckEmailOpreation())
                    {
                        returnParam = checkEmailOpreation.CheckEmail(email);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckEmail");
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