using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LP.WSC.DataAccess;
using System.Web.Script.Serialization;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.NotificationContract;
using RestSharp;

namespace LP.WSC.Core.NotificationIntegration
{
    public class NotificationWrapper
    {
        private string NotificationDataURL = System.Configuration.ConfigurationManager.AppSettings["SCAPINotificationDataURL"] ?? "http://10.6.1.64/LP.Virgin.NE.ExSystemAPI.UAT/";
        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["SCAPINotificationURL"] ?? "http://10.6.1.64/LP.Virgin.NE.ExSystemAPI.UAT/";
        private string MessageSummary = System.Configuration.ConfigurationManager.AppSettings["MessageSummaryAPIURL"];

        private string NotificationTimeout = System.Configuration.ConfigurationManager.AppSettings["NotificationTimeout"] ?? "5000";
        //public bool UpdateCustomerPreferences(NotificationContract.UpdateCustomerPreferencesRequest objUpdateCustomerPreferencesRequest)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        CustomerPreferencesLogs log = new CustomerPreferencesLogs();
        //        log.Request = new JavaScriptSerializer().Serialize(objUpdateCustomerPreferencesRequest);
        //        log.datetime = DateTime.Now;
        //        log.AIPName = objUpdateCustomerPreferencesRequest.OperationType;
        //        try
        //        {
        //            using (var client = new HttpClient())
        //            {
        //                client.BaseAddress = new Uri(NotificationURL);
        //                client.DefaultRequestHeaders.Accept.Clear();
        //                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //                //client.Timeout = TimeSpan.FromMilliseconds(Convert.ToDouble(NotificationTimeout));
        //                var response = client.PostAsJsonAsync<NotificationContract.UpdateCustomerPreferencesRequest>("api/NotificationMGMT/UpdateCustomerPreferences", objUpdateCustomerPreferencesRequest);

        //                var response2 = response.GetAwaiter().GetResult();
        //                if (response2.IsSuccessStatusCode)
        //                {
        //                    var result = response2.Content.ReadAsStringAsync();
        //                    result.Wait();
        //                    NotificationContract.UpdateCustomerPreferencesResponse Result = JsonConvert.DeserializeObject<NotificationContract.UpdateCustomerPreferencesResponse>(result.Result);
        //                    log.Response = new JavaScriptSerializer().Serialize(Result);
        //                    if (Result.Code == "0")
        //                    {
        //                        db.CustomerPreferencesLogs.Add(log);
        //                        db.SaveChanges();
        //                        return true;
        //                    }
        //                    else
        //                    {
        //                        db.CustomerPreferencesLogs.Add(log);
        //                        db.SaveChanges();
        //                        LP.WSC.Core.Logs.Logs.IntegrationError("Notification-UpdateCustomerPreferencesRequest", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    db.CustomerPreferencesLogs.Add(log);
        //                    db.SaveChanges();
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("Notification-UpdateCustomerPreferencesRequest", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
        //                    return false;
        //                }

        //            }
        //        }
        //        catch (HttpRequestException e)
        //        {
        //            log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
        //            return false;
        //        }
        //        catch (Exception ex)
        //        {
        //            log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
        //            return false;
        //        }

        //    }


        //}



        public List<InboxMessagesList> GetMessagesList(string msisdn, string email, string Categories, string status, bool? isPopUp, int pageSize, int pageNumber)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"msisdn={msisdn},email={email},Categories={Categories},Status={status},isPopUp={false},pageSize={pageSize},pageNumber={pageNumber}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }

                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        var response = client.GetAsync($"api/v1/NotificationMGM/GetMessagesList?msisdn={msisdn}&email={email}&pageSize={pageSize}&pageNumber={pageNumber}");
                        //var response = client.GetAsync($"GetMessagesList?msisdn={msisdn}&email={email}&Categories={Categories}&Status={status}&IsPopUp=false&pageSize={pageSize}&pageNumber={pageNumber}");

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            List<InboxMessagesList> Result = JsonConvert.DeserializeObject<List<InboxMessagesList>>(result.Result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            return Result;
                            //if (Result.Code == "0")
                            //{
                            //    db.CustomerPreferencesLogs.Add(log);
                            //    db.SaveChanges();
                            //    return Result;
                            //}
                            //else
                            //{
                            //    db.CustomerPreferencesLogs.Add(log);
                            //    db.SaveChanges();
                            //    LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetMessagesList", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                            //    return Result;
                            //}
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetMessagesList", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return new List<InboxMessagesList>();
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return new List<InboxMessagesList>();
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return new List<InboxMessagesList>();
                }
            }
        }

