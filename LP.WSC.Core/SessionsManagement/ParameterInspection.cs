using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Web;
using System.Threading.Tasks;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.NotificationContract;
using Newtonsoft.Json;
using LP.WSC.DataAccess;
using System.Web.Script.Serialization;
using System.Text;
using System.Configuration;

namespace LP.WSC.Core.SessionsManagement
{
    internal class ParameterInspection : IParameterInspector
    {
        private string[] inputParameterNames;
        private string[] outputParameterNames;
        private string NotificationURL = System.Configuration.ConfigurationManager.AppSettings["NotificationURL"] ?? "http://nobill-seta.apps.vmmea.local";
        private string SendNotificationByApiNameUrl = System.Configuration.ConfigurationManager.AppSettings["SendNotificationByApiNameUrl"] ?? "api/v1/nobill-service/sendNotificationByApiName";
        public string NotificationAuthorization = System.Configuration.ConfigurationManager.AppSettings["NotificationAuthorization"];
        public string NotificationUser = System.Configuration.ConfigurationManager.AppSettings["NotificationUser"];
        public string NotificationPassword = System.Configuration.ConfigurationManager.AppSettings["NotificationPassword"];
        private string NotificationAPIs = System.Configuration.ConfigurationManager.AppSettings["NotificationAPIs"] ?? "Reservation,SetPassword,commitReservation,ResetPasswordEmail,Register,Change,SaveSelectedPreDefinedBundle,GetAvailableNumbers,SaveSelectedPreDefinedBundle,SaveSelectedPlans,RegisterCCWVerifyPayFort,UpdateSavedMNP,ScheduleAccountTermination,NotifyNobillTrigger,HandleSRETrigger,MNPStatus";

        private Dictionary<string, string> inputParameter;

        private static string NotificationBrandFriendi = System.Configuration.ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
        private static string NotificationBrandVirgin = System.Configuration.ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";
        private static List<string> _VirginlstDigitalSubsriptionTypes = System.Configuration.ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = System.Configuration.ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();

        private string NotificationSystem = System.Configuration.ConfigurationManager.AppSettings["NotificationSystem"] ?? "selfcare";
        private string NotificationBrandKey = System.Configuration.ConfigurationManager.AppSettings["NotificationBrandKey"] ?? "Tenant";
        private string NotificationSystemKey = System.Configuration.ConfigurationManager.AppSettings["NotificationSystemKey"] ?? "System";
        private string NotificationProductCodeKey = ConfigurationManager.AppSettings["NotificationProductCodeKey"] ?? "ProductCode";
        private string NotificationProductCode = ConfigurationManager.AppSettings["NotificationProductCode"] ?? "1";
        public ParameterInspection(string[] inputParameterNames, string[] outputParameterNames)
        {
            this.inputParameterNames = inputParameterNames;
            this.outputParameterNames = outputParameterNames;
        }

        public void AfterCall(string operationName, object[] outputs, object returnValue, object correlationState)
        {
            PostEventData postEventData = new PostEventData();
            string ResponseCode = string.Empty;
            string uniqueDeviceId = string.Empty;
            string Brand = string.Empty;
            string MSISDN = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                {
                    uniqueDeviceId = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                }
            }
            catch { };

