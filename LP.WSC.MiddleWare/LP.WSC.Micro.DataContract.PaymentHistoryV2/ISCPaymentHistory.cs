using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.PaymentHistoryV2
{
      [ServiceContract]
    public interface ISCPaymentHistoryV2
    {
      [OperationContract]
      PaymentTransactionsLogs GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN);
      [OperationContract]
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

    [ServiceContract]
    public interface ISCPaymentHistoryV3
    {
        [OperationContract]
        PaymentTransactionsLogs GetPaymentTransactionsHistory(string fromDate, string toDate, string MSISDN);
        [OperationContract]
        GetSpendingTransactionResponse GetSpendingTransactions(string fromDate, string toDate, string MSISDN);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/PaymentHistory/V3")]
    public interface IPaymentHistoryV3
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

