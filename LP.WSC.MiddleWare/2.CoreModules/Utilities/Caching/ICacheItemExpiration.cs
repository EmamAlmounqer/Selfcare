using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching
{
    /// <summary> 
    /// Interface to be implemented by Expiration policy classes 
    /// </summary> 
    public interface ICacheItemExpiration
    {
        EnterpriseLibrary.Caching.ICacheItemExpiration InternalExpirationObject
        {
            get;
        }
    } 
}
