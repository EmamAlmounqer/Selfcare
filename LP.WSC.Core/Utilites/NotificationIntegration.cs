
using LP.WSC.Core.SessionsManagement;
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

namespace LP.WSC.Core.Utilites
{
    public class NotificationEngine : IDisposable
    {
        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://10.4.1.41/LP.Virgin.NE.ExSystemAPI.UAT/";
        public string NotificationAuthorization = System.Configuration.ConfigurationManager.AppSettings["NotificationAuthorization"];
        public string NotificationUser = System.Configuration.ConfigurationManager.AppSettings["NotificationUser"];
        public string NotificationPassword = System.Configuration.ConfigurationManager.AppSettings["NotificationPassword"];
        public string SendNotificationByApiNameUrl = System.Configuration.ConfigurationManager.AppSettings["SendNotificationByApiNameUrl"];
        public string UpdateCustomerPreferencesUrl = System.Configuration.ConfigurationManager.AppSettings["UpdateCustomerPreferencesUrl"];

        private string NotificationSystem = System.Configuration.ConfigurationManager.AppSettings["NotificationSystem"] ?? "selfcare";
        private string NotificationBrandKey = ConfigurationManager.AppSettings["NotificationBrandKey"] ?? "Tenant";
        private string NotificationSystemKey = ConfigurationManager.AppSettings["NotificationSystemKey"] ?? "System";
        private string NotificationProductCodeKey = ConfigurationManager.AppSettings["NotificationProductCodeKey"] ?? "ProductCode";
        private string NotificationProductCode = ConfigurationManager.AppSettings["NotificationProductCode"] ?? "1";
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";

        public async Task CallNotification(string operationName, string uniqueDeviceId, PostEventData postEventData = null, string responseStatusCode = "8")
        {
            string brand = "";
            if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                {
                    brand = HttpClientContext.Get("Virgin-Brand");
                }
                else brand = NotificationBrandVirgin;


            string ProductCode = "";
            if (HttpClientContext.Get("ProductCode") != null && HttpClientContext.Get("ProductCode") != "")
                {
                    ProductCode = HttpClientContext.Get("ProductCode");
                }
                else ProductCode = NotificationProductCode;
            

            postEventData = postEventData == null ? new PostEventData() : postEventData;
            // CallNotification(operationName, postEventData, uniqueDeviceId, responseStatusCode).GetAwaiter().GetResult();
            Task.Run(async () => await CallNotification(operationName /*+ operationName*/, postEventData, uniqueDeviceId, responseStatusCode, 1, brand, ProductCode));

        }
        public async Task CallNotification(string operationName, string uniqueDeviceId, PostEventData postEventData = null, string responseStatusCode = "8", string brand = "", string ProductCode = "")
        {

            if (string.IsNullOrEmpty(brand))
            {
                if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                {
                    brand = HttpClientContext.Get("Virgin-Brand");
                }
                else brand = NotificationBrandVirgin;
            }

            if (string.IsNullOrEmpty(ProductCode))
            {
                if (HttpClientContext.Get("ProductCode") != null && HttpClientContext.Get("ProductCode") != "")
                {
                    ProductCode = HttpClientContext.Get("ProductCode");
                }
                else ProductCode = NotificationProductCode;
            }

            postEventData = postEventData == null ? new PostEventData() : postEventData;
            // CallNotification(operationName, postEventData, uniqueDeviceId, responseStatusCode).GetAwaiter().GetResult();
            Task.Run(async () => await CallNotification(operationName /*+ operationName*/, postEventData, uniqueDeviceId, responseStatusCode, 1, brand, ProductCode));
        }
        public async Task CallNotification(string operationName, string uniqueDeviceId, PostEventData postEventData = null, string responseStatusCode = "8", string brand = "")
        {

            if (string.IsNullOrEmpty(brand))
            {
                if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                {
                    brand = HttpClientContext.Get("Virgin-Brand");
                }
                else brand = NotificationBrandVirgin;
            }

            string ProductCode = "";
            if (HttpClientContext.Get("ProductCode") != null && HttpClientContext.Get("ProductCode") != "")
            {
                ProductCode = HttpClientContext.Get("ProductCode");
            }
            else ProductCode = NotificationProductCode;
            postEventData = postEventData == null ? new PostEventData() : postEventData;
            // CallNotification(operationName, postEventData, uniqueDeviceId, responseStatusCode).GetAwaiter().GetResult();
            Task.Run(async () => await CallNotification(operationName /*+ operationName*/, postEventData, uniqueDeviceId, responseStatusCode, 1, brand, ProductCode));
        }
        public void Dispose()
        {
        }
        public async Task<bool> CallNotification(string apiName, PostEventData postEventData, string uniqueDeviceId, string responseStatusCode = "8", int systemCallerId = 1, string brand = "", string ProductCode = "")
        {
            if (string.IsNullOrEmpty(brand))
            {
                if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                {
                    brand = HttpClientContext.Get("Virgin-Brand");
                }
                else brand = NotificationBrandVirgin;
            }

            if (string.IsNullOrEmpty(ProductCode))
            {
                if (HttpClientContext.Get("ProductCode") != null && HttpClientContext.Get("ProductCode") != "")
                {
                    ProductCode = HttpClientContext.Get("ProductCode");
                }
                else ProductCode = NotificationProductCode;
            }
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
                        // client.DefaultRequestHeaders.Add("Authorization", NotificationAuthorization);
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
                        client.DefaultRequestHeaders.Add(NotificationBrandKey, brand);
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