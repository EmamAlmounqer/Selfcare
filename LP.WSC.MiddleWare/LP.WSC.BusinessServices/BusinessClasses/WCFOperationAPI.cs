using System;
using System.Web;
using System.Configuration;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Globalization;
using System.Xml;
using LP.WSC.BusinessLogic.Modules;
using LP.WSC.BusinessLogic.Modules.SecurityManagement;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.DataContracts;
using LP.WSC.BusinessLogic.Modules.CustomerDetails;
using LP.WSC.DataAccess;
using WCF.Validation.Engine;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.VMNobillAPIs;
using LP.WSC.BusinessLogic.Modules.Nobill;
using System.Collections.Generic;
using System.Runtime.InteropServices;


namespace LP.WSC.BusinessServices.BusinessClasses
{
    public class WCFOperationAPI : OperationBase
    {
        //private const string PIPE_SEPARATOR = "|";
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        //private const string CODE = "Code: ";
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE").Trim();
        private int LoginCodeExpiryTime = Convert.ToInt32(ConfigurationManager.AppSettings["LoginCodeExpiryTime"].Trim());
        //private double PIN_EXPIRY_TIME_IN_MINUTES =
        //    Convert.ToDouble(ConfigurationManager.AppSettings["PIN_EXPIRY_TIME_IN_MINUTES"]);

        //private double PIN_EXPIRY_TIME_IN_MINUTES_2 =
        //    Convert.ToDouble(ConfigurationManager.AppSettings["PIN_EXPIRY_TIME_IN_MINUTES_2"]);

        //private const int CREDIT_PASSWORD_VALID_LENGTH = 4;


        private int BlockingDuration_in_min = int.Parse(ConfigurationManager.AppSettings["BlockingDuration_in_min"] ?? "15");
        private string Registeration_PrepaidCutomerService = ConfigurationManager.AppSettings["Registeration_PrepaidCutomerService"].ToString();
        private string Registeration_PostpaidCutomerService = ConfigurationManager.AppSettings["Registeration_PostpaidCutomerService"].ToString();
        private string Registeration_CutomerServiceExceptionEmail = ConfigurationManager.AppSettings["Registeration_CutomerServiceExceptionEmail"].ToString();
        //private string SelfCareWSUserName = ConfigurationManager.AppSettings["SelfCareWSUserName"];
        //private string SelfCareWSUserPassword = ConfigurationManager.AppSettings["SelfCareWSPassword"];

        //    private string SR = ConfigurationManager.AppSettings["SR"];

        //private const int USER_ID_LENGTH = 10; // Change it to 8 for Oman numbers
        //private const int SECONDS_MULTIPLIER = 60;
        //private const string SPACE = " ";
        //private const int PASSWORD_MIN_LENGTH = 6;
        //private const int PASSWORD_MAX_LENGTH = 14;
        //private const int VOUCHER_PIN_MIN_LENGTH = 9;
        //private const int VOUCHER_PIN_MAX_LENGTH = 18;
        private int DESCRIPTION_LENGTH = 500;
        //private const int DEST_PHONE_LENGTH = 8;
        //private const int REFILL_PIN_LENGTH = 4;

        private enum IDNumberResultStatus
        {
            SUCCESS = 0,
            ID_IS_NOT_MATCHED = 1,
            CIVIL_ID_IS_NOT_ATCHING = 2,
            UNKNOWN_ERROR = 3,
            UNKNOWN_ERROR1 = 4,
        }
        private ResponseResult Result;
        private ValidationMsg validationMsg;

        internal WCFOperationAPI(ModelState ModelState)
            : base(ModelState)
        {

            Result = new ResponseResult();
            validationMsg = new ValidationMsg();

        }

