using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContact.RechargeAccountBalance;

namespace LP.WSC.ServiceAPIHost.RestWrapper.RechargeAccountBalance
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/RechargeAccountBalance/V1")]
    interface IRechargeAccountBalance
    {
          [OperationContract()]
          [WebInvoke(Method = "GET",
          ResponseFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RechargeBalance?MSISDN={MSISDN}&amount={amount}")]
          booleanResult RechargeBalance(string MSISDN, decimal amount);

          [OperationContract()]
          [WebInvoke(Method = "GET",
          ResponseFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetSpendinglimit?MSISDN={MSISDN}")]
          spendingResponse GetSpendinglimit(string MSISDN);
         
         
          [OperationContract()]
          [WebInvoke(Method = "GET",
          ResponseFormat = WebMessageFormat.Json,
          BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SetSpendinglimit?MSISDN={MSISDN}&Spendlimitvalue={Spendlimitvalue}")]
          booleanResult SetSpendinglimit(string MSISDN,int Spendlimitvalue);
    }


    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/RechargeAccountBalance/V2")]
    interface IRechargeAccountBalanceV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RechargeBalance?MSISDN={MSISDN}&amount={amount}")]
        booleanResult RechargeBalance(string MSISDN, decimal amount);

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
