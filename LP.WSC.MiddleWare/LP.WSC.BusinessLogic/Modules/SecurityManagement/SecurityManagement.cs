using System;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.BusinessLogic.Modules.SessionsManagement;
using LP.WSC.BusinessLogic.VMNobillAPIs;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using System.Collections.Generic;
using LP.Core.Utilities.Logging;
using LP.Utilities;

namespace LP.WSC.BusinessLogic.Modules.SecurityManagement
{
    public class SecurityManagement
    {
        private int stringTotalAllowedAttempts = int.Parse(ConfigurationManager.AppSettings["stringTotalAllowedAttempts"] ?? "3");
        private int BlockingDuration_in_min = int.Parse(ConfigurationManager.AppSettings["BlockingDuration_in_min"] ?? "15");
        private string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string DefaultLoginCode = ConfigurationManager.AppSettings["DefaultLoginCode"];
        private int LoginCodeExpiryTime = Convert.ToInt32(ConfigurationManager.AppSettings["LoginCodeExpiryTime"].Trim());
        private string CRMValidResult = ConfigurationManager.AppSettings["CRMValidResult"];
        private string SENDER_EMAIL = ConfigurationManager.AppSettings["EMAIL_SENDER_Address"].ToString();
        private string WSC_SMTP_HOST = ConfigurationManager.AppSettings["WSC_SMTP_HOST"].ToString();
        private string WSC_SMTP_PORT = ConfigurationManager.AppSettings["WSC_SMTP_PORT"].ToString();
        private string NUMBER_BOOKING_SMTP_USERNAME = ConfigurationManager.AppSettings["NUMBER_BOOKING_SMTP_USERNAME"].ToString();
        private string NUMBER_BOOKING_SMTP_PASSWORD = ConfigurationManager.AppSettings["NUMBER_BOOKING_SMTP_PASSWORD"].ToString();
        private string SNOWITE_URL_WS = ConfigurationManager.AppSettings["SNOWITE_URL_WS"];
        private string SW_DEVELOPER_ID = ConfigurationManager.AppSettings["SW_DEVELOPER_ID"];
        private string SW_PRIVATE_KEY = ConfigurationManager.AppSettings["SW_PRIVATE_KEY"];
        private string initsession = ConfigurationManager.AppSettings["initsession"];
        private string startsession = ConfigurationManager.AppSettings["startsession"];
        private string SnowWitePasswordLength = ConfigurationManager.AppSettings["SnowWitePasswordLength"];
        private string AddBuddy = ConfigurationManager.AppSettings["AddBuddy"];
        private string SnowWiteFirstName = ConfigurationManager.AppSettings["SnowWiteFirstName"];
        private string SnowWiteLastName = ConfigurationManager.AppSettings["SnowWiteLastName"];
        private string DeleteBuddy = ConfigurationManager.AppSettings["DeleteBuddy"];
        private string SnowWiteLoginURL = ConfigurationManager.AppSettings["SnowWiteLoginURL"];
        private string SnowWiteAddSubscriptions = ConfigurationManager.AppSettings["SnowWiteAddSubscriptions"];
        private string SnowWiteSubscriptionID = ConfigurationManager.AppSettings["SnowWiteSubscriptionID"];
        private string Enable_Lock_Mechanism = ConfigurationManager.AppSettings["Enable_Lock_Mechanism"];
        //private string Registeration_PrepaidCutomerService = ConfigurationManager.AppSettings["Registeration_PrepaidCutomerService"].ToString();
        //private string Registeration_PostpaidCutomerService = ConfigurationManager.AppSettings["Registeration_PostpaidCutomerService"].ToString();
        //private string Registeration_CutomerServiceExceptionEmail = ConfigurationManager.AppSettings["Registeration_CutomerServiceExceptionEmail"].ToString();
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int CommitedWaitingPayment = (int)ReservationType.CommitedWaitingPayment;
        private int Termination = (int)ReservationType.Termination;


        public RegistrationValidationResponse Login(string Email, string Password, out UserProfileData UserProfileData)
        {

            RegistrationValidationResponse Response = new RegistrationValidationResponse();
            Response.Result = new StatusInformation();
            Response.Result.Status = StatusCode.Valid;
            UserProfileData = null;
            string NewSessionId = HttpContext.Current.Items["APISessionId"].ToString();

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(z => z.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).FirstOrDefault();

                RegistrationStatus VmAccountStatus = null;
                if (user != null)
                {
                    VmAccountStatus =
                       user.RegistrationStatus.OrderByDescending(z => z.ID).FirstOrDefault();
                }
                bool VmAccountStatusIsnull = false;
                bool IsUnbolcked = false;
                if (VmAccountStatus == null)
                {
                    IsUnbolcked = true;
                    VmAccountStatusIsnull = true;
                    if (user != null)
                    {
                        VmAccountStatus = new RegistrationStatus() { RegID = user.ID, TotalAttempts = 0, DateTime = DateTime.Now.AddMinutes(-2 * BlockingDuration_in_min) };
                        VmAccountStatus.Registration = user;
                    }
                }
                else
                {
                    if (VmAccountStatus.DateTime.Value.AddMinutes(BlockingDuration_in_min) <= DateTime.Now || VmAccountStatus.TotalAttempts < stringTotalAllowedAttempts)
                    {
                        IsUnbolcked = true;
                    }
                }


                if (user != null)
                {
                    if (string.IsNullOrEmpty(user.Password))
                    {
                        Response.Email = null;
                        Response.loginStatus = LoginStatus.yourPasswordIsNotSet;
                        return Response;
                    }
                    if ((DecryptPassword(user.Password) == Password || string.IsNullOrWhiteSpace(Password)) && IsUnbolcked)
                    {

                        if (string.IsNullOrWhiteSpace(Password))
                        {
                            ClientContext.Instance.Add("PasswordNotSet", "True");

                        }
                        else
                            ClientContext.Instance.Add("PasswordNotSet", "False");

                        if (user.RegistrationStatus.Count > 0)
                        {
                            db.RegistrationStatus.Remove(VmAccountStatus);
                            user.AcountStatus = (int)StatusCode.RegisteredInWSC;
                            db.SaveChanges();
                        }

                        Response.loginStatus = LoginStatus.Loggedin;



                        Response.SessionID = NewSessionId;
                        ClientContext.APISessionId(NewSessionId);
                        if (ClientContext.Instance == null)
                            ClientContext.Instance = new APISession();
                        ClientContext.Instance.Add("RegId", user.ID.ToString());
                        ClientContext.Instance.Add("ChannelID", ClientContext.GetAuthInfo().ChannelID);
                        ClientContext.Instance.Add("Email", Email);

                        //      UserProfileData = CustomerDetails.CustomerDetails.FillUserProfileData(true, true, false, false, false, false, false);

                        return Response;
                    }
                    else
                    {


                        Response.loginStatus = LoginStatus.WrongUserNameOrPassword;

                        if (VmAccountStatus.Registration.AcountStatus == (int)StatusCode.Blocked)
                        {
                            Response.Email = null;
                            Response.loginStatus = LoginStatus.NumberBlockedDueToFailureRetry;
                            return Response;
                        }
                        bool Enable_Lock = false;
                        Boolean.TryParse(Enable_Lock_Mechanism, out Enable_Lock);
                        if (Enable_Lock)
                        {
                            if (user.RegistrationStatus.Count > 0)
                            {
                                if (VmAccountStatus.DateTime.Value.AddMinutes(BlockingDuration_in_min) <= DateTime.Now)
                                {
                                    db.RegistrationStatus.Remove(VmAccountStatus);
                                    Response.WSCUserStatus = StatusCode.RegisteredInWSC;
                                }
                                else
                                {
                                    if (VmAccountStatus.Registration.AcountStatus == (int)StatusCode.Blocked)
                                    {
                                        Response.PreRegistrationStatus.NumberStatus = StatusCode.Blocked;
                                        TimeSpan span = VmAccountStatus.DateTime.Value - DateTime.Now;
                                        user.AcountStatus = (int)StatusCode.Blocked;
                                        if (ClientContext.Instance["ReleaseBlockedTime"] == null)
                                            ClientContext.Instance.Add("ReleaseBlockedTime", span.Minutes.ToString());
                                        else
                                            ClientContext.Instance.Add("ReleaseBlockedTime", span.Minutes.ToString());
                                    }
                                }

                                VmAccountStatus.TotalAttempts = VmAccountStatus.TotalAttempts + 1;

                                if (VmAccountStatus.TotalAttempts >= stringTotalAllowedAttempts)
                                {
                                    if (VmAccountStatus.TotalAttempts == stringTotalAllowedAttempts)
            {
                                        VmAccountStatus.DateTime = DateTime.Now;
                                        ClientContext.Instance.Add("ReleaseBlockedTime", BlockingDuration_in_min.ToString());
                                    }

                                    Response.Email = null;
                                    Response.loginStatus = LoginStatus.NumberBlockedDueToFailureRetry;
                                    user.AcountStatus = (int)StatusCode.Blocked;
            }
                                db.SaveChanges();

                                Response.Email = null;

                                return Response;
                            }
                            else
                            {
                                RegistrationStatus regStatus = new RegistrationStatus()
            {
                                    TotalAttempts = 1,
                                    RegID = user.ID,
                                    DateTime = DateTime.Now
                                };

                                user.RegistrationStatus.Add(regStatus);
                                db.SaveChanges();


                                Response.Email = null;
                                Response.loginStatus = LoginStatus.WrongUserNameOrPassword;
                                return Response;
                            }
                        }
                    }
            }
            else
            {
                    Response.Email = null;
                    Response.loginStatus = LoginStatus.WrongUserNameOrPassword;
                    return Response;
                }
            }
            Response.Email = null;
            //Response.loginStatus = LoginStatus.Faild;
            return Response;


        }

