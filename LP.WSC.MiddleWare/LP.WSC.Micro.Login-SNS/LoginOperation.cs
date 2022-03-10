using LP.WSC.Core.General;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Login;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.ServiceModel;
using VMSA.Common.AuditLog;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.NotificationIntegration;

namespace LP.WSC.Micro.Login_SNS
{
    public class LoginOperation : OperationBase
    {

        private int stringTotalAllowedAttempts = int.Parse(ConfigurationManager.AppSettings["stringTotalAllowedAttempts"] ?? "3");
        private string Enable_Lock_Mechanism = ConfigurationManager.AppSettings["Enable_Lock_Mechanism"];
        private int BlockingDuration_in_min = int.Parse(ConfigurationManager.AppSettings["BlockingDuration_in_min"] ?? "15");
        private string UnRegistrPassword = ConfigurationManager.AppSettings["UnRegistrPassword"];
        private string InitialReservePeriod = ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int MaximumCountOfReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbers"]);
        private string IsWhiteListedEmail = System.Configuration.ConfigurationManager.AppSettings["IsWhiteListedEmail"];

        private ResponseResult Result;

        private ValidationMsg validationMsg;

        internal LoginOperation()
            : base()
        {
            Result = new ResponseResult();
            validationMsg = new ValidationMsg();
        }


        public booleanResult LogOutSessionNotification(string sessionId)
        {
            booleanResult result = new booleanResult();
            //WSCAPISession userSessions = null;
            WSCSession userSessions = null;
            string DeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            using(WSCEntities db =new WSCEntities())
            {
                //---------------------Old Table-------------
               // userSessions = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.APIKey == "RegId");
                //---------------------------------
                //--------------------New Table-------------
                userSessions = db.WSCSession.FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.WSCSessionData.FirstOrDefault().APIKey == "RegId");
                //---------------------------------

            }
            CommonSession.ClearSessionsDB(sessionId);
            ClientContext.ClearSession(sessionId);
            ValidationMsg validationMsg = new ValidationMsg();
            result.Response = validationMsg[ResponseCode.Success].Result;
            if (DeviceId != null && userSessions != null)
            {
                //---------------Old Table----------------------
                //CommonUtilites.UpdateNotification(Convert.ToInt32(userSessions.APIValue), DeviceId, "LogOut");
                //------------------------------------
                //---------------New Table----------------------
                CommonUtilites.UpdateNotification(Convert.ToInt32(userSessions.WSCSessionData.FirstOrDefault().APIValue), DeviceId, "LogOut");
                //------------------------------------

            }
            return result;
        }

        internal booleanResult LogOutSession(string sessionId)
        {
            booleanResult result = new booleanResult();
            CommonSession.ClearSessionsDB(sessionId);
            ClientContext.ClearSession(sessionId);
            ValidationMsg validationMsg = new ValidationMsg();
            result.Response = validationMsg[ResponseCode.Success].Result;
            return result;
        }

        public booleanResult LogOut(bool AllSessions)
        {
            booleanResult result = new booleanResult();
            int RegId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            string DeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            if (HttpContext.Current.Items["APISessionId"] != null)
                LogOutSession(HttpContext.Current.Items["APISessionId"].ToString());
            if (ClientContext.Instance != null)
                ClientContext.Instance.Clear();
            result.Response = validationMsg[ResponseCode.Success].Result;
            if (DeviceId != null&& RegId!=0)
            {
                CommonUtilites.UpdateNotification(RegId, DeviceId, "LogOut");
            }
            return result;
        }

        internal booleanResult ClearCurrentSession()
        {
            return new booleanResult();
        }

        internal RegistrationValidationResponse CheckUserData(string Email, string Password, string Lang, out UserProfileData UserProfileData, bool SkipPassword, bool isSocial)
        {

            RegistrationValidationResponse Response = new RegistrationValidationResponse();
            Response.Result = new StatusInformation();
            Response.Result.Status = StatusCode.Valid;

            UserProfileData = null;
            string NewSessionId = HttpContext.Current.Items["APISessionId"].ToString();

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(z => z.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).FirstOrDefault();
                if (user != null)
                {
                    if (((CommonSecurity.DecryptPassword(user.Password) == Password || SkipPassword) || (string.IsNullOrWhiteSpace(Password) && string.IsNullOrWhiteSpace(user.Password))))
                    {

                        bool isPasswordSet = true;

                        if (string.IsNullOrEmpty(user.Password))
                        {
                            Response.loginStatus = LoginStatus.yourPasswordIsNotSet;
                            isPasswordSet = false;
                        }
                        UserProfileData = new UserProfileData()
                        {

                            EmailAddress = Email,
                            isSubscribed = user.IsSubscribed.HasValue ? user.IsSubscribed.Value : false,
                            isPasswordSet = isPasswordSet,
                            UID = user.ID,
                            #region UpdateProfile
                            JoiningDate = user.DateTime.HasValue ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.DateTime.Value.ToUniversalTime().ToString())) : "",
                            AnyFrozenNumber = false,

                            FlowStatus = 1//(int)CommonUtilites.GetFlowStatus(user.ID, out CustomerData)
                            #endregion UpdateProfile
                        };

                        Response.SessionID = NewSessionId;
                        ClientContext.APISessionId(NewSessionId);
                        if (ClientContext.Instance == null)
                            ClientContext.Instance = new APISession();
                        ClientContext.Instance.Add("RegId", user.ID.ToString());

                     
                            ClientContext.Instance.Add("ChannelID", "SNS");

                        ClientContext.Instance.Add("Email", Email);
                        ClientContext.Instance.Add("IsConnected", "True");
                        if (!string.IsNullOrWhiteSpace(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["AppVersion"]))
                        {
                            ClientContext.Instance.Add("AppVersion", System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["AppVersion"]);
                        }
                        string BookedNumber = string.Empty;
                        Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegId == user.ID && p.ReservationStatus == (int)ReservationType.initial);
                        if (number != null)
                            BookedNumber = number.BookedNumber;

