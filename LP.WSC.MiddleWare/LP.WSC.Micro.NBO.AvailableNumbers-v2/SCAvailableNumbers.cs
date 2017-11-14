using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.AvailableNumbers;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.NBO.AvailableNumbers
{
    public class SCAvailableNumbers : ISCAvailableNumbersV2 , IAvailableNumbersV2
    {
        /// <summary>
        /// To get list of random numbers available to reserve
        /// </summary>
        /// <param name="pageSize">count of available numbers you will get</param>
        /// <returns></returns>
        public AvailableNumbersWithVanityLevelResponse GetAvailableNumbers( int pageSize,string vanityLevelIDs)
        {

            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object>();
            param.Add("pageSize", pageSize);
            AvailableNumbersWithVanityLevelResponse returnParam = new AvailableNumbersWithVanityLevelResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (AvailableNumbersOperation opration = new AvailableNumbersOperation())
                    {
                      
                        returnParam= opration.GetAvailableNumbers(pageSize, vanityLevelIDs);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetAvailableNumbers");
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
                catch (LoginIdExpireException )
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