        internal static string GetIpAddress()
        {
            var props = OperationContext.Current.IncomingMessageProperties;
            var endpointProperty = props[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
            if (endpointProperty != null)
            {
                return endpointProperty.Address;
            }
            return "127.0.0.1";
        }

        public booleanResult VerifyEmailAddress(string Code)
        {
            SecurityManagement secMng = new SecurityManagement();
            booleanResult result = new booleanResult();
            if (secMng.VerifyEmailAddress(Code))
            {
                result.Response = validationMsg[ResponseCode.Success].Result;
                result.result = true;
            }
            else
            {
                result.Response = validationMsg[ResponseCode.Failure].Result;
                result.result = false;
            }
            return result;
        }

        internal booleanResult LogOut(bool AllSessions)
        {
            booleanResult result = new booleanResult();


            SecurityManagement secMng = new SecurityManagement();
            if (HttpContext.Current.Items["APISessionId"] != null)
                secMng.LogOutSession(HttpContext.Current.Items["APISessionId"].ToString());
            // LogOut(HttpContext.Current.Items["APISessionId"].ToString());
            if (ClientContext.Instance != null)
                ClientContext.Instance.Clear();
            result.Response = validationMsg[ResponseCode.Success].Result;
            result.result = true;
            return result;

        }

        internal booleanResult LogOutSession(string sessionId)
        {
            SecurityManagement secMng = new SecurityManagement();
            return secMng.LogOutSession(sessionId);
        }

        internal booleanResult ClearCurrentSession()
        {
            booleanResult result = new booleanResult();
            ClientContext.Instance.Clear();
            ClientContext.Instance.Add("IsConnected", "True");
            result.Response = validationMsg[ResponseCode.Success].Result;//.GenaratResultFormat();
            result.result = true;
            return result;
        }

        internal LoginData Login(string Email, string Password)
        {

            UserProfileData userdata = null;
            LoginData logindata = new LoginData();
            //if (!LoginID.Contains('@'))
            //{
            //    LoginID = LoginID.TrimStart('0');
            //    if (LoginID.Length == 9)
            //        LoginID = COUNTRY_CODE + LoginID;
            //    else if (LoginID.Length == 10 && LoginID.StartsWith("0"))
            //        LoginID = COUNTRY_CODE + LoginID.Substring(1, 9);
            //}

            SecurityManagement secMng = new SecurityManagement();
            logindata.ValidationResponse = secMng.Login(Email, Password, out userdata);
            logindata.Profile = userdata;



            logindata.SessionID = logindata.ValidationResponse.SessionID;

            //if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
            //    logindata.MSISDN = ClientContext.Instance["MSISDN"];
            if (logindata.ValidationResponse.loginStatus == LoginStatus.EmailAddressNotVerfied)
            {
                var ConcurrentSessions = secMng.CheckConcurrentSessions();

                ClientContext.Instance.Add("IsLogin", "True");
                ClientContext.Instance.Add("IsConnected", "True");
                logindata.Response = validationMsg[ResponseCode.EmailNotVerifyed].Result;

                return logindata;
            }

            if (logindata.ValidationResponse.loginStatus == LoginStatus.Loggedin)
            {
                 var ConcurrentSessions = secMng.CheckConcurrentSessions();
                 ClientContext.Instance.Add("IsLogin", "True");
                ClientContext.Instance.Add("IsConnected", "True");
               logindata.Response = validationMsg[ResponseCode.Success].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.WrongUserNameOrPassword)
            {

                logindata.Response = validationMsg[ResponseCode.WrongUserNameOrPassword].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.yourPasswordIsNotSet)
            {

                logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                return logindata;
            }

            if (logindata.ValidationResponse.loginStatus == LoginStatus.NumberBlockedDueToFailureRetry)
            {
                logindata.Response = validationMsg[ResponseCode.LoginBlocked].Result;
                logindata.Response.ErrorMessage = string.Format(logindata.Response.ErrorMessage, "your account will be released after " + BlockingDuration_in_min.ToString() + " minutes");
                logindata.ReleaseBlockedTime = ClientContext.Instance["ReleaseBlockedTime"];

                return logindata;
            }
            logindata.Response = validationMsg[ResponseCode.Failure].Result;
            return logindata;

        }


        public CheckEmailResponse CheckEmail(string Email)
        {
            SecurityManagement secMng = new SecurityManagement();
            return secMng.CheckEmail(Email);
        }

        public bool SocialLogin(string token, SocialMediaType socialMediaType, string lang)
        {
            SecurityManagement secMng = new SecurityManagement();
            return secMng.SocialLogin(token, socialMediaType, lang);
        }

        public ResponseResult ChangePassword(string newPassword, string oldPassword)
        {
            SecurityManagement secMng = new SecurityManagement();
            return secMng.ChangePassword(newPassword, oldPassword);
        }
        public RegisterResponse Register(string Email, string password, string lang)
        {
            RegisterResponse result = new RegisterResponse();
            var WSCMSISDNValidity = ValidateWSCEmail(Email);

            if (WSCMSISDNValidity.Result.Status == StatusCode.Valid)
            {
                RegisterResponse RegisterResponse = new DataContracts.RegisterResponse();
                SecurityManagement secMng = new SecurityManagement();
                Registration reg = new Registration();
                RegisterResponse = secMng.Register(Email, password, lang, out reg);
                if (RegisterResponse.Response.IsSuccess)
                {
                    RegisterResponse.SessionId = Login(Email, password).SessionID;
                    result.Response = validationMsg[ResponseCode.Success].Result;
                }
                else
                {
                    result.Response = validationMsg[ResponseCode.ThisEmailAlreadyExists].Result;

                }
                return result;

            }
            else if (WSCMSISDNValidity.Result.Status == StatusCode.RegisteredInWSC)
            {
                result.Response = validationMsg[ResponseCode.ThisNumberAlreadyRegistered].Result;
            }

            return result;
        }



        public ResponseResult ConfirmRegistrationEmail(string Email, string Key)
        {
            SecurityManagement secMng = new SecurityManagement();
            return secMng.ConfirmRegistrationEmail(Email, Key);
        }

        internal WSCMSISDNValidityResponse ValidateMSISDN(string MSISDN, CustomerData customerDetails, SubscribtionData customerSubscribtionData)
        {
            WSCMSISDNValidityResponse WSCMSISDNValidity = new WSCMSISDNValidityResponse();

            WSCMSISDNValidity = LP.WSC.BusinessLogic.Modules.CustomerDetails.CustomerDetails.ValidateMSISDN(new MSISDNValidity() { MSISDN = MSISDN }, customerDetails, customerSubscribtionData);
            if (WSCMSISDNValidity.Result.Status == StatusCode.Valid ||
                WSCMSISDNValidity.Result.Status == StatusCode.ValidVirginUser ||
                WSCMSISDNValidity.Result.Status == StatusCode.RegisteredInWSC)
            {
                WSCMSISDNValidity.Result.Message = StatusCode.Valid.ToString();
                WSCMSISDNValidity.Result.Status = StatusCode.Valid;
            }
            WSCMSISDNValidity.Result.Message = Enum.GetName(typeof(StatusCode), WSCMSISDNValidity.Result.Status);
            WSCMSISDNValidity.Response = validationMsg[ResponseCode.Success].Result;
            return WSCMSISDNValidity;
        }
        internal WSCEmailValidityResponse ValidateWSCEmail(string Email)
        {
            WSCEmailValidityResponse wscEmailValidityValidity = new WSCEmailValidityResponse();
            wscEmailValidityValidity.Result.Status = StatusCode.Valid;

            wscEmailValidityValidity.Result.Message = Enum.GetName(typeof(StatusCode), wscEmailValidityValidity.Result.Status);
            wscEmailValidityValidity.Response = validationMsg[ResponseCode.Success].Result;
            return wscEmailValidityValidity;
        }
        internal WSCMSISDNValidityResponse RegisteredInWSC(string MSISDN, CustomerData customerDetails, SubscribtionData customerSubscribtionData)
        {
            WSCMSISDNValidityResponse WSCMSISDNValidity = new WSCMSISDNValidityResponse();
            WSCMSISDNValidity = ValidateMSISDN(MSISDN, customerDetails, customerSubscribtionData);
            if (WSCMSISDNValidity.Result.Status == StatusCode.Valid)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (MSISDN.StartsWith(COUNTRY_CODE))
                        MSISDN = MSISDN.Remove(0, 3);
                    Registration reg = db.Registration.FirstOrDefault(z => z.PrimaryMSISDN == MSISDN && z.IsActive == true);
                    if (reg == null)
                    {
                        WSCMSISDNValidity.Result.Message = StatusCode.Valid.ToString();
                        WSCMSISDNValidity.Result.Status = StatusCode.Valid;
                    }
                    else if (reg.Password != null)
                    {
                        WSCMSISDNValidity.Result.Message = StatusCode.RegisteredInWSC.ToString();
                        WSCMSISDNValidity.Result.Status = StatusCode.RegisteredInWSC;
                    }
                    else
                    {
                        WSCMSISDNValidity.Result.Message = StatusCode.RegisteredInWSC_Uncompleted.ToString();
                        WSCMSISDNValidity.Result.Status = StatusCode.RegisteredInWSC_Uncompleted;
                    }
                }
            }
            else
            {
                WSCMSISDNValidity.Result.Message = StatusCode.InvalidVirginUser.ToString();
                WSCMSISDNValidity.Result.Status = StatusCode.InvalidVirginUser;
            }
            return WSCMSISDNValidity;
        }

        //internal ResponseResult ReSendPasswordPin(string MSISDN, string IDNumber)
        //{
        //    return SendPasswordPin(MSISDN, IDNumber);
        //}
        // forget password

