using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using LP.WSC.Micro.DataContract.GetUsageHistory;

namespace LP.WSC.ServiceAPIHost.RestWrapper.AccountHistory.GetUsageHistory
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetUsageHistory/V1")]
    public interface IGetUsageHistory
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUsageHistorySummary?planTypes={planTypes}&MSISDN={MSISDN}&fromDate={fromDate}&toDate={toDate}")]
        UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetUsageHistory/V2")]
    public interface IGetUsageHistoryV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUsageHistorySummary?planTypes={planTypes}&MSISDN={MSISDN}&fromDate={fromDate}&toDate={toDate}")]
        UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate);
    }
}