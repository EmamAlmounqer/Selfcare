using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.GetUserProfile;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.PlanServices;
using LP.WSC.Core.POPlanServices;
using System.Collections.ObjectModel;
using System.Configuration;
using LP.WSC.Core.CRMIntegration;
using System.Diagnostics;

namespace LP.WSC.Micro.GetUserProfile.API.V2
{
    public class GetUserProfileOperation : OperationBase
    {
        private string Force_3ds = System.Configuration.ConfigurationManager.AppSettings["Force_3ds"];
        private int PromoDiscountID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromoDiscountID"]);
        private int MaxNumberOfUses = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaxNumberOfUses"]);
        private int ExpiryDateYear = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpiryDateYear"]);
        private List<string> postpaidproducts = System.Configuration.ConfigurationManager.AppSettings["postpaidproducts"].ToStringList();
        private bool CheckCRM = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["CheckCRM"] ?? "false");

        private ValidationMsg validationMsg;
        public LoginDatav2 GetUserProfile()
        {
            Stopwatch processStopwatch = null;
            Access Acces = null;
            UserProfileDataV2 userdata = null;
            int scheduledaction = 0;
            LoginDatav2 logindata = new LoginDatav2();
            string msisdn = string.Empty;
            string OwnerN = null;
            string OWnerE = null;
            int regId = -1;
            try
            {
                string Email = null;
                if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                {
                    Email = ClientContext.Instance["Email"];
                }
                else if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                else
                {
                    logindata.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return logindata;
                }

                string email = Email;
                using (WSCEntities db = new WSCEntities())
                {
                    var user = db.Registration.Where(z => (z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) || z.ID == regId) && z.IsActive == true).FirstOrDefault();


                    List<DataAccess.FlowStatusFlags> flowStatusFlags = db.FlowStatusFlags.ToList();
                    if (user != null)
                    {

                        msisdn = GetActivatedNumber(user);
                        Core.CRMIntegration.ReadCustomerResponse customerData;
                        var LoginProvider = user.RegistrationLoginProvider.FirstOrDefault();
                        bool isPasswordSet = true;
                        userdata = new UserProfileDataV2();
                        var bookedNumber = db.Booked_Numbers.FirstOrDefault(z => z.RegId == user.ID && z.ReservationStatus == 3 && z.BookingStatus == 1);
                        if (bookedNumber != null)
                        {

                            Acces = db.Access.FirstOrDefault(z => /*z.RegID == user.ID && */z.BookedNumberID == bookedNumber.ID && z.AccessTypeID == 1);
                            if (Acces == null)
                            {
                                OwnerN = bookedNumber.TagName;
                                OWnerE = user.Email;
                            }
                            else
                            {
                                Registration regidOwner = db.Registration.FirstOrDefault(z => z.ID == Acces.RegID);
                                var OwnerBookedNumber = db.Booked_Numbers.FirstOrDefault(z => z.RegId == Acces.RegID && z.ReservationStatus == 3 && z.BookingStatus == 1 && z.IsPrimary);
                                OwnerN = OwnerBookedNumber.TagName;
                                OWnerE = regidOwner.Email;

                            }
                        }
                        userdata.EmailAddress = email;
                        userdata.isSubscribed = user.IsSubscribed.HasValue ? user.IsSubscribed.Value : false;
                        userdata.IsEmailVerified = user.IsEmailVerified;
                        userdata.isPasswordSet = isPasswordSet;
                        userdata.UID = user.ID;
                        userdata.JoiningDate = user.DateTime.ToWSCFormat();
                        userdata.AnyFrozenNumber = false;//IsFrozenNumber(user.Booked_Numbers.Where(p => p.ReservationStatus == 3).ToList());
                        userdata.FlowStatus = (int)CommonUtilites.GetFlowStatus(user.ID, out customerData);
                        userdata.FlowStatusFlages = CommonUtilites.GetFlowStatusFlags(user.ID/*, out customerData*/);

                        userdata.OwnerEmail = OWnerE;
                        userdata.OwnerName = OwnerN;

                        userdata.TypeId = user?.CustomerEligibililty?.IDType;




                        using (PaymentGateWayAPIs payment = new PaymentGateWayAPIs())
                        {
                            UserCreditCard card = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == user.ID && p.IsActive);
                            if (card != null)
                            {
                                Core.wsPaymentGateWay.CreditCardRegistrationResponse creditcardregistrationresponse = payment.GetCreditCardInfo(card.CreditID);
                                userdata.CardExpiryDate = Convert.ToDateTime(creditcardregistrationresponse.ExpiryDate).ToUniversalTime().ToString("dd-MM-yyyy HH:mm:ss");
                                using (POPlanServices POPlanServices = new POPlanServices())
                                {
                                    userdata.force_3ds = bool.Parse(Force_3ds);//POPlanServices.IsCardPriority(POPlanServices.GetProductCode(regId)) ? creditcardregistrationresponse.CreditCardBlockedMethodID != 0 ? true : false : false;
                                }
                            }
                        }
                        if (LoginProvider != null)
                        {

                            var LoginProviderDetails = LoginProvider.RegistrationLoginProviderDetails.LastOrDefault();
                            if (LoginProviderDetails != null)
                            {
                                userdata.FirstName = LoginProviderDetails.FirstName;
                                userdata.LastName = LoginProviderDetails.LastName;
                                userdata.PhotoURL = LoginProviderDetails.AvatarURL;
                                userdata.isSocialLogin = (ClientContext.Instance != null && ClientContext.Instance["IsSocialLogin"] != null) && ClientContext.Instance["IsSocialLogin"] == "True" ? true : false;
                            }
                        }
                        if (!string.IsNullOrWhiteSpace(user.CustomerID))
                        {
                            if (customerData.StatusCode == (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success)
                            {
                                bool IsCRM_Name = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsCRMname"] ?? "false");
                                userdata.BirthDate = customerData.Data.expirydate != null ? DateTime.ParseExact(customerData.Data.birthdate, new string[] { "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm:ss" }, null, System.Globalization.DateTimeStyles.None).ToString("dd-MM-yyyy HH:mm:ss") : null;
                                userdata.SpokenLanguage = customerData.Data.languagepreference;
                                userdata.FirstName = customerData.Data.firstname;
                                userdata.LastName = IsCRM_Name ? "" : customerData.Data.lastname;
                                userdata.gender = customerData.Data.gender;

                                var theNumber = user != null ? db.Booked_Numbers.FirstOrDefault(z => z.RegId == user.ID && z.IsPrimary == true && z.BookingStatus == 0) : null;
                                userdata.PassportID = theNumber != null ? user?.CustomerEligibililty.PassportID : null;
                                userdata.isoCode = theNumber != null ? user?.CustomerEligibililty.isoCode3 : null;
                                if (customerData?.Data?.VATDetails?.TRN != null)
                                {
                                    userdata.VATDetails = new DataContract.GetUserProfile.VATDetails { CompanyAddress = customerData?.Data?.VATDetails?.Address1, CompanyName = customerData?.Data?.VATDetails?.CompanyName, TaxRegistrationNumber = customerData?.Data?.VATDetails?.TRN };
                                }
                                userdata.IsUnderRecurringPaymentAge = false;//!string.IsNullOrEmpty(customerData.Data?.birthdate) ? CommonUtilites.CustomerIsUnderage(customerData.Data?.birthdate) : false;
                                if (customerData.Data.idtype != null)
                                    userdata.IDType = customerData.Data.idtype.ToLower() == IdType.Passport.ToString().ToLower() ? (int)IdType.Passport : (int)IdType.EID;
                                if (customerData.Data.nationality != null)
                                    userdata.nationality = customerData.Data.nationality;

                                if (!string.IsNullOrEmpty(msisdn))
                                {
                                    SubscribtionData subscribtionDetails = null;
                                    NobillCustomerDetails.GetSubscribtionData(msisdn, out subscribtionDetails);
                                    userdata.ExpiryDate = subscribtionDetails.expiry_date.ToWSCFormat();
                                    userdata.Status = subscribtionDetails.status.ToString();
                                }
                                //Commented out by adham since there is no logic for Suspension or termintaion on ID expiry 
                                //if (!(user.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation || user.AccountStatus == (int)AccountStatus.AccountRecovery))
                                //{
                                //    userdata.IDExpiryDate = customerData.Data.expirydate != null ? DateTime.ParseExact(customerData.Data.expirydate, "yyyy-MM-ddTHH:mm:ss", null).ToString("dd-MM-yyyy HH:mm:ss") : null;
                                //    if (userdata.IDExpiryDate != null && customerData.Data.verificationdate != null)
                                //    {
                                //        var checkidstatus = CommonUtilites.CheckIdStatus(msisdn, customerData.Data.verificationdate, customerData.Data.expirydate, userdata.IDType, customerData.Data.contactid);
                                //        userdata.IDStatus = checkidstatus.IDStatus;
                                //        userdata.IDRenewDate = checkidstatus.IDRenewDate;
                                //        userdata.SuspensionDate = checkidstatus.SuspensionDate;
                                //        userdata.INTerminationDate = checkidstatus.INTerminationDate;
                                //    }
                                //}
                                //End of Commented out by adham since there is no logic for Suspension or termintaion on ID expiry
                                //if (user.RefererCode == null && userdata.FlowStatus == (int)FlowStatus.SIMActivated)
                                //{
                                //    userdata.RefererCode = CommonUtilites.GenerateRefererCodeAndSave((customerData.Data.firstname + customerData.Data.lastname).Replace(" ", ""), user.ID);
                                //}
                                //else
                                //{
                                userdata.RefererCode = null;//user?.PromoCode?.Code;
                                //}
                                if (user.ScheduledActionDate != null)
                                {
                                    if (user.IsTerminationScheduled == true)
                                    {
                                        scheduledaction = (int)eScheduledAction.Termination;
                                        userdata.ScheduledAction = scheduledaction;
                                        userdata.ScheduledActionDate = user.ScheduledActionDate.ToWSCFormat();
                                    }
                                    else if (user.IsPlanPaused == true)
                                    {
                                        string bookednumber = GetActivatedNumber(user);
                                        if (user.ScheduledActionDate > DateTime.Now && GetNextPlanRenewal(bookednumber) == false)
                                        {
                                            scheduledaction = (int)eScheduledAction.Hibernation;
                                            userdata.ScheduledAction = scheduledaction;
                                            userdata.ScheduledActionDate = user.ScheduledActionDate.ToWSCFormat();
                                        }
                                    }
                                }
                            }
                        }
                        if (string.IsNullOrEmpty(user.Password))
                        {
                            isPasswordSet = false;

                            userdata.isPasswordSet = isPasswordSet;
                            validationMsg = new ValidationMsg();
                            logindata.Profile = userdata;

                            //logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                            //return logindata;
                        }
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


                         //   logindata.IdNumber = getUserIdNumber(Activaebookednumber, ispostpaid, HttpClientContext.Get("Lang").ToLower());
                        }
                        else
                        {
                            //if (user.CustomerEligibililtyID != null && user.CustomerEligibililtyID != 0 && user.CustomerEligibililty != null)
                            //    logindata.IdNumber = user.CustomerEligibililty.IDNumber;
                            //else
                            //    logindata.IdNumber = null;
                        }
                    }
                }
                logindata.Profile = userdata;

