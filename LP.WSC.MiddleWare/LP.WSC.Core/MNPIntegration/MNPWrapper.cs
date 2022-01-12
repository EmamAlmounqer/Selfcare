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

namespace LP.WSC.Core.MNPIntegration
{
    public class MNPWrapper
    {
        private static string _baseAddress = string.Empty;

        static MNPWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["MNPBaseAddress"];
        }

        public static MNPBroadcastResponse Broadcast(MNPBroadcastRequest broadcastRequest)
        {
            MNPBroadcastResponse broadcastResponse = new MNPBroadcastResponse();
            HttpClient client = new HttpClient(new MNPHandler());
            try
            {
                string url = _baseAddress + string.Format("v1/np/broadcast?msisdn={0}", broadcastRequest.msisdn);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER

                HttpResponseMessage response = Task.Run(() => client.GetAsync(url)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    broadcastResponse = JsonConvert.DeserializeObject<MNPBroadcastResponse>(result);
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
            return broadcastResponse;
        }


        public class MNPHandler : HttpClientHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                //request.Headers.Add("Content-Type", "application/json");
                request.Headers.Add("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(ConfigurationManager.AppSettings["MNPUserName"] + ":" + ConfigurationManager.AppSettings["MNPPassword"])));
                return base.SendAsync(request, cancellationToken);
            }
        }
    }
}
