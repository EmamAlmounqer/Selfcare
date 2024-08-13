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
using ResultCode = LP.WSC.Core.POPlanServices.ResultCode;
using LP.WSC.Micro.GetUserProfile.API.V4.PromotionService;
using System.Web.UI.WebControls;

namespace LP.WSC.Micro.GetUserProfile.API.V4

{
    public class GetUserProfileOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string Force_3ds = System.Configuration.ConfigurationManager.AppSettings["Force_3ds"];
        private int PromoDiscountID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromoDiscountID"]);
        private int MaxNumberOfUses = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaxNumberOfUses"]);
        private int ExpiryDateYear = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpiryDateYear"]);

        private string ListOfDigitalPromotionId = System.Configuration.ConfigurationManager.AppSettings["ListOfDigitalPromotionId"];
        private string ListOfDigitalProduct = System.Configuration.ConfigurationManager.AppSettings["ListOfDigitalProduct"];

        private ValidationMsg validationMsg;
        public LoginDatav2 GetUserProfile()
        {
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

                            Acces = db.Access.FirstOrDefault(z =>/* z.RegID == user.ID &&*/ z.BookedNumberID == bookedNumber.ID && z.AccessTypeID == 1);
                            if (Acces == null)
                            {
                                OwnerN = bookedNumber.TagName;
                                OWnerE = user.Email;
                            }
                            else
                            {
                                Registration regidOwner = db.Registration.FirstOrDefault(z => z.ID == Acces.RegID);

                                var OwnerBookedNumber = db.Booked_Numbers.FirstOrDefault(z => z.RegId == Acces.RegID && z.ReservationStatus == 3 && z.BookingStatus == 1 && z.IsPrimary);
                                if (OwnerBookedNumber == null)
                                {
                                    OwnerBookedNumber = db.Booked_Numbers.FirstOrDefault(z => z.RegId == Acces.RegID && z.ReservationStatus == 8 && z.BookingStatus == 1 && z.IsPrimary);

                                }

                                if (OwnerBookedNumber == null)
                                {
                                    OwnerN = bookedNumber.TagName;
                                    OWnerE = user.Email;
                                }
                                else
                                {
                                    OwnerN = OwnerBookedNumber.TagName;
                                    OWnerE = regidOwner.Email;
                                }

                            }
                        }
                        userdata.EmailAddress = email;
                        if (email.StartsWith(COUNTRY_CODE)) userdata.is_email_generated = true;
                        else userdata.is_email_generated = false;
                        userdata.isSubscribed = user.IsSubscribed.HasValue ? user.IsSubscribed.Value : false;
                        userdata.IsEmailVerified = user.IsEmailVerified;
                        userdata.isPasswordSet = isPasswordSet;
                        userdata.UID = user.ID;
                        userdata.JoiningDate = user.DateTime.ToWSCFormat();
                        userdata.AnyFrozenNumber = false;//IsFrozenNumber(user.Booked_Numbers.Where(p => p.ReservationStatus == 3).ToList());
                        userdata.FlowStatus = (int)CommonUtilites.GetFlowStatus(user.ID, out customerData);
                        userdata.FlowStatusFlages = null /*CommonUtilites.GetFlowStatusFlags(user.ID/*, out customerData)*/;

                        userdata.OwnerEmail = OWnerE;
                        userdata.OwnerName = OwnerN;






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
                                userdata.BirthDate = customerData.Data.birthdate != null ? DateTime.ParseExact(customerData.Data.birthdate, new string[] { "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm:ss" }, null, System.Globalization.DateTimeStyles.None).ToString("dd-MM-yyyy HH:mm:ss") : null;//DateTime.ParseExact(customerData.Data.birthdate, "yyyy-MM-ddTHH:mm:ss", null).ToString("dd-MM-yyyy HH:mm:ss");
                                userdata.SpokenLanguage = customerData.Data.languagepreference;
                                userdata.FirstName = customerData.Data.firstname;
                                userdata.LastName = customerData.Data.lastname;
                                userdata.gender = customerData.Data.gender;
                                if (customerData?.Data?.VATDetails?.TRN != null)
                                {
                                    userdata.VATDetails = new DataContract.GetUserProfile.VATDetails { CompanyAddress = customerData?.Data?.VATDetails?.Address1, CompanyName = customerData?.Data?.VATDetails?.CompanyName, TaxRegistrationNumber = customerData?.Data?.VATDetails?.TRN };
                                }
                                userdata.IsUnderRecurringPaymentAge = !string.IsNullOrEmpty(customerData.Data?.birthdate) ? CommonUtilites.CustomerIsUnderage(customerData.Data?.birthdate) : false;
                                if (customerData.Data.idtype != null)
                                    userdata.IDType = customerData.Data.idtype.ToLower() == IdType.Passport.ToString().ToLower() ? (int)IdType.Passport : (int)IdType.EID;
                                if (customerData.Data.nationality != null)
                                    userdata.nationality = customerData.Data.nationality;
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
                                userdata.RefererCode = /*user?.PromoCode?.Code*/null;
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

