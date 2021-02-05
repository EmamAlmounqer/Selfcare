using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CallDeliveryAPIs.STCDataContracts;
using CallDeliveryAPIs.CarryDataContracts;

namespace CallDeliveryAPIs
{
    class STCIntegration
    {
        public static STCDataContracts.BaseResponse CallAPI(Request objRequest)
        {
            var client = new RestClient("http://108.128.227.141/v1/shipment/create");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("api-key", "asdf23r2fdfg4tyh45g");
            request.AddHeader("Authorization", "Basic bHA6UEBzc3cwcmQxMjM=");
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", "{\r\n\r\n      \"organization_code\":\"virgin\",\r\n      \"lmd_code\":\"966571234567\",\r\n       \"journey_code\":\"delivery\",\r\n     \"sender_full_name\":\"virgin\",\r\n      \"sender_long\":\"46.6150915\",\r\n       \"sender_lat\":\"24.7871944\",\r\n        \"sender_mobile\":\"966571234567\",\r\n      \"receiver_full_name\":\"Test\",\r\n       \"receiver_long\":\"46.6150915\",\r\n        \"receiver_lat\":\"24.7871944\",\r\n       \"receiver_mobile\":\"9665xxxxxxxx\",\r\n        \"bill_reference_no\":\"0\",\r\n       \"bill_amount\":\"10\",\r\n        \"collect_amount\":\"10\",\r\n       \"items\":{\"name\": \"iPhone\",\r\n\"serial\": \"C12345\",\r\n\"price\": \"100\",\r\n\"requires_scan_before_dispatch\": \"0\",\r\n\"requires_scan_upon_delivery\": \"0\",\r\n\"requires_activation\": \"0\"\r\n},\r\n\"sender_address\":\"\",\r\n\"receiver_address\":\"\",\r\n\"external_otp\":\"\",\r\n\"notes\":\"\",\r\n\"sender_email\":\"Test@mailinator.com\",\r\n\"receiver_email\": \"Test@mailinator.com\",\r\n\"created_manually\":1,\r\n\"agent_groups\":[\"virgin\"]\r\n\r\n\r\n\r\n\r\n}\r\n\r\n\r\n  ", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);




        }
    }
}
