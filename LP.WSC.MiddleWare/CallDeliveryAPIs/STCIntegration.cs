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
            STCDataContracts.BaseResponse STCResponse = new STCDataContracts.BaseResponse();
            HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(STCurl);
            httpWebRequest.ContentType = "application/json";
            httpWebRequest.Method = "POST";


            string json = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(objRequest);

            httpWebRequest.Headers.Add("Api-Key", "6dff0f8bc505e3933da5cfa357a82444");
            httpWebRequest.Headers.Add("lang", "en");
            httpWebRequest.Headers.Add("App-Version", "100");
            httpWebRequest.UserAgent = "PostmanRuntime/7.26.8";

            using (var streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
            {
                streamWriter.Write(json);
                streamWriter.Flush();
                streamWriter.Close();

            }

            string response = string.Empty;
            var httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
            using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
            {
                response = streamReader.ReadToEnd();
            }
            var STCDResponse = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<dynamic>(response);


            STCResponse.is_successful = STCDResponse["is_successful"];
            STCResponse.error_code = STCDResponse["error_code"];
            STCResponse.error_msg = STCDResponse["error_msg"];
            //int shipment_id = STCDResponse["response"]["shipment_id"];
            STCResponse.response = new STCDataContracts.response();
            if (STCResponse.is_successful)
                STCResponse.response.shipment_id = STCDResponse["response"]["shipment_id"];

            return STCResponse;





        }




    }
}
