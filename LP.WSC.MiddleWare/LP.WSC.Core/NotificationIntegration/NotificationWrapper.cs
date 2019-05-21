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

namespace LP.WSC.Core.NotificationIntegration
{
    public class NotificationWrapper
    {
        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://10.4.1.41/LP.Virgin.NE.ExSystemAPI.UAT/";

        public bool  UpdateCustomerPreferences( NotificationContract.UpdateCustomerPreferencesRequest objUpdateCustomerPreferencesRequest)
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
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        var response = client.PostAsJsonAsync<NotificationContract.UpdateCustomerPreferencesRequest>("api/NotificationMGMT/UpdateCustomerPreferences", objUpdateCustomerPreferencesRequest);

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            NotificationContract.UpdateCustomerPreferencesResponse Result = JsonConvert.DeserializeObject<NotificationContract.UpdateCustomerPreferencesResponse>(result.Result);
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

        public bool ChangeEmail(string oldEmail, string NewEmail, bool WaitResponse)
        {
            using (WSCEntities db = new WSCEntities())
            {
                NotificationContract.ChangEmailRequest objChangEmailRequest = new NotificationContract.ChangEmailRequest()
                {
                    NewEmail = NewEmail,
                    oldEmail = oldEmail,
                    WaitResponse = WaitResponse
                };

                CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                log.Request = new JavaScriptSerializer().Serialize(objChangEmailRequest);
                log.datetime = DateTime.Now;
               
                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        PostEventData __PostEventData = new PostEventData();

                        var response = client.PostAsJsonAsync<PostEventData>(string.Format("api/NotificationMGMT/ChangeEmail?oldEmail={0}&newEmail={1}&WaitResponse={2}", oldEmail, NewEmail, WaitResponse), __PostEventData);

                        var response2 = response.GetAwaiter().GetResult();
                        if (response2.IsSuccessStatusCode)
                        {
                            var result = response2.Content.ReadAsStringAsync();
                            result.Wait();
                            NotificationContract.ChangEmailResponse Result = JsonConvert.DeserializeObject<NotificationContract.ChangEmailResponse>(result.Result);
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
                            LP.WSC.Core.Logs.Logs.IntegrationError("Notification-ChangEmailRequest", "ErrorCode: " + response2.IsSuccessStatusCode + " message: " + response2.StatusCode);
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

        public bool ChangeNumber(string Oldmsisdn, string newmsisdn, bool WaitResponse)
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

                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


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
    }



}