        public List<InboxMessagesList> GetLatestMessages(string msisdn, string email, int count, string status, bool? isPopUp, string Categories)
        {

            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"msisdn={msisdn},email={email},count={count},Status={status},Categories={Categories}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {

                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }
                        var response = client.GetAsync($"api/v1/NotificationMGM/GetLatestMessages?msisdn={msisdn}&email={email}&count={count}&status={status}&IsPopUp={isPopUp}&Categories={Categories}");

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            List<InboxMessagesList> Result = JsonConvert.DeserializeObject<List<InboxMessagesList>>(result.Result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            return Result;

                            //if (Result.Code == "0")
                            //{
                            //    db.CustomerPreferencesLogs.Add(log);
                            //    db.SaveChanges();
                            //    return Result;
                            //}
                            //else
                            //{
                            //    db.CustomerPreferencesLogs.Add(log);
                            //    db.SaveChanges();
                            //    LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetLatestMessages", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                            //    return Result;
                            //}
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetLatestMessages", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return new List<InboxMessagesList>();
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return new List<InboxMessagesList>();
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return new List<InboxMessagesList>();
                }
            }
        }

        public InboxMessagesCount GetTotalMessagesByStatus(string msisdn, string email, string status, string Categories)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"msisdn={msisdn},email={email},status={status},Categories={Categories}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }

                        var response = client.GetAsync($"api/v1/NotificationMGM/GetTotalMessagesByStatus?msisdn={msisdn}&email={email}&status={status}&Categories={Categories}");

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            InboxMessagesCount Result = JsonConvert.DeserializeObject<InboxMessagesCount>(result.Result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            return Result;
                            //if (Result.Code == "0")
                            //{
                            //    db.CustomerPreferencesLogs.Add(log);
                            //    db.SaveChanges();
                            //    return Result;
                            //}
                            //else
                            //{
                            //    db.CustomerPreferencesLogs.Add(log);
                            //    db.SaveChanges();
                            //    LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetTotalMessagesByStatus", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                            //    return Result;
                            //}
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetTotalMessagesByStatus", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return new InboxMessagesCount();
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return new InboxMessagesCount();
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return new InboxMessagesCount();
                }
            }
        }

        public InboxMessage GetMessageDetails(int id, bool GetDeleted)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"id={id},GetDeleted={GetDeleted}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }
                        var response = client.GetAsync($"api/v1/NotificationMGM/GetMessageDetails?id={id}&GetDeleted={GetDeleted}");

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            InboxMessage Result = JsonConvert.DeserializeObject<InboxMessage>(result.Result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            return Result;

                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetMessageDetails", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return new InboxMessage();
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return new InboxMessage();
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return new InboxMessage();
                }
            }
        }


        public bool UpdateMessage(string msisdn, string email, string id, string action, string categories)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"msisdn={msisdn},email={email},id={id},status={action},Categories={categories}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    //using (var client = new HttpClient())
                    //{
                    //client.BaseAddress = new Uri(NotificationURL);
                    //client.DefaultRequestHeaders.Accept.Clear();

                    //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                    //var response = client.GetAsync($"NotificationData/UpdateMessage?msisdn={msisdn}&email={email}&id={id}&action={action}&Categories={categories}");

                    //var response2 = response.GetAwaiter().GetResult();

                    IRestResponse response1 = null;
                    RestClient client1 = new RestClient(NotificationURL);
                    RestRequest request1 = new RestRequest("/UpdateMessage", Method.GET);
                    request1.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    request1.AddParameter("msisdn", msisdn, ParameterType.QueryString);
                    request1.AddParameter("email", email, ParameterType.QueryString);
                    request1.AddParameter("id", id, ParameterType.QueryString);
                    request1.AddParameter("action", action, ParameterType.QueryString);
                    request1.AddParameter("Categories", "", ParameterType.QueryString);

                    response1 = client1.Execute(request1);





                    //var client = new RestClient("http://10.4.1.41/LP.Virgin.NE.ExSystemAPI.UAT/api/v1/NotificationMGM/UpdateMessage?msisdn=966570721293&email=dubai@mailinator.com&id=78&action=Delete&Categories=");
                    //client.Timeout = -1;
                    //var request = new RestRequest(Method.GET);
                    //request.AddHeader("Content-Type", "application/json");
                    //IRestResponse response = client.Execute(request);
                    if (response1.IsSuccessful)
                    {
                        //var result = response.Content.ReadAsStringAsync();
                        //result.Wait();
                        return true;
                        //    InboxSharedResponse Result = JsonConvert.DeserializeObject<InboxSharedResponse>(result.Result);
                        //    log.Response = new JavaScriptSerializer().Serialize(Result);
                        //    if (Result.Code == "0")
                        //    {
                        //        db.CustomerPreferencesLogs.Add(log);
                        //        db.SaveChanges();
                        //        return true;
                        //    }
                        //    else
                        //    {
                        //        db.CustomerPreferencesLogs.Add(log);
                        //        db.SaveChanges();
                        //        LP.WSC.Core.Logs.Logs.IntegrationError("Notification-UpdateMessage", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                        //        return false;
                        //    }
                    }
                    else
                    {
                        db.CustomerPreferencesLogs.Add(log);
                        db.SaveChanges();
                        //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-UpdateMessage", "ErrorCode: " + response1.IsSuccessful + " message: " + response1.StatusCode);
                        return false;
                    }
                    //}
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return false;
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return false;
                }
            }
        }

        public bool ChangeEmailInNotification(string oldEmail, string newEmail)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"oldEmail={oldEmail},newEmail={newEmail}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }
                        var response = client.GetAsync($"api/v1/NotificationMGM/ChangeEmail?oldEmail={oldEmail}&newEmail={newEmail}&WaitResponse=true");

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            return true;
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-UpdateMessage", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return false;
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return false;
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return false;
                }
            }
        }

        public bool ChangeNumberInNotification(string oldmsisdn, string newmsisdn)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"oldEmail={oldmsisdn},newEmail={newmsisdn}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }
                        var response = client.GetAsync($"api/v1/NotificationMGM/ChangeNumber?Oldmsisdn={oldmsisdn}&newmsisdn={newmsisdn}&WaitResponse=true");
                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            return true;
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangeNumber", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return false;
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return false;
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return false;
                }
            }
        }

        public List<UserTagResponse> GetUserTags(string msisdn)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"msisdn={msisdn}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }
                        var response = client.GetAsync($"api/v1/NotificationMGM/GetUserTags?eventSource={msisdn}");

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            List<UserTagResponse> Result = JsonConvert.DeserializeObject<List<UserTagResponse>>(result.Result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            return Result;
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-GetUserTags", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return new List<UserTagResponse>();
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                    return new List<UserTagResponse>();
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                    return new List<UserTagResponse>();
                }
            }
        }

        public BaseNEResponse ManageUserTags(string msisdn, bool enable, eUserTagsAttribute attribute)
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = $"msisdn={msisdn}";
                log.datetime = DateTime.Now;
                log.AIPName = System.Reflection.MethodBase.GetCurrentMethod().Name;
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }
                        var response = client.PostAsJsonAsync($"api/NotificationMGMT/ManageUserTags",
                            new ManageUserTagsResponse()
                            {
                                EventSource = msisdn,
                                Attribute = attribute.ToString(),
                                TagID = (int)attribute,
                                Enable = enable,
                                WaitResponse = false
                            });

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            BaseNEResponse Result = JsonConvert.DeserializeObject<BaseNEResponse>(result.Result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            return Result;
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            //LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ManageUserTags", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return new BaseNEResponse();
                        }
                    }
                }
                catch (HttpRequestException e)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(e.ToString());
                }
                catch (Exception ex)
                {
                    log.Exception = new JavaScriptSerializer().Serialize(ex.ToString());
                }
                return new BaseNEResponse();
            }
        }



        public async Task<bool> CallNotification(string apiName, Core.NotificationContract.PostEventData postEventData, string uniqueDeviceId, int responseStatusCode = 8, int systemCallerId = 1)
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
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings.Get("EnableNotificationCredentials")))
                        {
                            string NAUsername = ConfigurationManager.AppSettings.Get("NAUsername");
                            string NAPassword = ConfigurationManager.AppSettings.Get("NAPassword");
                            var authValue = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{NAUsername}:{NAPassword}")));
                            client.DefaultRequestHeaders.Authorization = authValue;
                        }
                        HttpResponseMessage response = await client.PostAsJsonAsync<Core.NotificationContract.PostEventData>(string.Format("api/NotificationMGMT/SendNotificationByApiName?apiName={0}&systemCallerId={1}&responseStatusCode={2}&uniqueDeviceId={3}", apiName, systemCallerId.ToString(), responseStatusCode, uniqueDeviceId), postEventData);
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
}
