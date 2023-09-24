using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DMSIntegration
{

    public static class DMSWrapper
    {
        private static string _baseAddress = string.Empty;
        private static string UserNameAndPassword = string.Empty;

        static DMSWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["DMSBaseAddress"];
        }

        public static DocumentDetails PostDocument(DMSContract oDMSDocument)
        {
            var client = new RestClient($"{_baseAddress}api/v1/customer-documents");
            var request = new RestRequest(Method.POST);
            if (Convert.ToBoolean(ConfigurationManager.AppSettings["IncludDMScredentials"]))
            {
                string UserNameAndPassword = ConfigurationManager.AppSettings["DMSUserNameAndPassword"];
                request.AddHeader("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(UserNameAndPassword)));
            }
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("undefined", JsonConvert.SerializeObject(oDMSDocument.ToModel()), ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            DocumentDetails oDocumentDetails = new DocumentDetails();
            //HttpClient client = new HttpClient(new DMSHandler());

            //client.BaseAddress = new Uri(_baseAddress);
            //client.DefaultRequestHeaders.Accept.Clear();
            //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
            //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "api/PostDocument64");

            //var JsonObjDMSDocument = JsonConvert.SerializeObject(oDMSDocument.ToModel());
            //request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

            //HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
            if (response.IsSuccessful)
            {
                var result = response.Content;
                oDocumentDetails = JsonConvert.DeserializeObject<DocumentDetails>(result);
                oDocumentDetails.IsSuccess = true;
                oDocumentDetails.Message = "Process Successfully Completed";
            }
            else
            {
                var result = response.Content;
                Dictionary<string, string> badRequestDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(result);
                string message = badRequestDictionary["Message"];
                oDocumentDetails.IsSuccess = false;
                oDocumentDetails.Message = message;
            }

            return oDocumentDetails;
        }

        public static DMSDocumentModel ToModel(this DMSContract item)
        {
            var model = new DMSDocumentModel();
            model.Base64 = item.Base64;
            model.Description = item.Description;
            model.FileName = item.FileName;
            model.Tags = item.Tags;
            model.Extention = item.Extention;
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



