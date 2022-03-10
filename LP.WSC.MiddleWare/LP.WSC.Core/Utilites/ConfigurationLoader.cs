using LP.WSC.DataAccess;
using ServiceStack.Redis;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Configuration.Internal;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.Utilites
{
    public class ConfigurationLoader : IInternalConfigSystem
    {
        private const string AppSettingsKey = "appSettings";
        private readonly IInternalConfigSystem _internalConfigSystem;
        private object _appSettings;
        private const string CacheHost = "localhost";
        private const string CacheKey = "Settings";
        static Dictionary<string, string> _DicSettings = null;

        private static Dictionary<string, string> Settings
        {
            get
            {
                if (!(GetCachedSettings(false).Count > 0))
                {
                    _DicSettings = new Dictionary<string, string>();
                    try
                    {
                        using (WSCEntities db = new WSCEntities())
                        {
                            var _settings = db.ConfigurationKey.ToList();
                            if (_settings != null && _settings.Count > 0)
                            {
                                foreach (var item in _settings)
                                {
                                    _DicSettings[item.Key] = item.Value;
                                }
                                AddSettingsToCache(_DicSettings);
                            }
                        }
                    }
                    catch (Exception ex) { }
                }
                return _DicSettings;
            }
        }

        private ConfigurationLoader(IInternalConfigSystem internalConfigSystem)
        {
            _internalConfigSystem = internalConfigSystem;

            //To check if there is new keys added
            //var _Settings = Settings;
            //var _cacheCount = GetCachedSettings().Count;
            //if (_Settings.Count > _cacheCount)
            //{
            //    AddSettingsToCache(_Settings);
            //}
        }

        public static void Init()
        {
            // Make sure ConfigurationManager is initialized
            var tempInitialized = ConfigurationManager.AppSettings;

            // Make sure Settings is initialized
            var _set = Settings;

            // Set ConfigurationLoader as ConfigurationManager's IInternalConfigSystem
            var configSystemField = typeof(ConfigurationManager)
                .GetField("s_configSystem", BindingFlags.Static | BindingFlags.NonPublic);

            if (configSystemField != null)
            {
                configSystemField.SetValue(null,
                    new ConfigurationLoader((IInternalConfigSystem)configSystemField.GetValue(null)));

                return;
            }

            throw new NotSupportedException("Can not set ConfigurationManager's internal configuration system.");
        }

        public object GetSection(string configKey)
        {
            if (configKey == AppSettingsKey && _appSettings != null)
            {
                return _appSettings;
            }

            object internalSection = _internalConfigSystem.GetSection(configKey);
            if (configKey == AppSettingsKey && internalSection is NameValueCollection)
            {
                // Store for future use
                _appSettings = GetCachedSettings(false);
                return _appSettings;
            }

            return internalSection;
        }

        public void RefreshConfig(string sectionName)
        {
            if (sectionName == AppSettingsKey)
            {
                _appSettings = null;
            }

            _internalConfigSystem.RefreshConfig(sectionName);
        }

        public bool SupportsUserConfig
        {
            get { return _internalConfigSystem.SupportsUserConfig; }
        }

        private static bool AddSettingsToCache(Dictionary<string, string> data)
        {
            bool isSuccess = false;
            if (data == null || data.Count == 0) return isSuccess;
            try
            {
                using (RedisClient redisClient = new RedisClient(CacheHost))
                {
                    isSuccess = redisClient.Set<Dictionary<string, string>>(CacheKey, data);
                }
                return isSuccess;
            }
            catch (Exception)
            {
                return isSuccess;
            }

        }

        private static NameValueCollection GetCachedSettings(bool getFromStatic = true)
        {
            var _CachedSettings = new NameValueCollection();
            using (RedisClient redisClient = new RedisClient(CacheHost))
            {
                var tempCached = redisClient.Get<Dictionary<string, string>>(CacheKey);
                if ((tempCached == null || tempCached.Count == 0) && getFromStatic)
                {
                    var _settings = Settings;
                    AddSettingsToCache(_settings);
                    _CachedSettings = ConvertToNameValueCollection(_settings);
                }
                else if ((tempCached == null || tempCached.Count == 0) && !getFromStatic) return _CachedSettings;
                else
                {
                    _CachedSettings = ConvertToNameValueCollection(tempCached);
                }
            }
            return _CachedSettings;
        }

        private static NameValueCollection ConvertToNameValueCollection(Dictionary<string, string> settings)
        {
            if (settings == null) settings = new Dictionary<string, string>();

            var _settings = new NameValueCollection();

            foreach (var setting in settings)
            {
                _settings.Add(setting.Key, setting.Value);
            }
            return _settings;
        }

        public static void DeleteCachedSettings()
        {
            using (RedisClient redisClient = new RedisClient())
            {
                redisClient.Remove(CacheKey);
            }
        }
    }
}
