using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.HomeNotifications;
using System.Configuration;
using LP.WSC.Core.POPlanServices;

namespace LP.WSC.Micro.HomeNotifications.API
{
    public class HomeNotificationOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string OTPExpiryInMin = System.Configuration.ConfigurationManager.AppSettings["OTPExpiryInMin"];
        private string TestOTP = System.Configuration.ConfigurationManager.AppSettings["TestOTP"];
        private static bool AllowTestEnviromentOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentOTP"]);
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");

        private static int PausePlanProccessID = Convert.ToInt16(ConfigurationManager.AppSettings["PausePlanProccessID"] ?? "26");
        private static int PausePlanServiceID = Convert.ToInt16(ConfigurationManager.AppSettings["PausePlanServiceID"] ?? "449");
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

        public booleanResult PushOTP(string MSISDN, int MonitoredProcessID, string ServicesIDs, bool AutoRenew)
        {

            booleanResult Result = new booleanResult();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                int regID = Convert.ToInt32(ClientContext.Instance["RegId"]);
                using (WSCEntities db = new WSCEntities())
                {
                    var MonitoredProcess = db.OTPMonitoredProcess.FirstOrDefault(x => x.ID == MonitoredProcessID);
                    if (MonitoredProcess == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidReasonId].Result;
                        return Result;

                    }


                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    NotificationEngine notification = new NotificationEngine();
                    var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3);
                    string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
                    string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
                    string subscriptionType = NotificationBrandVirgin;
                    string Brand = "Virgin";
                    if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                        Brand = HttpClientContext.Get("Virgin-Brand");

                    #region subscriptionType
                    if (oBooked_Numbers != null)
                    {
                        string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(oBooked_Numbers.BookedNumber, out subscriptionType);
                        if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                        {
                            List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();
                            if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                            {
                                subscriptionType = NotificationBrandFriendi;
                            }
                            else
                            {
                                subscriptionType = NotificationBrandVirgin;
                            }
                        }
                    }
                    else
                        subscriptionType = Brand;

                    #endregion
                    string verficationCode = string.Empty;
                    if (MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ActivationOTP || oBooked_Numbers == null || (oBooked_Numbers != null && Brand.ToLower() == "friendi" && MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.login))
                    {
                        VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1);
                        if (ExistVerification != null)
                        {
                            //if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                            //{
                            //    Result.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            //    return Result;
                            //}
                            //ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                            //if (ExistVerification.RetryCount > RetryRequestOTPCount)
                            //{
                            //    ExistVerification.RetryCount = 1;
                            //}
                            //ExistVerification.LastRetryDatetime = DateTime.Now;
                            verficationCode = ExistVerification.Code;
                            db.SaveChanges();

                        }

