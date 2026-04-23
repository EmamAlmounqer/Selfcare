using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.PasswordManagement;
using System.Configuration;
using System.Runtime.Remoting.Messaging;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LP.WSC.Micro.PasswordManagement.API.V2
{
    public class PasswordOperation : OperationBase
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static int waitToRetryGenerateDL = Convert.ToInt32(ConfigurationManager.AppSettings["waitToRetryGenerateDL"]);
        private string _URLForVerificationVVIP = System.Configuration.ConfigurationManager.AppSettings["URLForVerificationVVIP"];
        private static string _verficationCodeForVVIPExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeForVVIPExpiryPeriod"].ToString();
        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");

        private ResponseResult Result;
        private ValidationMsg validationMsg;
        internal PasswordOperation()
            : base()
        {
            Result = new ResponseResult();
            validationMsg = new ValidationMsg();

        }

        internal ResponseResult ChangePassword(string newPassword, string oldPassword)
        {
            using (var db = new WSCEntities())
            {
                string Email = string.Empty;
                if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                {
                    Email = ClientContext.Instance["Email"].Trim();
                }
                var user = db.Registration.FirstOrDefault(z => z.Email.Equals(Email, StringComparison.OrdinalIgnoreCase) && z.IsActive);
                if (user != null)
                {
                    if (string.IsNullOrWhiteSpace(user.Password))
                    {
                        var returnparam = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        returnparam.ErrorMessage = returnparam.ErrorMessage + " password may be not set.";
                        return returnparam;
                    }
                    if (user.Password == CommonSecurity.EncryptPassword(oldPassword))
                    {
                        if (CommonSecurity.EncryptPassword(newPassword) != user.Password)
                        {
                            if (CommonUtilites.ValidPassword(newPassword))
                            {
                                user.Password = CommonSecurity.EncryptPassword(newPassword);
                                db.SaveChanges();
                                CommonSession.ClearSessionsDBExceptSessionID(Email, ClientContext.APISessionId());
                            }
                            else
                            {
                                return (new ValidationMsg())[ResponseCode.RegPasswordInvalid].Result;
                            }
                        }
                        else
                        {
                            return (new ValidationMsg())[ResponseCode.NewPasswordSameAsOldPassword].Result;
                        }
                    }
                    else return (new ValidationMsg())[ResponseCode.OldPasswordInvalid].Result;
                }
                else return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                string DeviceId = string.Empty;
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                    DeviceId = HttpClientContext.Get("Virgin-Device-Id");
                else
                {
                    if (user != null && !string.IsNullOrEmpty(user.DeviceId))
                        DeviceId = user.DeviceId;
                }
                HttpClientContext.Add("uniqueDeviceId", Email);
                HttpClientContext.Add("ResponseCode", "Changed");
                return (new ValidationMsg())[ResponseCode.Success].Result;
            }
        }
        internal ResponseResult VerifyPassword(string Password)
        {
            using (var db = new WSCEntities())
            {
                string Email = string.Empty;
                if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                {
                    Email = ClientContext.Instance["Email"].Trim();

                }
                var user = db.Registration.FirstOrDefault(z => z.Email.Equals(Email, StringComparison.OrdinalIgnoreCase) && z.IsActive);
                if (user != null)
                {
                    if (user.Password != CommonSecurity.EncryptPassword(Password))
                    {
                        return (new ValidationMsg())[ResponseCode.OldPasswordInvalid].Result;
                    }

                }
                else return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
            }
            return (new ValidationMsg())[ResponseCode.Success].Result;
        }
        internal ResponseResult SendResetPasswordEmail(string email)
        {
            int regId = 0;
            string verficationCode = string.Empty;
            string BookedNumber = string.Empty;

            using (var db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

                if (user == null)//NOT REGISTERED EMAIL
                    return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;

                regId = user.ID;

                int blockDurationInMin = 0;
                if (CommonUtilites.CheckIsBlocked(user.ID, Core.Utilites.BusinessProcess.SendResetPasswordEmail, out blockDurationInMin))
                {
                    ResponseResult responseResult = new ResponseResult();
                    responseResult = (new ValidationMsg())[ResponseCode.LoginBlocked].Result;
                    responseResult.ErrorMessage = string.Format(responseResult.ErrorMessage, "your account will be released after " + blockDurationInMin.ToString() + " minutes");
                    return responseResult;
                }
                //GENERATE VERFICATION CODE
                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.RegID != 0 && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.resetPassword);
                if (ExistVerification != null)
                    verficationCode = ExistVerification.Code;
                else
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    //ADD RECORD TO VERFICATION TABLE
                    Verification verficationTbl = (new Verification
                    {
                        RegID = regId,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)MonitoredProcesses.resetPassword,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1

                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();
                }
                Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.initial);
                if (number != null)
                    BookedNumber = number.BookedNumber;
            }
            int responseCode = 0;
            for (int i = 0; i < waitToRetryGenerateDL; i++)
            {
                SendCodeToEmail(email, verficationCode, BookedNumber, out responseCode);
                if (responseCode == 0)
                    break;
                else
                    System.Threading.Thread.Sleep(500);
                if (waitToRetryGenerateDL - 1 == i)
                    LP.WSC.Core.Logs.Logs.IntegrationError("Generate DeepLink", "email=" + email + ",Number of Retry=" + waitToRetryGenerateDL.ToString());
            }
            if (responseCode == -1)
                return (new ValidationMsg())[ResponseCode.FailedToGenerateDeepLinking].Result;
            return (new ValidationMsg())[ResponseCode.Success].Result;
        }

        internal ResponseResult SetPassword(string MSISDNOrEmail, string code, string newPassword, string lang)
        {
            string _MSISDNOrEmail = "";
            string ChannelID = "";
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            if ((string)HttpClientContext.Get("ChannelID")/*(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/ != null)
            {
                ChannelID = (string)HttpClientContext.Get("ChannelID")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/;
            }
            using (var db = new WSCEntities())
            {

                //// Convert from Arabic Digit to English 
                //MSISDNOrEmail = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDNOrEmail);
                //if (code != null)
                //    code = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(code);
                /////////////////////////////////////////////////////////////////////////////////////

                if ((MSISDNOrEmail.StartsWith(COUNTRY_CODE) || MSISDNOrEmail.StartsWith("05") || MSISDNOrEmail.All(char.IsDigit)) && !MSISDNOrEmail.Contains('@'))
                {

                    if (!MSISDNOrEmail.StartsWith(COUNTRY_CODE))
                    {
                        MSISDNOrEmail = CommonUtilites.AddCountryCodeToMSISDN(MSISDNOrEmail);
                    }
                    Booked_Numbers MSISDNEmail = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDNOrEmail && ((x.BookingStatus == 1 && x.ReservationStatus == 3) || (x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)));
                    if (MSISDNEmail == null)
                    {
                        return (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    }
                    _MSISDNOrEmail = MSISDNEmail.Email;
                }
                else { _MSISDNOrEmail = MSISDNOrEmail; }



                Registration registration = db.Registration.OrderByDescending(x => x.DateTime).FirstOrDefault(p => p.Email.Equals(_MSISDNOrEmail, StringComparison.CurrentCultureIgnoreCase));
                if (registration != null)
                {
                    if (string.IsNullOrWhiteSpace(code))
                    {
                        //if (Convert.ToInt32(ClientContext.Instance["RegId"]) == registration.ID)
                        //{
                        if (!registration.IsEmailVerified || (registration.IsEmailVerified && (registration.AccountStatus == (int)AccountStatus.AccountRecovery || registration.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation)) || string.IsNullOrEmpty(code))
                        {
                            bool alreadyHasPassword = string.IsNullOrEmpty(registration.Password) ? false : true;
                            if (!alreadyHasPassword)
                            {
                                if (CommonUtilites.ValidPassword(newPassword))
                                {
                                    registration.Password = CommonSecurity.EncryptPassword(newPassword);
                                    //registration.IsEmailVerified = true;
                                    db.SaveChanges();
                                    if (string.IsNullOrEmpty(registration.Password))
                                    {
                                        Booked_Numbers bookedNumber = registration.Booked_Numbers.FirstOrDefault(p => p.RegId == registration.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit));
                                        if (bookedNumber != null)
                                        {
                                            HttpClientContext.Add("BookedNumber", bookedNumber.BookedNumber);
                                            HttpClientContext.Add("ResponseCode", "9");
                                        }
                                        else
                                            HttpClientContext.Add("BookedNumber", string.Empty);
                                    }
                                    else if (!alreadyHasPassword && string.IsNullOrEmpty(code))
                                    {
                                        HttpClientContext.Add("ResponseCode", "11"); // to stop sending email during sign up 
                                    }
                                    if (ChannelID.ToLower() != "web")
                                    {
                                        string APISessionId = ClientContext.APISessionId();
                                        System.Threading.Tasks.Task.Run(() =>
                                        CommonSession.ClearSessionsDBExceptSessionID(registration.Email, APISessionId));

                                        //System.Threading.Tasks.Task.Run(() => 
                                        //CommonSession.ClearSessionsDBExceptSessionID(registration.Email, ClientContext.APISessionId()));
                                    }
                                    return (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                else
                                {
                                    return (new ValidationMsg())[ResponseCode.RegPasswordInvalid].Result;
                                }
                            }
                            else
                            {
                                return (new ValidationMsg())[ResponseCode.YouAlreadyHavePassword].Result;
                            }
                        }
                        //}

                        //else
                        //{
                        //    return (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                        //}
                    }
                    else
                    {
                        Verification verficationTbl = registration.Verification.Where(p => p.MonitoredProcessID == (int)MonitoredProcesses.resetPassword || p.MonitoredProcessID == (int)MonitoredProcesses.ResetPasswordOTP).OrderByDescending(p => p.ID).FirstOrDefault();
                        if (verficationTbl != null || AllowTestEnviromentRegisterationOTP)
                        {
                            if (verficationTbl.Code == code || (AllowTestEnviromentRegisterationOTP && TestEnviromentRegisterationOTP == code))
                            {
                                HttpClientContext.Add("uniqueDeviceId", _MSISDNOrEmail);

                                if ((verficationTbl.ExpiryDate > DateTime.Now && verficationTbl.Status == 1) || (AllowTestEnviromentRegisterationOTP && TestEnviromentRegisterationOTP == code))
                                {
                                    if (CommonUtilites.ValidPassword(newPassword))
                                    {
                                        verficationTbl.Registration.Password = CommonSecurity.EncryptPassword(newPassword);
                                        verficationTbl.Registration.IsEmailVerified = true;
                                        verficationTbl.Status = 2;
                                        verficationTbl.UpdateTime = DateTime.Now;
                                        db.SaveChanges();

                                        //for notification call in case of reset or OTP
                                        HttpClientContext.Add("ResponseCode", "Changed");

                                        if (string.IsNullOrEmpty(verficationTbl.Registration.Password))
                                        {
                                            Booked_Numbers bookedNumber = verficationTbl.Registration.Booked_Numbers.FirstOrDefault(p => p.RegId == verficationTbl.Registration.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit) || (p.ReservationStatus == (int)ReservationType.commitToChangeNumber || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                                            if (bookedNumber != null)
                                            {
                                                HttpClientContext.Add("BookedNumber", bookedNumber.BookedNumber);
                                                HttpClientContext.Add("ResponseCode", "9");
                                            }
                                            else
                                                HttpClientContext.Add("BookedNumber", string.Empty);
                                        }
                                        if (ChannelID.ToLower() != "web")
                                        {
                                            System.Threading.Tasks.Task.Run(() => CommonSession.ClearSessionsDBExceptSessionID(verficationTbl.Registration.Email, ClientContext.APISessionId()));
                                        }
                                    }
                                    else
                                    {
                                        return (new ValidationMsg())[ResponseCode.RegPasswordInvalid].Result;
                                    }
                                }
                                else
                                {
                                    return (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                                }
                            }
                            else
                            {
                                return (new ValidationMsg())[ResponseCode.InvalidCode].Result;
                            }
                        }
                        else
                        {

                            return (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                        }
                    }
                }
                else
                {
                    return (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
                return (new ValidationMsg())[ResponseCode.Success].Result;
                Task.Run(() => CommonUtilites.CallNotification("Set", null, _MSISDNOrEmail, "Remind_Set_Payment"));
            }
        }

        private ResponseResult SendCodeToEmail(string Email, string code, string BookedNumber, out int responseCode)
        {
            responseCode = 0;
            string screenName = string.Empty;
            bool isUserLoggedin = false;
            string deviceID = string.Empty;
            NotificationEngine notification = new NotificationEngine();
            if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                deviceID = HttpClientContext.Get("Virgin-Device-Id");
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                isUserLoggedin = true;
            }
            using (WSCEntities db = new WSCEntities())
            {
                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.Email == Email);
                if (!string.IsNullOrEmpty(deviceID) && registrationTbl == null)
                    registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == deviceID);
                if ((registrationTbl.DeviceId != null && registrationTbl.Booked_Numbers.Where(p => p.ReservationStatus == (int)ReservationType.initial).Count() >= 1) && !isUserLoggedin)
                    screenName = "secondary";
                else
                {
                    screenName = "primary";
                }
                DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                List<@params> param = new List<@params>();
                string Url = string.Empty;
                bool IsSocialLogin = false;
                if (ClientContext.Instance != null && ClientContext.Instance["IsSocialLogin"] != null)
                {
                    IsSocialLogin = Convert.ToBoolean(ClientContext.Instance["IsSocialLogin"]);
                }
                else
                {
                    IsSocialLogin = db.RegistrationLoginProvider.Any(p => p.RegId == registrationTbl.ID);
                }
                try
                {
                    if (!string.IsNullOrEmpty(registrationTbl.Password) || IsSocialLogin)
                    {
                        param.Add(new @params { key = "email", value = Email });
                        param.Add(new @params { key = "verification_code", value = code });
                        if (!IsSocialLogin)
                        {
                            if (string.IsNullOrEmpty(registrationTbl.Password))
                            {
                                Url = deepLinkingGeneration.GetDeepLinking(screenName, "set_password", param);
                                HttpClientContext.Add("ResponseCode", "9");
                            }
                            else
                            {
                                Url = deepLinkingGeneration.GetDeepLinking(screenName, "forgot_password", param);
                                HttpClientContext.Add("ResponseCode", "10");
                            }
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(registrationTbl.Password))
                            {
                                Url = deepLinkingGeneration.GetDeepLinking(screenName, "set_password", param);
                                HttpClientContext.Add("ResponseCode", "9");
                            }
                            else
                            {
                                Url = deepLinkingGeneration.GetDeepLinking(screenName, "forgot_password", param);
                                HttpClientContext.Add("ResponseCode", "10");
                            }
                        }

                        HttpClientContext.Add("URl_ForgotPassword_DP", Url);
                        List<EventParam> parameterList = new List<EventParam>();
                        PostEventData postEventData = new PostEventData();
                        postEventData.EventParam.Add(new EventParam() { Name = "URl_ForgotPassword_DP", Value = HttpClientContext.Get("URl_ForgotPassword_DP") });
                        postEventData.EventParam.Add(new EventParam() { Name = "BookedNumber", Value = BookedNumber });
                        postEventData.EventParam.Add(new EventParam() { Name = "Lang", Value = HttpClientContext.Get("Lang") });

                        Task.Run(() => notification.CallNotification("Password/ResetPasswordEmail", Email, postEventData, HttpClientContext.Get("ResponseCode")).GetAwaiter().GetResult());

                    }
                    else
                    {
                        param.Add(new @params { key = "email", value = Email });
                        param.Add(new @params { key = "code", value = code });
                        Url = deepLinkingGeneration.GetDeepLinking("email_verification", "verify_email", param);
                        HttpClientContext.Add("URl_VerificationCode_DP", Url);

                        List<EventParam> parameterList = new List<EventParam>();
                        PostEventData postEventData = new PostEventData();
                        postEventData.EventParam.Add(new EventParam() { Name = "URl_VerificationCode_DP", Value = HttpClientContext.Get("URl_VerificationCode_DP") });
                        postEventData.EventParam.Add(new EventParam() { Name = "BookedNumber", Value = BookedNumber });
                        postEventData.EventParam.Add(new EventParam() { Name = "Lang", Value = HttpClientContext.Get("Lang") });
                        notification.CallNotification("Password/ResetPasswordEmail", Email, postEventData, HttpClientContext.Get("ResponseCode")).GetAwaiter().GetResult();

                    }
                }
                catch
                {
                    responseCode = -1;
                }
                string DeviceId = string.Empty;
                if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    DeviceId = HttpClientContext.Get("Virgin-Device-Id");
                else
                    DeviceId = registrationTbl.DeviceId;
                HttpClientContext.Add("uniqueDeviceId", Email);
                HttpClientContext.Add("BookedNumber", BookedNumber);




                return (new ValidationMsg())[ResponseCode.Success].Result;
            }
        }

        internal ResponseResult ValidateVerificationCode(string code, string Email)
        {
            ResponseResult responseResult = new ResponseResult();
            string email = null;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                using (var db = new WSCEntities())
                {
                    Registration reg = db.Registration.FirstOrDefault(p => p.Email == Email);
                    if (reg != null)
                    {
                        email = reg.Email;
                    }
                    else
                    {
                        responseResult = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                        return responseResult;
                    }
                }
            }
            using (var db = new WSCEntities())
            {

                var verficationTbl = db.Verification.OrderByDescending(z => z.CodeDateTime).FirstOrDefault(x => x.Registration.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) && x.Code == code);
                if (verficationTbl != null)
                {
                    if (verficationTbl.Code == code)
                    {
                        if (verficationTbl.ExpiryDate > DateTime.Now && verficationTbl.Status == 1)
                        {
                            if (verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.resetPassword || verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode || verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode)
                            {
                                verficationTbl.Registration.IsEmailVerified = true;
                                db.SaveChanges();
                            }
                            HttpClientContext.Add("ResponseCode", "8");
                            return (new ValidationMsg())[ResponseCode.Success].Result;
                        }
                        else
                        {
                            return (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        }
                    }
                    else
                    {
                        return (new ValidationMsg())[ResponseCode.InvalidCode].Result;
                    }
                }
                else
                {

                    return (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
            }
        }

        internal ResponseResult SendVerificationCode(string email)
        {
            int regId = 0;
            string verficationCode = string.Empty;
            string BookedNumber = string.Empty;
            Registration user = null;

            using (WSCEntities db = new WSCEntities())
            {
                #region ---------Getting User Details----------

                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    user = db.Registration.FirstOrDefault(x => x.ID == regId);
                }
                else if (!string.IsNullOrEmpty(email))
                {
                    user = db.Registration.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                }

                if (user == null)
                {
                    return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                }


                regId = user.ID;

                Booked_Numbers number = user.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit);
                if (number != null)
                    BookedNumber = number.BookedNumber;

                #endregion ---------Getting User Details----------

                #region --------- Check Is User Blocked ----------

                int blockDurationInMin = 0;
                if (Core.Utilites.CommonUtilites.CheckIsBlocked(user.ID, Core.Utilites.BusinessProcess.SendVerificationCode, out blockDurationInMin))
                {
                    return (new ValidationMsg())[ResponseCode.Blocked].Result;
                }

                #endregion --------- Check Is User Blocked ----------

                #region --------- Save Update-Email-Request and Generate verficationCode ----------

                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode);
                if (ExistVerification != null)
                    verficationCode = ExistVerification.Code;
                else
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    //ADD RECORD TO VERFICATION TABLE
                    Verification verficationTbl = (new Verification
                    {
                        RegID = regId,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)MonitoredProcesses.VerificationCode,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1
                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();
                }

                #endregion --------- Save Update-Email-Request and Generate verficationCode ----------

            }

            #region ---------Generate Deeplink & Notification Parameters----------


            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            HttpClientContext.Add("uniqueDeviceId", email);
            HttpClientContext.Add("BookedNumber", BookedNumber);
            param.Add(new @params { key = "email", value = email });
            param.Add(new @params { key = "code", value = verficationCode });
            string Url = deepLinkingGeneration.GetDeepLinking("profile", "verify_email_only", param);
            HttpClientContext.Add("URl_VerificationCode_DP", Url);

            #endregion ---------Generate Deeplink & Notification Parameters----------

            return (new ValidationMsg())[ResponseCode.Success].Result;
        }

        public ResponseResult SendVerificationCodeForVVIPCustomer(string email)
        {
            int regId = 0;
            string verficationCode = string.Empty;
            string BookedNumber = string.Empty;
            Registration user = null;
            ResponseResult result = new ResponseResult();
            using (WSCEntities db = new WSCEntities())
            {
                #region ---------Getting User Details----------


                if (string.IsNullOrEmpty(email))
                {
                    result = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    return result;
                }
                user = db.Registration.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && x.IsActive);
                if (user == null)
                {
                    result = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    return result;
                }
                if (!user.IsActive)
                {
                    result = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                    return result;
                }
                regId = user.ID;
                Booked_Numbers number = user.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit);
                if (number != null)
                    BookedNumber = number.BookedNumber;

                #endregion ---------Getting User Details----------

                #region --------- Check Is User Blocked ----------

                int blockDurationInMin = 0;
                if (Core.Utilites.CommonUtilites.CheckIsBlocked(user.ID, Core.Utilites.BusinessProcess.SendVerificationCode, out blockDurationInMin))
                {
                    result = (new ValidationMsg())[ResponseCode.Blocked].Result;
                    return result;
                }

                #endregion --------- Check Is User Blocked ----------

                #region --------- Generate verficationCode ----------

                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode);
                if (ExistVerification != null)
                    verficationCode = ExistVerification.Code;
                else
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    //ADD RECORD TO VERFICATION TABLE
                    Verification verficationTbl = (new Verification
                    {
                        RegID = regId,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)MonitoredProcesses.VerificationCode,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(_verficationCodeForVVIPExpiryPeriod)),
                        Status = 1
                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();
                }

                #endregion --------- Generate verficationCode ----------

                #region --------- Notification Parameters----------

                HttpClientContext.Add("uniqueDeviceId", email);
                HttpClientContext.Add("BookedNumber", BookedNumber);
                HttpClientContext.Add("DP_Verification_VVIP_URL", _URLForVerificationVVIP + verficationCode + "&email=" + email);

                #endregion --------- Notification Parameters----------

            }
            result = (new ValidationMsg())[ResponseCode.Success].Result;
            return result;
        }

        public ResponseResult ResetPasswordOTP(string MSISDNOrEmail)
        {
            if (MSISDNOrEmail != null)
            {
                bool IsEmail = false;
                string _MSISDNOrEmail;
                Booked_Numbers MSISDNEmail = null;
                using (WSCEntities db = new WSCEntities())
                {
                    // Convert from Arabic Digit to English 
                    MSISDNOrEmail = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDNOrEmail);
                    ///////////////////////////////////////////////////////////////////////////////////

                    if (MSISDNOrEmail.StartsWith(COUNTRY_CODE) || MSISDNOrEmail.StartsWith("05") || MSISDNOrEmail.StartsWith("+966") || MSISDNOrEmail.StartsWith("57") || MSISDNOrEmail.All(char.IsDigit) && !MSISDNOrEmail.Contains('@'))
                    {

                        if (!MSISDNOrEmail.StartsWith(COUNTRY_CODE))
                        {
                            MSISDNOrEmail = CommonUtilites.AddCountryCodeToMSISDN(MSISDNOrEmail);
                        }
                        MSISDNEmail = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDNOrEmail && ((x.BookingStatus == 1 && x.ReservationStatus == 3) || (x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)));
                        if (MSISDNEmail == null)
                        {
                            MSISDNEmail = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDNOrEmail && ((x.BookingStatus == 0 && x.ReservationStatus == 3) || x.ReservationStatus == (int)ReservationType.initial));
                            if (MSISDNEmail != null)
                                return (new ValidationMsg())[ResponseCode.CompleteYourOnboarding].Result;
                            else
                                return (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        }
                        if (MSISDNEmail.Email == null && MSISDNEmail.ReservationStatus == 3)
                        {
                            return (new ValidationMsg())[ResponseCode.CompleteYourOnboarding].Result;
                        }
                        _MSISDNOrEmail = MSISDNEmail.Email;
                    }
                    else
                    {
                        _MSISDNOrEmail = MSISDNOrEmail;
                        IsEmail = true;
                    }
                    int regId;
                    string verficationCode = string.Empty;
                    ResponseResult Response = new ResponseResult();


                    var user = db.Registration.FirstOrDefault(y => y.Email == _MSISDNOrEmail && y.IsActive == true && y.ID == MSISDNEmail.RegId);

                    Booked_Numbers PrimaryNumber = null;
                    if (user != null) PrimaryNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == _MSISDNOrEmail && x.RegId == user.ID && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                    if (PrimaryNumber == null && !db.Booked_Numbers.Any(x => x.Email == _MSISDNOrEmail && ((x.ReservationStatus == 3 && x.BookingStatus == 1) || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber)))
                    {
                        return (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                    }

                    regId = user.ID;
                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ResetPasswordOTP);
                    if (ExistVerification != null)
                    {
                        if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                        {
                            return (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                        }
                        ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                        if (ExistVerification.RetryCount > RetryRequestOTPCount)
                        {
                            ExistVerification.RetryCount = 1;
                        }
                        ExistVerification.LastRetryDatetime = DateTime.Now;
                        verficationCode = ExistVerification.Code;
                        db.SaveChanges();

                    }
                    else
                    {
                        int retryCount = 1;
                        Verification oldVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ResetPasswordOTP);
                        if (oldVerification != null)
                        {
                            if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                            {
                                return (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            }
                            retryCount = (oldVerification.RetryCount ?? 1) + 1;
                            if (retryCount > RetryRequestOTPCount)
                            {
                                retryCount = 1;
                            }
                        }

                        verficationCode = CommonUtilites.GeneratePin();
                        //ADD RECORD TO VERFICATION TABLE
                        Verification verficationTbl = (new Verification
                        {
                            RegID = regId,
                            Code = verficationCode,
                            CodeDateTime = DateTime.Now,
                            MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.ResetPasswordOTP,
                            ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                            Status = 1,
                            RetryCount = retryCount,
                            LastRetryDatetime = DateTime.Now
                        });
                        db.Verification.Add(verficationTbl);
                        db.SaveChanges();
                    }

                    if (IsEmail)
                    {
                        int responseCode;
                        SendCodeToEmail(user.Email, verficationCode, PrimaryNumber.BookedNumber, out responseCode);
                    }
                    else
                    {
                        //NotificationEngine notification = new NotificationEngine();
                        HttpClientContext.Add("ResponseCode", "OTP");
                        HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);
                        HttpClientContext.Add("uniqueDeviceId", PrimaryNumber.BookedNumber);
                        HttpClientContext.Add("VerficationCode", verficationCode);
                        //HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));
                        //List<@params> param = new List<@params>();

                        HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));

                        //param.Add(new @params { key = "email", value = PrimaryNumber.Email });
                        //param.Add(new @params { key = "code", value = verficationCode });

                        //List<EventParam> parameterList = new List<EventParam>();
                        //PostEventData postEventData = new PostEventData();
                        //postEventData.EventParam.Add(new EventParam() { Name = "BookedNumber", Value = PrimaryNumber.BookedNumber });
                        //postEventData.EventParam.Add(new EventParam() { Name = "VerficationCode", Value = verficationCode });
                        //postEventData.EventParam.Add(new EventParam() { Name = "Lang", Value = HttpClientContext.Get("Lang") });
                        //notification.CallNotification("Password/ResetPassword", PrimaryNumber.BookedNumber, postEventData, HttpClientContext.Get("ResponseCode")).GetAwaiter().GetResult();
                    }


                    return (new ValidationMsg())[ResponseCode.Success].Result;

                    //}

                    //return (new ValidationMsg())[ResponseCode.FAILED].Result;

                }
            }
            else
            {
                return (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
            }
        }


    }
}

