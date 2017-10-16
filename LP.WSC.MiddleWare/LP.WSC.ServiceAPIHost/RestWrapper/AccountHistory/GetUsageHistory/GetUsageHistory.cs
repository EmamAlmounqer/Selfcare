using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Activation;
using System.Web;
using LP.WSC.Micro.DataContract.GetUsageHistory;

namespace LP.WSC.ServiceAPIHost.RestWrapper.AccountHistory.GetUsageHistory
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _GetUsageHistory : IGetUsageHistory
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetUsageHistory";

        private Service<ISCGetUsageHistory> service;
        public _GetUsageHistory()
        {
            service = new Service<ISCGetUsageHistory>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate)
        {
            UsageHistorySummaryResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUsageHistorySummary(planTypes,MSISDN,fromDate,toDate);
            });
            return returnData;
        }
    }

    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _GetUsageHistoryV2 : IGetUsageHistoryV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetUsageHistoryV2";

        private Service<ISCGetUsageHistory> service;
        public _GetUsageHistoryV2()
        {
            service = new Service<ISCGetUsageHistory>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate)
        {
            UsageHistorySummaryResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetUsageHistorySummary(planTypes, MSISDN, fromDate, toDate);
            });
            return returnData;
        }
    }
}