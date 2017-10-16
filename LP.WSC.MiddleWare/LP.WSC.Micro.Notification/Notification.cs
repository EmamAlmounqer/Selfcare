using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.Notification;
using LP.WSC.DataAccess;
using System.Configuration;
using System.IO;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Caching;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.Notification
{
    
    public class Notification : INotification
    {
        private string From = ConfigurationManager.AppSettings["From"];
        private string NotificationURL = ConfigurationManager.AppSettings["NotificationURL"];

        public bool SendResetPassword(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin,string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string DeepLinkingURL, string cancelEventId, bool neededCancel)
        {
         ModelEvent data= checkCacheData().FirstOrDefault(p=>p.ID==eventID);
         List<NotificationParameter> NotificationParameters = new List<NotificationParameter>();
         NotificationParameters.Add(new NotificationParameter { Name = data.MessageParams.FirstOrDefault(x => x.Name.ToLower() == "url_verificationcode_dp").Name, Value = new List<string> { DeepLinkingURL } });

            bool result = false;
            Task<bool> response = Task.Run(async () =>
            {
                result = await CallNotification(RegId, eventID, lang, ModuleName, IsOneTime, sendAfterTimeInMin,uniqueDeviceId, userIdentifier, NotificationParameters,cancelEventId,neededCancel);
                return result;
            });
            response.Wait();
            return result;   
        }

        public bool SendReminder(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string cancelEventId, bool neededCancel)
        {
            ModelEvent data = checkCacheData().FirstOrDefault(p => p.ID == eventID);
            List<NotificationParameter> NotificationParameters = new List<NotificationParameter>();

            bool result = false;
            Task<bool> response = Task.Run(async () =>
            {
                result = await CallNotification(RegId, eventID, lang, ModuleName, IsOneTime, sendAfterTimeInMin, uniqueDeviceId, userIdentifier, NotificationParameters, cancelEventId, neededCancel);
                return result;
            });
            response.Wait();
            return result;
        }

        public bool SendWelcomeEmail(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string code, string cancelEventId, bool neededCancel)
        {
            ModelEvent data = checkCacheData().FirstOrDefault(p => p.ID == eventID);
            List<NotificationParameter> NotificationParameters = new List<NotificationParameter>();
            bool result = false;
            Task<bool> response = Task.Run(async () =>
            {
                result = await CallNotification(RegId, eventID, lang, ModuleName, IsOneTime, sendAfterTimeInMin, uniqueDeviceId, userIdentifier, NotificationParameters, cancelEventId, neededCancel);
                return result;
            });
            response.Wait();
            return result;
        }

        public bool SendVerifyEmail(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, string EmailParamTo, string DeepLinkingURL, string cancelEventId, bool neededCancel)
        {
            ModelEvent data = checkCacheData().FirstOrDefault(p => p.ID == eventID);
            List<NotificationParameter> NotificationParameters = new List<NotificationParameter>();
            NotificationParameters.Add(new NotificationParameter { Name = data.MessageParams.FirstOrDefault(x => x.Name.ToLower() == "url_verificationcode_dp").Name, Value = new List<string> { DeepLinkingURL } });

            bool result = false;
            Task<bool> response = Task.Run(async () =>
            {
                result = await CallNotification(RegId, eventID, lang, ModuleName, IsOneTime, sendAfterTimeInMin, uniqueDeviceId, userIdentifier, NotificationParameters, cancelEventId, neededCancel);
                return result;
            });
            response.Wait();
            return result;
        }


        private async Task<bool> CallNotification(int RegId, int eventID, string lang, string ModuleName, bool IsOneTime, int sendAfterTimeInMin, string uniqueDeviceId, UserIdentifier userIdentifier, List<NotificationParameter> notificationParameter, string cancelEventId, bool neededCancel)
        {
            lang = "en";
            if(lang=="ar")
            {
                lang="ar";
            }
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(NotificationURL);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    var NotificationParam = new NotificationParamdata()
                    {

                        uniqueSystemRegId = RegId.ToString(),
                        eventID = eventID.ToString(),
                        lang = lang,
                        ModuleName = ModuleName,
                        OneTime = IsOneTime.ToString(),
                        uniqueDeviceId = uniqueDeviceId,
                        sendAfter = TimeSpan.FromMinutes(sendAfterTimeInMin).ToString(),
                        userIdentifier = new UserIdentifier() { identifier = userIdentifier.identifier, identifierType = userIdentifier.identifierType },
                        notificationParams = notificationParameter
                    };

                    HttpResponseMessage response = await client.PostAsJsonAsync<NotificationParamdata>(string.Format("api/NotificationMGMT/ScheduledOrCancelNotification?cancelEventId={0}&cancel={1}", cancelEventId, neededCancel.ToString()), NotificationParam);
                    response.EnsureSuccessStatusCode();
                    if (response.IsSuccessStatusCode)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (HttpRequestException e)
            {
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private async Task<List<ModelEvent>> GetNotificationEvent()
        {
            //try
            //{
             List<ModelEvent> JsonDe =null;
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(NotificationURL);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                    string response = await client.GetStringAsync("api/NotificationMGMT/GetNotificationEngineMesgWithParams");
                    if (!string.IsNullOrEmpty(response))
                    {
                        JsonDe = JsonConvert.DeserializeObject<List<ModelEvent>>(response); 
                    }
                }
                return JsonDe;
            //}
            //catch (HttpRequestException e)
            //{
              
            //}
            //catch (Exception ex)
            //{
             
            //}
        }


        private List<ModelEvent> checkCacheData()
        {
            List<ModelEvent> result = GetCache("NotificationData");
            if (result == null)
            {
                Task<List<ModelEvent>> response = Task.Run(async () =>
                {
                    result = await GetNotificationEvent();
                    return result;
                });
                response.Wait();
                SetCache(response.Result);
                return response.Result;
            }
            return result;
        }
        
        #region Caching
        public bool SetCache(object data)
        {
            ObjectCache cache = MemoryCache.Default;

            //Create a custom Timeout of 30 seconds
            CacheItemPolicy policy = new CacheItemPolicy();
            policy.AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(86400);
            //Get data from the database and write them to the result
            
            //add the object to the cache
            cache.Add("NotificationData", data, policy);

            return true;
    
        }
        public List<ModelEvent> GetCache(string Key)
        {
            //Get the default MemoryCache
            ObjectCache cache = MemoryCache.Default;
            //Get object from cache and return it, if its there
            List<ModelEvent> val = (List<ModelEvent>)cache.Get(Key);
            if (val != null)
                return val;
            //Ask Database for the needed text
            return null;
        }
        #endregion

    }

}
