using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.HomeNotifications;

namespace LP.WSC.Micro.HomeNotifications
{
    public class HomeNotificationOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public HomeNotificationsList GetHomeNotifications()
        {
            HomeNotificationsList Result = new HomeNotificationsList();
            HomeNotifications HomeNotificationsObj = new HomeNotifications();
            string Email = string.Empty;
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = int.Parse(ClientContext.Instance["RegId"]);
                int responseCode = -1;
                Result = HomeNotificationsObj.GetHomeNotifications(regId,out responseCode);
                if (responseCode == 0)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                if (responseCode == 1)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoNotificationForThisAccount].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Result;
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public booleanResult DismissNotification(int notificationID)
        {
            booleanResult Result = new booleanResult();
            HomeNotifications HomeNotificationsObj = new HomeNotifications();
            string Email = string.Empty;
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = int.Parse(ClientContext.Instance["RegId"]);


                if (HomeNotificationsObj.DismissNotification(notificationID, regId))
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return Result;
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }


    }
}