                        else
                        {
                            //int retryCount = 1;
                            //VerificationOTP oldVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);
                            //if (oldVerification != null)
                            //{
                            //    if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                            //    {
                            //        Result.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            //        return Result;
                            //    }
                            //    retryCount = (oldVerification.RetryCount ?? 1) + 1;
                            //    if (retryCount > RetryRequestOTPCount)
                            //    {
                            //        retryCount = 1;
                            //    }
                            //}

                            verficationCode = CommonUtilites.GeneratePin();
                            //ADD RECORD TO VERFICATION TABLE
                            VerificationOTP verficationOTPTbl = (new VerificationOTP
                            {
                                MSISDN = MSISDN,
                                Code = verficationCode,
                                CodeDateTime = DateTime.Now,
                                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(OTPExpiryInMin)),
                                Status = 1
                                //RetryCount = retryCount,
                                //LastRetryDatetime = DateTime.Now

                            });
                            db.VerificationOTP.Add(verficationOTPTbl);
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == oBooked_Numbers.RegId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == MonitoredProcessID);
                        if (ExistVerification != null)
                        {
                            //if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                            //{
                            //    Result.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            //    return Result;
                            //}
                            //ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                            //if (ExistVerification.RetryCount > RetryRequestOTPCount)
                            //{
                            //    ExistVerification.RetryCount = 1;
                            //}
                            //ExistVerification.LastRetryDatetime = DateTime.Now;
                            verficationCode = ExistVerification.Code;
                            db.SaveChanges();

                        }
                        else
                        {
                            //int retryCount = 1;
                            //Verification oldVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == oBooked_Numbers.RegId && p.Status == 1 && p.MonitoredProcessID == MonitoredProcessID);
                            //if (oldVerification != null)
                            //{
                            //    if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                            //    {
                            //        Result.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                            //        return Result;
                            //    }
                            //    retryCount = (oldVerification.RetryCount ?? 1) + 1;
                            //    if (retryCount > RetryRequestOTPCount)
                            //    {
                            //        retryCount = 1;
                            //    }
                            //}
                            verficationCode = CommonUtilites.GeneratePin();
                            Verification verficationTbl = (new Verification
                            {
                                RegID = oBooked_Numbers.RegId,
                                Code = verficationCode,
                                CodeDateTime = DateTime.Now,
                                MonitoredProcessID = MonitoredProcess.ID,
                                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(OTPExpiryInMin)),
                                Status = 1
                                //RetryCount = retryCount,
                                //LastRetryDatetime = DateTime.Now

                            });
                            db.Verification.Add(verficationTbl);
                            db.SaveChanges();
                        }
                    }

                    List<EventParam> parameterList = new List<EventParam>
                                            {
                                                new EventParam() { Name = "Lang", Value = !string.IsNullOrEmpty(HttpClientContext.Get("Lang")) ? HttpClientContext.Get("Lang") : "en"},
                                                new EventParam() { Name = "ExpiryInMin", Value =OTPExpiryInMin},
                                                new EventParam() { Name = "Code", Value =verficationCode},
                                            };


                    if (!string.IsNullOrEmpty(ServicesIDs))
                    {

                        using (POPlanServices client = new POPlanServices())
                        {
                            ResultCode ResultCode2;
                            List<int> ListIDs = ServicesIDs.ToIntegerList();
                            if (MonitoredProcess.ValidateSubscription)
                            {
                                ResultCode resultCode1;
                                //CustomerSubscriptionInfo _customerSubscriptionInfo = new CustomerSubscriptionInfo();
                                //List<LP.WSC.Core.POPlanServices.CustomerService> ListOfCustomerServices = new List<LP.WSC.Core.POPlanServices.CustomerService>();
                                //_customerSubscriptionInfo = client.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                                //ListOfCustomerServices = _customerSubscriptionInfo.CustomerServices.Where(x => ListIDs.Contains(x.CurrentServiceID)).ToList<CustomerService>();

                                if (!client.CheckSubscriptionThresholdEligibility(MSISDN, ListIDs, out resultCode1))
                                {
                                    Result.Response = (new ValidationMsg())[ResponseCode.CustomerPlanHasActivePlan].Result;
                                    return Result;
                                }
                            }
                            decimal Price = 0;

                            var AvailableService = client.GetServices(new ServiceRequest { ServiceIds = ListIDs, ProductCode = 0 }, out ResultCode2);
                            string Services = "";

                            int Validity = 0;
                            foreach (var item in AvailableService)
                            {
                                if (item.ChargingType != eServiceChargingType.PAYG)
                                {
                                    Services = !string.IsNullOrEmpty(item.NotificationName) ? item.NotificationName + "," + Services : item.Name + "," + Services;
                                    Price = Price + item.Cost;
                                    if (item.AccurateDurationInDays > Validity)
                                        Validity = Convert.ToInt16(item.AccurateDurationInDays);
                                }
                            }
                            if (ListIDs.Count > 1 && MonitoredProcessID != PausePlanProccessID)
                            {
                                ResultCode resultCode3;
                                var planPrice = client.GetPackagePrice(new SubscribeRequest { ServiceIds = ListIDs, CustomerInfo = new SRECustomerInfo { ProductCode = client.GetProductCode((int)oBooked_Numbers.RegId) } }, true, out resultCode3);
                                Price = planPrice.NetCost;
                            }
                            if (MonitoredProcessID == PausePlanProccessID)
                            {
                                var PausePlanService = client.GetServices(new ServiceRequest { ServiceIds = new List<int> { PausePlanServiceID }, ProductCode = 0 }, out ResultCode2);
                                Price = PausePlanService.FirstOrDefault().Cost;
                            }
                            if (AvailableService != null && AvailableService.Count > 0)
                            {
                                parameterList.Add(new EventParam() { Name = "Services", Value = Services.TrimEnd(',') });
                                parameterList.Add(new EventParam() { Name = "Price", Value = Price.ToString() });
                                parameterList.Add(new EventParam() { Name = "Validity", Value = Validity.ToString() });
                                parameterList.Add(new EventParam() { Name = "AutoRenew", Value = AutoRenew.ToString() });
                            }
                        }
                    }

                    notification.CallNotification(MonitoredProcess.ProcessDescription + "/OTP", MSISDN, new PostEventData() { EventParam = parameterList }, "8", subscriptionType, "").GetAwaiter().GetResult();
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }

            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
        }

        public booleanResult VerifyOTP(string MSISDN, int MonitoredProcessID, string OTP)
        {
            booleanResult Results = new booleanResult();
            WSCEntities db = new WSCEntities();
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            string Brand = string.Empty;
            if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                Brand = HttpClientContext.Get("Virgin-Brand");
            else
                Brand = "Virgin";
            var oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == 3);
            if (oBooked_Numbers == null || MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ActivationOTP || (oBooked_Numbers != null && Brand.ToLower() == "friendi" && MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.login))
            {
                VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Code == OTP && p.Status == 1);
                if (ExistVerification != null || OTP == TestOTP)
                {
                    if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now)
                    {
                        ExistVerification.Status = MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.RegisterToSC ? 1 : 0;
                        ExistVerification.UpdateTime = DateTime.Now;
                        db.SaveChanges();
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else if (AllowTestEnviromentOTP && OTP == TestOTP)
                    {
                        VerificationOTP TestVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);
                        if (TestVerification != null && TestVerification.ExpiryDate > DateTime.Now)
                        {
                            TestVerification.Status = 0;
                            TestVerification.UpdateTime = DateTime.Now;
                            db.SaveChanges();
                        }
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        return Results;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                    return Results;
                }
            }
            else
            {
                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == oBooked_Numbers.RegId && p.Status == 1 && p.Code == OTP && p.MonitoredProcessID == MonitoredProcessID);
                if (ExistVerification != null || (AllowTestEnviromentOTP && OTP == TestOTP))
                {
                    if (ExistVerification != null && ExistVerification.ExpiryDate > DateTime.Now)
                    {
                        ExistVerification.Status = 0;
                        ExistVerification.UpdateTime = DateTime.Now;
                        db.SaveChanges();
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else if (AllowTestEnviromentOTP && OTP == TestOTP)
                    {
                        Verification TestVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == oBooked_Numbers.RegId && p.Status == 1 && p.Code == OTP && p.MonitoredProcessID == MonitoredProcessID);
                        if (TestVerification != null && TestVerification.ExpiryDate > DateTime.Now)
                        {
                            TestVerification.Status = 0;
                            TestVerification.UpdateTime = DateTime.Now;
                            db.SaveChanges();
                        }
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        return Results;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                    return Results;
                }
            }
        }
    }
}