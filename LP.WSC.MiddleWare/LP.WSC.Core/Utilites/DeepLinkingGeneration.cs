using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using VMSA.Common.AuditLog;

namespace LP.WSC.Core.Utilites
{
    public class DeepLinkingGeneration
    {
        private DeepLinkingRequset PreparePostData(string branch_key, string screenName, string operationType, List<@params> Params, string sdk, string campaign, string feature, string channel)
        {

            DeepLinkingRequset deepLinkingRequset = new DeepLinkingRequset();
            deepLinkingRequset.branch_key = branch_key;
            deepLinkingRequset.campaign = campaign;
            deepLinkingRequset.feature = feature;
            deepLinkingRequset.channel = channel;
            deepLinkingRequset.tags = new List<string>() { "4" };
            if (!string.IsNullOrEmpty(screenName) && !string.IsNullOrEmpty(operationType))
                deepLinkingRequset.data = new Data() { screen_name = screenName, type = operationType };
            else
                deepLinkingRequset.data = new Data();
            deepLinkingRequset.data.@params = new List<@params>();
            deepLinkingRequset.data.@params = Params;
            return deepLinkingRequset;
        }

        public async Task<string> POSTreq(string data, string URL)
        {
            Uri requestUri = new Uri(URL);
            var objClint = new System.Net.Http.HttpClient();
            System.Net.Http.HttpResponseMessage respon = await objClint.PostAsync(requestUri, new System.Net.Http.StringContent(data, System.Text.Encoding.UTF8, "application/json"));
            string responJsonText = await respon.Content.ReadAsStringAsync();
            return responJsonText;
        }

        public static T Deserialize<T>(string json)
        {
            T obj = Activator.CreateInstance<T>();
            System.IO.MemoryStream ms = new System.IO.MemoryStream(Encoding.Unicode.GetBytes(json));
            System.Runtime.Serialization.Json.DataContractJsonSerializer serializer = new System.Runtime.Serialization.Json.DataContractJsonSerializer(obj.GetType());
            obj = (T)serializer.ReadObject(ms);
            ms.Close();
            return obj;
        }

        public string GetDeepLinking(string screenName, string operationType, List<@params> param,string branchKey=null)
        { 
            var email=param.FirstOrDefault(z=>string.Equals(  z.key,"Email", StringComparison.InvariantCultureIgnoreCase));
             var DeepLinkingparam = new Dictionary<string, object>();
        
            if(email!=null)
                   DeepLinkingparam.Add("Email",email.value);

            Task<string> response = null; ;
            using (Audit audit = new Audit(DeepLinkingparam, () => null))
            {
                try
                {
                    var BranchKey = string.IsNullOrEmpty(branchKey)? ConfigurationManager.AppSettings.Get("BranchKey"): branchKey;
                    using (var client = new System.Net.Http.HttpClient())
                    {

                        string postdata = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(PreparePostData(BranchKey, screenName, operationType, param, "api", "announcement", "invite", "email"));
                        string url = ConfigurationManager.AppSettings["DeepLinkingURL"].ToString();
                        // int logId = DeliveryServiceAddRequestLog(regId, "Bookings", url + "- PostData" + postdata);
                          response = Task.Run(async () =>
                        {
                            string msg = await POSTreq(postdata, url);
                            return msg;
                        });
                        Response Response = Deserialize<Response>(response.Result.ToString());
                        return Response.url;
                    }
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message, DeepLinkingparam, "GetDeepLinking");
                    Response Response = Deserialize<Response>(response.Result.ToString());
                    return Response.url;


                }
            }
        }


    }
}



