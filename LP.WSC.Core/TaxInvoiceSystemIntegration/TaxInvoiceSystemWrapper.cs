using LP.WSC.Core.TaxInvoiceSystemIntegration;
using Newtonsoft.Json;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LP.WSC.Core.TaxInvoiceSystem
{
    public static class TaxInvoiceSystemWrapper
    {

        private static string _baseAddress = string.Empty;
        private static string _userName = string.Empty;
        private static string _password = string.Empty;
        private static int _systemCode ;
        static TaxInvoiceSystemWrapper()
        {
            _baseAddress = ConfigurationManager.AppSettings["TaxInvoiceSystemBaseAddress"] ?? "http://10.6.1.45/TaxInvoiceSystem/";
            _userName = ConfigurationManager.AppSettings["TaxInvoiceSystemUserName"] ?? "sc";
            _password = ConfigurationManager.AppSettings["TaxInvoiceSystemPassword"] ?? "p@ssw0rd";
            _systemCode= Convert.ToInt32(ConfigurationManager.AppSettings["TaxInvoiceSystemSystemCode"]);
        }

        public static bool Customer(CustomerRequest customerRequest)
        {
            IRestResponse response = null;
            try
            {
                RestClient client = new RestClient(_baseAddress);
                client.Authenticator = new HttpBasicAuthenticator(_userName, _password);
                RestRequest request = new RestRequest("Recipient/v1/Customer", Method.POST);
                request.AddObject(customerRequest);
                response = client.Execute(request);
                var content = response.Content;
                if (!response.IsSuccessful)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("TaxInvoiceSystem-Customer", "StatusDescription: " + response.Content  , customerRequest);
                    return false;    
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("TaxInvoiceSystem-Customer", "StatusDescription: " + response.Content + "customerRequest:"+ customerRequest.CRMCustomerID , ex);
                return false;
            }
            return true;
        }


        public static CustomerInvoiceResponse CustomerInvoice(CustomerInvoiceRequest customerInvoiceRequest)
        {
            IRestResponse response = null;
            CustomerInvoiceResponse customerInvoiceResponse = null;
            try
            {
                RestClient client = new RestClient(_baseAddress);
                customerInvoiceRequest.SystemCode = _systemCode;
                client.Authenticator = new HttpBasicAuthenticator(_userName, _password);
                RestRequest request = new RestRequest("Invoice/v1/CustomerInvoice", Method.POST);
                request.AddParameter("application/json; charset=utf-8" ,JsonConvert.SerializeObject(customerInvoiceRequest), ParameterType.RequestBody);
                response = client.Execute(request);
                customerInvoiceResponse = JsonConvert.DeserializeObject<CustomerInvoiceResponse>(response.Content);
                if (!response.IsSuccessful)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("CustomerInvoice-Customer", "StatusDescription: " + response.Content, customerInvoiceRequest);
                    return customerInvoiceResponse;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("CustomerInvoice-Customer", "StatusDescription: " + response.Content + "customerRequest:" + customerInvoiceRequest.Recipient.CRMCustomerID, ex);
                return customerInvoiceResponse;
            }
            return customerInvoiceResponse;
        }
    }
}
