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


namespace LP.WSC.Core.ITgmaDMSIntegration
{
    public static class ITgmaDMSWrapper
    {
        private static string _baseAddress = string.Empty;

        static ITgmaDMSWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["ITgmaDMSBaseAddress"];
        }

        public static ITgmaDMSCustomerDocumentsResponse CustomerDocuments(ITgmaDMSCustomerDocumentsRequest DMSDocument)
        {
            ITgmaDMSCustomerDocumentsResponse oDocumentDetails = new ITgmaDMSCustomerDocumentsResponse();
            HttpClient client = new HttpClient(new ITgmaDMSHandler());

            client.BaseAddress = new Uri(_baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "api/v1/customer-documents");

            var JsonObjDMSDocument = JsonConvert.SerializeObject(DMSDocument);
            request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

            HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                oDocumentDetails = JsonConvert.DeserializeObject<ITgmaDMSCustomerDocumentsResponse>(result);
            }
            else
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("ITgmaDMS-CustomerDocuments", "message: " + response.Content);
            }

            return oDocumentDetails;
        }

        public class ITgmaDMSHandler : HttpClientHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                string UserNameAndPassword = ConfigurationManager.AppSettings["ITgmaDMSUserNameAndPassword"];
                request.Headers.Add("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(UserNameAndPassword)));
                return base.SendAsync(request, cancellationToken);
            }
        }
    }
}
