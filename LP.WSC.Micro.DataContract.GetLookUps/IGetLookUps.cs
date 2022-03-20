using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.GetLookUps
{
    [ServiceContract]
    public interface ISCGetLookUps
    {
        [OperationContract]
        GetCountryResponse GetCountry(string lang);

        [OperationContract]
        GetChangeNumberFeesResponse GetChangeNumberFees();

        [OperationContract]
        GetdeliveryCancellationFeesResponse GetDeliveryCancellationFees();

        [OperationContract]
        GetCurrentDateTimeResponse GetCurrentDateTime();
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetLookUps/V1")]
    public interface IGetLookUps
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
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetDeliveryCancellationFees")]
        GetdeliveryCancellationFeesResponse GetDeliveryCancellationFees();

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentDateTime")]
        GetCurrentDateTimeResponse GetCurrentDateTime();
    }
}
