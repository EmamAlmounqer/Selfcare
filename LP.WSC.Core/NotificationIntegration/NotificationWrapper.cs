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
using LP.WSC.Core.NotificationContract;
using RestSharp;
using LP.WSC.Core.SessionsManagement;
using System.Runtime.InteropServices;
namespace LP.WSC.Core.NotificationIntegration
{
    public class NotificationWrapper
    {
        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://10.4.1.84/LP.Virgin.NE.ExSystemAPI/";
        public string NotificationAuthorization = System.Configuration.ConfigurationManager.AppSettings["NotificationAuthorization"];
        public string NotificationUser = System.Configuration.ConfigurationManager.AppSettings["NotificationUser"];
        public string NotificationPassword = System.Configuration.ConfigurationManager.AppSettings["NotificationPassword"];
        public string UpdateCustomerPreferencesUrl = System.Configuration.ConfigurationManager.AppSettings["UpdateCustomerPreferencesUrl"];
        public string ToParentApiNameUrl = System.Configuration.ConfigurationManager.AppSettings["ToParentApiNameUrl"];
        public string SendNotificationByApiNameUrl = System.Configuration.ConfigurationManager.AppSettings["SendNotificationByApiNameUrl"];
        private string NotificationSystem = System.Configuration.ConfigurationManager.AppSettings["NotificationSystem"] ?? "selfcare";
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";

        private string NotificationBrandKey = ConfigurationManager.AppSettings["NotificationBrandKey"] ?? "Tenant";
        private string NotificationSystemKey = ConfigurationManager.AppSettings["NotificationSystemKey"] ?? "System";

