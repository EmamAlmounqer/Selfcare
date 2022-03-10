
using System.ServiceModel.Activation;
using LP.WSC.DataContracts.ServicesContracts.Restful;
using LP.WSC.DataContracts.ServicesContracts;
using LP.WSC.DataContracts;
using System.ComponentModel.DataAnnotations;
using WCF.Validation.Engine;
using LP.WSC.DataContracts.ParametersDataContracts;
using System;
using System.ServiceModel.Web;
using System.ServiceModel;
using System.ComponentModel;

namespace SCAPI.Rest
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class WSCAPI : IWCFRESTWSCAPI
    {
        private const string SERVICE_ENDPOINT = "ServiceEndpoint";

        private Service<IWCFWSCAPI> service;
        public WSCAPI()
        {
            service = new Service<IWCFWSCAPI>();
        }

        public virtual ServicesLoginData Connect(string UserName, string Password)
        {
            ConnectMethodParam ParamData = new ConnectMethodParam() { Password = Password, UserName = UserName };
            ServicesLoginData returnData = null;

            service.Use(client =>
            {
                returnData = client.Connect(UserName, Password);
            });

            return returnData;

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

        public LoginData Login([Required(ErrorMessage = "E-mail is required")]string loginID, [Required(ErrorMessage = "E-mail is required")] string Password)
        {
            LoginData returnData = null;
            service.Use(client =>
            {
                returnData = client.Login(loginID, Password);
            });

            return returnData;
        }

        public booleanResult SendLoginCode(string MSISDN, string IDNumber, string lang)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SendLoginCode(MSISDN, IDNumber, lang);
            });
            return returnData;

        }

        public booleanResult ValidateLoginCode(string LoginCode, string MSISDN, string IDNumber)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ValidateLoginCode(LoginCode, MSISDN, IDNumber);
            });

            return returnData;

        }

        public RegisterResponse Register(string Email, string password, string lang)
        {

            RegisterResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.Register(Email, password, lang);
            });

            return returnData;

        }





        public booleanResult SetPassword(string LoginCode, string MSISDN, string Password, string lang)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SetPassword(LoginCode, MSISDN, Password, lang);
            });

            return returnData;
        }

        public ResponseResult ChangePassword(string newPassword, string oldPassword)
        {
            ResponseResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ChangePassword(newPassword, oldPassword);
            });

            return returnData;
        }

        public booleanResult UnRegister()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UnRegister();
            });

            return returnData;
        }


        public ModelState ModelState { get; set; }


        //public booleanResult RegisterDeviceNotification(int RegId, string deviceId, string accessTaken)
        //{
        //    booleanResult returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.RegisterDeviceNotification(RegId, deviceId, accessTaken);
        //    });

        //    return returnData;
        //}


        //public RedemptionTypeResult RedeemPromoCode(string promocode,string lang)
        //{
        //    RedemptionTypeResult returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.RedeemPromoCode(promocode,lang);
        //    });

        //    return returnData;
        //}

        public InviteeDataResult GetAllInviteesMSISDN()
        {
            InviteeDataResult returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAllInviteesMSISDN();
            });

            return returnData;
        }

        public InviterDataResult GetInviterData()
        {
            InviterDataResult returnData = null;
            service.Use(client =>
            {
                returnData = client.GetInviterData();
            });

            return returnData;
        }

        public RedemptionTypeCodeResult GetPromotionCode(string lang)
        {
            RedemptionTypeCodeResult returnData = null;
            service.Use(client =>
            {
                returnData = client.GetPromotionCode(lang);
            });

            return returnData;
        }





        public RedemptionTypeResult RedeemPromoCode(string promocode, string lang)
        {
            RedemptionTypeResult returnData = null;
            service.Use(client =>
            {
                returnData = client.RedeemPromoCode(promocode, lang);
            });

            return returnData;
        }

        public booleanResult ResetPromoCodeRdemption()
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ResetPromoCodeRdemption();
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

        public ResponseResult ConfirmRegistrationEmail(string Email, string key)
        {
            ResponseResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmRegistrationEmail(Email, key);
            });

            return returnData;
        }

        public CheckEmailResponse CheckEmail(string Email)
        {
            CheckEmailResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.CheckEmail(Email);
            });

            return returnData;
        }

        public booleanResult SendResetPasswordEmail(string Email)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SendResetPasswordEmail(Email);
            });

            return returnData;
        }
    }
    //[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    //public class WSCAPIv2 : WSCAPI, IWCFRESTWSCAPIv3
    //{
    //    [Description("Overrided with New Version Of ConnectV3 API")]
    //    [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, UriTemplate = "Connect")]
    //    public override ServicesLoginData Connect(string UserName, string Password)
    //    {
    //        //   ConnectMethodParam ParamData = new ConnectMethodParam() { Password = Password, UserName = UserName };
    //        ServicesLoginData returnData = new ServicesLoginData() { LoginID = "d", Response = new ResponseResult() { Code = 1 } };


    //        return returnData;

    //    }

    //    public ServicesLoginData ConnectV3(string UserName, string Password, string temp)
    //    {
    //        ServicesLoginData returnData = new ServicesLoginData() { LoginID = "d", Response = new ResponseResult() { Code =21 } };


    //        return returnData;
    //    }
    //}

}
