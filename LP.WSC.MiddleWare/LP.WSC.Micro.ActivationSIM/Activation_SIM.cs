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

namespace LP.WSC.Micro.ActivationSIM
{
    public class Activation_SIM
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
        private string WhiteListNumber = System.Configuration.ConfigurationManager.AppSettings["WhiteListNumber"];

        private string CRMBlockedReason = System.Configuration.ConfigurationManager.AppSettings["CRMBlockedReason"];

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
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                    MSISDN = COUNTRY_CODE + MSISDN;
                Booked_Numbers booked_numbers = new Booked_Numbers();
                booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1 && x.RegId == regId);
                if (booked_numbers != null)
                {
                    List<string> strList = WhiteListNumber.Split(',').ToList();
                    if (strList != null)
                    {
                        string items = strList.Find(item => item == MSISDN);
                        if (items == null)
                        {
                            if (!string.IsNullOrWhiteSpace(TestPhoneNumber))
                            {
                                MSISDN = TestPhoneNumber;
                            }
                            else
                            {
                                MSISDN = booked_numbers.BookedNumber;
                            }
                        }
                    }
                    int result = NobillCustomerDetails.ModifySubscription(MSISDN, SubscribtionPropertyName.blocked, SubscibtionPropertyValue.blockall);
                    if (result == 0)
                    {
                        Core.CRMIntegration.CRMWrapper.UpdateSubscription(new Core.CRMIntegration.UpdateSubscriptionRequest() { msisdn = MSISDN, Blockedreason = CRMBlockedReason });
                        LostSIMsLogs log = new LostSIMsLogs() { BookedNumberId = booked_numbers.ID, CreationDate = DateTime.Now };
                        db.LostSIMsLogs.Add(log);
                        db.SaveChanges();
                        CommonSession.ClearSessionsDBExceptSessionID(email, ClientContext.APISessionId());
                        code = result;
                        return true;
                    }
                    LP.WSC.Core.Logs.Logs.IntegrationError("Nobill-ModifySubscription", "ErrorCode: " + result);
                    code = result;
                    return false;
                }
                else
                {
                    //number not found.
                    code = -1;
                    return false;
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
                            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
                            {
                                client.IsCustomerSubscribedToPlan(objCurrentActiveNumber.BookedNumber, null, out IsCustomerSubscribed);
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

    }
}
