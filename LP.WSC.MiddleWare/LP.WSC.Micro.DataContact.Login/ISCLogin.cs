using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.Login
{
    [ServiceContract]
  public  interface ISCLogin
    {
        [OperationContract]
        booleanResult LogOut(bool AllSessions);

        [OperationContract]
        LoginData Login(string Email, string Password, string Lang);

        [OperationContract]
        LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang);

        [OperationContract]
        booleanResult LogOutSession(string sessionId);

        [OperationContract]
        booleanResult UnRegistr(string Email,string Password);

        [OperationContract]
        LoginData LoginByDeviceID(string password);

        [OperationContract]
        GetEmailByTokenResponse GetEmailByToken(string token, SocialMediaType socialMediaType);
    }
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
        LoginData Login(string Email, string Password, string Lang);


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

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "LoginByDeviceID?password={password}")]
        LoginData LoginByDeviceID(string password);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "GetEmailByToken?token={token}&socialMediaType={socialMediaType}")]
        GetEmailByTokenResponse GetEmailByToken(string token, SocialMediaType socialMediaType);

    }
}
