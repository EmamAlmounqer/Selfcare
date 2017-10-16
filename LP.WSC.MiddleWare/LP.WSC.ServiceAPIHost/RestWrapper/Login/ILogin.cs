using LP.WSC.Micro.DataContact.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Login
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Login/V1")]
    public interface ILogin
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "LogOut?AllSessions={AllSessions}")]
        booleanResult LogOut(bool AllSessions);


        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
           UriTemplate = "Login?Email={Email}&Password={Password}&Lang={Lang}")]
        LoginData Login(string Email, string Password,string Lang);


        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
            UriTemplate = "SocialLogin?token={token}&socialMediaType={socialMediaType}&lang={lang}")]
        LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
            UriTemplate = "LogOutSession?sessionId={sessionId}")]
        booleanResult LogOutSession(string sessionId);


        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
         UriTemplate = "UnRegistr?Email={Email}&Password={Password}")]
        booleanResult UnRegistr(string Email, string Password);

    }
}