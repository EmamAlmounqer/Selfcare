using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching
{
    /// <summary> 
    /// Implementation for the Refresh Action to delegate calls through the Enterprise Library 
    /// </summary> 
    [Serializable()]
    internal class CacheItemRefreshAction : EnterpriseLibrary.Caching.ICacheItemRefreshAction
    {

        private ICacheItemRefreshAction _externalInterface;

        /// <summary> 
        /// Creates a new <see cref="CacheItemRefreshAction" /> object. 
        /// </summary> 
        /// <param name="externalInterface">The interface to call through</param> 
        public CacheItemRefreshAction(ICacheItemRefreshAction externalInterface)
        {
            _externalInterface = externalInterface;
        }

        /// <summary> 
        /// Called when an item expires from the cache. This method is used to notify an application that 
        /// the expiration occured, cause the item to be refetched and refreshed from its original location, or 
        /// perform any other application-specific action. 
        /// </summary> 
        /// <param name="removedKey">Key of item removed from cache. Will never be null.</param> 
        /// <param name="expiredValue">Value from cache item that was just expired</param> 
        /// <param name="removalReason">Reason the item was removed from the cache. See <see cref="CacheItemRemovedReason"/></param> 
        public void Refresh(string removedKey, object expiredValue, EnterpriseLibrary.Caching.CacheItemRemovedReason removalReason)
        {
            if ((_externalInterface != null))
            {
                CacheItemRemovedReason reason = (CacheItemRemovedReason)removalReason;
                _externalInterface.Refresh(removedKey, expiredValue, reason);
            }
        }
    } 
}
