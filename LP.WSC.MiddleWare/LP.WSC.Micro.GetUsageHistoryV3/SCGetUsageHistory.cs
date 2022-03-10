using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetUsageHistory;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetUsageHistoryV3
{
    public class SCGetUsageHistory : ISCGetUsageHistoryV3, IGetUsageHistoryV3
    {
        /// <summary>
        /// to get the Summary for usage history
        /// </summary>
        /// <param name="planTypes">type of plan not used any more</param>
        /// <param name="MSISDN" > phone number</param>
        /// <param name="filterId">to specify the duration of data</param>
        /// <returns></returns>
        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN,int filterId)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "planTypes", planTypes },{ "MSISDN", MSISDN },{ "filterId", filterId },};
            UsageHistorySummaryResponse returnParam = new UsageHistorySummaryResponse();

            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUsageHistoryOperation opration = new GetUsageHistoryOperation())
                    {
                        returnParam = opration.GetUsageHistorySummary(planTypes,MSISDN, filterId);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetUsageHistorySummary");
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