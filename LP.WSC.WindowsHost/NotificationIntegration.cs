
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace VMKSAWSCWindowsHost
{
    public class NotificationIntegration : IDisposable
    {
        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://10.6.1.225/LP.Virgin.NE.ExSystemAPI/";
        public string NotificationAuthorization = System.Configuration.ConfigurationManager.AppSettings["NotificationAuthorization"];
        public string NotificationUser = System.Configuration.ConfigurationManager.AppSettings["NotificationUser"];
        public string NotificationPassword = System.Configuration.ConfigurationManager.AppSettings["NotificationPassword"];
        public string UpdateCustomerPreferencesUrl = System.Configuration.ConfigurationManager.AppSettings["UpdateCustomerPreferencesUrl"];
        public string SendNotificationByApiNameUrl = System.Configuration.ConfigurationManager.AppSettings["SendNotificationByApiNameUrl"];

        private static string NotificationSystem = System.Configuration.ConfigurationManager.AppSettings["NotificationSystem"] ?? "selfcare";
        private static string NotificationBrandVirgin = System.Configuration.ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";

        private static string NotificationBrandKey = System.Configuration.ConfigurationManager.AppSettings["NotificationBrandKey"] ?? "Tenant";
        private static string NotificationSystemKey = System.Configuration.ConfigurationManager.AppSettings["NotificationSystemKey"] ?? "System";

        private string NotificationProductCodeKey = ConfigurationManager.AppSettings["NotificationProductCodeKey"] ?? "ProductCode";
        private string NotificationProductCode = ConfigurationManager.AppSettings["NotificationProductCode"] ?? "1";
        public void CallNotification(string operationName, string uniqueDeviceId, string Brand = "", string ProductCode = "")
        {
            PostEventData postEventData = new PostEventData();
            Task.Run(async () =>
             await CallNotification(operationName, postEventData, uniqueDeviceId, "8",1, Brand, ProductCode));
        }

        public void Dispose()
        {
        }

        public async Task<bool> CallNotification(string apiName, PostEventData postEventData, string uniqueDeviceId, string responseStatusCode = "8", int systemCallerId = 1, string Brand = "", string ProductCode = "")
        {
            if (string.IsNullOrEmpty(Brand)) Brand = NotificationBrandVirgin;
            if (string.IsNullOrEmpty(ProductCode)) ProductCode = NotificationProductCode;
            var dateTime = DateTime.Now;
            string CorrelationId = "WSC-" + Guid.NewGuid().ToString();
            using (WSCEntities db = new WSCEntities())
            {
                // CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                NETrigger neTrigger = new NETrigger();
                neTrigger.APIName = apiName;
                neTrigger.Datetime = dateTime;
                neTrigger.CorrelationId = CorrelationId;
                neTrigger.PostEventData = new JavaScriptSerializer().Serialize(postEventData);
                neTrigger.ResponseStatusCode = responseStatusCode;
                neTrigger.IsSuccess = false;
                neTrigger.UniqueDeviceId = uniqueDeviceId;
                neTrigger.SystemCallerId = systemCallerId;

                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (!string.IsNullOrWhiteSpace(NotificationUser) && !string.IsNullOrWhiteSpace(NotificationPassword))
                        {
                            var authenticationString = Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", NotificationUser, NotificationPassword)));
                            //var authenticationString = $"{NotificationUser}:{NotificationPassword}";
                            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
                        }
                        client.DefaultRequestHeaders.Add("RequestDate", dateTime.ToString("dd/MM/yyyy HH:mm:ss.fff"));
                        client.DefaultRequestHeaders.Add(NotificationBrandKey, Brand);
                        client.DefaultRequestHeaders.Add(NotificationProductCodeKey, ProductCode);
                        client.DefaultRequestHeaders.Add(NotificationSystemKey, NotificationSystem);
                        neTrigger.PostEventData += new JavaScriptSerializer().Serialize(client.DefaultRequestHeaders);
                        HttpResponseMessage response = await client.PostAsJsonAsync<PostEventData>(string.Format(SendNotificationByApiNameUrl + "?apiName={0}&systemCallerId={1}&responseStatusCode={2}&uniqueDeviceId={3}&CorrelationId={4}", apiName, systemCallerId.ToString(), responseStatusCode, uniqueDeviceId, CorrelationId), postEventData);
                        response.EnsureSuccessStatusCode();



                        neTrigger.Result = response.StatusCode.ToString();
                        if (response.IsSuccessStatusCode)
                        {
                            neTrigger.IsSuccess = true;
                            db.NETrigger.Add(neTrigger);
                            //    db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            return true;
                        }



                        db.NETrigger.Add(neTrigger);
                        //  db.CustomerPreferencesLogs.Add(log);
                        db.SaveChanges();
                        return false;
                    }
                }
                catch (HttpRequestException e)
                {
                    neTrigger.ErrorDetails = e.ToString();

                    db.NETrigger.Add(neTrigger);
                    //  db.CustomerPreferencesLogs.Add(log);
                    db.SaveChanges();
                    return false;
                }
                catch (Exception ex)
                {
                    neTrigger.ErrorDetails = ex.ToString();

                    db.NETrigger.Add(neTrigger);
                    //  db.CustomerPreferencesLogs.Add(log);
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