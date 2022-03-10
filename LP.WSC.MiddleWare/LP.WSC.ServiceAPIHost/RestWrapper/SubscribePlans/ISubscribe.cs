using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;
using LP.WSC.Micro.DataContract.SubscribePlans;


namespace LP.WSC.ServiceAPIHost.RestWrapper.SubscribePlans
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Subscribe/V1")]
     public interface ISubscribe
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Subscribe?MSISDN={MSISDN}&ID={ID}")]
        SubscribeResponse Subscribe(string MSISDN, string ID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Unsubscribe?MSISDN={MSISDN}&ID={ID}")]
        booleanResult Unsubscribe(string MSISDN, string ID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ChangePlan?MSISDN={MSISDN}&newID={newID}")]
        ChangePlanResponse ChangePlan(string MSISDN, int newID);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Subscribe/V2")]
    public interface ISubscribeV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Subscribe?MSISDN={MSISDN}&ID={ID}")]
        SubscribeResponse Subscribe(string MSISDN, string ID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Unsubscribe?MSISDN={MSISDN}&ID={ID}")]
        booleanResult Unsubscribe(string MSISDN, string ID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ChangePlan?MSISDN={MSISDN}&newID={newID}")]
        ChangePlanResponse ChangePlan(string MSISDN, int newID);
    }
}
