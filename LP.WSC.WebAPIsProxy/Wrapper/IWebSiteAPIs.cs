using DataContract.WebSiteAPIs;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.ServiceAPIHost.Wrapper.WebSiteAPIs
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlansAndPricingTable/V1")]
    interface IWebSiteAPIs
    {
         [OperationContract]
         [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPlansAndPricingTable")]
        GetPlansAndPricingTableResponse GetPlansAndPricingTable();

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SendDirectLink?phoneNumber={phoneNumber}&email={email}")]
        booleanResult SendDirectLink(string phoneNumber, string email);
    }
}
