using LP.WSC.Documentation.IDUpdate_V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{/// <summary>
/// 
/// </summary>
    public class CustomerPreferencesController : ApiController
    {
        /// <summary>
        ///  Update Customer Preferences.
        /// </summary>
        /// <param name="MSISDN">MSISDN</param>
        /// <returns></returns>
        // Post: CustomerPreferences_v1
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("UpdateCustomerPreferences_v1")]
        public CustomerPreferences_V1.UpdateCustomerPreferencesResult UpdateCustomerPreferences(string MSISDN, List<CustomerPreferences_V1.preferences> preferences, string sessionID, string loginId)
        {
            CustomerPreferences_V1.UpdateCustomerPreferencesResult UpdateCustomerPreferencesResponse = null;
            using (CustomerPreferences_V1.SCCustomerPreferencesClient client = new CustomerPreferences_V1.SCCustomerPreferencesClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    UpdateCustomerPreferencesResponse = client.UpdateCustomerPreferences(MSISDN, preferences);
                }
            }
            return UpdateCustomerPreferencesResponse;
        }

        /// <summary>
        ///  Get Customer Preferences.
        /// </summary>
        /// <param name="MSISDN">MSISDN</param>
        /// <returns></returns>
        // GET: CustomerPreferences_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCustomerPreferences_v1")]
        public CustomerPreferences_V1.GetCustomerPreferencesResult GetCustomerPreferences(string MSISDN, string sessionID, string loginId)
        {
            CustomerPreferences_V1.GetCustomerPreferencesResult GetCustomerPreferencesResultResponse = null;
            using (CustomerPreferences_V1.SCCustomerPreferencesClient client = new CustomerPreferences_V1.SCCustomerPreferencesClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    GetCustomerPreferencesResultResponse = client.GetCustomerPreferences(MSISDN);
                }
            }
            return GetCustomerPreferencesResultResponse;
        }
    }
}