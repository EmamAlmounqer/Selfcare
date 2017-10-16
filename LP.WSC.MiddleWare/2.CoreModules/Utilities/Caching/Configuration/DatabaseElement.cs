using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace LP.Core.Utilities.Caching.Configuration
{
    public class DatabaseElement : ConfigurationElement
    {
        private const string ConnectionStringProperty = "connectionString";

        [ConfigurationProperty(ConnectionStringProperty, DefaultValue = "", IsRequired = false)]
        public string ConnectionString
        {
            get { return (string)base[ConnectionStringProperty]; }
            set { base[ConnectionStringProperty] = value; }
        }
    } 
}
