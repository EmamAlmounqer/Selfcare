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

        private static void LogoutUser(WSCEntities db, RegistrationLoginProvider regLoginProviderItem)
        {
            var userSession = db.WSCAPISession.FirstOrDefault(z => z.APIValue == regLoginProviderItem.RegId.ToString() && z.APIKey == "RegId");

            if (userSession != null)
            {
                var SocialL = db.WSCAPISession.FirstOrDefault(z => z.WSCAPISessionID == userSession.WSCAPISessionID);
                if ( SocialL.APIValue == "True" && SocialL.APIKey == "IsSocialLogin")
                {
                    ConnectService.ServicesLoginData serviceLoginResponse = null;
                    using (ConnectService.SCConnectClient client = new ConnectService.SCConnectClient())
                    {
                        using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                        {
#pragma warning disable CS0618 // Type or member is obsolete
                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", ConfigurationSettings.AppSettings["SecTokn"]);
#pragma warning restore CS0618 // Type or member is obsolete
                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
#pragma warning disable CS0618 // Type or member is obsolete
                            serviceLoginResponse = client.Connect(ConfigurationSettings.AppSettings["usernameconnect"], ConfigurationSettings.AppSettings["passwordconnect"]);
#pragma warning disable CS0618 // Type or member is obsolete
#pragma warning restore CS0618 // Type or member is obsolete


                        }
#pragma warning restore CS0618 // Type or member is obsolete
                    }

                    using (LoginService.SCLoginClient service = new LoginService.SCLoginClient())
                    {
                        using (OperationContextScope scop = new OperationContextScope(service.InnerChannel))
                        {
#pragma warning disable CS0618 // Type or member is obsolete
                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", ConfigurationSettings.AppSettings["SecTokn"]);
#pragma warning restore CS0618 // Type or member is obsolete
                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", serviceLoginResponse.LoginID);
                            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "UserIP");
                            service.LogOutSession(userSession.WSCAPISessionID);
                        }
                    }
                }
            }
        }

        protected override void ProcessFile(LPFileInfo lpFileInfo)
        {

        }
    }
}
