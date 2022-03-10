using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace LP.Core.Utilities.IO
{
    public abstract class FileWatcherBase
    {
        private List<string> _filteredFiles = new List<string>();

        protected string[] _filesExtensions = null;
        protected SearchOption _searchOption = SearchOption.AllDirectories;
        protected bool _deleteProcessedFiles = false;

        protected string _inboxDirPath = string.Empty;
        protected string _archiveDirPath = string.Empty;
        protected string _badFilesDirPath = string.Empty;
        protected string _outboxDirPath = string.Empty;
        protected string _userName = string.Empty;
        protected string _password = string.Empty;
        protected string _hostaddress = string.Empty;
        protected string _sshHostKeyFingerprint = string.Empty;
        protected string _sFTPincomingDir = string.Empty;
        protected string _sFTPOutgoingDir = string.Empty;


        protected abstract void ValidateConfig();
        protected abstract bool ReadAndLockFile(string fileName, ref LPFileInfo lpFileInfo, LPFileReadMode lpFileReadMode);
        protected abstract void MoveFile(string fileName, string destinationFile);
        protected abstract void UnlockFile(string fileName);
        protected abstract void DeleteFile(string fileName);
        protected abstract List<string> GetFilesList();

        public FileWatcherBase(ConfigService serviceConfig)
        {

            _userName = serviceConfig.UserName;
            _password = serviceConfig.Password;
            _hostaddress = serviceConfig.HostAddress;
            if (serviceConfig.FileWatcherType == LPFileWatcherType.SFTP)
                  _sshHostKeyFingerprint = serviceConfig.SshHostKeyFingerprint;
                _sFTPincomingDir = serviceConfig.SFTPincomingDir;
            _sFTPOutgoingDir = serviceConfig.SFTPOutgoingDir;


            _inboxDirPath = serviceConfig.InboxDirPath;
            _outboxDirPath = serviceConfig.OutboxDirPath;
            _archiveDirPath = serviceConfig.ArchiveDirPath;
            _badFilesDirPath = serviceConfig.BadFilesDirPath;

            //Cater for more than one file extension comma-separated
            string targerFileExtentions = string.IsNullOrWhiteSpace(serviceConfig.TargetFilesExtensions) ? "*.*" : serviceConfig.TargetFilesExtensions;
            _filesExtensions = targerFileExtentions.Split(',');

            _searchOption = serviceConfig.SearchOption;
            _deleteProcessedFiles = serviceConfig.DeleteProcessedFiles;

            ValidateConfig();
        }

        public bool GetNextFile(out LPFileInfo lpFileInfo, LPFileReadMode lpFileReadMode)
        {
            List<string> files = GetFiles();
            List<string> itemsToBeRemoved = new List<string>();
            bool returnValue = false;

            lpFileInfo = new LPFileInfo(lpFileReadMode);

            try
            {
                foreach (string fileName in files)
                {
                    //mark item to be removed from the list 
                    itemsToBeRemoved.Add(fileName);

                    if (ReadAndLockFile(fileName, ref lpFileInfo, lpFileReadMode))
                    {
                        returnValue = true;
                        break;
                    }
                }
            }
            finally
            {
                //remove the marked items
                RemoveItemsFromFilteredFiles(itemsToBeRemoved);
            }

            return returnValue;
        }

        public void MarkAsBadFile(string fileName)
        {
            MoveFile(fileName, GetArchiveFileName(fileName, true));
        }

        public void CommitFile(string fileName)
        {
            UnlockFile(fileName);
            if (_deleteProcessedFiles)
            {
                DeleteFile(fileName);
            }
            else
            {
                MoveFile(fileName, GetArchiveFileName(fileName, false));

            }
        }

        public void AbortFile(string fileName, bool trackRetries = true)
        {
            try
            {
                int retryCount = 0;
                if (!trackRetries && !Caching.CacheManager.Instance.Contains(fileName) || (retryCount = (int)Caching.CacheManager.Instance.GetData(fileName)) < 3)
                {
                    UnlockFile(fileName);
                }

                if (trackRetries)
                {
                    Caching.CacheManager.Instance.Add(fileName, ++retryCount, new Caching.Expirations.SlidingTime(TimeSpan.FromMinutes(30)));
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }
        }

        private string GetArchiveFileName(string fileName, bool isBadFile)
        {
            string subArchiveDirPath = Path.Combine(isBadFile ? _badFilesDirPath : _archiveDirPath, DateTime.Now.Year.ToString(), DateTime.Now.Month.ToString(), DateTime.Now.Day.ToString());
            if (!Directory.Exists(subArchiveDirPath))
            {
                Directory.CreateDirectory(subArchiveDirPath);
            }

            return Path.Combine(subArchiveDirPath, "LP_TIME_" + DateTime.Now.ToString("yyyyMMddhhmmss") + "." + Path.GetFileName(fileName));
        }

        private List<string> GetFiles()
        {
            if (_filteredFiles.Count > 0)
            {
                return _filteredFiles;
            }

            try
            {
                _filteredFiles = GetFilesList();
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }

            return _filteredFiles;
        }

        private void RemoveItemsFromFilteredFiles(List<string> itemsToBeRemoved)
        {
            //remove the marked items
            foreach (string item in itemsToBeRemoved)
            {
                if (_filteredFiles.Contains(item))
                {
                    _filteredFiles.Remove(item);
                }
            }
        }

        protected byte[] ReadAllBytes(Stream fileStream)
        {
            long originalPosition = 0;
            if (fileStream.CanSeek)
            {
                originalPosition = fileStream.Position;
                fileStream.Position = 0;
            }

            try
            {
                byte[] bytes = new byte[fileStream.Length];
                int numBytesToRead = (int)fileStream.Length;
                int numBytesRead = 0;

                while (numBytesToRead > 0)
                {
                    // Read may return anything from 0 to numBytesToRead
                    int n = fileStream.Read(bytes, numBytesRead, numBytesToRead);

                    // Break when the end of the file is reached. 
                    if (n == 0) break;

                    numBytesRead += n;
                    numBytesToRead -= n;
                }

                return bytes;
            }
            finally
            {
                if (fileStream.CanSeek)
                {
                    fileStream.Position = originalPosition;
                }
            }
        }

        protected string[] ReadAllLines(Stream fileStream)
        {
            long originalPosition = 0;
            if (fileStream.CanSeek)
            {
                originalPosition = fileStream.Position;
                fileStream.Position = 0;
            }

            try
            {
                List<String> allLines = new List<string>();
                using (StreamReader sr = new StreamReader(fileStream))
                {
                    while (sr.Peek() >= 0)
                    {
                        allLines.Add(sr.ReadLine());
                    }
                }

                return allLines.ToArray();
            }
            finally
            {
                if (fileStream.CanSeek)
                {
                    fileStream.Position = originalPosition;
                }
            }
        }

        protected string ReadAllText(Stream fileStream)
        {
            long originalPosition = 0;
            if (fileStream.CanSeek)
            {
                originalPosition = fileStream.Position;
                fileStream.Position = 0;
            }

            try
            {
                using (StreamReader sr = new StreamReader(fileStream))
                {
                    return sr.ReadToEnd();
                }
            }
            finally
            {
                if (fileStream.CanSeek)
                {
                    fileStream.Position = originalPosition;
                }
            }
        }

    }
}
