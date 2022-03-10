using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace DataContract.WebSiteAPIs
{
    [ServiceContract]
    public interface ISCWebSiteAPIs
    {
        [OperationContract]
        GetPlansAndPricingTableResponse GetPlansAndPricingTable();

        [OperationContract]
        booleanResult SendDirectLink(string email, string phoneNumber);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPlansAndPricingTable/V1")]
    public interface IWebSiteAPIs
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
