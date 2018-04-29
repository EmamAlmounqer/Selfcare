using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.PasswordManagement
{
    [ServiceContract]
    public interface ISCPasswordManagement
    {
        [OperationContract]
        booleanResult ChangePassword(string newPassword, string oldPassword);
        [OperationContract]
        booleanResult SendResetPasswordEmail(string email);
        [OperationContract]
        booleanResult SetPassword(string email, string code, string newPassword, string lang);
        [OperationContract]
        booleanResult VerifyPassword(string Password);
        [OperationContract]
        booleanResult ValidateVerificationCode(string code, string email);
        [OperationContract]
        booleanResult SendVerificationCode(string email);
        [OperationContract]
        booleanResult SendVerificationCodeForVVIPCustomer(string email);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Password/V1")]
    public interface IPasswordMGMT
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ChangePassword?newPassword={newPassword}&oldPassword={oldPassword}")]
        booleanResult ChangePassword(string newPassword, string oldPassword);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
           UriTemplate = "SendResetPasswordEmail?email={email}")]
        booleanResult SendResetPasswordEmail(string email);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "SetPassword?email={email}&code={code}&newPassword={newPassword}&lang={lang}")]
        booleanResult SetPassword(string email, string code, string newPassword, string lang);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "VerifyPassword?Password={Password}")]
        booleanResult VerifyPassword(string Password);


        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "ValidateVerificationCode?code={code}&email={email}")]
        booleanResult ValidateVerificationCode(string code, string email);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "SendVerificationCode?email={email}")]
        booleanResult SendVerificationCode(string email);

        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        UriTemplate = "SendVerificationCodeForVVIPCustomer?email={email}")]
        booleanResult SendVerificationCodeForVVIPCustomer(string email);



    }
}
