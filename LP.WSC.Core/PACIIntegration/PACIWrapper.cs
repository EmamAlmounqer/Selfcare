using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LP.WSC.Core.PACIIntegration
{
    public class PACIWrapper
    {
        private static string _baseAddress = string.Empty;

        static PACIWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["PACIBaseAddress"];
        }

        public static HasMobileIDResponse PACI_HasMobileID(HasMobileIDRequest obj)
        {
            HasMobileIDResponse oHasMobileIDResponse = new HasMobileIDResponse();
            HttpClient client = new HttpClient(new PACIHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "hasmobileid");

                var JsonObjPACI = JsonConvert.SerializeObject(obj);
                request.Content = new StringContent(JsonObjPACI, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oHasMobileIDResponse = JsonConvert.DeserializeObject<HasMobileIDResponse>(result);
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PACI-HasMobileID", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("PACI-HasMobileID", "ex: " + ex);
            }
            return oHasMobileIDResponse;
        }

        public static InitiateAuthRequestPNResponse PACI_InitiateAuthRequestPN(InitiateAuthRequestPNRequest obj)
        {
            InitiateAuthRequestPNResponse oInitiateAuthRequestPNResponse = new InitiateAuthRequestPNResponse();
            HttpClient client = new HttpClient(new PACIHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "InitiateAuthRequestPN");

                var JsonObjPACI = JsonConvert.SerializeObject(obj);
                request.Content = new StringContent(JsonObjPACI, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oInitiateAuthRequestPNResponse = JsonConvert.DeserializeObject<InitiateAuthRequestPNResponse>(result);
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PACI-InitiateAuthRequestPN", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("PACI-InitiateAuthRequestPN", "ex: " + ex);
            }

            return oInitiateAuthRequestPNResponse;
        }


        public class PACIHandler : HttpClientHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                //request.Headers.Add("Content-Type", "application/json");
                request.Headers.Add("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(ConfigurationManager.AppSettings["PACIUserName"] + ":" + ConfigurationManager.AppSettings["PACIPassword"])));
                return base.SendAsync(request, cancellationToken);
            }
        }
    }
}
