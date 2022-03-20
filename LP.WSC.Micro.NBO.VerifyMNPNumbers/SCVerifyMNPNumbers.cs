using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.VerifyMNPNumbers;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.VerifyMNPNumbers
{
    public class SCVerifyMNPNumbers : ISCVerifyMNPNumbers, IVerifyMNPNumbers
    {
        /// <summary>
        /// to check the number before Port In
        /// </summary>
        /// <param name="externalNumber">phone number to Port In</param>
        /// <param name="operator">the operator for external number</param>
        /// <returns></returns>
        public VerifyMNPNumberResponse VerifyMNPNumber(string externalNumber, int @operator)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "ExternalNumber", externalNumber }, { "operator", @operator } };
            VerifyMNPNumberResponse returnParam = new VerifyMNPNumberResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using( VerifyMNPNumbersOperation opration = new VerifyMNPNumbersOperation())
                    {
                        returnParam = opration.VerifyMNPNumber(externalNumber, @operator);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "VerifyMNPNumber");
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
                }
                return returnParam;
            }
        }
    }
}