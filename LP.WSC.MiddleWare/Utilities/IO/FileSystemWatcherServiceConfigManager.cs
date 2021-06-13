using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;

namespace LP.Core.Utilities.IO
{
    public class FileSystemWatcherServiceConfigManager
    {
        private static readonly FileSystemWatcherServiceConfigurationSection ServiceConfigurationSection;

        static FileSystemWatcherServiceConfigManager()
        {
            ServiceConfigurationSection =
                (FileSystemWatcherServiceConfigurationSection)ConfigurationManager.GetSection("FileSystemWatcherServiceConfiguration");
        }

        public static ConfigServicesCollection Services
        {
            get { return ServiceConfigurationSection.Services; }
        }
    }

    public class FileSystemWatcherServiceConfigurationSection : ConfigurationSection
    {
        public FileSystemWatcherServiceConfigurationSection()
        {
        }

        [ConfigurationProperty("Services", IsDefaultCollection = false)]
        public ConfigServicesCollection Services
        {
            get { return (ConfigServicesCollection)base["Services"]; }
        }
    }

    public class ConfigServicesCollection : ConfigurationElementCollection
    {
        public override ConfigurationElementCollectionType CollectionType
        {
            get { return ConfigurationElementCollectionType.BasicMap; }
        }

        protected override string ElementName
        {
            get { return "Service"; }
        }

        public new ConfigService this[string s]
        {
            get { return (ConfigService)BaseGet(s); }
        }

        protected override ConfigurationElement CreateNewElement()
        {
            return new ConfigService();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((ConfigService)element).Name;
        }
    }

    public class ConfigService : ConfigurationElement
    {
        [ConfigurationProperty("name", IsKey = true, IsRequired = true)]
        public string Name
        {
            get { return (string)base["name"]; }
            set { base["name"] = value; }
        }

        [ConfigurationProperty("inboxDirPath", IsRequired = true)]
        public string InboxDirPath
        {
            get { return (string)base["inboxDirPath"]; }
            set { base["inboxDirPath"] = value; }
        }

        [ConfigurationProperty("outboxDirPath", IsRequired = true)]
        public string OutboxDirPath
        {
            get { return (string)base["outboxDirPath"]; }
            set { base["outboxDirPath"] = value; }
        }
        [ConfigurationProperty("badFilesDirPath", IsRequired = true)]
        public string BadFilesDirPath
        {
            get { return (string)base["badFilesDirPath"]; }
            set { base["badFilesDirPath"] = value; }
        }

        [ConfigurationProperty("archiveDirPath", IsRequired = false)]
        public string ArchiveDirPath
        {
            get { return (string)base["archiveDirPath"]; }
            set { base["archiveDirPath"] = value; }
        }

        [ConfigurationProperty("targetFilesExtensions", IsRequired = false)]
        public string TargetFilesExtensions
        {
            get { return (string)base["targetFilesExtensions"]; }
            set { base["targetFilesExtensions"] = value; }
        }

        [ConfigurationProperty("searchOption", IsRequired = true)]
        public SearchOption SearchOption
        {
            get { return (SearchOption)base["searchOption"]; }
            set { base["searchOption"] = value; }
        }

        [ConfigurationProperty("deleteProcessedFiles", IsRequired = true)]
        public bool DeleteProcessedFiles
        {
            get { return (bool)base["deleteProcessedFiles"]; }
            set { base["deleteProcessedFiles"] = value; }
        }

        [ConfigurationProperty("idleTimeWaitPeriodInMilliseconds", IsRequired = true)]
        public int IdleTimeWaitPeriodInMilliseconds
        {
            get { return (int)base["idleTimeWaitPeriodInMilliseconds"]; }
            set { base["idleTimeWaitPeriodInMilliseconds"] = value; }
        }

        [ConfigurationProperty("fileReadMode", IsRequired = true)]
        public LPFileReadMode FileReadMode
        {
            get { return (LPFileReadMode)base["fileReadMode"]; }
            set { base["fileReadMode"] = value; }
        }

        [ConfigurationProperty("maxConcurrentRequests", IsRequired = true)]
        public int MaxConcurrentRequests
        {
            get { return (int)base["maxConcurrentRequests"]; }
            set { base["maxConcurrentRequests"] = value; }
        }

        [ConfigurationProperty("enablePeriodicCheck", IsRequired = true)]
        public bool EnablePeriodicCheck
        {
            get { return (bool)base["enablePeriodicCheck"]; }
            set { base["enablePeriodicCheck"] = value; }
        }

        [ConfigurationProperty("runPeriodicCheckImmediately", IsRequired = false)]
        public bool RunPeriodicCheckImmediately
        {
            get { return (bool)base["runPeriodicCheckImmediately"]; }
            set { base["runPeriodicCheckImmediately"] = value; }
        }

        [ConfigurationProperty("periodicCheckPeriodInMilliseconds", IsRequired = false)]
        public int PeriodicCheckPeriodInMilliseconds
        {
            get { return (int)base["periodicCheckPeriodInMilliseconds"]; }
            set { base["periodicCheckPeriodInMilliseconds"] = value; }
        }
        [ConfigurationProperty("userName", IsRequired = false)]
        public string UserName
        {
            get { return (string)base["userName"]; }
            set { base["userName"] = value; }
        }
        [ConfigurationProperty("password", IsRequired = false)]
        public string Password
        {
            get { return (string)base["password"]; }
            set { base["password"] = value; }
        }
        [ConfigurationProperty("hostAddress", IsRequired = false)]
        public string HostAddress
        {
            get { return (string)base["hostAddress"]; }
            set { base["hostAddress"] = value; }
        }
        [ConfigurationProperty("sshHostKeyFingerprint", IsRequired = false)]
        public string SshHostKeyFingerprint
        {
            get { return (string)base["sshHostKeyFingerprint"]; }
            set { base["sshHostKeyFingerprint"] = value; }
        }

        [ConfigurationProperty("sFtpincomingDir", IsRequired = false)]
        public string SFTPincomingDir
        {
            get { return (string)base["sFtpincomingDir"]; }
            set { base["sFtpincomingDir"] = value; }
        }
        [ConfigurationProperty("sFtpOutgoingDir", IsRequired = false)]
        public string SFTPOutgoingDir
        {
            get { return (string)base["sFtpOutgoingDir"]; }
            set { base["sFtpOutgoingDir"] = value; }
        }
        [ConfigurationProperty("fileWatcherType", IsRequired = true)]
        public LPFileWatcherType FileWatcherType
        {
            get { return (LPFileWatcherType)base["fileWatcherType"]; }
            set { base["fileWatcherType"] = value; }
        }
    }
}
