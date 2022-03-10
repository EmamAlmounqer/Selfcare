using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace LP.Core.Utilities.Caching.Configuration
{
    public class WebServiceElement : ConfigurationElement
    {
        private const string EndPointProperty = "endPoint";

        [ConfigurationProperty(EndPointProperty, DefaultValue = "", IsRequired = false)]
        public string EndPoint
        {
            get { return (string)base[EndPointProperty]; }
            set { base[EndPointProperty] = value; }
        }
    } 
}
