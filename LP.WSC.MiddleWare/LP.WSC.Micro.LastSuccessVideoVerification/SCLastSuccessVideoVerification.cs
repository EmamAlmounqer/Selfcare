using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.LastSuccessVideoVerification;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.LastSuccessVideoVerification
{
    public class SCLastSuccessVideoVerification : ISCLastSuccessVideoVerification,ILastSuccessVideoVerification
    {

        public LastSuccessVideoVerificationResponse GetLastSuccessVideoVerification()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {};
            LastSuccessVideoVerificationResponse returnParam = new LastSuccessVideoVerificationResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (LastSuccessVideoVerificationOperation opration = new LastSuccessVideoVerificationOperation())
                    {
                        returnParam = opration.GetLastSuccessVideoVerification();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetLastSuccessVideoVerification");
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