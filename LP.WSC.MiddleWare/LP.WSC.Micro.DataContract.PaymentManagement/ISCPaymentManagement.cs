using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.PaymentManagement
{
    [ServiceContract]
    public interface ISCPaymentManagement
    {
        [OperationContract]
        RetryPaymentResponse RetryPayment(string MSISDN);

        [OperationContract]
        SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransactionOnlinePayment(string planIds, string MSISDN, string CVV, int transactionType);

        [OperationContract]
        ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status);

        [OperationContract]
        PaymentTransactionResult GetPendingPayments();
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/PaymentManagement/V1")]
    public interface IPaymentManagement
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RetryPayment?MSISDN={MSISDN}")]
        RetryPaymentResponse RetryPayment(string MSISDN);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SubmitPlanTransactionOnlinePayment?planIds={planIds}&MSISDN={MSISDN}&CVV={CVV}&transactionType={transactionType}")]
        SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransactionOnlinePayment(string planIds, string MSISDN, string CVV, int transactionType);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmOnlinePaymentTransaction?orderId={orderId}&status={status}")]
        ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPendingPayments")]
        PaymentTransactionResult GetPendingPayments();

    }
}
