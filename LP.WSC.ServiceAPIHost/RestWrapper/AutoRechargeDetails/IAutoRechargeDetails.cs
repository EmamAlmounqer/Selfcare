using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;
using LP.WSC.Micro.DataContract.GetStarterPlan;

namespace LP.WSC.ServiceAPIHost.RestWrapper.AutoRechargeDetails
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/AutoRechargeDetails/V1")]
    interface IAutoRechargeDetails
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAutoRechargeDetails?MSISDN={MSISDN}")]
        GetAutoRechargeDetailsResponse GetAutoRechargeDetails(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SetAutoRechargeDetails?MSISDN={MSISDN}&minimumRechargeBalance={minimumRechargeBalance}&Amount={Amount}&AutoRechargeStatus={AutoRechargeStatus}")]
        SetAutoRechargeDetailsResponse SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool AutoRechargeStatus);

        [OperationContract()]
        [WebInvoke(Method = "GET",
                        ResponseFormat = WebMessageFormat.Json,
                        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmRecharge?transactionNumber={transactionNumber}")]
        ConfirmRechargeResponse ConfirmRecharge(int transactionNumber);

        [OperationContract()]
        [WebInvoke(Method = "GET",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "AutomaticRechargeFromCard?MSISDN={MSISDN}")]
        AutomaticRechargeFromCardResponse AutomaticRechargeFromCard(string MSISDN);
    }


    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/AutoRechargeDetails/V2")]
    interface IAutoRechargeDetailsV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAutoRechargeDetails?MSISDN={MSISDN}")]
        GetAutoRechargeDetailsResponse GetAutoRechargeDetails(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
              ResponseFormat = WebMessageFormat.Json,
              BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SetAutoRechargeDetails?MSISDN={MSISDN}&minimumRechargeBalance={minimumRechargeBalance}&Amount={Amount}&AutoRechargeStatus={AutoRechargeStatus}")]
        SetAutoRechargeDetailsResponse SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool AutoRechargeStatus);

        [OperationContract()]
        [WebInvoke(Method = "GET",
                        ResponseFormat = WebMessageFormat.Json,
                        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmRecharge?transactionNumber={transactionNumber}")]
        ConfirmRechargeResponse ConfirmRecharge(int transactionNumber);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "AutomaticRechargeFromCard?MSISDN={MSISDN}")]
        AutomaticRechargeFromCardResponse AutomaticRechargeFromCard(string MSISDN);
    }
}
