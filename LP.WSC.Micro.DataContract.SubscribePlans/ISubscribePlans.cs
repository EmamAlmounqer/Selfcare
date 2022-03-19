using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.SubscribePlans
{
    [ServiceContract]
    public interface ISubscribePlans
    {
        [OperationContract]
        SubscribeResponse Subscribe(string MSISDN, string ID);
        [OperationContract]
        booleanResult Unsubscribe(string MSISDN, string ID);
        [OperationContract]
        ChangePlanResponse ChangePlan(string MSISDN, int newID);
    }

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