            string items =string.Empty;
            List<string> strList = NotificationAPIs.Split(',').ToList();
            if (strList != null)
            {
                 items = strList.Find(item => item == operationName);
                 if (!string.IsNullOrEmpty(items))
                 {
                        if(items!= "MNPStatus") ResponseCode = ((ReturnResponse)returnValue).Response.Code.ToString();
                                   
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

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DMSId")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DMSId", Value = HttpClientContext.Get("DMSId") });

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
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("DocumentId")))
                        postEventData.EventParam.Add(new EventParam() { Name = "DocumentId", Value = HttpClientContext.Get("DocumentId") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("NobilNotificationWalletAmount")))
                        postEventData.EventParam.Add(new EventParam() { Name = "NobilNotificationWalletAmount", Value = HttpClientContext.Get("NobilNotificationWalletAmount") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ExpiryInMin")))
                        postEventData.EventParam.Add(new EventParam() { Name = "ExpiryInMin", Value = HttpClientContext.Get("ExpiryInMin") });
                    if (!string.IsNullOrEmpty(HttpClientContext.Get("ResponseCode")))
                     {
                         ResponseCode = HttpClientContext.Get("ResponseCode");
                     }
                     if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
                     {
                         uniqueDeviceId = ClientContext.Instance["Email"].Trim();
                     }
                     else
                     {
                         if (!string.IsNullOrEmpty(HttpClientContext.Get("uniqueDeviceId")))
                         {
                             uniqueDeviceId = HttpClientContext.Get("uniqueDeviceId");
                         }
                     }

                    if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                    {
                        Brand = HttpClientContext.Get("Virgin-Brand");
                    }

                    if (string.IsNullOrEmpty(Brand))
                    {
                        if (inputParameter != null)
                        {
                            if (inputParameter.Any(x => x.Key.ToLower() == "msisdn"))
                            {
                                MSISDN = inputParameter.FirstOrDefault(x => x.Key.ToLower() == "msisdn").Value;
                            }
                            if ((string.IsNullOrEmpty(MSISDN) && inputParameter.Any(x => x.Key.ToLower() == "email") && !string.IsNullOrEmpty(inputParameter.FirstOrDefault(x => x.Key.ToLower() == "email").Value)))
                            {
                                string email = inputParameter.FirstOrDefault(x => x.Key.ToLower() == "email").Value;
                                using (WSCEntities db = new WSCEntities())
                                {
                                    Registration user = null;
                                    if (!string.IsNullOrWhiteSpace(email))  user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(p => p.Email == email);
                                    if (user != null)
                                    {
                                        MSISDN = user.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.BookingStatus == 1 && x.ReservationStatus == (int)Utilites.ReservationType.commit).BookedNumber;
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(MSISDN))
                            {
                                MSISDN = Utilites.CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                                string NobillAccountNo = Utilites.CommonUtilites.GetNobillAccountNumber(MSISDN, out Brand);
                                LP.WSC.Core.Logs.Logs.IntegrationError("GetNobillAccountNumber", " NobillAccountNo: " + NobillAccountNo + " MSISDN: " + MSISDN + " Brand: " + Brand);
                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == Brand))
                                    {
                                        Brand = NotificationBrandFriendi;
                                    }
                                    else if (_VirginlstDigitalSubsriptionTypes.Any(s => s == Brand))
                                    {
                                        Brand = NotificationBrandVirgin;
                                    }
                                }
                            }
                            if (string.IsNullOrEmpty(Brand)) Brand = NotificationBrandVirgin;
                        }
                        else
                        {
                            Brand = NotificationBrandVirgin;
                        }
                    }
                    string ProductCode = NotificationProductCode;
                    if (HttpClientContext.Get("ProductCode") != null && HttpClientContext.Get("ProductCode") != "")
                    {
                        ProductCode = HttpClientContext.Get("ProductCode");
                    }

                    if (!string.IsNullOrEmpty(HttpClientContext.Get("SCHEDULETIME")))
                    {
                        CallNotification(operationName, postEventData, uniqueDeviceId, ResponseCode,1, Brand, ProductCode).GetAwaiter().GetResult();
                        postEventData.EventParam.Add(new EventParam() { Name = "SCHEDULETIME", Value = HttpClientContext.Get("SCHEDULETIME") });
                        Task.Run(async () => await CallNotification(operationName, postEventData, uniqueDeviceId, ResponseCode,1, Brand, ProductCode));
                    }
                    else
                    {
                        Task.Run(async () => await CallNotification(operationName, postEventData, uniqueDeviceId, ResponseCode, 1, Brand, ProductCode));
                    }
                }
            }
        }

        public object BeforeCall(string operationName, object[] inputs)
        {
            inputParameter = new Dictionary<string, string>();

            for (int i = 0; i < inputParameterNames.Length; i++)
            {
                inputParameter.Add(inputParameterNames[i], inputs[i] as string);
                if (inputParameterNames[i].ToUpper() == "MSISDN" || inputParameterNames[i].ToUpper() == "LOGINID")
                {
                    if (string.IsNullOrWhiteSpace((inputs[i] as string)))
                        continue;
                    else
                    {
                        if ((inputs[i] as string).StartsWith("0"))
                            inputs[i] = inputs[i].ToString().Substring(1, inputs[i].ToString().Length - 1);
                    }
                }
            }


            //if (WebOperationContext.Current.IncomingRequest.UriTemplateMatch != null)
            //{
            //    return new object();
            //}

            if (operationName == null)
                return null;

            var MethodName = operationName;

            VMKSAAuthentication auth = null;

            //by sharif 29/Sep/2015 to enable logging method name
            HttpContext.Current.Items.Add("MethodName", MethodName);

            HttpContext.Current.Items.Add("SCModule", HttpContext.Current.Request.CurrentExecutionFilePath.Split('/')[HttpContext.Current.Request.CurrentExecutionFilePath.Split('/').Length - 1]);

            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["SecTokn"]))
            {
                HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                return new object();
            }
            else
            {
                HttpContext.Current.Items.Add("SecTokn", WebOperationContext.Current.IncomingRequest.Headers["SecTokn"]);
            }

            string channel = WebOperationContext.Current.IncomingRequest.Headers["ChannelID"];
            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]) || !(channel.Trim().ToLower() == "ios" || channel.Trim().ToLower() == "android" || channel.Trim().ToLower() == "web"))
            {
                HttpContext.Current.Items.Add("ChannelID", "Web");
                //ClientContext.InvokedMethodName(operationName);
                //return new object();
            }

            else
            {
                HttpContext.Current.Items.Add("ChannelID", WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]);
            }
            

            if (MethodName.ToLower() == "connect")
            {
                //HttpContext.Current.Items.Add("APISessionId", string.Format("{0}({1})", Guid.NewGuid().ToString(), "connect"));

                //ClientContext.APISessionId(HttpContext.Current.Items["APISessionId"].ToString());
                //ClientContext.Instance = new APISession();
                //ClientContext.Instance.SetWSCSession(new DicCollection());
                //ClientContext.InvokedMethodName(operationName);
                return new object();
            }
            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["UserIP"]))
            {
                HttpContext.Current.Items.Add("UserIP", "Unauthorized");
                ClientContext.InvokedMethodName(operationName);
                return new object();
            }
            else
            {
                HttpContext.Current.Items.Add("UserIP", WebOperationContext.Current.IncomingRequest.Headers["UserIP"]);
            }


            if (!string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["AppVersion"]))
            {
                HttpContext.Current.Items.Add("AppVersion", WebOperationContext.Current.IncomingRequest.Headers["AppVersion"]);
            }
         


            if (string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["LoginId"]))
            {
                if(MethodName.ToLower() != "getplansandpricingtable" && MethodName.ToLower() != "senddirectlink")
                HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                return new object();
            }
            else
            {
                HttpContext.Current.Items.Add("LoginId", WebOperationContext.Current.IncomingRequest.Headers["LoginId"]);

                var LoginID = WebOperationContext.Current.IncomingRequest.Headers["LoginId"];

                auth = VMKSAAuthentication.DecryptToken(LoginID);
                if (auth == null)
                {
                    HttpContext.Current.Items["APISessionId"] = "Unauthorized";
                    return new object();
                }
                DateTime authExpireTime;
                authExpireTime = DateTime.ParseExact(auth.ExpiryTime, "MM/dd/yyyy HH:mm:ss", null);
                //DateTime.TryParseExact(auth.ExpiryTime, "MM/dd/yyyy HH:mm:ss", null,

                //                   DateTimeStyles.None, out authExpireTime);
             //   DateTime authExpireTime = Convert.ToDateTime();
                if (authExpireTime <= DateTime.Now)
                {
                    HttpContext.Current.Items.Add("APISessionId", "LoginIdExpire");
                    return new object();
                }
                //if (auth.IpAddress != GetIpAddress())
                //{
                //    HttpContext.Current.Items.Add("APISessionId", "LoginIDNotBelog");
                //    return new object();
                //}
                if (auth.ChannelToken != HttpContext.Current.Items["SecTokn"].ToString())
                {
                    HttpContext.Current.Items.Add("APISessionId", "Unauthorized");
                    return new object();
                }
            }

            if (!string.IsNullOrWhiteSpace(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]) && MethodName.ToLower() != "login")
            {
                HttpContext.Current.Items["APISessionId"] = WebOperationContext.Current.IncomingRequest.Headers["SessionId"];

                ClientContext.APISessionId(WebOperationContext.Current.IncomingRequest.Headers["SessionId"]);

                WebOperationContext context = WebOperationContext.Current;
                if (context != null)
                {
                    string userAgentInfo = context.IncomingRequest.Headers["User-Agent"];
                    if (userAgentInfo != null)
                        ClientContext.OSVersion(userAgentInfo);
                }
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);

               

            }
            else if(MethodName.ToLower() == "login" || MethodName.ToLower() == "sociallogin"|| MethodName.ToLower() == "sendresetpasswordemail" || MethodName.ToLower() == "loginbydeviceid")
            {
                if (HttpContext.Current.Items["APISessionId"] == null)
                HttpContext.Current.Items.Add("APISessionId", Guid.NewGuid().ToString());
                ClientContext.APISessionId(HttpContext.Current.Items["APISessionId"].ToString());
                ClientContext.Instance = new APISession();
                ClientContext.Instance.SetWSCSession(new DicCollection());
                ClientContext.InvokedMethodName(operationName);
                ClientContext.SetAuthInfo(auth);
            }

            if (HttpContext.Current.Items["APISessionId"] != null && !(MethodName.ToLower() == "login" || MethodName.ToLower() == "sociallogin"|| MethodName.ToLower() == "sendresetpasswordemail" || MethodName.ToLower() == "checkemail"))
            {
                if (!SecurityManagement.DeviceWithSessionBinding.CheckDeviceWithSessionBinding(HttpContext.Current.Items["APISessionId"].ToString(), WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
                {
                    UnAuthorizedException s1 = new UnAuthorizedException(ResponseCode.Invalidinput_value);
                    HttpContext.Current.Items["APISessionId"] = "devicewithsessionnotbinding";
                }
            }
        

            //ClientContext.SetAuthInfo(auth);




            return new object();
        }

        internal static string GetIpAddress()
        {
            var props = OperationContext.Current.IncomingMessageProperties;
            var endpointProperty = props[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
            if (endpointProperty != null)
            {
                return endpointProperty.Address;
            }
            return "127.0.0.1";
        }

        public   async Task<bool> CallNotification(string apiName, PostEventData postEventData, string uniqueDeviceId, string responseStatusCode = "8", int systemCallerId = 1, string Brand = "",string ProductCode="")
        {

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

                try
                {
                    using (var client = new HttpClient())
                    {
                        //client.DefaultRequestHeaders.Add("Authorization", NotificationAuthorization);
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
                        HttpResponseMessage response = await client.PostAsJsonAsync<PostEventData>(string.Format(SendNotificationByApiNameUrl+"?apiName={0}&systemCallerId={1}&responseStatusCode={2}&uniqueDeviceId={3}&CorrelationId={4}", apiName, systemCallerId.ToString(), responseStatusCode, uniqueDeviceId, CorrelationId), postEventData);
                        response.EnsureSuccessStatusCode();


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

        private async Task<List<ModelEvent>> GetNotificationEvent()
        {
            //try
            //{
            List<ModelEvent> JsonDe = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(NotificationURL);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


                string response = await client.GetStringAsync("api/NotificationMGMT/GetNotificationEngineMesgWithParams");
                if (!string.IsNullOrEmpty(response))
                {
                    JsonDe = JsonConvert.DeserializeObject<List<ModelEvent>>(response);
                }
            }
            return JsonDe;
            //}
            //catch (HttpRequestException e)
            //{

            //}
            //catch (Exception ex)
            //{

            //}
        }

       
        //private List<ModelEvent> checkCacheData()
        //{
        //    List<ModelEvent> result = GetCache("NotificationData");
        //    if (result == null)
        //    {
        //        Task<List<ModelEvent>> response = Task.Run(async () =>
        //        {
        //            result = await GetNotificationEvent();
        //            return result;
        //        });
        //        response.Wait();
        //        SetCache(response.Result);
        //        return response.Result;
        //    }
        //    return result;
        //}

        //#region Caching
        //public bool SetCache(object data)
        //{
        //    ObjectCache cache = MemoryCache.Default;

        //    //Create a custom Timeout of 30 seconds
        //    CacheItemPolicy policy = new CacheItemPolicy();
        //    policy.AbsoluteExpiration = DateTimeOffset.Now.AddSeconds(86400);
        //    //Get data from the database and write them to the result

        //    //add the object to the cache
        //    cache.Add("NotificationData", data, policy);

        //    return true;

        //}
        //public List<ModelEvent> GetCache(string Key)
        //{
        //    //Get the default MemoryCache
        //    ObjectCache cache = MemoryCache.Default;
        //    //Get object from cache and return it, if its there
        //    List<ModelEvent> val = (List<ModelEvent>)cache.Get(Key);
        //    if (val != null)
        //        return val;
        //    //Ask Database for the needed text
        //    return null;
        //}
        //#endregion

    }
}