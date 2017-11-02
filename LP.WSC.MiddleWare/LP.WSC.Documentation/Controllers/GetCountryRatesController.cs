using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;

namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class GetCountryRatesController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {

        /// <summary>
        ///
        /// </summary>
        /// <param name="bookingCode"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>

        [HttpGet]
        [System.Web.Http.Route("GetCountryRates_v1")]

        public GetCountryRates_V1.GetCountryRatesResponse GetCountryRates(string iso3, string sessionID, string loginId)
        {
            GetCountryRates_V1.GetCountryRatesResponse ObjSaveCustomerSelectionResult = null;
            using (GetCountryRates_V1.SCGetCountryRatesClient client = new GetCountryRates_V1.SCGetCountryRatesClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjSaveCustomerSelectionResult = client.GetCountryRates(iso3);
                }
            }
            return ObjSaveCustomerSelectionResult;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [HttpGet]
        [System.Web.Http.Route("GetInternationalPlanCountries_v1")]

        public GetCountryRates_V1.GetInternationalPlanCountriesResponse GetInternationalPlanCountries(  string loginId,string sessionID=null)
        {
            GetCountryRates_V1.GetInternationalPlanCountriesResponse ObjSaveCustomerSelectionResult = null;
            using (GetCountryRates_V1.SCGetCountryRatesClient client = new GetCountryRates_V1.SCGetCountryRatesClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjSaveCustomerSelectionResult = client.GetInternationalPlanCountries();
                }
            }
            return ObjSaveCustomerSelectionResult;
        }

    }
}