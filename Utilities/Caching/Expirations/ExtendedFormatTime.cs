using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching.Expirations
{
    /// <summary> 
    /// This provider tests if a item was expired using an extended format. 
    /// </summary> 
    [Serializable()]
    [ComVisible(false)]
    public class ExtendedFormatTime : ICacheItemExpiration
    {

        private EnterpriseLibrary.Caching.Expirations.ExtendedFormatTime _internalExpirationObject;

        public EnterpriseLibrary.Caching.ICacheItemExpiration InternalExpirationObject
        {
            get { return _internalExpirationObject; }
        }

        /// <summary> 
        /// Convert the input format to the extented time format. 
        /// </summary> 
        /// <param name="timeFormat"> 
        /// This contains the expiration information 
        /// </param> 
        public ExtendedFormatTime(string timeFormat)
        {
            _internalExpirationObject = new EnterpriseLibrary.Caching.Expirations.ExtendedFormatTime(timeFormat);
        }

        /// <summary> 
        /// Gets the extended time format. 
        /// </summary> 
        /// <value> 
        /// The extended time format. 
        /// </value> 
        public string TimeFormat
        {
            get { return _internalExpirationObject.TimeFormat; }
        }

    } 
}
