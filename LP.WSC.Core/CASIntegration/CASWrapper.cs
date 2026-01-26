using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.CASIntegration
{
    /// <summary>
    /// CAS Activation REST API wrapper for reusable CAS integration
    /// </summary>
    public class CASWrapper
    {
        private static string _baseAddress = string.Empty;
        private static AuthenticationHeaderValue _basicAuthHeader = null;

        static CASWrapper()
        {
            // Default to the provided CAS endpoint, but allow override via config
            _baseAddress = ConfigurationManager.AppSettings["CASBaseUrl"];

            // Initialize Basic Auth header once from config
            string casUserName = ConfigurationManager.AppSettings["CASUserName"];
            string casPassword = ConfigurationManager.AppSettings["CASPassword"];
            if (!string.IsNullOrEmpty(casUserName) && !string.IsNullOrEmpty(casPassword))
            {
                string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{casUserName}:{casPassword}"));
                _basicAuthHeader = new AuthenticationHeaderValue("Basic", credentials);
            }
        }

        /// <summary>
        /// Calls CAS activation REST API endpoint
        /// </summary>
        /// <param name="request">CAS activation request</param>
        /// <returns>CAS activation response</returns>
        public static CasActivationResponse CallCasActivation(CasActivationRequest request)
        {
            CasActivationResponse response = new CasActivationResponse();
            HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(100);

            try
            {
                // Use the configured URL directly (should be full URL)
                Uri baseUri = new Uri(_baseAddress);
                string endpoint = "/tygo/activation";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*")); // ACCEPT HEADER
                
                if (_basicAuthHeader != null)
                {
                    client.DefaultRequestHeaders.Authorization = _basicAuthHeader;
                }
                
                HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, baseUri + endpoint);
                
                var jsonRequest = JsonConvert.SerializeObject(request);
                httpRequest.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json"); // CONTENT-TYPE HEADER

                HttpResponseMessage httpResponse = Task.Run(() => client.SendAsync(httpRequest)).Result;
                
                if (httpResponse.IsSuccessStatusCode)
                {
                    var result = httpResponse.Content.ReadAsStringAsync().Result;
                    
                    // Log raw CAS response before deserialization
                    LP.WSC.Core.Logs.Logs.Information(
                        $"CAS Activation Response - Raw JSON: {result}", 
                        "CAS-Activation", 
                        null);
                    
                    response = JsonConvert.DeserializeObject<CasActivationResponse>(result);
                    
                    // Log success/failure status after deserialization
                    bool isSuccess = response.isSuccess ?? false;
                    string statusMessage = isSuccess ? "SUCCESS" : "FAILED";
                    string logMessage = $"CAS Activation Response - Status: {statusMessage}, " +
                        $"ResponseCode: {response.responseCode?.ToString() ?? "null"}, " +
                        $"ResponseMessage: {response.responseMessage ?? "null"}, " +
                        $"IMSI: {response.imsi ?? "null"}, " +
                        $"SMDPUrl: {response.smdpUrl ?? "null"}";
                    
                    LP.WSC.Core.Logs.Logs.Information(logMessage, "CAS-Activation", null);
                }
                else
                {
                    string errorContent = httpResponse.Content?.ReadAsStringAsync().Result ?? string.Empty;
                    LP.WSC.Core.Logs.Logs.IntegrationError("CAS-Activation", 
                        $"StatusCode: {httpResponse.StatusCode}, ReasonPhrase: {httpResponse.ReasonPhrase}, Content: {errorContent}");
                    
                    // Set error response
                    response.isSuccess = false;
                    response.responseCode = (int)httpResponse.StatusCode;
                    response.responseMessage = $"CAS API returned status: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("CAS-Activation", $"Exception: {ex.Message}", ex);
                
                // Set error response
                response.isSuccess = false;
                response.responseCode = -1;
                response.responseMessage = $"Exception calling CAS API: {ex.Message}";
            }
            finally
            {
                client?.Dispose();
            }

            return response;
        }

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
        public static CASCheckEligibilityResponse CheckEligibilityWithExternalService(string cityID, string IDNumber, string IDType, string NationalityID, string subscriptionType, bool isPortIn = false)
        {
            var response = new CASCheckEligibilityResponse();

            try
            {
                Uri baseUri = new Uri(_baseAddress);
                string endpoint = "/tygo/checkEligibility";
                if (string.IsNullOrEmpty(_baseAddress))
                {
                    LP.WSC.Core.Logs.Logs.Error(new Exception("CASBaseUrl not configured"), null);
                    response.isSuccess = false;
                    response.isEligible = false;
                    response.responseCode = "-1";
                    response.responseMessage = "CASBaseUrl not configured";
                    return response;
                }

                // Create request object
                var requestData = new
                {
                    CityId = int.TryParse(cityID, out int cityIdInt) ? cityIdInt : 0,
                    IDNumber = IDNumber,
                    IDType = IDType,                    
                    NationalityCode = NationalityID,
                    SubscriptionType = "Prepaid", // Always hardcoded to Prepaid as per requirements
                    isPortIn = isPortIn
                };

                using (var client = new HttpClient())
                {
                    // Set timeout
                    client.Timeout = TimeSpan.FromSeconds(30);

                    // Set headers
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("*/*"));

                    if (_basicAuthHeader != null)
                    {
                        client.DefaultRequestHeaders.Authorization = _basicAuthHeader;
                    }

                    // Serialize request data
                    string jsonContent = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    // Make POST request
                    var httpResponse = client.PostAsync(baseUri + endpoint, content).Result;

                    if (httpResponse.IsSuccessStatusCode)
                    {
                        string responseContent = httpResponse.Content.ReadAsStringAsync().Result;

                        // Deserialize the CAS API response
                        response = JsonConvert.DeserializeObject<CASCheckEligibilityResponse>(responseContent);
                    }
                    else
                    {
                        string errorContent = httpResponse.Content?.ReadAsStringAsync().Result ?? string.Empty;
                        LP.WSC.Core.Logs.Logs.IntegrationError("TygoEligibilityCheck", $"HTTP Error: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}, Content: {errorContent}");

                        response.isSuccess = false;
                        response.isEligible = false;
                        response.responseCode = httpResponse.StatusCode + "";
                        response.responseMessage = $"CAS API returned status: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "TygoEligibilityCheck");

                response.isSuccess = false;
                response.isEligible = false;
                response.responseCode = "-1";
                response.responseMessage = $"Exception calling CAS API: {ex.Message}";
            }

            return response;
        }

        /// <summary>
        /// Retrieves eSIM QR code (SMDP URL) from CAS REST API endpoint
        /// </summary>
        /// <param name="msisdn">MSISDN in 966 format (e.g., 966570413674)</param>
        /// <returns>RetrieveEsimQRResponse with success flag and smdb value</returns>
        public static RetrieveEsimQRResponse RetrieveEsimQR(string msisdn)
        {
            RetrieveEsimQRResponse response = new RetrieveEsimQRResponse();
            HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            try
            {
                // Use the configured URL directly (should be full URL)
                Uri baseUri = new Uri(_baseAddress);
                string endpoint = $"/esim/retrieveEsimQR/{msisdn}";
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                
                if (_basicAuthHeader != null)
                {
                    client.DefaultRequestHeaders.Authorization = _basicAuthHeader;
                }

                HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Get, baseUri + endpoint);

                HttpResponseMessage httpResponse = Task.Run(() => client.SendAsync(httpRequest)).Result;

                if (httpResponse.IsSuccessStatusCode)
                {
                    var result = httpResponse.Content.ReadAsStringAsync().Result;

                    // Log raw CAS response before deserialization
                    LP.WSC.Core.Logs.Logs.Information(
                        $"CAS RetrieveEsimQR Response - Raw JSON: {result}",
                        "CAS-RetrieveEsimQR",
                        null);

                    response = JsonConvert.DeserializeObject<RetrieveEsimQRResponse>(result);

                    // Log success/failure status after deserialization
                    string statusMessage = response.success ? "SUCCESS" : "FAILED";
                    string logMessage = $"CAS RetrieveEsimQR Response - Status: {statusMessage}, " +
                        $"MSISDN: {msisdn}, " +
                        $"SMDB: {response.smdb ?? "null"}";

                    LP.WSC.Core.Logs.Logs.Information(logMessage, "CAS-RetrieveEsimQR", null);
                }
                else
                {
                    string errorContent = httpResponse.Content?.ReadAsStringAsync().Result ?? string.Empty;
                    LP.WSC.Core.Logs.Logs.IntegrationError("CAS-RetrieveEsimQR",
                        $"StatusCode: {httpResponse.StatusCode}, ReasonPhrase: {httpResponse.ReasonPhrase}, Content: {errorContent}");

                    // Set error response
                    response.success = false;
                    response.smdb = string.Empty;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("CAS-RetrieveEsimQR", $"Exception: {ex.Message}, MSISDN: {msisdn}", ex);

                // Set error response
                response.success = false;
                response.smdb = string.Empty;
            }
            finally
            {
                client?.Dispose();
            }

            return response;
        }
    }
}

