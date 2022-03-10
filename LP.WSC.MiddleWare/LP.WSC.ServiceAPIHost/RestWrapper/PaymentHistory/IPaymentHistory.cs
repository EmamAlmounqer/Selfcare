using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using LP.WSC.Micro.DataContract.PaymentHistory;

namespace LP.WSC.ServiceAPIHost.RestWrapper.PaymentHistory
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/PaymentHistory/V1")]
    public interface IPaymentHistory
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPaymentTransactionsHistory?fromDate={fromDate}&toDate={toDate}&MSISDN={MSISDN}")]
        LP.WSC.Micro.DataContract.PaymentHistory.GetPaymentTransactionsHistoryResponse GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
           UriTemplate = "GetSpendingTransactions?fromDate={fromDate}&toDate={toDate}&MSISDN={MSISDN}")]
        GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/PaymentHistory/V2")]
    public interface IPaymentHistoryV2
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPaymentTransactionsHistory?fromDate={fromDate}&toDate={toDate}&MSISDN={MSISDN}")]
        LP.WSC.Micro.DataContract.PaymentHistoryV2.PaymentTransactionsLogs GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
           UriTemplate = "GetSpendingTransactions?fromDate={fromDate}&toDate={toDate}&MSISDN={MSISDN}")]
        LP.WSC.Micro.DataContract.PaymentHistoryV2.GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN);
    }
}