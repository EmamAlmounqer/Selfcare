using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using LP.Core.Utilities.Common;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl
{
    /// <summary> 
    /// This class tracks a database table dependency. 
    /// </summary> 
    [Serializable()]
    [ComVisible(false)]
    internal class DatabaseDependency : EnterpriseLibrary.Caching.ICacheItemExpiration
    {

        private string _cacheItemKey = null;
        private static readonly DependencyLookup DependencyLookupInstance = new DependencyLookup();

        /// <summary> 
        /// Default Constructor 
        /// </summary> 
        /// <remarks>Since the table name is not provided, we assume that the key of the item is the table name</remarks> 
        public DatabaseDependency()
        {
            // We'll get the table name from the key of the item 
        }

        /// <summary> 
        /// Constructor with the table name 
        /// </summary> 
        /// <param name="cacheItemKey"> Indicates the name of dependency database table </param> 
        public DatabaseDependency(string cacheItemKey)
        {
            DBCUtils.Ensure(!string.IsNullOrEmpty(cacheItemKey), "Cache Item Key should hold a valid value");

            _cacheItemKey = cacheItemKey;

            //Add ourselves to the static hashtable.. 
            DependencyLookupInstance.Add(_cacheItemKey);
        }

        /// <summary> 
        /// Gets the name of the dependent file. 
        /// </summary> 
        /// <value> 
        /// The name of the dependent file. 
        /// </value> 
        public string CacheItemKey
        {
            get { return _cacheItemKey; }
        }

        /// <summary> 
        /// Specifies if the item has expired or not. 
        /// </summary> 
        /// <returns>Returns true if the item has expired, otherwise false.</returns> 
        public bool HasExpired()
        {
            if (_cacheItemKey == null)
            {
                return false;
            }
            return DependencyLookupInstance.HasExpired(_cacheItemKey);
        }

        /// <summary> 
        /// Notifies that the item was recently used. 
        /// </summary> 
        public void Notify()
        {
        }

        /// <summary> 
        /// Called to give the instance the opportunity to initialize itself from information contained in the CacheItem. 
        /// </summary> 
        /// <param name="owningCacheItem">CacheItem that owns this expiration object</param> 
        public void Initialize(EnterpriseLibrary.Caching.CacheItem owningCacheItem)
        {
            // Since the table name is not provided, we assume that the key of the item is the table name 
            if (_cacheItemKey == null)
            {
                _cacheItemKey = owningCacheItem.Key;

                //Add ourselves to the dependency lookup.. 
                DependencyLookupInstance.Add(_cacheItemKey);
            }
        }

        /// <summary> 
        /// Marks a list of entries as "Expired" and updates the last synchronization time 
        /// </summary> 
        /// <param name="updatedDependencies">list of entries to expire</param> 
        /// <param name="lastSynchTime">last synchronization time</param> 
        /// <remarks>This method delegates the call to the <see cref="DependencyLookup" /> instance.</remarks> 
        public static void MarkAsExpired(ref string[] updatedDependencies, DateTime lastSynchTime)
        {
            DependencyLookupInstance.MarkAsExpired(ref updatedDependencies, lastSynchTime);
        }

        /// <summary> 
        /// Gets the latest synchronization time done with the dependency lookup 
        /// </summary> 
        public static DateTime LastSynchTime
        {
            get { return DependencyLookupInstance.LastSynchTime; }
        }

        /// <summary> 
        /// Gets the count of registered database dependencies 
        /// </summary> 
        public static int RegisteredDependenciesCount
        {
            get { return DependencyLookupInstance.Count; }
        }

    } 
}
