using LP.Core.Utilities.Logging;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.ServiceModel;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using VMKSAWSCWindowsHost;
using RestSharp;
using Newtonsoft.Json;

namespace LP.WSC.WindowsHost
{
    public class SessionManagmentThread : LP.Core.Utilities.IO.FileSystemWatcherService
    {
        private readonly string SessionTimeOut = ConfigurationManager.AppSettings.Get("SessionTimeOut");

        protected override string ServiceConfigurationName
        {
            get { return "SessionManagmentThreadService"; }
        }

        protected override void Initialize()
        {

        }

        protected override void Deinitialize()
        {

        }

        protected override void ProcessFile(LP.Core.Utilities.IO.LPFileInfo lpFileInfo)
        {

        }

        public class Connectobject
        {
            public string LoginID { get; set; }
        }

        protected override bool PeriodicCheck()
        {
            PostEventData postEventData = new PostEventData();
            //-------------Old Table 
            //try
            //{
            //    string LoginId = string.Empty;
            //    LoginId = Connect();
            //    using (WSCEntities db = new WSCEntities())
            //    {
            //        var session = db.WSCAPISession.Where(z => (z.APIKey == "IsConnected" || z.APIKey == "ReleaseBlockedTime")).ToList();
            //        var channelsObj = db.SCChannels;
            //        foreach (var se in session)
            //        {
            //            if (db.WSCAPISession != null)
            //            {
            //                string DeviceId = string.Empty;
            //                string RegId = string.Empty;
            //                DeviceId = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID && z.APIKey == "DeviceID")?.APIValue;
            //                RegId = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID && z.APIKey == "RegId")?.APIValue;
            //                var userSessions_Channels = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID && z.APIKey == "ChannelID");
            //                if (userSessions_Channels == null)
            //                {

            //                    LogOut(DeviceId, RegId, LoginId, se);
            //                }
            //                else
            //                {
            //                    var channel = channelsObj.Where(z => z.ID.Trim().ToLower() == userSessions_Channels.APIValue.Trim().ToLower()).FirstOrDefault();
            //                    if (se.CreationDate.Value.AddMinutes(Convert.ToInt32(channel.LoginIDTimeOut)) < DateTime.Now)
            //                    {
            //                        LogOut(DeviceId, RegId, LoginId, se);
            //                    }
            //                }
            //            }
            //        }
            //        return true;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    LPLogger.Error(ex);
            //    return true;
            //}
            //-------------
            //-------------New Table 
            try
            {
                string LoginId = string.Empty;
                LoginId = Connect();
               
                using (WSCEntities db = new WSCEntities())
                {
                    var session = db.WSCSession/*.Include("WSCSessionData")*/.Where(z => (z.WSCSessionData.FirstOrDefault(x=>x.APIKey == "IsConnected")!=null || z.WSCSessionData.FirstOrDefault(x=>x.APIKey == "ReleaseBlockedTime")!=null )).ToList();
                    var channelsObj = db.SCChannels;
                    foreach (var se in session)
                    {
                        if (db.WSCSession != null)
                        {
                            string DeviceId = string.Empty;
                            string RegId = string.Empty;
                            DeviceId = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID).WSCSessionData.FirstOrDefault(x => x.APIKey == "DeviceID").APIValue;
                            RegId = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID).WSCSessionData.FirstOrDefault(x => x.APIKey == "RegId").APIValue;
                            
                            var userSessions_Channels = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID).WSCSessionData.FirstOrDefault(x => x.APIKey == "ChannelID");
                            if (userSessions_Channels == null)
                            {

                                LogOut(DeviceId, RegId, LoginId, se);
                            }
                            else
                            {
                                var channel = channelsObj.Where(z => z.ID.Trim().ToLower() == userSessions_Channels.APIValue.Trim().ToLower()).FirstOrDefault();
                                if (se.CreationDate.Value.AddMinutes(Convert.ToInt32(channel.LoginIDTimeOut)) < DateTime.Now)
                                {
                                    LogOut(DeviceId, RegId, LoginId, se);
                                }
                            }
                        }
                    }
                    return true;
                }
               
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }
        }

        private string Connect()
        {
            IRestResponse response = null;
            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConnectApiURL"], Method.GET);
            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            request.AddHeader("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
            request.AddHeader("UserIP", "10.10.10.10");
            request.AddHeader("ChannelID", "Web");
            request.AddParameter("UserName", ConfigurationManager.AppSettings["usernameconnect"]);
            request.AddParameter("Password", ConfigurationManager.AppSettings["passwordconnect"]);
            response = client.Execute(request);
            Connectobject connectobject = JsonConvert.DeserializeObject<Connectobject>(response.Content);
            if (response.IsSuccessful)
            {
                return connectobject.LoginID;
            }
            return string.Empty;
        }

        private void LogOut(string DeviceId, string RegId, string LoginId, WSCSession WSCAPISession)
        {
            IRestResponse response = null;
            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["LogoutApiURL"], Method.GET);
            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            request.AddHeader("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
            request.AddHeader("UserIP", "10.10.10.10");
            request.AddHeader("ChannelID", "Web");
            request.AddHeader("LoginId", LoginId);
            request.AddParameter("sessionId", WSCAPISession.WSCAPISessionID);
            response = client.Execute(request);
            if (response.IsSuccessful)
            {
                if (!string.IsNullOrEmpty(DeviceId) && !string.IsNullOrEmpty(RegId))
                {
                    Core.Utilites.CommonUtilites.UpdateNotification(Convert.ToInt32(RegId), DeviceId, "LogOut");
                }
            }

        }

        [Conditional("DEBUG_SERVICE")]
        private static void DebugMode()
        {
            Debugger.Break();
        }
        protected override void OnBadFileException(LP.Core.Utilities.IO.BadFileException bfEx)
        {

        }

        protected override void OnFileAbortException(LP.Core.Utilities.IO.FileAbortException faEx)
        {

        }

        protected override void OnGenericException(Exception ex, string fileName)
        {
            //after exception method
        }
    }
}
