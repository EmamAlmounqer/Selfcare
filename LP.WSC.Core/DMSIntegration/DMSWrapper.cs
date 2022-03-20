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

namespace LP.WSC.Core.DMSIntegration
{

    public static class DMSWrapper
    {
        private static string _baseAddress = string.Empty;

        static DMSWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["DMSBaseAddress"];
        }

        public static DMSContract GetDocumentById(Guid id)
        {
            DMSContract oDMSDocument = new DMSContract();
            HttpClient client = new HttpClient(new DMSHandler());
            client.BaseAddress = new Uri(_baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            HttpResponseMessage response = Task.Run(() => client.GetAsync(string.Format("api/GetDocument/{0}", id))).Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                oDMSDocument = JsonConvert.DeserializeObject<DMSContract>(result);
            }
            else
            {
                //using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient PRTGAndCriticalError = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                //{
                //    PRTGAndCriticalError.RaiseAlarm(SendEmailPRTGAndCriticalError.IntegrationChannel.DMS, SendEmailPRTGAndCriticalError.IntegrationAPIName.DMS_GetDocumentById, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                //}
                LP.WSC.Core.Logs.Logs.IntegrationError("DMS-GetDocumentById", "StatusCode: " + response.StatusCode);
            }
            return oDMSDocument;
        }

        public static bool DeleteDocument(Guid id)
        {
            HttpClient client = new HttpClient(new DMSHandler());

            client.BaseAddress = new Uri(_baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, string.Format("api/DeleteDocument/{0}", id));

            HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            else
            {
                using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient PRTGAndCriticalError = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                {
                    PRTGAndCriticalError.RaiseAlarm(SendEmailPRTGAndCriticalError.IntegrationChannel.DMS, SendEmailPRTGAndCriticalError.IntegrationAPIName.DMS_DeleteDocument, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                }
                LP.WSC.Core.Logs.Logs.IntegrationError("DMS-DeleteDocument", "StatusCode: " + response.StatusCode);

                return false;
            }
        }

        public static DocumentDetails PostDocument(DMSContract oDMSDocument)
        {
            DocumentDetails oDocumentDetails = new DocumentDetails();
            HttpClient client = new HttpClient(new DMSHandler());

            client.BaseAddress = new Uri(_baseAddress);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "api/PostDocument64");

            var JsonObjDMSDocument = JsonConvert.SerializeObject(oDMSDocument.ToModel());
            request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

            HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                oDocumentDetails = JsonConvert.DeserializeObject<DocumentDetails>(result);
                oDocumentDetails.IsSuccess = true;
                oDocumentDetails.Message = "Process Successfully Completed";
            }
            else
            {
                var result = response.Content.ReadAsStringAsync().Result;
                Dictionary<string, string> badRequestDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(result);
                string message = badRequestDictionary["Message"];
                oDocumentDetails.IsSuccess = false;
                oDocumentDetails.Message = message;
                using (SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient PRTGAndCriticalError = new SendEmailPRTGAndCriticalError.SCSendEmailPRTGAndCriticalErrorClient())
                {
                    PRTGAndCriticalError.RaiseAlarm(SendEmailPRTGAndCriticalError.IntegrationChannel.DMS, SendEmailPRTGAndCriticalError.IntegrationAPIName.DMS_PostDocument, SendEmailPRTGAndCriticalError.Type.criticalError, string.Empty, response.StatusCode.ToString(), response.ReasonPhrase, Utilites.CommonUtilites.getRegId());
                }
                LP.WSC.Core.Logs.Logs.IntegrationError("DMS-PostDocument","message: " + oDocumentDetails.Message);

            }

            return oDocumentDetails;
        }

        public static DMSDocumentModel ToModel(this DMSContract item)
        {
            var model = new DMSDocumentModel();
            model.Base64 = item.Base64;
            model.Description = item.Description;
            model.FileName = item.FileName;
            model.Tags = null;
            return model;

        }
    }

    public class DMSHandler : HttpClientHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            string UserNameAndPassword = ConfigurationManager.AppSettings["DMSUserNameAndPassword"];
            request.Headers.Add("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(UserNameAndPassword)));
            return base.SendAsync(request, cancellationToken);
        }
    }
}

 

