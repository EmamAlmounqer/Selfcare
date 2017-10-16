
using System;
using LP.WSC.DataContracts;
using LP.WSC.DataContracts.ServicesContracts;
using WCF.Validation.Engine;

namespace SCAPI
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "WSCAPI" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select WSCAPI.svc or WSCAPI.svc.cs at the Solution Explorer and start debugging.
    public class WSCAPI : LP.WSC.DataContracts.ServicesContracts.IWCFWSCAPI
    {
        private const string SERVICE_ENDPOINT = "ServiceEndpoint";
        private Service<IWCFWSCAPI> service;
        public WSCAPI()
        {
            service = new Service<IWCFWSCAPI>();
        }


        public ServicesLoginData Connect(string UserName, string Password)
        {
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

        public booleanResult LogOutSession(string sessionId)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.LogOutSession(sessionId);
            });
            return returnData;
        }

        public LoginData Login(string loginID, string Password)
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

        //public ResponseResult ReSendPasswordPin(string MSISDN, string IDNumber)
        //{
        //    ResponseResult returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.ReSendPasswordPin(MSISDN, IDNumber);
        //    });

        //    return returnData;

        //}

        //public ResponseResult RegisterNewUserAccountType2(string Email)
        //{
        //    ResponseResult returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.RegisterNewUserAccountType2(Email);
        //    });

        //    return returnData;

        //}




        //public WSCMSISDNValidityResponse RegisteredInWSC(string MSISDN)
        //{
        //    WSCMSISDNValidityResponse returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.RegisteredInWSC(MSISDN);
        //    });

        //    return returnData;
        //}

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

        public booleanResult NotifyDeActivation(string MSISDN)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.NotifyDeActivation(MSISDN);
            });

            return returnData;
        }

        public booleanResult NotifyChangeNumber(string OldMSISDN, string NewMSISDN)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.NotifyChangeNumber(OldMSISDN, NewMSISDN);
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


        public RedemptionTypeResult RedeemPromoCode(string promocode, string lang)
        {
            RedemptionTypeResult returnData = null;
            service.Use(client =>
            {
                returnData = client.RedeemPromoCode(promocode, lang);
            });

            return returnData;
        }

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
}
