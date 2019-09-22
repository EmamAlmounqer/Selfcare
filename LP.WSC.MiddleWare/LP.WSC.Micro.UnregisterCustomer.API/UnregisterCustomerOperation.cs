using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using System.Configuration;
using LP.WSC.Micro.DataContact.Register;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.GetPlans;
using static LP.WSC.Core.CRMIntegration.CRMEnums;
using LP.WSC.Micro.DataContact.UnregisterCustomer;

namespace LP.WSC.Micro.UnregisterCustomer.API
{
    public class UnregisterCustomerOperation
    {
        private ValidationMsg validationMsg = new ValidationMsg();
        private string LimitedPassword = System.Configuration.ConfigurationManager.AppSettings["LimetPassword"];
        private string Whitelisteddomain = System.Configuration.ConfigurationManager.AppSettings["Whitelisteddomain"];

        public UnregisterCustomerResponse UnregisterCustomer(string deviceID, string password)
        {
            UnregisterCustomerResponse Results = new UnregisterCustomerResponse();
            using (WSCEntities db = new WSCEntities())
            {
                List<int> ListOfRegistrationIds = new List<int>();
                List<string> DeviceDetails = db.WSCAPISession.Where(x => x.APIValue == deviceID && x.APIKey == "DeviceID").Select(x=>x.WSCAPISessionID).ToList();
                List<WSCAPISession> RegidsByDeviceID = db.WSCAPISession.Where(x => DeviceDetails.Contains(x.WSCAPISessionID) && x.APIKey == "RegId").DistinctBy(x=>x.APIValue ).ToList();

                foreach (var RegidByDeviceID in RegidsByDeviceID)
                {
                    ListOfRegistrationIds.Add(Convert.ToInt32(RegidByDeviceID.APIValue));
                }
                if ((ListOfRegistrationIds != null || ListOfRegistrationIds.Count != 0) && password == LimitedPassword)
                {
                    List<Registration> RegistrationDetails = db.Registration.Where(x => ListOfRegistrationIds.Contains(x.ID)).ToList();
                    // List<int> RegistrationDetailsIds = RegistrationDetails.Select(x => x.ID).ToList();
                    if (RegistrationDetails != null || RegistrationDetails.Count != 0)
                    {
                        DateTime now = DateTime.Now;
                        DateTime yesterday = now.AddDays(-1);
                        List<Registration> RegistrationCreatedInLessThan24Hours = RegistrationDetails.Where(x => x.DateTime > yesterday && x.DateTime <= now).ToList();
                        if (RegistrationCreatedInLessThan24Hours != null || RegistrationCreatedInLessThan24Hours.Count != 0)
                        {
                            foreach (var registration in RegistrationCreatedInLessThan24Hours)
                            {
                                registration.Email = string.Empty;
                                registration.DeviceId = string.Empty;
                                if (registration.CustomerID != null || registration.CustomerID != "")  CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = registration.CustomerID, AccountNo = registration.AccountNumber, Action_Level = (int)Action_Level.Account });
                                foreach (Booked_Numbers canceledNumber in registration.Booked_Numbers)
                                {
                                    canceledNumber.Email = string.Empty;
                                }
                            }
                        }

                        if (RegistrationDetails != null || RegistrationDetails.Count != 0)
                        {
                            foreach (var registration in RegistrationDetails)
                            {
                                var RegistrationDetail = RegistrationDetails.FirstOrDefault(x => x.ID == registration.ID);
                                if (RegistrationDetail.Email != null)
                                {
                                    string NewEmail = RegistrationDetail.Email.Substring(0, RegistrationDetail.Email.IndexOf("@") + 1);
                                    //  = RegistrationDetail.Email.TrimStart('@');
                                   // if(RegistrationDetail.CustomerID!=null || RegistrationDetail.CustomerID!="") CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = RegistrationDetail.CustomerID, newemail = RegistrationDetail.Email, Action_Level = 1 });
                                    RegistrationDetail.Email = NewEmail + Whitelisteddomain;
                                    foreach (Booked_Numbers canceledNumber in registration.Booked_Numbers)
                                    {
                                        canceledNumber.Email = RegistrationDetail.Email;
                                    }
                                }

                            }
                        }

                        db.SaveChanges();
                        Results.Response = validationMsg[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        Results.Response = validationMsg[ResponseCode.NotRegisteredInWSC].Result;
                        return Results;
                    }
                }
                else
                {
                    Results.Response = validationMsg[ResponseCode.NotRegisteredInWSC].Result;
                    return Results;
                }

            }

        }
    }
}


