using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

using LP.WSC.DataContracts;
using System.ServiceModel.Web;
using LP.WSC.DataContracts.ParametersDataContracts;
using WCF.Validation.Engine;



namespace LP.WSC.DataContracts.ServicesContracts
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface IWCFWSCAPI : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        ServicesLoginData Connect(string UserName, string Password);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult LogOut(bool AllSessions);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult LogOutSession(string sessionId);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        LoginData Login(string loginID, string Password);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        CheckEmailResponse CheckEmail(string Email);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult SendResetPasswordEmail(string Email);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        ResponseResult ConfirmRegistrationEmail(string Email,string key);
        #region Register New User



        //[FaultContract(typeof(ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        //WSCMSISDNValidityResponse RegisteredInWSC(string MSISDN);

        [FaultContract(typeof(ValidationFault))]
        //     [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult SendLoginCode(string MSISDN, string IDNumber, string lang);

        [FaultContract(typeof(ValidationFault))]
        //  [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult ValidateLoginCode(string LoginCode, string MSISDN, string IDNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        RegisterResponse Register(string Email, string password, string lang);

        //[FaultContract(typeof(ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        //ResponseResult ReSendPasswordPin(string MSISDN, string IDNumber);

        //[FaultContract(typeof(ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        //ResponseResult RegisterNewUserAccountType2(string Email);







        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult SetPassword(string LoginCode, string MSISDN, string Password, string lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        ResponseResult ChangePassword(string newPassword, string oldPassword);

        [FaultContract(typeof(ValidationFault))]
        //   [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult UnRegister();

        [FaultContract(typeof(ValidationFault))]
        //     [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult NotifyDeActivation(string MSISDN);

        [FaultContract(typeof(ValidationFault))]
        //    [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult NotifyChangeNumber(string OldMSISDN, string NewMSISDN);



        #endregion


        //[FaultContract(typeof (ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        //booleanResult RegisterDeviceNotification(int RegId, string deviceId, string accessTaken);



        //[FaultContract(typeof(ValidationFault))]
        //[OperationContract]
        //[WebInvoke(Method = "Post", BodyStyle = WebMessageBodyStyle.Wrapped)]
        //RedemptionTypeResult RedeemPromoCode(string promocode, string lang);

        [FaultContract(typeof(ValidationFault))]
        //      [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        RedemptionTypeResult RedeemPromoCode(string promocode, string lang);

        [FaultContract(typeof(ValidationFault))]
        //   [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        InviteeDataResult GetAllInviteesMSISDN();


        [FaultContract(typeof(ValidationFault))]
        //   [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        InviterDataResult GetInviterData();


        [FaultContract(typeof(ValidationFault))]
        //     [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        RedemptionTypeCodeResult GetPromotionCode(string lang);




        [FaultContract(typeof(ValidationFault))]
        //    [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        booleanResult ResetPromoCodeRdemption();
    }


}
