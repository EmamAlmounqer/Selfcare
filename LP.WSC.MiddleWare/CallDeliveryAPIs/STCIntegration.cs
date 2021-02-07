using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CallDeliveryAPIs.STCDataContracts;
using CallDeliveryAPIs.CarryDataContracts;
using System.Net;
using System.IO;
using Newtonsoft.Json;

namespace CallDeliveryAPIs
{
    class STCIntegration
    {
        public static string STCurl = System.Configuration.ConfigurationManager.AppSettings["STCurl"];
        public static string STCAPIKey = System.Configuration.ConfigurationManager.AppSettings["STCAPIKey"];

       
        public static STCDataContracts.BaseResponse CallAPI(CallDeliveryAPIs.STCDataContracts.Request objRequest)
        {

            var client = new RestClient(STCurl);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("api-key", STCAPIKey);
            //request.AddHeader("Authorization", "Basic bHA6UEBzc3cwcmQxMjM=");
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", objRequest, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            //Console.WriteLine(response.Content);

            response = client.Execute(request);
            var STCResponse = JsonConvert.DeserializeObject<STCDataContracts.BaseResponse>(response.Content);
            return STCResponse;
        }

        
       

    }
}
