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
using System.Net;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;

namespace LP.WSC.Micro.InAppChat.WinServices
{
    public class InAppChatManager
    {
        private static string _VMChatBasePath = ConfigurationManager.AppSettings["VirginChatBasePath"];
        private static string _FMChatBasePath = ConfigurationManager.AppSettings["FriendiChatBasePath"];
        private static string _TimeToRefreshInSeconds = ConfigurationManager.AppSettings["TimeToRefreshInSeconds"];
        private static string _MaxThread = ConfigurationManager.AppSettings["MaxThreadForMemoryCache"];
        private static string _CacheHost = ConfigurationManager.AppSettings["CacheHost"];
        private static string _Cachekey = ConfigurationManager.AppSettings["Cachekey"];
        private static string _InformativeLog = ConfigurationManager.AppSettings["InfromativeLog"];
        private static string _FilterOnEntryTimestamp = ConfigurationManager.AppSettings["FilterOnEntryTimestamp"];
        private static string _CacheDetailsMonitor = ConfigurationManager.AppSettings["CacheDetailsMonitor"];
        private static string _LogToEventViewer = ConfigurationManager.AppSettings["LogToEventViewer"];
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();
        private bool IsMonitor
        {
            get
            {
                bool isMonitor;
                bool.TryParse(_CacheDetailsMonitor, out isMonitor);
                return isMonitor;
            }
        }
        private bool IsEventLogger
        {
            get
            {
                bool isEventLogger;
                bool.TryParse(_LogToEventViewer, out isEventLogger);
                return isEventLogger;
            }
        }

