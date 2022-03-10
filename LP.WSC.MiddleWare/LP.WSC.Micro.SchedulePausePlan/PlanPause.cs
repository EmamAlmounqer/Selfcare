using System;
using System.Linq;
using System.Configuration;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.PlanPause;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using VMSA.Common.ErrorHandling;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Core.Utilites;
using System.ServiceModel;

namespace LP.WSC.Micro.PlanPause
{
    public class PlanPause
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        /// <summary>
        /// Schedule Pause Plan
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool _SchedulePausePlan(int regId, string autoResumePlanDate, out int responseCode)
        {
            try
            {
                string nextrenewaldatetime = string.Empty;
                bool result = false;
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1);
                    string msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;

                    if (registration != null)
                    {
                        #region --------- cancel Schedule Termination ----------
                        if (registration.IsTerminationScheduled == true)
                        {
                            if (!CancelScheduleTermination())
                            {
                                responseCode = -4;
                                return false;
                            }
                            registration.ScheduledActionDate = null;
                            db.SaveChanges();
                        }
                        #endregion --------- cancel Schedule Termination ----------

                        nextrenewaldatetime = GetNextPlanRenewal(msisdn);
                        if (!string.IsNullOrEmpty(nextrenewaldatetime))
                        {
                            if (!string.IsNullOrEmpty(autoResumePlanDate))
                            {
                                DateTime resumeplandate = new DateTime(1970, 1, 1, 0, 0, 0).AddSeconds(Convert.ToDouble(autoResumePlanDate));
                                result = ApplyCustomerPlansScheduleStatusWithAutoCancel(msisdn, resumeplandate);
                            }
                            else
                            {
                                result = ApplyCustomerPlansScheduleStatus(msisdn);
                            }
                            if (result)
                            {
                                ScheduleHistory schedulehistory = new ScheduleHistory()
                                {
                                    Action = eScheduledActionHistory.RequestHibernation.ToString(),
                                    DateTime = DateTime.Now,
                                    RegId = regId
                                };
                                db.ScheduleHistory.Add(schedulehistory);
                                registration.IsPlanPaused = true;
                                registration.IsTerminationScheduled = false;
                                registration.TerminationReason = null;
                                registration.ScheduledActionDate = Convert.ToDateTime(nextrenewaldatetime);
                                db.SaveChanges();
                            }
                            else
                            {
                                responseCode = -4;
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = -4;
                            return false;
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
                LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-SchedulePausePlan", " ex: " + ex);
                responseCode = -1;
                return false;
            }
            responseCode = 0;
            return true;
        }
        /// <summary>
        /// Resume Paused Plan
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="planIDs">101,99,104</param>
        /// <param name="regId"></param>
        /// <param name="code"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public List<PaymentMethod> ResumePausedPlan(string MSISDN, string planIDs, int regId, out int code, out PlanServices.ResultCode result)
        {
            PlanServices.ResultCode resultCode = new PlanServices.ResultCode();
            decimal CrditCard = 0;
            decimal Balance = 0;
            List<PaymentMethod> PaymentMethodobj = new List<PaymentMethod>();
            SubscribtionData subscribtionDetails = null;
            if (string.IsNullOrEmpty(MSISDN))
                MSISDN = string.Empty;
            else
                MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            using (WSCEntities db = new WSCEntities())
            {
                var registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.RegId == regId);
                if (bookednumber == null)
                {
                    result = resultCode;
                    code = -6;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                int NumberDetails = NobillCustomerDetails.GetSubscribtionData(MSISDN, out subscribtionDetails);
                if (NumberDetails == 0)
                {
                    if (subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.allActivityBlocked || subscribtionDetails.blocked == NobillCommunicator.VMNobillAPIs.blocked.chargeActivityBlocked || subscribtionDetails.status == status.activeForzen)
                    {
                        code = -7;
                        result = resultCode;
                        return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("ResumePausedPlan-GetSubscribtionData", "MSISDN=" + MSISDN + ",responseCode=" + NumberDetails);
                    code = -8;
                    result = resultCode;
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }

                var usercrdit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == 1);
                if (usercrdit != null)
                {
                    using (PlanServices.PlanServicesClient Client = new PlanServices.PlanServicesClient())
                    {
                        resultCode = Client.SubscribeWithoutRetries(MSISDN, planIDs.ToIntegerList(), usercrdit.CreditID, PlanServices.eLanguage.English, string.Empty, registration.AccountNumber, out CrditCard, out Balance);
                        if (resultCode.ErrorCode == "000")
                        {
                            registration.IsPlanPaused = false;
                            registration.ScheduledActionDate = null;
                            ScheduleHistory ScheduleHistory = new ScheduleHistory
                            {
                                Action = eScheduledActionHistory.ResumePausedPlan.ToString(),
                                RegId = regId,
                                DateTime = DateTime.Now
                            };
                            db.SaveChanges();
                            code = 0;
                            result = resultCode;
                            return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                        }
                        else
                        {
                            code = 0;
                            result = resultCode;
                            LP.WSC.Core.Logs.Logs.IntegrationError("ResumePausedPlan-SubscribeWithoutRetries", "MSISDN=" + MSISDN + ",Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message + ",MessageDetails=" + resultCode.MessageDetails);
                            return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                        }
                    }
                }
                else
                {
                    result = resultCode;
                    code = 5;//Saved credit card not found.
                    return PaymentMethodobj = new List<PaymentMethod> { new PaymentMethod() { Amount = Convert.ToDouble(CrditCard), Name = "CrditCard" }, new PaymentMethod() { Amount = Convert.ToDouble(Balance), Name = "Balance" } };
                }
            }
        }
        /// <summary>
        /// Cancel Schedule Pause Plan
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public bool CancelSchedulePausePlan(int regId, out int responseCode)
        {
            try
            {
                using (WSCEntities db = new WSCEntities())
                {
                    Registration registration = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                    var bookednumber = registration.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1);
                    string msisdn = bookednumber?.BookedNumber == null ? "" : bookednumber?.BookedNumber;

                    if (registration != null)
                    {

                        if (registration.ScheduledActionDate != null)
                        {
                            if (registration.ScheduledActionDate < DateTime.Now)
                            {
                                responseCode = 0;
                                return true;
                            }
                            if (CancleCustomerPlansScheduleStatus(msisdn, eScheduledAction.Hibernation))
                            {
                                ScheduleHistory schedulehistory = new ScheduleHistory()
                                {
                                    Action = eScheduledActionHistory.CancelHibernation.ToString(),
                                    DateTime = DateTime.Now,
                                    RegId = regId
                                };
                                db.ScheduleHistory.Add(schedulehistory);
                                registration.IsPlanPaused = false;
                                registration.ScheduledActionDate = null;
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
                LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-CancelSchedulePausePlan", " ex: " + ex);
            }
            responseCode = 0;
            return true;
        }
        /// <summary>
        /// Get Next Plan Renewal Date
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private string GetNextPlanRenewal(string MSISDN)
        {
            string nextrenewaldatetime = string.Empty;
            PlanServices.ResultCode resultcode = null;
            DateTime NextRenewalDate;
            bool IsLastRenewalFailed;
            bool IsHibernate;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {

                try
                {
                    resultcode = client.GetNextRenewalDateV2(MSISDN, out IsLastRenewalFailed, out NextRenewalDate, out IsHibernate);
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return NextRenewalDate.ToString();
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-GetNextRenewalDate", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return nextrenewaldatetime;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-GetNextPlanRenewal", " ex: " + ex);
                    return nextrenewaldatetime;
                }
            }
        }
        /// <summary>
        /// Suspend Customer Subscriptions
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private bool ApplyCustomerPlansScheduleStatusWithAutoCancel(string MSISDN, DateTime autoCancelDate)
        {
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                try
                {
                    resultcode = client.ApplyCustomerPlansScheduleStatusWithAutoCancel(MSISDN, PlanServices.eScheduledActions.Hibernate, autoCancelDate);
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return true;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-ApplyCustomerPlansScheduleStatusWithAutoCancel", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-ApplyCustomerPlansScheduleStatusWithAutoCancel", " ex: " + ex);
                    return false;
                }
            }
        }
        /// <summary>
        /// Suspend Customer Subscriptions
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private bool ApplyCustomerPlansScheduleStatus(string MSISDN)
        {
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                try
                {
                    resultcode = client.ApplyCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Hibernate);
                    if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                    {
                        return true;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-SuspendCustomerSubscriptions", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-SuspendCustomerSubscriptions", " ex: " + ex);
                    return false;
                }
            }
        }
        /// <summary>
        /// Cancel Customer Plans Suspension
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
        private bool CancleCustomerPlansScheduleStatus(string MSISDN, eScheduledAction eAction)
        {
            PlanServices.ResultCode resultcode = null;
            using (PlanServices.PlanServicesClient client = new PlanServices.PlanServicesClient())
            {
                try
                {
                    if (eAction == eScheduledAction.Hibernation)
                    {
                        resultcode = client.CancleCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Hibernate);
                        if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                        {
                            return true;
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-CancelCustomerPlansSuspension", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                            return false;
                        }
                    }
                    else
                    {
                        resultcode = client.CancleCustomerPlansScheduleStatus(MSISDN, PlanServices.eScheduledActions.Suspend);
                        if (resultcode.ResultStatus == PlanServices.ResultCodeStatus.Success)
                        {
                            return true;
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("Termination-CancelCustomerPlansSuspension", "ErrorCode=" + resultcode.ErrorCode + ",Message=" + resultcode.Message + ",MessageDetails=" + resultcode.MessageDetails);
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.IntegrationError("PlanPause-CancelCustomerPlansSuspension", " ex: " + ex);
                    return false;
                }
            }
        }




        public bool CancelScheduleTermination()
        {
            try
            {
                using (Termination.SCTerminationClient client = new Termination.SCTerminationClient())
                {
                    string SecTokn = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SecTokn"] ?? "";
                    string UserIP = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["UserIP"] ?? "";
                    string LoginId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["LoginId"] ?? "";
                    string DeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"] ?? "";
                    string SessionID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionID"] ?? "";
                    using (OperationContextScope scop = new OperationContextScope(client.InnerChannel))
                    {
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("LoginId", LoginId);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SecTokn", SecTokn);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("UserIP", UserIP);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("SessionID", SessionID);
                        System.ServiceModel.Web.WebOperationContext.Current.OutgoingRequest.Headers.Add("Virgin-Device-Id", DeviceId);
                        return client.CancelTermination().Response.IsSuccess;
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, "PlanPause-CancelScheduleTermination");
                return false;
            }
        }
    }
}