        public bool UpdateCustomerPreferences(NotificationContract.UpdateCustomerPreferencesRequest objUpdateCustomerPreferencesRequest, string brand = "")
        {
            using (WSCEntities db = new WSCEntities())
            {
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = new JavaScriptSerializer().Serialize(objUpdateCustomerPreferencesRequest);
                log.datetime = DateTime.Now;
                log.AIPName = objUpdateCustomerPreferencesRequest.OperationType;
                try
                {
                    using (var client = new HttpClient())
                    {
                        if (string.IsNullOrEmpty(brand))
                        {
                            if (!string.IsNullOrEmpty("Virgin-Brand"))
                                brand = HttpClientContext.Get("Virgin-Brand");
                            else brand = NotificationBrandVirgin;
                        }
                        //client.DefaultRequestHeaders.Add("Authorization", NotificationAuthorization);
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Add(NotificationBrandKey, brand);
                        client.DefaultRequestHeaders.Add(NotificationSystemKey, NotificationSystem);
                        if (!string.IsNullOrWhiteSpace(NotificationUser) && !string.IsNullOrWhiteSpace(NotificationPassword))
                        {
                            var authenticationString = Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", NotificationUser, NotificationPassword)));
                            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
                        }

                        log.Request += new JavaScriptSerializer().Serialize(client.DefaultRequestHeaders);
                        var response = client.PostAsJsonAsync<NotificationContract.UpdateCustomerPreferencesRequest>(UpdateCustomerPreferencesUrl, objUpdateCustomerPreferencesRequest);
                        var response2 = response.GetAwaiter().GetResult();
                        //var response2 = await response;
                        //response.await
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            log.Response = new JavaScriptSerializer().Serialize(result?.Result);
                            NotificationContract.UpdateCustomerPreferencesResponse Result = JsonConvert.DeserializeObject<NotificationContract.UpdateCustomerPreferencesResponse>(result.Result);
                            if (Result.Code == "0")
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                return true;
                            }
                            else
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-UpdateCustomerPreferencesRequest", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                                return false;
                            }
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            LP.WSC.Core.Logs.Logs.IntegrationError("Notification-UpdateCustomerPreferencesRequest", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
                            return false;
                        }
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
        //public bool ChangeEmail(string oldEmail, string NewEmail, bool WaitResponse)
        //{
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        NotificationContract.ChangEmailRequest objChangEmailRequest = new NotificationContract.ChangEmailRequest()
        //        {
        //            NewEmail = NewEmail,
        //            oldEmail = oldEmail,
        //            WaitResponse = WaitResponse
        //        };
        //        CustomerPreferencesLogs log = new CustomerPreferencesLogs();
        //        log.Request = new JavaScriptSerializer().Serialize(objChangEmailRequest);
        //        log.datetime = DateTime.Now;
        //        try
        //        {
        //            using (var client = new HttpClient())
        //            {
        //                client.BaseAddress = new Uri(NotificationURL);
        //                client.DefaultRequestHeaders.Accept.Clear();
        //                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        //                PostEventData __PostEventData = new PostEventData();
        //                var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/ChangeEmail?oldEmail={0}&newEmail={1}&WaitResponse={2}", oldEmail, NewEmail, WaitResponse), __PostEventData);
        //                var response2 = response.GetAwaiter().GetResult();
        //                if (response2.IsSuccessStatusCode)
        //                {
        //                    var result = response2.Content.ReadAsStringAsync();
        //                    result.Wait();
        //                    NotificationContract.ChangEmailResponse Result = JsonConvert.DeserializeObject<NotificationContract.ChangEmailResponse>(result.Result);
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
        //                        LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangEmailRequest", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
        //                        return false;
        //                    }
        //                }
        //                else
        //                {
        //                    db.CustomerPreferencesLogs.Add(log);
        //                    db.SaveChanges();
        //                    LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangEmailRequest", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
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
        public bool ChangeNumber(string Oldmsisdn, string newmsisdn, bool WaitResponse, string brand = "")
        {
            using (WSCEntities db = new WSCEntities())
            {
                NotificationContract.ChangeNumberRequest objChangeNumberRequest = new NotificationContract.ChangeNumberRequest()
                {
                    oldmsisdn = Oldmsisdn,
                    newmsisdn = newmsisdn,
                    WaitResponse = WaitResponse
                };
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = new JavaScriptSerializer().Serialize(objChangeNumberRequest);
                log.datetime = DateTime.Now;
                log.AIPName = "ChangeNumber";
                try
                {
                    using (var client = new HttpClient())
                    {
                        if (string.IsNullOrEmpty(brand))
                        {
                            if (!string.IsNullOrEmpty("Virgin-Brand"))
                                brand = HttpClientContext.Get("Virgin-Brand");
                            else brand = NotificationBrandVirgin;
                        }
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        client.DefaultRequestHeaders.Add(NotificationBrandKey, brand);
                        client.DefaultRequestHeaders.Add(NotificationSystemKey, NotificationSystem);
                        PostEventData __PostEventData = new PostEventData();
                        var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/ChangeEmail?Oldmsisdn={0}&newmsisdn={1}&WaitResponse={2}", Oldmsisdn, newmsisdn, WaitResponse), __PostEventData);
                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            NotificationContract.ChangeNumberResponse Result = JsonConvert.DeserializeObject<NotificationContract.ChangeNumberResponse>(result.Result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            if (Result.Code == "0")
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                return true;
                            }
                            else
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangeNumberRequest", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                                return false;
                            }
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangeNumberRequest", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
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
        public bool ChangeEmail(NotificationContract.ChangEmailRequest changEmailRequest, string brand = "")
        {
            using (WSCEntities db = new WSCEntities())
            {
                NotificationContract.ChangEmailRequest objChangEmailRequest = new NotificationContract.ChangEmailRequest()
                {
                    NewEmail = changEmailRequest.NewEmail,
                    oldEmail = changEmailRequest.oldEmail,
                    WaitResponse = changEmailRequest.WaitResponse
                };
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = new JavaScriptSerializer().Serialize(objChangEmailRequest);
                log.datetime = DateTime.Now;
                log.AIPName = "ChangeEmail";
                try
                {
                    using (var client = new HttpClient())
                    {
                        if (string.IsNullOrEmpty(brand))
                        {
                            if (!string.IsNullOrEmpty("Virgin-Brand"))
                                brand = HttpClientContext.Get("Virgin-Brand");
                            else brand = NotificationBrandVirgin;
                        }
                        //client.BaseAddress = new Uri(NotificationURL);
                        //client.DefaultRequestHeaders.Accept.Clear();
                        //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        //PostEventData __PostEventData = new PostEventData();
                        //var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/ChangeEmail?oldemail={0}&newEmail={1}&WaitResponse={2}", objChangEmailRequest.oldEmail, objChangEmailRequest.NewEmail, objChangEmailRequest.WaitResponse), __PostEventData);
                        IRestResponse response1 = null;
                        RestClient client1 = new RestClient(NotificationURL);
                        RestRequest request1 = new RestRequest("/api/NotificationMGMT/ChangeEmail", RestSharp.Method.POST);
                        request1.AddParameter(NotificationBrandKey, brand, ParameterType.RequestBody);
                        request1.AddParameter(NotificationSystemKey, NotificationSystem, ParameterType.RequestBody);
                        request1.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        request1.AddParameter("oldemail", objChangEmailRequest.oldEmail, ParameterType.QueryString);
                        request1.AddParameter("newEmail", objChangEmailRequest.NewEmail, ParameterType.QueryString);
                        request1.AddParameter("WaitResponse", true, ParameterType.QueryString);
                        response1 = client1.Execute(request1);
                        //var response2 = response1.GetAwaiter().GetResult();
                        if (response1.IsSuccessful)
                        {
                            var result = response1.Content;
                            // result.Wait();
                            NotificationContract.ChangEmailResponse Result = JsonConvert.DeserializeObject<NotificationContract.ChangEmailResponse>(result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            if (Result.Code == "0")
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                return true;
                            }
                            else
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangEmailRequest", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                                return false;
                            }
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangEmailRequest", "ErrorCode: " + response1.IsSuccessful + " message: " + response1.StatusCode);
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
        public bool MergeAccount(string currentEmail, string ParentEmail, string msisdn, bool IsParent, bool WaitResponse = false, string brand = "")
        {
            if (string.IsNullOrEmpty(brand))
            {
                if (!string.IsNullOrEmpty("Virgin-Brand"))
                    brand = HttpClientContext.Get("Virgin-Brand");
                else brand = NotificationBrandVirgin;
            }
            using (WSCEntities db = new WSCEntities())
            {
                NotificationContract.MergeAccountRequest objMergeAccountRequest = new NotificationContract.MergeAccountRequest()
                {
                    currentEmail = currentEmail,
                    ParentEmail = ParentEmail,
                    msisdn = msisdn,
                    IsParent = IsParent,
                    WaitResponse = WaitResponse
                };
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = new JavaScriptSerializer().Serialize(objMergeAccountRequest);
                log.datetime = DateTime.Now;
                log.AIPName = "MergeAccount";
                try
                {
                    using (var client = new HttpClient())
                    {
                        if (string.IsNullOrEmpty(brand))
                        {
                            if (!string.IsNullOrEmpty("Virgin-Brand"))
                                brand = HttpClientContext.Get("Virgin-Brand");
                            else brand = NotificationBrandVirgin;
                        }
                        //client.BaseAddress = new Uri(NotificationURL);
                        //client.DefaultRequestHeaders.Accept.Clear();
                        //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        //PostEventData __PostEventData = new PostEventData();
                        //var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/ChangeEmail?oldemail={0}&newEmail={1}&WaitResponse={2}", objChangEmailRequest.oldEmail, objChangEmailRequest.NewEmail, objChangEmailRequest.WaitResponse), __PostEventData);
                        IRestResponse response1 = null;
                        RestClient client1 = new RestClient(NotificationURL);
                        RestRequest request1 = new RestRequest("/api/NotificationMGMT/MergeAccount", RestSharp.Method.POST);
                        request1.AddHeader(NotificationBrandKey, brand);
                        request1.AddHeader(NotificationSystemKey, NotificationSystem);
                        request1.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        request1.AddParameter("currentEmail", currentEmail, ParameterType.QueryString);
                        request1.AddParameter("ParentEmail", ParentEmail, ParameterType.QueryString);
                        request1.AddParameter("msisdn", msisdn, ParameterType.QueryString);
                        request1.AddParameter("IsParent", IsParent, ParameterType.QueryString);
                        request1.AddParameter("WaitResponse", WaitResponse, ParameterType.QueryString);
                        response1 = client1.Execute(request1);
                        //var response2 = response1.GetAwaiter().GetResult();
                        if (response1.IsSuccessful)
                        {
                            var result = response1.Content;
                            // result.Wait();
                            NotificationContract.ChangEmailResponse Result = JsonConvert.DeserializeObject<NotificationContract.ChangEmailResponse>(result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            if (Result.Code == "0")
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                return true;
                            }
                            else
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MergeAccount", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                                return false;
                            }
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MergeAccount", "ErrorCode: " + response1.IsSuccessful + " message: " + response1.StatusCode);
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
        public bool SplitAccount(string currentEmail, string newEmail, string msisdn, bool IsParent, bool WaitResponse = false, string brand = "")
        {
            if (string.IsNullOrEmpty(brand))
            {
                if (!string.IsNullOrEmpty("Virgin-Brand"))
                    brand = HttpClientContext.Get("Virgin-Brand");
                else brand = NotificationBrandVirgin;
            }
            using (WSCEntities db = new WSCEntities())
            {
                NotificationContract.SplitAccountRequest objSplitAccountRequest = new NotificationContract.SplitAccountRequest()
                {
                    currentEmail = currentEmail,
                    newEmail = newEmail,
                    msisdn = msisdn,
                    IsParent = IsParent,
                    WaitResponse = WaitResponse
                };
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = new JavaScriptSerializer().Serialize(objSplitAccountRequest);
                log.datetime = DateTime.Now;
                log.AIPName = "SplitAccount";
                try
                {
                    using (var client = new HttpClient())
                    {
                        if (string.IsNullOrEmpty(brand))
                        {
                            if (!string.IsNullOrEmpty("Virgin-Brand"))
                                brand = HttpClientContext.Get("Virgin-Brand");
                            else brand = NotificationBrandVirgin;
                        }
                        //client.BaseAddress = new Uri(NotificationURL);
                        //client.DefaultRequestHeaders.Accept.Clear();
                        //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        //PostEventData __PostEventData = new PostEventData();
                        //var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/ChangeEmail?oldemail={0}&newEmail={1}&WaitResponse={2}", objChangEmailRequest.oldEmail, objChangEmailRequest.NewEmail, objChangEmailRequest.WaitResponse), __PostEventData);
                        IRestResponse response1 = null;
                        RestClient client1 = new RestClient(NotificationURL);
                        RestRequest request1 = new RestRequest("/api/NotificationMGMT/SplitAccount", RestSharp.Method.POST);
                        request1.AddHeader(NotificationBrandKey, brand);
                        request1.AddHeader(NotificationSystemKey, NotificationSystem);
                        request1.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        request1.AddParameter("currentEmail", currentEmail, ParameterType.QueryString);
                        request1.AddParameter("newEmail", newEmail, ParameterType.QueryString);
                        request1.AddParameter("msisdn", msisdn, ParameterType.QueryString);
                        request1.AddParameter("IsParent", IsParent, ParameterType.QueryString);
                        request1.AddParameter("WaitResponse", WaitResponse, ParameterType.QueryString);
                        response1 = client1.Execute(request1);
                        //var response2 = response1.GetAwaiter().GetResult();
                        if (response1.IsSuccessful)
                        {
                            var result = response1.Content;
                            // result.Wait();
                            NotificationContract.ChangEmailResponse Result = JsonConvert.DeserializeObject<NotificationContract.ChangEmailResponse>(result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            if (Result.Code == "0")
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                return true;
                            }
                            else
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MergeAccount", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                                return false;
                            }
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MergeAccount", "ErrorCode: " + response1.IsSuccessful + " message: " + response1.StatusCode);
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
        public bool ToParent(string email, string msisdn, bool WaitResponse = false, string brand = "")
        {
            if (string.IsNullOrEmpty(brand))
            {
                if (!string.IsNullOrEmpty("Virgin-Brand"))
                    brand = HttpClientContext.Get("Virgin-Brand");
                else brand = NotificationBrandVirgin;
            }
            using (WSCEntities db = new WSCEntities())
            {
                NotificationContract.ToParentRequest objToParentRequestRequest = new NotificationContract.ToParentRequest()
                {
                    email = email,
                    msisdn = msisdn,
                    WaitResponse = WaitResponse
                };
                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = new JavaScriptSerializer().Serialize(objToParentRequestRequest);
                log.datetime = DateTime.Now;
                log.AIPName = "ToParent";
                try
                {
                    using (var client = new HttpClient())
                    {
                        if (string.IsNullOrEmpty(brand))
                        {
                            if (!string.IsNullOrEmpty("Virgin-Brand"))
                                brand = HttpClientContext.Get("Virgin-Brand");
                            else brand = NotificationBrandVirgin;
                        }

                        //client.BaseAddress = new Uri(NotificationURL);
                        //client.DefaultRequestHeaders.Accept.Clear();
                        //client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                        //PostEventData __PostEventData = new PostEventData();
                        //var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/ChangeEmail?oldemail={0}&newEmail={1}&WaitResponse={2}", objChangEmailRequest.oldEmail, objChangEmailRequest.NewEmail, objChangEmailRequest.WaitResponse), __PostEventData);
                        IRestResponse response1 = null;
                        RestClient client1 = new RestClient(NotificationURL);
                        RestRequest request1 = new RestRequest(ToParentApiNameUrl, RestSharp.Method.POST);
                        request1.AddHeader(NotificationBrandKey, brand);
                        request1.AddHeader(NotificationSystemKey, NotificationSystem);
                        request1.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        request1.AddParameter("email", email, ParameterType.QueryString);
                        request1.AddParameter("msisdn", msisdn, ParameterType.QueryString);
                        request1.AddParameter("WaitResponse", WaitResponse, ParameterType.QueryString);
                        response1 = client1.Execute(request1);
                        //var response2 = response1.GetAwaiter().GetResult();
                        if (response1.IsSuccessful)
                        {
                            var result = response1.Content;
                            // result.Wait();
                            NotificationContract.ChangEmailResponse Result = JsonConvert.DeserializeObject<NotificationContract.ChangEmailResponse>(result);
                            log.Response = new JavaScriptSerializer().Serialize(Result);
                            if (Result.Code == "0")
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                return true;
                            }
                            else
                            {
                                db.CustomerPreferencesLogs.Add(log);
                                db.SaveChanges();
                                LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MergeAccount", "ErrorCode: " + Result.Code + " message: " + Result.Message, result);
                                return false;
                            }
                        }
                        else
                        {
                            db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            LP.WSC.Core.Logs.Logs.IntegrationError("Notification-MergeAccount", "ErrorCode: " + response1.IsSuccessful + " message: " + response1.StatusCode);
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
    }
}