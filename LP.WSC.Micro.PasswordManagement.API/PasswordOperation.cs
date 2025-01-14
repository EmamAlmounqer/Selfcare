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

namespace LP.WSC.Micro.PasswordManagement.API
{
    public class PasswordOperation : OperationBase
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static int waitToRetryGenerateDL = Convert.ToInt32(ConfigurationManager.AppSettings["waitToRetryGenerateDL"]);
        private string _URLForVerificationVVIP = System.Configuration.ConfigurationManager.AppSettings["URLForVerificationVVIP"];
        private static string _verficationCodeForVVIPExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeForVVIPExpiryPeriod"].ToString();

        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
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
                                string sSessionid = ClientContext.APISessionId();
                                user.Password = CommonSecurity.EncryptPassword(newPassword);
                                db.SaveChanges();
                                System.Threading.Tasks.Task.Run(() => CommonSession.ClearSessionsDBExceptSessionID(Email, sSessionid));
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

        internal ResponseResult SetPassword(string email, string code, string newPassword, string lang)
        {
            string ChannelID = "";
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            if ((string)HttpClientContext.Get("ChannelID")/*(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/ != null)
            {
                ChannelID = (string)HttpClientContext.Get("ChannelID")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/;
            }
            using (var db = new WSCEntities())
            {
                Registration registration = db.Registration/*.OrderByDescending(x=>x.DateTime)*/.FirstOrDefault(p => p.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase));
                if (registration != null)
                {

                    if (string.IsNullOrWhiteSpace(code))
                    {

                        if (ClientContext.Instance["Email"] == email)
                        {
                            if (!registration.IsEmailVerified || (registration.IsEmailVerified && (registration.AccountStatus == (int)AccountStatus.AccountRecovery || registration.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation)) || string.IsNullOrEmpty(code))
                            {
                                bool alreadyHasPassword = string.IsNullOrEmpty(registration.Password) ? false : true;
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
                                       /* System.Threading.Tasks.Task.Run(() =>*/ CommonSession.ClearSessionsDBExceptSessionID(registration.Email, APISessionId)/*)*/;
                                    }
                                    return (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                                else
                                {
                                    return (new ValidationMsg())[ResponseCode.RegPasswordInvalid].Result;
                                }
                            }
                        }
                        else
                        {
                            return (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                        }
                    }
                    else
                    {
                        Verification verficationTbl = registration.Verification.Where(p => p.MonitoredProcessID == (int)MonitoredProcesses.resetPassword).OrderByDescending(p => p.ID).FirstOrDefault();
                        if (verficationTbl != null)
                        {
                            if (verficationTbl.Code == code || (AllowTestEnviromentRegisterationOTP && code == TestEnviromentRegisterationOTP))
                            {
                                HttpClientContext.Add("uniqueDeviceId", email);

                                if ((verficationTbl.ExpiryDate > DateTime.Now && verficationTbl.Status == 1) || (AllowTestEnviromentRegisterationOTP && code == TestEnviromentRegisterationOTP))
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
                                            Booked_Numbers bookedNumber = verficationTbl.Registration.Booked_Numbers.FirstOrDefault(p => p.RegId == verficationTbl.Registration.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber || p.ReservationStatus == (int)ReservationType.commitToChangeNumber));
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
                                           /* System.Threading.Tasks.Task.Run(() =>*/ CommonSession.ClearSessionsDBExceptSessionID(verficationTbl.Registration.Email, ClientContext.APISessionId())/*)*/;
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
                
            }
        }

        private ResponseResult SendCodeToEmail(string Email, string code, string BookedNumber, out int responseCode)
        {
            responseCode = 0;
            string screenName = string.Empty;
            bool isUserLoggedin = false;
            string deviceID = string.Empty;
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

                    }
                    else
                    {
                        param.Add(new @params { key = "email", value = Email });
                        param.Add(new @params { key = "code", value = code });
                        Url = deepLinkingGeneration.GetDeepLinking("email_verification", "verify_email", param);
                        HttpClientContext.Add("URl_VerificationCode_DP", Url);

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
                CommonUtilites.CallNotification("ResetPasswordEmail", null, Email, null);
                return (new ValidationMsg())[ResponseCode.Success].Result;
            }
        }

        internal ResponseResult ValidateVerificationCode(string code, string MSISDNOrEmail)
        {
            VerificationOTP verficationTblOTP = null;
            bool allowTestOTP = bool.Parse(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
            string TestOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"];
            bool IsEmail = false;
            ResponseResult responseResult = new ResponseResult();
            string email = null;
            //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{
            //    email = ClientContext.Instance["Email"].Trim();
            //}
            //else
            //{
            string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
            using (var db = new WSCEntities())
            {
                // Convert from Arabic Digit to English 
                code = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(code);
                MSISDNOrEmail = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDNOrEmail);
                ///////////////////////////////////////////////////////////////////////////////////


                if (MSISDNOrEmail.StartsWith(COUNTRY_CODE) || MSISDNOrEmail.StartsWith("05") || MSISDNOrEmail.StartsWith("57") || MSISDNOrEmail.StartsWith("+966") || MSISDNOrEmail.All(char.IsDigit) && !MSISDNOrEmail.Contains('@'))
                {

                    if (!MSISDNOrEmail.StartsWith(COUNTRY_CODE))
                    {
                        MSISDNOrEmail = CommonUtilites.AddCountryCodeToMSISDN(MSISDNOrEmail);
                    }
                    Booked_Numbers MSISDNEmail = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDNOrEmail && x.BookingStatus == 1 && x.ReservationStatus == 3);
                    if (MSISDNEmail == null)
                    {

                        VerificationOTP ValidateOTP = db.VerificationOTP.FirstOrDefault(x => x.MSISDN == MSISDNOrEmail && x.Code == code);
                        if (ValidateOTP != null || (AllowTestEnviromentRegisterationOTP && code == TestEnviromentRegisterationOTP))
                        {
                            if ((ValidateOTP != null && ValidateOTP.ExpiryDate > DateTime.Now && ValidateOTP.Status == 1) || (AllowTestEnviromentRegisterationOTP && code == TestEnviromentRegisterationOTP))
                            {
                                // update status to be used
                                ValidateOTP.Status = 0;
                                //db.SaveChanges();

                                HttpClientContext.Add("ResponseCode", "8");
                                return (new ValidationMsg())[ResponseCode.Success].Result;
                            }
                            else
                            {
                                return (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                            }

                        }
                        else { return (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result; }

                        }
                        email = MSISDNEmail.Email;
                    }
                    else
                    {
                        email = MSISDNOrEmail;
                        IsEmail = true;
                    }

            }

            //}


            using (var db = new WSCEntities())
            {
                //VerificationOTP verficationTblOTP = null;
                //bool allowTestOTP = bool.Parse(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
                //string TestOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"];

                var verficationTbl = db.Verification.OrderByDescending(z => z.CodeDateTime).FirstOrDefault(x => x.Registration.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) && x.Code == code);
                if (verficationTbl == null)
                {

                    if (IsEmail)
                    {
                        Booked_Numbers UserNumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == MSISDNOrEmail && x.BookingStatus == 1 && x.ReservationStatus == 3 && x.IsPrimary);
                        verficationTblOTP = db.VerificationOTP.OrderByDescending(z => z.CodeDateTime).FirstOrDefault(x => x.Code == code /*&& x.ExpiryDate > DateTime.Now*/ && x.MSISDN == UserNumber.BookedNumber);
                    }
                    else
                    {
                        verficationTblOTP = db.VerificationOTP.OrderByDescending(z => z.CodeDateTime).FirstOrDefault(x => x.Code == code /*&& x.ExpiryDate > DateTime.Now*/ && x.MSISDN == MSISDNOrEmail);
                    }

                }
                if (verficationTbl != null)
                {
                    if (verficationTbl.Code == code || (AllowTestEnviromentRegisterationOTP && code == TestEnviromentRegisterationOTP))
                    {
                        if ((verficationTbl.ExpiryDate > DateTime.Now && verficationTbl.Status == 1) || (AllowTestEnviromentRegisterationOTP && code == TestEnviromentRegisterationOTP))
                        {
                            if (verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.resetPassword || verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode || verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode)
                            {
                                verficationTbl.Status = 0;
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
                else if (verficationTblOTP != null)
                {
                    if (verficationTblOTP.Code == code)
                    {
                        if (verficationTblOTP.ExpiryDate > DateTime.Now && verficationTblOTP.Status == 1)
                        {
                            ////if (verficationTblOTP.MonitoredProcessID == (int)MonitoredProcesses.resetPassword || verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode || verficationTbl.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode)
                            ////{
                            //verficationTbl.Registration.IsEmailVerified = true;
                            //db.SaveChanges();
                            ////}
                            verficationTblOTP.Status = 0;
                            db.SaveChanges();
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
                else if (AllowTestEnviromentRegisterationOTP && TestEnviromentRegisterationOTP == code)
                {
                    Registration reg = db.Registration.FirstOrDefault(p => p.Email == email);
                    if(reg!=null)
                    {
                        reg.IsEmailVerified = true;
                        db.SaveChanges();
                    }
                    
                    HttpClientContext.Add("ResponseCode", "8");
                    return (new ValidationMsg())[ResponseCode.Success].Result;


                }
                else
                {
                    return (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                }
            }
            //}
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

        public ResponseResult ResetPasswordOTP(string MSISDN)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int regId;
                string verficationCode = string.Empty;
                ResponseResult Response = new ResponseResult();

                // Convert from Arabic Digit to English 
                MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
                ///////////////////////////////////////////////////////////////////////////////////


                var user1 = db.Booked_Numbers.FirstOrDefault(z => z.BookedNumber.Equals(MSISDN) && z.ReservationStatus == 3);
                var user = db.Registration.FirstOrDefault(y => y.ID == user1.RegId);
                regId = user.ID;

                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ResetPasswordOTP);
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
                        MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.ResetPasswordOTP,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                        Status = 1
                    });
                    db.Verification.Add(verficationTbl);
                    db.SaveChanges();
                }
                HttpClientContext.Add("ResponseCode", "OTP");
                HttpClientContext.Add("uniqueDeviceId", MSISDN);
                HttpClientContext.Add("VerficationCode", verficationCode);

                return (new ValidationMsg())[ResponseCode.Success].Result;

                //}

                return (new ValidationMsg())[ResponseCode.FAILED].Result;

            }
        }
    }
}

