using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching.Expirations
{
    /// <summary> 
    /// This class tracks a database table dependency. 
    /// </summary> 
    [Serializable()]
    [ComVisible(false)]
    public class DatabaseDependency : ICacheItemExpiration
    {

        private DatabaseDependencyImpl.DatabaseDependency _internalExpirationObject;

        public EnterpriseLibrary.Caching.ICacheItemExpiration InternalExpirationObject
        {
            get { return _internalExpirationObject; }
        }

        /// <summary> 
        /// Default Constructor 
        /// </summary> 
        /// <remarks>Since the table name is not provided, we assume that the key of the item is the table name</remarks> 
        public DatabaseDependency()
        {
            _internalExpirationObject = new DatabaseDependencyImpl.DatabaseDependency();
        }

        /// <summary> 
        /// Constructor with the cache Item Key 
        /// </summary> 
        /// <param name="cacheItemKey"> Indicates the name of dependency database table </param> 
        public DatabaseDependency(string cacheItemKey)
        {
            _internalExpirationObject = new DatabaseDependencyImpl.DatabaseDependency(cacheItemKey);
        }

        /// <summary> 
        /// Gets the name of the dependent file. 
        /// </summary> 
        /// <value> 
        /// The name of the dependent file. 
        /// </value> 
        public string CacheItemKey
        {
            get { return _internalExpirationObject.CacheItemKey; }
        }

    } 
}
