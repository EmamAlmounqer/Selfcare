using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching.Expirations
{
    /// <summary> 
    /// This provider tests if a item was expired using a time slice schema. 
    /// </summary> 
    [Serializable()]
    [ComVisible(false)]
    public class SlidingTime : ICacheItemExpiration
    {

        private EnterpriseLibrary.Caching.Expirations.SlidingTime _internalExpirationObject;

        public EnterpriseLibrary.Caching.ICacheItemExpiration InternalExpirationObject
        {
            get { return _internalExpirationObject; }
        }

        /// <summary> 
        /// Create an instance of this class with the timespan for expiration. 
        /// </summary> 
        /// <param name="slidingExpiration"> 
        /// Expiration time span 
        /// </param> 
        public SlidingTime(TimeSpan slidingExpiration)
        {
            _internalExpirationObject = new EnterpriseLibrary.Caching.Expirations.SlidingTime(slidingExpiration);
        }


        /// <summary> 
        /// For internal use only. 
        /// </summary> 
        /// <param name="slidingExpiration"/> 
        /// <param name="originalTimeStamp"/> 
        /// <remarks> 
        /// This constructor is for testing purposes only. Never, ever call it in a real program 
        /// </remarks> 
        public SlidingTime(TimeSpan slidingExpiration, DateTime originalTimeStamp)
        {
            _internalExpirationObject = new EnterpriseLibrary.Caching.Expirations.SlidingTime(slidingExpiration, originalTimeStamp);
        }

        /// <summary> 
        /// Returns sliding time window that must be exceeded for expiration to occur 
        /// </summary> 
        public TimeSpan ItemSlidingExpiration
        {
            get { return _internalExpirationObject.ItemSlidingExpiration; }
        }

        /// <summary> 
        /// Returns time that this object was last touched 
        /// </summary> 
        public DateTime TimeLastUsed
        {
            get { return _internalExpirationObject.TimeLastUsed; }
        }

    } 
}
