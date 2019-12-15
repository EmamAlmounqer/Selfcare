using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.HomeNotifications;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.HomeNotifications.API.Controllers
{
    [RoutePrefix("")]
    public class HomeNotificationsController : ApiControllerMaster
    {
        [Route("GetHomeNotifications")]
        [HttpGet]
        public HomeNotificationsList GetHomeNotifications()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            HomeNotificationsList returnParam = new HomeNotificationsList();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (HomeNotificationOperation opration = new HomeNotificationOperation())
                    {

                        //returnParam = new HomeNotificationsList
                        //{
                        //    HomeNotifications = new List<HomeNotification>
                        //  {
                        //      new HomeNotification
                        //      {
                        //          NotificationID=1,
                        //          Priority=1,
                        //          Type="Other messages",
                        //          Title="HELLO! WELCOME TO VIRGIN MOBILE",
                        //          SubTitle="We’re super happy you’re here. You've got a number and a plan. Now, the fun really starts!YOUR NUMBER: 058 XXX XXXXX GBX LOCAL MINSTOTAL: TOTAL PRICEDOWNLOAD THE APP <LINK>And remember, with the Virgin Mobile app you're free to change your plan whenever you like. It's that simple!Many Thanks,The Virgin Mobile Team",
                        //          OtherText="",
                        //          IconDownloadLink="https://drive.google.com/uc?id=1d8RCu5-OHxHHcIE5Xia7x-QS4DQ-q6nx&export=download",
                        //          IsDismissible=true,
                        //          StartDate = DateTime.Now.AddDays(-3).ToWSCFormat(),
                        //          Buttons = new List<HomeNotificationButtons>
                        //          {
                        //            new HomeNotificationButtons{
                        //             Text="",
                        //             Action="",
                        //             Screen=""
                        //          }
                        //          }
                        //          },

                        //          new HomeNotification
                        //          {
                        //              NotificationID = 2,
                        //              Priority = 0,
                        //              Type = "Informative messages",
                        //              Title = "Hello",
                        //              SubTitle = "",
                        //              OtherText = "To verify the email address you’d like to use with your Virgin Mobile account, just tap on the link below.",
                        //              IconDownloadLink = "https://drive.google.com/uc?id=1d8RCu5-OHxHHcIE5Xia7x-QS4DQ-q6nx&export=download",
                        //              IsDismissible = false,
                        //               StartDate = DateTime.Now.AddDays(-2).ToWSCFormat(),
                        //              Buttons = new List<HomeNotificationButtons>

                        //          {
                        //            new HomeNotificationButtons{
                        //             Text="VERIFY EMAIL",
                        //             Action="",
                        //             Screen=""
                        //                                       }
                        //             }
                        //          },
                        //           new HomeNotification
                        //           {
                        //               NotificationID = 3,
                        //               Priority = 0,
                        //               Type = "Informative messages",
                        //               Title = "Get yourself a new Virgin Mobile SIM",
                        //               SubTitle = "Hello,Looks like you haven't ordered a new Virgin Mobile SIM after deactivating your old one. To get a new SIM, just tap on the link below.",
                        //               OtherText = "",
                        //               IconDownloadLink = "https://drive.google.com/uc?id=1d8RCu5-OHxHHcIE5Xia7x-QS4DQ-q6nx&export=download",
                        //               IsDismissible = false,
                        //               StartDate = DateTime.Now.AddDays(-1).ToWSCFormat(),
                        //               Buttons = new List<HomeNotificationButtons>

                        //          {
                        //            new HomeNotificationButtons{
                        //             Text="GET SIM",
                        //             Action="",
                        //             Screen=""
                        //                                       }
                        //             }
                        //           },
                        //            new HomeNotification
                        //            {
                        //                NotificationID = 4,
                        //                Priority = 0,
                        //                Type = "Key messages",
                        //                Title = "Get yourself a new Virgin Mobile SIM",
                        //                SubTitle = "Your payment card will expire. Go to Your Wallet to update.",
                        //                OtherText = "",
                        //                IconDownloadLink = "https://drive.google.com/uc?id=1d8RCu5-OHxHHcIE5Xia7x-QS4DQ-q6nx&export=download",
                        //                IsDismissible = false,
                        //                StartDate = DateTime.Now.AddDays(-4).ToWSCFormat(),
                        //                Buttons = new List<HomeNotificationButtons>

                        //          {
                        //            new HomeNotificationButtons{
                        //             Text="UPDATE CARD",
                        //             Action="",
                        //             Screen=""
                        //                                       }
                        //             }
                        //            },
                        //          new HomeNotification
                        //          {
                        //              NotificationID = 5,
                        //              Priority = 0,
                        //              Type = "Action completed messages",
                        //              Title = "",
                        //              SubTitle = "Your transfer of xx SAR to number yyyyyyy has been completed successfully",
                        //              OtherText = "",
                        //              IconDownloadLink = "https://drive.google.com/uc?id=1d8RCu5-OHxHHcIE5Xia7x-QS4DQ-q6nx&export=download",
                        //              IsDismissible = false,
                        //              StartDate = DateTime.Now.AddDays(-2).ToWSCFormat(),
                        //              Buttons = new List<HomeNotificationButtons>

                        //          {
                        //            new HomeNotificationButtons{
                        //             Text="",
                        //             Action="",
                        //             Screen=""
                        //                                       }
                        //             }
                        //          },
                        //           new HomeNotification
                        //           {
                        //               NotificationID = 6,
                        //               Priority = 0,
                        //               Type = "Informative messages",
                        //               Title = "You've got 20 SAR left in your wallet, please confirm your payment to be able to auto top-up.",
                        //               SubTitle = "Hey! You've got SAR XX left in your wallet. Just tap the link below to be able to auto top-up amount or to add credit to your wallet.",
                        //               OtherText = "",
                        //               IconDownloadLink = "https://drive.google.com/uc?id=1d8RCu5-OHxHHcIE5Xia7x-QS4DQ-q6nx&export=download",
                        //               IsDismissible = true,
                        //               StartDate = DateTime.Now.ToWSCFormat(),
                        //               Buttons = new List<HomeNotificationButtons>

                        //          {
                        //            new HomeNotificationButtons{
                        //             Text="TOP UP NOW",
                        //             Action="",
                        //             Screen=""
                        //                                       }
                        //             }
                        //           },
                        //            new HomeNotification
                        //            {
                        //                NotificationID = 7,
                        //                Priority = 0,
                        //                Type = "Informative messages",
                        //                Title = "Your account will be frozen in 2 weeks",
                        //                SubTitle = "Your account will be frozen in 2 weeks, please make any payable activity to avoid losing your number",
                        //                OtherText = "",
                        //                IconDownloadLink = "https://drive.google.com/uc?id=1d8RCu5-OHxHHcIE5Xia7x-QS4DQ-q6nx&export=download",
                        //                IsDismissible = false,
                        //                StartDate = DateTime.Now.ToWSCFormat(),
                        //                Buttons = new List<HomeNotificationButtons>

                        //          {
                        //            new HomeNotificationButtons{
                        //             Text="",
                        //             Action="",
                        //             Screen=""
                        //                                       }
                        //             }
                        //            },



                        //          }
                        //};

                        returnParam = opration.GetHomeNotifications();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "GetHomeNotifications");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [Route("DismissNotification")]
        [HttpPost]
        public booleanResult DismissNotification(int notificationID)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "notificationID", notificationID } };
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (HomeNotificationOperation opration = new HomeNotificationOperation())
                    {

                        returnParam = opration.DismissNotification(notificationID);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "DismissNotification");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [Route("AddHomeNotification")]
        [HttpPost]
        public booleanResult AddHomeNotification(HomeNotificationRequest request)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (HomeNotificationOperation opration = new HomeNotificationOperation())
                    {

                        returnParam = opration.AddHomeNotifications(request);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "AddHomeNotification");
                        // return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.IsSuccess == true)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [Route("DismissAll")]
        [HttpPost]
        public booleanResult DismissAll()
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { };
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (HomeNotificationOperation opration = new HomeNotificationOperation())
                    {

                        returnParam = opration.DismissAll();
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "DismissNotification");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [Route("ModifyHSN")]
        [HttpPost]
        public booleanResult ModifyHSN(string Email, string MSISDN, int HSNID, int Action)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email }, { "MSISDN", MSISDN }, { "HSNID", HSNID }, { "Action", Action } };
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (HomeNotificationOperation opration = new HomeNotificationOperation())
                    {

                        returnParam = opration.ModifyHSN(Email, MSISDN, HSNID, Action);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "ModifyHSN");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
        [Route("CheckEmailVerification")]
        [HttpPost]
        public booleanResult CheckEmailVerification(string Email)
        {
            var outParam = new Dictionary<string, object>();
            var param = new Dictionary<string, object> { { "Email", Email } };
            booleanResult returnParam = new booleanResult();
            WebAPIResponse faildresponse;
            using (Audit audit = new Audit(param, () => returnParam))
            {
                try
                {
                    using (HomeNotificationOperation opration = new HomeNotificationOperation())
                    {

                        returnParam = opration.CheckEmailVerification(Email);
                        outParam.Add("returnParam", returnParam);
                        audit.NotifyOutputParameters(outParam, "", "CheckEmailVerification");
                        //return returnParam;
                    }
                }
                catch (FaultException ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);

                    returnParam.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = ex.Message;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    returnParam.Response = (new ValidationMsg())[ResponseCode.SessionTimeOut].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (UnAuthorizedException e)
                {
                    returnParam.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (LoginIdExpireException)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.Unauthorized);
                }
                catch (Exception ex)
                {
                    returnParam.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                }

                if (returnParam.Response.Code == 8)
                    return SendResponse(returnParam, HttpStatusCode.OK);
                else
                {
                    faildresponse = new WebAPIResponse();
                    faildresponse.ErrorCode = returnParam.Response.Code;
                    faildresponse.ErrorMessage = returnParam.Response.ErrorMessage;
                    SendResponse(faildresponse, HttpStatusCode.InternalServerError);
                    return returnParam;
                }
            }
        }
    }

}
