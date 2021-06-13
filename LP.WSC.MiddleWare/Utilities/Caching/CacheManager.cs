using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using LP.Core.Utilities.Logging;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching
{
    /// <summary> 
    /// This class represents the interface to caching as shown to the user. All caching operations are performed through this class. 
    /// </summary> 
    public class CacheManager : ICacheManager, IDisposable
    {
        public static readonly ICacheManager Instance = new CacheManager();

        private EnterpriseLibrary.Caching.ICacheManager _internalManager;
        private DatabaseDependencyImpl.DependencyPollTimer _pollTimer;

        /// <summary> 
        /// Initialize a new instance of <see cref="CacheManager" />. 
        /// </summary> 
        private CacheManager()
        {
            // Get an instance for the internal Enterprise Library manager 
            _internalManager = EnterpriseLibrary.Caching.CacheFactory.GetCacheManager();


            try
            {
                if (LP.Core.Utilities.Caching.Configuration.CachingConfigurationManager.Settings != null)
                {
                    // Start the database dependency polling timer.. 
                    _pollTimer = new DatabaseDependencyImpl.DependencyPollTimer();
                    _pollTimer.StartPolling();
                }
            }
            catch
            {
                LPLogger.Warning("CachingConfigurationSection is not provided.");
            }
        }

        /// <summary> 
        /// Adds new CacheItem to cache. If another item already exists with the same key, that item is removed before 
        /// the new item is added. If any failure occurs during this process, the cache will not contain the item being added. 
        /// Items added with this method will be not expire, and will have a Normal <see cref="CacheItemPriority" /> priority. 
        /// </summary> 
        /// <param name="key">Identifier for this CacheItem</param> 
        /// <param name="value">Value to be stored in cache. May be null.</param> 
        /// <exception cref="ArgumentNullException">Provided key is null</exception> 
        /// <exception cref="ArgumentException">Provided key is an empty string</exception> 
        public void Add(string key, object value)
        {
            _internalManager.Add(key, value);
        }

        /// <summary> 
        /// Adds new CacheItem to cache. If another item already exists with the same key, that item is removed before 
        /// the new item is added. If any failure occurs during this process, the cache will not contain the item being added. 
        /// Items added with this method will have a Normal <see cref="CacheItemPriority" /> priority. 
        /// </summary> 
        /// <param name="key">Identifier for this CacheItem</param> 
        /// <param name="value">Value to be stored in cache. May be null.</param> 
        /// <param name="expirations">Param array specifying the expiration policies to be applied to this item. May be null or omitted.</param> 
        /// <exception cref="ArgumentNullException">Provided key is null</exception> 
        /// <exception cref="ArgumentException">Provided key is an empty string</exception> 
        public void Add(string key, object value, params ICacheItemExpiration[] expirations)
        {
            this.Add(key, value, CacheItemPriority.Normal, null, expirations);
        }

        /// <summary> 
        /// Adds new CacheItem to cache. If another item already exists with the same key, that item is removed before 
        /// the new item is added. If any failure occurs during this process, the cache will not contain the item being added. 
        /// </summary> 
        /// <param name="key">Identifier for this CacheItem</param> 
        /// <param name="value">Value to be stored in cache. May be null.</param> 
        /// <param name="scavengingPriority">Specifies the new item's scavenging priority. 
        /// See <see cref="CacheItemPriority" /> for more information.</param> 
        /// <param name="refreshAction">Object provided to allow the cache to refresh a cache item that has been expired. May be null.</param> 
        /// <param name="expirations">Param array specifying the expiration policies to be applied to this item. May be null or omitted.</param> 
        /// <exception cref="ArgumentNullException">Provided key is null</exception> 
        /// <exception cref="ArgumentException">Provided key is an empty string</exception> 
        public void Add(string key, object value, CacheItemPriority scavengingPriority, ICacheItemRefreshAction refreshAction, params ICacheItemExpiration[] expirations)
        {
            EnterpriseLibrary.Caching.CacheItemPriority priority = (EnterpriseLibrary.Caching.CacheItemPriority)scavengingPriority;

            CacheItemRefreshAction action = null;
            if ((refreshAction != null))
            {
                action = new CacheItemRefreshAction(refreshAction);
            }

            EnterpriseLibrary.Caching.ICacheItemExpiration[] cacheExpireations = null;
            if ((expirations != null))
            {
                cacheExpireations = new EnterpriseLibrary.Caching.ICacheItemExpiration[expirations.Length];
                for (int index = 0; index < expirations.Length; index++)
                {
                    cacheExpireations[index] = expirations[index].InternalExpirationObject;
                }
            }

            _internalManager.Add(key, value, priority, action, cacheExpireations);
        }

        /// <summary> 
        /// Returns true if key refers to item current stored in cache 
        /// </summary> 
        /// <param name="key">Key of item to check for</param> 
        /// <returns>True if item referenced by key is in the cache</returns> 
        public bool Contains(string key)
        {
            return _internalManager.Contains(key);
        }

        /// <summary> 
        /// Returns the number of items currently in the cache. 
        /// </summary> 
        public int Count
        {
            get { return _internalManager.Count; }
        }

        /// <summary> 
        /// Removes all items from the cache. If an error occurs during the removal, the cache is left unchanged. 
        /// </summary> 
        public void Flush()
        {
            _internalManager.Flush();
        }

        /// <summary> 
        /// Returns the value associated with the given key. 
        /// </summary> 
        /// <param name="key">Key of item to return from cache.</param> 
        /// <returns>Value stored in cache</returns> 
        /// <exception cref="ArgumentNullException">Provided key is null</exception> 
        /// <exception cref="ArgumentException">Provided key is an empty string</exception> 
        public object GetData(string key)
        {
            return _internalManager.GetData(key);
        }

        /// <summary> 
        /// Removes the given item from the cache. If no item exists with that key, this method does nothing. 
        /// </summary> 
        /// <param name="key">Key of item to remove from cache.</param> 
        /// <exception cref="ArgumentNullException">Provided key is null</exception> 
        /// <exception cref="ArgumentException">Provided key is an empty string</exception> 
        public void Remove(string key)
        {
            _internalManager.Remove(key);
        }

        /// <summary> 
        /// Returns the item identified by the provided key 
        /// </summary> 
        /// <param name="key">Key to retrieve from cache</param> 
        /// <exception cref="ArgumentNullException">Provided key is null</exception> 
        /// <exception cref="ArgumentException">Provided key is an empty string</exception> 
        public object this[string key]
        {
            get { return _internalManager[key]; }
        }

        /// <summary> 
        /// Not intended for public use. Only public due to requirements of IDisposable. 
        /// If you call this method, your cache will be unusable. 
        /// </summary> 
        public void Dispose()
        {
            GC.SuppressFinalize(this);

            if (_pollTimer != null)
            {
                _pollTimer.StopPolling();
                _pollTimer = null;
            }
        }

    }
}
