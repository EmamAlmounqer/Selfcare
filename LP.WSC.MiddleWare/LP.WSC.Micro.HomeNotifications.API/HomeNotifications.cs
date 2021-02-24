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
        public GetHomeNotificationsList GetHomeNotifications(int regId, out int responseCode)
        {
            Dictionary<string, string> DActionParamsMap = new Dictionary<string, string>();
            Dictionary<string, string> Params = new Dictionary<string, string>();
            Params.Add("PlanIDs", "8,54");
            string Lang = (string)HttpClientContext.Get("Lang");
            if (Lang == "")
            {
                Lang = "en";
            }
            responseCode = 0;
            GetHomeNotificationsList HomeNotificationObj = new GetHomeNotificationsList();
            HomeNotificationObj.HomeNotifications = new List<GetHomeNotification>();

            using (WSCEntities db = new WSCEntities())
            {
                List<RegistrationHomeScreenNotification> userNotifications = db.RegistrationHomeScreenNotification.OrderByDescending(p => p.ID).Where(p => p.RegID == regId && !p.IsDissmissed.Value && p.StatusId != (int)eHomeNotificationStatusId.Invisible).ToList();
                if (userNotifications != null)
                {
                    foreach (RegistrationHomeScreenNotification userNotification in userNotifications)
                    {
                        List<GetHomeNotificationButtons> Buttons = new List<GetHomeNotificationButtons>();
                        //if (userNotification.IsActive ?? true)
                        //{
                        if (userNotification.ValidUntil > DateTime.Now && userNotification.ActiveOn <= DateTime.Now)
                        {

                            foreach (HomeScreenNotificationButton item in userNotification.HomeScreenNotificationButton)
                            {
                                if (item.ActionParamsMap.Count != 0)
                                {
                                    //DActionParamsMap = new Dictionary<string, string>() { { item.ActionParamsMap., ActionParamsMap.Value }, { ActionParamsMap.Key, ActionParamsMap.Value } };
                                    foreach (var ActionParamsMap in item.ActionParamsMap)
                                    {
                                        if (ActionParamsMap.Key.ToLower() == "amount") ActionParamsMap.Key = "amount";

                                        DActionParamsMap.Add(ActionParamsMap.Key, ActionParamsMap.Value);

                                    }


                                    Buttons.Add(new GetHomeNotificationButtons()
                                    {
                                        Action = item.Action,
                                        Screen = item.Screen,
                                        Text = item.Text,
                                        ActionParams = item.ActionParams,
                                        ActionParamsMap = DActionParamsMap

                                    });
                                    DActionParamsMap = new Dictionary<string, string>();
                                }
                            }



                        }

                        if (Lang.ToLower() == "ar")
                        {
                            HomeNotificationObj.HomeNotifications.Add(new GetHomeNotification() { Buttons = Buttons, NotificationID = userNotification.ID, OtherText = userNotification.OtherText_AR, Title = userNotification.Title_AR, IconDownloadLink = userNotification.IconDowloadLink, StartDate = userNotification.ActiveOn.ToWSCFormat(), SubTitle = userNotification.SubTitle_AR, Type = userNotification.Type, Priority = userNotification.Priority ?? 1, IsDismissible = userNotification.IsDissmissable ?? false });
                        }
                        else
                        {
                            HomeNotificationObj.HomeNotifications.Add(new GetHomeNotification() { Buttons = Buttons, NotificationID = userNotification.ID, OtherText = userNotification.OtherText, Title = userNotification.Title, IconDownloadLink = userNotification.IconDowloadLink, StartDate = userNotification.ActiveOn.ToWSCFormat(), SubTitle = userNotification.SubTitle, Type = userNotification.Type, Priority = userNotification.Priority ?? 1, IsDismissible = userNotification.IsDissmissable ?? false });
                        }
                        //}
                    }
                    //}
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