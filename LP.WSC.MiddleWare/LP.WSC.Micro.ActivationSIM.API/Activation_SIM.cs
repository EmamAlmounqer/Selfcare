using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.ActivationSIM;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using System.Configuration;
using LP.WSC.Core.Integration;
using LP.WSC.Core.CASService;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Micro.NBO.ReserveNumbers;
using System.ServiceModel;
using System.ServiceModel.Web;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.ActivationSIM.API
{
    public class Activation_SIM
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"] ?? "ok";
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string InitialReserveForOwnedNumberPeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReserveForOwnedNumberPeriod"];
        private string CRMBlockedReason = System.Configuration.ConfigurationManager.AppSettings["CRMBlockedReason"];
        private bool _SREWrapperFlag = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SREWrapperFlag"] ?? "false");


        /// <summary>
        /// Activation SIM 
        /// </summary>
        /// <param name="bookingcode"> booking number</param>
        /// <param name="simNumber"> kit number</param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public ActivationResult ActivationSIM(string bookingcode, string simNumber, out ResponseCode responseCode)
        {
            responseCode = 0;
            ActivationResult activationResult = new ActivationResult();
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.NumberBookingCode == bookingcode && p.BookingExpiryDate > DateTime.Now);
                if (number != null)
                {
                    CAS_ServicesIntegration CASService = new CAS_ServicesIntegration();
                    var ReadCustomer = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = number.Registration.CustomerID });
                    if (!string.IsNullOrEmpty(ReadCustomer?.Data.gender))
                    {
                        var gender = ReadCustomer.Data.gender == CRMEnums.Gender.Male.ToString() ? CASEnumsGender.Male : CASEnumsGender.Female;
                        var idType = ReadCustomer.Data.idtype == DataContract.ActivationSIM.IDType.emiratesid.ToString() ? CASEnumsIDType.I : CASEnumsIDType.P;
                        var result = CASService.ActivateSIM(new Core.CASService.ActivationSIMRequest()
                        {

                            MSISDN = number.BookedNumber,
                            Source = LP.WSC.Core.CASService.CASEnumsSource.SelfCareApp,
                            KitID = simNumber,
                            RequestAppHost = HttpContext.Current.Items["UserIP"].ToString(),
                            RequestAppName = "SC",
                            IsNewCustomer = true,
                            Latitude = string.Empty,
                            Longitude = string.Empty,
                            AddToExistingAccount = false,
                            ExistingAccountNumber = string.Empty,
                            Process = CASEnumsProcess.SelfNewSIMActivation,
                            Customer = new Core.CASService.CustomerInfo()
                            {
                                Email = number.Email,
                                AccountNo = number.Registration.AccountNumber,
                                CustomerID = number.Registration.CustomerID,
                                Gender = gender,
                                IDType = idType,
                            }
                        });
                        if (result.Code == "0")
                        {
                            responseCode = ResponseCode.Success;
                        }
                        else
                        {
                            responseCode = ResponseCode.FailedtoaddaccountCASservice;
                            return new ActivationResult();

                        }
                    }
                    else
                    {
                        responseCode = ResponseCode.CRMGeneralError;
                        return new ActivationResult();
                    }
                }
                else
                {
                    responseCode = ResponseCode.Nobookingreservationfound;
                    return new ActivationResult();
                }
                activationResult.Response.IsSuccess = true;
                activationResult.MSISDN = number.BookedNumber;
                return activationResult;
            }
        }
        /// <summary>
        /// lost SIM
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="reason"></param>
        /// <param name="email"></param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public bool DeActivate(string MSISDN, string reason, string email, int regId, out int code)
        {

            using (WSCEntities db = new WSCEntities())
            {

                ResultCode resultCode;
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = COUNTRY_CODE + MSISDN;
                Booked_Numbers booked_numbers = new Booked_Numbers();
                var registration = db.Registration.FirstOrDefault(x => x.ID == regId);
                booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                if (booked_numbers == null)
                {
                    var bookedChildNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3 && x.BookingStatus == 1);
                    var accessFather = db.Access.FirstOrDefault(x => x.BookedNumberID == bookedChildNumber.ID && x.RegID == regId);

                    if (accessFather != null)
                    {
                        int result = NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                        if (result == 0)
                        {
                            Core.CRMIntegration.CRMWrapper.UpdateSubscription(new Core.CRMIntegration.UpdateSubscriptionRequest() { msisdn = MSISDN, Blockedreason = CRMBlockedReason });
                            LostSIMsLogs log = new LostSIMsLogs() { BookedNumberId = bookedChildNumber.ID, CreationDate = DateTime.Now };
                            db.LostSIMsLogs.Add(log);
                            db.SaveChanges();
                            CommonSession.ClearSessionsDBExceptSessionID(email, ClientContext.APISessionId());
                            code = result;
                            List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = registration.Email });
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = bookedChildNumber.BookedNumber });
                            param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = accessFather.TagName });

                            HttpClientContext.Add("AlternativeEmail", bookedChildNumber.Registration.Email);
                            HttpClientContext.Add("LostSimData", param);
                            HttpClientContext.Add("ResponseCode", "Family");

                            return true;
                        }
                        LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                        code = result;

                        //ReadCustomerResponse readCustomerResponse = new ReadCustomerResponse();
                        //readCustomerResponse = Core.CRMIntegration.CRMWrapper.ReadCustomer(new Core.CRMIntegration.ReadCustomerRequest() { contactid = registration.CustomerID });
                        //else send notification

                        return true;
                    }
                    else
                    {
                        code = -1;
                        return false;
                    }
                }
                else
                {
                    string proudactCode = booked_numbers.ProductCode;
                    if (proudactCode == null)
                    {
                        proudactCode = registration.ProductCode;
                    }

                    POPlanServices cleint = new POPlanServices();
                    var prodact = cleint.GetProductByCode(Int32.Parse(proudactCode), out resultCode);
                    var Category = prodact?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value;
                    if (Category != "Family")
                    {
                        if (booked_numbers != null)
                        {

                            int result = NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                            if (result == 0)
                            {
                                Core.CRMIntegration.CRMWrapper.UpdateSubscription(new Core.CRMIntegration.UpdateSubscriptionRequest() { msisdn = MSISDN, Blockedreason = CRMBlockedReason });
                                LostSIMsLogs log = new LostSIMsLogs() { BookedNumberId = booked_numbers.ID, CreationDate = DateTime.Now };
                                db.LostSIMsLogs.Add(log);
                                db.SaveChanges();
                                CommonSession.ClearSessionsDBExceptSessionID(email, ClientContext.APISessionId());
                                code = result;

                                List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = registration.Email });
                                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = booked_numbers.BookedNumber });
                                param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = booked_numbers.TagName });

                                HttpClientContext.Add("AlternativeEmail", registration.Email);
                                HttpClientContext.Add("LostSimData", param);
                                HttpClientContext.Add("ResponseCode", "Normal");


                                return true;
                            }
                            LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                            code = result;

                            //ReadCustomerResponse readCustomerResponse = new ReadCustomerResponse();
                            //readCustomerResponse = Core.CRMIntegration.CRMWrapper.ReadCustomer(new Core.CRMIntegration.ReadCustomerRequest() { contactid = registration.CustomerID });
                            //else send notification

                            return true;
                        }


                        else
                        {
                            code = -1;
                            return false;
                        }
                    }
                    else
                    {

                        var access = db.Access.FirstOrDefault(x => x.BookedNumberID == booked_numbers.ID);
                        //var FatherBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == access.RegID && x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary);
                        var FatherRegistration = db.Registration.FirstOrDefault(p => p.ID == access.RegID);
                        // var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherBookedNumber.RegId);

                        //ReadCustomerResponse readCustomerResponse = new ReadCustomerResponse();
                        //readCustomerResponse = Core.CRMIntegration.CRMWrapper.ReadCustomer(new Core.CRMIntegration.ReadCustomerRequest() { contactid = FatherRegistration.CustomerID });
                        //else send notification
                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Email", Value = FatherRegistration.Email });
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "ChildMSISDN", Value = booked_numbers.BookedNumber });
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "TagName", Value = access.TagName });

                        HttpClientContext.Add("ResponseCode", "ChildToParent");
                        HttpClientContext.Add("AlternativeEmail", FatherRegistration.Email);
                        HttpClientContext.Add("LostSimData", param);

                        code = 0;
                        return true;
                    }
                }

            }
        }
        /// <summary>
        /// check if the sim Activated after delivery
        /// </summary>
        /// <param name="bookingcode"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        public bool IsActivated(string bookingcode, int regId)
        {
            LP.WSC.Core.DeliveryCommunicator.ResponseResult ResponseResultobj = new Core.DeliveryCommunicator.ResponseResult();
            using (WSCEntities db = new WSCEntities())
            {
                var Isdelivery = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.NumberBookingCode == bookingcode && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                DeliveryRequest delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId);
                LP.WSC.Core.DeliveryCommunicator.TrackInformationResponse TrackInformationResponseobj = new LP.WSC.Core.DeliveryCommunicator.TrackInformationResponse();
                if (Isdelivery != null)
                {
                    SubscribtionData subscribtionDetails = null;
                    int result = NobillCustomerDetails.GetSubscribtionData(Isdelivery.BookedNumber, out subscribtionDetails);
                    if (Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), subscribtionDetails.blocked) == Enum.GetName(typeof(NobillCommunicator.VMNobillAPIs.blocked), NobillCommunicator.VMNobillAPIs.blocked.notBlocked))
                    {
                        using (Core.DeliveryCommunicator.DeliveryCommunicatorClient Client = new Core.DeliveryCommunicator.DeliveryCommunicatorClient())
                        {
                            if (delivery != null && delivery.CareemBookingID != null)
                                try
                                {
                                    ResponseResultobj = Client.BookingCancellation(delivery.CareemBookingID, regId, "SimActivated");
                                }
                                catch (Exception ex)
                                {
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                }
                        }
                        return true;
                    }
                    return false;
                }
                else
                {
                    return false;
                }
            }
        }
        /// <summary>
        /// Get Post Signup Processing Status
        /// </summary>
        /// <param name="regId"></param>
        /// <returns></returns>
        public string GetPostSignupProcessingStatus(int regId)
        {
            PostSignupProcessingStatus status = PostSignupProcessingStatus.NotStarted;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers onjInitalForChangeRervation = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.InitialToChangeNumber && p.BookingExpiryDate >= DateTime.Now);
                bool IsCustomerSubscribed = false;
                if (onjInitalForChangeRervation == null)
                {
                    Booked_Numbers objCurrentActiveNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                    if (objCurrentActiveNumber != null)
                    {
                        try
                        {
                            if (_SREWrapperFlag)
                            {
                                ResultCode resultCode;
                                using (POPlanServices client = new POPlanServices())
                                {
                                    if (client.IsCustomerSubscribedToPlan(objCurrentActiveNumber.BookedNumber, out resultCode))
                                    {
                                        status = PostSignupProcessingStatus.Completed;
                                    }
                                    else
                                    {
                                        status = PostSignupProcessingStatus.InProgress;
                                    }
                                }
                            }
                            else
                            {
                                using (PlanServices.PlanServiceClient client = new PlanServices.PlanServiceClient())
                                {

                                    IsCustomerSubscribed = client.IsCustomerSubscribedToPlan(objCurrentActiveNumber.BookedNumber, null);
                                    if (IsCustomerSubscribed)
                                    {
                                        status = PostSignupProcessingStatus.Completed;
                                    }
                                    else
                                    {
                                        status = PostSignupProcessingStatus.InProgress;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            status = PostSignupProcessingStatus.Failed;
                        }
                    }
                    else
                    {
                        status = PostSignupProcessingStatus.NotStarted;
                    }
                }
                else
                {
                    if (onjInitalForChangeRervation.IsExtended.HasValue && onjInitalForChangeRervation.IsExtended.Value)
                    {
                        status = PostSignupProcessingStatus.Failed;
                    }
                    else
                    {
                        status = PostSignupProcessingStatus.InProgress;
                    }
                }
            }
            return status.ToString();
        }

        public ResponseCode ReactivateAccount(string email, string msisdn)
        {
            ResponseCode responseCode;
            AccountStatus accountStatus = AccountStatus.AccountRecoveryWithNewSIMActivation;
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();
                if ((user != null && user.AccountStatus == null && !user.IsActive) || (user != null && user.AccountStatus != null && user.AccountStatus == (int)AccountStatus.Terminated))
                {
                    LP.WSC.Core.CRMIntegration.ReactivateCustomerResponse reactivateCustomerResponse = new Core.CRMIntegration.ReactivateCustomerResponse();
                    ReadCustomerResponse readCustomerResponse = new ReadCustomerResponse();
                    reactivateCustomerResponse = LP.WSC.Core.CRMIntegration.CRMWrapper.ReactivateCustomer(new LP.WSC.Core.CRMIntegration.ReactivateCustomerRequest() { contactid = user.CustomerID, email = user.Email });
                    readCustomerResponse = LP.WSC.Core.CRMIntegration.CRMWrapper.ReadCustomer(new ReadCustomerRequest() { contactid = user.CustomerID });
                    if ((reactivateCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success) && (readCustomerResponse.StatusCode != (int)LP.WSC.Core.CRMIntegration.CRMEnums.CRM_Response.Success && readCustomerResponse.Data == null))
                    {
                        responseCode = ResponseCode.CRMGeneralError;
                        return responseCode;
                    }
                    #region **********************************************Reserve Number for Terminated Account*************************************************
                    if (!string.IsNullOrEmpty(msisdn))
                    {
                        CAS_ServicesIntegration cas_ServicesIntegration = new CAS_ServicesIntegration();
                        msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
                        string bookingCode = BookingCodeGenerator.GetBookingCode(msisdn.Substring(msisdn.Length - 7, 7));
                        NobillCommunicator.NumberManagementCalls.NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(msisdn);
                        Booked_Numbers userNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == msisdn && p.RegId == user.ID);
                        var customerNumberStatus = cas_ServicesIntegration.GetCustomerNumberStatus(userNumber.BookedNumber, userNumber.Registration.CustomerID);
                        if (customerNumberStatus != null)
                        {
                            if (userNumber != null && (customerNumberStatus.INNumberStatus == INNumberStatus.ActiveWitSameAccount || customerNumberStatus.INNumberStatus == INNumberStatus.FrozenWitSameAccount))
                            {
                                DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
                                if (!user.Booked_Numbers.Any(p => p.BookedNumber == msisdn && p.BookingExpiryDate > DateTime.Now && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
                                {
                                    db.Booked_Numbers.Add(new Booked_Numbers()
                                    {
                                        RegId = user.ID,
                                        BookedNumber = msisdn,
                                        ReservationTime = DateTime.Now,
                                        ReservationStatus = (int)ReservationType.initial,
                                        BookingStatus = 2,
                                        NumberBookingCode = bookingCode,
                                        BookingExpiryDate = InitialexpiryDate,
                                        Email = email,
                                        UserIP = HttpContext.Current.Items["UserIP"].ToString(),
                                        VanityLevelId = userNumber.VanityLevelId
                                    });
                                    accountStatus = AccountStatus.AccountRecovery;
                                    db.SaveChanges();
                                }
                            }
                            else if (userNumber != null && customerNumberStatus.INNumberStatus == INNumberStatus.Terminated)
                            {
                                if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
                                {
                                    int reserveNumberResponseCode = NumberBookingAPIs.ReserveVanityNumber(msisdn, numberResponse.Number.Category);
                                    if (reserveNumberResponseCode != 0)
                                    {
                                        responseCode = ResponseCode.PhoneNumberAlreadyReserved;
                                        return responseCode;
                                    }
                                    DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
                                    db.Booked_Numbers.Add(new Booked_Numbers()
                                    {
                                        RegId = user.ID,
                                        BookedNumber = msisdn,
                                        ReservationTime = DateTime.Now,
                                        ReservationStatus = (int)ReservationType.initial,
                                        BookingStatus = 0,
                                        NumberBookingCode = bookingCode,
                                        BookingExpiryDate = InitialexpiryDate,
                                        Email = email,
                                        UserIP = HttpContext.Current.Items["UserIP"].ToString(),
                                        VanityLevelId = numberResponse.Number.Category == (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : numberResponse.Number.Category,
                                    });
                                    foreach (Threshold item in db.Threshold.Where(p => p.RegId == user.ID))
                                    {
                                        item.Amount = 0;
                                        item.IsActive = 0;
                                        item.MinimumRechargeBalance = 0;
                                    }
                                    db.SaveChanges();
                                    accountStatus = AccountStatus.AccountRecoveryWithNewSIMActivation;
                                }
                                else
                                {
                                    responseCode = ResponseCode.NoAvailablePhoneNumbersFound;
                                    return responseCode;
                                }
                            }
                            else
                            {
                                responseCode = ResponseCode.NoAvailablePhoneNumbersFound;
                                return responseCode;
                            }
                        }
                        else
                        {
                            responseCode = ResponseCode.GeneralErrorFromCAS;
                            return responseCode;
                        }
                    }

                    #endregion **********************************************Reserve Number for Terminated Account*************************************************
                    user.AccountStatus = (int)accountStatus;
                    user.Password = null;
                    user.IsSubscribed = false;
                    user.IsActive = true;
                    user.IsTerminationScheduled = false;
                    user.IsPlanPaused = false;
                    user.TerminationDate = null;
                    user.IsEmailVerified = false;
                    List<UserSelectedPlan> userSelectedPlans = db.UserSelectedPlan.Where(p => p.RegId == user.ID).ToList();
                    foreach (UserSelectedPlan plan in userSelectedPlans)
                    {
                        db.UserSelectedPlan.Remove(plan);
                    }
                    db.SaveChanges();
                    responseCode = ResponseCode.Success;

                    #region **********************************************Send Verification Code*************************************************

                    //using (PasswordMGMT.SCPasswordManagementClient client = new PasswordMGMT.SCPasswordManagementClient())
                    //{
                    //    string SecTokn = WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] ?? "";
                    //    string UserIP = WebOperationContext.Current.IncomingRequest.Headers["UserIP"] ?? "";
                    //    string LoginId = WebOperationContext.Current.IncomingRequest.Headers["LoginId"] ?? "";
                    //    string DeviceId = WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"] ?? "";
                    //    System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["LoginId"] ?? "");
                    //    using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                    //    {
                    //        WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                    //        WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
                    //        WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                    //        WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceId);
                    //        client.SendResetPasswordEmail(email);
                    //    }
                    //}
                    #endregion **********************************************Send Verification Code*************************************************
                }
                else if (user != null && user.AccountStatus == (int)AccountStatus.Active)
                {
                    responseCode = ResponseCode.ThisEmailAlreadyActivated;
                }
                else if (user != null && (user.AccountStatus == (int)AccountStatus.AccountRecovery || user.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation))
                {
                    responseCode = ResponseCode.ThisEmailAlreadyInReactivateProcess;
                }
                else
                {
                    responseCode = ResponseCode.InvalidEmail;
                }
            }
            return responseCode;
        }

        public DateTime Intervalfun(string resarvationPeriod)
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
    }
}