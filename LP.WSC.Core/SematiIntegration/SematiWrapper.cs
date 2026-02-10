using LP.WSC.Core.Logs;
using LP.WSC.Core.SessionsManagement;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Net.Sockets;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.UI.WebControls;

namespace LP.WSC.Core.SematiIntegration
{
    public class SematiWrapper
    {
        private static string _baseAddress = string.Empty;
        private static string _sematiUserName = string.Empty;
        private static string _sematiPassword = string.Empty;

        static SematiWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["SematiBaseAddress"];
            // Check environment variables first, then fallback to web.config
            _sematiUserName = Environment.GetEnvironmentVariable("TYGO_SEMATI_USERNAME") 
                ?? ConfigurationManager.AppSettings["SematiUserName"];
            _sematiPassword = Environment.GetEnvironmentVariable("TYGO_SEMATI_PASSWORD") 
                ?? ConfigurationManager.AppSettings["SematiPassword"];
        }

        private static HttpClient GetHttpClient()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(_baseAddress);


            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            client.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes((_sematiUserName + ":" + _sematiPassword))));

            return client;
        }
        public static AuthorizationResponse Authorization(AuthorizationRequest request)
        {
            AuthorizationResponse authorizationResponse = new AuthorizationResponse();
            try
            {
                var client = GetHttpClient();
                client.DefaultRequestHeaders.Add("X-User-IP", GetLocalIPAddress());

                HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, "api/v1/client/authorization");

                var requestBody = JsonConvert.SerializeObject(request);
                var jsonContent = new StringContent(requestBody, Encoding.UTF8, "application/json");

                requestMessage.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = client.PostAsync(_baseAddress + "api/v1/client/authorization", jsonContent).GetAwaiter()
                                               .GetResult();

                Log("Semati-Authorization", requestBody, response);

                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    authorizationResponse = JsonConvert.DeserializeObject<AuthorizationResponse>(result);
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Semati-Authorization", "StatusCode: " + response.StatusCode, response);
                }
            }
            catch (WebException ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Semati-Authorization", "ErrorCode: " + "" + " message: " + ex);
            }

            return authorizationResponse;
        }


        public static CheckStatusResponse CheckStatus(CheckStatusRequest request)
        {
            CheckStatusResponse checkStatusResponse = new CheckStatusResponse();
            try
            {
                var client = GetHttpClient();

                HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, "/api/v1/client/status");

                var requestBody = JsonConvert.SerializeObject(request);
                var jsonContent = new StringContent(requestBody, Encoding.UTF8, "application/json");

                requestMessage.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                HttpResponseMessage response = client.PostAsync(_baseAddress + "api/v1/client/status", jsonContent).GetAwaiter()
                                               .GetResult();

                Log("Semati-CheckStatus", requestBody, response);

                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    checkStatusResponse = JsonConvert.DeserializeObject<CheckStatusResponse>(result);
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Semati-CheckStatus", "StatusCode: " + response.StatusCode, response);
                }
            }
            catch (WebException ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Semati-CheckStatus", "ErrorCode: " + "" + " message: " + ex);
            }
            return checkStatusResponse;
        }
        static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network!");
        }

        private static void Log(string methodName, string request, HttpResponseMessage response)
        {
            try
            {
                string message;
                if (response.Content != null)
                {
                    var responseContent = response.Content.ReadAsStringAsync();
                    var responseMessage = new
                    {
                        IsSuccessStatusCode = response.IsSuccessStatusCode,
                        StatusCode = response.StatusCode,
                        Result = responseContent
                    };
                    message = JsonConvert.SerializeObject(responseMessage);
                }
                else
                {
                    var responseMessage = new
                    {
                        IsSuccessStatusCode = response.IsSuccessStatusCode,
                        StatusCode = response.StatusCode,
                        Result = response.ReasonPhrase
                    };
                    message = JsonConvert.SerializeObject(responseMessage);
                }
                using (LogsEntities db = new LogsEntities())
                {
                    var logObj = new Log
                    {
                        Channel = HttpClientContext.Get("ChannelID") as string ?? "",
                        DateTime = DateTime.Now,
                        Server = Environment.MachineName,
                        SessionID = HttpClientContext.Get("SessionId") as string ?? "",
                        RegID = Utilites.CommonUtilites.getRegId(),
                        Source = methodName,
                        Message = string.Empty,
                        Details = request,
                        Type = LogsType.Information.ToString(),
                        Data = message ?? string.Empty
                    };

                    db.Log.Add(logObj);
                    db.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}