                        HttpClientContext.Add("BookedNumber", BookedNumber);

                        if (!string.IsNullOrWhiteSpace(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                        {
                            ClientContext.Instance.Add("DeviceID", System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]);
                            string deviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                        }
                        //  UserProfileData = CustomerDetails.CustomerDetails.FillUserProfileData(true, true, false, false, false, false, false);
                        return Response;
                    }
                    else
                    {
                        Response.Email = null;
                        Response.loginStatus = LoginStatus.WrongUserNameOrPassword;
                        return Response;
                    }
                }
            }
            Response.Email = null;
            //Response.loginStatus = LoginStatus.Faild;
            return Response;
        }

        internal LoginData Login(string Email, string Password, string Lang, bool SkipPassword = false,bool isSocial=false)
        {

            UserProfileData userdata = null;
            LoginData logindata = new LoginData();
           
            logindata.ValidationResponse = CheckUserData(Email, Password, Lang, out userdata, SkipPassword, isSocial);
            if (userdata == null)
                userdata = new UserProfileData { EmailAddress = Email };
            if (logindata.ValidationResponse.loginStatus == LoginStatus.Faild)
            {
                logindata.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                return logindata;
            }

            userdata.isSocialLogin = false;
            logindata.Profile = userdata;
            logindata.Profile.UID = GetRegId(Email);
            logindata.SessionID = logindata.ValidationResponse.SessionID;

            if (logindata.ValidationResponse.loginStatus == LoginStatus.EmailAddressNotVerfied)
            {
                var ConcurrentSessions = CommonSession.CheckConcurrentSessions();
                ClientContext.Instance.Add("IsLogin", "True");
                ClientContext.Instance.Add("IsConnected", "True");
                ClientContext.Instance.Add("IsSocialLogin", "False");
                logindata.Response = validationMsg[ResponseCode.EmailNotVerifyed].Result;



                return logindata;
            }

            if (logindata.ValidationResponse.loginStatus == LoginStatus.Loggedin)
            {

                userdata.Response = validationMsg[ResponseCode.Success].Result;
                var ConcurrentSessions = CommonSession.CheckConcurrentSessions();

                ClientContext.Instance.Add("IsLogin", "True");
                ClientContext.Instance.Add("Email", Email);
                ClientContext.Instance.Add("IsConnected", "True");
                ClientContext.Instance.Add("IsSocialLogin", "False");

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
                var ConcurrentSessions = CommonSession.CheckConcurrentSessions();
                ClientContext.Instance.Add("Email", Email);
                ClientContext.Instance.Add("IsSocialLogin", "False");
                int result =ValidationIsSocialLogin(Email,isSocial);
                if (result == 1)
                {
                    userdata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughFacebookbefore].Result;
                    logindata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughFacebookbefore].Result;
                    return logindata;
                }
                else if (result == 2)
                {
                    userdata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughGooglebefore].Result;
                    logindata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughGooglebefore].Result;
                    return logindata;
                }
                else
                {
                    userdata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                    logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;

                    return logindata;
                }
            }

            if (logindata.ValidationResponse.loginStatus == LoginStatus.NumberBlockedDueToFailureRetry)
            {
                logindata.Response = validationMsg[ResponseCode.LoginBlocked].Result;
                logindata.Response.ErrorMessage = string.Format(logindata.Response.ErrorMessage, "your account will be released after " + ClientContext.Instance["ReleaseBlockedTime"] + " minutes");
                logindata.ReleaseBlockedTime = ClientContext.Instance["ReleaseBlockedTime"];

                return logindata;
            }
            logindata.Response = validationMsg[ResponseCode.Failure].Result;
            return logindata;

        }

        private DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }

        private int ValidationIsSocialLogin(string email, bool isSocial)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumbers = db.Booked_Numbers.FirstOrDefault(x=>x.Email==email && x.ReservationStatus==(int)ReservationType.commit &&x.BookingStatus==1);
                if(bookednumbers != null)
                {
                    var registrationloginProvider = db.RegistrationLoginProvider.FirstOrDefault(x => x.RegId == bookednumbers.RegId);

                    if(registrationloginProvider != null && isSocial != true)
                    {
                        switch (registrationloginProvider.ProviderId)
                        {
                            case (int)SocialMediaType.facebook:
                                return 1;
                            case (int)SocialMediaType.google:
                                return 2;
                            case (int)SocialMediaType.Google_Android:
                                return 2;
                            default:
                                return 0;
                        }
                    }
                    else
                    {
                        return 0;
                    }

                }
                else
                {
                    return 0;
                }
            }
         
        }

        private int GetRegId(string email)
        {
            using(WSCEntities db =new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.Email == email && x.IsActive);
                if(userreg != null)
                {
                    return userreg.ID;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}