using LP.WSC.Core.Utilites;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.MNPValidation
{
    public class MNPValidation
    {
        private static string MNP_URL = ConfigurationManager.AppSettings["MNP_URL"].ToString();
        private static string MNP_UserName = ConfigurationManager.AppSettings["MNP_UserName"].ToString();
        private static string MNP_Password = ConfigurationManager.AppSettings["MNP_Password"].ToString();

        public int _MNPValidation(string msisdn, int Operator)
        {
            MNPValidationObject mnpvalidation0bject = new MNPValidationObject();
            string urlParameters = "?msisdn=" + msisdn;
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(MNP_URL);
                var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{MNP_UserName}:{MNP_Password}")));
                client.DefaultRequestHeaders.Authorization = authValue;
                System.Net.Http.HttpResponseMessage response = client.GetAsync(urlParameters).Result;
                if (response.IsSuccessStatusCode)
                {
                    var dataObjects = response.Content.ReadAsStringAsync().Result;
                    Dictionary<string, string> dictionary = dataObjects.Split('\n').Select(part => part.Split('=')).Where(part => part.Length == 2).ToDictionary(sp => sp[0], sp => sp[1].Trim());
                    mnpvalidation0bject = JsonConvert.DeserializeObject<MNPValidationObject>(JsonConvert.SerializeObject(dictionary));
                    if (mnpvalidation0bject.response_code != "UNKNOWN_SUBSCRIBER" && mnpvalidation0bject.hlr_gt != null)
                    {
                        if ((int)OperatorType.du == Operator && (mnpvalidation0bject.hlr_gt.StartsWith("97155") || (mnpvalidation0bject.hlr_gt.StartsWith("97152"))))
                            return 0;
                        else if ((int)OperatorType.etisalat == Operator &&(mnpvalidation0bject.hlr_gt.StartsWith("97150")|| mnpvalidation0bject.hlr_gt.StartsWith("97156")))                           
                            return 0;
                        else
                            return -2;
                    }
                    else
                    {
                        
                        return -3;
                    }
                       
                }
                else
                {

                    return -4;
                }
            }
  
        }


    }

    public class MNPValidationObject
    {
        public string response_code { get; set; }
        public string hlr_gt { get; set; }
        public string imsi { get; set; }
        public string network_node_number { get; set; }
    }

}
