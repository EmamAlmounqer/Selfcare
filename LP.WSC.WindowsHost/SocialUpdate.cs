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
using LP.Core.Utilities.IO;
using SocialMediaProxy;
using LP.WSC.DataContracts;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using VMKSAWSCWindowsHost;
using System.Runtime.Remoting.Messaging;
using RestSharp;
using Newtonsoft.Json;

namespace LP.WSC.WindowsHost
{
    class SocialUpdate : LP.Core.Utilities.IO.FileSystemWatcherService
    {
        protected override string ServiceConfigurationName
        {

            get { return "SocialUpdateService"; }

        }

        protected override void Deinitialize()
        {

        }

        protected override void Initialize()
        {

        }

        protected override void OnBadFileException(BadFileException bfEx)
        {

        }

        protected override void OnFileAbortException(FileAbortException faEx)
        {

        }

        protected override void OnGenericException(Exception ex, string fileName)
        {

        }

        protected override bool PeriodicCheck()
        {
            try
            {
                using (WSCEntities db = new WSCEntities())
                {

                    var regLoginProviderList = db.RegistrationLoginProvider
                        .Include("RegistrationLoginProviderDetails")
                        .Where(x => x.Registration.IsActive).ToList();


                    foreach (var regLoginProviderItem in regLoginProviderList)
                    {
                        if (regLoginProviderItem != null && regLoginProviderItem.RegistrationLoginProviderDetails.Count != 0)
                        {
                            int maxID = regLoginProviderItem.RegistrationLoginProviderDetails.Max(det => det.Id);
                            var loginDetails = regLoginProviderItem.RegistrationLoginProviderDetails.SingleOrDefault(y => y.Id == maxID);

                            UserSocialProfile SocialLoginResult = new UserSocialProfile();

                            switch ((SocialMediaType)regLoginProviderItem.ProviderId)
                            {
                                case SocialMediaType.facebook:
                                    var provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.facebook);
                                    string AppID = provider.ApplicationId;
                                    string SecretID = provider.SecretId;

                                    SocialLoginResult = FaceBook.GetFaceBookUserData(loginDetails.Token, AppID, SecretID);
                                    break;
                                case SocialMediaType.google:

                                    var googleProvider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.google);
                                    SocialLoginResult = Google.GetGoogleUserInfo(loginDetails.Token, googleProvider.ApplicationId);
                                    break;
                            }

                            if (SocialLoginResult == null)
                            {
                                LogoutUser(db, regLoginProviderItem);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(SocialLoginResult.imagePath))
                                {
                                    if (loginDetails.AvatarURL.ToLower() != SocialLoginResult.imagePath.ToLower())
                                    {
                                        loginDetails.AvatarURL = SocialLoginResult.imagePath.ToLower();
                                        db.SaveChanges();
                                    }
                                }
                                if (!string.IsNullOrEmpty(SocialLoginResult.firstName))
                                {
                                    if (loginDetails.FirstName.ToLower() != SocialLoginResult.firstName.ToLower())
                                    {
                                        loginDetails.FirstName = SocialLoginResult.firstName;
                                        db.SaveChanges();
                                    }
                                }
                                if (!string.IsNullOrEmpty(SocialLoginResult.lastName))
                                {
                                    if (loginDetails.LastName.ToLower() != SocialLoginResult.lastName.ToLower())
                                    {
                                        loginDetails.LastName = SocialLoginResult.lastName;
                                        db.SaveChanges();
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
                return true;
            }
        }
        public class Connectobject
        {
            public string LoginID { get; set; }
        }
       
        private static void LogoutUser(WSCEntities db, RegistrationLoginProvider regLoginProviderItem)
        {
            
            PostEventData postEventData = new PostEventData();
            string RegId = (string)CallContext.GetData("RegId");
            string DeviceId = (string)CallContext.GetData("RegId");

            //-------------old Table---------------
            //var userSession = db.WSCAPISession.FirstOrDefault(z => z.APIValue == regLoginProviderItem.RegId.ToString() && z.APIKey == "RegId");

            //if (userSession != null)
            //{

            //    var SocialL = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == userSession.WSCAPISessionID);
            //    if (SocialL.APIValue == "True" && SocialL.APIKey == "IsSocialLogin")
            //    {
            //        string LoginId = string.Empty;
            //        LoginId= Connect();
            //        LogOut(LoginId, userSession);
                    
            //    }
            //}
            //-------------old Table---------------

            //------------New Table--------------
            var userSessionD= db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCSessionData.FirstOrDefault(y=>y.APIValue == regLoginProviderItem.RegId.ToString())!=null  && z.WSCSessionData.FirstOrDefault(x=>x.APIKey == "RegId")!=null);
            //var userSessionNew = db.WSCSession.FirstOrDefault(z => z.ID== userSessionD.SessionID);
            if (userSessionD != null)
            {

                var SocialL = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(z => z.WSCAPISessionID == userSessionD.WSCAPISessionID);
                if (SocialL.WSCSessionData.FirstOrDefault(x => x.APIValue == "True") != null && SocialL.WSCSessionData.FirstOrDefault(x => x.APIKey == "IsSocialLogin") != null)
                {
                    string LoginId = string.Empty;
                    LoginId = Connect();
                    LogOut(LoginId, userSessionD);

                }
            }


        }

        private static string Connect()
        {
            IRestResponse response = null;
            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["ConnectApiURL"], RestSharp.Method.GET);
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

        private static void LogOut(string LoginId, WSCSession WSCAPISession)
        {
            IRestResponse response = null;
            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["LogoutApiURL"], RestSharp.Method.GET);
            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            request.AddParameter("sessionId", WSCAPISession.WSCAPISessionID);
            request.AddHeader("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
            request.AddHeader("UserIP", "10.10.10.10");
            request.AddHeader("ChannelID", "Web");
            request.AddHeader("LoginId", LoginId);
            response = client.Execute(request);
  
        }

        protected override void ProcessFile(LPFileInfo lpFileInfo)
        {

        }
    }
}
