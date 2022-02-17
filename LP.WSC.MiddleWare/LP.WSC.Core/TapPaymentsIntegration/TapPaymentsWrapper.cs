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

namespace LP.WSC.Core.TapPaymentsIntegration
{
    class TapPaymentsWrapper
    {
        private static string _baseAddress = string.Empty;

        static TapPaymentsWrapper()
        {
            _baseAddress = "https://api.tap.company/"; //ConfigurationManager.AppSettings["TapPaymentsBaseAddress"];
        }

        public static string GenerateToken(TapGenerateTokenRequest generateTokenRequest)
        {
            long aaa = 5123450000000008;

            string token = string.Empty;
            HttpClient client = new HttpClient(new TapPaymentsHandler());
            try
            {
                string url = _baseAddress + string.Format("v1/np/broadcast?msisdn={0}", "");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    token = JsonConvert.DeserializeObject<dynamic>(result).id;
                }
                else
                {
                    //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.eNET, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("MNP-Broadcast", "StatusCode: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                //PRTGAndCriticalError(SendEmailPRTGAndCriticalError.IntegrationChannel.CRM, SendEmailPRTGAndCriticalError.IntegrationAPIName.CRM_OutgoingintlPAYG, SendEmailPRTGAndCriticalError.Type.criticalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("MNP-Broadcast", "ex: " + ex);
            }
            return null;
        }

        public class TapPaymentsHandler : HttpClientHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                //request.Headers.Add("Content-Type", "application/json");
                request.Headers.Add("authorization", "Bearer " + Convert.ToBase64String(Encoding.Default.GetBytes("sk_test_XKokBfNWv6FIYuTMg5sLPjhJ"/*ConfigurationManager.AppSettings["TapPaymentsAuthorization"]*/)));
                return base.SendAsync(request, cancellationToken);
            }
        }
    }
}
