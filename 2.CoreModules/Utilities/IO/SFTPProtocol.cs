using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WinSCP;

namespace LP.Core.Utilities.IO
{
    public enum ProtocolType
    {
        ftp,
        sftp
    }
    public class SFTPProtocol : IDisposable
    {
        private Session _Session;
        private SessionOptions _SessionOptions;
        public string HostAddress { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SshHostKeyFingerprint { get; set; }
        public string SFTPOutgoingDir { get; set; }
        public string InboxDirPath { get; set; }
        public string SFTPincomingDir { get; set; }
        public ProtocolType ProtocolType { get; set; }
        public SFTPProtocol()
        {
            ProtocolType = ProtocolType.sftp;
            _SessionOptions = new SessionOptions();
            _Session = new Session();

        }

        public SFTPProtocol(string ServiceConfigurationName)
        {

            ConfigService serviceConfig = FileSystemWatcherServiceConfigManager.Services[ServiceConfigurationName];
            if (!string.IsNullOrEmpty(serviceConfig.HostAddress))
            {
                this.ProtocolType = serviceConfig.FileWatcherType == LPFileWatcherType.SFTP ? ProtocolType.sftp : ProtocolType.ftp; 
                _SessionOptions = new SessionOptions()
               {

                   Protocol = this.ProtocolType == ProtocolType.sftp ? WinSCP.Protocol.Sftp : WinSCP.Protocol.Ftp,
                   HostName = serviceConfig.HostAddress,
                   UserName = serviceConfig.UserName,
                   Password = serviceConfig.Password
                   //,
                 //  SshHostKeyFingerprint = serviceConfig.SshHostKeyFingerprint
               };
                if (serviceConfig.FileWatcherType == LPFileWatcherType.SFTP)
                {
                    _SessionOptions.SshHostKeyFingerprint = serviceConfig.SshHostKeyFingerprint;
                }
                this.SFTPOutgoingDir = serviceConfig.SFTPOutgoingDir;
                this.InboxDirPath = serviceConfig.InboxDirPath;
                this.SFTPincomingDir = serviceConfig.SFTPincomingDir;
                _SessionOptions.Timeout = new TimeSpan(1, 1, 1);
                _Session = new Session();
                _Session.Timeout = new TimeSpan(1, 1, 1);
                // Connect
                _Session.DisableVersionCheck = true;
                _Session.Open(_SessionOptions);
            }
        }
        public void Connect()
        {
            if (!string.IsNullOrEmpty(this.HostAddress))
            {
                _SessionOptions = new SessionOptions()
                {

                    Protocol = this.ProtocolType == ProtocolType.sftp ? WinSCP.Protocol.Sftp : WinSCP.Protocol.Ftp,
                    HostName = this.HostAddress,
                    UserName = this.UserName,
                    Password = this.Password //,
                    //SshHostKeyFingerprint = this.SshHostKeyFingerprint
                };
                
                _Session = new Session();
                // Connect
                _Session.DisableVersionCheck = true;
                _Session.Open(_SessionOptions);
            }
        }
        public TransferOperationResult GetFilesList(string remotePath, string localPath)
        {
            return _Session.GetFiles(remotePath, localPath, false);
        }
        public RemoteFileInfo GetFileInfo(string path)
        {
            return _Session.GetFileInfo(path);
        }
        public RemoteDirectoryInfo ListDirectory(string path)
        {
            return _Session.ListDirectory(path);
        }
        public TransferOperationResult PutFiles(string localPath, TransferOptions transferOptions)
        {

            return _Session.PutFiles(localPath, SFTPOutgoingDir, false, transferOptions);
        }
        public CommandExecutionResult SendShellCommand(string cmd)
        {
            return _Session.ExecuteCommand(cmd);
        }
        public TransferOperationResult GetFiles(string remotePath, string localPath)
        {
            return _Session.GetFiles(remotePath, localPath);
        }

        public bool FileExists(string path)
        {
            return _Session.FileExists(path);
        }


        public void Dispose()
        {
            _Session.Dispose();
        }
    }
}
