using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.RechargeAccountBalance
{
    [ServiceContract]
    public interface ISCRechargeAccountBalance
    {
        [OperationContract]
        booleanResult RechargeBalance(string MSISDN, decimal amount);
        [OperationContract]
        PaymentOneTimeResults RechargeBalanceOnlinePayment(string CVV,string MSISDN, decimal amount,bool skipPendingPaymentCheck);
        [OperationContract]
        spendingResponse GetSpendinglimit(string MSISDN);
        [OperationContract]
        booleanResult SetSpendinglimit(string MSISDN , int Spendlimitvalue);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/RechargeAccountBalance/V2")]
   public interface IRechargeAccountBalanceV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RechargeBalance?MSISDN={MSISDN}&amount={amount}")]
        booleanResult RechargeBalance(string MSISDN, decimal amount);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RechargeBalanceOnlinePayment?CVV={CVV}&MSISDN={MSISDN}&amount={amount}&skipPendingPaymentCheck={skipPendingPaymentCheck}")]
        PaymentOneTimeResults RechargeBalanceOnlinePayment(string CVV,string MSISDN, decimal amount,bool skipPendingPaymentCheck);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetSpendinglimit?MSISDN={MSISDN}")]
        spendingResponse GetSpendinglimit(string MSISDN);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SetSpendinglimit?MSISDN={MSISDN}&Spendlimitvalue={Spendlimitvalue}")]
        booleanResult SetSpendinglimit(string MSISDN, int Spendlimitvalue);
    }
}
