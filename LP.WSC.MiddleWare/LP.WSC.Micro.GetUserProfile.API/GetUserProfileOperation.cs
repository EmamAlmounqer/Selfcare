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
using System.Runtime.Remoting.Messaging;

namespace LP.WSC.Micro.GetUserProfile.API
{
    public class GetUserProfileOperation : OperationBase
    {
        private string Force_3ds = System.Configuration.ConfigurationManager.AppSettings["Force_3ds"];
        private int PromoDiscountID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["PromoDiscountID"]);
        private int MaxNumberOfUses = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaxNumberOfUses"]);
        private int ExpiryDateYear = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpiryDateYear"]);

        private ValidationMsg validationMsg;
        public LoginData GetUserProfile()
        {
            UserProfileData userdata = null;
            int scheduledaction = 0;
            LoginData logindata = new LoginData();
            string msisdn = string.Empty;
            try
            {
                string Email = null;
                int regId = -1;
                if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                {
                    Email = ClientContext.Instance["Email"].Trim();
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
                    var user = db.Registration.Where(z => (z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) || z.ID == regId) && z.IsActive).FirstOrDefault();
                    List<DataAccess.FlowStatusFlags> flowStatusFlags = db.FlowStatusFlags.ToList();
                    if (user != null)
                    {
                        msisdn = GetActivatedNumber(user.ID);
                        Core.CRMIntegration.ReadCustomerResponse customerData;
                        var LoginProvider = user.RegistrationLoginProvider.FirstOrDefault();


                        userdata = new UserProfileData()
                        {
                            EmailAddress = email,
                            IsEmailVerified = user.IsEmailVerified,
                            force_3ds = Convert.ToBoolean(Force_3ds),
                            isSubscribed = user.IsSubscribed.HasValue ? user.IsSubscribed.Value : false,
                            isPasswordSet = !string.IsNullOrEmpty(user.Password) ? true : false,
                            UID = user.ID,
                            JoiningDate = user.DateTime.HasValue ? String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.DateTime.Value.ToUniversalTime().ToString())) : " ",
                            AnyFrozenNumber = IsFrozenNumber(user.Booked_Numbers.Where(p => p.ReservationStatus == 3).ToList()),
                            FlowStatus = (int)CommonUtilites.GetFlowStatus(user.ID, out customerData),
                            // FlowStatusFlages = CommonUtilites.GetFlowStatusFlags(user.ID, out customerData)

                        };
                        if (customerData.StatusCode != Convert.ToInt32(Core.CRMIntegration.CRMEnums.CRM_Response.Success))
                        {
                            logindata.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                            return logindata;
                        }
                        using (PaymentGateWayAPIs payment = new PaymentGateWayAPIs())
                        {
                            UserCreditCard card = db.UserCreditCard.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == user.ID && p.IsActive);
                            if (card != null)
                            {
                                Core.wsPaymentGateWay.CreditCardRegistrationResponse creditcardregistrationresponse = payment.GetCreditCardInfo(card.CreditID);
                                userdata.CardExpiryDate = Convert.ToDateTime(creditcardregistrationresponse.ExpiryDate).ToUniversalTime().ToString("dd-MM-yyyy HH:mm:ss");
                            }
                        }

