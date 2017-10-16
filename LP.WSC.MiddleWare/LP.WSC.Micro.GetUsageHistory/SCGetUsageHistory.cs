using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetUsageHistory;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.GetUsageHistory
{
    public class SCGetUsageHistory : ISCGetUsageHistory, IGetUsageHistory
    {
        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "planTypes", planTypes },{ "MSISDN", MSISDN },{ "fromDate", fromDate },{ "toDate", toDate },};
            UsageHistorySummaryResponse returnParam = new UsageHistorySummaryResponse();
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (GetUsageHistoryOperation opration = new GetUsageHistoryOperation())
                    {
                        returnParam = opration.GetUsageHistorySummary(planTypes,MSISDN,fromDate,toDate);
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