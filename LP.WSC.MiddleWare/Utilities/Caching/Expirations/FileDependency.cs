using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using EnterpriseLibrary = Microsoft.Practices.EnterpriseLibrary;

namespace LP.Core.Utilities.Caching.Expirations
{
    /// <summary> 
    /// This class tracks a file cache dependency. 
    /// </summary> 
    [Serializable()]
    [ComVisible(false)]
    public class FileDependency : ICacheItemExpiration
    {

        private EnterpriseLibrary.Caching.Expirations.FileDependency _internalExpirationObject;

        public EnterpriseLibrary.Caching.ICacheItemExpiration InternalExpirationObject
        {
            get { return _internalExpirationObject; }
        }

        /// <summary> 
        /// Constructor with one argument. 
        /// </summary> 
        /// <param name="fullFileName"> 
        /// Indicates the name of the file 
        /// </param> 
        public FileDependency(string fullFileName)
        {
            _internalExpirationObject = new EnterpriseLibrary.Caching.Expirations.FileDependency(fullFileName);
        }

        /// <summary> 
        /// Gets the name of the dependent file. 
        /// </summary> 
        /// <value> 
        /// The name of the dependent file. 
        /// </value> 
        public string FileName
        {
            get { return _internalExpirationObject.FileName; }
        }

        /// <summary> 
        /// Gets the last modifed time of the file. 
        /// </summary> 
        /// <value> 
        /// The last modifed time of the file 
        /// </value> 
        public DateTime LastModifiedTime
        {
            get { return _internalExpirationObject.LastModifiedTime; }
        }

    } 
}
