using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EvaluateCustomerV4._6.Controllers
{
    public class ValuesController : ApiController
    {
        private string _SEMAApiAddress = ConfigurationManager.AppSettings["SEMAApiUrl"];
        private string SEMAApiLoginUrl = ConfigurationManager.AppSettings["SEMAApiLoginUrl"];
        private string SEMAApiScoreUrl = ConfigurationManager.AppSettings["SEMAApiScoreUrl"];
        private string SemaUserName = ConfigurationManager.AppSettings["SemaUserName"];
        private string SemaPass = ConfigurationManager.AppSettings["SemaPass"];
        // GET api/values
        public string Get()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var request = WebRequest.Create(_SEMAApiAddress + SEMAApiLoginUrl);
            request.Method = "POST";
            request.ContentType = "application/json";

            var json = new
            {
                username = SemaUserName,
                password = SemaPass
            };

            // Convert the anonymous object to a JSON string
            var jsonData = JsonConvert.SerializeObject(json);

            // Write the JSON data to the request stream
            using (var streamWriter = new StreamWriter(request.GetRequestStream()))
            {
                streamWriter.Write(jsonData);
                streamWriter.Flush();
                streamWriter.Close();
            }

            try
            {
                // Get the response
                var response = (HttpWebResponse)request.GetResponse();

                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    return result;
                    Console.WriteLine(result);
                }
            }
            catch (Exception ex)
            {

               return ex.Message??"";
            }
            return "";
        }

       
    }
}
