using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.GetUsageHistory
{
    [ServiceContract]
    public interface ISCGetUsageHistory
    {
        [OperationContract]
        UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate);
    }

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
    [ServiceContract]
    public interface ISCGetUsageHistoryV2
    {
        [OperationContract]
        UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, string fromDate, string toDate);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetUsageHistory/V3")]
    public interface IGetUsageHistoryV3
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUsageHistorySummary?planTypes={planTypes}&MSISDN={MSISDN}&filterId={filterId}")]
        UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, int filterId);
    }
    [ServiceContract]
    public interface ISCGetUsageHistoryV3
    {
        [OperationContract]
        UsageHistorySummaryResponse GetUsageHistorySummary(string planTypes, string MSISDN, int filterId);
    }

}
