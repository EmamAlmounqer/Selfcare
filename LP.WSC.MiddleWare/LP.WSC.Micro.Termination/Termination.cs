using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Termination;
using LP.WSC.Micro.Termination.PlanServices;
using System.Globalization;

namespace LP.WSC.Micro.Termination
{
    public class Termination
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private int NumberOfHoursAfterTerminationRequested = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NumberOfHoursAfterTerminationRequested"));
        /// <summary>
        /// Termination Account immediately
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool TerminationAccount(int regId, out int responseCode)
        {
            LP.WSC.Core.Integration.CAS_ServicesIntegration CAS_ServicesIntegrationobj = new Core.Integration.CAS_ServicesIntegration();
            Core.CASService.BusinessBaseResponse NumberChangeResult = null;
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);

                if (registration != null)
                {
                    var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    if (bookednumber != null)
                    {
                        NumberChangeResult = CAS_ServicesIntegrationobj.TerminateCustomer(bookednumber.BookedNumber);
                        if (NumberChangeResult.Code == "0") // Success code from cas
                        {
                            UserCreditCard usercreditcard = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);
                            registration.IsActive = false;
                            registration.TerminationDate = DateTime.Now;
                            registration.AccountStatus = (int)AccountStatus.Terminated;
                            usercreditcard.IsActive = false;
                            CommonSession.ClearSessionsDBExceptSessionID(registration.Email, string.Empty);
                            CommonUtilites.UpdateNotification(registration.ID, "", "UnRegister");
                            db.SaveChanges();
                            responseCode = 0;
                            return true;
                        }
                        else
                        {
                            responseCode = -1;
                            return false;
                        }
                    }
                    else
                    {

                        responseCode = -2;
                        return false;
                    }

                }
                else
                {
                    responseCode = -1;
                    return false;

                }
            }

        }
        /// <summary>
        /// Termination Reason
        /// </summary>
        /// <param name="email"></param>
        /// <param name="reason"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool TerminationReason(string email, string reason, out int responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration registration = db.Registration.FirstOrDefault(x => x.Email == email && (x.TerminationDate != null || x.IsTerminationScheduled == true));
                if (registration != null)
                {
                    registration.TerminationReason = reason;
                    db.SaveChanges();
                    responseCode = 0;
                    return true;
                }
                else
                {
                    responseCode = -1;
                    return true;
                }
            }


        }
        /// <summary>
        /// Schedule Account Termination add in ESB 
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool ScheduleAccountTermination(int regId, out int responseCode)
        {
            try
            {
                PlanServices.NextRenewalDetails nextrenewaldetails = null;
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    if (registration != null)
                    {
                        if (registration.IsTerminationScheduled != true)
                        {
                            var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1);
                            string msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;
                            nextrenewaldetails = GetNextPlanRenewal(msisdn);
                            if (!string.IsNullOrEmpty(nextrenewaldetails.NextRenewalDate.ToString()))
                            {
                                if (SuspendCustomerSubscriptions(msisdn))
                                {
                                    if (nextrenewaldetails.LastRenewalStatus == RenewalStatus.Failed || nextrenewaldetails.LastRenewalStatus == RenewalStatus.FailedAndOfflinePaymentNotSupported || nextrenewaldetails.CurrentPlansStatus == PlansStatus.Hibernated)
                                    {
                                        HttpClientContext.Add("ResponseCode", "9");
                                        ScheduleHistory schedulehistory = new ScheduleHistory()
                                        {
                                            Action = eScheduledActionHistory.RequestTermination.ToString(),
                                            DateTime = DateTime.Now,
                                            RegId = regId
                                        };
                                        db.ScheduleHistory.Add(schedulehistory);
                                        registration.IsTerminationScheduled = true;
                                        registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString());
                                        if (registration.IsPlanPaused == true)
                                        {
                                            CancelCustomerPlansSuspension(msisdn, eScheduledAction.Hibernation);
                                            registration.IsPlanPaused = false;
                                        }
                                        db.SaveChanges();
                                        TerminationAccount(regId, out responseCode);
                                        return true;
                                    }
                                    else if (AddToQueue(registration.Email, DateTimeOffset.Parse(nextrenewaldetails.NextRenewalDate.ToString()).UtcDateTime))
                                    {
                                        TimeSpan difference = nextrenewaldetails.NextRenewalDate - DateTime.Now;
                                        if (difference.TotalHours >= NumberOfHoursAfterTerminationRequested)
                                        {
                                            TimeSpan scheduleTime = TimeSpan.FromHours(NumberOfHoursAfterTerminationRequested);
                                            HttpClientContext.Add("SCHEDULETIME", scheduleTime.ToString());
                                        }
                                        HttpClientContext.Add("IsRecommendedPlans", "True");
                                        HttpClientContext.Add("SCHEDULEDTERMINATIONDATE", Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString()).ToString("dd/MM/yyyy HH:mm:ss"));
                                        ScheduleHistory schedulehistory = new ScheduleHistory()
                                        {
                                            Action = eScheduledActionHistory.RequestTermination.ToString(),
                                            DateTime = DateTime.Now,
                                            RegId = regId
                                        };
                                        db.ScheduleHistory.Add(schedulehistory);
                                        registration.IsTerminationScheduled = true;
                                        registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldetails.NextRenewalDate.ToString());
                                        if (registration.IsPlanPaused == true)
                                        {
                                            CancelCustomerPlansSuspension(msisdn, eScheduledAction.Hibernation);
                                            registration.IsPlanPaused = false;
                                        }
                                        db.SaveChanges();
                                    }
                                    else
                                    {
                                        responseCode = -1;
                                        return false;
                                    }
                                }
                                else
                                {
                                    responseCode = -1;
                                    return false;
                                }
                            }
                            else
                            {
                                responseCode = -1;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = 0;
                            return true;
                        }
                    }
                    else
                    {
                        responseCode = -2;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Termination-ScheduleAccountTermination", " ex: " + ex);
                responseCode = -1;
                return false;
            }
            responseCode = 0;
            return true;
        }
        /// <summary>
        /// Cancel Schedule Termination
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool CancelTermination(int regId, out int responseCode)
        {
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    ResultCode resultcode = null;
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1);
                    string msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;

                    if (registration != null)
                    {
                        if (registration.ScheduledActionDate != null)
                        {
                            resultcode = CancelCustomerPlansSuspension(msisdn, eScheduledAction.Termination);
                            if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                            {
                                ScheduleHistory schedulehistory = new ScheduleHistory()
                                {
                                    Action = eScheduledActionHistory.CancelTermination.ToString(),
                                    DateTime = DateTime.Now,
                                    RegId = regId
                                };
                                db.ScheduleHistory.Add(schedulehistory);
                                registration.IsTerminationScheduled = false;
                                registration.ScheduledActionDate = null;
                                registration.TerminationReason = null;
                                db.SaveChanges();
                            }
                            else if (resultcode.ErrorCode == "070")
                            {
                                responseCode = -3;
                                return false;
                            }
                            else
                            {
                                responseCode = -1;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = 0;
                            return true;
                        }
                    }
                    else
                    {
                        responseCode = -2;
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelTermination", " ex: " + ex);
            }
            responseCode = 0;
            return true;
        }
        /// <summary>
        /// to get Schedule Account Termination Date
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private PlanServices.NextRenewalDetails GetNextPlanRenewal(string MSISDN)
        {
            PlanServices.NextRenewalDetails nextrenewaldetails = null;
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {

                try
                {
                    resultcode = client.GetNextRenewalDetails(MSISDN, out nextrenewaldetails);
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return nextrenewaldetails;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Termination-GetNextRenewalDate", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return nextrenewaldetails;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Termination-GetNextPlanRenewal", " ex: " + ex);
                    return nextrenewaldetails;
                }
            }
        }
        /// <summary>
        /// Apply Customer Plans Schedule Status on Plan Services
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private bool SuspendCustomerSubscriptions(string MSISDN)
        {
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                try
                {
                    resultcode = client.ApplyCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Suspend);
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return true;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Termination-SuspendCustomerSubscriptions", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Termination-SuspendCustomerSubscriptions", " ex: " + ex);
                    return false;
                }
            }
        }
        /// <summary>
        /// Cancle Customer Plans Schedule Status in pan Services
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="eAction"></param>
        /// <returns></returns>
        private ResultCode CancelCustomerPlansSuspension(string MSISDN, eScheduledAction eAction)
        {
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                try
                {

                    if (eAction == eScheduledAction.Termination)
                    {
                        resultcode = client.CancleCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Suspend);
                    }
                    else
                    {
                        resultcode = client.CancleCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Hibernate);
                    }
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return resultcode;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return resultcode;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", " ex: " + ex);
                    return resultcode;
                }
            }
        }
        /// <summary>
        ///Add Schedule Account Termination in ESB
        /// </summary>
        /// <param name="email"></param>
        /// <param name="scheduleDate"></param>
        /// <returns></returns>
        private bool AddToQueue(string email, DateTime scheduleDate)
        {
            try
            {
                using (esbAddToQueue.CSesbAddToQueueClient client = new esbAddToQueue.CSesbAddToQueueClient())
                {
                    if (client.AddScheduleAccountTermination(email, scheduleDate))
                        return true;
                    else
                        LP.WSC.Core.Logs.Logs.IntegrationError("Termination-AddToQueue", " email: " + email);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", " ex: " + ex);
                return false;
            }
        }
    }
}

