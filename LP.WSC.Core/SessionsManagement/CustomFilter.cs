using LP.WSC.Core.General;
using LP.WSC.Core.NotificationContract;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Filters;
using System.Web.Routing;
using System.Web.Script.Serialization;
using static LP.WSC.Core.General.ApiConstants;

namespace LP.WSC.Core.SessionsManagement
{
    public class CustomFilter : ActionFilterAttribute
    {

        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://nobill-seta.apps.vmmea.local";
        private string SendNotificationByApiNameUrl = System.Configuration.ConfigurationManager.AppSettings["SendNotificationByApiNameUrl"] ?? "api/v1/nobill-service/sendNotificationByApiName";
        public string NotificationAuthorization = System.Configuration.ConfigurationManager.AppSettings["NotificationAuthorization"];
        public string NotificationUser = System.Configuration.ConfigurationManager.AppSettings["NotificationUser"];
        public string NotificationPassword = System.Configuration.ConfigurationManager.AppSettings["NotificationPassword"];
        private string NotificationAPIs = System.Configuration.ConfigurationManager.AppSettings["NotificationAPIs"] ?? "OnlineOneOffConfirmation,ResetPasswordOTP,Reservation,Set,CommitReservation,commitReservation,ResetPasswordEmail,Register,Change,SaveSelectedPreDefinedBundle,GetAvailableNumbers,SaveSelectedPreDefinedBundle,SaveSelectedPlans,RegisterCCWVerifyPayFort,UpdateSavedMNP,ScheduleAccountTermination,Request,MSISDN,ResetPasswordOTP,HandleSRETrigger,ValidateVerificationCode,SendOTP,MSISDNWithOTP,Cancel,DeliverSIMNow,RequestTopUP,LostSim,DeactivateSIM,PDF,RechargeFromOtherCard,RechargeOnlinePayment,RandomConfirmation,Verification,RechargeByVoucher,PAYGData,RegisterByMSISDN,OTP,FlowStatusFlag,Redeem,CheckEmailVerification,AutomaticRechargefromCardForFailedRenewal,Recharge,RechargeUsingDebitCardWeb,ConfirmRechargeUsingDebitCardWeb,SendOTP,SendActivationOTP";
        private string NotificationSystem = System.Configuration.ConfigurationManager.AppSettings["NotificationSystem"] ?? "selfcare";



        public string UpdateCustomerPreferencesUrl = System.Configuration.ConfigurationManager.AppSettings["UpdateCustomerPreferencesUrl"];

        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
        private string NotificationBrandKey = ConfigurationManager.AppSettings["NotificationBrandKey"] ?? "Tenant";
        private string NotificationSystemKey = ConfigurationManager.AppSettings["NotificationSystemKey"] ?? "System";

