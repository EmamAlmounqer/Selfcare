using LP.WSC.Micro.DataContract.GetLookUps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetLookUps
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetLookUps/V1")]
    interface IGetLookUps 
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCountry?lang={lang}")]
        GetCountryResponse GetCountry(string lang);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetChangeNumberFees")]
        GetChangeNumberFeesResponse GetChangeNumberFees();

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetdeliveryCancellationFees")]
        GetdeliveryCancellationFeesResponse GetdeliveryCancellationFees();

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentDateTime")]
        GetCurrentDateTimeResponse GetCurrentDateTime();
    }
}
