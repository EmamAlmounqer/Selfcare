using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.PasswordManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.PasswordManagment
{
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

    }
}