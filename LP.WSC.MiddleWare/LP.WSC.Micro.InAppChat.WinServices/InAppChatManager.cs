using LP.Core.Utilities.ExtensionMethods;
using LP.WSC.Micro.DataContract.InAppChat;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.NBO.CheckDeliveryStatus;
using _CheckDeliveryStatus;
using System.Runtime.Caching;
using static LP.WSC.Micro.InAppChat.API.Utilities;
using LP.Core.Utilities.Logging;

namespace LP.WSC.Micro.InAppChat.WinServices
{
    public class InAppChatManager
    {
        private static string _ChatBasePath = ConfigurationManager.AppSettings["ChatBasePath"];
        private static string _TimeToRefreshInSeconds = ConfigurationManager.AppSettings["TimeToRefreshInSeconds"];
        private static string _MaxThread = ConfigurationManager.AppSettings["MaxThreadForMemoryCache"];
        private static string _CacheHost = ConfigurationManager.AppSettings["CacheHost"];
        private static string _Cachekey = ConfigurationManager.AppSettings["Cachekey"];
        private static string _InformativeLog = ConfigurationManager.AppSettings["InfromativeLog"];
        private static string _FilterOnEntryTimestamp = ConfigurationManager.AppSettings["FilterOnEntryTimestamp"];
        private static string _CacheDetailsMonitor = ConfigurationManager.AppSettings["CacheDetailsMonitor"];
        private bool IsMonitor
        {
            get
            {
                bool isMonitor;
                bool.TryParse(_CacheDetailsMonitor, out isMonitor);
                return isMonitor;
            }
        }

