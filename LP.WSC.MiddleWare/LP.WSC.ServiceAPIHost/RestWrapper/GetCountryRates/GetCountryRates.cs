using LP.WSC.Micro.DataContract.GetCountryRates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetCountryRates
{
    public class _GetCountryRates : IGetCountryRates
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IGetCountryRates";

        private Service<ISCGetCountryRates> service;

        public _GetCountryRates()
        {
            service = new Service<ISCGetCountryRates>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetCountryRatesResponse GetCountryRates(string iso3)
        {
            GetCountryRatesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCountryRates(iso3);
            });
            return returnData; ;
        }

        public GetInternationalPlanCountriesResponse GetInternationalPlanCountries(string lang)
        {
            GetInternationalPlanCountriesResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetInternationalPlanCountries(lang);
            });
            return returnData; ;
        }
    }
}