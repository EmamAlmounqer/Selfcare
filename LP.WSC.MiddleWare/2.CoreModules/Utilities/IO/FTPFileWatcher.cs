using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace LP.Core.Utilities.IO
{
    public class FTPFileWatcher : FileWatcherBase
    {
        public FTPFileWatcher(ConfigService serviceConfig) : base(serviceConfig) { }

        protected override void ValidateConfig()
        {
            FtpWebResponse response = null;
            try
            {
                var request = (FtpWebRequest)WebRequest.Create(_inboxDirPath);
                // If username and password are provided, then credentials added to the request.
                if (!string.IsNullOrWhiteSpace(_userName) && !string.IsNullOrWhiteSpace(_password))
                {
                    request.Credentials = new NetworkCredential(_userName, _password);
                }
                request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

                response = (FtpWebResponse)request.GetResponse();
            }
            catch (WebException ex)
            {
                FtpWebResponse exResponse = (FtpWebResponse)ex.Response;
                switch (exResponse.StatusCode)
                {
                    case FtpStatusCode.ActionNotTakenFileUnavailable:
                    case FtpStatusCode.ServiceNotAvailable:
                        throw new Exception(string.Format("Inbox Folder '{0}' isn't available!", _inboxDirPath));

                    case FtpStatusCode.AccountNeeded:
                    case FtpStatusCode.NeedLoginAccount:
                    case FtpStatusCode.NotLoggedIn:
                        throw new Exception(string.Format("Problem with login to folder '{0}' , using username='{1}', Password='{2}'", _inboxDirPath, _userName, _password));

                    default:
                        throw new Exception(string.Format("Problem establishing connection with '{0}' folder. Error : '{1}'", _inboxDirPath, ex.Message));
                }
            }
            finally
            {
                if (response != null) response.Close();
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

        protected override void DeleteFile(string fileName)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(string.Concat(_inboxDirPath, "/", fileName));
            // If username and password are provided, then credentials added to the request.
            if (!string.IsNullOrWhiteSpace(_userName) && !string.IsNullOrWhiteSpace(_password))
            {
                request.Credentials = new NetworkCredential(_userName, _password);
            }

            request.Method = WebRequestMethods.Ftp.DeleteFile;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                response.GetResponseStream();
            }
        }

        protected override void MoveFile(string fileName, string destinationFile)
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(string.Concat(_inboxDirPath, "/", fileName));
            // If username and password are provided, then credentials added to the request.
            if (!string.IsNullOrWhiteSpace(_userName) && !string.IsNullOrWhiteSpace(_password))
            {
                request.Credentials = new NetworkCredential(_userName, _password);
            }
            request.Method = WebRequestMethods.Ftp.DownloadFile;

            FtpWebResponse response = null;
            Stream objStream = null;
            StreamReader objStreamReader = null;
            StreamWriter objStreamWriter = null;
            try
            {
                response = (FtpWebResponse)request.GetResponse();
                objStream = response.GetResponseStream();
                objStreamReader = new StreamReader(objStream);
                objStreamWriter = new StreamWriter(destinationFile);
                objStreamWriter.Write(objStreamReader.ReadToEnd());
            }
            finally
            {
                if (objStreamWriter != null) objStreamWriter.Close();
                if (objStreamReader != null) objStreamReader.Close();
                if (objStream != null) objStream.Close();
                if (response != null) response.Close();
            }
        }

        protected override void UnlockFile(string fileName)
        {
            //TODO:
        }

        protected override List<string> GetFilesList()
        {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(_inboxDirPath);
            request.Method = WebRequestMethods.Ftp.ListDirectory;

            // If username and password are provided, then credentials added to the request.
            if (!string.IsNullOrWhiteSpace(_userName) && !string.IsNullOrWhiteSpace(_password))
            {
                request.Credentials = new NetworkCredential(_userName, _password);
            }

            FtpWebResponse response = null;
            Stream responseStream = null;
            StreamReader reader = null;
            try
            {
                response = (FtpWebResponse)request.GetResponse();
                responseStream = response.GetResponseStream();
                reader = new StreamReader(responseStream);
                string fileContent = reader.ReadToEnd();

                return fileContent.Split(new string[] { Environment.NewLine, "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList<string>();
            }
            finally
            {
                if (reader != null) reader.Close();
                if (responseStream != null) responseStream.Close();
                if (response != null) response.Close();
            }
        }

        protected override bool ReadAndLockFile(string fileName, ref LPFileInfo lpFileInfo, LPFileReadMode lpFileReadMode)
        {
            //TODO: lock logic
            //TODO: handle known exceptions
            try
            {
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(string.Concat(_inboxDirPath, "/", fileName));
            // If username and password are provided, then credentials added to the request.
            if (!string.IsNullOrWhiteSpace(_userName) && !string.IsNullOrWhiteSpace(_password))
            {
                request.Credentials = new NetworkCredential(_userName, _password);
            }
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            {
                using (Stream stream = response.GetResponseStream())
                {
                    lpFileInfo.FileName = fileName;
                    if ((lpFileReadMode & LPFileReadMode.ReadFileBytes) != 0)
                    {
                        lpFileInfo.FileBytes = ReadAllBytes(stream);
                    }
                    if ((lpFileReadMode & LPFileReadMode.ReadAllLines) != 0)
                    {
                        lpFileInfo.AllLines = ReadAllLines(stream);
                    }
                    if ((lpFileReadMode & LPFileReadMode.ReadAllText) != 0)
                    {
                        lpFileInfo.AllText = ReadAllText(stream);
                    }
                    if ((lpFileReadMode & LPFileReadMode.ReadFileStream) != 0)
                    {
                        throw new Exception("'ReadFileStream' Read Mode is not supported for FTP Watcher.");
                    }
                }
            }
            }
            catch (WebException ex)
            {
                FtpWebResponse exResponse = (FtpWebResponse)ex.Response;
                switch (exResponse.StatusCode)
                {
                    case FtpStatusCode.DataAlreadyOpen:
                    case FtpStatusCode.OpeningData:
                    case FtpStatusCode.ActionNotTakenFileUnavailableOrBusy:
                    case FtpStatusCode.ActionNotTakenFileUnavailable:
                    case FtpStatusCode.ActionNotTakenFilenameNotAllowed:
                        return false;

                    default:
                        throw new Exception(string.Format("Problem in reading '{0}' file. Error : '{1}'", _inboxDirPath, ex.Message));
                }
            }


            return true;
        }
    
    }
}
