using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.BusinessSettings;
using VMSA.Common.AuditLog;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.BusinessSettings
{
    public class SCBusinessSettings : ISCBusinessSettings, IBusinessSettings
    {
        public SettingsResponse GetBusinessConfiguration()
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };


            SettingsResponse returnParam = new SettingsResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (BusinessSettingsOperation opration = new BusinessSettingsOperation())
                    {
                        returnParam = opration.GetBusinessConfiguration();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetBusinessConfiguration");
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
    }

}