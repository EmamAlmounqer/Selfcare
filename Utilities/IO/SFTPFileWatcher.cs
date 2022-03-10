using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using WinSCP;
namespace LP.Core.Utilities.IO
{
    public class SFTPFileWatcher : FileWatcherBase
    {
        private Session _Session;
        private SessionOptions _SessionOptions;
        public static string LastProcessFileName { get; set; }
        public static DateTime LastWriteTime { get; set; }

        public SFTPFileWatcher(ConfigService serviceConfig)
            : base(serviceConfig)
        {

        }


        protected override void ValidateConfig()
        {
            try
            {
                //TODO Ameen:: handle expetions with clear messages and meta data
                if (!string.IsNullOrEmpty(this._hostaddress))
                {
                    SessionOptions _SessionOptions = new SessionOptions()
                    {

                        Protocol = WinSCP.Protocol.Ftp,
                        HostName = this._hostaddress,
                        UserName = _userName,
                        Password = _password,
                        SshHostKeyFingerprint = this._sshHostKeyFingerprint
                    };

                    _Session = new Session();
                    // Connect
                    _Session.DisableVersionCheck = true;
                    _Session.Open(_SessionOptions);
                }
            }
            catch { }
        }

        protected override bool ReadAndLockFile(string fileName, ref LPFileInfo lpFileInfo, LPFileReadMode lpFileReadMode)
        {
            FileStream fileStream = null;
            bool returnValue = false;
            try
            {
                if (File.Exists(string.Concat(this._inboxDirPath, fileName)))
                {
                    // File already locked by anothor thread.
                    return true;
                }
                // Move the file to local folder, in order to read it as stream
                FileInfo fileInfo = null;
                TransferOperationResult objTransferOperationResult=null ;
            
                if (string.IsNullOrWhiteSpace(this._inboxDirPath))
                {
                    objTransferOperationResult = _Session.GetFiles(string.Concat(this._sFTPincomingDir, fileName), string.Concat(this._inboxDirPath, fileName), false, null);
                }
                else
                {
                    fileInfo = new FileInfo(fileName);
                    if (fileInfo.IsReadOnly) //This step is extra to save the process of trying to open the file and get an exception
                    {
                        return false;
                    }

                    fileStream = File.Open(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None); //If the file is readonly, this will throw an exception

                    //If the stream is open, no other process can open the file or change the readonly.. effectively a lock

                    fileInfo.IsReadOnly = true;
                }
                // Check if the file is read correctly, since it may be taken from anthor thread. Reading the file may causing removing it, so reading an already read file will not successed.
                bool flage = false;
                if (objTransferOperationResult != null)
                {
                    if (objTransferOperationResult.IsSuccess)
                        flage = true;
                }
                else
                {
                    if (fileInfo != null)
                        flage = true;
                }
                if (flage)
                {
                    if (fileInfo == null)
                    {
                         fileInfo = new FileInfo(string.Concat(this._inboxDirPath, fileName));

                        fileStream = File.Open(string.Concat(this._inboxDirPath, fileName), FileMode.Open, FileAccess.ReadWrite, FileShare.None); //If the file is readonly, this will throw an exception
                    }
                    //If the stream is open, no other process can open the file or change the readonly.. effectively a lock

                    lpFileInfo.FileName = fileName;
                    if ((lpFileReadMode & LPFileReadMode.ReadFileBytes) != 0)
                    {
                        lpFileInfo.FileBytes = ReadAllBytes(fileStream);
                    }
                    if ((lpFileReadMode & LPFileReadMode.ReadAllLines) != 0)
                    {
                        lpFileInfo.AllLines = ReadAllLines(fileStream);
                    }
                    if ((lpFileReadMode & LPFileReadMode.ReadAllText) != 0)
                    {
                        lpFileInfo.AllText = ReadAllText(fileStream);
                    }
                    if ((lpFileReadMode & LPFileReadMode.ReadFileStream) != 0)
                    {
                        lpFileInfo.FileStream = (FileStream)fileStream;
                    }
                }
                returnValue = true;

            }
            catch (IOException)
            {
                //The file is locked, check next file...
                returnValue = false;
            }
            catch (UnauthorizedAccessException)
            {
                //The file is locked, check next file...
                returnValue = false;
            }
            finally
            {
                if (!returnValue || (lpFileReadMode & LPFileReadMode.ReadFileStream) == 0)
                {
                    if (fileStream != null)
                    {
                        fileStream.Dispose();
                    }
                }
            }

            return returnValue;

        }

        protected override void MoveFile(string fileName, string destinationFile)
        {
            File.Move(fileName, destinationFile);
        }

        protected override void UnlockFile(string fileName)
        {
            if (File.Exists(string.Concat(this._inboxDirPath, fileName)))
            {
                File.Delete(string.Concat(this._inboxDirPath, fileName));
            }
        }

        protected override void DeleteFile(string fileName)
        {
            _Session.RemoveFiles(string.Concat(this._sFTPincomingDir, fileName));
        }

        protected override List<string> GetFilesList()
        {
            List<string> files = new List<string>();
            if (string.IsNullOrWhiteSpace(this._inboxDirPath))
            {
                RemoteDirectoryInfo objRemoteDirectoryInfo = _Session.ListDirectory(this._sFTPincomingDir);
                if (objRemoteDirectoryInfo.Files != null && objRemoteDirectoryInfo.Files.Count > 0)
                {
                    foreach (RemoteFileInfo objRemoteFileInfo in objRemoteDirectoryInfo.Files)
                    {
                        if (!objRemoteFileInfo.IsDirectory)
                        {
                            files.Add(objRemoteFileInfo.Name);
                        }
                    }
                }
            }
            else
            {

                 DirectoryInfo dirInfo = new DirectoryInfo(_inboxDirPath);
                foreach (string extension in _filesExtensions)
                {
                    FileInfo[] allFiles = dirInfo.GetFiles(extension, _searchOption);

                    foreach (FileInfo item in allFiles)
                    {
                        if (!item.IsReadOnly)
                        {
                            item.LastAccessTime = DateTime.Now; //To set the initial access date
                            files.Add(item.FullName);
                        }
                        else
                        {
                            TimeSpan lastAccessPeriod = DateTime.Now.Subtract(item.LastAccessTime);
                            if (lastAccessPeriod.TotalHours > 2)
                            {
                                item.IsReadOnly = false; //If the file stays readonly, the stream cannot be opened in the GetNextFile method
                                item.LastAccessTime = DateTime.Now; //In Windows 7 & 8, LastAccessTime is disabled by default
                                files.Add(item.FullName);
                            }
                        }
                    }
                }

            }
            return files;
        }

        public void Dispose()
        {
            _Session.Dispose();
        }
    }
}
