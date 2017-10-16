using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts.Restful
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface IAccountManagmentREST : IHasModelStateService
    {
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
           UriTemplate = "GetAccountHistoryByType?fromDate={fromDate}&toDate={toDate}&eventType={eventType}&quantity={quantity}&MSISDN={MSISDN}")]
        UserAccountHistoryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string quantity, string MSISDN);

        //[OperationContract]
        //[WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        //  UriTemplate = "GetAccumulativeAccountHistoryByType?fromDate={fromDate}&toDate={toDate}&eventType={eventType}")]
        //UserAccountHistoryResponse GetAccumulativeAccountHistoryByType(string fromDate, string toDate, string eventType);

      

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "PrintAccountHistoryByType?fromDate={fromDate}&toDate={toDate}&eventType={eventType}&MSISDN={MSISDN}&lang={Lang}")]
        Stream PrintAccountHistoryByType(string fromDate, string toDate, string eventType, string MSISDN,string Lang);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "GetRelatedMSISDNs")]
        GetRelatedMSISDNsResponse GetRelatedMSISDNs();

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "GetPaymentAccountHistory?fromDate={fromDate}&toDate={toDate}")]
        UserAccountHistoryResponse GetPaymentAccountHistory(string fromDate, string toDate);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "PrintPaymentAccountHistory?fromDate={fromDate}&toDate={toDate}")]
        Stream PrintPaymentAccountHistory(string fromDate, string toDate);

    }
}
