using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;

namespace LP.WSC.Micro.ReportFraudOrSpam.API
{
    public class SpamWrapper : OperationBase
    {
        private static string _baseAddress = string.Empty;

        static HttpClient client = new HttpClient(new CRMHandler());
        static CRMWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["CRMBaseAddress"];

        }

        public static AddCustomerResponse AddCusomer(AddCustomerRequest oDMSDocument)
        {
            AddCustomerResponse oAddCustomerResponse = new AddCustomerResponse();
            try
            {

                HttpClient client = new HttpClient(new CRMHandler());
                client.BaseAddress = new Uri(_baseAddress);


                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT HEADER
                HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "CRMService/AddCustomer");

                var JsonObjDMSDocument = JsonConvert.SerializeObject(oDMSDocument);
                request.Content = new StringContent(JsonObjDMSDocument, Encoding.UTF8, "application/json");//CONTENT-TYPE HEADER

                HttpResponseMessage response = client.SendAsync(request).Result;
                if (response.IsSuccessStatusCode)
                {
                    var result = response.Content.ReadAsStringAsync().Result;
                    oAddCustomerResponse = JsonConvert.DeserializeObject<AddCustomerResponse>(result);
                }
                else
                {
                    PRTGAndCriticalError(IntegrationChannel.CRM, IntegrationAPIName.CRM_ReadCustomer, SendEmailPRTGAndCriticalError.Type.generalError, string.Empty, response.IsSuccessStatusCode.ToString(), string.Empty, Utilites.CommonUtilites.getRegId());
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "StatusCode: " + response.StatusCode, response);
                }
                if (oAddCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "ErrorCode: " + oAddCustomerResponse.StatusCode + " message: " + oAddCustomerResponse.Status, response);
                }
            }
            catch (Exception ex)
            {
                PRTGAndCriticalError(IntegrationChannel.CRM, IntegrationAPIName.CRM_ReadCustomer, SendEmailPRTGAndCriticalError.Type.generalError, ex.ToString(), string.Empty, string.Empty, Utilites.CommonUtilites.getRegId());
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer", "ErrorCode: " + oAddCustomerResponse.StatusCode + " message: " + ex);
            }

            return oAddCustomerResponse;
        }

    }
}