        public CheckEmailResponse CheckEmail(string Email)
        {

            ResponseResult status = null;

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(z => z.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).FirstOrDefault();
                if (user != null)
                {
                    if (user.VerifyEmail.FirstOrDefault().IsVerified)
                    {
                        status = (new ValidationMsg())[ResponseCode.NotVerifiedEmaild].Result;
                    }
                    if (!string.IsNullOrEmpty(user.Password))
            {
                    status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                    }
                    else
                    {
                        status = (new ValidationMsg())[ResponseCode.PasswordNotSet].Result;
                    }

                }
                else
                    {
                    status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;

                }
            }
                    return new CheckEmailResponse()
                    {
                        Response = (new ValidationMsg())[ResponseCode.Success].Result,
                        EmailStatusCode = status.Code,
                        EmailStatus = status.ErrorMessage,
            };
        }
        public bool SocialLogin(string token, SocialMediaType socialMediaType, string lang)
        {

            //token = token.ToLower();
            int registrationID;
            int socialRegistrationID;
            int providerType = (int)socialMediaType;
            SocialMediaProxy.UserSocialProfile SocialLoginResult = new SocialMediaProxy.UserSocialProfile();
            //switch (socialMediaType)
            //{
            //    case SocialMediaType.facebook:


            //        SocialLoginResult = SocialMediaProxy.FaceBook.GetFaceBookUserData(token);
            //        break;
            //    case SocialMediaType.google:
            //        SocialLoginResult = SocialMediaProxy.Google.GetGoogleUserInfo(token);
            //        break;
            //    default:
            //        return false;//invalid provider Type
            //}

            //check if user registered
            using (var db = new WSCEntities())
                    {
                registrationID = db.Registration.FirstOrDefault(x => x.Email == SocialLoginResult.email).ID;
                socialRegistrationID = db.RegistrationLoginProvider.FirstOrDefault(x => x.UserId == SocialLoginResult.userId && x.ProviderId == providerType).RegId;
            }
            //Not Registered user OR  email is updated
            if (registrationID == 0)
            {
                if (socialRegistrationID == 0)
                {//First Registration
                 //ADD Registration
                    registrationID = NewSocialRegistration(SocialLoginResult, providerType,token);
                }
                else {//Registered but email is changed on social provider]

                    AddLoginProviderDetails(SocialLoginResult, registrationID);
                }
                //INSERT INTO TYPE
            }//END OF not registered
            else {
                AddLoginProviderWithDetails(SocialLoginResult, registrationID, providerType, token);
                
            }

            //
            return true;
        }

        int NewSocialRegistration(SocialMediaProxy.UserSocialProfile SocialLoginResult, int providerType,string token)
        {
            int registrationID = 0;
            using (var db = new WSCEntities())
            {
                Registration registrationTbl = (new Registration
                {
                    Email = SocialLoginResult.email,
                    DateTime = DateTime.Now,
                    AcountStatus = 1,
                    IsActive = true,
                    ChannelID = ClientContext.Instance["ChannelID"]

                });
                db.Registration.Add(registrationTbl);
                //ADD RegistrationLoginProvider
                RegistrationLoginProvider RegistrationLoginProviderTbl = (new RegistrationLoginProvider
                {
                    RegId = registrationTbl.ID,
                    ProviderId = providerType,
                    UserId = SocialLoginResult.userId,
                    Status = 1
                });
                db.RegistrationLoginProvider.Add(RegistrationLoginProviderTbl);
                //ADD RegistrationLoginProviderDetails
                RegistrationLoginProviderDetails RegistrationLoginProviderDetailsTbl = (new RegistrationLoginProviderDetails
                {
                    RegLoginProviderId = RegistrationLoginProviderTbl.Id,
                    Username = SocialLoginResult.name,
                    FirstName = SocialLoginResult.firstName,
                    LastName = SocialLoginResult.lastName,
                    Email = SocialLoginResult.email,
                    AvatarURL = SocialLoginResult.imagePath,
                    Datetime = DateTime.Now,
                    Token=token

                });
                db.RegistrationLoginProviderDetails.Add(RegistrationLoginProviderDetailsTbl);
                registrationID = registrationTbl.ID;
                db.SaveChanges();
            }
            return registrationID;
        }
        void AddLoginProviderDetails(SocialMediaProxy.UserSocialProfile SocialLoginResult, int registrationID)
                    {
            using (var db = new WSCEntities())
            {

                RegistrationLoginProviderDetails RegistrationLoginProviderDetailsTbl = (new RegistrationLoginProviderDetails
                {
                    RegLoginProviderId = registrationID,
                    Username = SocialLoginResult.name,
                    FirstName = SocialLoginResult.firstName,
                    LastName = SocialLoginResult.lastName,
                    Email = SocialLoginResult.email,
                    AvatarURL = SocialLoginResult.imagePath,
                    
                    Datetime = DateTime.Now

                });
                db.RegistrationLoginProviderDetails.Add(RegistrationLoginProviderDetailsTbl);
                db.SaveChanges();
            }

        }

        void AddLoginProviderWithDetails(SocialMediaProxy.UserSocialProfile SocialLoginResult, int registrationID, int providerType,string token)
        {
            using (var db = new WSCEntities())
            {
                int socialRegistrationID;
                int registrationLoginProviderID = 0;
                socialRegistrationID = db.RegistrationLoginProvider.FirstOrDefault(x => x.RegId == registrationID && x.ProviderId == providerType).RegId;
                if (socialRegistrationID == 0)
                {
                    RegistrationLoginProvider RegistrationLoginProviderTbl = (new RegistrationLoginProvider
                    {
                        RegId = socialRegistrationID,
                        ProviderId = providerType,
                        UserId = SocialLoginResult.userId,
                        Status = 1
                    });
                    db.RegistrationLoginProvider.Add(RegistrationLoginProviderTbl);
                    registrationLoginProviderID = RegistrationLoginProviderTbl.Id;
                }
                //ADD RegistrationLoginProviderDetails
                if (registrationLoginProviderID == 0)
                    {

                    registrationLoginProviderID = db.RegistrationLoginProvider.FirstOrDefault(y => y.RegId == registrationID && y.ProviderId == providerType).Id;
            }
                RegistrationLoginProviderDetails RegistrationLoginProviderDetailsTbl = (new RegistrationLoginProviderDetails
                {
                    RegLoginProviderId = registrationLoginProviderID,
                    Username = SocialLoginResult.name,
                    FirstName = SocialLoginResult.firstName,
                    LastName = SocialLoginResult.lastName,
                    Email = SocialLoginResult.email,
                    AvatarURL = SocialLoginResult.imagePath,
                    Datetime = DateTime.Now,
                    Token = token
                   

                });
                db.RegistrationLoginProviderDetails.Add(RegistrationLoginProviderDetailsTbl);
                db.SaveChanges();
            }


        }

        public bool UpdateUserPassword(string newPassword, string oldPassword)
        {
            using (var db = new WSCEntities())
            {
                string MSISDN = string.Empty;
                if (ClientContext.Instance != null && ClientContext.Instance["MSISDN"] != null)
                {
                    MSISDN = ClientContext.Instance["MSISDN"].Trim();
                    if (MSISDN.Length == 12 && MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = MSISDN.Remove(0, 3);
                }
                var user = db.Registration.FirstOrDefault(z => z.PrimaryMSISDN.Equals(MSISDN, StringComparison.OrdinalIgnoreCase) && z.IsActive);
                if (user != null)
                {
                    if (DecryptPassword(user.Password) == oldPassword)
                    {
                        user.Password = EncryptPassword(newPassword);
                        db.SaveChanges();
                        ClearSessionsDBbyMSISDN(MSISDN);
                    }
                    else return false;
                }
                else return false;

            }
            return true;
        }

        public ResponseResult ChangePassword(string newPassword, string oldPassword)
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
                    if (DecryptPassword(user.Password) == oldPassword)
                    {
                        user.Password = EncryptPassword(newPassword);
                        db.SaveChanges();
                        ClearSessionsDBbyMSISDN(Email);
                    }
                    else return (new ValidationMsg())[ResponseCode.OldPasswordInvalid].Result;
                }
                else return (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;

            }
            return (new ValidationMsg())[ResponseCode.Success].Result; ;
        }


        public ResponseResult ConfirmRegistrationEmail(string Email, string Key)
        {
            return (new ValidationMsg())[ResponseCode.Success].Result;
        }


        public booleanResult SendResetPasswordEmail(string email)
        {
            booleanResult result = new booleanResult();
            return result;
            //ValidationMsg validationMsg = new ValidationMsg();
            //bool isEmailExist = false;
            //using (var db = new WSCEntities())
            //{
            //    //Check If Email Exist 
            //    //isEmailExist = db.Registration.Any(x => x.Email==email);


            //}
            //if (!sendEmail(Msg, "Welcome to Virgin Mobile’s My Account", user.Email)) { }
            //if (!isEmailExist) {

            //    result.Response = validationMsg[ResponseCode.SocailLoginEmailNotFound].Result;
            //    result.result = false;
            //    return result;
            //}
        }

        public bool setPassword(string MSISDN, string Password, string lang, string FirstName, out string email)
        {
            if (lang == null)
                lang = string.Empty;

            using (WSCEntities db = new WSCEntities())
            {
                bool isArabic = false;
                string Msg = string.Empty;
                string OldUserPassword = string.Empty;
                var user = db.Registration.Where(z => z.PrimaryMSISDN.Equals(MSISDN, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).FirstOrDefault();
                OldUserPassword = user.Password;
                if (user != null)
                {
                    email = user.Email;
                    user.Password = EncryptPassword(Password);
                    db.SaveChanges();
                    ClearSessionsDBbyMSISDN(MSISDN);

                    if (OldUserPassword == null) //For First Time Registration only
                    {
                        //SubscribtionData customerSubscribtionData = null;
                        //if (!MSISDN.StartsWith(COUNTRY_CODE))
                        //{
                        //    MSISDN = COUNTRY_CODE + MSISDN;
                        //}
                        //int responseCode = NobillCustomerDetails.GetSubscribtionData(MSISDN, out customerSubscribtionData);
                        //AddCustomerService(customerSubscribtionData, MSISDN);
                        Msg = WSCCommon.GetMsgTemplete("WelcomeVirginMobileEmail", lang, out isArabic);
                        Msg = Msg.Replace("*|FirstName|*", FirstName.Trim());
                        if (!sendEmail(Msg, "Welcome to Virgin Mobile’s My Account", user.Email)) { }
                    }

                    else
                    {

                        SecurityManagement SecurityManagement = new SecurityManagement();
                        isArabic = false;
                        Msg = WSCCommon.GetMsgTemplete("PasswordChangeNotificationSMS", lang, out isArabic);
                        Msg = string.Format(Msg, FirstName.Trim());
                        if (WSCCommon.sendSMS(MSISDN, Msg, isArabic)) { }

                        Msg = WSCCommon.GetMsgTemplete("PasswordChangeNotificationEmail", lang, out isArabic);
                        Msg = Msg.Replace("*|FirstName|*", FirstName.Trim());
                        if (SecurityManagement.sendEmail(Msg, "Password Change Confirmation", user.Email)) { }
                    }


                }
                else
                {
                    email = string.Empty;
                    return false;

                }
            }



            return true;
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


        //private bool AddCustomerService(SubscribtionData customerSubscribtionData, string msisdn)
        //{

        //    string MailBody = string.Empty;
        //    SecurityManagement SecurityManagement = new SecurityManagement();
        //    try
        //    {

        //        bool result = false;
        //        if (!msisdn.StartsWith(COUNTRY_CODE))
        //        {
        //            msisdn = COUNTRY_CODE + msisdn;
        //        }
        //        MailBody += "Msisdn=" + msisdn;

        //        WSUserProfileUpdateResponse Response = new WSUserProfileUpdateResponse();
        //        eSubscriptionType SubscriptionType = eSubscriptionType.None;
        //        if (customerSubscribtionData.subscriptiontype.ToLower().Contains("prepaid"))
        //        {
        //            SubscriptionType = eSubscriptionType.Prepaid;
        //            MailBody += ",SubscriptionType=" + eSubscriptionType.Prepaid.ToString();
        //        }

        //        else if (customerSubscribtionData.subscriptiontype.ToLower().Contains("postpaid"))
        //        {
        //            SubscriptionType = eSubscriptionType.Postpaid;
        //            MailBody += ",SubscriptionType=" + eSubscriptionType.Postpaid.ToString();
        //        }
        //        else
        //        {
        //            SubscriptionType = eSubscriptionType.None;
        //            MailBody += ",SubscriptionType=" + eSubscriptionType.None.ToString();
        //        }

        //        int NobilResponse = -1;
        //        if (SubscriptionType == eSubscriptionType.Prepaid)
        //        {
        //            if (!string.IsNullOrEmpty(Registeration_PrepaidCutomerService.Trim()))
        //            {
        //                NobilResponse = NobillCustomerDetails.AddCustomerService(msisdn, Registeration_PrepaidCutomerService.Trim());
        //                MailBody += ",CustomerService=" + Registeration_PrepaidCutomerService;
        //            }
        //        }
        //        else if (SubscriptionType == eSubscriptionType.Postpaid)
        //        {
        //            if (!string.IsNullOrEmpty(Registeration_PostpaidCutomerService.Trim()))
        //            {
        //                NobilResponse = NobillCustomerDetails.AddCustomerService(msisdn, Registeration_PostpaidCutomerService.Trim());
        //                MailBody += ",CustomerService=" + Registeration_PostpaidCutomerService;
        //            }
        //        }
        //        else
        //        {

        //            MailBody += ",SubscriptionType=" + eSubscriptionType.None.ToString();
        //            SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //            result = false;
        //        }
        //        if (NobilResponse != -1)
        //        {
        //            switch (NobilResponse)
        //            {
        //                case 0:

        //                    Response.BalanceInformationUpdateResponse = NobillResponseCode.OK;
        //                    result = true;
        //                    break;
        //                case 3:

        //                    Response.BalanceInformationUpdateResponse = NobillResponseCode.UNKNOWN_ERROR;
        //                    MailBody += ",NobillResponse=" + NobillResponseCode.UNKNOWN_ERROR.ToString();
        //                    SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //                    result = false;
        //                    break;
        //                case 1:

        //                    Response.BalanceInformationUpdateResponse = NobillResponseCode.ACCOUNT_NOT_FOUND;
        //                    MailBody += ",NobillResponse=" + NobillResponseCode.ACCOUNT_NOT_FOUND.ToString();
        //                    SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //                    result = false; ;
        //                    break;
        //            }
        //        }


        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        MailBody += ",Exception=" + ex;
        //        LPLogger.Error("error on AddCustomerService," + MailBody);
        //        SecurityManagement.sendEmailText(MailBody, "AddCustomerServiceError", Registeration_CutomerServiceExceptionEmail);
        //        return false;
        //    }
        //}

        public ResponseResult CheckConcurrentSessions()
        {
            using (WSCEntities db = new WSCEntities())
            {
                string RegId = ClientContext.Instance["RegId"];
                string ChannelID = ClientContext.Instance["ChannelID"] ?? "Web";
                var userSessions = db.WSCAPISession.Where(z => z.APIValue == RegId && z.APIKey == "RegId").Select(si => si.WSCAPISessionID).ToList();
                var userSessions_Channels = db.WSCAPISession.Where(z => userSessions.Contains(z.WSCAPISessionID) && z.APIKey == "ChannelID").ToList();
                var channel = db.SCChannels.Where(z => z.ID.ToLower() == ChannelID.ToLower()).FirstOrDefault();
                var concurrentSessions_Channel = userSessions_Channels.Where(z => z.APIValue == channel.ID).OrderBy(z => z.CreationDate).ToList();

                if (concurrentSessions_Channel.Count >= channel.MaxAllowedConcurrentSessions)
                {
                    LogOutSession(concurrentSessions_Channel.FirstOrDefault().WSCAPISessionID);
                }
            }
            return (new ValidationMsg())[ResponseCode.Success].Result;
        }

        public void ClearAllDbSessions()
        {
            using (WSCEntities db = new WSCEntities())
            {
                string RegId = ClientContext.Instance["RegId"];
                var UserSessions = db.WSCAPISession.Where(z => z.APIValue == RegId).ToList();
                foreach (var see in UserSessions)
                {
                    LogOutSession(see.WSCAPISessionID);
                }

            }
        }

        public void ClearSessionsDB(string SessionID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var sessionOut = db.WSCAPISession.Where(z => z.WSCAPISessionID == SessionID).ToList();
                foreach (var seOut in sessionOut)
                {
                    db.WSCAPISession.Remove(seOut);
                }
                db.SaveChanges();
            }

        }

        public void ClearSessionsDBbyMSISDN(string MSISDN)
        {
            if (MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = MSISDN.Remove(0, 3);
            }
            using (WSCEntities db = new WSCEntities())
            {
                var list = db.WSCAPISession.Where(z => z.APIValue == MSISDN && z.APIKey == "MSISDN").Select(si => si.WSCAPISessionID).ToList();
                // var sessionOut = db.WSCAPISession.Where(p => list.Contains(p.WSCAPISessionID)).ToList();
                foreach (var seOut in list)
                {
                    LogOutSession(seOut);
                }

            }

        }

        public booleanResult LogOutSession(string sessionId)
        {
            booleanResult result = new booleanResult();
            ClearSessionsDB(sessionId);
            ClientContext.ClearSession(sessionId);
            //if (ClientContext.Instance != null)
            //    ClientContext.Instance.Clear();
            ValidationMsg validationMsg = new ValidationMsg();
            result.Response = validationMsg[ResponseCode.Success].Result;
            result.result = true;
            return result;
        }

        public string CreatePassword(int length)
        {
            const string valid = "a68JKdefgjklmn12uvwA3opEFqrstBH9ILMhi7NOPQRSTUVWXYZ45xCDGbcyz0";
            StringBuilder res = new StringBuilder();
            Random rnd = new Random();
            while (0 < length--)
            {
                res.Append(valid[rnd.Next(valid.Length)]);
            }
            return res.ToString();
        }

        public RegisterResponse Register(string Email, string password, string lang, out Registration reg)
        {
            reg = new Registration();
            RegisterResponse RegisterResponse = new RegisterResponse();
            ValidationMsg validationMsg = new ValidationMsg();
            try
            {

                using (WSCEntities db = new WSCEntities())
                {
                    string ChannelID = "Web";
                    if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
                    {
                        ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                    }

                    reg = new Registration()
                    {
                        Email = Email,
                        AcountStatus = (int)StatusCode.RegisteredInWSC,
                        DateTime = DateTime.Now,
                        IsActive = true,
                        ChannelID = ChannelID,
                        Password = EncryptPassword(password),

                    };

                    if (Email.ToLower() == "test1@example.com")
                    {
                        RegisterResponse.Response = validationMsg[ResponseCode.ThisEmailAlreadyExists].Result;

                    }
                    else
                    {

                        RegisterResponse.Response = validationMsg[ResponseCode.Success].Result;
                    }
                    //  db.Registration.Add(reg);
                    //  db.SaveChanges();


                    //    var regPin = Guid.NewGuid().ToString();
                    //WSCCommon.GenerateRegPin();

                    //if (WSCCommon.sendEmail(null, new string[] { Email }, "Password Change Notification", Msg))
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error("Exception on Registration=====>" + ex.ToString());
                RegisterResponse.Response = validationMsg[ResponseCode.UnkonwnError].Result;
            }

            return RegisterResponse;
        }




        public RegisterResponse UpdateRegisteration(string MSISDN, string Email, string IDNumber, CustomerData customerDetails, SubscribtionData customerSubscribtionData)
        {
            RegisterResponse RegisterResponse = new DataContracts.RegisterResponse();

            string msisdn = MSISDN;
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                msisdn = COUNTRY_CODE + MSISDN;
            }




            // int responseCode = NobillCustomerDetails.GetSubscribtionData(msisdn, out  customerSubscribtionData);
            string AccountNumber = customerSubscribtionData.account_number;
            // SnowitePassword = EncryptPassword(GeneratedPassword);
            string SnowitePassword = AccountNumber;
            string code = "";

            try
            {
                if (MSISDN.StartsWith(COUNTRY_CODE) && MSISDN.Trim().Length == 12)
                    MSISDN = MSISDN.Remove(0, 3);
                using (WSCEntities db = new WSCEntities())
                {
                    Registration reg = db.Registration.FirstOrDefault(z => z.PrimaryMSISDN == MSISDN && z.IsActive == true && z.Password == null);
                    if (reg != null)
                    {
                        string ChannelID = "Web";
                        if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
                        {
                            ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                        }
                        int AccountType = 1;

                        //reg.SnowitePassword = SnowitePassword;
                        reg.AccountNumber = AccountNumber;
                        reg.Email = Email;
                        reg.IDNumber = IDNumber;
                        reg.PrimaryMSISDN = MSISDN;
                        reg.AccountType = AccountType;
                        reg.AcountStatus = (int)StatusCode.RegisteredInWSC;
                        reg.DateTime = DateTime.Now;
                        reg.IsActive = true;
                        reg.ChannelID = ChannelID;

                        db.SaveChanges();

                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                            MSISDN = COUNTRY_CODE + MSISDN;

                        bool updateEmailNobil = false;
                        if (customerDetails != null)
                        {
                            updateEmailNobil = NobillCustomerDetails.ModifyUserProfileData(customerDetails.CustomerNum, VMNobillAPIs.ModifyCustomerData.email, Email);
                            if (updateEmailNobil == false)
                            {
                                code += "The Update Email failed ,";
                            }

                        }
                        if (updateEmailNobil == true)
                        {
                            CRMResponse result = BusinessLogic.Modules.CustomerDetails.CustomerDetails.UpdateEmail(Email, MSISDN);
                            if (result.ErrorCode != CRMValidResult)
                                code += "The Send Email failed in CRM ,";
                        }
                        else
                        {
                            code += "The Send Email failed in CRM ,";
                        }

                        //RegisterResponse.BuddyId = reg.BuddyId ?? 0;
                        //RegisterResponse.SnowitePassword = reg.SnowitePassword;
                        //RegisterResponse.AccountNumber = reg.AccountNumber;
                        //RegisterResponse.Notes = code;
                    }
                    else
                    {
                        RegisterResponse = null;


                    }
                }


            }

            catch (Exception ex)
            {
                LPLogger.Error("Exception on Registration=====>" + ex.ToString());
            }

            return RegisterResponse;
        }


        public bool UpdateUserProfileRegistration(string MSISDN, string Email, Nullable<IDNumberType> IDType, string IDNumber, string Password)
        {
            if (MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = MSISDN.Remove(0, 3);
            using (WSCEntities db = new WSCEntities())
            {
                int? iDType;
                if (IDType == null)
                {
                    iDType = null;
                }
                else
                    iDType = Convert.ToInt16(IDType);
                var UserMSISDN = db.Registration.Where(z => z.PrimaryMSISDN == MSISDN).FirstOrDefault();
                if (UserMSISDN == null)
                {
                    string ChannelID = "Web";
                    if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
                    {
                        ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                    }

                    var user = db.Registration.Where(z => z.Email.ToLower() == Email).FirstOrDefault();//.Equals(Email, StringComparison.CurrentCultureIgnoreCase)
                    if (user != null)
                    {
                        user.PrimaryMSISDN = MSISDN;
                        user.Email = Email;
                        user.Password = EncryptPassword(Password);
                        user.IDNumber = IDNumber;
                        user.IDType = iDType;
                        user.ChannelID = ChannelID;
                        db.SaveChanges();
                        return true;
                    }
                }

                return false;
            }
        }

        public string SendVerifyCodeToEmail(string Email)
        {
            const string subject = "Email WSC Email Verification";
            string guid = Guid.NewGuid().ToString();
            string body = "Use the below Code to verify your Email address <br/>" + guid;
            if (sendEmail(body, subject, Email))
            {
                return guid;
            }
            //using (EmailProxy.EmailSenderService client = new EmailProxy.EmailSenderService())
            //{
            //    if (client.SendEmail("VMKSATest@VMKSA.com", new string[] { Email }, subject, body))
            //        return guid;
            //}
            return null;
        }

        public bool VerifyEmailAddress(string Code)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var verify = db.VerifyEmail.FirstOrDefault(z => z.Code == Code);
                if (verify != null)
                    verify.IsVerified = true;
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public static string DecryptPassword(string cipher)
        {
            try
            {
                return RijndaelManagedEncryption.DecryptRijndael(cipher, "P#$$77rd");
            }
            catch { return null; }
        }

        public static string EncryptPassword(string cipher)
        {
            try
            {
                return RijndaelManagedEncryption.EncryptRijndael(cipher, "P#$$77rd");
            }
            catch { return null; }
        }

        public static string GetMd5Hash(MD5 md5Hash, string input)
        {
            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }

        public static bool VerifyMd5Hash(MD5 md5Hash, string input, string hash)
        {
            // Hash the input.
            string hashOfInput = GetMd5Hash(md5Hash, input);

            // Create a StringComparer an compare the hashes.
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            if (0 == comparer.Compare(hashOfInput, hash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AddRegPinToDB(string MSISDN, string regPin)
        {
            try
            {
                if (MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = MSISDN.Remove(0, 3);

                using (WSCEntities db = new WSCEntities())
                {
                    List<MSISDNValidation> RegPinlist = db.MSISDNValidation.Where(p => p.MSISDN == MSISDN).ToList();
                    foreach (MSISDNValidation item in RegPinlist)
                    {
                        db.MSISDNValidation.Remove(item);
                    }
                    MSISDNValidation validat = new MSISDNValidation() { MSISDN = MSISDN, RegPin = regPin, ExpiryDate = DateTime.Now.AddMinutes(LoginCodeExpiryTime) };

                    db.MSISDNValidation.Add(validat);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception x)
            {
                LP.Core.Utilities.Logging.LPLogger.Error(x.Message);
                return false;
            }
        }

        public string GetRegPin(string MSISDN, string LoginCode)
        {
            if (!string.IsNullOrEmpty(DefaultLoginCode) && DefaultLoginCode == LoginCode)
            {
                return LoginCode;
            }
            if (MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = MSISDN.Remove(0, 3);

            using (WSCEntities db = new WSCEntities())
            {

                MSISDNValidation validat = db.MSISDNValidation.OrderByDescending(z => z.ID).FirstOrDefault(z => z.MSISDN == MSISDN && z.RegPin == LoginCode);
                if (validat != null && validat.ExpiryDate >= DateTime.Now)
                {

                    return validat.RegPin;
                }
                else
                    return null;
            }
        }

        public bool sendEmail(string mailBody, string Subject, string MailTo)//HTML EMAIL
        {
            MailMessage mail = new MailMessage();
            MailAddress from = new MailAddress(SENDER_EMAIL, "Virgin Mobile");
            MailAddressCollection mailto = new MailAddressCollection();
            SmtpClient objSmtpClient = new SmtpClient
            {
                Port = Convert.ToInt32(WSC_SMTP_PORT),
                Host = WSC_SMTP_HOST,
                Credentials = new System.Net.NetworkCredential(NUMBER_BOOKING_SMTP_USERNAME, NUMBER_BOOKING_SMTP_PASSWORD)
            };
            mailto.Add(new MailAddress(MailTo));
            mail.From = from;
            foreach (MailAddress item in mailto)
            {
                mail.To.Add(item);
            }
            mail.IsBodyHtml = true;
            mail.Body = mailBody;
            mail.Subject = Subject;//"Congratulation";
            try
            {
                objSmtpClient.Send(mail);
                //  MessageBox.Show("The Email is Send successfully.");
                return true;
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Information("Exception in sendEmail,Email=" + MailTo);
                return false;
            }
        }

        public bool sendEmailText(string mailBody, string Subject, string MailTo)//Normal EMAIL
        {
            MailMessage mail = new MailMessage();
            MailAddress from = new MailAddress(SENDER_EMAIL, "Virgin Mobile");
            MailAddressCollection mailto = new MailAddressCollection();
            SmtpClient objSmtpClient = new SmtpClient
            {
                Port = Convert.ToInt32(WSC_SMTP_PORT),
                Host = WSC_SMTP_HOST,
                Credentials = new System.Net.NetworkCredential(NUMBER_BOOKING_SMTP_USERNAME, NUMBER_BOOKING_SMTP_PASSWORD)
            };
            mailto.Add(new MailAddress(MailTo));
            mail.From = from;
            foreach (MailAddress item in mailto)
            {
                mail.To.Add(item);
            }
            mail.IsBodyHtml = false;
            mail.Body = mailBody;
            mail.Subject = Subject;//"Congratulation";
            try
            {
                objSmtpClient.Send(mail);
                //  MessageBox.Show("The Email is Send successfully.");
                return true;
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Information("Exception in sendEmailText,Email=" + MailTo);
                return false;
            }
        }

        public bool NotifyChangeNumber(string OldMSISDN, string NewMSISDN)
        {
            bool result = false;
            try
            {
                //if (!OldMSISDN.StartsWith(COUNTRY_CODE))
                //    OldMSISDN = COUNTRY_CODE + OldMSISDN;

                //if (!NewMSISDN.StartsWith(COUNTRY_CODE))
                //    NewMSISDN = COUNTRY_CODE + NewMSISDN;
                using (WSCEntities db = new WSCEntities())
                {
                    string Regmsisdn = OldMSISDN;
                    if (Regmsisdn.StartsWith("0"))
                    {
                        Regmsisdn = Regmsisdn.Remove(0, 1);
                    }
                    if (NewMSISDN.StartsWith("0"))
                    {
                        NewMSISDN = NewMSISDN.Remove(0, 1);
                    }

                    if (Regmsisdn.StartsWith(COUNTRY_CODE))
                    {

                        Regmsisdn = Regmsisdn.Remove(0, 3);
                    }
                    if (NewMSISDN.StartsWith(COUNTRY_CODE))
                    {
                        NewMSISDN = NewMSISDN.Remove(0, 3);
                    }
                    Registration data = (from p in db.Registration where p.PrimaryMSISDN == Regmsisdn && p.IsActive == true select p).FirstOrDefault();

                    if (data != null)
                    {
                        data.PrimaryMSISDN = NewMSISDN;
                        db.SaveChanges();
                        result = true;
                    }

                    if (OldMSISDN.StartsWith("0"))
                    {
                        OldMSISDN = OldMSISDN.Remove(0, 1);
                    }
                    if (!OldMSISDN.StartsWith(COUNTRY_CODE))
                    {
                        OldMSISDN = COUNTRY_CODE + OldMSISDN;
                    }

                    Booked_Numbers Number = (from p in db.Booked_Numbers where p.BookedNumber == OldMSISDN && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1 select p).FirstOrDefault();

                    if (Number != null)
                    {
                        Number.ReservationStatus = (int)ReservationType.Termination;
                        Number.TerminationTime = DateTime.Now;
                        db.SaveChanges();
                        result = true;
                    }
                    else
                    {
                        //success
                        result = true;
                    }



                    ClearSessionsDBbyMSISDN(OldMSISDN);
                    MSISDNValidation MSISDNValidationObj = (from p in db.MSISDNValidation where p.MSISDN == Regmsisdn select p).FirstOrDefault();
                    List<ResendLoginCode> ResendLoginCodeListObj = (from p in db.ResendLoginCode where p.MSISDN == Regmsisdn select p).ToList();
                    if (ResendLoginCodeListObj != null && ResendLoginCodeListObj.Count > 0)
                    {
                        foreach (ResendLoginCode item in ResendLoginCodeListObj)
                        {
                            item.MSISDN = data.PrimaryMSISDN;
                        }
                        db.SaveChanges();
                    }
                    if (MSISDNValidationObj != null)
                    {
                        MSISDNValidationObj.MSISDN = data.PrimaryMSISDN;
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex.ToString());
                result = false;

            }



            return result;
        }

        public bool NotifyDeActivation(string MSISDN)
        {
            bool result = true;
            //  bool result = false;
            try
            {
                if (MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = MSISDN.Remove(0, 3);
                }

                using (WSCEntities db = new WSCEntities())
                {
                    Registration user = db.Registration.Where(p => p.PrimaryMSISDN == MSISDN && p.IsActive == true).FirstOrDefault();
                    if (user != null)
                    {
                        try
                        {
                            terminate(user, db);
                        }
                        catch
                        {
                        }
                        user.IsActive = false;
                        db.SaveChanges();
                        result = true;
                    }
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = COUNTRY_CODE + MSISDN;
                    }
                    Booked_Numbers booked_numbers = new Booked_Numbers();
                    booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    if (booked_numbers != null)
                    {

                        booked_numbers.TerminationTime = DateTime.Now;
                        booked_numbers.ReservationStatus = Termination;
                        db.SaveChanges();
                        result = true;

                    }
                    else
                    {
                        //success
                        result = true;
                    }



                }

                ClearSessionsDBbyMSISDN(MSISDN);
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex.ToString());
                result = true;
            }



            return result;
        }

        private bool terminate(Registration user, WSCEntities db)
        {

            try
            {

                bool SWResult = false;
                string sessionId = string.Empty;
                int currentTimeStamp = 0;
                string sessionKey = string.Empty;
                StartSessionResponse ss_paymentResponse = new StartSessionResponse();
                string timestamp = string.Empty;


                // int resultBilling = 0;


                CreditManagement.CreditManagement CreditManagement = new CreditManagement.CreditManagement();
                // CreditManagement.UnSubscribeBilling(user.ID, out resultBilling);

                //int resultThreshold;

                // CreditManagement.UnsubscribeThreshold(user.ID, out resultThreshold);// Will call nobill.

                int unRegisterCreditCardResult;
                CreditManagement.UnRegisterCreditCard(user.ID, out unRegisterCreditCardResult);
                //if (user.BuddyId != null)
                //{
                //    bool SnowWiteResult = CallSnowWite(out sessionId, out currentTimeStamp, out sessionKey, out ss_paymentResponse, out timestamp);
                //    bool DeleteSnowiteAccountResult = false;
                //    if (SnowWiteResult)
                //    {
                //        DeleteSnowiteAccountResult = DeleteSnowiteAccount(sessionId, currentTimeStamp, sessionKey, ss_paymentResponse, timestamp, Convert.ToInt32(user.BuddyId));
                //        if (DeleteSnowiteAccountResult)
                //        {
                //            SWResult = true;

                //        }
                //        else
                //        {
                //            SWResult = false;

                //        }
                //    }


                //}
                return true;
            }
            catch (Exception ex)
            {
                LPLogger.Error("Exception on terminate Method=====>" + ex.ToString());
                return false;
            }
        }

        #region  ****SnowWite****

        private int time()
        {
            return (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
        }

        private string Hash(string message, string secret)
        {
            secret = secret ?? "";
            var encoding = new System.Text.ASCIIEncoding();
            byte[] keyByte = encoding.GetBytes(secret);
            byte[] messageBytes = encoding.GetBytes(message);
            using (var hmacsha256 = new HMACSHA256(keyByte))
            {
                byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);
                return ByteToString(hashmessage).ToLower();
            }


        }

        private string ByteToString(byte[] buff)
        {
            string sbinary = "";

            for (int i = 0; i < buff.Length; i++)
            {
                sbinary += buff[i].ToString("X2"); // hex format
            }
            return (sbinary);
        }

        private string GetToken(string url, string sessionKey, string buddyCheck)
        {
            var y = Encoding.UTF8.GetBytes(url);
            var z = HexStringFromBytes(y);
            byte[] hash;
            using (MD5 md5 = MD5.Create())
            {
                hash = md5.ComputeHash(Encoding.UTF8.GetBytes(z + buddyCheck + sessionKey));
            }
            return HexStringFromBytes(hash);
        }

        private string HexStringFromBytes(byte[] bytes)
        {
            var sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                var hex = b.ToString("x2");
                sb.Append(hex);
            }
            return sb.ToString();
        }

        public bool CallSnowWite(out string sessionId, out int currentTimeStamp, out string sessionKey, out StartSessionResponse ss_paymentResponse, out string timestamp)
        {
            try
            {
                //INIT SESSION
                string initsessionURL = SNOWITE_URL_WS + initsession + SW_DEVELOPER_ID;
                initsessionURL += "&ws_out=xml";
                System.Net.HttpWebRequest initsessionRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(initsessionURL);
                initsessionRequest.Method = "GET";
                var initsessionResponse = (System.Net.HttpWebResponse)initsessionRequest.GetResponse();
                string strinitsessionRequestResponse = new System.IO.StreamReader(initsessionResponse.GetResponseStream()).ReadToEnd();
                InitSessionResponse is_paymentResponse = LP.Utilities.XmlUtils.Deserialize<InitSessionResponse>(strinitsessionRequestResponse, null);
                string randomSTR = is_paymentResponse.ws_results.randomstring;
                timestamp = is_paymentResponse.ws_results.timestamp;
                sessionId = is_paymentResponse.ws_results.sessionid;
                sessionKey = Hash(randomSTR + timestamp, SW_PRIVATE_KEY);
                //End INIT SESSION
                //START SESSION
                currentTimeStamp = 0;
                string startsessionURL = SNOWITE_URL_WS + startsession + sessionKey + "&sessionid=" + sessionId;
                startsessionURL += "&ws_out=xml";
                System.Net.HttpWebRequest startsessionRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(startsessionURL);
                startsessionRequest.Method = "GET";
                var startsessionResponse = (System.Net.HttpWebResponse)startsessionRequest.GetResponse();
                string strstartsessionResponse = new System.IO.StreamReader(startsessionResponse.GetResponseStream()).ReadToEnd();
                ss_paymentResponse = LP.Utilities.XmlUtils.Deserialize<StartSessionResponse>(strstartsessionResponse, null);

                currentTimeStamp = time();
                int detlatTimeStamp = int.Parse(timestamp) - currentTimeStamp;

                //sessionId out
                //currentTimeStamp out
                //sessionKey out
                //ss_paymentResponse
                //timestamp out

                //End START SESSION
                // buddyId = 0;
                return true;

            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error("SnowWite call ===>" + ex.ToString());
                //  buddyId = 0;
                sessionId = string.Empty;
                currentTimeStamp = 0;
                sessionKey = string.Empty;
                ss_paymentResponse = new StartSessionResponse();
                timestamp = string.Empty;
                return false;

            }
        }

        private bool AddSnowiteAccount(string login, string password, string sessionId, int currentTimeStamp, string sessionKey, StartSessionResponse ss_paymentResponse, string timestamp, string first_name, string last_name, string email, out int buddyId)
        {
            try
            {
                currentTimeStamp = time();
                int detlatTimeStamp = int.Parse(timestamp) - currentTimeStamp;
                login = login ?? "test";
                password = password ?? "test";
                string addBuddiesURL = SNOWITE_URL_WS + AddBuddy + "first_name=" + SnowWiteFirstName + "&last_name=" + SnowWiteLastName + "&email=" + email + "&login=" + login + "&password=" + password;
                currentTimeStamp = time();
                string ws_time = (currentTimeStamp + detlatTimeStamp).ToString();
                addBuddiesURL += "&ws_tim=" + ws_time;
                addBuddiesURL += "&sessionid=" + sessionId;

                string token = GetToken(addBuddiesURL, sessionKey, ss_paymentResponse.ws_results.buddy_check);
                addBuddiesURL += "&ws_tok=" + token;
                addBuddiesURL += "&ws_out=xml";
                System.Net.HttpWebRequest addBuddiesRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(addBuddiesURL);
                addBuddiesRequest.Method = "GET";
                var addBuddiesResponse = (System.Net.HttpWebResponse)addBuddiesRequest.GetResponse();
                string strAddBuddiesResponse = new System.IO.StreamReader(addBuddiesResponse.GetResponseStream()).ReadToEnd();
                AddBuddiesResponse abResponse = XmlUtils.Deserialize<AddBuddiesResponse>(strAddBuddiesResponse, null);

                buddyId = 0;
                bool alreadyadded = false;
                if (abResponse.ws_properties.ws_status.ToLower() == "success")
                {
                    if (int.TryParse(abResponse.ws_results.ws_result, out buddyId) || (bool.TryParse(abResponse.ws_results.ws_result, out alreadyadded)) && alreadyadded)
                        return true;
                    else
                        return false;

                    // return buddyId
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error("Add Snowite Account ===>" + ex.ToString());
                buddyId = 0;
                return false;
            }

        }

        public bool DeleteSnowiteAccount(string sessionId, int currentTimeStamp, string sessionKey, StartSessionResponse ss_paymentResponse, string timestamp, int? buddyId)
        {
            try
            {
                currentTimeStamp = time();
                int detlatTimeStamp = int.Parse(timestamp) - currentTimeStamp;

                string DeleteBuddiesURL = SNOWITE_URL_WS + DeleteBuddy + "buddy_id=" + buddyId;
                currentTimeStamp = time();
                string ws_time = (currentTimeStamp + detlatTimeStamp).ToString();
                DeleteBuddiesURL += "&ws_tim=" + ws_time;
                DeleteBuddiesURL += "&sessionid=" + sessionId;

                string token = GetToken(DeleteBuddiesURL, sessionKey, ss_paymentResponse.ws_results.buddy_check);
                DeleteBuddiesURL += "&ws_tok=" + token;
                DeleteBuddiesURL += "&ws_out=xml";
                System.Net.HttpWebRequest DeleteBuddiesRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(DeleteBuddiesURL);
                DeleteBuddiesRequest.Method = "GET";
                var DeleteBuddiesResponse = (System.Net.HttpWebResponse)DeleteBuddiesRequest.GetResponse();
                string strDeleteBuddiesResponse = new System.IO.StreamReader(DeleteBuddiesResponse.GetResponseStream()).ReadToEnd();
                DisableBuddyResponse DeleteResponse = XmlUtils.Deserialize<DisableBuddyResponse>(strDeleteBuddiesResponse, null);


                if (DeleteResponse.ws_properties.ws_status.ToLower() == "success")
                {
                    return true;

                }
                else
                {
                    LP.Core.Utilities.Logging.LPLogger.Information("Delete Snowite Account buddyId=" + buddyId + " Information ===>" + strDeleteBuddiesResponse);

                    return false;
                }
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error("Delete Snowite Account buddyId=" + buddyId + " Exception ===>" + ex.ToString());
                return false;
            }



        }

        public SnowiteLoginResponse SnowiteLogin(string login, string password, int currentTimeStamp, string timestamp, string sessionId, string sessionKey, StartSessionResponse ss_paymentResponse)
        {
            SnowiteLoginResponse SnowiteLoginResponse;
            try
            {

                string LoginURL = SNOWITE_URL_WS + SnowWiteLoginURL + "login=" + login + "&password=" + password;
                int detlatTimeStamp = int.Parse(timestamp) - currentTimeStamp;
                currentTimeStamp = time();
                string ws_time = (currentTimeStamp + detlatTimeStamp).ToString();
                if (LoginURL.Contains("?"))
                    LoginURL += "&ws_tim=" + ws_time;
                else
                    LoginURL += "?ws_tim=" + ws_time;
                LoginURL += "&sessionid=" + sessionId;

                string token = GetToken(LoginURL, sessionKey, ss_paymentResponse.ws_results.buddy_check);// );//"632667547e7cd3e0466547863e1207a8c0c0c549");//
                LoginURL += "&ws_tok=" + token;
                LoginURL += "&ws_out=xml";
                System.Net.HttpWebRequest addBuddiesRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(LoginURL);
                addBuddiesRequest.Method = "GET";
                var LoginResponse = (System.Net.HttpWebResponse)addBuddiesRequest.GetResponse();
                string strLoginResponse = new System.IO.StreamReader(LoginResponse.GetResponseStream()).ReadToEnd();
                SnowiteLoginResponse = XmlUtils.Deserialize<SnowiteLoginResponse>(strLoginResponse, null);
                return SnowiteLoginResponse;
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error("Snowite Login Exception ===>" + ex.ToString());
                return null;
            }
        }

        public bool SnowiteAddSubscription(string sessionId, string sessionKey, SnowiteLoginResponse LoginResponse, int currentTimeStamp, string timestamp, int buddyId)
        {
            try
            {
                int detlatTimeStamp = int.Parse(timestamp) - currentTimeStamp;
                currentTimeStamp = time();
                string ws_time = (currentTimeStamp + detlatTimeStamp).ToString();

                string AddSubscriptionURL = SNOWITE_URL_WS + SnowWiteAddSubscriptions + "buddy_id=" + buddyId + "&subscription_id=" + SnowWiteSubscriptionID;

                AddSubscriptionURL += "&ws_tim=" + ws_time;
                AddSubscriptionURL += "&sessionid=" + sessionId;

                System.Net.HttpWebRequest AddSubscriptionRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(AddSubscriptionURL);
                AddSubscriptionRequest.Method = "GET";
                var AddSubscriptionResponse = (System.Net.HttpWebResponse)AddSubscriptionRequest.GetResponse();

                string token = GetToken(AddSubscriptionURL, sessionKey, LoginResponse.ws_results.item_0.buddy.item_0.buddy_check);// ss_paymentResponse.ws_results.buddy_check);//"632667547e7cd3e0466547863e1207a8c0c0c549");//
                AddSubscriptionURL += "&ws_tok=" + token;
                AddSubscriptionURL += "&ws_out=xml";
                AddSubscriptionRequest = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(AddSubscriptionURL);
                AddSubscriptionRequest.Method = "GET";
                AddSubscriptionResponse = (System.Net.HttpWebResponse)AddSubscriptionRequest.GetResponse();
                string strAddSubscriptioResponse = new System.IO.StreamReader(AddSubscriptionResponse.GetResponseStream()).ReadToEnd();
                AddSubscription ab2Response = XmlUtils.Deserialize<AddSubscription>(strAddSubscriptioResponse, null);
                AddSubscription_results result = ab2Response.ws_results;
                return result.ws_result;
            }
            catch (Exception ex)
            {
                LP.Core.Utilities.Logging.LPLogger.Error("Snowite AddSubscription buddyId=" + buddyId + " Exception ===>" + ex.ToString());
                return false;
            }
        }



        #endregion ****SnowWite****

        #region Method :: RegisterDeviceNotification
        public bool RegisterDeviceNotification(int regId, string deviceId, string accessTaken, out int response)
        {
            using (var db = new WSCEntities())
            {
                bool result = false;
                if (!db.DeviceRegistration.Any(x => x.RegId == regId && x.DeviceId == deviceId))
                {
                    var newDeviceRegistration = new DeviceRegistration()
                    {
                        AccessTaken = accessTaken,
                        DeviceId = deviceId,
                        RegId = regId
                    };
                    db.DeviceRegistration.Add(newDeviceRegistration);
                    db.SaveChanges();
                    response = 0;
                    result = true;
                }
                else response = 1;
                return result;
            }
        }
        #endregion

        public void AddResendLoginCode(string MSISDN, string lang, int LoginCodeExpiryTime)
        {

            try
            {
                if (MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = MSISDN.Remove(0, 3);
                }
                using (var db = new WSCEntities())
                {
                    ResendLoginCode resendLoginCodeObj = new ResendLoginCode();
                    resendLoginCodeObj.MSISDN = MSISDN;
                    resendLoginCodeObj.lang = lang;
                    resendLoginCodeObj.IsSendSMS = false;
                    resendLoginCodeObj.LoginCodeDueTime = DateTime.Now.AddMinutes(LoginCodeExpiryTime);
                    resendLoginCodeObj.CreationDate = DateTime.Now;
                    resendLoginCodeObj.LoginCode = WSCCommon.GenerateRegPin();
                    db.ResendLoginCode.Add(resendLoginCodeObj);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error("Error in method=AddResendLoginCode,ex=" + ex);
            }
        }
    }
}