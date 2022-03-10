using System;
using System.Configuration;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.ScheduledActions;
using System.Linq;
using LP.WSC.Core.PlanServices;
namespace LP.WSC.Micro.GetScheduledActions
{
    public class GetScheduledActions
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        /// <summary>
        /// Get Scheduled Actions Termination or PlanPaused
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public ScheduledActions _GetScheduledActions(int regId, out int responseCode)
        {
            ScheduledActions response = new ScheduledActions();
            int ScheduledAction = 0;
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.FirstOrDefault(p => p.ID == regId && p.IsActive);
                if (user != null)
                {
                    if (user.ScheduledActionDate != null)
                    {
                        if (user.IsTerminationScheduled == true)
                        {
                            ScheduledAction = (int)eScheduledAction.Termination;
                            response.ScheduledAction = ScheduledAction;
                            response.ScheduledActionDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToUniversalTime().ToString()));
                        }
                        else if (user.IsPlanPaused == true)
                        {
                            string bookednumber = user.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 1).BookedNumber;
                            if (user.ScheduledActionDate > DateTime.Now && GetNextPlanRenewal(bookednumber) == false)
                            {
                                ScheduledAction = (int)eScheduledAction.Hibernation;
                                response.ScheduledAction = ScheduledAction;
                                response.ScheduledActionDate = string.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(user.ScheduledActionDate.Value.ToUniversalTime().ToString()));
                            }
                        }
                    }
                }

            }
            responseCode = 0;
            return response;
        }
        /// <summary>
        /// GetNextPlanRenewal to get Scheduled Actions Date
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <returns></returns>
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