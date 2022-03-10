using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.HomeNotifications;

namespace LP.WSC.Micro.HomeNotifications.API
{
    public class HomeNotificationOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public GetHomeNotificationsList GetHomeNotifications()
        {
            GetHomeNotificationsList Result = new GetHomeNotificationsList();
            HomeNotifications HomeNotificationsObj = new HomeNotifications();
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = int.Parse(ClientContext.Instance["RegId"]);
                int responseCode = -1;
                Result = HomeNotificationsObj.GetHomeNotifications(regId, out responseCode);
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
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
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

        public booleanResult AddHomeNotifications(HomeNotificationRequest request)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.FirstOrDefault(p => p.Email == request.Email && p.IsActive);
                if (user != null /*&& db.HomeScreenNotification.Any(p => p.ID == notificationId)*/)
                {
                    //HomeScreenNotification notification = db.HomeScreenNotification.FirstOrDefault(p => p.ID == notificationId);
                    //if (notification == null)
                    //{
                    //    return false;
                    //}
                    //CommonUtilites.HomeNotificationStatusId(user.ID, /*notification.DependNotificationIDs,*/ notification.ID);
                    RegistrationHomeScreenNotification obj = new RegistrationHomeScreenNotification
                    {
                        ActiveOn = request.StartDate,
                        ValidUntil = request.StartDate.Add(request.validity),
                        IsDissmissed = false,
                        RegID = user.ID,
                        HSNID = request.HSNotificationID,
                        IconDowloadLink = request.IconDownloadLink,
                        IsDissmissable = request.IsDismissible,
                        Priority = request.Priority,
                        Title = request.Title,
                        SubTitle = request.SubTitle,
                        OtherText = request.OtherText,
                        Type = request.Type,

                        Title_AR = request.Title_AR,
                        SubTitle_AR = request.SubTitle_AR,
                        OtherText_AR = request.OtherText_AR,

                        HomeScreenNotificationButton = new List<HomeScreenNotificationButton>()

                    };
                    if (request.Buttons != null && request.Buttons.Count > 0)
                    {
                        foreach (HomeNotificationButtons button in request.Buttons)
                        {
                            HomeScreenNotificationButton dbButton = new HomeScreenNotificationButton
                            {
                                Action = button.Action,
                                RegistrationHomeScreenNotification = obj,
                                Screen = button.Screen,
                                Text = button.Text,
                                ActionParams = button.ActionParams,

                            };
                            if (button.ActionParamsMap != null && button.ActionParamsMap.Count > 0)
                            {
                                foreach (var _ActionParamsMap in button.ActionParamsMap)
                                {
                                    var ActionParrm = new DataAccess.ActionParamsMap();
                                    ActionParrm.Key = _ActionParamsMap.Key;
                                    ActionParrm.Value = _ActionParamsMap.value;

                                    dbButton.ActionParamsMap.Add(ActionParrm);

                                }
                            }
                            obj.HomeScreenNotificationButton.Add(dbButton);
                        }
                    }
                    db.RegistrationHomeScreenNotification.Add(obj);
                    db.SaveChanges();
                }
            }
            return new booleanResult
            {
                Response = new ResponseResult { Code = 0, IsSuccess = true, SuccessMessage = "Success" }
            };





        }

        public booleanResult DismissAll()
        {
            booleanResult Result = new booleanResult();
            HomeNotifications HomeNotificationsObj = new HomeNotifications();
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = int.Parse(ClientContext.Instance["RegId"]);
                if (HomeNotificationsObj.DismissAll(regId))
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

        public booleanResult ModifyHSN(string Email, string MSISDN, int HSNID, int Action)
        {

            booleanResult Result = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var Registration = db.Registration.FirstOrDefault(x => x.Email == Email && x.IsActive);
                if (Registration != null)
                {
                    var RHSN = db.RegistrationHomeScreenNotification.FirstOrDefault(x => x.RegID == Registration.ID && x.HSNID == HSNID);
                    if (RHSN != null)
                    {
                        if (Action == (int)eHSNModificationAction.Cancel)
                        {
                            db.RegistrationHomeScreenNotification.Where(x => x.RegID == Registration.ID && x.HSNID == HSNID).ToList().ForEach(a => a.IsDissmissed = true);
                            db.SaveChanges();
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.NoNotificationForThisAccount].Result;
                    return Result;
                }


                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;

            }
        }

        public booleanResult CheckEmailVerification(string Email)
        {

            booleanResult Result = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var Registration = db.Registration.FirstOrDefault(x => x.Email == Email);
                if (Registration != null)
                {
                    if (Registration.IsEmailValidated)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        Result.Response.IsSuccess = true;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.EmailNotVerifyed].Result;
                        HttpClientContext.Add("uniqueDeviceId", Email);
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                    return Result;
                }

                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;

            }
        }

         public booleanResult InvalidateEmail(string Email)
        {

            booleanResult Result = new booleanResult();

            using (WSCEntities db = new WSCEntities())
            {
                var Registration = db.Registration.FirstOrDefault(x => x.Email == Email);
                if (Registration != null)
                {
                    if (Registration.IsEmailValidated)
                    {
                        Registration.IsEmailValidated = false;
                        db.SaveChanges();
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        Result.Response.IsSuccess = true;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.EmailNotVerifyed].Result;
                        HttpClientContext.Add("uniqueDeviceId", Email);
                        return Result;
                    }

                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                    return Result;
                }

                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;

            }
        }
    }
}