using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace LP.Core.Utilities.Caching.Configuration
{
    public class CachingConfigurationSettings : ConfigurationSection
    {
        public const string SectionName = "LPUtilitiesCachingConfiguration";
        public const string DatabaseProperty = "database";
        public const string WebServiceProperty = "webService";

        private const string DependancyProviderProperty = "dependancyProvider";
        private const string PollFrequencyInSecondsProperty = "pollFrequencyInSeconds";


        [ConfigurationProperty(DependancyProviderProperty, DefaultValue = DatabaseProperty, IsRequired = false)]
        public string DependancyProvider
        {
            get { return (string)base[DependancyProviderProperty]; }
            set { base[DependancyProviderProperty] = value; }
        }

        [ConfigurationProperty(PollFrequencyInSecondsProperty, DefaultValue = 60, IsRequired = false)]
        public int PollFrequencyInSeconds
        {
            get { return (int)base[PollFrequencyInSecondsProperty]; }
            set { base[PollFrequencyInSecondsProperty] = value; }
        }

        [ConfigurationProperty(DatabaseProperty, IsRequired = false)]
        public DatabaseElement Database
        {
            get { return (DatabaseElement)base[DatabaseProperty]; }
            set { base[DatabaseProperty] = value; }
        }

        [ConfigurationProperty(WebServiceProperty, IsRequired = false)]
        public WebServiceElement WebService
        {
            get { return (WebServiceElement)base[WebServiceProperty]; }
            set { base[WebServiceProperty] = value; }
        }
    } 
}