        internal booleanResult SendLoginCode(string MSISDN, string IDNumber, string lang)
        {

            CustomerData customerDetails = null;
            string msisdn = !MSISDN.StartsWith(COUNTRY_CODE) ? COUNTRY_CODE + MSISDN : MSISDN;

            int Nobillresult = NobillCustomerDetails.GetCustomerData(msisdn, out customerDetails);

            SubscribtionData customerSubscribtionData = null;
            int responseCode = NobillCustomerDetails.GetSubscribtionData(msisdn, out customerSubscribtionData);
            booleanResult result = new booleanResult();

            WSCMSISDNValidityResponse vmsisdn = RegisteredInWSC(MSISDN, customerDetails, customerSubscribtionData);

            //if (SendPinVia.ToUpper() == "EMAIL")
            //{

            //if (!Email.IsValidEmailAddress())
            //{
            //    return validationMsg[ResponseCode.EmailFormatInvalid].Result;
            //}
            //else
            //{
            if (vmsisdn.Result.Status == StatusCode.RegisteredInWSC || vmsisdn.Result.Status == StatusCode.RegisteredInWSC_Uncompleted)
            {
                if (MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = MSISDN.Remove(0, 3);
                using (WSCEntities db = new WSCEntities())
                {
                    var UserMSISDN = db.Registration.Where(z => z.PrimaryMSISDN == MSISDN && z.IDNumber == IDNumber && z.IsActive == true).FirstOrDefault();
                    if (UserMSISDN == null)
                    {
                        result.Response = validationMsg[ResponseCode.PhoneNumberAndIDNumberNotCorrelated].Result;
                        result.result = false;
                        return result;
                    }

                    return SendLoginCodeSMS(MSISDN, lang, false);
                }
            }

            else
            {
                result.Response = validationMsg[ResponseCode.InvalidVirginUser].Result;
                result.result = false;
            }
            return result;
        }

        private booleanResult SendLoginCodeSMS(string MSISDN, string lang, bool IsRegister)
        {
            booleanResult result = new booleanResult();
            string regPin;
            SecurityManagement secMng = new SecurityManagement();
            regPin = WSCCommon.GenerateRegPin();


            if (MSISDN.Length == 9)
                MSISDN = COUNTRY_CODE + MSISDN;
            else if (MSISDN.Length == 10 && MSISDN.StartsWith("0"))
                MSISDN = COUNTRY_CODE + MSISDN.Substring(1, 9);

            bool isArabic = false;
            var Msg = string.Empty;
            if (IsRegister)
            {
                Msg = WSCCommon.GetMsgTemplete("WelcomeVirginMobileSMS", lang, out isArabic);
            }
            else
            {
                Msg = WSCCommon.GetMsgTemplete("RegPin", lang, out isArabic);
            }

            Msg = string.Format(Msg, regPin);
            if (WSCCommon.sendSMS(MSISDN, Msg, isArabic))
            {
                if (!secMng.AddRegPinToDB(MSISDN, regPin.ToString()))
                {
                    result.Response = validationMsg[ResponseCode.FailedToSendPIN].Result;
                    result.result = false;
                    return result;
                }
                result.Response = validationMsg[ResponseCode.Success].Result;
                result.result = true;
            }
            else
            {
                result.Response = validationMsg[ResponseCode.FailedToSendPIN].Result;
                result.result = false;
            }
            return result;
        }

        private void DelegateSendLoginCode(object Data)
        {

            try
            {
                validationMsg = new ValidationMsg();
                Dictionary<string, object> SMSInfo = (Dictionary<string, object>)Data;
                string MSISDN = (string)SMSInfo["MSISDN"];
                string lang = (string)SMSInfo["lang"];

                LPLogger.Information("INFO ::: 1 thread before sleep at datetime=" + DateTime.Now + ", for MSISDN=" + MSISDN + ", and lang=" + lang);


                //System.Threading.Thread.Sleep(LoginCodeExpiryTime * 1000 * 60);
                LPLogger.Information("INFO ::: 2   thread after sleep at datetime=" + DateTime.Now + ", for MSISDN=" + MSISDN + ", and lang=" + lang);

                using (WSCEntities db = new WSCEntities())
                {
                    if (MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = MSISDN.Remove(0, 3);
                    }
                    Registration User = db.Registration.FirstOrDefault(p => p.PrimaryMSISDN == MSISDN && p.IsActive == true);

                    if (User.Password == null)
                    {
                        SecurityManagement secMng = new SecurityManagement();
                        bool isArabic = false;
                        string regPin = WSCCommon.GenerateRegPin();
                        string Msg = WSCCommon.GetMsgTemplete("ResendWelcomeVirginMobileSMS", lang, out isArabic);
                        Msg = string.Format(Msg, regPin);
                        LPLogger.Information("INFO ::: 3 thread before send SMS at datetime=" + DateTime.Now + ", for MSISDN=" + MSISDN + ", and lang=" + lang + ",messageTemp=" + Msg);
                        if (WSCCommon.sendSMS(MSISDN, Msg, isArabic))
                        {
                            LPLogger.Information("INFO ::: 4   thread after send SMS at datetime=" + DateTime.Now + ", for MSISDN=" + MSISDN + ", and lang=" + lang + ",messageTemp=");
                            if (!secMng.AddRegPinToDB(MSISDN, regPin.ToString())) { }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error("MethodName=DelegateSendLoginCode ,ex=" + ex);
            }
        }
        //else if (SendPinVia.ToUpper() == "SMS")
        //{
        //    {
        //        if (vmsisdn.Result.Status == StatusCode.Valid)
        //        {
        //            regPin = WSCCommon.GenerateRegPin();

        //            if (WSCCommon.sendSMS(MSISDN, "WSC Registration Pin Code : " + regPin))
        //            {
        //                if (!secMng.AddRegPinToDB(MSISDN, regPin.ToString()))
        //                {
        //                    return validationMsg[ResponseCode.FailedToSendPIN].Result;
        //                }
        //                return validationMsg[ResponseCode.Success].Result;
        //            }
        //            else
        //            {
        //                return validationMsg[ResponseCode.FailedToSendPIN].Result;
        //            }
        //        }
        //        else
        //        {
        //            return validationMsg[ResponseCode.InvalidVirginUser].Result;

        //        }

        //    }
        //}
        //else
        //{
        //    return validationMsg[ResponseCode.FailedToSendPinviaChooseSmsOrEmail].Result;
        //}




        //set password

        internal booleanResult ValidateLoginCode(string LoginCode, string MSISDN, string IDNumber)
        {
            //MSISDN = MSISDN.TrimStart('0');
            //if (MSISDN.Length == 9)
            //    MSISDN = COUNTRY_CODE + MSISDN;
            //else if (MSISDN.Length == 10 && MSISDN.StartsWith("0"))
            //    MSISDN = COUNTRY_CODE + MSISDN.Substring(1, 9);
            //CustomerData customerDetails = null;
            //int Nobillresult = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDetails);

            //SubscribtionData customerSubscribtionData = null;
            //int responseCode = NobillCustomerDetails.GetSubscribtionData(MSISDN, out  customerSubscribtionData);

            booleanResult result = new booleanResult();
            //WSCMSISDNValidityResponse vmsisdn = RegisteredInWSC(MSISDN,  customerDetails,  customerSubscribtionData);
            //if (vmsisdn.Result.Status == StatusCode.RegisteredInWSC)
            //{
            if (MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = MSISDN.Remove(0, 3);
            using (WSCEntities db = new WSCEntities())
            {
                var UserMSISDN = db.Registration.Where(z => z.PrimaryMSISDN == MSISDN && z.IDNumber == IDNumber && z.IsActive == true).FirstOrDefault();
                if (UserMSISDN == null)
                {
                    result.Response = validationMsg[ResponseCode.IncorrectIDNumber].Result;
                    result.result = false;
                    return result;
                }

                SecurityManagement secMng = new SecurityManagement();

                string DbPin = secMng.GetRegPin(MSISDN, LoginCode);
                if (DbPin == null)
                {
                    result.Response = validationMsg[ResponseCode.PinExpired].Result;
                    result.result = false;
                    return result;
                }
                else if (DbPin == LoginCode)//REGISTRATION_PIN == "1234" ||
                {
                    //ClientContext.Instance.Add("ValidateRegPin", "true");
                    result.Response = validationMsg[ResponseCode.Success].Result;
                }
                else
                {
                    result.Response = validationMsg[ResponseCode.PinMismatch].Result;
                    result.result = false;
                }
                result.Response = validationMsg[ResponseCode.Success].Result;
                result.result = true;
            }

            //}
            //else
            //{
            //    result.Response = validationMsg[ResponseCode.InvalidVirginUser].Result;
            //    result.result = false;
            //}
            return result;
        }




        private bool AddCustomerService(SubscribtionData customerSubscribtionData, string msisdn)
        {

            string MailBody = string.Empty;
            SecurityManagement SecurityManagement = new SecurityManagement();
            try
            {

                bool result = false;
                if (!msisdn.StartsWith(COUNTRY_CODE))
                {
                    msisdn = COUNTRY_CODE + msisdn;
                }
                MailBody += "Msisdn=" + msisdn;

                WSUserProfileUpdateResponse response = new WSUserProfileUpdateResponse();
                eSubscriptionType SubscriptionType = eSubscriptionType.None;
                if (customerSubscribtionData.subscriptiontype.ToLower().Contains("prepaid"))
                {
                    SubscriptionType = eSubscriptionType.Prepaid;
                    MailBody += ",SubscriptionType=" + eSubscriptionType.Prepaid.ToString();
                }

                else if (customerSubscribtionData.subscriptiontype.ToLower().Contains("postpaid"))
                {
                    SubscriptionType = eSubscriptionType.Postpaid;
                    MailBody += ",SubscriptionType=" + eSubscriptionType.Postpaid.ToString();
                }
                else
                {
                    SubscriptionType = eSubscriptionType.None;
                    MailBody += ",SubscriptionType=" + eSubscriptionType.None.ToString();
                }

                int NobilResponse = -1;
                if (SubscriptionType == eSubscriptionType.Prepaid)
                {
                    if (!string.IsNullOrEmpty(Registeration_PrepaidCutomerService.Trim()))
                    {
                        NobilResponse = NobillCustomerDetails.AddCustomerService(msisdn, Registeration_PrepaidCutomerService.Trim());
                        MailBody += ",CustomerService=" + Registeration_PrepaidCutomerService;
                    }
                }
                else if (SubscriptionType == eSubscriptionType.Postpaid)
                {
                    if (!string.IsNullOrEmpty(Registeration_PostpaidCutomerService.Trim()))
                    {
                        NobilResponse = NobillCustomerDetails.AddCustomerService(msisdn, Registeration_PostpaidCutomerService.Trim());
                        MailBody += ",CustomerService=" + Registeration_PostpaidCutomerService;
                    }
                }
                else
                {

                    MailBody += ",SubscriptionType=" + eSubscriptionType.None.ToString();
                    SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
                }
                if (NobilResponse != -1)
                {
                    switch (NobilResponse)
                    {
                        case 0:

                            response.BalanceInformationUpdateResponse = NobillResponseCode.OK;
                            result = true;
                            break;
                        case 3:

                            response.BalanceInformationUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
                            MailBody += ",NobillResponse=" + NobillResponseCode.UNKNOWN_ERROR.ToString();
                            SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
                            result = false;
                            break;
                        case 1:

                            response.BalanceInformationUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
                            MailBody += ",NobillResponse=" + NobillResponseCode.ACCOUNT_NOT_FOUND.ToString();
                            SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
                            result = false;
                            break;
                    }
                }


                return result;
            }
            catch (Exception ex)
            {
                MailBody += ",Exception=" + ex;
                LPLogger.Error("error on AddCustomerService," + MailBody);
                SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
                return false;
            }
        }



        //private bool RemoveCustomerService(SubscribtionData customerSubscribtionData, string msisdn)
        // {
        //     if (!string.IsNullOrEmpty(Registeration_PrepaidCutomerService.Trim()) || !string.IsNullOrEmpty(Registeration_PostpaidCutomerService.Trim()))
        //     {
        //         string MailBody = string.Empty;
        //       //  SecurityManagement SecurityManagement = new SecurityManagement();
        //         try
        //         {

        //             bool result = false;
        //             if (!msisdn.StartsWith(COUNTRY_CODE))
        //             {
        //                 msisdn = COUNTRY_CODE + msisdn;
        //             }
        //             MailBody += "Msisdn=" + msisdn;

        //             WSUserProfileUpdateResponse Response = new WSUserProfileUpdateResponse();
        //             eSubscriptionType SubscriptionType = eSubscriptionType.None;
        //             if (customerSubscribtionData.subscriptiontype.ToLower().Contains("prepaid"))
        //             {
        //                 SubscriptionType = eSubscriptionType.Prepaid;
        //                 MailBody += ",SubscriptionType=" + eSubscriptionType.Prepaid.ToString();
        //             }

        //             else if (customerSubscribtionData.subscriptiontype.ToLower().Contains("postpaid"))
        //             {
        //                 SubscriptionType = eSubscriptionType.Postpaid;
        //                 MailBody += ",SubscriptionType=" + eSubscriptionType.Postpaid.ToString();
        //             }
        //             else
        //             {
        //                 SubscriptionType = eSubscriptionType.None;
        //                 MailBody += ",SubscriptionType=" + eSubscriptionType.None.ToString();
        //             }

        //             int NobilResponse = -1;
        //             if (SubscriptionType == eSubscriptionType.Prepaid)
        //             {
        //                 if (!string.IsNullOrEmpty(Registeration_PrepaidCutomerService.Trim()))
        //                 {
        //                     NobilResponse = NobillCustomerDetails.RemoveCustomerService(msisdn, Registeration_PrepaidCutomerService.Trim());
        //                     MailBody += ",CustomerService=" + Registeration_PrepaidCutomerService;
        //                 }
        //             }
        //             else if (SubscriptionType == eSubscriptionType.Postpaid)
        //             {
        //                 if (!string.IsNullOrEmpty(Registeration_PostpaidCutomerService.Trim()))
        //                 {
        //                     NobilResponse = NobillCustomerDetails.RemoveCustomerService(msisdn, Registeration_PostpaidCutomerService.Trim());
        //                     MailBody += ",CustomerService=" + Registeration_PostpaidCutomerService;
        //                 }
        //             }
        //             else
        //             {

        //                 MailBody += ",SubscriptionType=" + eSubscriptionType.None.ToString() + ", invalid phone number";
        //            //     SecurityManagement.sendEmailText(MailBody, "RemoveCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //             }

        //             if (NobilResponse != -1)
        //             {

        //                 switch (NobilResponse)
        //                 {
        //                     case 0:

        //                         Response.BalanceInformationUpdateResponse = NobillResponseCode.OK;
        //                         break;
        //                     case 3:

        //                         Response.BalanceInformationUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
        //                         MailBody += ",NobillResponse=" + NobillResponseCode.UNKNOWN_ERROR.ToString();
        //                       //  SecurityManagement.sendEmailText(MailBody, "RemoveCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //                         break;
        //                     case 1:

        //                         Response.BalanceInformationUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
        //                         MailBody += ",NobillResponse=" + NobillResponseCode.UNKNOWN_ERROR.ToString();
        //                     //    SecurityManagement.sendEmailText(MailBody, "RemoveCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //                         break;
        //                 }
        //             }


        //             return result;
        //         }
        //         catch (Exception ex)
        //         {
        //             MailBody += ",Exception=" + ex;
        //            // SecurityManagement.sendEmailText(MailBody, "RemoveCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //             LPLogger.Error("error on RemoveCustomerService," + MailBody);
        //             return false;
        //         }
        //     }
        //     return false;
        // }


        //public ResponseResult RegisterNewUserAccountType2(string Email)
        //{

        //    SecurityManagement secMng = new SecurityManagement();

        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        Registration reg = db.Registration.FirstOrDefault(z => z.Email == Email);
        //        if (reg == null)
        //        {
        //            if (secMng.RegisterAccountType2(Email))
        //            {
        //                return validationMsg[ResponseCode.Success].Result;
        //            }
        //            return validationMsg[ResponseCode.Failure].Result;
        //        }
        //        else
        //        {
        //            return validationMsg[ResponseCode.ThisEmailAlreadyExists].Result;

        //        }

        //    }


        //}

        public booleanResult UpdateUserProfileRegistration(string MSISDN, string Email, string IDType, string IDNumber, string Password)
        {
            //MSISDN = MSISDN.TrimStart('0');
            //if (MSISDN.Length == 9)
            //    MSISDN = COUNTRY_CODE + MSISDN;
            //else if (MSISDN.Length == 10 && MSISDN.StartsWith("0"))
            //    MSISDN = COUNTRY_CODE + MSISDN.Substring(1, 9);

            CustomerData customerDetails = null;
            int Nobillresult = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDetails);

            SubscribtionData customerSubscribtionData = null;
            int responseCode = NobillCustomerDetails.GetSubscribtionData(MSISDN, out customerSubscribtionData);

            booleanResult result = new booleanResult();
            WSCMSISDNValidityResponse WSCMSISDNValidity = new WSCMSISDNValidityResponse();
            WSCMSISDNValidity = ValidateMSISDN(MSISDN, customerDetails, customerSubscribtionData);
            if (WSCMSISDNValidity.Result.Status == StatusCode.Valid)
            {
                IDNumberResultStatus IDNumberResult = GetIDNumber(MSISDN, IDNumber);


                if (IDNumberResult == IDNumberResultStatus.CIVIL_ID_IS_NOT_ATCHING)
                {
                    result.Response = validationMsg[ResponseCode.CIVIL_ID_IS_NOT_ATCHING].Result;
                    result.result = false;
                }
                else if (IDNumberResult == IDNumberResultStatus.ID_IS_NOT_MATCHED)
                {
                    result.Response = validationMsg[ResponseCode.ID_IS_NOT_MATCHED].Result;
                    result.result = false;
                }
                else if (IDNumberResult == IDNumberResultStatus.UNKNOWN_ERROR)
                {
                    result.Response = validationMsg[ResponseCode.UnkonwnError].Result;
                    result.result = false;
                }
                else
                {
                    result.Response = validationMsg[ResponseCode.UnkonwnError].Result;
                    result.result = false;
                }


                //   Check if the password valid
                if (!WSCExtensions.ValidPassword(Password))
                {
                    result.Response = validationMsg[ResponseCode.RegPasswordInvalid].Result;//.GenaratResultFormat();
                    result.result = false;
                }

                if (!WSCExtensions.IsValidEmailAddress(Email))
                {
                    result.Response = validationMsg[ResponseCode.EmailFormatInvalid].Result;//.GenaratResultFormat();
                    result.result = false;
                }
                SecurityManagement secMng = new SecurityManagement();
                if (secMng.UpdateUserProfileRegistration(MSISDN, Email, (IDNumberType)Enum.Parse(typeof(IDNumberType), IDType, true), IDNumber, Password))
                {
                    result.Response = validationMsg[ResponseCode.Success].Result;//.GenaratResultFormat();
                    result.result = true;
                }
                result.Response = validationMsg[ResponseCode.Failure].Result;//.GenaratResultFormat();
                result.result = false;
            }
            else if (WSCMSISDNValidity.Result.Status == StatusCode.RegisteredInWSC)
            {
                result.Response = validationMsg[ResponseCode.ThisNumberAlreadyRegistered].Result;
                result.result = false;
            }
            else if (WSCMSISDNValidity.Result.Status == StatusCode.InvalidVirginUser)
            {
                result.Response = validationMsg[ResponseCode.InvalidVirginUser].Result;
                result.result = false;
            }
            else
            {
                result.Response = validationMsg[ResponseCode.Failure].Result;
                result.result = false;
            }
            return result;
        }

        #region Account History

        internal UserAccountHistoryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string quantity, string MSISDN)
        {
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();

            if (IsLogin())
            {
                //check the dateFormat if (DateTime.TryParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture) && DateTime.TryParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture))

                //   DateTime result = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);


                System.TimeSpan diff = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture).Subtract(DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture));
                if (diff.Days > 90)
                {

                    userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.TimeSpanLesThn3Mnth].Result;
                    LPLogger.Error(string.Format("GetAccountHistoryByType OR PrintAccountHistoryByType :: 90 Days validate :: {0} ", "the Difference between FromDate and ToDate more than  more than 90 day."));
                    return userAccountHistoryResponse;
                }
                UserAccountHistoryRequest request = new UserAccountHistoryRequest();

                request.fromDate = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
                request.toDate = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
                string MSISDNSession = ClientContext.Instance["MSISDN"];
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = COUNTRY_CODE + MSISDN;
                    }
                    GetRelatedMSISDNsResponse GetRelatedMSISDNsResponse = new GetRelatedMSISDNsResponse();
                    GetRelatedMSISDNsResponse.RelatedMSISDNs = LP.WSC.BusinessLogic.Modules.AccountManagement.GetRelatedMSISDNs(MSISDNSession);
                    if (GetRelatedMSISDNsResponse.RelatedMSISDNs != null)
                    {
                        if (GetRelatedMSISDNsResponse.RelatedMSISDNs.Contains(MSISDN))
                        {
                            request.MSISDN = MSISDN;
                        }
                        else
                        {
                            userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return userAccountHistoryResponse;
                        }
                    }
                    else
                    {
                        userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return userAccountHistoryResponse;
                    }
                }
                else
                {
                    request.MSISDN = ClientContext.Instance["MSISDN"]; //"570001241";

                }
                request.quantity = Convert.ToInt32(quantity);