        private string NotificationProductCodeKey = ConfigurationManager.AppSettings["NotificationProductCodeKey"] ?? "ProductCode";
        private string NotificationProductCode = ConfigurationManager.AppSettings["NotificationProductCode"] ?? "1";
        public override void OnActionExecuting(System.Web.Http.Controllers.HttpActionContext filterContext)
        {
            CallContext.FreeNamedDataSlot("APISessionId");
            CallContext.FreeNamedDataSlot("IsSuccess");
            CallContext.FreeNamedDataSlot("MethodName");
            CallContext.FreeNamedDataSlot("SecTokn");
            CallContext.FreeNamedDataSlot("ChannelID");
            CallContext.FreeNamedDataSlot("UserIP");
            CallContext.FreeNamedDataSlot("AppVersion");
            CallContext.FreeNamedDataSlot("LoginId");

            //var queryParameters = filterContext.Request.GetQueryNameValuePairs().ToDictionary(x => x.Key, x => x.Value);
            //for (int i = 0; i < queryParameters.Count; i++)
            //{
            //    if (queryParameters.ContainsKey("MSISDN") || queryParameters.ContainsKey("LOGINID"))
            //    {
            //        if (string.IsNullOrWhiteSpace((inputs[i] as string)))
            //            continue;
            //        else
            //        {
            //            if ((inputs[i] as string).StartsWith("0"))
            //                inputs[i] = inputs[i].ToString().Substring(1, inputs[i].ToString().Length - 1);
            //        }
            //    }
            //}

            #region for rest service

            //by Adham to get the IP Address when needed 
            //var IPAddress = ((HttpContextWrapper)filterContext.Request.Properties["MS_HttpContext"]).Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            //if (!string.IsNullOrEmpty(IPAddress))
            //{
            //    string[] ipRange = IPAddress.Split(',');
            //    IPAddress = ipRange[ipRange.Length - 1];
            //}
            //else
            //{
            //    IPAddress = ((HttpContextWrapper)filterContext.Request.Properties["MS_HttpContext"]).Request.ServerVariables["REMOTE_ADDR"];
            //}

            VMKSAAuthentication auth = new VMKSAAuthentication();
            var MethodName = filterContext.Request.RequestUri.Segments[filterContext.Request.RequestUri.Segments.Length - 1]; //WebOperationContext.Current.IncomingRequest.UriTemplateMatch.RelativePathSegments[0];

            if (MethodName.ToLower() == "help")
                return;

            if (MethodName.ToLower() != "StartNewSession" && filterContext.Request.Headers.Contains(ApiConstants.Headers.SessionId))
            {
                if (!string.IsNullOrEmpty(HttpClientContext.Get("APISessionId")))
                {
                    //    HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                }
            }
            else
            {
                if (MethodName.ToLower() == "StartNewSession")
                {
                    if (string.IsNullOrEmpty(HttpClientContext.Get("APISessionId")))
                    {
                        if (string.IsNullOrWhiteSpace(filterContext.Request.Headers
                            .FirstOrDefault(z => z.Key == ApiConstants.Headers.SessionId).Value
                            .FirstOrDefault()?.ToString()))
                        {
                            HttpClientContext.Add("APISessionId", Guid.NewGuid().ToString());
                        }
                        else
                            HttpClientContext.Add("APISessionId", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Sessionid").Value.FirstOrDefault()?.ToString());
                        ClientContext.APISessionId(HttpClientContext.Get("APISessionId").ToString());
                    }
                }

                //if (filterContext.Request.Headers.Contains("Content-Type"))
                //    if (filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Content-Type").Value.ToString().ToUpper().Contains("XML"))
                //    {
                //        ClientContext.ContantType(ContantType.);
                //    }
                //    else
                //    {

                ClientContext.ContantType(ContantType.Json);
                //}

                //WebOperationContext context = WebOperationContext.Current;
                //if (context != null)
                //{
                //if (context.IncomingRequest.Headers["SessionId"] != null)
                //{
                //    ClientContext.APISessionId(context.IncomingRequest.Headers["SessionId"]);
                //}

                string userAgentInfo = string.Empty;
                try
                {
                    userAgentInfo = filterContext.Request.Headers
                        .FirstOrDefault(z => z.Key == ApiConstants.Headers.UserAgent).Value
                        .FirstOrDefault()?.ToString();
                }
                catch
                {
                }
                if (!string.IsNullOrEmpty(userAgentInfo))
                    ClientContext.OSVersion(userAgentInfo);

                //    }
            }

            #endregion for rest service


            //ParameterInspection parameterInspection = new ParameterInspection(null, null);
            BeforeCall(MethodName, null, filterContext);
            return;
        }

        public override void OnActionExecuted(HttpActionExecutedContext filterContext)
        {

            var MethodName = filterContext.Request.RequestUri.Segments[filterContext.Request.RequestUri.Segments.Length - 1];
            var ControllerName = string.Empty;
            try
            {
                ControllerName = filterContext.Request.RequestUri.Segments[filterContext.Request.RequestUri.Segments.Length - 3];
            }
            catch
            { }

            AfterCall(MethodName, ControllerName);




            //ClientContext.ClearSession(HttpClientContext.Get("APISessionId")?.ToString());
            //CallContext.FreeNamedDataSlot("apisessionid");
            //CallContext.FreeNamedDataSlot("IsSuccess");
            //CallContext.FreeNamedDataSlot("MethodName");
            //CallContext.FreeNamedDataSlot("SecTokn");
            //CallContext.FreeNamedDataSlot("ChannelID");
            //CallContext.FreeNamedDataSlot("UserIP");
            //CallContext.FreeNamedDataSlot("AppVersion");
        }

        //public override void OnResultExecuting(HttpActionExecutedContext filterContext)
        //{
        //    Log("OnResultExecuting", filterContext.RouteData);
        //}

        //public override void OnResultExecuted(HttpActionExecutedContext filterContext)
        //{
        //    Log("OnResultExecuted", filterContext.RouteData);
        //}

        public object BeforeCall(string operationName, object[] inputs, System.Web.Http.Controllers.HttpActionContext filterContext)
        {
            if (operationName == null)
                return null;

            var MethodName = operationName;

            VMKSAAuthentication auth = null;

            HttpClientContext.Add("MethodName", MethodName);

            if (MethodName == "ClientCallBackPACI")
            {
                return new object();
            }

            HttpClientContext.Add("SCModule", filterContext.Request.RequestUri.Segments[1].Split('/')[0]);

            if (!filterContext.Request.Headers.Contains(ApiConstants.Headers.SecToken))
            {

                HttpClientContext.Add("APISessionId", "Unauthorized");
                return new object();


            }
            else
            {
                HttpClientContext.Add(ApiConstants.Headers.SecToken, filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Sectokn").Value.FirstOrDefault());
            }

            if (filterContext.Request.Headers.Contains(ApiConstants.Headers.VirginDeviceId))
            {
                HttpClientContext.Add("Virgin-Device-Id", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Virgin-Device-Id").Value.FirstOrDefault());
            }



            if (filterContext.Request.Headers.Contains(ApiConstants.Headers.Language))
            {
                HttpClientContext.Add("Lang", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Lang").Value.FirstOrDefault());
            }

            //if (filterContext.Request.Headers.Contains("Virgin-Device-Id") && filterContext.Request.Headers.Contains("Lang"))
            //{
            //    NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
            //    UpdateCustomerPreferences.UpdateCustomerPreferences(new Core.NotificationIntegration.NotificationContract.UpdateCustomerPreferencesRequest()
            //    {
            //        Lang = HttpClientContext.Get("Lang"),
            //        DeviceId = new List<string>() { (string)HttpClientContext.Get("Virgin-Device-Id") },

            //        OperationType = "UPDATELANG",
            //        WaitResponse = false


            //    }
            //    );

            //}



            string channel = filterContext.Request.Headers.FirstOrDefault(z => z.Key == ApiConstants.Headers.ChannelId).Value?.FirstOrDefault();

            if (!filterContext.Request.Headers.Contains(ApiConstants.Headers.ChannelId) || !(channel.Trim().ToLower() == "ios" || channel.Trim().ToLower() == "android" || channel.Trim().ToLower() == "web"))
            {
                HttpClientContext.Add("ChannelID", "Web");
                //ClientContext.InvokedMethodName(operationName);
                //return new object();
            }
            else
            {
                HttpClientContext.Add("ChannelID", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Channelid").Value.FirstOrDefault());/* WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/
            }

            if (((MethodName.ToLower() == "addhomenotification" || MethodName.ToLower() == "checkemailverification" || MethodName.ToLower() == "invalidateemail") && HttpClientContext.Get("Virgin-Device-Id") != "NotificationEngine"))
            {
                HttpClientContext.Add("APISessionId", "Unauthorized");
            }

            if (MethodName.ToLower() == "connect" || ((MethodName.ToLower() == "addhomenotification" || MethodName.ToLower() == "checkemailverification" || MethodName.ToLower() == "invalidateemail") && HttpClientContext.Get("Virgin-Device-Id") == "NotificationEngine"))
            {
                //HttpClientContext.Add("APISessionId", string.Format("{0}({1})", Guid.NewGuid().ToString(), "connect"));

                //ClientContext.APISessionId(HttpClientContext.Get("APISessionId").ToString());
                //ClientContext.Instance = new APISession();
                //ClientContext.Instance.SetWSCSession(new DicCollection());
                //ClientContext.InvokedMethodName(operationName);
                return new object();
            }
            if (!filterContext.Request.Headers.Contains("Userip"))
            {

                HttpClientContext.Add("UserIP", "Unauthorized");
                ClientContext.InvokedMethodName(operationName);
                return new object();

            }
            else
            {
                HttpClientContext.Add("UserIP", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Userip").Value.FirstOrDefault());
            }


            if (filterContext.Request.Headers.Contains(ApiConstants.Headers.AppVersion))
            {
                HttpClientContext.Add("AppVersion", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Appversion").Value.FirstOrDefault());
            }



            if (!filterContext.Request.Headers.Contains(ApiConstants.Headers.LoginId))
            {
                if (MethodName.ToLower() != "getplansandpricingtable" && MethodName.ToLower() != "senddirectlink" && MethodName.ToLower() != "automaticrechargefromcard" && MethodName.ToLower() != "rechargefromothercard" && MethodName.ToLower() != "automaticrechargefromcardforfailedrenewal")
                    HttpClientContext.Add("APISessionId", "Unauthorized");
                return new object();

            }
            else
            {
                HttpClientContext.Add("LoginId", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Loginid").Value.FirstOrDefault());

                var LoginID = filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Loginid").Value.FirstOrDefault();

                auth = VMKSAAuthentication.DecryptToken(LoginID);
                if (auth == null)
                {
                    HttpClientContext.Add("APISessionId", "Unauthorized");
                    return new object();
                }
                DateTime authExpireTime;
                authExpireTime = DateTime.ParseExact(auth.ExpiryTime, "MM/dd/yyyy HH:mm:ss", null);
                //DateTime.TryParseExact(auth.ExpiryTime, "MM/dd/yyyy HH:mm:ss", null,
                //                   DateTimeStyles.None, out authExpireTime);
                //   DateTime authExpireTime = Convert.ToDateTime();
                if (authExpireTime <= DateTime.Now)
                {
                    HttpClientContext.Add("APISessionId", "LoginIdExpire");
                    return new object();
                }
                //if (auth.IpAddress != GetIpAddress())
                //{
                //    HttpClientContext.Add("APISessionId", "LoginIDNotBelog");
                //    return new object();
                //}
                if (auth.ChannelToken != HttpClientContext.Get("SecTokn").ToString())
                {
                    HttpClientContext.Add("APISessionId", "Unauthorized");
                    return new object();
                }
            }

            
            if (filterContext.Request.Headers.Contains(ApiConstants.Headers.SessionId) && MethodName.ToLower() != "login")
            {
                HttpClientContext.Add("APISessionId", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Sessionid").Value.FirstOrDefault());


                ClientContext.APISessionId(filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Sessionid").Value.FirstOrDefault());

                //WebOperationContext context = WebOperationContext.Current;
                //if (context != null)
                //{
                string userAgentInfo = filterContext.Request.Headers.FirstOrDefault(z => z.Key == "User-Agent").Value.FirstOrDefault();
                if (userAgentInfo != null)
                    ClientContext.OSVersion(userAgentInfo);
                //}
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);



            }
            else if (MethodName.ToLower() == "login" || MethodName.ToLower() == "sociallogin" || MethodName.ToLower() == "sendresetpasswordemail" || MethodName.ToLower() == "loginbydeviceid" || MethodName.ToLower() == "deviceid" || MethodName.ToLower() == "validatemsisdn" || MethodName.ToLower() == "onlineoneoff" || MethodName.ToLower() == "onlineoneoffconfirmation" || MethodName.ToLower() == "checkcustomerwithotp" || MethodName.ToLower() == "verifyotp" || MethodName.ToLower() == "submitticket" || MethodName.ToLower() == "getcategoires" || MethodName.ToLower() == "deactivationrequestotpforweb" || MethodName.ToLower() == "PendingInvoiceDetails"|| MethodName.ToLower() == "InvoicesList".ToLower() || MethodName.ToLower() == "LastInvoiceUsage".ToLower() || MethodName.ToLower() == "OnlineBillPaymentApplePayForWeb".ToLower() || MethodName.ToLower() == "OnlineBillPaymentForWeb".ToLower() || MethodName.ToLower() == "BillPaymentConfirmationForWeb".ToLower() ||   MethodName.ToLower() == "SuspendReasons".ToLower() ||   MethodName.ToLower() == "checkMSISDNType".ToLower() ||   MethodName.ToLower() == "UpgradePlanDetails".ToLower() ||   MethodName.ToLower() == "PostPaidTerminationTicket".ToLower() || MethodName.ToLower() == "CountriesRates".ToLower())
            {
                if (string.IsNullOrEmpty(HttpClientContext.Get("APISessionId")))
                    HttpClientContext.Add("APISessionId", Guid.NewGuid().ToString());
                ClientContext.APISessionId(HttpClientContext.Get("APISessionId").ToString());
                ClientContext.Instance = new APISession();
                ClientContext.Instance.SetWSCSession(new DicCollection());
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);
            }

            if (!string.IsNullOrEmpty(HttpClientContext.Get("APISessionId")) && !(MethodName.ToLower() == "login" || MethodName.ToLower() == "sociallogin" || MethodName.ToLower() == "sendresetpasswordemail" || MethodName.ToLower() == "checkemail"))
            {
                if (!SecurityManagement.DeviceWithSessionBinding.CheckDeviceWithSessionBinding(HttpClientContext.Get("APISessionId").ToString(), (string)HttpClientContext.Get("Virgin-Device-Id")))
                {
                    UnAuthorizedException s1 = new UnAuthorizedException(ResponseCode.Invalidinput_value);
                    HttpClientContext.Add("APISessionId", "devicewithsessionnotbinding");
                }
            }

            if (filterContext.Request.Headers.Contains("If-Modified-Since"))
            {
                HttpClientContext.Add("If-Modified-Since", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "If-Modified-Since").Value.FirstOrDefault());
            }

            if (filterContext.Request.Headers.Contains("Virgin-Is-Push-Notification-Blocked-By-User"))
            {
                HttpClientContext.Add("Virgin-Is-Push-Notification-Blocked-By-User", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Virgin-Is-Push-Notification-Blocked-By-User").Value.FirstOrDefault());
            }

            if (filterContext.Request.Headers.Contains("Virgin-Brand"))
            {
                HttpClientContext.Add("Virgin-Brand", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Virgin-Brand").Value.FirstOrDefault());
            }
            if (filterContext.Request.Headers.Contains("Virgin-Lang"))
            {
                HttpClientContext.Add("Virgin-Lang", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Virgin-Lang").Value.FirstOrDefault());
            }
            if (filterContext.Request.Headers.Contains("ProductCode"))
            {
                HttpClientContext.Add("ProductCode", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "ProductCode").Value.FirstOrDefault());
            }
            if (filterContext.Request.Headers.Contains("Virgin-Process"))
            {
                HttpClientContext.Add("Virgin-Process", filterContext.Request.Headers.FirstOrDefault(z => z.Key == "Virgin-Process").Value.FirstOrDefault());
            }


            //ClientContext.SetAuthInfo(auth);




            return new object();
        }

        public void AfterCall(string operationName, string ControllerName/*, object returnValue*/)
        {
            PostEventData postEventData = new PostEventData();
            string ResponseCode = string.Empty;
            string uniqueDeviceId = string.Empty;
            try
            {
                if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
                    uniqueDeviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                //if (!string.IsNullOrEmpty(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                //{
                //    uniqueDeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                //}
            }
            catch { };
            //Check if there is a custom operation
            if (!string.IsNullOrEmpty(HttpClientContext.Get("OperationName")))
                operationName = HttpClientContext.Get("OperationName");

            string items = string.Empty;
            List<string> strList = NotificationAPIs.ToString().Split(',').ToList();
            if (strList != null)
            {
                items = strList.Find(item => item == operationName);

                if (!string.IsNullOrEmpty(items))
                {
                    //ResponseCode = ((ReturnResponse)returnValue).Response.Code.ToString();
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("VanityLevel")))
                        postEventData.EventParam.Add(new EventParam() { Name = "VanityLevel", Value = HttpClientContext.Get("VanityLevel") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("MSISDN")))
                        postEventData.EventParam.Add(new EventParam() { Name = "MSISDN", Value = HttpClientContext.Get("MSISDN") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("BookedNumber")))
                        postEventData.EventParam.Add(new EventParam() { Name = "BookedNumber", Value = HttpClientContext.Get("BookedNumber") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Card_ExpiryDate")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Card_ExpiryDate", Value = HttpClientContext.Get("Card_ExpiryDate") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("URl_VerificationCode_DP")))
                        postEventData.EventParam.Add(new EventParam() { Name = "URl_VerificationCode_DP", Value = HttpClientContext.Get("URl_VerificationCode_DP") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("URl_ForgotPassword_DP")))
                        postEventData.EventParam.Add(new EventParam() { Name = "URl_ForgotPassword_DP", Value = HttpClientContext.Get("URl_ForgotPassword_DP") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("SensitiveActionName")))
                        postEventData.EventParam.Add(new EventParam() { Name = "SensitiveActionName", Value = HttpClientContext.Get("SensitiveActionName") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Balance")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Balance", Value = HttpClientContext.Get("Balance") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_Data")))
                        postEventData.EventParam.Add(new EventParam() { Name = "RT7_Data", Value = HttpClientContext.Get("RT7_Data") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_local_Min")))
                        postEventData.EventParam.Add(new EventParam() { Name = "RT7_local_Min", Value = HttpClientContext.Get("RT7_local_Min") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_International_Min")))
                        postEventData.EventParam.Add(new EventParam() { Name = "RT7_International_Min", Value = HttpClientContext.Get("RT7_International_Min") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_Data_Price")))
                        postEventData.EventParam.Add(new EventParam() { Name = "RT7_Data_Price", Value = HttpClientContext.Get("RT7_Data_Price") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_local_Min_Price")))
                        postEventData.EventParam.Add(new EventParam() { Name = "RT7_local_Min_Price", Value = HttpClientContext.Get("RT7_local_Min_Price") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_International_Min_Price")))
                        postEventData.EventParam.Add(new EventParam() { Name = "RT7_International_Min_Price", Value = HttpClientContext.Get("RT7_International_Min_Price") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RT7_Total_Price")))
                        postEventData.EventParam.Add(new EventParam() { Name = "RT7_Total_Price", Value = HttpClientContext.Get("RT7_Total_Price") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_AddPaymentDetails_URL")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DP_AddPaymentDetails_URL", Value = HttpClientContext.Get("DP_AddPaymentDetails_URL") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_GetYourNewSim_URl")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DP_GetYourNewSim_URl", Value = HttpClientContext.Get("DP_GetYourNewSim_URl") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_BuilsYourPlan_URL")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DP_BuilsYourPlan_URL", Value = HttpClientContext.Get("DP_BuilsYourPlan_URL") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_UpdatePaymentDetails_URL")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DP_UpdatePaymentDetails_URL", Value = HttpClientContext.Get("DP_UpdatePaymentDetails_URL") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("BookingCode")))
                        postEventData.EventParam.Add(new EventParam() { Name = "BookingCode", Value = HttpClientContext.Get("BookingCode") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Last4DigitCreditCard")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Last4DigitCreditCard", Value = HttpClientContext.Get("Last4DigitCreditCard") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("URl_UpdateEmail_DP")))
                        postEventData.EventParam.Add(new EventParam() { Name = "URl_UpdateEmail_DP", Value = HttpClientContext.Get("URl_UpdateEmail_DP") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("NewEmail")))
                        postEventData.EventParam.Add(new EventParam() { Name = "NewEmail", Value = HttpClientContext.Get("NewEmail") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("MNPExternalNumber")))
                        postEventData.EventParam.Add(new EventParam() { Name = "MNPExternalNumber", Value = HttpClientContext.Get("MNPExternalNumber") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("PDF")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("PDF"));
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("WebQREmail")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("WebQREmail"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("PayInStore")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("BuyInStore"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Attachment_Filename")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Attachment_Filename", Value = HttpClientContext.Get("Attachment_Filename") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("OldEmail")))
                        postEventData.EventParam.Add(new EventParam() { Name = "OldEmail", Value = HttpClientContext.Get("OldEmail") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DATABONUS")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DATABONUS", Value = HttpClientContext.Get("DATABONUS") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("VATApplied")))
                        postEventData.EventParam.Add(new EventParam() { Name = "VATApplied", Value = HttpClientContext.Get("VATApplied") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("InvoiceNumber")))
                        postEventData.EventParam.Add(new EventParam() { Name = "InvoiceNumber", Value = HttpClientContext.Get("InvoiceNumber") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("IsDoubleData")))
                        postEventData.EventParam.Add(new EventParam() { Name = "IsDoubleData", Value = HttpClientContext.Get("IsDoubleData") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("SCHEDULEDTERMINATIONDATE")))
                        postEventData.EventParam.Add(new EventParam() { Name = "SCHEDULEDTERMINATIONDATE", Value = HttpClientContext.Get("SCHEDULEDTERMINATIONDATE") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("CC_EmailAddress")))
                        postEventData.EventParam.Add(new EventParam() { Name = "CC_EmailAddress", Value = HttpClientContext.Get("CC_EmailAddress") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ReporterUserEmail")))
                        postEventData.EventParam.Add(new EventParam() { Name = "ReporterUserEmail", Value = HttpClientContext.Get("ReporterUserEmail") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Location_Type")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Location_Type", Value = HttpClientContext.Get("Location_Type") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ProblemDescription")))
                        postEventData.EventParam.Add(new EventParam() { Name = "ProblemDescription", Value = HttpClientContext.Get("ProblemDescription") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Longitude")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Longitude", Value = HttpClientContext.Get("Longitude") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Latitude")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Latitude", Value = HttpClientContext.Get("Latitude") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DP_Verification_VVIP_URL")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DP_Verification_VVIP_URL", Value = HttpClientContext.Get("DP_Verification_VVIP_URL") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("iscreditcardskipped")))
                        postEventData.EventParam.Add(new EventParam() { Name = "iscreditcardskipped", Value = HttpClientContext.Get("iscreditcardskipped") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("VerficationCode")))
                        postEventData.EventParam.Add(new EventParam() { Name = "VerficationCode", Value = HttpClientContext.Get("VerficationCode") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ExpiryInMin")))
                        postEventData.EventParam.Add(new EventParam() { Name = "ExpiryInMin", Value = HttpClientContext.Get("ExpiryInMin") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("App_Lang")))
                        postEventData.EventParam.Add(new EventParam() { Name = "App_Lang", Value = HttpClientContext.Get("App_Lang") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Language")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Language", Value = HttpClientContext.Get("Language") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Lang")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Lang", Value = HttpClientContext.Get("Lang") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("RequestTopUP")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("RequestTopUP"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DocumentId")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DocumentId", Value = HttpClientContext.Get("DocumentId") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("TransferAmount")))
                        postEventData.EventParam.Add(new EventParam() { Name = "TransferAmount", Value = HttpClientContext.Get("TransferAmount") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Amount")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Amount", Value = HttpClientContext.Get("Amount") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Balance")))
                        postEventData.EventParam.Add(new EventParam() { Name = "Balance", Value = HttpClientContext.Get("Balance") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("LostSimData")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("LostSimData"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("OffilneTopUP")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("OffilneTopUP"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("OnlineTopUP")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("OnlineTopUP"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("Transfer")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("Transfer"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("plans")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("plans"));

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("PromoRedeem")))
                        postEventData.EventParam.AddRange(HttpClientContext.GetObject<List<EventParam>>("PromoRedeem"));


                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ExpiryInMin")))
                        postEventData.EventParam.Add(new EventParam() { Name = "ExpiryInMin", Value = HttpClientContext.Get("ExpiryInMin") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("VanityLevelId")))
                        postEventData.EventParam.Add(new EventParam() { Name = "VanityLevelId", Value = HttpClientContext.Get("VanityLevelId") });

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("VanityName")))
                        postEventData.EventParam.Add(new EventParam() { Name = "VanityName", Value = HttpClientContext.Get("VanityName") });


                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                    {
                        ResponseCode = HttpClientContext.Get("ResponseCode");
                    }

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("AlternativeEmail")))//ClientContext.Instance["Email"] != null
                    {
                        uniqueDeviceId = HttpClientContext.Get("AlternativeEmail").Trim();
                    }
                    else if (!string.IsNullOrEmpty(HttpClientContext.Get("Email")))//ClientContext.Instance["Email"] != null
                    {
                        uniqueDeviceId = HttpClientContext.Get("Email").Trim();
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("uniqueDeviceId")))
                        {
                            uniqueDeviceId = HttpClientContext.Get("uniqueDeviceId");
                        }
                    }

                    string Brand = NotificationBrandVirgin;
                    if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                    {
                        Brand = HttpClientContext.Get("Virgin-Brand");
                    }
                    string ProductCode = NotificationProductCode;
                    if (HttpClientContext.Get("ProductCode") != null && HttpClientContext.Get("ProductCode") != "")
                    {
                        ProductCode = HttpClientContext.Get("ProductCode");
                    }
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("iscreditcardskipped")) || operationName != "")
                    {
                        if (!string.IsNullOrEmpty(HttpClientContext.Get("SCHEDULETIME")))
                        {
                            CallNotification(operationName, postEventData, uniqueDeviceId, ResponseCode, Brand, ProductCode:ProductCode).GetAwaiter().GetResult();
                            postEventData.EventParam.Add(new EventParam() { Name = "SCHEDULETIME", Value = HttpClientContext.Get("SCHEDULETIME") });
                            Task.Run(async () => await CallNotification(ControllerName + operationName, postEventData, uniqueDeviceId, ResponseCode, Brand, ProductCode: ProductCode));
                        }
                        else
                        {
                            Task.Run(async () => await CallNotification(ControllerName + operationName, postEventData, uniqueDeviceId, ResponseCode, Brand, ProductCode:ProductCode));
                        }
                    }
                }
            }
        }

        public async Task<bool> CallNotification(string apiName, PostEventData postEventData, string uniqueDeviceId, string responseStatusCode = "8", string Brand = "", int systemCallerId = 1,string ProductCode="")
        {
            if (string.IsNullOrEmpty(Brand)) { Brand = NotificationBrandVirgin; }
            if (string.IsNullOrEmpty(ProductCode)) { ProductCode = NotificationProductCode; }
            var dateTime = DateTime.Now;
            string CorrelationId = "WSC-" + Guid.NewGuid().ToString();
            using (WSCEntities db = new WSCEntities())
            {
                // CustomerPreferencesLogs log = new CustomerPreferencesLogs();
                NETrigger neTrigger = new NETrigger();
                neTrigger.APIName = apiName;
                neTrigger.Datetime = dateTime;
                neTrigger.CorrelationId = CorrelationId;
                neTrigger.PostEventData = new JavaScriptSerializer().Serialize(postEventData);
                neTrigger.ResponseStatusCode = responseStatusCode;
                neTrigger.IsSuccess = false;
                neTrigger.UniqueDeviceId = uniqueDeviceId;
                neTrigger.SystemCallerId = systemCallerId;
                //--------------------------
                if (neTrigger.APIName == "AutoRechargeDetails/AutomaticRechargefromCardForFailedRenewal")
                {
                    neTrigger.APIName = "AutomaticRechargefromCardForFailedRenewal";
                }
                if (neTrigger.APIName.ToLower() == "creditcard/confirmregistrationandcommitnumber")
                {
                    neTrigger.APIName = "CreditCard/ConfirmRegistrationPayFort";
                    apiName = "CreditCard/ConfirmRegistrationPayFort";
                }

                try
                {
                    using (var client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(NotificationURL);
                        client.DefaultRequestHeaders.Accept.Clear();
                        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                        if (!string.IsNullOrWhiteSpace(NotificationUser) && !string.IsNullOrWhiteSpace(NotificationPassword))
                        {
                            var authenticationString = Convert.ToBase64String(Encoding.ASCII.GetBytes(string.Format("{0}:{1}", NotificationUser, NotificationPassword)));

                            var base64EncodedAuthenticationString = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(authenticationString));
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);
                        }
                        client.DefaultRequestHeaders.Add("RequestDate", dateTime.ToString("dd/MM/yyyy HH:mm:ss.fff"));

                        client.DefaultRequestHeaders.Add(NotificationBrandKey, Brand);
                        client.DefaultRequestHeaders.Add(NotificationProductCodeKey, ProductCode);
                        client.DefaultRequestHeaders.Add(NotificationSystemKey, NotificationSystem);

                        neTrigger.PostEventData += new JavaScriptSerializer().Serialize(client.DefaultRequestHeaders);
                        HttpResponseMessage response = await client.PostAsJsonAsync<PostEventData>(string.Format(SendNotificationByApiNameUrl + "?apiName={0}&systemCallerId={1}&responseStatusCode={2}&uniqueDeviceId={3}&CorrelationId={4}", apiName, systemCallerId.ToString(), responseStatusCode, uniqueDeviceId, CorrelationId), postEventData);
                        //response.EnsureSuccessStatusCode();

                        neTrigger.Result = response.StatusCode.ToString();
                        if (response.IsSuccessStatusCode)
                        {
                            neTrigger.IsSuccess = true;
                            db.NETrigger.Add(neTrigger);
                            //    db.CustomerPreferencesLogs.Add(log);
                            db.SaveChanges();
                            return true;
                        }



                        db.NETrigger.Add(neTrigger);
                        //  db.CustomerPreferencesLogs.Add(log);
                        db.SaveChanges();
                        return false;
                    }
                }
                catch (HttpRequestException e)
                {
                    neTrigger.ErrorDetails = e.ToString();

                    db.NETrigger.Add(neTrigger);
                    //  db.CustomerPreferencesLogs.Add(log);
                    db.SaveChanges();
                    return false;
                }
                catch (Exception ex)
                {
                    neTrigger.ErrorDetails = ex.ToString();

                    db.NETrigger.Add(neTrigger);
                    //  db.CustomerPreferencesLogs.Add(log);
                    db.SaveChanges();
                    return false;
                }

            }

        }

    }
}