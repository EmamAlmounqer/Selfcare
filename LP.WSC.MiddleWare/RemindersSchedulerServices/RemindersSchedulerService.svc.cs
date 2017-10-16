using ReminderDb;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using LP.Core.Utilities.Logging;

namespace RemindersSchedulerServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "RemindersSchedulerService" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select RemindersSchedulerService.svc or RemindersSchedulerService.svc.cs at the Solution Explorer and start debugging.
    public class RemindersSchedulerService : IRemindersSchedulerService
    {
        public bool AddSMSTransaction(int bookedNumber_Id, string toMSISDN
      , DateTime creationDate
      , int SMS_Template_Id
      , DateTime expiryDate,
            DateTime numberBookingExpiryDate)
        {
            try
            {
                LPLogger.Information(string.Format("Add to SMS in AddSMSTransaction with bookedNumberId=" + bookedNumber_Id ));
                SMS_Transactions SMS_TransactionsObj = new SMS_Transactions()
                {
                    BookedNumber_ID = bookedNumber_Id,
                    ToMSISDN = toMSISDN,
                    CreationDate = creationDate,
                    SMS_Template_Id = SMS_Template_Id,
                    ExpiryDate = expiryDate,
                    StatusID = (int)TransactionStatus.Waiting,
                    NumberBookingExpiryDate = numberBookingExpiryDate
                // UpdateDate default value datetime now
                };
                using (ReminderAlertsSchedulerEntities db = new ReminderAlertsSchedulerEntities())
                {
                    if (!db.SMS_Transactions.Any
                        (x => x.BookedNumber_ID == bookedNumber_Id
                            && x.CreationDate.Value.Day == creationDate.Day && x.CreationDate.Value.Month == creationDate.Month && x.CreationDate.Value.Year == creationDate.Year
                            && x.SMS_Template_Id == SMS_Template_Id))
                    {
                        db.SMS_Transactions.Add(SMS_TransactionsObj);
                   //     db.SaveChanges();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                LPLogger.Error(string.Format("Error on AddSMSTransaction bookedNumberId=" + bookedNumber_Id + "======>" + ex.ToString()));
                return false;
            }
            catch (Exception ex)
            {
                LPLogger.Error(string.Format("Error on AddSMSTransaction bookedNumberId=" + bookedNumber_Id + "======>" + ex.ToString()));
                return false;
            }
        }

        public bool AddEmailTransaction(int bookedNumber_Id, string toName
      , string toEmail
      , DateTime creationDate
      , int Email_Template_Id
      , DateTime expiryDate,
            DateTime numberBookingExpiryDate)
        {
            try
            {
                LPLogger.Information(string.Format("Add to SMS in AddSMSTransaction with bookedNumberId=" + bookedNumber_Id));

                Email_Transactions Email_TransactionsObj = new Email_Transactions()
                {
                    BookedNumber_ID = bookedNumber_Id,
                    ToName = toName,
                    ToEmail = toEmail,
                    CreationDate = creationDate,
                    Email_Template_Id = Email_Template_Id,
                    ExpiryDate = expiryDate,
                    StatusID = (int)TransactionStatus.Waiting,
                    NumberBookingExpiryDate = numberBookingExpiryDate
                    // UpdateDate default value datetime now
                };

                using (ReminderAlertsSchedulerEntities db = new ReminderAlertsSchedulerEntities())
                {
                    if (!db.Email_Transactions.Any
                        (x => x.BookedNumber_ID == bookedNumber_Id
                            && x.CreationDate.Value.Day == creationDate.Day && x.CreationDate.Value.Month == creationDate.Month && x.CreationDate.Value.Year == creationDate.Year
                            && x.Email_Template_Id == Email_Template_Id ))
                    {
                        db.Email_Transactions.Add(Email_TransactionsObj);
                        db.SaveChanges();
                        return true;
                    }
                    else
                    {
          
                        return false;
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                LPLogger.Error(string.Format("Error on AddEmailTransaction bookedNumberId=" + bookedNumber_Id + "======>" + ex.ToString()));

                return false;
            }
            catch (Exception ex)
            {
                LPLogger.Error(string.Format("Error on AddEmailTransaction bookedNumberId=" + bookedNumber_Id + "======>" + ex.ToString()));
                return false;
            }

        }

        public Templates GetTemplateID(int expiryDays, int VanityLevelID, string Lang)
        {
            Templates templates = new Templates();
            try
            {
                if (string.IsNullOrEmpty(Lang) || (Lang.ToLower() != "ar" && Lang.ToLower() != "en"))
                    Lang = "en";


                WF_Configurations WF_ConfigurationObj = new WF_Configurations();

                using (ReminderAlertsSchedulerEntities db = new ReminderAlertsSchedulerEntities())
                {
                    WF_ConfigurationObj =
                        db.WF_Configurations.Where
                        (x => x.WF_Days_ID == x.WF_Days.ID && x.WF_Days.Days == expiryDays
                            && x.VanityLevelID == VanityLevelID && x.Lang == Lang && x.IsEnabled)
                            .FirstOrDefault();

                    if (WF_ConfigurationObj != null)
                    {
                        templates.Email_TemplateID = WF_ConfigurationObj.Email_Template_ID;
                        templates.SMS_TemplateID = WF_ConfigurationObj.SMS_Template_ID;
                    }

                    return templates;
                }
            }
            catch (Exception ex)
            {
                LPLogger.Error(string.Format("Error on GetTemplateID expiryDays=" + expiryDays + " VanityLevelID="+VanityLevelID+"======>" + ex.ToString()));
                return templates;
            }
        }
        public int? GetDaysOfVanity(int expiryDays, int VanityLevelID, string Lang)
        {
            if (string.IsNullOrEmpty(Lang) || (Lang.ToLower() != "ar" && Lang.ToLower() != "en"))
                Lang = "en";

            int? DaysOfVanity = null;
            try
            {
                List<WF_Configurations> WF_ConfigurationList = new List<WF_Configurations>();
                int WF_ConfigurationIndex;
                using (ReminderAlertsSchedulerEntities db = new ReminderAlertsSchedulerEntities())
                {
                    var dayObj = db.WF_Days.FirstOrDefault(x => x.Days == expiryDays);
                    if (dayObj != null)
                    {
                        WF_ConfigurationList =
                            db.WF_Configurations.Where
                            (x => x.VanityLevelID == VanityLevelID && x.Lang == Lang && x.IsEnabled)
                            .OrderBy(x => x.WF_Days.Days).ToList();

                        if (WF_ConfigurationList.Count > 0)
                        {
                            WF_ConfigurationIndex = WF_ConfigurationList.FindIndex(x => x.WF_Days_ID == dayObj.ID);
                            if (WF_ConfigurationIndex > 0)
                            {
                                DaysOfVanity = WF_ConfigurationList[WF_ConfigurationIndex].WF_Days.Days - WF_ConfigurationList[WF_ConfigurationIndex - 1].WF_Days.Days;
                            }
                            else
                            {
                                DaysOfVanity = 1;
                            }
                        }

                    }
                    return DaysOfVanity;
                }

            }
            catch (Exception ex)
            {

                return DaysOfVanity;
            }
        }
    }
    public class Templates
    {
        public int? SMS_TemplateID { get; set; }
        public int? Email_TemplateID { get; set; }
    }
    public enum TransactionStatus
    {
        Waiting = 0,
        Sent = 1,
        Canceled = 2
    }
}
