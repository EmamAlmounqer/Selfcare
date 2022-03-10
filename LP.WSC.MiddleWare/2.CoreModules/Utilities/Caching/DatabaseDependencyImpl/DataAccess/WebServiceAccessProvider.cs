using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LP.Core.Utilities.Caching.Configuration;

namespace LP.Core.Utilities.Caching.DatabaseDependencyImpl.DataAccess
{
    public class WebServiceAccessProvider : IDataAccess
    {
        private static string _endPoint = null;

        /// <summary> 
        /// Create a new instance of <see cref="DatabaseAccessProvider" />. 
        /// </summary> 
        public WebServiceAccessProvider()
        {
        }

        /// <summary> 
        /// Returns the updated dependencies since the last synchronization time 
        /// </summary> 
        /// <param name="lastSynchTime">last time a synchronization occured</param> 
        /// <returns>string array of updated dependency keys</returns> 
        /// <remarks>The function as well updates the lastSynchTime parameter</remarks> 
        public string[] GetUpdatedDependencies(ref DateTime lastSynchTime)
        {
            if (_endPoint == null)
            {
                _endPoint = CachingConfigurationManager.Settings.WebService.EndPoint;
                if (string.IsNullOrEmpty(_endPoint))
                {
                    throw new Exception("Caching Service EndPoint name is not provided in the Caching configuration section");
                }
            }

            CachingDependencyServiceClient serviceClient = new CachingDependencyServiceClient(_endPoint);

            try
            {
                serviceClient.Open();
                return serviceClient.GetUpdatedDependencies(ref lastSynchTime);
            }
            finally
            {
                serviceClient.Close();

            }
        }
    } 
}
