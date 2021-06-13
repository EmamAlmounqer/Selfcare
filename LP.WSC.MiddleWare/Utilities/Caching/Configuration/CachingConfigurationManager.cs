using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LP.Core.Utilities.Caching.Configuration
{
    public class CachingConfigurationManager
    {
        public static CachingConfigurationSettings Settings
        {
            get { return (CachingConfigurationSettings)System.Configuration.ConfigurationManager.GetSection(CachingConfigurationSettings.SectionName); }
        }
    } 
}
