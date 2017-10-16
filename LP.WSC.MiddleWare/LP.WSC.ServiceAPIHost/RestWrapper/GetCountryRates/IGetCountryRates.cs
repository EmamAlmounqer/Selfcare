using LP.WSC.Micro.DataContract.GetCountryRates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetCountryRates
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetCountryRates/V1")]
    interface IGetCountryRates
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCountryRates?iso3={iso3}")]
        GetCountryRatesResponse GetCountryRates(string iso3);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetInternationalPlanCountries")]
        GetInternationalPlanCountriesResponse GetInternationalPlanCountries(string lang);
    }
}
