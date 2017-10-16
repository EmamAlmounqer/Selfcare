using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.Text;

using LP.WSC.DataContracts;
using System.ServiceModel.Web;
using WCF.Validation.Engine;



namespace LP.WSC.DataContracts.ServicesContracts.Restful
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.


    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface IWCFRESTWSCAPI : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract()]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Connect?UserName={UserName}&Password={Password}")]
        ServicesLoginData Connect(string UserName, string Password);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "LogOut?AllSessions={AllSessions}")]
        booleanResult LogOut(bool AllSessions);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
            UriTemplate = "Login?Email={Email}&Password={Password}")]
        LoginData Login(string Email, string Password);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
            UriTemplate = "SocialLogin?token={token}&socialMediaType={socialMediaType}&lang={lang}")]
        LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
            UriTemplate = "CheckEmail?Email={Email}")]
        CheckEmailResponse CheckEmail(string Email);



        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
            UriTemplate = "SendResetPasswordEmail?Email={Email}")]
        booleanResult SendResetPasswordEmail(string Email);

        //      [FaultContract(typeof(ValidationFault))]
        ////      [OperationContract]
        //      [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        //          UriTemplate = "SendLoginCode?MSISDN={MSISDN}&IDNumber={IDNumber}&lang={lang}")]
        booleanResult SendLoginCode(string MSISDN, string IDNumber, string lang);

     //   [FaultContract(typeof(ValidationFault))]
     ////   [OperationContract]
     //   [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
     //       UriTemplate = "ValidateLoginCode?LoginCode={LoginCode}&MSISDN={MSISDN}&IDNumber={IDNumber}")]
        booleanResult ValidateLoginCode(string LoginCode, string MSISDN, string IDNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
            UriTemplate = "Register?Email={Email}&password={password}&lang={lang}")]
        RegisterResponse Register(string Email ,string password, string lang);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
               UriTemplate = "ConfirmRegistrationEmail?Email={Email}&key={key}")]
        ResponseResult ConfirmRegistrationEmail(string Email, string key);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "SetPassword?Email={Email}&Code={Code}&newPassword={newPassword}&lang={lang}")]
        booleanResult SetPassword(string Email, string Code, string newPassword, string lang);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
             UriTemplate = "ChangePassword?newPassword={newPassword}&oldPassword={oldPassword}")]
        ResponseResult ChangePassword(string newPassword, string oldPassword);

    //    [FaultContract(typeof(ValidationFault))]
    ////    [OperationContract]
    //    [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
    //         UriTemplate = "UnRegister")]
        booleanResult UnRegister();

        //[FaultContract(typeof (ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        //    UriTemplate = "RegisterDeviceNotification?RegId={RegId}&deviceId={deviceId}&accessTaken={accessTaken}")]
        //booleanResult RegisterDeviceNotification(int RegId, string deviceId, string accessTaken);




        //[FaultContract(typeof(ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "Get", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
        //   UriTemplate = "RedeemPromoCode?promocode={promocode}&lang={lang}")]
        //RedemptionTypeResult RedeemPromoCode(string promocode, string lang);


   //     [FaultContract(typeof(ValidationFault))]
   ////     [OperationContract]
   //     [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
   //        UriTemplate = "GetAllInviteesMSISDN")]
        InviteeDataResult GetAllInviteesMSISDN();


     //   [FaultContract(typeof(ValidationFault))]
     ////   [OperationContract]
     //   [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
     //     UriTemplate = "GetInviterData")]
        InviterDataResult GetInviterData();


    //    [FaultContract(typeof(ValidationFault))]
    ////    [OperationContract]
    //    [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
   //     UriTemplate = "GetPromotionCode?lang={lang}")]
        RedemptionTypeCodeResult GetPromotionCode(string lang);

  //      [FaultContract(typeof(ValidationFault))]
  ////      [OperationContract]
  //      [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
  //      UriTemplate = "RedeemPromoCode?promocode={promocode}&lang={lang}")]
        RedemptionTypeResult RedeemPromoCode(string promocode, string lang);

    //    [FaultContract(typeof(ValidationFault))]
    ////    [OperationContract]
    //    [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare,
    //    UriTemplate = "ResetPromoCodeRdemption")]
        booleanResult ResetPromoCodeRdemption();


    }

    //[ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/v3")]
    //public interface IWCFRESTWSCAPIv3 : IWCFRESTWSCAPI
    //{

    //    new ServicesLoginData Connect(string UserName, string Password);

    //    [FaultContract(typeof(ValidationFault))]
    //    [OperationContract]
    //    [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Connect?UserName={UserName}&Password={Password}&temp={temp}")]
    //    ServicesLoginData ConnectV3(string UserName, string Password, string temp);
    //}
}
