using LP.WSC.Micro.DataContract.InAppChat;
using ServiceStack.Redis;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.InAppChat.API
{
    /// <summary>
    /// Utilities
    /// </summary>
    public class Utilities
    {
        #region Caching
        /// <summary>
        /// Utilities
        /// </summary>
        /// <param name="data"></param>
        public static bool SetCache(object data)
        {
            ObjectCache cache = MemoryCache.Default;

            CacheItemPolicy policy = new CacheItemPolicy();

            try
            {
                //Get data from Cache 
                var _cache = GetCache("ChatData");
                var _data = (InAppChatData)data;

                //add the object to the cache
                if (_cache == null || _cache.Count == 0)
                    _cache = new ConcurrentDictionary<string, InAppChatData>();

                _cache.TryAdd(_data.ChatSessionId, _data);
                cache.Add("ChatData", _cache, policy);

                return true;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                //LogToEvent($"SetCache Exception : {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// GetCache
        /// </summary>
        /// <param name="Key"></param>
        public static ConcurrentDictionary<string, InAppChatData> GetCache(string Key)
        {
            try
            {
                //Get the default MemoryCache
                ObjectCache cache = MemoryCache.Default;
                //Get object from cache and return it, if its there
                ConcurrentDictionary<string, InAppChatData> val = (ConcurrentDictionary<string, InAppChatData>)cache.Get(Key);
                if (val != null)
                    return val;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                //LogToEvent($"GetCache Exception : {ex.Message}");
            }
            return null;
        }
        #endregion

        /// <summary>
        /// LogToEvent
        /// </summary>
        /// <param name="message"></param>
        public static void LogToEvent(string message, bool flag = false)
        {
            if (flag)
            {
                using (EventLog eventLog = new EventLog("Application"))
                {
                    eventLog.Source = "Application";
                    eventLog.WriteEntry(message, EventLogEntryType.Information, 101, 1);
                }
            }
        }


        #region RedisCache
        /// <summary>
        /// SetUsingRedis
        /// </summary>
        /// <param name="host"></param>
        /// <param name="key"></param>
        /// <param name="data"></param>
        public static bool SetCacheUsingRedis(string host, string key, InAppChatData data)
        {
            bool isSuccess = false;
            if (data == null || data.ChatSessionId == null) return isSuccess;
            try
            {
                using (RedisClient redisClient = new RedisClient(host))
                {
                    var _cached = redisClient.Get<ConcurrentDictionary<string, InAppChatData>>(key);

                    if (_cached == null)
                        _cached = new ConcurrentDictionary<string, InAppChatData>();

                    _cached.TryAdd(data.ChatSessionId, data);
                    isSuccess = redisClient.Set<ConcurrentDictionary<string, InAppChatData>>(key, _cached);
                }
                return isSuccess;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                //LogToEvent($"SetUsingRedis Exception : {ex.Message}");
                return isSuccess;
            }

        }

        /// <summary>
        /// GetUsingRedis
        /// </summary>
        /// <param name="host"></param>
        /// <param name="key"></param>
        public static ConcurrentDictionary<string, InAppChatData> GetCacheUsingRedis(string host, string key)
        {
            try
            {
                using (RedisClient redisClient = new RedisClient(host))
                {
                    return redisClient.Get<ConcurrentDictionary<string, InAppChatData>>(key);
                }
            }
            catch (Exception ex) 
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                //LogToEvent($"GetUsingRedis Exception : {ex.Message}");
                return new ConcurrentDictionary<string, InAppChatData>();
            }
            
        }

        /// <summary>
        /// UpdateUsingRedis
        /// </summary>
        /// <param name="host"></param>
        /// <param name="key"></param>
        /// <param name="newData"></param>
        public static bool UpdateCacheUsingRedis(string host, string key, InAppChatData newData)
        {
            bool isSuccess = false;
            if (newData == null || newData.ChatSessionId == null) return isSuccess;
            try
            {
                using (RedisClient redisClient = new RedisClient(host))
                {
                    var _cached = redisClient.Get<ConcurrentDictionary<string, InAppChatData>>(key);
                    var _existData = new InAppChatData();
                    var _exist = _cached.TryGetValue(newData.ChatSessionId, out _existData);
                    if (_cached == null || !_exist)
                    {
                        _cached = new ConcurrentDictionary<string, InAppChatData>();
                        return false;
                    }
                    if (_exist)
                    {
                        if (_cached.TryUpdate(newData.ChatSessionId, newData, _existData))
                            isSuccess = redisClient.Set<ConcurrentDictionary<string, InAppChatData>>(key, _cached);
                        LogToEvent($"UpdateUsingRedis isSuccess : {isSuccess}");

                    }
                }
                return isSuccess;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                //LogToEvent($"UpdateUsingRedis Exception : {ex.Message}");
                return isSuccess;
            }
            
        }

        /// <summary>
        /// RemoveUsingRedis
        /// </summary>
        /// <param name="host"></param>
        /// <param name="key"></param>
        /// <param name="data"></param>
        public static bool RemoveCacheUsingRedis(string host, string key, InAppChatData data)
        {
            bool isSuccess = false;
            if (data == null || data.ChatSessionId == null) return isSuccess;
            try
            {
                using (RedisClient redisClient = new RedisClient(host))
                {
                    var _cached = redisClient.Get<ConcurrentDictionary<string, InAppChatData>>(key);
                    var _removeItem = new InAppChatData();
                    if (data != null && data.ChatSessionId != null)
                    {
                        if (_cached.TryRemove(data.ChatSessionId, out _removeItem))
                            isSuccess = redisClient.Set<ConcurrentDictionary<string, InAppChatData>>(key, _cached);
                    }
                }
                return isSuccess;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                //LogToEvent($"RemoveUsingRedis Exception : {ex.Message}");
                return isSuccess;
            }
           
        }
        #endregion
        public static void LogToFile(string data, string name="log")
        {
            try
            {
                string pathString = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/");

                string fileName = name + ".txt";

                var fullPathString = System.IO.Path.Combine(pathString, fileName);

                if (!System.IO.File.Exists(fullPathString))
                {
                    if (!System.IO.Directory.Exists(pathString)) System.IO.Directory.CreateDirectory(pathString);
                    string[] _string = { data };
                    System.IO.File.AppendAllLines(fullPathString, _string);
                }
                else
                {
                    //System.IO.File.Delete(fullPathString);
                    string[] _string = { data };
                    System.IO.File.AppendAllLines(fullPathString, _string);
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
