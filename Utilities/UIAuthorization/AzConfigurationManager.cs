using System.Configuration;

namespace LP.Core.Utilities.UIAuthorization
{
    public abstract class AzConfigurationManager
    {
        public static readonly AuthorizationConfigurationSection authorizationConfiguration;

        static AzConfigurationManager()
        {
            authorizationConfiguration =
                (AuthorizationConfigurationSection) ConfigurationManager.GetSection("AuthorizationConfiguration");
        }

        public static ConfigViewsCollection Views
        {
            get { return authorizationConfiguration.Views; }
        }

        public static ConfigTreesCollection Trees
        {
            get { return authorizationConfiguration.Trees; }
        }

        public static ConfigMenusCollection Menus
        {
            get { return authorizationConfiguration.Menus; }
        }
    }

    public class AuthorizationConfigurationSection : ConfigurationSection
    {
        public AuthorizationConfigurationSection()
        {
        }

        [ConfigurationProperty("Views", IsDefaultCollection = false)]
        public ConfigViewsCollection Views
        {
            get { return (ConfigViewsCollection) base["Views"]; }
        }

        [ConfigurationProperty("Trees", IsDefaultCollection = false)]
        public ConfigTreesCollection Trees
        {
            get { return (ConfigTreesCollection)base["Trees"]; }
        }

        [ConfigurationProperty("Menus", IsDefaultCollection = false)]
        public ConfigMenusCollection Menus
        {
            get { return (ConfigMenusCollection)base["Menus"]; }
        }
    }

    public class ConfigViewsCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "View"; }
        }

        public new ConfigView this[string s]
        {
            get { return (ConfigView) BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigView();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigView) element).Name;
        }
    }

    public class ConfigView : ConfigurationElement
    {
        [ConfigurationProperty("name", IsKey = true, IsRequired = true)]
        public string Name
        {
            get { return (string) base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("privilageID", IsRequired = true)]
        public int privilageID
        {
            get { return (int) base["privilageID"]; }
            set { base["privilageID"] = value; }
        }

        [ConfigurationProperty("type", IsRequired = true)]
        public ControlType Type
        {
            get { return (ControlType) base["type"]; }
            set { base["type"] = value; }
        }

        [ConfigurationProperty("Controls", IsDefaultCollection = false)]
        public ConfigControlsCollection Controls
        {
            get { return (ConfigControlsCollection) base["Controls"]; }
            set { base["Controls"] = value; }
        }
    }

    public class ConfigControlsCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "Control"; }
        }

        public new ConfigControl this[string s]
        {
            get { return (ConfigControl) BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigControl();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigControl) element).Name;
        }
    }

    public class ConfigControl : ConfigurationElement
    {
        [ConfigurationProperty("name", IsKey = true, IsRequired = true)]
        public string Name
        {
            get { return (string) base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("privilageID", IsRequired = true)]
        public int privilageID
        {
            get { return (int) base["privilageID"]; }
            set { base["privilageID"] = value; }
        }

        [ConfigurationProperty("type", IsRequired = true)]
        public ControlType Type
        {
            get { return (ControlType) base["type"]; }
            set { base["type"] = value; }
        }
    }

    public class ConfigTreesCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "Tree"; }
        }

        public new ConfigTree this[string s]
        {
            get { return (ConfigTree)BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigTree();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigTree)element).Name;
        }
    }

    public class ConfigMenusCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "Menu"; }
        }

        public new ConfigMenu this[string s]
        {
            get { return (ConfigMenu)BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigMenu();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigMenu)element).Name;
        }
    }

    public class ConfigTree : ConfigurationElement
    {
        [ConfigurationProperty("name", IsKey = true, IsRequired = true)]
        public string Name
        {
            get { return (string)base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("privilageID", IsRequired = true)]
        public int privilageID
        {
            get { return (int)base["privilageID"]; }
            set { base["privilageID"] = value; }
        }

        [ConfigurationProperty("TreeNodes", IsDefaultCollection = false)]
        public ConfigTreeNodesCollection TreeNodes
        {
            get { return (ConfigTreeNodesCollection)base["TreeNodes"]; }
            set { base["TreeNodes"] = value; }
        }
    }

    public class ConfigMenu : ConfigurationElement
    {
        [ConfigurationProperty("name", IsKey = true, IsRequired = true)]
        public string Name
        {
            get { return (string)base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("privilageID", IsRequired = true)]
        public int privilageID
        {
            get { return (int)base["privilageID"]; }
            set { base["privilageID"] = value; }
        }

        [ConfigurationProperty("MenuItems", IsDefaultCollection = false)]
        public ConfigMenuItemsCollection MenuItems
        {
            get { return (ConfigMenuItemsCollection)base["MenuItems"]; }
            set { base["MenuItems"] = value; }
        }
    }

    public class ConfigTreeNodesCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "TreeNode"; }
        }

        public new ConfigTreeNode this[string s]
        {
            get { return (ConfigTreeNode)BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigTreeNode();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigTreeNode)element).Name;
        }
    }

    public class ConfigMenuItemsCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "MenuItem"; }
        }

        public new ConfigMenuItem this[string s]
        {
            get { return (ConfigMenuItem)BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigMenuItem();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigMenuItem)element).Name;
        }
    }

    public class ConfigTreeNode : ConfigurationElement
    {
        [ConfigurationProperty("name", IsRequired = true)]
        public string Name
        {
            get { return (string)base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("privilageID", IsRequired = true)]
        public int privilageID
        {
            get { return (int)base["privilageID"]; }
            set { base["privilageID"] = value; }
        }
    }

    public class ConfigMenuItem : ConfigurationElement
    {
        [ConfigurationProperty("name", IsRequired = true)]
        public string Name
        {
            get { return (string)base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("privilageID", IsRequired = true)]
        public int privilageID
        {
            get { return (int)base["privilageID"]; }
            set { base["privilageID"] = value; }
        }
    }
}