                            logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                            return logindata;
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

        public GetFlowStatusV4Response GetFlowStatus()
        {
            GetFlowStatusV4Response Response = new GetFlowStatusV4Response();
            // Response.IsCustomerAssisted = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Core.CRMIntegration.ReadCustomerResponse customerData;
                //Response.Status = (int)CommonUtilites.GetFlowStatus(regid, out customerData);
                Response.FlowStatusFlags = CommonUtilites.GetFlowStatusFlagsForV4(regid);
                //Response.force_3ds = Convert.ToBoolean(Force_3ds);
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                if (string.IsNullOrEmpty(deviceId))
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                    //Response.Status = (int)FlowStatus.StatusNotSet;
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
                            //Response.Status = (int)FlowStatus.NoNumberSelected;
                            return Response;
                        }
                        else
                        {
                            if (number == null)
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                //Response.Status = (int)FlowStatus.StatusNotSet;
                                return Response;
                            }
                        }
                    }
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //Response.Status = (int)FlowStatus.StatusNotSet;
                }
                return Response;
            }
        }

        public GetFlowStatusV2Response GetFamilyFlowStatus()
        {
            GetFlowStatusV2Response Response = new GetFlowStatusV2Response();
            Response.IsCustomerAssisted = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Core.CRMIntegration.ReadCustomerResponse customerData;
                Response.Status = (int)CommonUtilites.GetFlowStatus(regid, out customerData);
                Response.FlowStatusFlags = CommonUtilites.GetFamilyFlowStatusFlags(regid/*, out customerData*/);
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

        public IspasswordSetResponse IsPasswordSet()
        {
            IspasswordSetResponse Response = new IspasswordSetResponse();
            using (WSCEntities db = new WSCEntities())
            {
                Registration user;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    user = db.Registration.FirstOrDefault(p => p.ID == regid);
                }
                else
                {
                    string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                    user = db.Registration.FirstOrDefault(p => p.DeviceId == deviceId);
                }
                Response.IsPasswordSet = (user != null && !string.IsNullOrWhiteSpace(user.Password)) ? true : false;
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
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

                        }

                        if (flagCode.ToLower() == "isstorepickup" || flagCode.ToLower() == "isstorepickup_family" || flagCode.ToLower() == "isstorepickup_iot")
                        {
                            Registration user = db.Registration.FirstOrDefault(r => r.ID == regId && r.IsActive);

                            string CRMPickUpAtStore = ConfigurationManager.AppSettings["CRMPickUpAtStore"];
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


        public IsDigitalOfferResponse IsDigitalOffer(string MSISDN)
        {
            List<PromotionIDs> UserSelectedPromo = new List<PromotionIDs>();
            bool isCustomerHasAttribute = false;
            string Attribute = System.Configuration.ConfigurationManager.AppSettings["Attribute"];
            List<int> _listOfDigitalPromotionId = ListOfDigitalPromotionId.ToIntegerList();
            List<string> _listOfDigitalProduct = ListOfDigitalProduct.ToStringList();
            bool _isDigitalPromo = false;
            ResultCode resultCode = new ResultCode();
            CustomerSubscriptionInfo currents = null;
            IsDigitalOfferResponse Response = new IsDigitalOfferResponse();

            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                if (MSISDN != null && !string.IsNullOrEmpty(MSISDN))
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    using (WSCEntities db = new WSCEntities())
                    {

                        Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                        if (NumberDetails != null)
                        {
                            bool IsFmailyNumber = db.Access.Any(x => x.AccessTypeID == 1 && x.RegID == regid && x.BookedNumberID == NumberDetails.ID);
                            if (NumberDetails.RegId == regid || IsFmailyNumber)
                            {
                                if (NumberDetails.BookingStatus == 1)
                                {
                                    using (POPlanServices client = new POPlanServices())
                                    {
                                        isCustomerHasAttribute = client.CustomerHasAttribute(MSISDN, Attribute, out resultCode);

                                        if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() || resultCode.ErrorCode == "000")
                                        {
                                            Response.IsDigitalOffer = isCustomerHasAttribute;
                                            Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            return Response;
                                        }
                                        else
                                        {
                                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                            return Response;
                                        }
                                    }
                                }
                                else
                                {
                                    UserSelectedPlan UserplanDetails = new UserSelectedPlan();
                                    if (IsFmailyNumber)
                                    {
                                        UserplanDetails = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == NumberDetails.ID);
                                    }
                                    else
                                    {
                                        UserplanDetails = db.UserSelectedPlan.FirstOrDefault(x => x.BookedNumberId == NumberDetails.ID && x.RegId == regid);
                                    }

                                    if (UserplanDetails != null && UserplanDetails.PromotionIDs != null)
                                    {
                                        if (!string.IsNullOrWhiteSpace(UserplanDetails.PromotionIDs))
                                        {

                                            UserplanDetails.PromotionIDs.Trim();
                                            List<string> promolist = UserplanDetails.PromotionIDs.ToStringList();
                                            foreach (string promo in promolist)
                                            {
                                                PromotionIDs Promotion = new PromotionIDs();
                                                string[] strList = promo.Split('_');

                                                List<string> PromoDetailsList = new List<string>();
                                                for (int i = 0; i < strList.Length; i++)
                                                {
                                                    PromoDetailsList.Add(strList[i].Trim());
                                                }
                                                PromotionRequest promoRequest = new PromotionRequest();
                                                Promotion.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                                if (PromoDetailsList.Count > 1)
                                                    Promotion.PluginCode = PromoDetailsList[1];

                                                UserSelectedPromo.Add(Promotion);
                                            }
                                        }
                                        if (UserSelectedPromo != null && UserSelectedPromo.Count > 0)
                                        {
                                            int UserProductCode = 0;

                                            if (UserplanDetails.ProductCode != null)
                                            {
                                                UserProductCode = int.Parse(UserplanDetails.ProductCode);
                                            }
                                            else
                                            {
                                                UserProductCode = int.Parse(NumberDetails.ProductCode);
                                            }

                                            foreach (var promo in UserSelectedPromo)
                                            {
                                                if (_listOfDigitalPromotionId.Contains(promo.PromotionId))
                                                {
                                                    using (PromotionServiceClient client = new PromotionServiceClient())
                                                    {

                                                        int[] services = Array.ConvertAll(UserplanDetails.SubscriptionTypeIDs.Split(',').ToArray(), s => int.Parse(s));

                                                        PromotionBenefit promotion = client.EvaluatePromotion(UserProductCode, promo.PromotionId, promo.PluginCode, MSISDN, services, null);

                                                        if (promotion?.PromotionDTO != null)
                                                        {
                                                            _isDigitalPromo = true;
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            _isDigitalPromo = false;
                                                        }

                                                    }
                                                }
                                            }
                                        }
                                    }


                                    if (NumberDetails != null && NumberDetails.ProductCode != null && _listOfDigitalProduct.Contains(NumberDetails.ProductCode))
                                        _isDigitalPromo = true;


                                    Response.IsDigitalOffer = _isDigitalPromo;
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;

                                }
                            }
                            else
                            {
                                Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                return Response;
                            }


                        }
                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Response;
                        }
                    }


                }
                else
                {
                    using (WSCEntities db = new WSCEntities())
                    {

                        Booked_Numbers NumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regid && x.IsPrimary == true && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                        if (NumberDetails != null)
                        {

                            if (NumberDetails.BookingStatus == 1)
                            {
                                using (POPlanServices client = new POPlanServices())
                                {
                                    isCustomerHasAttribute = client.CustomerHasAttribute(NumberDetails.BookedNumber, Attribute, out resultCode);

                                    if (resultCode.MessageDetails == POPlanServicesDataContract.ResultCodeStatus.Success.ToString() || resultCode.ErrorCode == "000")
                                    {
                                        Response.IsDigitalOffer = isCustomerHasAttribute;
                                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        return Response;
                                    }
                                    else
                                    {
                                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                                        return Response;
                                    }
                                }
                            }
                            else
                            {
                                UserSelectedPlan UserplanDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regid && x.BookedNumberId == NumberDetails.ID);
                                if (UserplanDetails != null && UserplanDetails.PromotionIDs != null)
                                {
                                    if (!string.IsNullOrWhiteSpace(UserplanDetails.PromotionIDs))
                                    {

                                        UserplanDetails.PromotionIDs.Trim();
                                        List<string> promolist = UserplanDetails.PromotionIDs.ToStringList();
                                        foreach (string promo in promolist)
                                        {
                                            PromotionIDs Promotion = new PromotionIDs();
                                            string[] strList = promo.Split('_');

                                            List<string> PromoDetailsList = new List<string>();
                                            for (int i = 0; i < strList.Length; i++)
                                            {
                                                PromoDetailsList.Add(strList[i].Trim());
                                            }
                                            PromotionRequest promoRequest = new PromotionRequest();
                                            Promotion.PromotionId = Convert.ToInt16(PromoDetailsList[0]);
                                            if (PromoDetailsList.Count > 1)
                                                Promotion.PluginCode = PromoDetailsList[1];

                                            UserSelectedPromo.Add(Promotion);
                                        }
                                    }
                                    if (UserSelectedPromo != null && UserSelectedPromo.Count > 0)
                                    {
                                        int UserProductCode = 0;

                                        if (UserplanDetails.ProductCode != null)
                                        {
                                            UserProductCode = int.Parse(UserplanDetails.ProductCode);
                                        }
                                        else
                                        {
                                            UserProductCode = int.Parse(NumberDetails.ProductCode);
                                        }
                                        foreach (var promo in UserSelectedPromo)
                                        {
                                            if (_listOfDigitalPromotionId.Contains(promo.PromotionId))
                                            {
                                                using (PromotionServiceClient client = new PromotionServiceClient())
                                                {

                                                    int[] services = Array.ConvertAll(UserplanDetails.SubscriptionTypeIDs.Split(',').ToArray(), s => int.Parse(s));

                                                    PromotionBenefit promotion = client.EvaluatePromotion(UserProductCode, promo.PromotionId, promo.PluginCode, MSISDN, services, null);

                                                    if (promotion?.PromotionDTO != null)
                                                    {
                                                        _isDigitalPromo = true;
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        _isDigitalPromo = false;
                                                    }

                                                }

                                            }

                                        }
                                    }
                                }

                                if (NumberDetails != null && NumberDetails.ProductCode != null && _listOfDigitalProduct.Contains(NumberDetails.ProductCode))
                                    _isDigitalPromo = true;


                                Response.IsDigitalOffer = _isDigitalPromo;
                                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Response;

                            }
                        }

                        else
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                            return Response;
                        }

                    }

                }

            }

            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public booleanResult ModifySubscription(string MSISDN, string PropertyName, string PropertyValue)
        {
            booleanResult Response = new booleanResult();
            try
            {

                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    if (MSISDN != null && !string.IsNullOrEmpty(MSISDN))
                    {
                        if (!MSISDN.StartsWith(COUNTRY_CODE))
                        {
                            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                        }
                        SubscribtionData subscribtionDetails = null;
                        int NobillResult = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                        if (NobillResult == 0)
                        {
                            if (subscribtionDetails.status == NobillCommunicator.VMNobillAPIs.status.activeForzen)
                            {

                                int result = NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.status, SubscibtionPropertyValue.Cooling);
                                if (result == 0)
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Response;
                                }
                                else
                                {
                                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                                    return Response;
                                }
                            }
                        }
                        Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Response;
                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                        return Response;
                    }
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Response;
                }
            }
            catch (Exception ex)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NobillReturnedErrCode].Result;
                return Response;
            }
        }

    }
}