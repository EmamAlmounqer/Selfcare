using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.SurveyLinkIntegration
{
    /// <summary>
    /// Wrapper for the secure-links API (id/secure-links)
    /// Endpoint: {SurveyBaseUrl}/id/secure-links
    /// Used for generating secure payment/survey links with metadata (customerName, civilId, totalAmount, billsCount, purpose)
    /// </summary>
    public class SurveyWrapper
    {
        private static string _baseAddress = string.Empty;
        private static AuthenticationHeaderValue _basicAuthHeader = null;

        private const string SecureLinksEndpoint = "/id/secure-links";
        private const string SecureLinksRetrievePath = "/id/secure-links";

        /// Default TTL: 30 days in seconds. Not sure if it plays any part in the API, but we set it just in case. Can be overridden by caller.
        public const int DefaultTtlSeconds = 2592000;

        static SurveyWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["SurveyBaseUrl"];

            string surveyUserName = Environment.GetEnvironmentVariable("SURVEY_USERNAME")
                ?? ConfigurationManager.AppSettings["SurveyUserName"];
            string surveyPassword = Environment.GetEnvironmentVariable("SURVEY_PASSWORD")
                ?? ConfigurationManager.AppSettings["SurveyPassword"];

            if (!string.IsNullOrEmpty(surveyUserName) && !string.IsNullOrEmpty(surveyPassword))
            {
                string credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{surveyUserName}:{surveyPassword}"));
                _basicAuthHeader = new AuthenticationHeaderValue("Basic", credentials);
            }
        }

        /// <summary>
        /// Calls the secure-links API to generate a secure link
        /// </summary>
        /// <param name="request">Request with linkType, metadata (customerName, civilId, totalAmount, billsCount, purpose), ttlSeconds</param>
        /// <returns>SecureLinksResponse with secureLinkId and expiresAt on success</returns>
        public static async Task<SecureLinksResponse> GetSecureLinks(SecureLinksRequest request)
        {
            // if (request == null)
            // {
            //     LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks", "Request is null");
            //     return new SecureLinksResponse { Success = false, Message = "Request is null" };
            // }

            // if (request.Metadata == null)
            // {
            //     LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks", "Request.Metadata is null");
            //     return new SecureLinksResponse { Success = false, Message = "Request.Metadata is required" };
            // }

            // if (string.IsNullOrEmpty(_baseAddress))
            // {
            //     LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks", "SurveyBaseUrl is not configured");
            //     return new SecureLinksResponse { Success = false, Message = "SurveyBaseUrl is not configured" };
            // }

            SecureLinksResponse response = new SecureLinksResponse();
            HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(100);

            try
            {
                Uri baseUri = new Uri(_baseAddress);
                string fullUrl = baseUri + SecureLinksEndpoint;

                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (_basicAuthHeader != null)
                {
                    client.DefaultRequestHeaders.Authorization = _basicAuthHeader;
                }

                HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, fullUrl);
                string jsonRequest = JsonConvert.SerializeObject(request);
                httpRequest.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                HttpResponseMessage httpResponse = await client.SendAsync(httpRequest).ConfigureAwait(false);

                if (httpResponse.IsSuccessStatusCode)
                {
                    string result = await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false);
                    response = JsonConvert.DeserializeObject<SecureLinksResponse>(result) ?? new SecureLinksResponse();
                    response.Success = !string.IsNullOrEmpty(response.SecureLinkId);

                    LP.WSC.Core.Logs.Logs.Information(
                        $"Survey-SecureLinks - Success={response.Success}, " +
                        $"SecureLinkId={response.SecureLinkId}, LinkType={request.LinkType}, " +
                        $"Purpose={request.Metadata?.Purpose}",
                        "Survey-SecureLinks", null);
                }
                else
                {
                    string errorContent = httpResponse.Content != null ? await httpResponse.Content.ReadAsStringAsync().ConfigureAwait(false) : string.Empty;
                    LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks",
                        $"StatusCode: {httpResponse.StatusCode}, ReasonPhrase: {httpResponse.ReasonPhrase}, Content: {errorContent}");

                    response.Success = false;
                    response.Message = $"API returned status: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks", $"Exception: {ex.Message}", ex);
                response.Success = false;
                response.Message = $"Exception calling secure-links API: {ex.Message}";
            }
            finally
            {
                client?.Dispose();
            }

            return response;
        }

        /// <summary>
        /// Convenience overload for payment links (linkType=PAYMENT, purpose=terminated_customer_payment)
        /// </summary>
        public async Task<SecureLinksResponse> GetSecureLinks(
            string customerName,
            string civilId,
            decimal totalAmount,
            int billsCount,
            string purpose = "terminated_customer_payment",
            int ttlSeconds = DefaultTtlSeconds,
            string linkType = "PAYMENT")
        {
            return await GetSecureLinks(new SecureLinksRequest
            {
                LinkType = linkType,
                Metadata = new SecureLinksMetadata
                {
                    CustomerName = customerName,
                    CivilId = civilId,
                    TotalAmount = totalAmount,
                    BillsCount = billsCount,
                    Purpose = purpose
                },
                TtlSeconds = ttlSeconds
            });
        }

        /// <summary>
        /// Retrieves a secure link by ID (GET id/secure-links/{secureLinkId}).
        /// Requires Keycloak roles: ROLE_SECURE_LINK_RESOLVE or ROLE_SECURE_LINK_ADMIN
        /// </summary>
        /// <param name="secureLinkId">Unique secure link identifier</param>
        /// <returns>RetrieveSecureLinkResult with Success, Data (on 200), or ErrorCode/Message (on 404, 410, 400)</returns>
        public static async Task<RetrieveSecureLinkResult> RetrieveSecureLink(string secureLinkId)
        {
            var result = new RetrieveSecureLinkResult();

            if (string.IsNullOrWhiteSpace(secureLinkId))
            {
                result.Success = false;
                result.Message = "Secure link ID is required";
                return result;
            }

            HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(100);

            try
            {
                Uri baseUri = new Uri(_baseAddress);
                string fullUrl = baseUri + SecureLinksRetrievePath;

                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (_basicAuthHeader != null)
                {
                    client.DefaultRequestHeaders.Authorization = _basicAuthHeader;
                }

                HttpResponseMessage httpResponse = await client.GetAsync(fullUrl);
                result.HttpStatusCode = (int)httpResponse.StatusCode;
                string responseContent = httpResponse.Content?.ReadAsStringAsync().Result ?? string.Empty;

                if (httpResponse.IsSuccessStatusCode)
                {
                    var data = JsonConvert.DeserializeObject<RetrieveSecureLinkResponse>(responseContent);
                    result.Success = true;
                    result.Data = data;

                    LP.WSC.Core.Logs.Logs.Information(
                        $"Survey-SecureLinks-Retrieve - Success, SecureLinkId={data?.SecureLinkId}",
                        "Survey-SecureLinks-Retrieve", null);
                }
                else if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound ||
                         httpResponse.StatusCode == System.Net.HttpStatusCode.Gone ||
                         httpResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    result.Success = false;
                    try
                    {
                        var errorData = JsonConvert.DeserializeObject<RetrieveSecureLinkErrorResponse>(responseContent);
                        result.ErrorCode = errorData?.Error;
                        result.Message = errorData?.Message ?? httpResponse.ReasonPhrase;
                    }
                    catch
                    {
                        result.Message = httpResponse.ReasonPhrase ?? $"API returned status: {httpResponse.StatusCode}";
                    }

                    LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks-Retrieve",
                        $"StatusCode: {httpResponse.StatusCode}, SecureLinkId={secureLinkId}, Message: {result.Message}");
                }
                else
                {
                    result.Success = false;
                    result.Message = $"API returned status: {httpResponse.StatusCode} - {httpResponse.ReasonPhrase}";

                    LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks-Retrieve",
                        $"StatusCode: {httpResponse.StatusCode}, ReasonPhrase: {httpResponse.ReasonPhrase}, Content: {responseContent}");
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Survey-SecureLinks-Retrieve", $"Exception: {ex.Message}", ex);
                result.Success = false;
                result.Message = $"Exception calling Retrieve Secure Link API: {ex.Message}";
            }
            finally
            {
                client?.Dispose();
            }

            return result;
        }
    }
}
