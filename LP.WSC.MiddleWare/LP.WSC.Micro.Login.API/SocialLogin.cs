using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.SessionsManagement;

using LP.WSC.Core.SecurityManagement;
using LP.WSC.Micro.DataContact.Login;
using LP.WSC.Core.General;
using System.ServiceModel.Activation;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.Login.API
{
    public partial class LoginController
    {
        public LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang)
        {
            var param = new Dictionary<string, object>();
            param.Add("token", token);
            param.Add("socialMediaType", socialMediaType.ToString());
            param.Add("lang", lang);
            var outParam = new Dictionary<string, object>();
            LoginData returnParam = new LoginData();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (LoginOperation connectOperation = new LoginOperation())
                    {
                        returnParam = connectOperation.SocialLogin(token, socialMediaType, lang);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "SocialLogin");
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
                catch (LoginIdExpireException)
                {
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

        public GetEmailByTokenResponse GetEmailByToken(string token, SocialMediaType socialMediaType)
        {
            var param = new Dictionary<string, object>();
            param.Add("token", token);
            param.Add("socialMediaType", socialMediaType.ToString());
            var outParam = new Dictionary<string, object>();
            GetEmailByTokenResponse returnParam = new GetEmailByTokenResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (LoginOperation loginOperation = new LoginOperation())
                    {
                        returnParam = loginOperation.GetEmailByToken(token, socialMediaType);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetEmailByToken");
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
                catch (LoginIdExpireException)
                {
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
    }
}