        public InAppChatManager()
        {
            Informative("InAppChatManager instance has been created");
            //LogToEvent("InAppChatManager instance has been created");
        }
        public void ManageMemeory()
        {

            //LogToEvent("InAppChatManager ManageMemeory has been Begin");
            //LogToEvent($"Configuration : _RefreshChatAPIURL: {_ChatBasePath}, _TimeToRefreshInSeconds: {_TimeToRefreshInSeconds}, _MaxThred: {_MaxThread}, _CacheHost: {_CacheHost}, _Cachekey: {_Cachekey}");

            // Consume the items in the Dictionary
            List<Task> ConsumeTasks = new List<Task>();
            //Filter Cache data to process depend on config key 
            var filteration = false;
            bool.TryParse(_FilterOnEntryTimestamp, out filteration);
            var _ChatCache = new ConcurrentDictionary<string, InAppChatData>();
            if (filteration)
            {
                _ChatCache = new ConcurrentDictionary<string, InAppChatData>(GetCacheUsingRedis(_CacheHost, _Cachekey).Where(entry => entry.Value.NextRefreshTimestamp < DateTime.Now));
            }
            else
            {
                _ChatCache = GetCacheUsingRedis(_CacheHost, _Cachekey);
            }



            //*********************************************
            //for test 
            //if (_ChatCache.IsEmpty)
            //{
            //    for (int i = 0; i < 100; i++)
            //    {
            //        var numberToAdd = i;
            //        //SetCache(new InAppChatData { ChatSessionId = numberToAdd.ToString(), RegId = numberToAdd, NextRefreshTimestamp = DateTime.Now.AddMinutes(1) });
            //        SetCacheUsingRedis(_CacheHost, _Cachekey, new InAppChatData { ChatSessionId = numberToAdd.ToString(), RegId = numberToAdd, NextRefreshTimestamp = DateTime.Now.AddMinutes(int.Parse(_TimeToRefreshInSeconds)) });
            //    }
            //    SetCacheUsingRedis(_CacheHost, _Cachekey, new InAppChatData { ChatSessionId = "TestUser", RegId = 123, NextRefreshTimestamp = DateTime.Now.AddMinutes(int.Parse(_TimeToRefreshInSeconds)) });

            //    _ChatCache = GetCacheUsingRedis(_CacheHost, _Cachekey);
            //}
            //LogToEvent($"_ChatCache.IsEmpty : {_ChatCache.IsEmpty} , Count: {_ChatCache.Count()}");
            //*****************************************************************************
            int taskCount = 0;
            try
            {
                while (!_ChatCache.IsEmpty)
                {
                    if (taskCount < int.Parse(_MaxThread))
                    {
                        ConsumeTasks.Add(Task.Run(() =>
                        {
                            var entryFromCache = new InAppChatData();
                            if (_ChatCache.TryRemove(_ChatCache.FirstOrDefault().Key, out entryFromCache))
                            {
                                int newIndex = -1;
                                bool isEnded = false;
                                MonitorCacheDetailes(entryFromCache);

                                //LogToEvent($"In App Chat RegId from Memory Cache {entryFromCache.RegId}");
                                Informative($"In App Chat UserId from Memory Cache {entryFromCache.UserID}");

                                if (TrackChat(entryFromCache, ref newIndex, ref isEnded))
                                {
                                    //LogToEvent($"Send Notification from Memory Cache {entryFromCache.UserID}");
                                    Informative($"Send Notification from Memory Cache {entryFromCache.UserID}");
                                    SendNewNotification(entryFromCache);
                                    if (newIndex != -1)
                                    {
                                        entryFromCache.MsgIndex = newIndex;
                                    }
                                };

                                if (isEnded)
                                {
                                    //LogToEvent($"Remove from Memory Cache {entryFromCache.UserID}");
                                    Informative($"Remove from Memory Cache {entryFromCache.UserID}");
                                    RemoveCacheUsingRedis(_CacheHost, _Cachekey, entryFromCache);
                                }
                                else
                                {
                                    Informative($"Update from Memory Cache {entryFromCache.UserID}");
                                    //LogToEvent($"Update from Memory Cache {entryFromCache.UserID}");
                                    entryFromCache.NextRefreshTimestamp = DateTime.Now.AddSeconds(int.Parse(_TimeToRefreshInSeconds));
                                    UpdateCacheUsingRedis(_CacheHost, _Cachekey, entryFromCache);
                                }
                            }
                        }));
                        taskCount++;
                    }
                    else if (taskCount >= int.Parse(_MaxThread))
                    {
                        Task.WaitAll(ConsumeTasks.ToArray());

                        taskCount = 0;
                        ConsumeTasks = new List<Task>();
                        continue;
                    }
                }

                //Check if the list does not have any item if count less than 50
                if (ConsumeTasks != null && ConsumeTasks.FirstOrDefault() != null)
                {
                    Task.WaitAll(ConsumeTasks.ToArray());
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                //LogToEvent($"ManageMemeory Exception : {ex.Message}");
            }

        }

        private void MonitorCacheDetailes(InAppChatData inAppChatData)
        {
            if (IsMonitor)
            {
                string detailes = $"UserId: {inAppChatData.UserID}, ChatId: {inAppChatData.ChatSessionId}, MessageIndex: {inAppChatData.MsgIndex}";
                LPLogger.Information(detailes);
            }
        }

        private void SendNewNotification(InAppChatData item)
        {
            try
            {
                NotificationIntegration notificationIntegration = new NotificationIntegration();
                notificationIntegration.CallNotification("TrackChat", item.Email ?? "");
            }
            catch (Exception ex)
            {
                //LogToEvent($"SendNewNotification Exception : {ex.Message}");
                LPLogger.Error(ex);
            }

        }

        private bool TrackChat(InAppChatData item, ref int newIndex, ref bool isEnded)
        {
            try
            {
                return isNewindex(item, ref newIndex, ref isEnded);
            }
            catch (Exception ex)
            {
                //LogToEvent($"TrackChat Exception : {ex.Message}");
                LPLogger.Error(ex);
                return false;
            }
        }

        private bool isNewindex(InAppChatData item, ref int newIndex, ref bool isEnded)
        {
            string _RefreshChatAPIURL = "/refresh";
            var RefreshPath = _ChatBasePath + item.ChatSessionId + _RefreshChatAPIURL;
            var refreshChatResult = new RefreshChatResponse();
            var refreshChatClient = new RestClient(RefreshPath);
            var refreshChatRequest = new RestRequest(Method.POST);

            try
            {
                refreshChatRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                refreshChatRequest.AddParameter("userId", item.UserID);
                refreshChatRequest.AddParameter("secureKey", item.SecureKey);
                refreshChatRequest.AddParameter("alias", item.Alias);
                IRestResponse refreshChatResponse = refreshChatClient.Execute(refreshChatRequest);
                if (refreshChatResponse.IsSuccessful)
                {
                    refreshChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RefreshChatResponse>(refreshChatResponse.Content);
                    newIndex = refreshChatResult.NextPosition;
                    isEnded = refreshChatResult.ChatEnded;
                    if (newIndex != item.MsgIndex)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                //LogToEvent($"isNewindex Exception : {ex.Message}");
                LPLogger.Error(ex);
                return false;
            }
        }

        private void Informative(string message, bool writeLog = false)
        {
            bool _write;
            bool.TryParse(_InformativeLog, out _write);
            if (_write)
            {
                LPLogger.Information(_InformativeLog);
            }
        }
    }
}
