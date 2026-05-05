using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Login;
using SocialMediaProxy;
using System.Configuration;
using System.ServiceModel;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.PlanServices;
using System.ServiceModel.Web;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.POPlanServices;
using System.Runtime.Remoting.Messaging;
using RestSharp;
using Newtonsoft.Json;
using LP.WSC.Core.NotificationIntegration;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.Login.API
{
    public class LoginOperation : OperationBase
    {
        private string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
        //private string DummyPhoneNumberForNONVirginNumbers = ConfigurationManager.AppSettings["DummyPhoneNumberForNONVirginNumbers"].ToString();
        private int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");
        private string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();


        private string ExtendedInitialReservePeriod = ConfigurationManager.AppSettings["ExtendedInitialReservePeriod"];
        private string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int MaximumCountOfReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbers"]);
        private string Force_3ds = System.Configuration.ConfigurationManager.AppSettings["Force_3ds"];
        //private int PromoDiscountID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromoDiscountID"]);
        //private int MaxNumberOfUses = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaxNumberOfUses"]);
        //private int ExpiryDateYear = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpiryDateYear"]);
        private bool SkipVerificationEmail = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SkipVerificationEmail"]);
        private string testOTP = System.Configuration.ConfigurationManager.AppSettings["TestOTP"];
        private static List<string> _lstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["DigitalSubsriptionTypes"]?.Split(',').ToList();
        private bool GetActivationDate = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["GetActivationDate"]);
        private bool _GetUserIdNumber = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["getUserIdNumber"]);
        private string AllowedChannel = ConfigurationManager.AppSettings["AllowedChannel"];
        private bool UpdateCRMLANG = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["UpdateCRMLANG"]);
        private bool UpdateNobillLANG = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["UpdateNobillLANG"]);
        private List<int> productCodefor5G = System.Configuration.ConfigurationManager.AppSettings["productCodefor5G"].ToIntegerList();
        private List<string> postpaidproducts = System.Configuration.ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private List<string> _eligibilieTypesForEmail = System.Configuration.ConfigurationManager.AppSettings["EligibilieTypesForEmail"].ToStringList();
        private bool EnableOTP = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableOTP"]);



        private ResponseResult Result;
        private ValidationMsg validationMsg;

        internal LoginOperation() : base()
        {
            Result = new ResponseResult();
            validationMsg = new ValidationMsg();
        }

        public booleanResult LogOutSessionNotification(string sessionId)
        {
            booleanResult result = new booleanResult();
            //WSCAPISession userSessions = null;
            WSCSession userSessions = null;
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id");//WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
            using (WSCEntities db = new WSCEntities())
            {
                //-----------Old Table------------------
                // userSessions = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.APIKey == "RegId");
                //---------------------------------------
                //----------New Table------------------
                userSessions = db.WSCSession/*.Include("WSCSessionData")*/.FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.WSCSessionData.FirstOrDefault(y => y.APIKey == "RegId") != null);
                //---------------------------------------
            }
            CommonSession.ClearSessionsDB(sessionId);
            ClientContext.ClearSession(sessionId);
            ValidationMsg validationMsg = new ValidationMsg();
            result.Response = validationMsg[ResponseCode.Success].Result;
            if (DeviceId != null && userSessions != null)
            {
                //-----------Old Table------------------
                //CommonUtilites.UpdateNotification(Convert.ToInt32(userSessions.APIValue), DeviceId, "LogOut", lang: (string)HttpClientContext.Get("Lang"));
                //---------------------------------------
                //----------New Table------------------
                CommonUtilites.UpdateNotification(Convert.ToInt32(userSessions.WSCSessionData.FirstOrDefault().APIValue), DeviceId, "LogOut", lang: (string)HttpClientContext.Get("Lang"));
                //---------------------------------------

            }
            return result;
        }

        internal booleanResult LogOutSession(string sessionId)
        {
            string ChannelID = HttpClientContext.Get("ChannelID");
            using (WSCEntities db = new WSCEntities())
            {
                string userRegid = db.WSCSession.FirstOrDefault(x => x.WSCAPISessionID == sessionId && x.WSCSessionData.FirstOrDefault(c => c.APIKey == "RegId") != null)?.WSCSessionData.FirstOrDefault(x => x.APIKey == "RegId").APIValue;
                if (userRegid != null)
                {


                    int userRegidInt = int.Parse(userRegid);

                    List<Booked_Numbers> _bookedNumbers = db.Booked_Numbers.Where(x => x.RegId == userRegidInt && x.ReservationStatus == 1).ToList();
                    if (_bookedNumbers != null && _bookedNumbers.Count > 0)
                    {

                        foreach (Booked_Numbers _bookedNumber in _bookedNumbers)
                        {
                            IRestResponse response = null;
                            RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseCancelReservationURL"]);
                            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CancelReservationApiURL"], RestSharp.Method.POST);
                            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                            request.AddHeader("Channelid", ChannelID);
                            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                            request.AddParameter("MSISDN", _bookedNumber.BookedNumber, ParameterType.QueryString);

                            response = client1.Execute(request);

                            var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                            dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
                        }

                    }
                }

            }
            CommonSession.ClearSessionsDB(sessionId);
            ClientContext.ClearSession(sessionId);
            ValidationMsg validationMsg = new ValidationMsg();
            return new booleanResult() { Response = validationMsg[ResponseCode.Success].Result };
        }

        public booleanResult LogOut(bool AllSessions)
        {
            string lang = (string)HttpClientContext.Get("Lang");
            int RegId = 0;
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id") /*ClientContext.Instance["Virgin-Device-Id"]*/;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if ((string)HttpClientContext.Get("APISessionId") != null)
                LogOutSession((string)HttpClientContext.Get("APISessionId")/*HttpContext.Current.Items["APISessionId"]*/.ToString());
            if (ClientContext.Instance != null)
                ClientContext.Instance.Clear();
            if (DeviceId != null && RegId != 0)
                Task.Run(() => CommonUtilites.UpdateNotification(RegId, DeviceId, "LogOut", lang: lang));
            return new booleanResult() { Response = validationMsg[ResponseCode.Success].Result };
        }

        internal booleanResult ClearCurrentSession()
        {
            return new booleanResult();
        }

        internal RegistrationValidationResponse CheckUserData(string Email, string Password, string Lang, string OTP, out UserProfileData UserProfileData, bool SkipPassword, bool isSocial)
        {
            RegistrationValidationResponse Response = new RegistrationValidationResponse();
            Response.Result = new StatusInformation();
            Response.Result.Status = StatusCode.Valid;
            //string SJoiningDate = null;
            Access Access = null;
            int scheduledaction = 0;
            bool hadbookednumber = false;
            bool TakingPassword = false;
            UserProfileData = null;
            string OwnerEmail;
            string NewSessionId = HttpClientContext.Get("APISessionId");
            using (WSCEntities db = new WSCEntities())
            {

                var user = db.Registration.Where(z => z.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase)).OrderByDescending(x => x.DateTime).FirstOrDefault();
                if (string.IsNullOrWhiteSpace(Password))
                {
                    //if (!isSocial)
                    //{
                    if (user != null)
                    {
                        hadbookednumber = db.Booked_Numbers.Any(p => p.Email == Email && p.RegId == user.ID && (p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commitToChangeNumber || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && (p.BookingExpiryDate > DateTime.Now || p.BookingStatus == 1));

                    }

                    var userNumber = user != null ? db.Booked_Numbers.Where(x => x.IsPrimary == true && x.BookingStatus == 0 && x.RegId == user.ID).FirstOrDefault() : null;
                    Response.PassportID = userNumber != null ? user?.CustomerEligibililty.PassportID : null;
                    Response.isoCode = userNumber != null ? user?.CustomerEligibililty.isoCode3 : null;

                    //add this code for checking, if the email  had commited or initial numbers
                    //to avoid infinte loop and prevent code to call registeration more than 1 time

                    if (hadbookednumber == false)
                    {

                        var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email /*&& x.RegId == user.ID*/);

                        if (bookednumber == null)
                        {
                            hadbookednumber = true;
                        }

                    }
                    //}
                    else
                    {
                        hadbookednumber = true;
                    }
                }
                else
                {

                    var userNumber = user != null ? db.Booked_Numbers.Where(x => x.IsPrimary == true && x.BookingStatus == 0 && x.RegId == user.ID).FirstOrDefault() : null;

                    if (user.CustomerEligibililtyID != null)
                    {
                        Response.PassportID = userNumber != null ? user?.CustomerEligibililty.PassportID : null;
                        Response.isoCode = userNumber != null ? user?.CustomerEligibililty.isoCode3 : null;
                    }
                    // Response.TypeId = userNumber != null ? user?.CustomerEligibililty.IDType : null;
                    if (user.Booked_Numbers.Any(x => x.RegId == user.ID && (x.ReservationStatus == (int)ReservationType.Termination)) && !(user.Booked_Numbers.Any(y => y.RegId == user.ID && (y.ReservationStatus == (int)ReservationType.commit) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && (p.Booked_Numbers.BookingExpiryDate > DateTime.Now || p.Booked_Numbers.BookingStatus == 1) && p.AccessTypeID == 1))))
                    {

                        TakingPassword = true;
                        hadbookednumber = false;
                    }
                    else { hadbookednumber = true; }

                }

                Response.TypeId = user != null ? user?.CustomerEligibililty?.IDType : null;
                if (user != null && (!user.IsActive || (user.AccountStatus != null && (user.AccountStatus == (int)AccountStatus.Terminated))))
                {
                    Response.loginStatus = LoginStatus.Terminated;
                    Response.Email = null;
                    return Response;
                }
                ////-------------------------------------------------------
                //if (user != null && hadbookednumber)
                //{
                //    int blockDurationInMin = 0;
                //    if (CommonUtilites.CheckIsBlocked(user.ID, Core.Utilites.BusinessProcess.Login, out blockDurationInMin))
                //    {
                //        if (ClientContext.Instance["ReleaseBlockedTime"] == null)
                //            ClientContext.Instance.Add("ReleaseBlockedTime", blockDurationInMin.ToString());
                //        Response.Email = null;
                //        Response.loginStatus = LoginStatus.NumberBlockedDueToFailureRetry;
                //        Response.Email = null;
                //        return Response;
                //    }
                //}
                //-------------------------------------------------------
                if (user != null && hadbookednumber)
                {

                    if (((user.Password == CommonSecurity.EncryptPassword(Password) || SkipPassword) || ((string.IsNullOrWhiteSpace(user.Password) && string.IsNullOrEmpty(Password)) && (user.IsSubscribed == null || user.IsSubscribed == false))))
                    {

                        Core.CRMIntegration.ReadCustomerResponse CustomerData;
                        var LoginProvider = user.RegistrationLoginProvider.FirstOrDefault();
                        bool isPasswordSet = true;

                        if (string.IsNullOrEmpty(user.Password) || (SkipPassword && !isSocial))
                        {
                            Response.loginStatus = LoginStatus.yourPasswordIsNotSet;
                            isPasswordSet = false;
                        }
                        //owner Email 

                        var bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && (x.ReservationStatus == 3 || x.ReservationStatus == 1 || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && x.IsPrimary == true);
                        if (bookedNumberId != null)
                        {
                            bookedNumberId.Language = Lang;
                            db.SaveChanges();
                            Access = db.Access.FirstOrDefault(z => /*z.RegID == user.ID && */z.BookedNumberID == bookedNumberId.ID && z.AccessTypeID == 1);
                        }
                        if (Access == null)
                        {
                            OwnerEmail = user.Email;
                        }
                        else
                        {
                            Registration RegidForOwner = db.Registration.FirstOrDefault(z => z.ID == Access.RegID);
                            OwnerEmail = RegidForOwner.Email;

                        }

                        if (EnableOTP)
                        {
                            var Activenumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary == true);
                            if (Activenumber != null && Activenumber.BookedNumber != null)
                            {
                                if (string.IsNullOrEmpty(OTP))
                                {


                                    //send otp ---
                                    Response.loginStatus = SendOTP(Activenumber.BookedNumber);
                                    if (Response.loginStatus == LoginStatus.OTPSentSuccessfully)
                                    {
                                        Response.loginStatus = LoginStatus.EmailAndPasswordMatchOTPSent;
                                        return Response;
                                    }
                                    else
                                    {
                                        return Response;
                                    }


                                }
                                else
                                {
                                    if (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP)
                                    { }
                                    else
                                    {
                                        //Validate otp
                                        Response.loginStatus = VerifyOTP(Activenumber.BookedNumber, OTP);
                                        if (Response.loginStatus != LoginStatus.Success)
                                            return Response;
                                    }
                                }
                            }
                        }

                        //if (GetActivationDate)
                        //{
                        //    SubscribtionData subscribtionDetails = null;
                        //    int result = NobillCustomerDetails.GetSubscribtionData(bookedNumberId.BookedNumber, out subscribtionDetails);

                        //    if (result == 0)
                        //    {
                        //        string accountNumber = subscribtionDetails.account_number;
                        //        ActivationService.ActivationServiceClient Client = new ActivationService.ActivationServiceClient();
                        //        try
                        //        {

                        //            SJoiningDate = Client.GetActivationDateByAccountNo(accountNumber).ToWSCFormat();
                        //            if (SJoiningDate == null)
                        //            {
                        //                SJoiningDate = user.DateTime.ToWSCFormat();
                        //            }
                        //        }
                        //        catch
                        //        {
                        //            SJoiningDate = user.DateTime.ToWSCFormat();
                        //        }
                        //    }

                        //}
                        //else
                        //{
                        //    SJoiningDate = user.DateTime.ToWSCFormat();
                        //}

                        UserProfileData = new UserProfileData()
                        {
                            EmailAddress = Email,
                            IsEmailVerified = user.IsEmailVerified,
                            isSubscribed = user.IsSubscribed.HasValue ? user.IsSubscribed.Value : false,
                            isPasswordSet = isPasswordSet,
                            UID = user.ID,
                            #region UpdateProfile

                            JoiningDate = user.DateTime.ToWSCFormat(),
                            AnyFrozenNumber = false,//IsFrozenNumber(user.Booked_Numbers.Where(p => p.ReservationStatus == 3).ToList()),
                            FlowStatus = (int)CommonUtilites.GetFlowStatus(user.ID, out CustomerData, true),
                            force_3ds = Convert.ToBoolean(Force_3ds),
                            OwnerEmail = OwnerEmail
                            #endregion UpdateProfile
                        };
                        if (CustomerData.StatusCode != Convert.ToInt32(Core.CRMIntegration.CRMEnums.CRM_Response.Success))
                        {
                            Response.loginStatus = LoginStatus.Faild;
                            return Response;
                        }
                        using (PaymentGateWayAPIs payment = new PaymentGateWayAPIs())
                        {
                            UserCreditCard card = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == user.ID && p.IsActive);
                            if (card != null)
                            {
                                Core.wsPaymentGateWay.CreditCardRegistrationResponse creditcardregistrationresponse = payment.GetCreditCardInfo(card.CreditID);
                                LP.WSC.Core.Logs.Logs.IntegrationError("Login", "ErrorMessage=" + "Login" + "" + "ResponseCode=" + creditcardregistrationresponse.ExpiryDate, null);
                                if (!string.IsNullOrEmpty(UserProfileData.CardExpiryDate))
                                    UserProfileData.CardExpiryDate = Convert.ToDateTime(creditcardregistrationresponse.ExpiryDate).ToUniversalTime().ToString("dd-MM-yyyy HH:mm:ss");
                            }
                        }
                        if (user.ScheduledActionDate != null)
                        {
                            if (user.IsTerminationScheduled == true)
                            {
                                scheduledaction = (int)eScheduledAction.Termination;
                                UserProfileData.ScheduledAction = scheduledaction;
                                UserProfileData.ScheduledActionDate = user.ScheduledActionDate.ToWSCFormat();
                            }
                            else if (user.IsPlanPaused == true)
                            {
                                string bookednumber = GetActivatedNumber(user);
                                if (user.ScheduledActionDate > DateTime.Now && GetNextPlanRenewal(bookednumber) == false)
                                {
                                    scheduledaction = (int)eScheduledAction.Hibernation;
                                    UserProfileData.ScheduledAction = scheduledaction;
                                    UserProfileData.ScheduledActionDate = user.ScheduledActionDate.Value.ToWSCFormat();
                                }
                            }
                        }
                        if (LoginProvider != null)
                        {

                            var LoginProviderDetails = LoginProvider.RegistrationLoginProviderDetails.LastOrDefault();
                            if (LoginProviderDetails != null)
                            {
                                UserProfileData.FirstName = LoginProviderDetails.FirstName;
                                UserProfileData.LastName = LoginProviderDetails.LastName;
                                UserProfileData.PhotoURL = LoginProviderDetails.AvatarURL;
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(user.CustomerID))
                        {
                            string Language = HttpClientContext.Get("Lang");
                            if (string.IsNullOrEmpty(Language))
                                Language = "en";
                            if (CustomerData.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                            {
                                bool IsCRM_Name = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsCRMname"] ?? "false");

                                UserProfileData.BirthDate = CustomerData.Data.birthdate;
                                UserProfileData.SpokenLanguage = CustomerData.Data.languagepreference;
                                UserProfileData.FirstName = CustomerData.Data.firstname;
                                UserProfileData.LastName = IsCRM_Name ? "" : CustomerData.Data.lastname; ;
                                UserProfileData.gender = CustomerData.Data.gender;
                                UserProfileData.IsUnderRecurringPaymentAge = false;//!string.IsNullOrEmpty(CustomerData.Data?.birthdate) ? CommonUtilites.CustomerIsUnderage(CustomerData.Data?.birthdate) : false;
                                if (CustomerData.Data.nationality != null)
                                {
                                    UserProfileData.nationality = CustomerData.Data.nationality;
                                }
                                if (CustomerData?.Data?.VATDetails?.TRN != null)
                                {
                                    UserProfileData.VATDetails = new DataContact.Login.VATDetails { CompanyAddress = CustomerData?.Data?.VATDetails?.Address1, CompanyName = CustomerData?.Data?.VATDetails?.CompanyName, TaxRegistrationNumber = CustomerData?.Data?.VATDetails?.TRN };
                                }

                                //-------update CRM With The Customer Lang ---------------------------
                                if (UpdateCRMLANG && !string.IsNullOrEmpty(user.AccountNumber))
                                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.UpdateCustomer(new LP.WSC.Core.CRMIntegration.UpdateCustomerRequest() { contactid = CustomerData.Data.contactid, emailaddress = Email, LanguagePreference = Language }));

                                if (UpdateNobillLANG)
                                {
                                    if (Language.ToLower() == "ar")
                                        Task.Run(() => NobillCustomerDetails.ModifySubscription(bookedNumberId.BookedNumber, SubscribtionPropertyName.locale, SubscibtionPropertyValue.ar));
                                    else
                                        Task.Run(() => NobillCustomerDetails.ModifySubscription(bookedNumberId.BookedNumber, SubscribtionPropertyName.locale, SubscibtionPropertyValue.en_GB));
                                }
                            }
                            else
                            {
                                Response.SessionID = string.Empty;
                                Response.loginStatus = LoginStatus.Faild;
                            }
                        }
                        if (user.RefererCode == null && UserProfileData.FlowStatus == (int)FlowStatus.SIMActivated)
                        {
                            //UserProfileData.RefererCode = CommonUtilites.GenerateRefererCodeAndSave((CustomerData.Data.firstname + CustomerData.Data.lastname).Replace(" ", ""), user.ID);
                        }
                        else
                        {
                            UserProfileData.RefererCode = null;//user?.PromoCode?.Code;
                        }

                        if (_GetUserIdNumber)
                        {
                            string Activaebookednumber = null;
                            if (user.Booked_Numbers.FirstOrDefault(x => x.BookingStatus == 1 && x.IsPrimary == true) != null)
                                Activaebookednumber = user.Booked_Numbers.FirstOrDefault(x => x.BookingStatus == 1 && x.IsPrimary == true).BookedNumber;
                            if (Activaebookednumber != null)
                            {
                                bool ispostpaid = false;
                                string subscriptionType = null;
                                string value;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(Activaebookednumber, out subscriptionType);

                                int PropertyValue = NobillCustomerDetails.GetPropertyValue(Activaebookednumber, "ProductCode", out value);
                                if (value != null)
                                    if (postpaidproducts.Contains(value))
                                        ispostpaid = true;


                                Response.IdNumber = getUserIdNumber(Activaebookednumber, ispostpaid, HttpClientContext.Get("Lang").ToLower());
                            }
                            else if (user.CustomerEligibililtyID != null && user.CustomerEligibililty.IDNumber != null)
                                Response.IdNumber = user.CustomerEligibililty.IDNumber;
                            else
                                Response.IdNumber = null;
                        }
                        Response.SessionID = NewSessionId;
                        ClientContext.APISessionId(NewSessionId);
                        if (ClientContext.Instance == null)
                            ClientContext.Instance = new APISession();


                        //-------------------ADD New Changes for to check if it is a app login -----------------------------

                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("ChannelID")))
                        {
                            string _channelID = (string)HttpClientContext.Get("ChannelID").ToLower();
                            List<string> AllowedChannellist = AllowedChannel.ToStringList();
                            foreach (string channel in AllowedChannellist)
                            {
                                if (channel.ToLower() == _channelID)
                                {
                                    user.IsLoggedin = true;
                                    db.SaveChanges();
                                }
                            }
                        }
                        //--------------------------------------------------------------------------------------------------
                        //------------------------------ Object reference Error ------------------------------------------------------------
                        //try
                        //{
                        ClientContext.Instance.Add("RegId", user.ID.ToString());
                        //}
                        //catch
                        //{
                        //    Response.Email = null;
                        //    Response.loginStatus = LoginStatus.EmailAddressNotVerfied;
                        //    return Response;
                        //}
                        //--------------------------------------------------------------------------------------------
                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("ChannelID")))
                        {
                            ClientContext.Instance.Add("ChannelID", (string)HttpClientContext.Get("ChannelID"));
                            //ClientContext.Instance.Add("ChannelID", System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]);
                        }
                        else
                        {
                            ClientContext.Instance.Add("ChannelID", "Web");
                        }

                        ClientContext.Instance.Add("Email", Email);
                        ClientContext.Instance.Add("IsConnected", "True");
                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("AppVersion")))
                        {
                            ClientContext.Instance.Add("AppVersion", (string)HttpClientContext.Get("AppVersion"));
                        }
                        string BookedNumber = string.Empty;
                        Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegId == user.ID && p.ReservationStatus == (int)ReservationType.initial);
                        if (number != null)
                            BookedNumber = number.BookedNumber;

                        HttpClientContext.Add("BookedNumber", BookedNumber);

                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("Virgin-Device-Id")))
                        {
                            ClientContext.Instance.Add("DeviceID", (string)HttpClientContext.Get("Virgin-Device-Id"));

                            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                            string lang = (string)HttpClientContext.Get("Lang");
                            new System.Threading.Tasks.Task(() => CommonSession.addRegIDToUserDevice(user.ID, deviceId)).Start();
                            new System.Threading.Tasks.Task(() => CommonUtilites.UpdateNotification(user.ID, deviceId, "login", bookedNumberId.BookedNumber, lang: lang)).Start();
                            if (!string.IsNullOrEmpty(user.AccountNumber))
                                Task.Run(() => CRMWrapper.UpdateCustomer(new UpdateCustomerRequest() { contactid = user.CustomerID, LanguagePreference = Lang }));
                            //try
                            //{
                            /*new System.Threading.Tasks.Task(() =>*/
                            AssignInitialBookingToUserUsingDeviceId(user.ID, HttpClientContext.Get("Virgin-Device-Id"))/*)*/;

                            //}
                            //catch (Exception ex)
                            //{

                            //    db.CRM_LogTransaction.Add(new CRM_LogTransaction() { Request = ex.ToString() });
                            //    db.SaveChanges();
                            //}
                        }
                        return Response;
                    }
                    else
                    {
                        Response.Email = null;
                        Response.loginStatus = LoginStatus.WrongUserNameOrPassword;
                        return Response;
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(Password) || TakingPassword)
                    {

                        //using (ServRegister.SCRegisterClient Client = new ServRegister.SCRegisterClient())
                        //{

                        string ChannelID = "Android";
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                        {
                            ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                        }
                        string DeviceID = string.Empty;
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                        {
                            DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                        }
                        IRestResponse response = null;
                        RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRegisterURL"]);
                        RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RegisterApiURL"], RestSharp.Method.POST);
                        request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                        request.AddParameter("Email", Email, ParameterType.QueryString);
                        if (TakingPassword) request.AddParameter("password", Password, ParameterType.QueryString);
                        else request.AddParameter("password", "", ParameterType.QueryString);
                        request.AddParameter("lang", Lang, ParameterType.QueryString);
                        request.AddParameter("ChannelID", ChannelID, ParameterType.QueryString);
                        request.AddParameter("DeviceID", DeviceID, ParameterType.QueryString);
                        request.AddParameter("isSocial", isSocial, ParameterType.QueryString);

                        response = client.Execute(request);
                        // booleanResult regresult = JsonConvert.DeserializeObject<booleanResult>(response.Content);
                        Response.loginStatus = LoginStatus.NewlyRegistered;
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            HttpClientContext.Add("ResponseCode", "9");
                            UserProfileData userdata = new UserProfileData();
                            userdata.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return CheckUserData(Email, Password, Lang, OTP, out userdata, SkipPassword, isSocial);
                        }
                    }
                    //}
                    else
                    {
                        Response.Email = null;
                        Response.loginStatus = LoginStatus.WrongUserNameOrPassword;
                        return Response;
                    }
                }
            }
            Response.Email = null;

            return Response;
        }

        internal RegistrationValidationResponse CheckUserDataBYOTP(string MSISDN, string Email, string OTP, string Lang, out UserProfileData UserProfileData, bool SkipPassword, bool isSocial)
        {
            RegistrationValidationResponse Response = new RegistrationValidationResponse();
            Response.Result = new StatusInformation();
            Response.Result.Status = StatusCode.Valid;
            Access Access = null;
            int scheduledaction = 0;
            bool hadbookednumber = false;
            bool TakingPassword = false;
            UserProfileData = null;
            string OwnerEmail;
            string NewSessionId = HttpClientContext.Get("APISessionId");//  ClientContext.Instance["APISessionId"]  HttpContext.Current.Items["APISessionId"].ToString(); HttpClientContext.Get("APISessionId")
            using (WSCEntities db = new WSCEntities())
            {
                if (string.IsNullOrWhiteSpace(OTP))
                {
                    Response.Email = null;
                    Response.loginStatus = LoginStatus.WrongOTPORExpired;
                    return Response;
                }
                var user = db.Registration.Where(z => z.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase)).OrderByDescending(x => x.DateTime).FirstOrDefault();

                //-------------------------------------------------------
                if (user != null)
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }
                    bool OTPValidation = db.VerificationOTP.Any(x => x.Code == OTP && x.MSISDN == MSISDN && x.Status == 1 && x.ExpiryDate > DateTime.Now);
                    if (OTPValidation || OTP == testOTP)
                    {
                        if (OTPValidation)
                        {
                            VerificationOTP _otp = db.VerificationOTP.FirstOrDefault(x => x.Code == OTP && x.MSISDN == MSISDN && x.Status == 1 && x.ExpiryDate > DateTime.Now);
                            if (_otp != null)
                            {
                                _otp.Status = 0;
                                db.SaveChanges();
                            }
                        }
                        Core.CRMIntegration.ReadCustomerResponse CustomerData;
                        var LoginProvider = user.RegistrationLoginProvider.FirstOrDefault();
                        bool isPasswordSet = true;

                        if (string.IsNullOrEmpty(user.Password) || (SkipPassword && !isSocial))
                        {
                            Response.loginStatus = LoginStatus.yourPasswordIsNotSet;
                            isPasswordSet = false;
                        }
                        //owner Email 

                        var bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && (x.ReservationStatus == 3 || x.ReservationStatus == 1) && x.IsPrimary == true);
                        if (bookedNumberId != null) Access = db.Access.FirstOrDefault(z => /*z.RegID == user.ID && */z.BookedNumberID == bookedNumberId.ID && z.AccessTypeID == 1);

                        if (Access == null)
                        {
                            OwnerEmail = user.Email;
                        }
                        else
                        {
                            Registration RegidForOwner = db.Registration.FirstOrDefault(z => z.ID == Access.RegID);
                            OwnerEmail = RegidForOwner.Email;

                        }

                        UserProfileData = new UserProfileData()
                        {
                            EmailAddress = Email,
                            IsEmailVerified = user.IsEmailVerified,
                            isSubscribed = user.IsSubscribed.HasValue ? user.IsSubscribed.Value : false,
                            isPasswordSet = isPasswordSet,
                            UID = user.ID,
                            #region UpdateProfile
                            JoiningDate = user.DateTime.ToWSCFormat(),
                            AnyFrozenNumber = false,//IsFrozenNumber(user.Booked_Numbers.Where(p => p.ReservationStatus == 3).ToList()),
                            FlowStatus = (int)CommonUtilites.GetFlowStatus(user.ID, out CustomerData, true),
                            force_3ds = Convert.ToBoolean(Force_3ds),
                            OwnerEmail = OwnerEmail
                            #endregion UpdateProfile
                        };
                        if (CustomerData.StatusCode != Convert.ToInt32(Core.CRMIntegration.CRMEnums.CRM_Response.Success))
                        {
                            Response.loginStatus = LoginStatus.Faild;
                            return Response;
                        }
                        using (PaymentGateWayAPIs payment = new PaymentGateWayAPIs())
                        {
                            UserCreditCard card = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == user.ID && p.IsActive);
                            if (card != null)
                            {
                                Core.wsPaymentGateWay.CreditCardRegistrationResponse creditcardregistrationresponse = payment.GetCreditCardInfo(card.CreditID);
                                if (!string.IsNullOrEmpty(UserProfileData.CardExpiryDate))
                                    UserProfileData.CardExpiryDate = Convert.ToDateTime(creditcardregistrationresponse.ExpiryDate).ToUniversalTime().ToString("dd-MM-yyyy HH:mm:ss");
                            }
                        }
                        if (user.ScheduledActionDate != null)
                        {
                            if (user.IsTerminationScheduled == true)
                            {
                                scheduledaction = (int)eScheduledAction.Termination;
                                UserProfileData.ScheduledAction = scheduledaction;
                                UserProfileData.ScheduledActionDate = user.ScheduledActionDate.ToWSCFormat();
                            }
                            else if (user.IsPlanPaused == true)
                            {
                                string bookednumber = GetActivatedNumber(user);
                                if (user.ScheduledActionDate > DateTime.Now && GetNextPlanRenewal(bookednumber) == false)
                                {
                                    scheduledaction = (int)eScheduledAction.Hibernation;
                                    UserProfileData.ScheduledAction = scheduledaction;
                                    UserProfileData.ScheduledActionDate = user.ScheduledActionDate.Value.ToWSCFormat();
                                }
                            }
                        }
                        if (LoginProvider != null)
                        {

                            var LoginProviderDetails = LoginProvider.RegistrationLoginProviderDetails.LastOrDefault();
                            if (LoginProviderDetails != null)
                            {
                                UserProfileData.FirstName = LoginProviderDetails.FirstName;
                                UserProfileData.LastName = LoginProviderDetails.LastName;
                                UserProfileData.PhotoURL = LoginProviderDetails.AvatarURL;
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(user.CustomerID))
                        {
                            string Language = HttpClientContext.Get("Lang");
                            if (string.IsNullOrEmpty(Language))
                                Language = "en";
                            if (CustomerData.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                            {

                                UserProfileData.BirthDate = CustomerData.Data.birthdate;
                                UserProfileData.SpokenLanguage = CustomerData.Data.languagepreference;
                                UserProfileData.FirstName = CustomerData.Data.firstname;
                                UserProfileData.LastName = CustomerData.Data.lastname;
                                UserProfileData.gender = CustomerData.Data.gender;
                                UserProfileData.IsUnderRecurringPaymentAge = !string.IsNullOrEmpty(CustomerData.Data?.birthdate) ? CommonUtilites.CustomerIsUnderage(CustomerData.Data?.birthdate) : false;
                                if (CustomerData.Data.nationality != null)
                                {
                                    UserProfileData.nationality = CustomerData.Data.nationality;
                                }
                                if (CustomerData?.Data?.VATDetails?.TRN != null)
                                {
                                    UserProfileData.VATDetails = new DataContact.Login.VATDetails { CompanyAddress = CustomerData?.Data?.VATDetails?.Address1, CompanyName = CustomerData?.Data?.VATDetails?.CompanyName, TaxRegistrationNumber = CustomerData?.Data?.VATDetails?.TRN };
                                }
                                //-------update CRM With The Customer Lang ---------------------------
                                if (UpdateCRMLANG && !string.IsNullOrEmpty(user.AccountNumber))
                                    Task.Run(() => LP.WSC.Core.CRMIntegration.CRMWrapper.UpdateCustomer(new LP.WSC.Core.CRMIntegration.UpdateCustomerRequest() { contactid = CustomerData.Data.contactid, emailaddress = Email, LanguagePreference = Language }));

                                if (UpdateNobillLANG)
                                {
                                    if (Language.ToLower() == "ar")
                                        Task.Run(() => NobillCustomerDetails.ModifySubscription(bookedNumberId.BookedNumber, SubscribtionPropertyName.locale, SubscibtionPropertyValue.ar));
                                    else
                                        Task.Run(() => NobillCustomerDetails.ModifySubscription(bookedNumberId.BookedNumber, SubscribtionPropertyName.locale, SubscibtionPropertyValue.en_GB));
                                }
                            }
                            else
                            {
                                Response.SessionID = string.Empty;
                                Response.loginStatus = LoginStatus.Faild;
                            }
                        }
                        if (user.RefererCode == null && UserProfileData.FlowStatus == (int)FlowStatus.SIMActivated)
                        {
                            //UserProfileData.RefererCode = CommonUtilites.GenerateRefererCodeAndSave((CustomerData.Data.firstname + CustomerData.Data.lastname).Replace(" ", ""), user.ID);
                        }
                        else
                        {
                            UserProfileData.RefererCode = null;//user?.PromoCode?.Code;
                        }
                        Response.SessionID = NewSessionId;
                        ClientContext.APISessionId(NewSessionId);
                        if (ClientContext.Instance == null)
                            ClientContext.Instance = new APISession();
                        if (_GetUserIdNumber)
                        {
                            string Activaebookednumber = user.Booked_Numbers.FirstOrDefault(x => x.BookingStatus == 1 && x.IsPrimary == true).BookedNumber ?? null;
                            if (Activaebookednumber != null)
                            {
                                bool ispostpaid = false;
                                string subscriptionType = null;
                                string value;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(Activaebookednumber, out subscriptionType);

                                int PropertyValue = NobillCustomerDetails.GetPropertyValue(Activaebookednumber, "ProductCode", out value);
                                if (value != null)
                                    if (postpaidproducts.Contains(value))
                                        ispostpaid = true;


                                Response.IdNumber = getUserIdNumber(Activaebookednumber, ispostpaid, HttpClientContext.Get("Lang").ToLower());
                            }
                            else if (user.CustomerEligibililtyID != null && user.CustomerEligibililty.IDNumber != null)
                                Response.IdNumber = user.CustomerEligibililty.IDNumber;
                            else
                                Response.IdNumber = null;

                        }
                        //-------------------ADD New Changes for to check if it is a app login -----------------------------

                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("ChannelID")))
                        {
                            string _channelID = (string)HttpClientContext.Get("ChannelID").ToLower();
                            List<string> AllowedChannellist = AllowedChannel.ToStringList();
                            foreach (string channel in AllowedChannellist)
                            {
                                if (channel.ToLower() == _channelID)
                                {
                                    user.IsLoggedin = true;
                                    db.SaveChanges();
                                }
                            }
                        }
                        //--------------------------------------------------------------------------------------------------
                        //------------------------------ Object reference Error ------------------------------------------------------------
                        //try
                        //{
                        ClientContext.Instance.Add("RegId", user.ID.ToString());
                        //}
                        //catch
                        //{
                        //    Response.Email = null;
                        //    Response.loginStatus = LoginStatus.EmailAddressNotVerfied;
                        //    return Response;
                        //}
                        //--------------------------------------------------------------------------------------------
                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("ChannelID")))
                        {
                            ClientContext.Instance.Add("ChannelID", (string)HttpClientContext.Get("ChannelID"));
                            //ClientContext.Instance.Add("ChannelID", System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]);
                        }
                        else
                        {
                            ClientContext.Instance.Add("ChannelID", "Web");
                        }

                        ClientContext.Instance.Add("Email", Email);
                        ClientContext.Instance.Add("IsConnected", "True");
                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("AppVersion")))
                        {
                            ClientContext.Instance.Add("AppVersion", (string)HttpClientContext.Get("AppVersion"));
                        }
                        string BookedNumber = string.Empty;
                        Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegId == user.ID && p.ReservationStatus == (int)ReservationType.initial);
                        if (number != null)
                            BookedNumber = number.BookedNumber;

                        HttpClientContext.Add("BookedNumber", BookedNumber);

                        if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("Virgin-Device-Id")))
                        {
                            ClientContext.Instance.Add("DeviceID", (string)HttpClientContext.Get("Virgin-Device-Id"));

                            string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                            string lang = (string)HttpClientContext.Get("Lang");
                            new System.Threading.Tasks.Task(() => CommonSession.addRegIDToUserDevice(user.ID, deviceId)).Start();
                            new System.Threading.Tasks.Task(() => CommonUtilites.UpdateNotification(user.ID, deviceId, "Login", bookedNumberId.BookedNumber, lang: lang)).Start();
                            //try
                            //{
                            /*new System.Threading.Tasks.Task(() =>*/
                            AssignInitialBookingToUserUsingDeviceId(user.ID, HttpClientContext.Get("Virgin-Device-Id"))/*)*/;

                            //}
                            //catch (Exception ex)
                            //{

                            //    db.CRM_LogTransaction.Add(new CRM_LogTransaction() { Request = ex.ToString() });
                            //    db.SaveChanges();
                            //}
                        }
                        return Response;
                    }
                    else
                    {
                        Response.Email = null;
                        Response.loginStatus = LoginStatus.WrongOTPORExpired;
                        return Response;
                    }
                }
                else
                {
                    Response.Email = null;
                    Response.loginStatus = LoginStatus.InValidMSISDN;
                    return Response;
                }
                //else
                //{
                //    if (string.IsNullOrWhiteSpace(Password) || TakingPassword)
                //    {

                //        //using (ServRegister.SCRegisterClient Client = new ServRegister.SCRegisterClient())
                //        //{

                //        string ChannelID = "Android";
                //        if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                //        {
                //            ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                //        }
                //        string DeviceID = string.Empty;
                //        if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                //        {
                //            DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                //        }
                //        IRestResponse response = null;
                //        RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRegisterURL"]);
                //        RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RegisterApiURL"], Method.POST);
                //        request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                //        request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                //        request.AddParameter("Email", Email, ParameterType.QueryString);
                //        if (TakingPassword) request.AddParameter("password", Password, ParameterType.QueryString);
                //        else request.AddParameter("password", "", ParameterType.QueryString);
                //        request.AddParameter("lang", Lang, ParameterType.QueryString);
                //        request.AddParameter("ChannelID", ChannelID, ParameterType.QueryString);
                //        request.AddParameter("DeviceID", DeviceID, ParameterType.QueryString);
                //        request.AddParameter("isSocial", isSocial, ParameterType.QueryString);

                //        response = client.Execute(request);
                //        // booleanResult regresult = JsonConvert.DeserializeObject<booleanResult>(response.Content);
                //        Response.loginStatus = LoginStatus.NewlyRegistered;
                //        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                //        {
                //            HttpClientContext.Add("ResponseCode", "9");
                //            UserProfileData userdata = new UserProfileData();
                //            userdata.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                //            return CheckUserData(Email, Password, Lang, out userdata, SkipPassword, isSocial);
                //        }
                //    }
                //    //}
                //    else
                //    {
                //        Response.Email = null;
                //        Response.loginStatus = LoginStatus.WrongUserNameOrPassword;
                //        return Response;
                //    }
                //}
            }
            Response.Email = null;

            return Response;
        }

        internal LoginData Login(string Email, string Password, string Lang, string OTP, bool SkipPassword = false, bool isSocial = false, string MSISDN = "")
        {
            string parentNumber = null;
            string OldSessionId = (string)HttpClientContext.Get("SessionId");
            UserProfileData userdata = new UserProfileData();
            LoginData logindata = new LoginData();
            RegexUtilities regUtil = new RegexUtilities();
            if (string.IsNullOrWhiteSpace(Email))
            {
                logindata.Response = validationMsg[ResponseCode.PhoneNumberNotFound].Result;
                return logindata;
            }
            if (string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
            {
                logindata.Response = validationMsg[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return logindata;
            }
            if (!regUtil.IsValidEmail(Email))
            {
                userdata.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                logindata.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                return logindata;
            }
            int result = ValidationIsSocialLogin(Email, isSocial);
            if (result == 1 && string.IsNullOrEmpty(Password))
            {
                userdata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughFacebookbefore].Result;
                logindata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughFacebookbefore].Result;
                return logindata;
            }
            else if (result == 2 && string.IsNullOrEmpty(Password))
            {
                userdata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughGooglebefore].Result;
                logindata.Response = validationMsg[ResponseCode.ItlookslikeyouregisteredthroughGooglebefore].Result;
                return logindata;
            }
            logindata.ValidationResponse = CheckUserData(Email, Password, Lang, OTP, out userdata, SkipPassword, isSocial);
            if (string.IsNullOrEmpty(userdata?.EmailAddress))
                userdata = new UserProfileData { EmailAddress = Email, OwnerEmail = Email };
            if (logindata.ValidationResponse.loginStatus == LoginStatus.EmailAndPasswordMatchOTPSent)
            {
                logindata.Response = validationMsg[ResponseCode.EmailAndPasswordMatchOTPSent].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.MaxOTPRetryExceeded)
            {
                logindata.Response = validationMsg[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.WrongOTPORExpired)
            {
                logindata.Response = validationMsg[ResponseCode.InvalidOTP].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.MaxOTPAttemptsExceeded)
            {
                logindata.Response = validationMsg[ResponseCode.MaxOTPAttemptsExceeded].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.Faild)
            {
                logindata.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                return logindata;
            }
            userdata.isSocialLogin = false;
            logindata.Profile = userdata;
            logindata.Profile.UID = GetRegId(Email);
            logindata.SessionID = logindata.ValidationResponse.SessionID;
            logindata.IdNumber = logindata.ValidationResponse.IdNumber;
            logindata.Profile.PassportID = logindata.ValidationResponse.PassportID;
            logindata.Profile.isoCode = logindata.ValidationResponse.isoCode;
            logindata.Profile.TypeId = logindata.ValidationResponse.TypeId;
            if (string.IsNullOrEmpty(Password))
                CommonSession.ClearSessionsDBExceptSessionID(Email, logindata.ValidationResponse.SessionID);

            string channelId = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            if (logindata.ValidationResponse.loginStatus == LoginStatus.EmailAddressNotVerfied)
            {
                var ConcurrentSessions = Task.Run(() => CommonSession.CheckConcurrentSessions(logindata.Profile.UID.ToString(), channelId));
                // DeviceWithSessionBinding.CheckDeviceWithSessionBinding();
                ClientContext.Instance.Add("IsLogin", "True");
                ClientContext.Instance.Add("IsConnected", "True");
                ClientContext.Instance.Add("IsSocialLogin", "False");
                logindata.Response = validationMsg[ResponseCode.EmailNotVerifyed].Result;
                return logindata;
            }

            if (logindata.ValidationResponse.loginStatus == LoginStatus.Loggedin)
            {
                string Language = HttpClientContext.Get("Lang");
                string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id");

                NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                Task.Run(() => UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                {
                    Lang = Language,//HttpClientContext.Get("Lang"),
                    DeviceId = new List<string>() { DeviceId/*(string)HttpClientContext.Get("Virgin-Device-Id")*/ },
                    Email = Email,
                    OperationType = "UPDATELANG",
                    WaitResponse = false


                }
                  ));


                //-----------------------Block Push Notification
                WSCEntities db = new WSCEntities();
                var UserDetails = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceId);
                if (HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User") != null && UserDetails != null && UserDetails.Booked_Numbers.Any(x => x.BookingStatus == 1 && x.ReservationStatus == 3))
                {
                    bool block = false;
                    if (HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User") != null && HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User") != string.Empty)
                        block = Convert.ToBoolean(HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User"));
                    if (block)
                    {
                        Task.Run(() => UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                        {

                            OperationType = "CHANGECHANNELPERMISSIONS",
                            userChannelPermission = new NotificationContract.UserChannelPermission { Informative_PushIsEnable = false, Campaign_PushIsEnable = false },
                            MSISDN = new List<string>() { UserDetails.Booked_Numbers.FirstOrDefault(x => x.BookingStatus == 1 && x.ReservationStatus == 3 && x.IsPrimary == true).BookedNumber },
                            Email = Email,
                            DeviceId = new List<string>() { DeviceId },

                        }
                        ));
                    }

                }
                //---------------------------------------------------------------------

                //------------------Send Contact number-----------------------------
                try
                {
                    string Contactnumber = null;
                    Booked_Numbers numbersdetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == logindata.Profile.UID && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.IsPrimary == true);
                    if (numbersdetails != null)
                    {
                        if (numbersdetails.ProductCode != null ? productCodefor5G.Contains(Convert.ToInt16(numbersdetails.ProductCode)) ? true : false : false)
                        {
                            CustomerContactInfo _customerContactnumber = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == logindata.Profile.UID);
                            if (_customerContactnumber != null)
                                Contactnumber = _customerContactnumber.ContactNumber;
                        }

                    }
                    bool sendEmailForNotification = false;
                    if (_eligibilieTypesForEmail.Any(value => value == logindata.Profile.TypeId))
                        sendEmailForNotification = true;

                    Task.Run(() => UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                    {
                        Lang = Language,//HttpClientContext.Get("Lang"),
                        DeviceId = new List<string>() { DeviceId/*(string)HttpClientContext.Get("Virgin-Device-Id")*/ },
                        Email = Email,
                        OperationType = "ChangeContactNumber",
                        WaitResponse = false,
                        ContactNumber = sendEmailForNotification ? logindata.Profile.EmailAddress : Contactnumber,
                        MSISDN = new List<string>()
                        {
                            numbersdetails.BookedNumber
                        }
                    }
                ));
                    if (!string.IsNullOrEmpty(MSISDN))
                    {


                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                        if (oBooked_Numbers != null)
                        {
                            oBooked_Numbers.Language = (string)HttpClientContext.Get("Virgin-Lang");
                            db.SaveChanges();
                        }
                    }


                }
                catch
                {

                }
                //------------------Send Contact number-----------------------------
                userdata.Response = validationMsg[ResponseCode.Success].Result;
                var ConcurrentSessions = Task.Run(() => CommonSession.CheckConcurrentSessions(logindata.Profile.UID.ToString(), channelId));

                //DeviceWithSessionBinding.CheckDeviceWithSessionBinding();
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
                var ConcurrentSessions = Task.Run(() => CommonSession.CheckConcurrentSessions(logindata.Profile.UID.ToString(), channelId));
                //DeviceWithSessionBinding.CheckDeviceWithSessionBinding();
                ClientContext.Instance.Add("Email", Email);
                ClientContext.Instance.Add("IsSocialLogin", "False");
                userdata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                if (SkipPassword != true && !SkipVerificationEmail)
                    SendVerificationEmailToSetPassword(logindata.Profile.UID, Email);
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.NumberBlockedDueToFailureRetry)
            {
                logindata.Response = validationMsg[ResponseCode.LoginBlocked].Result;
                logindata.Response.ErrorMessage = string.Format(logindata.Response.ErrorMessage, "your account will be released after " + ClientContext.Instance["ReleaseBlockedTime"] + " minutes");
                logindata.ReleaseBlockedTime = ClientContext.Instance["ReleaseBlockedTime"];
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.Terminated)
            {
                logindata.Response = validationMsg[ResponseCode.YourEmailAlreadyTerminated].Result;
                return logindata;
            }
            logindata.Response = validationMsg[ResponseCode.Failure].Result;
            return logindata;
        }


        private bool SendVerificationEmailToSetPassword(int regId, string email)
        {
            //using (PasswordMGMT.SCPasswordManagementClient client = new PasswordMGMT.SCPasswordManagementClient())
            //{
            string SecTokn = (string)HttpClientContext.Get("SecTokn") ?? "";
            string UserIP = (string)HttpClientContext.Get("UserIP") ?? "";
            string LoginId = (string)HttpClientContext.Get("LoginId") ?? "";
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id") ?? "";

            //    //System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", (string)HttpClientContext.Get("LoginId") ?? "");

            //    using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
            //    {
            //        //System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
            //        //System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
            //        //System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
            //        //System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceId);
            IRestResponse response = null;
            RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBasePasswordMGMTURL"]);
            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["PasswordMGMTApiURL"], RestSharp.Method.POST);
            //request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
            request.AddHeader("Loginid", LoginId);
            request.AddHeader("Sectokn", SecTokn);
            request.AddHeader("Userip", UserIP);
            request.AddHeader("Virgin-Device-Id", DeviceId);
            request.AddParameter("email", email, ParameterType.QueryString);


            using (WSCEntities db = new WSCEntities())
            {
                Verification verification = db.Verification.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == regId);
                if (verification == null || (verification != null && verification.ExpiryDate < DateTime.Now))
                    // return client.SendResetPasswordEmail(email).Response.IsSuccess;
                    response = client.Execute(request);
                if (response != null && response.StatusCode == System.Net.HttpStatusCode.OK)
                    return true;
                return false;
            }
            //}
            //}
        }

        public LoginData SocialLogin(string token, SocialMediaType socialMediaType, string lang)
        {

            LoginData logindata = new LoginData();
            int registrationID;
            int socialRegistrationID;
            int providerType = (int)socialMediaType;
            string AppID = string.Empty;
            string SecretID = string.Empty;
            using (var db = new WSCEntities())
            {

                UserSocialProfile SocialLoginResult = new UserSocialProfile();
                switch (socialMediaType)
                {
                    case SocialMediaType.facebook:


                        var provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.facebook);
                        AppID = provider.ApplicationId;
                        SecretID = provider.SecretId;

                        SocialLoginResult = FaceBook.GetFaceBookUserData(token, AppID, SecretID);
                        break;
                    case SocialMediaType.google:

                        var googleProvider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.google);
                        SocialLoginResult = Google.GetGoogleUserInfo(token, googleProvider.ApplicationId);
                        break;
                    case SocialMediaType.Google_Android:

                        var Google_Android_Provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.Google_Android);
                        SocialLoginResult = Google.GetGoogleUserInfo(token, Google_Android_Provider.ApplicationId);
                        break;
                    case SocialMediaType.Google_Web:
                        var web_Provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.Google_Web);
                        SocialLoginResult = Google.GetGoogleUserInfo(token, web_Provider.ApplicationId);
                        break;
                    case SocialMediaType.Apple:
                        var Apple_Provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.Apple);
                        SocialLoginResult = Apple.GetUserInfo(token, Apple_Provider.ApplicationId, Apple_Provider.SecretId);
                        break;
                    default:
                        logindata.Response = validationMsg[ResponseCode.SocailLoginFailedintegrated].Result;
                        return logindata;
                }
                if (SocialLoginResult == null)
                {
                    if (socialMediaType == SocialMediaType.facebook)
                        LP.WSC.Core.Logs.Logs.IntegrationError(socialMediaType.ToString(), "SocialLogin-facebook");
                    else if (socialMediaType == SocialMediaType.google)
                        LP.WSC.Core.Logs.Logs.IntegrationError(socialMediaType.ToString(), "SocialLogin-google");
                    else if (socialMediaType == SocialMediaType.Google_Android)
                        LP.WSC.Core.Logs.Logs.IntegrationError(socialMediaType.ToString(), "SocialLogin-Google_Android");
                    else if (socialMediaType == SocialMediaType.Apple)
                        LP.WSC.Core.Logs.Logs.IntegrationError(socialMediaType.ToString(), "SocialLogin-Apple");
                    logindata.Response = validationMsg[ResponseCode.SocailLoginFailedintegrated].Result;
                    return logindata;
                }

                //Registration registration = null;

                if (socialMediaType == SocialMediaType.Apple && SocialLoginResult.email == null)
                {
                    //registration = db.RegistrationLoginProvider.Where(p => p.UserId == SocialLoginResult.userId).FirstOrDefault()?.Registration;
                    //SocialLoginResult.email = db.RegistrationLoginProvider.Where(p => p.UserId == SocialLoginResult.userId).FirstOrDefault()?.Registration?.Email;
                    SocialLoginResult.email = db.RegistrationLoginProvider.Where(p => p.UserId == SocialLoginResult.userId).FirstOrDefault()?.RegistrationLoginProviderDetails.FirstOrDefault()?.Email;
                }
                else
                {
                    //registration = db.Registration.FirstOrDefault(x => x.Email == SocialLoginResult.email.Trim() && x.TerminationDate != null && !x.IsActive);
                }

                Registration registration = db.Registration.FirstOrDefault(x => x.Email == SocialLoginResult.email.Trim() && x.TerminationDate != null && !x.IsActive);

                if (string.IsNullOrEmpty(SocialLoginResult.email))
                {
                    logindata.Response = validationMsg[ResponseCode.SocailLoginEmailNotFound].Result;
                    return logindata;
                }
                else if (registration != null)
                {
                    logindata.Response = validationMsg[ResponseCode.YourEmailAlreadyTerminated].Result;
                    return logindata;
                }
                //check if user registered

                var registrationObj = db.Registration.FirstOrDefault(x => x.Email.Equals(SocialLoginResult.email, StringComparison.OrdinalIgnoreCase));
                var socialRegistrationObj = db.RegistrationLoginProvider.FirstOrDefault(x => (x.UserId == SocialLoginResult.userId && x.ProviderId == providerType));

                registrationID = (registrationObj == null) ? 0 : registrationObj.ID;
                socialRegistrationID = (socialRegistrationObj == null) ? 0 : socialRegistrationObj.Id;

                //Not Registered user OR  email is updated
                if (registrationID == 0)
                {
                    if (socialRegistrationID == 0)
                    {
                        //First Registration
                        //ADD Registration
                        registrationID = NewSocialRegistration(SocialLoginResult, providerType, token);
                        if (registrationID == -1)
                        {
                            logindata.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                            return logindata;
                        }
                    }
                    else
                    {
                        AddLoginProviderDetails(SocialLoginResult, socialRegistrationID, token);
                    }
                }
                else
                {
                    if (socialRegistrationID == 0)
                    {

                        AddLoginProviderWithDetails(SocialLoginResult, registrationID, providerType, token);
                        registrationObj.IsEmailVerified = true;
                        db.SaveChanges();
                    }
                    else
                    {
                        AddLoginProviderDetails(SocialLoginResult, socialRegistrationID, token);
                    }
                }
                //bool skipPassword = string.IsNullOrEmpty(registrationObj?.Password) ? true : false;
                //string Password = CommonSecurity.DecryptPassword(registrationObj?.Password);
                logindata = Login(SocialLoginResult.email, null/*Password*/, lang, null, true /*skipPassword*/, true);
                logindata.Profile.isSocialLogin = true;
                if (ClientContext.Instance != null)
                    ClientContext.Instance.Add("IsSocialLogin", "True");

            }
            return logindata;
        }

        int NewSocialRegistration(UserSocialProfile SocialLoginResult, int providerType, string token)
        {
            string DeviceId = string.Empty;
            string ChannelID = "Web";
            int registrationID = 0;
            if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
            {
                DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
            }
            AddCustomerResponse AddCusomer = CRMWrapper.AddCusomer(new AddCustomerRequest() { emailaddress = SocialLoginResult.email });
            if (AddCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || AddCusomer.Data == null || AddCusomer.Data.ContactId == null || AddCusomer.Data.AccountNo == null)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in SocialRegistration  , Email=" + SocialLoginResult.email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                return -1;
            }
            if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("ChannelID")))
            {
                ChannelID = (string)HttpClientContext.Get("ChannelID");
            }
            using (var db = new WSCEntities())
            {
                Registration registrationTbl = db.Registration.FirstOrDefault(p => p.DeviceId == DeviceId && p.Email.Trim() == "");
                if (registrationTbl == null)
                {
                    registrationTbl = new Registration
                    {
                        Email = SocialLoginResult.email,
                        DateTime = DateTime.Now,
                        AcountStatus = 1,
                        IsActive = true,
                        ChannelID = ChannelID,
                        DeviceId = DeviceId,
                        IsEmailValidated = true,
                    };
                    if (AddCusomer.Data != null && AddCusomer.Data.AccountNo != null && AddCusomer.Data.ContactId != null)
                    {
                        registrationTbl.AccountNumber = AddCusomer.Data.AccountNo = AddCusomer.Data.AccountNo;
                        registrationTbl.CustomerID = AddCusomer.Data.ContactId = AddCusomer.Data.ContactId;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in SocialRegistration  , Email=" + SocialLoginResult.email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status);
                        return -1;
                    }
                    db.Registration.Add(registrationTbl);
                }
                else
                {
                    registrationTbl.Email = SocialLoginResult.email;
                    registrationTbl.DateTime = DateTime.Now;
                    registrationTbl.AcountStatus = 1;
                    registrationTbl.IsActive = true;
                    registrationTbl.ChannelID = ChannelID;
                    registrationTbl.DeviceId = DeviceId;
                    registrationTbl.IsEmailValidated = true;
                    if (AddCusomer.Data != null && AddCusomer.Data.AccountNo != null && AddCusomer.Data.ContactId != null)
                    {
                        registrationTbl.AccountNumber = AddCusomer.Data.AccountNo = AddCusomer.Data.AccountNo;
                        registrationTbl.CustomerID = AddCusomer.Data.ContactId = AddCusomer.Data.ContactId;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in SocialRegistration  , Email=" + SocialLoginResult.email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status);
                        return -1;
                    }
                }
                //ADD RegistrationLoginProvider
                RegistrationLoginProvider RegistrationLoginProviderTbl = (new RegistrationLoginProvider
                {
                    //RegId = registrationTbl.ID,
                    ProviderId = providerType,
                    UserId = SocialLoginResult.userId,
                    Status = 1
                });
                registrationTbl.RegistrationLoginProvider.Add(RegistrationLoginProviderTbl);
                RegistrationLoginProviderDetails RegistrationLoginProviderDetailsTbl = (new RegistrationLoginProviderDetails
                {
                    Username = SocialLoginResult.name,
                    FirstName = SocialLoginResult.firstName,
                    LastName = SocialLoginResult.lastName,
                    Email = SocialLoginResult.email,
                    AvatarURL = SocialLoginResult.imagePath,
                    Datetime = DateTime.Now,
                    Token = token
                });
                RegistrationLoginProviderTbl.RegistrationLoginProviderDetails.Add(RegistrationLoginProviderDetailsTbl);
                registrationTbl.IsEmailVerified = true;
                db.SaveChanges();
                if (!CommonUtilites.UpdateNotification(registrationTbl.ID, DeviceId, "Register", lang: (string)HttpClientContext.Get("Lang")))
                {

                }
                registrationID = registrationTbl.ID;
            }
            return registrationID;
        }

        void AddLoginProviderDetails(UserSocialProfile SocialLoginResult, int registrationID, string token)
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
                    Datetime = DateTime.Now,
                    Token = token
                });
                db.RegistrationLoginProviderDetails.Add(RegistrationLoginProviderDetailsTbl);
                db.SaveChanges();
            }

        }

        void AddLoginProviderWithDetails(UserSocialProfile SocialLoginResult, int registrationID, int providerType, string token)
        {
            using (var db = new WSCEntities())
            {
                int registrationLoginProviderID = 0;
                RegistrationLoginProvider RegistrationLoginProviderTbl = (new RegistrationLoginProvider
                {
                    RegId = registrationID,
                    ProviderId = providerType,
                    UserId = SocialLoginResult.userId,
                    Status = 1
                });
                db.RegistrationLoginProvider.Add(RegistrationLoginProviderTbl);
                db.SaveChanges();
                registrationLoginProviderID = RegistrationLoginProviderTbl.Id;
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

        public bool IsFrozenNumber(List<Booked_Numbers> MsisdnList)
        {

            NobillCommunicator.VMNobillAPIs.SubscribtionData subscribtionData;
            foreach (var msisdn in MsisdnList)
            {
                subscribtionData = null;
                int responseResult = NobillCustomerDetails.GetSubscribtionData(msisdn.BookedNumber, out subscribtionData);
                if (subscribtionData.status == status.activeForzen)
                {
                    return true;
                }
            }
            return false;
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

        private void AssignInitialBookingToUserUsingDeviceId(int regId, string deviceID)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.FirstOrDefault(p => p.ID == regId);
                DateTime InitialexpiryDate = Intervalfun(ExtendedInitialReservePeriod);
                foreach (Booked_Numbers item in db.Booked_Numbers.Where(p => p.RegId == user.ID && p.Email == null && user.Email != ""))
                {
                    item.Email = user.Email;
                    item.BookingExpiryDate = InitialexpiryDate;
                }
                db.SaveChanges();

                new System.Threading.Tasks.Task(() => CheckMaximumCountOfReservedNumbers(regId, deviceID, user)).Start();
                // get pending bookings for the device id

                //List<Booked_Numbers> numberWithPaidPlan = user.Booked_Numbers.Where(p => p.RegId == regId && (p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.initial)).OrderByDescending(p => p.ID).ToList();
                //foreach (Booked_Numbers item in numberWithPaidPlan)
                //{
                //    int responseCode = -1;
                //    if (!Core.ValidateVanityNumberWithPlans.ValidateNumberWithPaidPlan(item.RegId ?? 0, item.BookedNumber))
                //    {
                //        responseCode = NumberBookingAPIs.UnReserveNumber(item.BookedNumber);
                //        if (responseCode == 0)
                //        {
                //            Core.ValidateVanityNumberWithPlans.CancelUserSelectedPlan(item.RegId ?? 0);
                //            item.ReservationStatus = (int)ReservationType.autoCancel;
                //            item.CancelReservationTime = DateTime.Now;
                //            db.SaveChanges();
                //        }
                //    }
                //}
            }
        }

        private void CheckMaximumCountOfReservedNumbers(int regId, string deviceID, Registration user)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var bookings = db.Booked_Numbers.Where(p => p.RegId == user.ID).ToList();
                // check if there is any
                if (bookings == null || bookings.Count == 0)
                {
                    return;
                }
                if (user == null)
                    return;
                List<Booked_Numbers> countOfInitialBooking = bookings.Where(p => (p.ReservationStatus == (int)ReservationType.initial && p.BookingStatus == 0)).ToList();
                List<Booked_Numbers> countOfCommitedBooking = bookings.Where(p => (p.ReservationStatus == (int)ReservationType.commit || (p.ReservationStatus == (int)ReservationType.initial && p.BookingStatus == 2))).ToList();
                List<Booked_Numbers> MNPNumbers = bookings.Where(p => p.ReservationStatus == (int)ReservationType.MNPInitial).ToList();
                if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                {
                    if (MaximumCountOfReservedNumbers < countOfCommitedBooking.Count)
                    {
                        countOfCommitedBooking = countOfCommitedBooking.OrderBy(p => p.ID).Take(countOfCommitedBooking.Count - MaximumCountOfReservedNumbers).ToList();

                        foreach (Booked_Numbers number in countOfCommitedBooking)
                        {
                            CancelReserveExtraNumber(number.BookedNumber, user.ID, MNPNumbers);
                        }
                    }
                    if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                    {
                        countOfInitialBooking = countOfInitialBooking.OrderBy(p => p.ID).Take((countOfInitialBooking.Count + countOfCommitedBooking.Count) - MaximumCountOfReservedNumbers).ToList();
                        foreach (Booked_Numbers item in countOfInitialBooking)
                        {
                            CancelReserveExtraNumber(item.BookedNumber, user.ID, MNPNumbers);
                        }
                    }
                }
            }
        }

        private void CancelReserveExtraNumber(string MSISDN, int regId, List<Booked_Numbers> NMPlist)
        {
            using (WSCEntities db = new WSCEntities())
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.MNPInitial || z.ReservationStatus == (int)ReservationType.commit) && z.BookingStatus != 1).ToList();
                int responseCode = -1;
                foreach (var number in bookedNumber)
                {
                    responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                    if (responseCode == 0)
                    {
                        try
                        {
                            number.ReservationStatus = (int)ReservationType.autoCancel;
                            number.CancelReservationTime = DateTime.Now;
                            Booked_Numbers MNP = NMPlist.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                            if (MNP != null)
                            {
                                Booked_Numbers MNPnumber = db.Booked_Numbers.FirstOrDefault(p => p.ID == MNP.ID);
                                MNPnumber.ReservationStatus = (int)ReservationType.autoCancel;
                                MNPnumber.CancelReservationTime = DateTime.Now;
                            }
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                            number.ReservationStatus = (int)ReservationType.initial;
                            db.SaveChanges();
                        }
                    }
                }
            }
        }

        private int ValidationIsSocialLogin(string email, bool isSocial)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumbers = db.Booked_Numbers.FirstOrDefault(x => x.Email == email && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (bookednumbers != null)
                {
                    var registrationloginProvider = db.RegistrationLoginProvider.FirstOrDefault(x => x.RegId == bookednumbers.RegId);

                    if (registrationloginProvider != null && isSocial != true)
                    {
                        switch (registrationloginProvider.ProviderId)
                        {
                            case (int)SocialMediaType.facebook:
                                return 1;
                            case (int)SocialMediaType.google:
                                return 2;
                            case (int)SocialMediaType.Google_Android:
                                return 2;
                            case (int)SocialMediaType.Google_Web:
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

        private LoginStatus SendOTP(string MSISDN)
        {
            string verficationCode = string.Empty;
            WSCEntities db = new WSCEntities();
            VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1);
            if (ExistVerification != null)
            {
                if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                {
                    return LoginStatus.MaxOTPRetryExceeded;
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
                VerificationOTP oldVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);
                if (oldVerification != null)
                {
                    if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                    {
                        return LoginStatus.WrongOTPORExpired;
                    }
                    retryCount = (oldVerification.RetryCount ?? 1) + 1;
                    if (retryCount > RetryRequestOTPCount)
                    {
                        retryCount = 1;
                    }
                }

                verficationCode = CommonUtilites.GeneratePin();
                //ADD RECORD TO VERFICATION TABLE
                VerificationOTP verficationOTPTbl = (new VerificationOTP
                {
                    MSISDN = MSISDN,
                    Code = verficationCode,
                    CodeDateTime = DateTime.Now,
                    ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                    Status = 1,
                    RetryCount = retryCount,
                    LastRetryDatetime = DateTime.Now
                });
                db.VerificationOTP.Add(verficationOTPTbl);
                db.SaveChanges();

            }


            NotificationEngine notification = new NotificationEngine();
            List<EventParam> parameterList = new List<EventParam>();

            parameterList = new List<EventParam>();
            parameterList.Add(new EventParam() { Name = "VerficationCode", Value = verficationCode });
            parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = VerficationCodeExpiryPeriod });
            parameterList.Add(new EventParam() { Name = "Lang", Value = "en" });
            //parameterList.Add(new EventParam() { Name = "MSISDN", Value = MSISDN });

            notification.CallNotification("Complaints/OTP", MSISDN, new PostEventData() { EventParam = parameterList }, "8").GetAwaiter().GetResult();

            return LoginStatus.OTPSentSuccessfully;

        }

        private LoginStatus VerifyOTP(string MSISDN, string OTP)
        {
            int maxRetryCount = Convert.ToInt32(ConfigurationManager.AppSettings["OTP_MaxRetryCount"]);
            int retryBlockMinutes = Convert.ToInt32(ConfigurationManager.AppSettings["OTP_RetryBlockMinutes"]);
            WSCEntities db = new WSCEntities();
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            var now = DateTime.Now;

            VerificationOTP otpRecord = db.VerificationOTP.OrderByDescending(x => x.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);


            if (otpRecord == null)
            {
                //Result.Response = (new ValidationMsg())[ResponseCode.NoOTPrequest].Result;
                return LoginStatus.WrongOTPORExpired;
            }

            if (AllowTestEnviromentRegisterationOTP && OTP == TestEnviromentRegisterationOTP)
            {
                return LoginStatus.Success;
            }
            else
            {
                int retryCount = otpRecord.ValidationRetryCount ?? 0;

                //  If user already reached max attempts
                if (retryCount >= maxRetryCount)
                {
                    if (otpRecord.LastValidationRetryDatetime.HasValue)
                    {
                        var minutesPassed = (now - otpRecord.LastValidationRetryDatetime.Value).TotalMinutes;

                        if (minutesPassed < retryBlockMinutes)
                        {
                            //Result.Response = (new ValidationMsg())[ResponseCode.MaxOTPAttemptsExceeded].Result;
                            return LoginStatus.MaxOTPAttemptsExceeded;
                        }
                        else
                        {
                            // Reset after block window
                            retryCount = 0;
                            otpRecord.ValidationRetryCount = 0;
                        }
                    }
                }

                //  SUCCESS CASE
                if (otpRecord.Code == OTP && otpRecord.ExpiryDate > now)
                {
                    otpRecord.Status = 0;
                    otpRecord.ValidationRetryCount = 0;
                    otpRecord.LastValidationRetryDatetime = null;

                    db.SaveChanges();

                    return LoginStatus.Success;

                }
                else if (otpRecord.Code == OTP && otpRecord.ExpiryDate < now)
                {
                    otpRecord.ValidationRetryCount = retryCount + 1;
                    otpRecord.LastValidationRetryDatetime = now;


                    db.SaveChanges();
                    //Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                    return LoginStatus.WrongOTPORExpired;
                }
                else
                {
                    // FAILED ATTEMPT
                    otpRecord.ValidationRetryCount = retryCount + 1;
                    otpRecord.LastValidationRetryDatetime = now;

                    db.SaveChanges();
                    //Result.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                    return LoginStatus.WrongOTPORExpired;
                }
            }
        }

        private int GetRegId(string email)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.Email == email && (x.AccountStatus != (int)AccountStatus.Terminated && x.IsActive));
                if (userreg != null)
                {
                    return userreg.ID;
                }
                else
                {
                    return 0;
                }
            }
        }

        private int GetRegIdByDeviceId(string deviceId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var userreg = db.Registration.FirstOrDefault(x => x.DeviceId == deviceId && (x.AccountStatus != (int)AccountStatus.Terminated && x.IsActive));
                if (userreg != null)
                {
                    return userreg.ID;
                }
                else
                {
                    return 0;
                }
            }
        }

        private string GetActivatedNumber(Registration user)
        {
            string activatednumber = string.Empty;
            var bookednumber = user.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
            if (bookednumber != null)
            {
                activatednumber = bookednumber.BookedNumber;
            }
            return activatednumber;
        }

        private bool GetNextPlanRenewal(string MSISDN)
        {
            string nextrenewaldatetime = string.Empty;
            Core.POPlanServices.ResultCode resultcode = null;
            bool IsHibernate = false;
            POPlanServices planservice = new POPlanServices();
            try
            {
                Core.POPlanServices.NextRenewalDetails nextRenewalDetails = planservice.GetNextRenewalDetails(MSISDN, 0, out resultcode);
                if (resultcode.ErrorCode == "000")
                {

                    return nextRenewalDetails.CurrentPlansStatus == eSubscriptionStatus.Hibernated ? true : false;
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-GetNextRenewalDate", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                    return IsHibernate;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-GetNextPlanRenewal", " ex: " + ex);
                return IsHibernate;
            }

        }

        public LoginData LoginByDeviceID(string password)
        {
            string SJoiningDate = null;
            string NewSessionId = HttpClientContext.Get("APISessionId").ToString();
            UserProfileData userdata = new UserProfileData();
            LoginData logindata = new LoginData();
            if (string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
            {
                logindata.Response = validationMsg[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return logindata;
            }
            using (WSCEntities db = new WSCEntities())
            {
                ClientContext.APISessionId(NewSessionId);
                if (ClientContext.Instance == null)
                    ClientContext.Instance = new APISession();
                string ChannelID = string.Empty;
                ChannelID = string.IsNullOrEmpty((string)HttpClientContext.Get("ChannelID")) ? "Web" : (string)HttpClientContext.Get("ChannelID");
                string deviceId = string.Empty;
                deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                ClientContext.Instance.Add("DeviceID", (string)HttpClientContext.Get("Virgin-Device-Id"));
                var user = db.Registration.Where(z => z.DeviceId.Equals(deviceId, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true && z.Email.Trim() == "").FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(password))
                {
                    logindata.Response = validationMsg[ResponseCode.WrongUserNameOrPassword].Result;
                    return logindata;
                }
                //---------------Prodact Type ---------------------
                Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                string brand = HttpClientContext.Get("Virgin-Brand");
                string process = "Virgin";
                if (brand != null && brand.ToLower() == "friendi")
                    process = "Friendi";
                else
                {
                    process = "Virgin";
                    dicSelectorConfig["Process"] = ConfigurationManager.AppSettings["productAttribute"];
                }
                POPlanServices client = new POPlanServices();
                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();

                dicSelectorConfig["Brand"] = process;

                var products = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });
                if (user == null)
                {

                    user = new Registration()
                    {
                        Email = string.Empty,
                        AcountStatus = (int)StatusCode.RegisteredInWSC,
                        DateTime = DateTime.Now,
                        IsActive = true,
                        ChannelID = ChannelID,
                        DeviceId = deviceId,
                        ProductCode = products.OrderBy(x => x.ProductId).FirstOrDefault().ProductCode.ToString()
                    };
                    db.Registration.Add(user);
                    db.SaveChanges();
                }
                else
                {
                    //Clear User Falgs 
                    List<CustomerFlowStatusFlags> customerFlowStatusFlags = db.CustomerFlowStatusFlags.Where(x => x.RegId == user.ID).ToList();
                    if (customerFlowStatusFlags.Count > 0)
                    {
                        db.CustomerFlowStatusFlags.RemoveRange(customerFlowStatusFlags);

                    }
                    if (user.ProductCode == null || user.ProductCode == "0")
                        user.ProductCode = products.OrderBy(x => x.ProductId).FirstOrDefault().ProductCode.ToString();

                    if (!products.Any(x => x.ProductCode == Convert.ToInt32(user.ProductCode)))   //get ProductCodes and check if the user ProductCode is friendi and the brand is virgin, update it to be virgin.
                        user.ProductCode = products.OrderBy(x => x.ProductId).FirstOrDefault().ProductCode.ToString();
                    db.SaveChanges();
                }
                ClientContext.Instance.Add("RegId", user.ID.ToString());
                ClientContext.Instance.Add("ChannelID", ChannelID);
                ClientContext.Instance.Add("IsConnected", "True");
                ClientContext.Instance.Add("DeviceID", deviceId);

                if (!string.IsNullOrWhiteSpace((string)HttpClientContext.Get("AppVersion")))
                {
                    ClientContext.Instance.Add("AppVersion", (string)HttpClientContext.Get("AppVersion"));
                }

                if (GetActivationDate)
                {
                    SubscribtionData subscribtionDetails = null;
                    Booked_Numbers NumbersDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    if (NumbersDetails != null)
                    {
                        int result = NobillCustomerDetails.GetSubscribtionData(NumbersDetails.BookedNumber, out subscribtionDetails);

                        if (result == 0)
                        {
                            string accountNumber = subscribtionDetails.account_number;
                            ActivationService.ActivationServiceClient Client = new ActivationService.ActivationServiceClient();
                            try
                            {

                                userdata.JoiningDate = Client.GetActivationDateByAccountNo(accountNumber).ToWSCFormat();
                                if (userdata.JoiningDate == null)
                                {
                                    userdata.JoiningDate = user.DateTime.ToWSCFormat();
                                }
                            }
                            catch
                            {
                                userdata.JoiningDate = user.DateTime.ToWSCFormat();
                            }
                        }
                    }
                    else
                    {
                        userdata.JoiningDate = user.DateTime.ToWSCFormat();
                    }

                }
                else
                {
                    userdata.JoiningDate = user.DateTime.ToWSCFormat();
                }

                userdata.force_3ds = Convert.ToBoolean(Force_3ds);
                userdata.RefererCode = null; //user?.PromoCode?.Code;
                                             //Core.CRMIntegration.ReadCustomerResponse CustomerData;
                userdata.FlowStatus = (int)CommonUtilites.GetFlowStatusLight(user.ID/*, out CustomerData*/);
                userdata.isSocialLogin = false;
                logindata.Profile = userdata;
                if (userdata.FirstName == null && userdata.LastName == null)
                {
                    userdata.FirstName = string.Empty;
                    userdata.LastName = string.Empty;
                }

                logindata.Profile.UID = GetRegIdByDeviceId(deviceId);
                logindata.SessionID = logindata.ValidationResponse.SessionID;
                logindata.SessionID = NewSessionId;
                userdata.Response = validationMsg[ResponseCode.Success].Result;
                //TO:DO Concurrent-Sessions should be 1 and valid for 1 hour
                var ConcurrentSessions = Task.Run(() => CommonSession.CheckConcurrentSessions(ClientContext.Instance["RegId"], ClientContext.Instance["ChannelID"] ?? "Web"));
                //DeviceWithSessionBinding.CheckDeviceWithSessionBinding();
                ClientContext.Instance.Add("IsLogin", "True");
                ClientContext.Instance.Add("IsConnected", "True");
                ClientContext.Instance.Add("IsSocialLogin", "False");
                logindata.Response = validationMsg[ResponseCode.Success].Result;

                NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                Task.Run(() => UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                {
                    Lang = HttpClientContext.Get("Lang"),
                    DeviceId = new List<string>() { HttpClientContext.Get("Virgin-Device-Id") }
                    ,
                    OperationType = "UPDATELANG",
                    WaitResponse = false,

                }
                ));

                //-----------------------Block Push Notification
                string DeviceId = Convert.ToString(HttpClientContext.Get("Virgin-Device-Id"));
                var UserDetails = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceId);
                if (HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User") != null && UserDetails != null && UserDetails.Booked_Numbers.Any(x => x.BookingStatus == 1 && x.ReservationStatus == 3))
                {
                    bool block = false;
                    if (HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User") != null && HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User") != string.Empty)
                        block = Convert.ToBoolean(HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User"));
                    if (block)
                    {
                        Task.Run(() => UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                        {

                            OperationType = "CHANGECHANNELPERMISSIONS",
                            userChannelPermission = new NotificationContract.UserChannelPermission { Informative_PushIsEnable = false, Campaign_PushIsEnable = false },
                            MSISDN = new List<string>() { UserDetails.Booked_Numbers.FirstOrDefault(x => x.BookingStatus == 1 && x.ReservationStatus == 3 && x.IsPrimary == true).BookedNumber },
                            Email = UserDetails.Email,
                            DeviceId = new List<string>() { HttpClientContext.Get("Virgin-Device-Id") },

                        }
                        ));

                    }

                }

                return logindata;
            }
        }

        public GetEmailByTokenResponse GetEmailByToken(string token, SocialMediaType socialMediaType)
        {
            GetEmailByTokenResponse getEmailByTokenResponse = new GetEmailByTokenResponse();
            int providerType = (int)socialMediaType;
            string AppID = string.Empty;
            string SecretID = string.Empty;
            using (var db = new WSCEntities())
            {
                UserSocialProfile SocialLoginResult = new UserSocialProfile();
                switch (socialMediaType)
                {
                    case SocialMediaType.facebook:
                        var provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.facebook);
                        AppID = provider.ApplicationId;
                        SecretID = provider.SecretId;
                        SocialLoginResult = FaceBook.GetFaceBookUserData(token, AppID, SecretID);
                        break;
                    case SocialMediaType.google:
                        var googleProvider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.google);
                        SocialLoginResult = Google.GetGoogleUserInfo(token, googleProvider.ApplicationId);
                        break;
                    case SocialMediaType.Google_Android:
                        var Google_Android_Provider = db.LoginProvider.FirstOrDefault(x => x.Id == (int)SocialMediaType.Google_Android);
                        SocialLoginResult = Google.GetGoogleUserInfo(token, Google_Android_Provider.ApplicationId);
                        break;
                    default:
                        getEmailByTokenResponse.Response = validationMsg[ResponseCode.SocailLoginFailedintegrated].Result;
                        return getEmailByTokenResponse;
                }
                if (SocialLoginResult == null)
                {
                    if (socialMediaType == SocialMediaType.facebook)
                        LP.WSC.Core.Logs.Logs.IntegrationError(socialMediaType.ToString(), "SocialLogin-facebook");
                    else if (socialMediaType == SocialMediaType.google)
                        LP.WSC.Core.Logs.Logs.IntegrationError(socialMediaType.ToString(), "SocialLogin-google");
                    else if (socialMediaType == SocialMediaType.Google_Android)
                        LP.WSC.Core.Logs.Logs.IntegrationError(socialMediaType.ToString(), "SocialLogin-Google_Android");
                    getEmailByTokenResponse.Response = validationMsg[ResponseCode.SocailLoginFailedintegrated].Result;
                }
                else
                {
                    getEmailByTokenResponse.Email = SocialLoginResult.email;
                    getEmailByTokenResponse.Response = validationMsg[ResponseCode.Success].Result;
                }
                return getEmailByTokenResponse;
            }
        }


        public string GetEmailByMSISD(string MSISDN)
        {


            // Convert from Arabic Digit to English 
            MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
            ///////////////////////////////////////////////////////////////////////////////////

            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers msisdn = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.ReservationStatus == (int)ReservationType.commit).FirstOrDefault();
                if (msisdn != null)
                {
                    var email = db.Registration.Where(z => z.ID == msisdn.RegId).FirstOrDefault().Email;
                    return email;
                }

                return null;
            }
        }

        internal LoginData LoginByOTP(string MSISDN, string Email, string OTP, string Lang, bool SkipPassword = false, bool isSocial = false)
        {
            OTP = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(OTP);
            string parentNumber = null;
            UserProfileData userdata = new UserProfileData();
            LoginData logindata = new LoginData();
            RegexUtilities regUtil = new RegexUtilities();
            if (string.IsNullOrWhiteSpace(Email))
            {
                logindata.Response = validationMsg[ResponseCode.PhoneNumberNotFound].Result;
                return logindata;
            }
            if (string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
            {
                logindata.Response = validationMsg[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return logindata;
            }
            if (!regUtil.IsValidEmail(Email))
            {
                userdata.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                logindata.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                return logindata;
            }
            if (!string.IsNullOrEmpty(MSISDN))
            {
                string subscriptionType = string.Empty;
                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);
                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                {
                    //Validate the subscription type before proceed with registrtion
                    if (!_lstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                    {
                        logindata.Response = validationMsg[ResponseCode.SubscriptionTypeIsNotDigital].Result;
                        return logindata;

                    }
                }
            }
            else
            {
                logindata.Response = validationMsg[ResponseCode.PhoneNumberNotFound].Result;
                return logindata;
            }

            logindata.ValidationResponse = CheckUserDataBYOTP(MSISDN, Email, OTP, Lang, out userdata, SkipPassword, isSocial);
            if (string.IsNullOrEmpty(userdata?.EmailAddress))
                userdata = new UserProfileData { EmailAddress = Email, OwnerEmail = Email };
            if (logindata.ValidationResponse.loginStatus == LoginStatus.Faild)
            {
                logindata.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.InValidMSISDN)
            {
                logindata.Response = validationMsg[ResponseCode.InvalidMSISDN].Result;
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.WrongOTPORExpired)
            {
                logindata.Response = validationMsg[ResponseCode.InvalidOTP].Result;
                return logindata;
            }
            userdata.isSocialLogin = false;
            logindata.Profile = userdata;
            logindata.Profile.UID = GetRegId(Email);
            logindata.SessionID = logindata.ValidationResponse.SessionID;
            string channelId = (string)HttpClientContext.Get("ChannelID") ?? "Web";
            logindata.IdNumber = logindata.ValidationResponse.IdNumber;
            if (logindata.ValidationResponse.loginStatus == LoginStatus.EmailAddressNotVerfied)
            {
                var ConcurrentSessions = Task.Run(() => CommonSession.CheckConcurrentSessions(logindata.Profile.UID.ToString(), channelId));
                // DeviceWithSessionBinding.CheckDeviceWithSessionBinding();
                ClientContext.Instance.Add("IsLogin", "True");
                ClientContext.Instance.Add("IsConnected", "True");
                ClientContext.Instance.Add("IsSocialLogin", "False");
                logindata.Response = validationMsg[ResponseCode.EmailNotVerifyed].Result;
                return logindata;
            }

            if (logindata.ValidationResponse.loginStatus == LoginStatus.Loggedin)
            {
                string Language = HttpClientContext.Get("Lang");
                string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id");

                NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                Task.Run(() => UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                {
                    Lang = Language,//HttpClientContext.Get("Lang"),
                    DeviceId = new List<string>() { DeviceId/*(string)HttpClientContext.Get("Virgin-Device-Id")*/ },
                    Email = Email,
                    OperationType = "UPDATELANG",
                    WaitResponse = false


                }
                  ));
                //-------------------------------------------------------------
                // WSCEntities db = new WSCEntities();
                // var UserDetails = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceId);
                if (HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User") != null && MSISDN != null)
                {
                    bool block = Convert.ToBoolean(HttpClientContext.Get("Virgin-Is-Push-Notification-Blocked-By-User"));
                    if (block)
                    {
                        UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
                        {

                            OperationType = "CHANGECHANNELPERMISSIONS",
                            userChannelPermission = new NotificationContract.UserChannelPermission { Informative_PushIsEnable = false, Campaign_PushIsEnable = false },
                            MSISDN = new List<string>() { MSISDN },
                            Email = Email,
                            DeviceId = new List<string>() { DeviceId },

                        }
                        );
                    }

                }
                //---------------------------------------------------------------------------------
                userdata.Response = validationMsg[ResponseCode.Success].Result;
                var ConcurrentSessions = Task.Run(() => CommonSession.CheckConcurrentSessions(logindata.Profile.UID.ToString(), channelId));
                //DeviceWithSessionBinding.CheckDeviceWithSessionBinding();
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
                var ConcurrentSessions = Task.Run(() => CommonSession.CheckConcurrentSessions(logindata.Profile.UID.ToString(), channelId));
                //DeviceWithSessionBinding.CheckDeviceWithSessionBinding();
                ClientContext.Instance.Add("Email", Email);
                ClientContext.Instance.Add("IsSocialLogin", "False");
                userdata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                if (SkipPassword != true && !SkipVerificationEmail)
                    SendVerificationEmailToSetPassword(logindata.Profile.UID, Email);
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.NumberBlockedDueToFailureRetry)
            {
                logindata.Response = validationMsg[ResponseCode.LoginBlocked].Result;
                logindata.Response.ErrorMessage = string.Format(logindata.Response.ErrorMessage, "your account will be released after " + ClientContext.Instance["ReleaseBlockedTime"] + " minutes");
                logindata.ReleaseBlockedTime = ClientContext.Instance["ReleaseBlockedTime"];
                return logindata;
            }
            if (logindata.ValidationResponse.loginStatus == LoginStatus.Terminated)
            {
                logindata.Response = validationMsg[ResponseCode.YourEmailAlreadyTerminated].Result;
                return logindata;
            }
            logindata.Response = validationMsg[ResponseCode.Failure].Result;
            return logindata;
        }


        internal bool RegisterAndLogin(string MSISDN, string Email, string OTP, string lang)
        {
            bool SkipPassword = true;
            bool isSocial = false;
            string parentNumber = null;
            UserProfileData userdata = new UserProfileData();
            bool logindata = false;
            RegexUtilities regUtil = new RegexUtilities();
            using (var db = new WSCEntities())
            {
                var CheckMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit);
                if (CheckMSISDN == null)
                {
                    string ChannelID = "Android";
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ChannelID")))
                    {
                        ChannelID = (string)HttpClientContext.Get("ChannelID").ToString();
                    }
                    string DeviceID = string.Empty;
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Virgin-Device-Id")))
                    {
                        DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id").ToString();
                    }
                    IRestResponse response = null;
                    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseRegisterURL"]);
                    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RegisterByOTPApiURL"], RestSharp.Method.POST);
                    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                    request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    request.AddHeader("Channelid", ChannelID);
                    request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    request.AddHeader("Virgin-Brand", HttpClientContext.Get("Virgin-Brand"));
                    request.AddParameter("MSISDN", MSISDN, ParameterType.QueryString);
                    request.AddParameter("Email", Email, ParameterType.QueryString);
                    request.AddParameter("password", "", ParameterType.QueryString);
                    request.AddParameter("OTP", OTP, ParameterType.QueryString);
                    request.AddParameter("lang", lang, ParameterType.QueryString);

                    response = client.Execute(request);

                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {

                        logindata = true;

                        return logindata;
                    }
                    else
                    {
                        logindata = false;
                        return logindata;
                    }
                }
                else
                {
                    logindata = true;
                    return logindata;
                }
            }
        }


        public string getUserIdNumber(string MSISDN, bool ispostpaid, string lang)
        {
            ActivationService.EngineLanguage language;
            SubscribtionData subscribtionDetails = null;
            int result = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);

            if (result == 0)
            {
                string accountNumber = subscribtionDetails.account_number;
                using (ActivationService.ActivationServiceClient client = new ActivationService.ActivationServiceClient())
                {
                    try
                    {
                        ActivationService.ActivationSubscriptionType _SubscriptionType;

                        if (ispostpaid)
                            _SubscriptionType = ActivationService.ActivationSubscriptionType.Postpaid;
                        else
                            _SubscriptionType = ActivationService.ActivationSubscriptionType.Prepaid;

                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                        client.ClientCredentials.UserName.UserName = _activationUsername;
                        client.ClientCredentials.UserName.Password = _activationPassword;

                        if (lang == "ar") language = ActivationService.EngineLanguage.Foreign;
                        else language = ActivationService.EngineLanguage.Local;
                        var checkEligibilityServiceRequest = new ActivationService.CheckEligibilityServiceByMSISDNRequest
                        {
                            MSISDN = MSISDN,
                            NobillAccountNumber = accountNumber,
                            SubscriptionType = _SubscriptionType,
                            Language = language
                        };
                        ActivationService.CheckEligibilityServiceByMSISDNResponse CheckEligibilityResponse = client.CheckEligibilityServiceByMSISDN(checkEligibilityServiceRequest);

                        if (CheckEligibilityResponse != null && CheckEligibilityResponse.IsEligible)
                            return CheckEligibilityResponse.IDNumber;
                        else
                            return null;

                    }
                    catch (Exception ex)
                    {
                        return null;
                    }


                }

            }
            else
                return null;
        }






        //private static void Register(string LoginId, WSCAPISession WSCAPISession, string Email, string password, string lang, string ChannelID, string DeviceID, bool isSocial)
        //{
        //    IRestResponse response = null;
        //    RestClient client = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseURL"]);
        //    RestRequest request = new RestRequest(ConfigurationManager.AppSettings["RegisterApiURL"], Method.GET);
        //    request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
        //    request.AddParameter("sessionId", WSCAPISession.WSCAPISessionID);
        //    request.AddHeader("SecTokn", ConfigurationManager.AppSettings["SecTokn"]);
        //    request.AddHeader("UserIP", "10.10.10.10");
        //    request.AddHeader("ChannelID", "Web");
        //    request.AddHeader("LoginId", LoginId);
        //    request.AddParameter("Email", Email);
        //    request.AddParameter("Password", password);
        //    request.AddParameter("lang", lang);
        //    request.AddParameter("ChannelID", ChannelID);
        //    request.AddParameter("DeviceID", DeviceID);
        //    request.AddParameter("isSocia", isSocial);
        //    response = client.Execute(request);

        //}
    }
}