                logindata.SessionID = HttpClientContext.Get("APISessionId");
                validationMsg = new ValidationMsg();
                logindata.Response = validationMsg[ResponseCode.Success].Result;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, null);
                logindata.Profile = userdata;
                logindata.Response = validationMsg[ResponseCode.FAILED].Result;
            }
            return logindata;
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

        public GetFlowStatusResponse GetFlowStatus()
        {
            GetFlowStatusResponse Response = new GetFlowStatusResponse();
            Response.IsCustomerAssisted = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Core.CRMIntegration.ReadCustomerResponse customerData;
                Response.Status = (int)CommonUtilites.GetFlowStatus(regid, out customerData);
                Response.FlowStatusFlages = CommonUtilites.GetFlowStatusFlags(regid/*, out customerData*/);
                //using (WSCEntities db = new WSCEntities())
                //{

                //    Registration reg = db.Registration.FirstOrDefault(p => p.ID == regid);
                //    if (reg != null)
                //    {
                //        if (reg?.ChannelID == "DST" || (!db.UserCreditCard.Any(p => p.RegID == regid && p.IsActive) && reg.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1)))
                //        {
                //            Response.IsCustomerAssisted = true;
                //        }
                //    }
                //}
                Response.force_3ds = Convert.ToBoolean(Force_3ds);
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                if (string.IsNullOrEmpty(deviceId))
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                    Response.Status = (int)FlowStatus.StatusNotSet;
                    return Response;
                }
                using (WSCEntities db = new WSCEntities())
                {
                    Registration user = db.Registration.FirstOrDefault(p => p.DeviceId == deviceId);
                    if (user != null)
                    {
                        Booked_Numbers number = db.Booked_Numbers.OrderByDescending(p => p.ReservationTime).FirstOrDefault(p => p.RegId == user.ID && (p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.initial));
                        if (number == null)
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            Response.Status = (int)FlowStatus.NoNumberSelected;
                            return Response;
                        }
                        else
                        {
                            if (number == null)
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                Response.Status = (int)FlowStatus.StatusNotSet;
                                return Response;
                            }
                        }
                    }
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    Response.Status = (int)FlowStatus.StatusNotSet;
                }
                return Response;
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


        public booleanResult SetFlowStatusFlag(string flagCode, bool value)
        {
            string ChannelID = (string)HttpClientContext.Get("ChannelID");
            using (WSCEntities db = new WSCEntities())
            {
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    flagCode = flagCode?.ToLower();
                    var FlowStatusFlagsList = db.FlowStatusFlags.Where(x => x.IsAllowedToChange == true).ToList();
                    var match = FlowStatusFlagsList.FirstOrDefault(stringToCheck => stringToCheck.FlagsName.ToLower().Equals(flagCode));
                    if (match != null)
                    {
                        CustomerFlowStatusFlags customerFlowStatusFlags = db.CustomerFlowStatusFlags.FirstOrDefault(x => x.FlagCode.ToLower() == flagCode && x.RegId == regId);
                        if (customerFlowStatusFlags != null)
                        {
                            customerFlowStatusFlags.Value = value;
                        }
                        else
                        {
                            customerFlowStatusFlags = new CustomerFlowStatusFlags
                            {
                                Value = value,
                                DateTime = DateTime.Now,
                                FlagCode = flagCode,
                                RegId = regId,
                            };
                            db.CustomerFlowStatusFlags.Add(customerFlowStatusFlags);
                        }
                        db.SaveChanges();

                        if (flagCode.ToLower() == "iscreditcardskipped")
                        {
                            HttpClientContext.Add("iscreditcardskipped", value);
                            HttpClientContext.Add("ResponseCode", "CreditCardSkipped_" + (value == true ? "Set" : "UnSet"));
                        }

                        if (flagCode.ToLower() == "chose_delivery_option" && value == true)
                        {
                            ServicePayment payemnt = db.ServicePayment.FirstOrDefault(p => p.RegId == regId && p.PaymentStatus == (int)Core.Utilites.PaymentStatus.PaymentConfirmed);
                            UserCreditCard card = db.UserCreditCard.FirstOrDefault(c => c.RegID == regId && c.IsActive);
                            Registration user = db.Registration.FirstOrDefault(r => r.ID == regId && r.IsActive);
                            string CRMCreditCardRegistration = ConfigurationManager.AppSettings["CRMCreditCardRegistration"];
                            string CRMPaymentMethod = ConfigurationManager.AppSettings["CRMPaymentMethod"];
                            if (card != null)
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMCreditCardRegistration, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "Yes" });
                            else
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMCreditCardRegistration, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "No" });
                            if (payemnt != null)
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMPaymentMethod, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "Credit Card" });
                            else
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMPaymentMethod, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "Pay At Store" });

                            string Web_QR_Email = CommonUtilites.GenerateQRCode(user.Email);

                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChannelID", Value = ChannelID });
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Web_QR_Email", Value = Web_QR_Email });
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "QR_String", Value = user.Email });

                            HttpClientContext.Add("WebQREmail", param);

                            HttpClientContext.Add("ResponseCode", "Web_QR_Email");
                            HttpClientContext.Add("uniqueDeviceId", user.Email);
                        }

                        if (flagCode.ToLower() == "PayInStore" && value)
                        {
                            Registration user = db.Registration.Include("Booked_Numbers").FirstOrDefault(r => r.ID == regId && r.IsActive);
                            Booked_Numbers UserBookedNumber = user.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.ReservationStatus == 1);
                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = user.Email });
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = UserBookedNumber.BookedNumber });

                            HttpClientContext.Add("PayInStore", param);

                            HttpClientContext.Add("ResponseCode", "PayInStore");
                            HttpClientContext.Add("uniqueDeviceId", user.Email);
                        }

                        if (flagCode.ToLower() == "isstorepickup" || flagCode.ToLower() == "isstorepickup_family" || flagCode.ToLower() == "isstorepickup_iot" || flagCode.ToLower() == "pick_up_in_store")
                        {
                            Registration user = db.Registration.Include("Booked_Numbers").FirstOrDefault(r => r.ID == regId && r.IsActive);
                            // Booked_Numbers UserBookedNumber = user.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.ReservationStatus == 1);
                            string CRMPickUpAtStore = ConfigurationManager.AppSettings["CRMPickUpAtStore"];
                            if (user.CustomerID != null)
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = user.CustomerID.ToString(), customerjourneystatus = CRMPickUpAtStore, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = value.ToString() });


                        }



                        return new booleanResult { Response = (new ValidationMsg())[ResponseCode.Success].Result };
                    }
                    else
                    {
                        return new booleanResult { Response = (new ValidationMsg())[ResponseCode.PleaseEnterValidFlagCode].Result };
                    }
                }
                else
                {
                    return new booleanResult { Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result };
                }
            }
        }

        public LineValidityStatusResponse GetLineValidityStatus(string Msisdn)
        {
            LineValidityStatusResponse oResponse = new LineValidityStatusResponse();
            oResponse.Response = new ResponseResult();
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                oResponse.Response = validationMsg[ResponseCode.CallloginFirst].Result;
                return oResponse;
            }
            if (!string.IsNullOrEmpty(Msisdn))
            {
                using (WSCEntities db = new WSCEntities())
                {
                    string value;
                    bool CallNobill = false;
                    Msisdn = CommonUtilites.AddCountryCodeToMSISDN(Msisdn);
                    var bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == Msisdn && p.RegId == regId && p.ReservationStatus == 3 && p.BookingStatus == 1);
                    if (bookedNumber != null)
                    {
                        if (CheckCRM)
                        {
                            int PropertyValue = NobillCustomerDetails.GetPropertyValue(Msisdn, "ProductCode", out value);
                            if (value != null)
                                if (postpaidproducts.Contains(value))
                                {
                                    var PostPaidCurrent = CRMWrapper.GetSubscriptionDataByMSISDN(new GetSubscriptionDataRequest() { MSISDN = Msisdn });
                                    if (PostPaidCurrent != null)
                                    {
                                        oResponse.Status = PostPaidCurrent.SubscriptionStatus;
                                        if (oResponse.Status == "SD")
                                            oResponse.ExpiryDate = Convert.ToDateTime(PostPaidCurrent.BillDueDate).AddDays(1).ToString();
                                        else
                                        {
                                            DateTime BillDueDate = Convert.ToDateTime(PostPaidCurrent.BillDueDate);
                                            DateTime nextMonth = new DateTime(BillDueDate.Year, BillDueDate.Month, 1).AddMonths(2);
                                            DateTime endOfNextMonth = nextMonth.AddDays(-1);
                                            oResponse.ExpiryDate = endOfNextMonth.ToString();
                                        }
                                    }
                                }
                                else
                                    CallNobill = true;
                        }
                        else if (!CheckCRM || CallNobill)
                        {
                            SubscribtionData subscribtionDetails = null;
                            NobillCustomerDetails.GetSubscribtionData(Msisdn, out subscribtionDetails);
                            oResponse.ExpiryDate = subscribtionDetails.expiry_date.ToWSCFormat();
                            oResponse.Status = subscribtionDetails.status.ToString();
                            oResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        }
                    }
                    else
                        oResponse.Response = validationMsg[ResponseCode.InvalidMSISDN].Result;

                    return oResponse;
                }
            }
            else
            {
                oResponse.Response = validationMsg[ResponseCode.ValidateMSISDNFirst].Result;
                return oResponse;
            }

        }

        public string getUserIdNumber(string MSISDN, bool ispostpaid, string lang)
        {
            LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.EngineLanguage language;
            SubscribtionData subscribtionDetails = null;
            int result = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);

            if (result == 0)
            {
                using (LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.ActivationServiceClient client = new LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.ActivationServiceClient())
                {
                    try
                    {
                        LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.ActivationSubscriptionType _SubscriptionType;

                        if (ispostpaid)
                            _SubscriptionType = LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.ActivationSubscriptionType.Postpaid;
                        else
                            _SubscriptionType = LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.ActivationSubscriptionType.Prepaid;

                        string _activationUsername = ConfigurationManager.AppSettings.Get("ActivationUsername");
                        string _activationPassword = ConfigurationManager.AppSettings.Get("ActivationPassword");
                        client.ClientCredentials.UserName.UserName = _activationUsername;
                        client.ClientCredentials.UserName.Password = _activationPassword;

                        if (lang == "ar") language = LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.EngineLanguage.Foreign;
                        else language = LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.EngineLanguage.Local;
                        var checkEligibilityServiceRequest = new LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.CheckEligibilityServiceByMSISDNRequest
                        {
                            MSISDN = MSISDN,
                            NobillAccountNumber = subscribtionDetails.account_number,
                            SubscriptionType = _SubscriptionType,
                            Language = language
                        };
                       
                        LP.WSC.Micro.GetUserProfile.API.V3.ActivationService.CheckEligibilityServiceByMSISDNResponse CheckEligibilityResponse = client.CheckEligibilityServiceByMSISDN(checkEligibilityServiceRequest);
                       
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

    }
}