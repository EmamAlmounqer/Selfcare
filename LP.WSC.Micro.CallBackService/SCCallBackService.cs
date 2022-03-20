using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.CallBackService;
using Microsoft.ServiceBus.Messaging;

namespace LP.WSC.Micro.CallBackService
{
    public class SCCallBackService : ISCCallBackService
    {
        public void TerminationAccount(string email)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> {
            { "email", email }};
            booleanResult returnParam = new booleanResult();

            try
            {
                CallBackServiceOpreation opration = new CallBackServiceOpreation();
                returnParam = opration.TerminationAccount(email);
            }

            catch (FaultException ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "email:"+ email, ex);
                returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                //return returnParam;
            }
            catch (SessionTimeOutException stoe)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "email:" + email, stoe);
                returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                //return returnParam;
            }
            catch (UnAuthorizedException e)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "email:" + email, e);
                returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                //return returnParam;
            }
            catch (LoginIdExpireException e)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "email:" + email, e);
                returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                //return returnParam;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "email:" + email, ex);

                returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                //return returnParam;
            }
        }
    }
}

