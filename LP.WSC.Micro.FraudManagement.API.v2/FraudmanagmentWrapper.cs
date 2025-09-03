using LP.WSC.Core.SendEmailPRTGAndCriticalError;
using LP.WSC.Core.SessionsManagement;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using LP.WSC.Micro.DataContract.FraudManagement;

namespace LP.WSC.Micro.FraudManagement.API.v2
{
    public class FraudmanagmentWrapper
    {
        private static string _baseAddress = string.Empty;
        private static string lookupTypes = System.Configuration.ConfigurationManager.AppSettings["lookupTypes.fraudTypes"].ToString();

        static HttpClient client = new HttpClient(new FMHandler());
        static FraudmanagmentWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["FMBaseAddress"];

        }

        public static List<FraudManagementLookup> GetLookups()
        {
            List<FraudManagementLookup> _getLookupsResponse = new List<FraudManagementLookup>();
            HttpClient client = new HttpClient(new FMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "FraudManagementService/GetLookups?lookupTypes=" + lookupTypes);

                

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    _getLookupsResponse = JsonConvert.DeserializeObject<List<FraudManagementLookup>>(result);
                }
                else
                {

                    LP.WSC.Core.Logs.Logs.IntegrationError("FM-GetLookups", "StatusCode: " + response.StatusCode);
                }

            }
            catch (Exception ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("FM-GetLookups", "ex: " + ex);
            }
            return _getLookupsResponse;
        }


        public static InsertFraudResponse InsertFraud(InsertFraudRequest oInsertFraud)
        {
            InsertFraudResponse oInsertFraudResponse = new InsertFraudResponse();
            HttpClient client = new HttpClient(new FMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "FraudManagementService/InsertFraud");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oInsertFraud);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oInsertFraudResponse = JsonConvert.DeserializeObject<InsertFraudResponse>(result);
                }
                else
                {
                  
                    LP.WSC.Core.Logs.Logs.IntegrationError("FM-InsertFraud", "StatusCode: " + response.StatusCode);
                }
                
            }
            catch (Exception ex)
            {
               
                LP.WSC.Core.Logs.Logs.IntegrationError("FM-InsertFraud", "ex: " + ex);
            }
            return oInsertFraudResponse;
        }


        public static BaseResponse SubmitFraudSurveyFeedback(SubmitFraudSurveyFeedbackRequest Surveyrequest)
        {
            BaseResponse FraudResponse = new BaseResponse();
            booleanResult Results = new booleanResult();
            HttpClient client = new HttpClient(new FMHandler());
            try
            {
                client.BaseAddress = new Uri(_baseAddress);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "FraudManagementService/SubmitFraudSurveyFeedback");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(Surveyrequest);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = Task.Run(() => client.SendAsync(request)).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    FraudResponse = JsonConvert.DeserializeObject<BaseResponse>(result);
                    if (!FraudResponse.IsSuccess) 
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("FM-SubmitFraudSurveyFeedback", "StatusCode: " + response.StatusCode + "Message :" + FraudResponse.Message);
                    }
                }
                else
                {

                    LP.WSC.Core.Logs.Logs.IntegrationError("FM-SubmitFraudSurveyFeedback", "StatusCode: " + response.StatusCode);
                }

            }
            catch (Exception ex)
            {

                LP.WSC.Core.Logs.Logs.IntegrationError("FM-InsertFraud", "ex: " + ex);
            }
            return FraudResponse;
        }

        public class FMHandler : HttpClientHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                //request.Headers.Add("Content-Type", "application/json");
                request.Headers.Add("authorization", "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(ConfigurationManager.AppSettings["FMUserName"] + ":" + ConfigurationManager.AppSettings["FMPassword"])));
                return base.SendAsync(request, cancellationToken);
            }
        }
    }
}