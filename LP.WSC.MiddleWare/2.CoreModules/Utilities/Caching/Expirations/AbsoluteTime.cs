using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching.Expirations
{
    /// <summary> 
    /// This class tests if a data item was expired using a absolute time schema. 
    /// </summary> 
    [Serializable()]
    [ComVisible(false)]
    public class AbsoluteTime : ICacheItemExpiration
    {
        private EnterpriseLibrary.Caching.Expirations.AbsoluteTime _internalExpirationObject;

        public EnterpriseLibrary.Caching.ICacheItemExpiration InternalExpirationObject
        {
            get { return _internalExpirationObject; }
        }

        /// <summary> 
        /// Create an instance of the class with a time value as input and 
        /// convert it to UTC. 
        /// </summary> 
        /// <param name="absoluteTime"> 
        /// The time to be checked for expiration 
        /// </param> 
        public AbsoluteTime(DateTime absoluteTime)
        {
            _internalExpirationObject = new EnterpriseLibrary.Caching.Expirations.AbsoluteTime(absoluteTime);
        }

        /// <summary> 
        /// Gets the absolute expiration time. 
        /// </summary> 
        /// <value> 
        /// The absolute expiration time. 
        /// </value> 
        public DateTime AbsoluteExpirationTime
        {
            get { return _internalExpirationObject.AbsoluteExpirationTime; }
        }

        /// <summary> 
        /// Creates an instance based on a time interval starting from now. 
        /// </summary> 
        /// <param name="timeFromNow">Time interval</param> 
        public AbsoluteTime(TimeSpan timeFromNow)
        {
            _internalExpirationObject = new EnterpriseLibrary.Caching.Expirations.AbsoluteTime(timeFromNow);
        }

    } 
}