        public InAppChatManager()
        {
            Informative("InAppChatManager instance has been created");
            //LogToEvent("InAppChatManager instance has been created");
        }
        public void ManageMemeory()
        {

            LogToEvent("InAppChatManager ManageMemeory has been Begin", IsEventLogger);
            //LogToEvent($"Configuration : _RefreshChatAPIURL: {_ChatBasePath}, _TimeToRefreshInSeconds: {_TimeToRefreshInSeconds}, _MaxThred: {_MaxThread}, _CacheHost: {_CacheHost}, _Cachekey: {_Cachekey}");

            // Consume the items in the Dictionary
            List<Task> ConsumeTasks = new List<Task>();
            //Filter Cache data to process depend on config key 
            var filteration = false;
            bool.TryParse(_FilterOnEntryTimestamp, out filteration);
            var _ChatCache = new ConcurrentDictionary<string, InAppChatData>();
            if (filteration)
            {
                _ChatCache = new ConcurrentDictionary<string, InAppChatData>(GetCacheUsingRedis(_CacheHost, _Cachekey).Where(entry => entry.Value.nextRefreshTimestamp < DateTime.Now));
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
                            if (!(_ChatCache.Count == 0 || _ChatCache == null || _ChatCache.FirstOrDefault().Key == null))
                            {
                                if (_ChatCache.TryRemove(_ChatCache.FirstOrDefault().Key, out entryFromCache))
                                {
                                    int newIndex = -1;
                                    bool isEnded = false;
                                    MonitorCacheDetailes(entryFromCache);
                                    string detailes = $"UserId: {entryFromCache.userID}, ChatId: {entryFromCache.chatSessionId}, MessageIndex: {entryFromCache.msgIndex}, SecureKey: {entryFromCache.secureKey}";
                                    LogToEvent(detailes, IsEventLogger);
                                    Informative($"In App Chat UserId from Memory Cache UserID: {entryFromCache.userID}");

                                    if (TrackChat(entryFromCache, ref newIndex, ref isEnded))
                                    {
                                        LogToEvent($"Send Notification from Memory Cache UserId: {entryFromCache.userID}", IsEventLogger);
                                        Informative($"Send Notification from Memory Cache userId: {entryFromCache.userID}");
                                        if (newIndex != -1)
                                        {
                                            entryFromCache.msgIndex = newIndex;
                                        }
                                        SendNewNotification(entryFromCache, isEnded);
                                    }

                                    if (isEnded)
                                    {
                                        LogToEvent($"Remove from Memory Cache UserID: {entryFromCache.userID}, ended: {isEnded}", IsEventLogger);
                                        Informative($"Remove from Memory Cache UserID: {entryFromCache.userID}");
                                        RemoveCacheUsingRedis(_CacheHost, _Cachekey, entryFromCache);
                                    }
                                    else
                                    {
                                        Informative($"Update from Memory Cache UserID: {entryFromCache.userID}");
                                        entryFromCache.nextRefreshTimestamp = DateTime.Now.AddSeconds(int.Parse(_TimeToRefreshInSeconds));
                                        LogToEvent($"Update from Memory Cache UserID: {entryFromCache.userID}, Index: {entryFromCache.msgIndex}, time: {entryFromCache.nextRefreshTimestamp}", IsEventLogger);
                                        UpdateCacheUsingRedis(_CacheHost, _Cachekey, entryFromCache);
                                    }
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

            }

        }

        private void MonitorCacheDetailes(InAppChatData inAppChatData)
        {
            if (IsMonitor)
            {
                string detailes = $"UserId: {inAppChatData.userID}, ChatId: {inAppChatData.chatSessionId}, MessageIndex: {inAppChatData.msgIndex}";
                LPLogger.Information(detailes);
            }
        }

        private void SendNewNotification(InAppChatData item, bool isEnded)
        {
            try
            {
                NotificationIntegration notificationIntegration = new NotificationIntegration();
                _CheckDeliveryStatus.PostEventData postEventData = new _CheckDeliveryStatus.PostEventData();
                postEventData.EventParam.Add(new _CheckDeliveryStatus.EventParam { Name = "UserId", Value = item.userID });
                postEventData.EventParam.Add(new _CheckDeliveryStatus.EventParam { Name = "ChatId", Value = item.chatSessionId });
                postEventData.EventParam.Add(new _CheckDeliveryStatus.EventParam { Name = "MessageIndex", Value = item.msgIndex.ToString() });
                var _responseStatusCode = isEnded ? "SessionEnded" : "NewMessage";
                Task.Run(async () =>
                 await notificationIntegration.CallNotification("TrackChat", postEventData, item.email ?? "", _responseStatusCode));
            }
            catch (Exception ex)
            {
                LogToEvent($"SendNewNotification Exception : {ex.Message}", IsEventLogger);
                LP.WSC.Core.Logs.Logs.Error(ex, null);

            }

        }

        private bool TrackChat(InAppChatData item, ref int newIndex, ref bool isEnded)
        {
            try
            {
                Informative($"Trak chat userID : {item.userID}");
                return isNewindex(item, ref newIndex, ref isEnded);
            }
            catch (Exception ex)
            {
                LogToEvent($"TrackChat Exception : {ex.Message}", IsEventLogger);
                LP.WSC.Core.Logs.Logs.Error(ex, null);

                return false;
            }
        }

        private bool isNewindex(InAppChatData item, ref int newIndex, ref bool isEnded)
        {
            string brand = "virgin";
            //------------check brand of teh email-----------
            WSCEntities db = new WSCEntities();

            var BookedNumber = db.Booked_Numbers.Where(z => z.Email == item.email && z.ReservationStatus == (int)ReservationType.commit && z.BookingStatus == 1).FirstOrDefault();
            LP.WSC.Core.Logs.Logs.Information(item.email, "InAppWindowsService");
            string subscriptionType = string.Empty;
            if (BookedNumber != null)
            {
                LP.WSC.Core.Logs.Logs.Information(BookedNumber.BookedNumber, "InAppWindowsService");
                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(BookedNumber.BookedNumber, out subscriptionType);

                if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                {
                    brand = "friendi";

                }

                LP.WSC.Core.Logs.Logs.Information(subscriptionType, "InAppWindowsService");
            }
            //-----------------------------------------------
            string _RefreshChatAPIURL = "/refresh";
            var RefreshPath = _VMChatBasePath + item.chatSessionId + _RefreshChatAPIURL;
            if (brand == "friendi")
                RefreshPath = _FMChatBasePath + item.chatSessionId + _RefreshChatAPIURL;
            Informative($"Trak chat path : {RefreshPath}");

            var refreshChatResult = new RefreshChatResponse();
            var refreshChatClient = new RestClient(RefreshPath);
            var refreshChatRequest = new RestRequest(Method.POST);

            try
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                refreshChatRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                refreshChatRequest.AddParameter("userId", item.userID);
                refreshChatRequest.AddParameter("secureKey", item.secureKey);
                refreshChatRequest.AddParameter("alias", item.alias);
                IRestResponse refreshChatResponse = refreshChatClient.Execute(refreshChatRequest);
                if (refreshChatResponse.IsSuccessful)
                {
                    Informative($"Trak chat userID : {item.userID} success");
                    refreshChatResult = Newtonsoft.Json.JsonConvert.DeserializeObject<RefreshChatResponse>(refreshChatResponse.Content);
                    newIndex = refreshChatResult.nextPosition;
                    isEnded = refreshChatResult.chatEnded;
                    if ((newIndex != item.msgIndex && newIndex > item.msgIndex) || isEnded)
                    {
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                LogToEvent($"isNewindex Exception : {ex.Message}", IsEventLogger);
                LP.WSC.Core.Logs.Logs.Error(ex, null);

                return false;
            }
        }

        private void Informative(string message, bool writeLog = false)
        {
            bool _write;
            bool.TryParse(_InformativeLog, out _write);
            if (_write)
            {
                LP.WSC.Core.Logs.Logs.Information(message, "InAppWindowsService");
            }
        }
    }
}
