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

namespace LP.WSC.Micro.GetUserProfile.API.V4

{
    public class GetUserProfileOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string Force_3ds = System.Configuration.ConfigurationManager.AppSettings["Force_3ds"];
        private int PromoDiscountID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromoDiscountID"]);
        private int MaxNumberOfUses = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaxNumberOfUses"]);
        private int ExpiryDateYear = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpiryDateYear"]);
        private bool GetActivationDate = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["GetActivationDate"]);
        private static string _customerTagName = ConfigurationManager.AppSettings["CustomerTagName"];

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
                            NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails;
                            int customerDetails = NobillCustomerDetails.GetCustomerData(bookedNumber.BookedNumber, out customerDataDetails);
                            if (customerDetails != 0)
                            {
                                logindata.Response = (new ValidationMsg())[ResponseCode.TheNumberBlocekdInNobile].Result;
                                return logindata;
                            }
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
                       // userdata.TypeId = user?.CustomerEligibililty?.IDType;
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
                                userdata.BirthDate = DateTime.ParseExact(customerData.Data.birthdate, new string[] { "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm:ss" }, null, System.Globalization.DateTimeStyles.None).ToString("dd-MM-yyyy HH:mm:ss");
                                userdata.SpokenLanguage = customerData.Data.languagepreference;
                                userdata.FirstName = customerData.Data.firstname;
                                userdata.LastName = customerData.Data.lastname;
                                userdata.gender = customerData.Data.gender;
                                if (customerData?.Data?.VATDetails?.TRN != null)
                                {
                                    userdata.VATDetails = new DataContract.GetUserProfile.VATDetails { CompanyAddress = customerData?.Data?.VATDetails?.Address1, CompanyName = customerData?.Data?.VATDetails?.CompanyName, TaxRegistrationNumber = customerData?.Data?.VATDetails?.TRN };
                                }
                                userdata.IsUnderRecurringPaymentAge = false;//!string.IsNullOrEmpty(customerData.Data?.birthdate) ? CommonUtilites.CustomerIsUnderage(customerData.Data?.birthdate) : false;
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

                            //logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                            //return logindata;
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

        public GetFlowStatusV2Response GetFlowStatus()
        {
            GetFlowStatusV2Response Response = new GetFlowStatusV2Response();
            Response.IsCustomerAssisted = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Core.CRMIntegration.ReadCustomerResponse customerData;
                Response.Status = (int)CommonUtilites.GetFlowStatus(regid, out customerData);
                Response.FlowStatusFlags = CommonUtilites.GetFlowStatusFlagsForV3(regid/*, out customerData*/);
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


                //Get the Pending Acoount Details from the data base 

                using (WSCEntities db = new WSCEntities())
                {
                    CustomerAgeRange customerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == regid);
                    if (customerAgeRange == null || customerAgeRange.TagName == _customerTagName || (customerAgeRange.BookedNumberId != null && customerAgeRange.Booked_Numbers.BookingStatus == 1))
                    {
                        Response.ProdactCode = null;
                        Response.PendingEmail = null;
                        Response.TagName = null;
                    }
                    else
                    {
                        if (customerAgeRange.MainRegId == customerAgeRange.SubRegId)
                        {
                            //Registration MainRegistrationDetails = db.Registration.FirstOrDefault(x => x.ID == customerAgeRange.MainRegId);
                            //var numberdetails = MainRegistrationDetails.Booked_Numbers.OrderByDescending(x=>x.ReservationTime).FirstOrDefault(x => x.BookingStatus == 0);
                            if (customerAgeRange != null && customerAgeRange.BookedNumberId != null)
                            {
                                Response.ProdactCode = customerAgeRange.Booked_Numbers.ProductCode;
                            }
                            else
                            {
                                Response.ProdactCode = customerAgeRange.Registration.ProductCode;
                            }

                            Response.PendingEmail = customerAgeRange.Registration.Email;
                        }
                        else
                        {
                            Registration SubRegistrationDetails = db.Registration.FirstOrDefault(x => x.ID == customerAgeRange.SubRegId);
                            Response.ProdactCode = customerAgeRange.Registration.ProductCode;
                            Response.PendingEmail = customerAgeRange.Registration.Email;
                        }

                        Response.TagName = customerAgeRange.TagName;
                    }
                }

                //------------------------------------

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
    }
}