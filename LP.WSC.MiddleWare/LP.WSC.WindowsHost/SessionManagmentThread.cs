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

        protected override bool PeriodicCheck()
        {
            PostEventData postEventData = new PostEventData();
            try
            {
                //ConnectService.ServicesLoginData serviceLoginResponse = null;
                //LoginService.booleanResult response = null;
                string LoginID = string.Empty;

                using (HttpClient httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    httpClient.DefaultRequestHeaders.Add("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
                    httpClient.DefaultRequestHeaders.Add("UserIP", "UserIP");
                    HttpResponseMessage connectResponse = httpClient.GetAsync(ConfigurationManager.AppSettings["ConnectApiURL"] + "?UserName=" + ConfigurationManager.AppSettings["usernameconnect"] + "&Password=" + ConfigurationManager.AppSettings["passwordconnect"]).Result;
                    connectResponse.EnsureSuccessStatusCode();
                    if (connectResponse.IsSuccessStatusCode)
                    {
                        var result = connectResponse.Content.ReadAsStringAsync().Result;
                        JObject jObject = JObject.Parse(result);
                        LoginID = (string)jObject.SelectToken("LoginID");
                        httpClient.DefaultRequestHeaders.Add("LoginId", LoginID);
                    }

                }
                //                using (ConnectService.SCConnectClient client = new ConnectService.SCConnectClient())
                //                {
                //                    using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                //                    {
                //#pragma warning disable CS0618 // Type or member is obsolete
                //                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", ConfigurationSettings.AppSettings["SecTokn"]);
                //#pragma warning restore CS0618 // Type or member is obsolete
                //                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
                //#pragma warning disable CS0618 // Type or member is obsolete
                //                        serviceLoginResponse = client.Connect(ConfigurationSettings.AppSettings["usernameconnect"], ConfigurationSettings.AppSettings["passwordconnect"]);
                //#pragma warning disable CS0618 // Type or member is obsolete
                //#pragma warning restore CS0618 // Type or member is obsolete
                //                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", serviceLoginResponse.LoginID);
                //#pragma warning restore CS0618 // Type or member is obsolete
                //                    }
                //                }
                // DebugMode();
                using (WSCEntities db = new WSCEntities())
                {
                    var session = db.WSCAPISession.Where(z => (z.APIKey == "IsConnected" || z.APIKey == "ReleaseBlockedTime")).ToList();
                    var channelsObj = db.SCChannels;
                    foreach (var se in session)
                    {
                        if (db.WSCAPISession != null)
                        {
                            string DeviceId = string.Empty;
                            string RegId = string.Empty;
                            DeviceId = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID && z.APIKey == "DeviceID")?.APIValue;
                            RegId = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID && z.APIKey == "RegId")?.APIValue;
                            var userSessions_Channels = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == se.WSCAPISessionID && z.APIKey == "ChannelID");
                            if (userSessions_Channels == null)
                            {

                                using (HttpClient httpClient = new HttpClient())
                                {
                                    httpClient.BaseAddress = new Uri(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
                                    httpClient.DefaultRequestHeaders.Accept.Clear();
                                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                                    httpClient.DefaultRequestHeaders.Add("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
                                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginID);
                                    httpClient.DefaultRequestHeaders.Add("UserIP", "UserIP");
                                    HttpResponseMessage LogoutResponse = httpClient.PostAsJsonAsync(ConfigurationManager.AppSettings["LogoutApiURL"] + "?sessionId=" + se.WSCAPISessionID, postEventData).Result;
                                    LogoutResponse.EnsureSuccessStatusCode();
                                    if (LogoutResponse.IsSuccessStatusCode)
                                    {
                                        if (!string.IsNullOrEmpty(DeviceId) && !string.IsNullOrEmpty(RegId))
                                        {
                                            Core.Utilites.CommonUtilites.UpdateNotification(Convert.ToInt32(RegId), DeviceId, "LogOut");
                                        }
                                    }

                                }
                                //                                using (LoginService.SCLoginClient service = new LoginService.SCLoginClient())
                                //                                {
                                //                                    using (OperationContextScope scop = new OperationContextScope(service.InnerChannel))
                                //                                    {
                                //#pragma warning disable CS0618 // Type or member is obsolete
                                //                                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", ConfigurationSettings.AppSettings["SecTokn"]);
                                //#pragma warning restore CS0618 // Type or member is obsolete
                                //                                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", serviceLoginResponse.LoginID);
                                //                                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
                                //                                        response = service.LogOutSession(se.WSCAPISessionID);
                                //                                        if (response.Response.IsSuccess)
                                //                                        {
                                //                                            if (!string.IsNullOrEmpty(DeviceId) && !string.IsNullOrEmpty(RegId))
                                //                                            {
                                //                                                Core.Utilites.CommonUtilites.UpdateNotification(Convert.ToInt32(RegId), DeviceId, "LogOut");
                                //                                            }
                                //                                        }
                                //                                    }
                                //                                }
                            }
                            else
                            {
                                var channel = channelsObj.Where(z => z.ID.Trim().ToLower() == userSessions_Channels.APIValue.Trim().ToLower()).FirstOrDefault();



                                if (se.CreationDate.Value.AddMinutes(Convert.ToInt32(channel.LoginIDTimeOut)) < DateTime.Now)
                                {
                                    using (HttpClient httpClient = new HttpClient())
                                    {
                                        httpClient.BaseAddress = new Uri(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
                                        httpClient.DefaultRequestHeaders.Accept.Clear();
                                        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                                        httpClient.DefaultRequestHeaders.Add("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
                                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginID);
                                        httpClient.DefaultRequestHeaders.Add("UserIP", "UserIP");
                                        HttpResponseMessage LogoutResponse = httpClient.PostAsJsonAsync(ConfigurationManager.AppSettings["LogoutApiURL"] + "?sessionId=" + se.WSCAPISessionID, postEventData).Result;
                                        LogoutResponse.EnsureSuccessStatusCode();
                                        if (LogoutResponse.IsSuccessStatusCode)
                                        {
                                            if (!string.IsNullOrEmpty(DeviceId) && !string.IsNullOrEmpty(RegId))
                                            {
                                                Core.Utilites.CommonUtilites.UpdateNotification(Convert.ToInt32(RegId), DeviceId, "LogOut");
                                            }
                                        }

                                    }

                                    //                                    using (LoginService.SCLoginClient service = new LoginService.SCLoginClient())
                                    //                                    {
                                    //                                        using (OperationContextScope scop = new OperationContextScope(service.InnerChannel))
                                    //                                        {
                                    //#pragma warning disable CS0618 // Type or member is obsolete
                                    //                                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", ConfigurationSettings.AppSettings["SecTokn"]);
                                    //#pragma warning restore CS0618 // Type or member is obsolete
                                    //                                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", serviceLoginResponse.LoginID);
                                    //                                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
                                    //                                            response = service.LogOutSession(se.WSCAPISessionID);
                                    //                                            if (response.Response.IsSuccess)
                                    //                                            {
                                    //                                                if (!string.IsNullOrEmpty(DeviceId) && !string.IsNullOrEmpty(RegId))
                                    //                                                {
                                    //                                                    Core.Utilites.CommonUtilites.UpdateNotification(Convert.ToInt32(RegId), DeviceId, "LogOut");
                                    //                                                }
                                    //                                            }
                                    //                                        }
                                    //                                    }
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
