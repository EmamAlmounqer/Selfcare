using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace LP.Core.Utilities.IO
{
    public class LPFileSystemWatcher : FileWatcherBase
    {
        public LPFileSystemWatcher(ConfigService serviceConfig) : base(serviceConfig) { }

        protected override void ValidateConfig()
        {
            if (!Directory.Exists(_inboxDirPath))
            {
                throw new Exception(string.Format("Inbox Folder '{0}' doesn't exist!", _inboxDirPath));
            }
            if (!Directory.Exists(_archiveDirPath))
            {
                if (!_deleteProcessedFiles)
                {
                    Directory.CreateDirectory(_archiveDirPath);
                }
            }
            if (!Directory.Exists(_badFilesDirPath))
            {
                Directory.CreateDirectory(_badFilesDirPath);
            }
        }

        protected override bool ReadAndLockFile(string fileName, ref LPFileInfo lpFileInfo, LPFileReadMode lpFileReadMode)
        {
            FileStream fileStream = null;
            bool returnValue = false;
            try
            {
                FileInfo fileInfo = new FileInfo(fileName);
                if (fileInfo.IsReadOnly) //This step is extra to save the process of trying to open the file and get an exception
                {
                    return false;
                }

                fileStream = File.Open(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None); //If the file is readonly, this will throw an exception

                //If the stream is open, no other process can open the file or change the readonly.. effectively a lock

                fileInfo.IsReadOnly = true;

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

        protected override void DeleteFile(string fileName)
        {
            File.Delete(fileName);
        }

        protected override void UnlockFile(string fileName)
        {
            FileInfo file = new FileInfo(fileName);
            file.IsReadOnly = false;
        }

        protected override List<string> GetFilesList()
        {
            List<string> files = new List<string>();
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

            return files;
        }
    }
}
