using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LP.Core.Utilities.Caching.Configuration;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl.DataAccess
{
    public class DataAccessFactory
    {
        private static IDataAccess _dataAccessProvider = null;
        private static object _lockObject = new object();

        private const string DatabaseAccessProviderText = "database";
        private const string WebServiceAccessProviderText = "webService";

        public static IDataAccess GetDataAccessProvider()
        {
            if (_dataAccessProvider == null)
            {
                lock ((_lockObject))
                {
                    if (_dataAccessProvider == null)
                    {
                        string provider = CachingConfigurationManager.Settings.DependancyProvider;
                        if (string.Compare(provider, WebServiceAccessProviderText, true) == 0)
                        {
                            _dataAccessProvider = new WebServiceAccessProvider();
                        }
                        else
                        {
                            _dataAccessProvider = new DatabaseAccessProvider();
                        }
                    }
                }
            }

            return _dataAccessProvider;
        }
    } 
}
