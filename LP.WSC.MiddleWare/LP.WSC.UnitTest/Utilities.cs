using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.ServiceModel;
using System.ServiceModel.Channels;
using LP.WSC.UnitTest.MicroServices;

namespace LP.WSC.UnitTest.MicroServices
{
    public class LoginResponse
    {
        public UT_Connect_V1.ServicesLoginData serviceLoginResponse { get; set; }
        public UT_Login_V1.LoginData LoginDataResponse { get; set; }

    }


    public static class LoginUtil
    {
        public static LoginResponse TryLogin()
        {
            LoginResponse loginDataobj = new LoginResponse();
            UT_Connect_V1.ServicesLoginData serviceLoginResponse = null;
            UT_Login_V1.LoginData LoginResponse = null;

            using (UT_Connect_V1.SCConnectClient client = new UT_Connect_V1.SCConnectClient())
            {

                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel)) 
                {
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", "Abc123");
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", "cb52c1fd-eea4-4c33-b70e-0099889988554");
                    serviceLoginResponse = client.Connect("WSCDXB", "Pass$T@PP");
                }
            }
            using (UT_Login_V1.SCLoginClient client = new UT_Login_V1.SCLoginClient())
            {
                using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                {
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", "Abc123");
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", "cb52c1fd-eea4-4c33-b70e-0099889988554");
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", serviceLoginResponse.LoginID);
                    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", "10.10.10.10");
                    LoginResponse = client.Login("khamiess@leading-point.com", "Abc12345", "");
                }

                loginDataobj.LoginDataResponse = LoginResponse;
                loginDataobj.serviceLoginResponse = serviceLoginResponse;

                return loginDataobj;
            }
        }
    }

    public class ConnectDataLogin
    {
        private LoginResponse _LoginData;
        public LoginResponse LoginData
        {
            get
            {
                if (_LoginData == null)
                    _LoginData = LoginUtil.TryLogin();

                return _LoginData;
            }
        }

        public string SecToken
        {
            get { return System.Configuration.ConfigurationSettings.AppSettings["SecTokn"]; }
        }

        public string UserIP
        {
            get { return System.Configuration.ConfigurationSettings.AppSettings["UserIP"]; }
        }
        public string VirginDeviceId
        {
            get { return System.Configuration.ConfigurationSettings.AppSettings["Virgin-Device-Id"]; }
        }

        public void ConnectData()
        {
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecToken);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginData.serviceLoginResponse.LoginID);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", VirginDeviceId);
            System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionID", LoginData.LoginDataResponse.SessionID);
        }
    }
}
