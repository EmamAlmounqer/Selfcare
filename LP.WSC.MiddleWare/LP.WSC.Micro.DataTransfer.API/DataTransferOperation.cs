using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;

using static LP.WSC.Core.CRMIntegration.CRMEnums;


namespace LP.WSC.Micro.DataTransfer.API
{
    public class DataTransferOperation
    {
        private ValidationMsg validationMsg = new ValidationMsg();
        private string LimitedPassword = System.Configuration.ConfigurationManager.AppSettings["LimetPassword"];
        //private string WhiteListedDomain = System.Configuration.ConfigurationManager.AppSettings["WhiteListedDomain"];
        private List<string> WhiteListedDomain = ConfigurationManager.AppSettings["WhiteListedDomain"].Split(',').ToList();

        //public UnRegisterCustomerResponse UnRegisterCustomer(string deviceID, string password)
        //{
        //    // List<WSCAPISession> RegidsByDeviceID = new List<WSCAPISession>();
        //    List<WSCSession> RegidsByDeviceID = new List<WSCSession>();
        //    int responseCode = -1;
        //    UnRegisterCustomerResponse Results = new UnRegisterCustomerResponse();
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        List<int> ListOfRegistrationIds = new List<int>();
        //        //----------------OldTable---------------------------
        //        //List<string> DeviceDetails = db.WSCAPISession.Where(x => x.APIValue == deviceID && x.APIKey == "DeviceID").Select(x => x.WSCAPISessionID).ToList();
        //        //if (DeviceDetails != null) RegidsByDeviceID = db.WSCAPISession.Where(x => DeviceDetails.Contains(x.WSCAPISessionID) && x.APIKey == "RegId").DistinctBy(x => x.APIValue).ToList();
        //        //----------------------------------------------------
        //        //----------------New Table---------------------------
        //        List<string> DeviceDetails = db.WSCSession.Include("WSCSessionData").Where(x => x.WSCSessionData.FirstOrDefault().APIValue == deviceID && x.WSCSessionData.FirstOrDefault().APIKey == "DeviceID").Select(x => x.WSCAPISessionID).ToList();
        //        if (DeviceDetails != null) RegidsByDeviceID = db.WSCSession.Include("WSCSessionData").Where(x => DeviceDetails.Contains(x.WSCAPISessionID) && x.WSCSessionData.FirstOrDefault().APIKey == "RegId").DistinctBy(x => x.WSCSessionData.FirstOrDefault().APIValue).ToList();
        //        //----------------------------------------------------

        //        else
        //        {
        //            Results.Response = validationMsg[ResponseCode.NotRegisteredInWSC].Result;
        //            return Results;
        //        }

        //        foreach (var RegidByDeviceID in RegidsByDeviceID)
        //        {
        //            ListOfRegistrationIds.Add(Convert.ToInt32(RegidByDeviceID.WSCSessionData.FirstOrDefault().APIValue));
        //        }
        //        if ((ListOfRegistrationIds != null || ListOfRegistrationIds.Count != 0) && password == LimitedPassword)
        //        {
        //            List<Registration> RegistrationDetails = db.Registration.Where(x => ListOfRegistrationIds.Contains(x.ID)).ToList();

        //            if (RegistrationDetails.Any(x => WhiteListedDomain.Contains((x.Email.Substring(x.Email.IndexOf("@") + 1)))) || RegistrationDetails.Any(x => x.Email == null || x.Email == ""))
        //            {
        //                DateTime now = DateTime.Now;
        //                DateTime yesterday = now.AddDays(-1);
        //                List<Registration> RegistrationThatCreatedInLessThan24Hours = RegistrationDetails.Where(x => x.DateTime > yesterday && x.DateTime <= now).ToList();
        //                if (RegistrationThatCreatedInLessThan24Hours != null || RegistrationThatCreatedInLessThan24Hours.Count != 0)
        //                {
        //                    foreach (var registration in RegistrationThatCreatedInLessThan24Hours)
        //                    {
        //                        if (registration.CustomerID != null || registration.CustomerID != "") CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = registration.CustomerID, AccountNo = registration.AccountNumber, Action_Level = (int)Action_Level.Account });
        //                        if (registration.Booked_Numbers != null || registration.Booked_Numbers.Count != 0)
        //                        {
        //                            foreach (Booked_Numbers UserBookedNumber in registration.Booked_Numbers)
        //                            {
        //                                responseCode = NumberBookingAPIs.UnReserveNumber(UserBookedNumber.BookedNumber);
        //                                if (responseCode == 0)
        //                                {
        //                                    UserBookedNumber.Email = string.Empty;
        //                                    UserBookedNumber.ReservationStatus = (int)ReservationType.cancel;
        //                                    UserBookedNumber.CancelReservationTime = DateTime.Now;
        //                                }
        //                            }
        //                        }
        //                        registration.Email = string.Empty;
        //                        registration.DeviceId = string.Empty;
        //                    }
        //                }

        //                try
        //                {

        //                    foreach (var seOut in DeviceDetails)
        //                    {
        //                        db.Database.ExecuteSqlCommand("delete from [WSCAPISession]  where WSCAPISessionID='" + seOut + "'");
        //                    }

        //                }
        //                catch (Exception ex)
        //                {
        //                    LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService-ClearAllDbSessionsESB", "Email:" + DeviceDetails);

        //                }
        //                db.SaveChanges();
        //                Results.Response = validationMsg[ResponseCode.Success].Result;
        //                return Results;

        //            }
        //            else
        //            {

        //                Results.Response = validationMsg[ResponseCode.NotRegisteredInWSC].Result;
        //                return Results;
        //            }
        //        }
        //        else
        //        {
        //            Results.Response = validationMsg[ResponseCode.NotRegisteredInWSC].Result;
        //            return Results;
        //        }

        //    }

        //}
    }
}