                eEventType eventtype = ((eEventType)Enum.Parse(typeof(eEventType), eventType.ToLower()));  // Convert from string to Enum
                request.eventType = eventtype;

                if (!string.IsNullOrEmpty(quantity))
                {
                    userAccountHistoryResponse = LP.WSC.BusinessLogic.Modules.AccountManagement.GetAccountHistoryByType(request, Convert.ToInt32(quantity));
                }
                else
                {
                    userAccountHistoryResponse = LP.WSC.BusinessLogic.Modules.AccountManagement.GetAccountHistoryByType(request);
                }
                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else
            {
                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                LPLogger.Error(string.Format("GetAccountHistoryByType OR PrintAccountHistoryByType :: Login ::{0} ", "the user is not login"));
            }
            return userAccountHistoryResponse;
        }


        internal UserAccountHistoryResponse GetAccountHistoryByType(string fromDate, string toDate, string eventType, string MSISDN)
        {
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();

            if (IsLogin())
            {
                //check the dateFormat if (DateTime.TryParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture) && DateTime.TryParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture))

                //   DateTime result = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);


                System.TimeSpan diff = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture).Subtract(DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture));
                if (diff.Days > 90)
                {

                    userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.TimeSpanLesThn3Mnth].Result;
                    LPLogger.Error(string.Format("GetAccountHistoryByType OR PrintAccountHistoryByType :: 90 Days validate :: {0} ", "the Difference between FromDate and ToDate more than  more than 90 day."));
                    return userAccountHistoryResponse;
                }
                UserAccountHistoryRequest request = new UserAccountHistoryRequest();

                request.fromDate = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
                request.toDate = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
                string MSISDNSession = ClientContext.Instance["MSISDN"];
                if (!string.IsNullOrEmpty(MSISDN))
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = COUNTRY_CODE + MSISDN;
                    }
                    GetRelatedMSISDNsResponse GetRelatedMSISDNsResponse = new GetRelatedMSISDNsResponse();
                    GetRelatedMSISDNsResponse.RelatedMSISDNs = LP.WSC.BusinessLogic.Modules.AccountManagement.GetRelatedMSISDNs(MSISDNSession);
                    if (GetRelatedMSISDNsResponse.RelatedMSISDNs != null)
                    {
                        if (GetRelatedMSISDNsResponse.RelatedMSISDNs.Contains(MSISDN))
                        {
                            request.MSISDN = MSISDN;
                        }
                        else
                        {
                            userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return userAccountHistoryResponse;
                        }
                    }
                    else
                    {
                        userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        return userAccountHistoryResponse;
                    }
                }
                else
                {
                    request.MSISDN = ClientContext.Instance["MSISDN"]; //"570001241";

                }
                //  request.quantity = Convert.ToInt32(quantity);

                eEventType eventtype = ((eEventType)Enum.Parse(typeof(eEventType), eventType.ToLower()));  // Convert from string to Enum
                request.eventType = eventtype;

                //if (!string.IsNullOrEmpty(quantity))
                //{
                //    userAccountHistoryResponse = LP.WSC.BusinessLogic.Modules.AccountManagement.GetAccountHistoryByType(request, Convert.ToInt32(quantity));
                //}
                //else
                //{
                userAccountHistoryResponse = LP.WSC.BusinessLogic.Modules.AccountManagement.GetAccountHistoryByType(request);
                //}
                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else
            {
                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                LPLogger.Error(string.Format("GetAccountHistoryByType OR PrintAccountHistoryByType :: Login ::{0} ", "the user is not login"));
            }
            return userAccountHistoryResponse;
        }


        internal UserAccountHistoryResponse GetAccumulativeAccountHistoryByType(DateTime fromDate, DateTime toDate, eEventType eventType)
        {

            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();
            if (IsLogin())
            {
                UserAccountHistoryRequest request = new UserAccountHistoryRequest();
                request.fromDate = DateTime.Parse(fromDate.ToString(DATE_TIME_FORMAT));
                request.toDate = DateTime.Parse(toDate.ToString(DATE_TIME_FORMAT));
                request.MSISDN = ClientContext.Instance["MSISDN"];
                userAccountHistoryResponse = LP.WSC.BusinessLogic.Modules.AccountManagement.GetAccountHistoryByType(request);
                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return userAccountHistoryResponse;
        }

        internal GetRelatedMSISDNsResponse GetRelatedMSISDNs()
        {
            GetRelatedMSISDNsResponse GetRelatedMSISDNsResponse = new GetRelatedMSISDNsResponse();
            if (IsLogin())
            {
                string MSISDN = ClientContext.Instance["MSISDN"];
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = COUNTRY_CODE + MSISDN;
                GetRelatedMSISDNsResponse.RelatedMSISDNs = LP.WSC.BusinessLogic.Modules.AccountManagement.GetRelatedMSISDNs(MSISDN);
                if (GetRelatedMSISDNsResponse.RelatedMSISDNs == null || GetRelatedMSISDNsResponse.RelatedMSISDNs.Length == 0)
                {
                    GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                else
                {
                    GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                return GetRelatedMSISDNsResponse;
            }
            else
            {
                GetRelatedMSISDNsResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return GetRelatedMSISDNsResponse;

            }

        }

        internal UserAccountHistoryResponse GetPaymentAccountHistory(string fromDate, string toDate)
        {
            UserAccountHistoryResponse userAccountHistoryResponse = new UserAccountHistoryResponse();

            if (IsLogin())
            {
                //check the dateFormat if (DateTime.TryParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture) && DateTime.TryParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture))

                //   DateTime result = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);


                System.TimeSpan diff = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture).Subtract(DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture));
                if (diff.Days > 90)
                {
                    userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.TimeSpanLesThn3Mnth].Result;
                    LPLogger.Error(string.Format("GetPaymentAccountHistory OR PrintPaymentAccountHistory :: 90 Days validate :: {0} ", "the Difference between FromDate and ToDate more than  more than 90 day."));

                    return userAccountHistoryResponse;
                }
                UserAccountHistoryRequest request = new UserAccountHistoryRequest();


                request.fromDate = DateTime.ParseExact(fromDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);
                request.toDate = DateTime.ParseExact(toDate, DATE_TIME_FORMAT, CultureInfo.InvariantCulture);




                request.MSISDN = ClientContext.Instance["MSISDN"]; //"570001241";




                //  eEventType eventtype = ((eEventType)Enum.Parse(typeof(eEventType), eventType.ToLower()));  // Convert from string to Enum
                request.eventType = eEventType.all;



                userAccountHistoryResponse = LP.WSC.BusinessLogic.Modules.AccountManagement.GetPaymentAccountHistory(request);

                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else
            {
                userAccountHistoryResponse.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                LPLogger.Error(string.Format("GetPaymentAccountHistory OR PrintPaymentAccountHistory :: Login ::{0} ", "the user is not login"));
            }
            return userAccountHistoryResponse;

        }



        #endregion

        internal ServicesLoginData Connect(string UserName, string Password)
        {
            ServicesLoginData SData = new ServicesLoginData() { Response = validationMsg[ResponseCode.WrongUserNameOrPassword].Result };

            bool isValidUser = false;
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.WSCAPIUsers.Where(z => z.UserName.Equals(UserName, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();


                string channelID = HttpContext.Current.Items["ChannelID"].ToString();

                var channel = db.SCChannels.Where(z => z.ID.Equals(channelID, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();


                if (user == null)
                {

                    return SData;
                }
                else
                {
                    if (user.Password == Password && HttpContext.Current.Items["SecTokn"].ToString() == user.SCChannels.ChannelToken)
                    {
                        VMKSAAuthentication auth = new VMKSAAuthentication()
                        {
                            CreationTime = DateTime.Now.ToString(),
                            ExpiryTime = DateTime.Now.AddMinutes((double)user.SCChannels.LoginIDTimeOut).ToString(),
                            ChannelToken = user.SCChannels.ChannelToken,
                            UserName = UserName,
                            IpAddress = GetIpAddress(),
                            ChannelID = channel.ID

                        };

                        ConnectedUsers ConUser = new ConnectedUsers()
                        {
                            DateTime = Convert.ToDateTime(auth.CreationTime),
                            ExpiryTime = Convert.ToDateTime(auth.ExpiryTime),
                            UserName = user.UserName,

                        };


                        SData = new ServicesLoginData()
                        {
                            Response = validationMsg[ResponseCode.Success].Result,
                            LoginID = VMKSAAuthentication.GetLoginID(auth),
                        };
                        ConUser.LoginID = SData.LoginID;
                        db.ConnectedUsers.Add(ConUser);
                        db.SaveChanges();

                        return SData;
                    }
                    else { return SData; }
                }
            }


            SData = new ServicesLoginData() { Response = validationMsg[ResponseCode.Failure].Result };

            return SData;
        }

        internal ResponseResult GetUserProfileData(out UserProfileData userProfileData)
        {
            throw new NotImplementedException();
        }

        private IDNumberResultStatus GetIDNumber(string msisdn, string IDnumber)
        {
            //string ussdMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><umsprot version=\"1\"><exec_req><data name=\"SourceMsisdn\">"+msisdn +"</data><data name=\"DestinationMsisdn\">0755512320</data><data name=\"AmountRiyal\">0</data><data name=\"AmountHalala\">250</data><data name=\"PINNumber\">1111</data></exec_req></umsprot>";
            //string ussdMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><umsprot version=\"1\"><exec_req function=\"VerifyID\" locale=\"en\" msisdn=\"{0}\" location=\"{0}\"><data MSISDN==\"{0}\" CIVILID=\"{1}\"></data></exec_req></umsprot>";
            string ussdMessage = "<?xml version=\"1.0\" encoding=\"UTF-8\" ?><umsprot version=\"1\"><exec_req function=\"ProcessUSSD\" locale=\"en\" msisdn=\"{0}\" location=\"{0}\"> <data name=\"MSISDN\">{0}</data><data name=\"CIVILID\">{1}</data></exec_req></umsprot>";

            if (!msisdn.StartsWith(COUNTRY_CODE))
                msisdn = COUNTRY_CODE + msisdn;
            ussdMessage = string.Format(ussdMessage, msisdn, IDnumber);
            System.Net.WebClient client = new System.Net.WebClient();
            client.Headers.Add("Content-type", "application / xml");
            string result = client.UploadString("http://10.4.1.54/IDVerification/IDVerification.aspx", ussdMessage);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(result);

            string xpath = "umsprot/exec_rsp";
            var nodes = xmlDoc.SelectNodes(xpath);
            string childNode = "2";
            foreach (XmlNode childrenNode in nodes)
            {
                childNode = childrenNode.SelectSingleNode("//data").InnerXml;
            }
            IDNumberResultStatus resultStatus = (IDNumberResultStatus)Convert.ToInt32(childNode);
            return resultStatus;
        }

        internal booleanResult SetPassword(string Email, string Code, string Password, string lang)
        {

            booleanResult result = new booleanResult();
            if (Code == "123")
            {
                result.Response = validationMsg[ResponseCode.InvalidCode].Result;

            }
            if (Email.ToLower() == "test1@example.com")
            { result.Response = validationMsg[ResponseCode.Success].Result; }
            if (Email.ToLower() == "test4@example.com")
            { result.Response = validationMsg[ResponseCode.InvalidEmail].Result; }
            return result;
            //booleanResult result = new booleanResult();
            //SecurityManagement secMng = new SecurityManagement();

            //string msisdn_withCountryCode = !MSISDN.StartsWith(COUNTRY_CODE) ? COUNTRY_CODE + MSISDN : MSISDN;
            //CustomerData customerDetails = null;
            //SubscribtionData customerSubscribtionData = null;
            //int Nobillresult = NobillCustomerDetails.GetCustomerData(msisdn_withCountryCode, out customerDetails);
            //int NobillSubscribtionData = NobillCustomerDetails.GetSubscribtionData(msisdn_withCountryCode, out customerSubscribtionData);

            //WSCMSISDNValidityResponse WSCMSISDNValidity = new WSCMSISDNValidityResponse();
            //WSCMSISDNValidity = RegisteredInWSC(MSISDN, customerDetails, customerSubscribtionData);

            //if (WSCMSISDNValidity.Result.Status == StatusCode.RegisteredInWSC || WSCMSISDNValidity.Result.Status == StatusCode.RegisteredInWSC_Uncompleted)
            //{

            //    if (MSISDN.StartsWith(COUNTRY_CODE))
            //        MSISDN = MSISDN.Remove(0, 3);
            //    using (WSCEntities db = new WSCEntities())
            //    {
            //        var UserMSISDN = db.Registration.Where(z => z.PrimaryMSISDN == MSISDN && z.IsActive == true).FirstOrDefault();


            //        if (UserMSISDN == null)
            //        {
            //            result.Response = validationMsg[ResponseCode.Incorrect_PhoneNumber].Result;
            //            result.result = false;
            //            return result;
            //        }
            //        else if (!WSCExtensions.ValidPassword(Password))
            //        {
            //            result.Response = validationMsg[ResponseCode.RegPasswordInvalid].Result;
            //            result.result = false;
            //            return result;
            //        }
            //        else if (secMng.GetRegPin(MSISDN, LoginCode) != null)
            //        {
            //            string Email = string.Empty;
            //            if (secMng.setPassword(MSISDN, Password, lang, customerDetails.FirstName, out Email) == true)
            //            {

            //                result.Response = validationMsg[ResponseCode.Success].Result;
            //                result.result = true;

            //            }
            //            else
            //            {
            //                result.Response = validationMsg[ResponseCode.Failure].Result;
            //                result.result = false;
            //            }
            //        }
            //        else
            //        {
            //            result.Response = validationMsg[ResponseCode.PinExpired].Result;
            //            result.result = false;
            //        }
            //    }
            //}

            //else
            //{
            //    result.Response = validationMsg[ResponseCode.Incorrect_PhoneNumber].Result;
            //    result.result = false;
            //}
            //return result;

        }

        internal booleanResult ResetOrChangePassword(string MSISDN, string newPassword, string oldPassword)
        {
            booleanResult result = new booleanResult();
            SecurityManagement secMng = new SecurityManagement();
            //WSCMSISDNValidityResponse vmsisdn = RegisteredInWSC(MSISDN);
            //if (vmsisdn.Result.Status == StatusCode.RegisteredInWSC)
            //{
            if (MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = MSISDN.Remove(0, 3);
            using (WSCEntities db = new WSCEntities())
            {
                var UserMSISDN = db.Registration.Where(z => z.PrimaryMSISDN == MSISDN && z.IsActive == true).FirstOrDefault();
                if (UserMSISDN == null)
                {
                    result.Response = validationMsg[ResponseCode.IncorrectPhoneNumber].Result;
                    result.result = false;
                }
                // SecurityManagement secMng = new SecurityManagement();
                else if (!WSCExtensions.ValidPassword(newPassword))
                {
                    result.Response = validationMsg[ResponseCode.NewPasswordInvalid].Result;
                    result.result = false;
                }
                //else if (secMng.ResetOrChangePassword(MSISDN, newPassword, oldPassword) == true)
                //{
                //    result.Response = validationMsg[ResponseCode.Success].Result;
                //    result.result = true;
                //}
                else
                {
                    result.Response = validationMsg[ResponseCode.OldPasswordInvalid].Result;
                    result.result = false;
                }
            }
            //}
            //else
            //{
            //    result.Response = validationMsg[ResponseCode.InvalidVirginUser].Result;
            //    result.result = false;
            //}
            return result;
        }

        internal booleanResult UnRegister()
        {
            SecurityManagement SecurityManagementObj = new SecurityManagement();
            booleanResult result = new booleanResult();
            if (IsLogin())
            {
                string msisdn = ClientContext.Instance["MSISDN"];
                if (msisdn.StartsWith(COUNTRY_CODE))
                    msisdn = msisdn.Remove(0, 3);

                using (WSCEntities db = new WSCEntities())
                {
                    Registration user = db.Registration.Where(p => p.PrimaryMSISDN == msisdn && p.IsActive == true).FirstOrDefault();
                    if (user != null)
                    {
                        bool SWResult = false;
                        string sessionId = string.Empty;
                        int currentTimeStamp = 0;
                        string sessionKey = string.Empty;
                        StartSessionResponse ss_paymentResponse = new StartSessionResponse();
                        string timestamp = string.Empty;
                        //
                        //if (user.BuddyId != null)
                        //{
                        //    bool SnowWiteResult = SecurityManagementObj.CallSnowWite(out sessionId, out currentTimeStamp, out sessionKey, out ss_paymentResponse, out timestamp);
                        //    if (SnowWiteResult)
                        //    {
                        //        bool DeleteSnowiteAccountResult = SecurityManagementObj.DeleteSnowiteAccount(sessionId, currentTimeStamp, sessionKey, ss_paymentResponse, timestamp, user.BuddyId);
                        //        if (DeleteSnowiteAccountResult == false)
                        //        {
                        //            result.Response = validationMsg[ResponseCode.DeleteSnowWiteAccountFailed].Result;
                        //            result.result = false;
                        //            return result;
                        //        }

                        //    }

                        //    else
                        //    {
                        //        result.Response = validationMsg[ResponseCode.DeleteSnowWiteAccountFailed].Result;
                        //        result.result = false;
                        //        return result;
                        //    }
                        //}



                        //
                        string id = user.ID.ToString();
                        user.IsActive = false;
                        var list = db.WSCAPISession.Where(z => z.APIValue == id && z.APIKey == "RegId").Select(si => si.WSCAPISessionID).ToList();
                        var sessionOut = db.WSCAPISession.Where(p => list.Contains(p.WSCAPISessionID)).ToList();

                        foreach (var seOut in sessionOut)
                        {
                            // db.WSCAPISession.Remove(seOut);
                            SecurityManagementObj.LogOutSession(seOut.WSCAPISessionID);
                            if (ClientContext.Instance != null)
                                ClientContext.Instance.Clear();
                        }
                        db.SaveChanges();
                        // ClientContext.Instance.Clear();

                        //SubscribtionData customerSubscribtionData = null;
                        //if (!msisdn.StartsWith(COUNTRY_CODE))
                        //{
                        //    msisdn = COUNTRY_CODE + msisdn;
                        //}
                        //int responseCode = NobillCustomerDetails.GetSubscribtionData(msisdn, out  customerSubscribtionData);
                        //RemoveCustomerService(customerSubscribtionData, msisdn);

                        result.Response = validationMsg[ResponseCode.Success].Result;
                        result.result = true;
                    }
                    else
                    {
                        result.Response = validationMsg[ResponseCode.FAILED].Result;
                        result.result = false;
                    }


                }

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                result.result = false;

            }
            return result;
        }

        public booleanResult NotifyDeActivation(string MSISDN)
        {
            SecurityManagement SecurityManagementObj = new SecurityManagement();
            booleanResult result = new booleanResult();
            int responseCode;
            result.result = SecurityManagementObj.NotifyDeActivation(MSISDN);
            if (result.result)
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;


            //  resp.Result = cancelreservation;
            return result;
        }

        public booleanResult NotifyChangeNumber(string OldMSISDN, string NewMSISDN)
        {
            booleanResult result = new booleanResult();

            SecurityManagement SecurityManagementObj = new SecurityManagement();
            int responseCode;
            result.result = SecurityManagementObj.NotifyChangeNumber(OldMSISDN, NewMSISDN);
            if (result.result)
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;


            return result;
        }

        //#region Method :: RegisterDeviceNotification
        //public booleanResult RegisterDeviceNotification(int regId, string deviceId, string accessTaken)
        //{
        //    var result = new booleanResult();
        //    var securityManagment = new SecurityManagement();
        //    int Response;
        //    result.result = securityManagment.RegisterDeviceNotification(regId, deviceId, accessTaken, out Response);
        //    result.Response = Response == 0 ? result.Response = (new ValidationMsg())[ResponseCode.Success].Result : result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
        //    return result;
        //} 
        //#endregion

        #region this sectin have Method for Redmption
        /**********************************************************************************/
        /*Created By    :  Osama alkhalaf [abu zaid]                                      */
        /*Creation Date  :  24/06/2014                                                    */
        /**********************************************************************************/


        public RedemptionTypeCodeResult GetPromotionCode(string lang)
        {
            var result = new RedemptionTypeCodeResult();
            if (IsLogin())
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var redemption = new Redemption { Regid = regId };
                redemption.GetPromotionCode();
                switch (redemption.nResultCode)
                {
                    case 0:
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        var msgRedemption = GetRedemptionType(redemption.ServiceId, lang);
                        result.PromotionCode = redemption.PromotionCode;

                        result.PromotionOfferDescription = msgRedemption.ServiceDescription;
                        result.PromotionOfferName = msgRedemption.ServiceName;
                        break;
                    case 1:
                        result.Response = (new ValidationMsg())[ResponseCode.Thepromocodehasexpiredpleaseenteranewcode].Result;
                        break;
                    case 2:
                        result.Response = (new ValidationMsg())[ResponseCode.Thepromocodeyouenteredisincorccect].Result;
                        break;
                    case 3:
                        result.Response = (new ValidationMsg())[ResponseCode.Noprmocodeforthisnumber].Result;
                        break;
                    default:
                        result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                        break;
                }
            }
            else result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            return result;

        }


        public RedemptionTypeResult RedeemPromoCode(string promocode, string lang)
        {
            var result = new RedemptionTypeResult();
            if (IsLogin())
            {
                int reg = Convert.ToInt32(ClientContext.Instance["RegId"]);
                string ms = ClientContext.Instance["MSISDN"];
                var redemption = new Redemption { PromotionCode = promocode, Msisdn = ms, InviteeRegid = reg };
                redemption.RedeemPromoCode();

                switch (redemption.nResultCode)
                {
                    case 0:
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        var msgRedemption = GetRedemptionType(redemption.ServiceId, lang);

                        result.PromotionOfferDescription = msgRedemption.ServiceDescription;
                        result.PromotionOfferName = msgRedemption.ServiceName;
                        break;
                    case 1:
                        result.Response = (new ValidationMsg())[ResponseCode.Thepromocodeyouenteredisincorccect].Result;
                        break;
                    case 2:
                        result.Response = (new ValidationMsg())[ResponseCode.Youcantredeemthispromocodebecauseyouhavealreadysignedup].Result;
                        break;
                    case 3:
                        result.Response = (new ValidationMsg())[ResponseCode.YoucannotredeemthepromocodeforWhoinvitedfriends].Result;
                        break;
                    case 4:
                        result.Response = (new ValidationMsg())[ResponseCode.Youcantnotredeemyourownpromocodbutyoucansendittoallyourfriend].Result;
                        break;
                    //case 5:
                    //    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //    break;
                    //case 6:
                    //    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //    break;
                    case 8:
                        result.Response = (new ValidationMsg())[ResponseCode.Thepromocodehasexpiredpleaseenteranewcode].Result;
                        break;
                    default:
                        result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                        break;
                }
            }
            else result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            return result;
        }

        private msgRedemptionType GetRedemptionType(int? serviceid, string lang)
        {
            if (string.IsNullOrEmpty(lang))
            {
                lang = "en";
            }
            var msgRedemptiontype = new msgRedemptionType();
            string msg = string.Empty;
            using (var db = new WSCEntities())
            {
                var serviecType = db.PromotionType.FirstOrDefault(x => x.Id == serviceid);
                if (serviecType != null)
                {
                    msgRedemptiontype.MSGEnglish = serviecType.EnglishName;
                    msgRedemptiontype.Code = serviecType.Code;
                    if (lang.Trim().ToLower().Equals("ar", StringComparison.OrdinalIgnoreCase))
                    {
                        msgRedemptiontype.ServiceDescription = serviecType.ArabicDescription;
                        msgRedemptiontype.ServiceName = serviecType.ArabicName;
                    }
                    else
                    {
                        msgRedemptiontype.ServiceDescription = serviecType.EnglishDescription;
                        msgRedemptiontype.ServiceName = serviecType.EnglishName;
                    }
                }
            }
            return msgRedemptiontype;
        }

        public InviterDataResult GetInviterData()
        {
            var result = new InviterDataResult();
            if (IsLogin())
            {
                string msisdn = ClientContext.Instance["MSISDN"];
                var redemption = new Redemption { Msisdn = msisdn };
                result = redemption.GetInviterData();
                switch (redemption.nResultCode)
                {
                    case 0:
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        break;
                    case 1:
                        result.Response = (new ValidationMsg())[ResponseCode.Noredemptionwasfound].Result;
                        break;
                    default:
                        result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                        break;
                }
            }
            else result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            return result;
        }

        public InviteeDataResult GetAllInviteesMSISDN()
        {
            InviteeDataResult result = new InviteeDataResult();
            if (IsLogin())
            {
                int x = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var redemption = new Redemption { InviterRegid = x };
                result = redemption.GetAllInviteesMSISDN();
                switch (redemption.nResultCode)
                {
                    case 0:
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        break;
                    default:
                        result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                        break;
                }
            }
            else
            {
                result.Response = validationMsg[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public booleanResult SendResetPasswordEmail(string email) {
            var result = new booleanResult();
            return result;
            //SecurityManagement secMng = new SecurityManagement();
            //logindata.ValidationResponse = secMng.Login(LoginID, Password, out userdata);
            //logindata.Profile = userdata;



            //logindata.SessionID = logindata.ValidationResponse.SessionID;

            ////if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
            ////    logindata.MSISDN = ClientContext.Instance["MSISDN"];
            //if (logindata.ValidationResponse.loginStatus == LoginStatus.EmailAddressNotVerfied)
            //{
            //    var ConcurrentSessions = secMng.CheckConcurrentSessions();

            //    ClientContext.Instance.Add("IsLogin", "True");
            //    ClientContext.Instance.Add("IsConnected", "True");
            //    logindata.Response = validationMsg[ResponseCode.EmailNotVerifyed].Result;

            //    return logindata;
            //}

            //if (logindata.ValidationResponse.loginStatus == LoginStatus.Loggedin)
            //{
            //    //   var ConcurrentSessions = secMng.CheckConcurrentSessions();
            //    logindata.Profile = new UserProfileData()
            //    {
            //        FirstName = "virgin",
            //        LastName = "Test",
            //        EmailAddress = LoginID,
            //        Response = null

            //    };
            //    ClientContext.Instance.Add("IsLogin", "True");
            //    ClientContext.Instance.Add("IsConnected", "True");
            //    logindata.Response = validationMsg[ResponseCode.Success].Result;
            //    return logindata;
            //}
            //if (logindata.ValidationResponse.loginStatus == LoginStatus.WrongUserNameOrPassword)
            //{

            //    logindata.Response = validationMsg[ResponseCode.WrongUserNameOrPassword].Result;
            //    return logindata;
            //}
            //if (logindata.ValidationResponse.loginStatus == LoginStatus.yourPasswordIsNotSet)
            //{

            //    logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
            //    return logindata;
            //}

            //if (logindata.ValidationResponse.loginStatus == LoginStatus.NumberBlockedDueToFailureRetry)
            //{
            //    logindata.Response = validationMsg[ResponseCode.LoginBlocked].Result;
            //    logindata.Response.ErrorMessage = string.Format(logindata.Response.ErrorMessage, "your account will be released after " + BlockingDuration_in_min.ToString() + " minutes");
            //    logindata.ReleaseBlockedTime = ClientContext.Instance["ReleaseBlockedTime"];

            //    return logindata;
            //}
            //logindata.Response = validationMsg[ResponseCode.Failure].Result;
            //return logindata;

        }


        public booleanResult ResetPromoCodeRdemption()
        {
            var result = new booleanResult();
            if (IsLogin())
            {
                var redemption = new Redemption { Msisdn = ClientContext.Instance["MSISDN"], InviteeRegid = Convert.ToInt32(ClientContext.Instance["RegId"]), InviterRegid = Convert.ToInt32(ClientContext.Instance["RegId"]) };
                int resultCode = redemption.ResetPromoCodeRdemption();

                switch (resultCode)
                {
                    case 0:
                        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        result.result = true;
                        break;
                    default:
                        result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                        result.result = false;
                        break;
                }
            }
            else result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            return result;
        }

        public class msgRedemptionType
        {
            public string Code { get; set; }
            public string ServiceName { get; set; }
            public string ServiceDescription { get; set; }
            public string MSGEnglish { get; set; }
        }

        #endregion

    }
}





