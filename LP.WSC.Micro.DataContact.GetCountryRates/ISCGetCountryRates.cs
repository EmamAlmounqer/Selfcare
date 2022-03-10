using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.GetCountryRates
{
    [ServiceContract]
    public interface ISCGetCountryRates
    {
        [OperationContract]
        GetCountryRatesResponse GetCountryRates(string iso3);

        [OperationContract]
        GetInternationalPlanCountriesResponse GetInternationalPlanCountries(string lang);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetCountryRates/V1")]
    public interface IGetCountryRates
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCountryRates?iso3={iso3}")]
        GetCountryRatesResponse GetCountryRates(string iso3);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetInternationalPlanCountries?lang={lang}")]
        GetInternationalPlanCountriesResponse GetInternationalPlanCountries(string lang);
    }
}
