using System.Configuration;

namespace LP.Core.Utilities.DataAccess
{
    public abstract class DataConfigurationManager
    {
        public static readonly DataConfigurationSection dataConfigurationSection;

        static DataConfigurationManager()
        {
            dataConfigurationSection = (DataConfigurationSection) ConfigurationManager.GetSection("DataConfiguration");
        }

        public static DataSourceCollection DataSources
        {
            get { return dataConfigurationSection.DataSourcesElements; }
        }
    }

    public class DataConfigurationSection : ConfigurationSection
    {
        public DataConfigurationSection()
        {
        }

        [ConfigurationProperty("DataSources", IsDefaultCollection = false)]
        public DataSourceCollection DataSourcesElements
        {
            get { return (DataSourceCollection) base["DataSources"]; }
        }
    }

    public class DataSourceCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "DataSource"; }
        }

        public new ConfigDataSource this[string s]
        {
            get { return (ConfigDataSource) BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigDataSource();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigDataSource) element).Name;
        }
    }

    public class ConfigDataSource : ConfigurationElement
    {
        [ConfigurationProperty("name", IsKey = true, IsRequired = true)]
        public string Name
        {
            get { return (string) base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("providerName", IsRequired = true)]
        public string ProviderName
        {
            get { return (string) base["providerName"]; }
            set { base["providerName"] = value; }
        }

        [ConfigurationProperty("providerParameterPrefix", IsRequired = true)]
        public string ProviderParameterPrefix
        {
            get { return (string) base["providerParameterPrefix"]; }
            set { base["providerParameterPrefix"] = value; }
        }

        [ConfigurationProperty("connectionString", IsRequired = true)]
        public string ConnectionString
        {
            get { return (string) base["connectionString"]; }
            set { base["connectionString"] = value; }
        }

        [ConfigurationProperty("DataCommands", IsDefaultCollection = false)]
        public ConfigDataCommandInfoCollection DataCommands
        {
            get { return (ConfigDataCommandInfoCollection) base["DataCommands"]; }
            set { base["DataCommands"] = value; }
        }
    }


    public class ConfigDataCommandInfoCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "DataCommand"; }
        }

        public new ConfigDataCommandInfo this[string s]
        {
            get { return (ConfigDataCommandInfo) BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigDataCommandInfo();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigDataCommandInfo) element).Name;
        }
    }

    public class ConfigDataCommandInfo : ConfigurationElement
    {
        [ConfigurationProperty("name", IsKey = true, IsRequired = true)]
        public string Name
        {
            get { return (string) base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("commandType", IsRequired = true)]
        public string CommandType
        {
            get { return (string) base["commandType"]; }
            set { base["commandType"] = value; }
        }

        [ConfigurationProperty("commandText", IsRequired = true)]
        public string CommandText
        {
            get { return (string) base["commandText"]; }
            set { base["commandText"] = value; }
        }
    }
}