
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.Login;
using System.Runtime.Serialization;
using System.ServiceModel.Activation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Login
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _Login : ILogin
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ILogin";

        private Service<ISCLogin> service;
        public _Login()
        {
            service = new Service<ISCLogin>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public booleanResult LogOut(bool AllSessions)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.LogOut(AllSessions);
            });
            return returnData;
        }

        public booleanResult LogOutSession(string sessionId)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.LogOutSession(sessionId);
            });
            return returnData;
        }

        public LoginData Login(string Email, string Password, string Lang)
        {
            LoginData returnData = null;
            service.Use(client =>
            {
                returnData = client.Login(Email, Password, Lang);
            });

            return returnData;
        }

        public LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang)
        {
            LoginData returnData = null;
            service.Use(client =>
            {
                returnData = client.SocialLogin(token, socialMediaType, lang);
            });

            return returnData;
        }

        public booleanResult UnRegistr(string Email,string Password)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UnRegistr(Email,Password);
            });

            return returnData;
        }

    }
}