
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace LP.WSC.Core.Utilites
{
    public class NotificationEngine : IDisposable
    {
        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://10.4.1.41/LP.Virgin.NE.ExSystemAPI.UAT/";

        public async Task CallNotification(string operationName,string uniqueDeviceId, PostEventData postEventData = null,string responseStatusCode="8")
        {
            postEventData = postEventData == null ? new PostEventData() : postEventData;
           
             CallNotification(operationName, postEventData, uniqueDeviceId, responseStatusCode).GetAwaiter().GetResult();
        }

        public void Dispose()
        {
        }

        private async Task<bool> CallNotification(string apiName, PostEventData postEventData, string uniqueDeviceId, string responseStatusCode = "8", int systemCallerId = 1)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.AIPName = apiName;
                log.datetime = DateTime.Now;
                log.Request = "apiName=" + apiName;
                log.Request += new JavaScriptSerializer().Serialize(postEventData);
                log.Request += ",";
                log.Request += "uniqueDeviceId=" + uniqueDeviceId + ",";
                log.Request += "responseStatusCode=" + responseStatusCode;
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        var response =  client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/SendNotificationByApiName?apiName={0}&systemCallerId={1}&responseStatusCode={2}&uniqueDeviceId={3}", apiName, systemCallerId.ToString(), responseStatusCode, uniqueDeviceId), postEventData).GetAwaiter().GetResult();
                        response.EnsureSuccessStatusCode();

                        log.Response = response.StatusCode.ToString();

                        if (response.IsSuccessStatusCode)
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            return true;
                        }
                        db.CustomerPreferencesLogs.Add(log);
                        db.SaveChanges();
                        return false;
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = e.ToString();

                    db.CustomerPreferencesLogs.Add(log);
                    db.SaveChanges();
                    return false;
                }
                catch (Exception ex)
                {
                    log.Exception = ex.ToString();
                    db.CustomerPreferencesLogs.Add(log);
                    db.SaveChanges();
                    return false;
                }

            }

        }

    }
    [DataContract]
    public class PostEventData
    {
        public PostEventData()
        {
            EventParam = new List<EventParam>();
        }
        [DataMember]
        public List<EventParam> EventParam { get; set; }
    }

    public class EventParam
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Value { get; set; }
    }
}