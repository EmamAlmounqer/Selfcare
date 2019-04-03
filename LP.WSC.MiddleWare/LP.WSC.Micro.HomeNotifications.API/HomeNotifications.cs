using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.HomeNotifications;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;

namespace LP.WSC.Micro.HomeNotifications.API
{
    public class HomeNotifications
    {

        /// <summary>
        /// Get Home Notifications
        /// </summary>
        /// <param name="regId"></param>
        /// <param name="responseCode"></param>
        /// <returns></returns>
        public HomeNotificationsList GetHomeNotifications(int regId, out int responseCode)
        {

            string Lang = (string)HttpClientContext.Get("Lang");
            if (Lang == "")
            {
                Lang = "en";
            }
            responseCode = 0;
            HomeNotificationsList HomeNotificationObj = new HomeNotificationsList();
            HomeNotificationObj.HomeNotifications = new List<HomeNotification>();

            using (WSCEntities db = new WSCEntities())
            {
                List<RegistrationHomeScreenNotification> userNotifications = db.RegistrationHomeScreenNotification.OrderByDescending(p => p.ID).Where(p => p.RegID == regId && !p.IsDissmissed.Value && p.StatusId != (int)eHomeNotificationStatusId.Invisible).ToList();
                if (userNotifications != null)
                {
                    foreach (RegistrationHomeScreenNotification userNotification in userNotifications)
                    {
                        List<HomeNotificationButtons> Buttons = new List<HomeNotificationButtons>();
                        //if (userNotification.IsActive ?? true)
                        //{
                        if (userNotification.ValidUntil > DateTime.Now && userNotification.ActiveOn <= DateTime.Now)
                        {
                            foreach (HomeScreenNotificationButton item in userNotification.HomeScreenNotificationButton)
                            {
                                Buttons.Add(new HomeNotificationButtons() { Action = item.Action, Screen = item.Screen, Text = item.Text });
                            }
                            //if (userNotification.HSNID == (int)eHomeNotification.IDAboutToExpire || userNotification.HSNID == (int)eHomeNotification.IdExpired)// || userNotification.HSNID == (int)eHomeNotification.CC_About_To_Expire)
                            //{
                            //    string NotificationText = string.Empty;
                            //    if ((userNotification.ValidUntil - DateTime.Now).Value.Days == 0 && userNotification.HSNID == (int)eHomeNotification.IDAboutToExpire)
                            //    {
                            //        NotificationText = db.HomeScreenNotification.FirstOrDefault(p => p.ID == (int)eHomeNotification.OneDayForExpiry).TextEn;
                            //    }
                            //    else if ((userNotification.ValidUntil - DateTime.Now).Value.Days == 0 && userNotification.HSNID == (int)eHomeNotification.IdExpired)
                            //    {
                            //        NotificationText = db.HomeScreenNotification.FirstOrDefault(p => p.ID == (int)eHomeNotification.OneDayForSuspension).TextEn;
                            //    }
                            //    else
                            //    {
                            //        NotificationText = string.Format(userNotification.HomeScreenNotification.TextEn, (userNotification.ValidUntil - DateTime.Now).Value.Days);
                            //    }
                            //    HomeNotificationObj.HomeNotifications.Add(new HomeNotification()
                            //    {
                            //        Buttons = Buttons,
                            //        NotificationID = userNotification.ID,
                            //        Text = NotificationText,
                            //        Type = userNotification.HomeScreenNotification.Type,
                            //        Presentation = new PresentationType() { Category = userNotification.HomeScreenNotification.Category, TemplateID = userNotification.HomeScreenNotification.TemplateID },
                            //        Priority = userNotification.HomeScreenNotification.Priority ?? 1
                            //    });
                            //}
                            //else
                            //{
                            if (Lang.ToLower() == "ar")
                            {
                                HomeNotificationObj.HomeNotifications.Add(new HomeNotification() { Buttons = Buttons, NotificationID = userNotification.ID, OtherText = userNotification.OtherText_AR, Title = userNotification.Title_AR, IconDownloadLink = userNotification.IconDowloadLink, StartDate = userNotification.ActiveOn.ToWSCFormat(), SubTitle = userNotification.SubTitle_AR, Type = userNotification.Type, Priority = userNotification.Priority ?? 1, IsDismissible = userNotification.IsDissmissable ?? false });
                            }
                            else
                            {
                                HomeNotificationObj.HomeNotifications.Add(new HomeNotification() { Buttons = Buttons, NotificationID = userNotification.ID, OtherText = userNotification.OtherText, Title = userNotification.Title, IconDownloadLink = userNotification.IconDowloadLink, StartDate = userNotification.ActiveOn.ToWSCFormat(), SubTitle = userNotification.SubTitle, Type = userNotification.Type, Priority = userNotification.Priority ?? 1, IsDismissible = userNotification.IsDissmissable ?? false });
                            }
                            //}
                        }
                        //}
                    }
                }
                else
                {
                    responseCode = 1;//no notification
                }
                if (HomeNotificationObj.HomeNotifications.Count == 0)
                {
                    responseCode = 1;//no notification
                }
                return HomeNotificationObj;
            }
        }
        /// <summary>
        /// Dismiss Notification
        /// </summary>
        /// <param name="notificationID"></param>
        /// <param name="regId"></param>
        /// <returns></returns>
        public bool DismissNotification(int notificationID, int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                RegistrationHomeScreenNotification userNotification = db.RegistrationHomeScreenNotification.OrderByDescending(p => p.ID).FirstOrDefault(p => p.RegID == regId && p.ID == notificationID);
                if (userNotification != null /*&& userNotification.HomeScreenNotification != null*/)
                {
                    userNotification.IsDissmissed = true;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
        }

        public bool DismissAll(int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                List<RegistrationHomeScreenNotification> userNotification = db.RegistrationHomeScreenNotification.Where(p => p.RegID == regId && p.IsDissmissed == false).ToList();
                if (userNotification != null /*&& userNotification.HomeScreenNotification != null*/)
                {
                    foreach (RegistrationHomeScreenNotification _userNotification in userNotification)
                    {
                        _userNotification.IsDissmissed = true;
                        db.SaveChanges();
                    }
                    return true;
                }
                return false;
            }
        }


    }
}