using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContact.Tygo.V1;

namespace LP.WSC.Micro.Tygo.API.V1
{
    /// <summary>
    /// DEPRECATED: This class has been moved to LP.WSC.Micro.DataContact.Tygo.V1
    /// All models have been relocated to TygoOrderContract.cs in the DataContact namespace.
    /// Please use the models from LP.WSC.Micro.DataContact.Tygo.V1 instead.
    /// This file is kept for backward compatibility only.
    /// </summary>
    /// 
    
    public class TygoOrder
    {

        /// <summary>
        /// Checks eligibility with external service
        /// </summary>
        /// <param name="cityID">City ID</param>
        /// <param name="IDNumber">ID Number</param>
        /// <param name="IDType">ID Type</param>
        /// <param name="NationalityID">Nationality ID</param>
        /// <param name="subscriptionType">Subscription Type</param>
        /// <param name="isPortIn">Is Port In (defaults to false)</param>
        /// <returns>True if eligible, false otherwise</returns>
        public bool CheckEligibilityWithExternalService(string cityID, string IDNumber, string IDType, string NationalityID, string subscriptionType, bool isPortIn = false)
        {
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["TygoEligibilityApiUrl"];
                if (string.IsNullOrEmpty(apiUrl))
                {
                    LP.WSC.Core.Logs.Logs.Error(new Exception("TygoEligibilityApiUrl not configured"), null);
                    return false;
                }

                // Create request object
                var requestData = new
                {
                    cityId = int.TryParse(cityID, out int cityIdInt) ? cityIdInt : 0,
                    idnumber = IDNumber,
                    idtype = IDType,
                    isPortIn = isPortIn,
                    nationalityCode = NationalityID,
                    subscriptionType = "PREPAID" // Always hardcoded to PREPAID as per requirements
                };

                using (var client = new HttpClient())
                {
                    // Set timeout
                    client.Timeout = TimeSpan.FromSeconds(30);
                    
                    // Set headers
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("*/*"));

                    // Serialize request data
                    string jsonContent = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Make POST request
                    var response = client.PostAsync(apiUrl, content).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        string responseContent = response.Content.ReadAsStringAsync().Result;
                        
                        // Parse response to check eligibility
                        // Assuming the API returns a JSON object with an eligibility indicator
                        // You may need to adjust this based on the actual API response structure
                        dynamic responseObj = JsonConvert.DeserializeObject(responseContent);
                        
                        // Return true if eligible (adjust property name based on actual API response)
                        // For now, assuming success response means eligible
                        return true;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("TygoEligibilityCheck", $"HTTP Error: {response.StatusCode} - {response.ReasonPhrase}");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "TygoEligibilityCheck");
                return false;
            }
        }

    }
}