                        foreach (var item in flowStatusFlags)
                        {
                            if (item.ID < userdata.FlowStatus)
                                userdata.FlowStatusFlages.Add(item.FlagsName, true);
                            else if (item.ID == userdata.FlowStatus)
                                userdata.FlowStatusFlages.Add(item.FlagsName, true);
                            else
                                userdata.FlowStatusFlages.Add(item.FlagsName, false);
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
                                userdata.BirthDate = DateTime.ParseExact(customerData.Data.birthdate, "yyyy-MM-ddTHH:mm:ss", null).ToString("dd-MM-yyyy HH:mm:ss");
                                userdata.SpokenLanguage = customerData.Data.languagepreference;
                                userdata.FirstName = customerData.Data.firstname;
                                userdata.LastName = customerData.Data.lastname;
                                userdata.gender = customerData.Data.gender;
                                if (customerData?.Data?.VATDetails?.TRN != null)
                                {
                                    userdata.VATDetails = new VATDetails { CompanyAddress = customerData?.Data?.VATDetails?.Address1, CompanyName = customerData?.Data?.VATDetails?.CompanyName, TaxRegistrationNumber = customerData?.Data?.VATDetails?.TRN };
                                }
                                userdata.IsUnderRecurringPaymentAge = !string.IsNullOrEmpty(customerData.Data?.birthdate) ? CommonUtilites.CustomerIsUnderage(customerData.Data?.birthdate) : false;
                                if (customerData.Data.idtype != null)
                                    userdata.IDType = customerData.Data.idtype.ToLower() == IdType.Passport.ToString().ToLower() ? (int)IdType.Passport : (int)IdType.EID;
                                if (customerData.Data.nationality != null)
                                    userdata.nationality = customerData.Data.nationality;
                                if (!(user.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation || user.AccountStatus == (int)AccountStatus.AccountRecovery))
                                {
                                    userdata.IDExpiryDate = customerData.Data.expirydate != null ? DateTime.ParseExact(customerData.Data.expirydate, "yyyy-MM-ddTHH:mm:ss", null).ToString("dd-MM-yyyy HH:mm:ss") : null;
                                    if (userdata.IDExpiryDate != null && customerData.Data.verificationdate != null)
                                    {
                                        var checkidstatus = CommonUtilites.CheckIdStatus(msisdn, customerData.Data.verificationdate, customerData.Data.expirydate, userdata.IDType, customerData.Data.contactid);
                                        userdata.IDStatus = checkidstatus.IDStatus;
                                        userdata.IDRenewDate = checkidstatus.IDRenewDate;
                                        userdata.SuspensionDate = checkidstatus.SuspensionDate;
                                        userdata.INTerminationDate = checkidstatus.INTerminationDate;

                                    }
                                }
                                if (user.RefererCode == null && userdata.FlowStatus == (int)FlowStatus.SIMActivated)
                                {
                                    userdata.RefererCode = CommonUtilites.GenerateRefererCodeAndSave((customerData.Data.firstname + customerData.Data.lastname).Replace(" ", ""), user.ID);
                                }
                                else
                                {
                                    userdata.RefererCode = user?.PromoCode?.Code;
                                }
                                if (user.ScheduledActionDate != null)
                                {
                                    if (user.IsTerminationScheduled == true)
                                    {
                                        scheduledaction = (int)eScheduledAction.Termination;
                                        userdata.ScheduledAction = scheduledaction;
                                        userdata.ScheduledActionDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToUniversalTime().ToString()));
                                    }
                                    else if (user.IsPlanPaused == true)
                                    {
                                        string bookednumber = GetActivatedNumber(user.ID);
                                        if (user.ScheduledActionDate > DateTime.Now && GetNextPlanRenewal(bookednumber) == false)
                                        {
                                            scheduledaction = (int)eScheduledAction.Hibernation;
                                            userdata.ScheduledAction = scheduledaction;
                                            userdata.ScheduledActionDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToUniversalTime().ToString()));
                                        }
                                    }
                                }
                            }
                        }
                        if (string.IsNullOrEmpty(user.Password))
                        {
                            validationMsg = new ValidationMsg();
                            logindata.Profile = userdata;
                            logindata.Response = validationMsg[ResponseCode.yourPasswordIsNotSet].Result;
                            return logindata;
                        }
                    }
                }
                logindata.Profile = userdata;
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
                if (customerData.StatusCode != Convert.ToInt32(Core.CRMIntegration.CRMEnums.CRM_Response.Success))
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CRMGeneralError].Result;
                    return Response;
                }
                using (WSCEntities db = new WSCEntities())
                {
                    List<DataAccess.FlowStatusFlags> flowStatusFlags = db.FlowStatusFlags.ToList();
                    Response.force_3ds = Convert.ToBoolean(Force_3ds);
                    foreach (var item in flowStatusFlags)
                    {
                        if (item.ID < Response.Status)
                            Response.FlowStatusFlages.Add(item.FlagsName, true);
                        else if (item.ID == Response.Status)
                            Response.FlowStatusFlages.Add(item.FlagsName, true);
                        else
                            Response.FlowStatusFlages.Add(item.FlagsName, false);
                    }


                    Registration reg = db.Registration.FirstOrDefault(p => p.ID == regid);
                    if (reg != null)
                    {
                        if (!db.UserCreditCard.Any(p => p.RegID == regid && p.IsActive) && reg.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1))
                        {
                            Response.IsCustomerAssisted = true;
                        }
                    }
                }
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            else
            {
                string deviceId = (string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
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

        private string GetActivatedNumber(int regId)
        {
            string activatednumber = string.Empty;
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                if (bookednumber != null)
                {
                    activatednumber = bookednumber.BookedNumber;
                }
            }
            return activatednumber;
        }

        private bool GetNextPlanRenewal(string MSISDN)
        {
            string nextrenewaldatetime = string.Empty;
            Core.PlanServices.ResultCode resultcode = null;
            DateTime NextRenewalDate;
            bool IsLastRenewalFailed;
            bool IsHibernate = false;
            PlanServices planservice = new PlanServices();
            try
            {
                resultcode = planservice.GetNextPlanRenewalV2(MSISDN, out NextRenewalDate, out IsLastRenewalFailed, out IsHibernate);
                if (resultcode.ResultStatus == ResultCodeStatus.Success)
                {
                    return IsHibernate;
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

    }
}