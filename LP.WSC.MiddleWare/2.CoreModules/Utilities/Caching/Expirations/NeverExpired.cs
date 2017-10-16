using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching.Expirations
{
    /// <summary> 
    /// This class reflects an expiration policy of never being expired. 
    /// </summary> 
    [Serializable()]
    [ComVisible(false)]
    public class NeverExpired : ICacheItemExpiration
    {

        private EnterpriseLibrary.Caching.Expirations.NeverExpired _internalExpirationObject = new EnterpriseLibrary.Caching.Expirations.NeverExpired();

        public EnterpriseLibrary.Caching.ICacheItemExpiration InternalExpirationObject
        {
            get { return _internalExpirationObject; }
        }

    } 
}
