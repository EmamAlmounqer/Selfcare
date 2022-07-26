using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Core.CRMIntegration;
using System.ServiceModel.Web;
using System.Net;

using System.IO;
using LP.WSC.Core.TaxInvoiceSystem;
using static LP.WSC.Core.CRMIntegration.CRMEnums;
using LP.WSC.Core.NotificationIntegration;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;
using LP.WSC.Core.SecurityManagement;

namespace LP.WSC.Micro.UpdateEmail.API
{
    public class UpdateEmail
    {
        private static string _VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private static string APIURl = ConfigurationManager.AppSettings["APIURl"];
        private static string APIKey = ConfigurationManager.AppSettings["APIKey"];
        private static string[] _acceptedEmailStatus = ConfigurationManager.AppSettings["AcceptedEmailStatus"].Split('|');
        DataContract.UpdateEmail.APIResponse APIResultResponse = null;
        private static string Internal_APIURl = ConfigurationManager.AppSettings["Internal_APIURl"];

        private static string TestEnviromentRegisterationOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"].ToString();
        private static bool AllowTestEnviromentRegisterationOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);


        public bool UpdateEmailRequest(string newEmail, string currentEmail, out ResponseCode responseCode)
        {
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.FirstOrDefault(p => p.Email == currentEmail && (p.IsActive || p.AccountStatus == (int)AccountStatus.Active));
                Booked_Numbers userNumber = user.Booked_Numbers.FirstOrDefault(p => p.RegId == user.ID && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);
                int blockDurationInMin = 0;

                #region ---------Validations----------
                RegexUtilities regUtil = new RegexUtilities();
                if (!regUtil.IsValidEmail(newEmail))
                {
                    responseCode = ResponseCode.InvalidEmail;
                    return false;
                }
                else
                {
                    VerifiEmailAddress(newEmail);
                }
                //if (!bool.Parse(ConfigurationManager.AppSettings["disableHippo"]))
                //{
                if (!_acceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                {
                    responseCode = ResponseCode.InvalidEmail;
                    return false;
                }
                //}
                if (currentEmail.Equals(newEmail, StringComparison.CurrentCultureIgnoreCase))
                {
                    responseCode = ResponseCode.PleaseUseDifferentEmail;
                    return false;
                }
                else if (db.Registration.Any(p => p.Email.Equals(newEmail, StringComparison.CurrentCultureIgnoreCase) && (p.IsActive || p.AccountStatus == (int)AccountStatus.Active)))
                {
                    var registration = db.Registration.FirstOrDefault(x => x.Email == newEmail);
                    List<Booked_Numbers> bookednumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && (x.BookingExpiryDate > DateTime.Now || x.BookingStatus == 1)).ToList();
                    if (bookednumbers == null || bookednumbers.Count == 0)
                    {
                        CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = registration.CustomerID, AccountNo = registration.AccountNumber, Action_Level = (int)Action_Level.Account });
                        if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in UpdateEmail API , Email=" + registration.Email, "ErrorCode: " + DeleteCusomer.StatusCode + " message: " + DeleteCusomer.Status, DeleteCusomer.Data);
                            responseCode = ResponseCode.thisEmailAlreadyExistInCRM;
                            return false;
                        }
                        else
                        {
                            List<Booked_Numbers> canceledNumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList();
                            if (canceledNumbers != null || canceledNumbers.Count > 0)
                            {
                                foreach (Booked_Numbers canceledNumber in canceledNumbers)
                                {
                                    canceledNumber.Email = string.Empty;
                                }
                            }
                            registration.Email = string.Empty;
                            registration.DeviceId = string.Empty;
                            db.SaveChanges();

                        }
                    }
                    else
                    {
                        responseCode = ResponseCode.ThisEmailIsAlreadyInUse;
                        return false;
                    }

                }
                else if (db.Registration.Any(p => p.Email.Equals(newEmail, StringComparison.CurrentCultureIgnoreCase) && (!p.IsActive)))
                {
                    responseCode = ResponseCode.YourEmailAlreadyTerminated;
                    return false;
                }

                if (user == null)
                {
                    responseCode = ResponseCode.InvalidEmail;
                    return false;
                }
                if (userNumber == null)
                {
                    responseCode = ResponseCode.PhoneNumberNotFound;
                    return false;
                }
                if (Core.Utilites.CommonUtilites.CheckIsBlocked(Convert.ToInt32(ClientContext.Instance["RegId"]), Core.Utilites.BusinessProcess.UpdateEmailRequest, out blockDurationInMin))
                {
                    responseCode = ResponseCode.Blocked;
                    return false;
                }

                #endregion ---------eValidations----------

                #region --------- Save Update-Email-Request and Generate verficationCode ----------

                string verficationCode = string.Empty;
                // Verification existVerification = user.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.UpdateEamil);
                DataAccess.UpdateEmailRequest updateEmailRequest = user.UpdateEmailRequest.OrderByDescending(p => p.ID).FirstOrDefault(p => p.Email == currentEmail && p.NewEmail == newEmail && p.CodeExpiryDate > DateTime.Now && p.Registration.IsActive);
                if (updateEmailRequest == null)
                {
                    verficationCode = CommonUtilites.GeneratePin();
                    db.UpdateEmailRequest.Add(new UpdateEmailRequest
                    {
                        Code = verficationCode,
                        Email = user.Email,
                        NewEmail = newEmail,
                        RegId = user.ID,
                        RequestDate = DateTime.Now,
                        CodeExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(_VerficationCodeExpiryPeriod)),
                    });
                    db.Verification.Add(new Verification
                    {
                        RegID = user.ID,
                        Code = verficationCode,
                        CodeDateTime = DateTime.Now,
                        MonitoredProcessID = (int)MonitoredProcesses.UpdateEamil,
                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(_VerficationCodeExpiryPeriod)),
                        Status = 1

                    });
                    db.SaveChanges();
                }
                else
                {
                    verficationCode = updateEmailRequest.Code;
                }

                #endregion --------- Save Update-Email-Request and Generate verficationCode ----------

                #region ---------Generate Deeplink & Notification Parameters----------

                //DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                //List<@params> param = new List<@params>();
                //param.Add(new @params { key = "email", value = user.Email });
                //param.Add(new @params { key = "code", value = verficationCode });

                //string Url = deepLinkingGeneration.GetDeepLinking("change_email", "change_email", param);
                HttpClientContext.Add("VerficationCode", verficationCode);
                HttpClientContext.Add("uniqueDeviceId", currentEmail);
                HttpClientContext.Add("MSISDN", userNumber.BookedNumber);

                #endregion ---------Generate Deeplink & Notification Parameters----------

                responseCode = ResponseCode.Success;
                return true;
            }
        }

        public static string GeneratePin()
        {
            Random generator = new Random();
            String r = generator.Next(0, 1000000).ToString("D6");
            return r;
        }

        public bool ConfirmUpdateEmail(string code, string currentEmail, out ResponseCode responseCode)
        {
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]); ;
            List<string> productcategory = new List<string>();
            RegexUtilities regUtil = new RegexUtilities();
            string verficationCode = string.Empty;
            Core.Integration.CAS_ServicesIntegration CAS = new Core.Integration.CAS_ServicesIntegration();
            // string notificationResponse = null;
            POPlanServices client = new POPlanServices();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            List<Core.ExternalProductAPIs.Product> products = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
            string AccountNumber = null;
            using (WSCEntities db = new WSCEntities())
            {
                Registration user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(p => p.Email == currentEmail && p.ID == RegId);
                DataAccess.UpdateEmailRequest updateEmailRequest = user.UpdateEmailRequest.OrderByDescending(p => p.ID).FirstOrDefault(p => p.Code == code && p.CodeExpiryDate > DateTime.Now && p.Registration.IsActive);
                List<Booked_Numbers> bookednumber = user.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
                Verification verification = user.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.UpdateEamil);
                bool iSEmailUpdatedInCAS = false;
                bool iSEmailUpdatedInNotificationEngine = true;

                List<string> listOfProdactCodes = bookednumber.Select(x => x.ProductCode).Distinct().ToList();
                foreach (var listOfProdactCode in listOfProdactCodes)
                {
                    int productId = int.Parse(listOfProdactCode);
                    if (productId == 0)
                    {
                        productId = int.Parse(user.ProductCode);
                    }
                    Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
                    productcategory.Add(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value);

                }


                var readCustomerObj = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = user.CustomerID });

                #region ---------Validations----------
                if (updateEmailRequest == null || (AllowTestEnviromentRegisterationOTP && code == TestEnviromentRegisterationOTP))
                {
                    responseCode = ResponseCode.VerificationCodeHasBeenExpired;
                    return false;
                }

                if (!regUtil.IsValidEmail(updateEmailRequest.NewEmail))
                {
                    responseCode = ResponseCode.InvalidEmail;
                    return false;
                }
                else
                {
                    VerifiEmailAddress(updateEmailRequest.NewEmail);
                }
                if (!bool.Parse(ConfigurationManager.AppSettings["disableHippo"]))
                {
                    if (!_acceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                    {
                        responseCode = ResponseCode.InvalidEmail;
                        return false;
                    }
                }

                else if (db.Registration.Any(p => p.Email.Equals(updateEmailRequest.NewEmail, StringComparison.CurrentCultureIgnoreCase) && (p.IsActive || p.AccountStatus == (int)AccountStatus.Active)))
                {
                    responseCode = ResponseCode.ThisEmailIsAlreadyInUse;
                    return false;
                }
                else if (db.Registration.Any(p => p.Email.Equals(updateEmailRequest.NewEmail, StringComparison.CurrentCultureIgnoreCase) && (!p.IsActive)))
                {
                    responseCode = ResponseCode.YourEmailAlreadyTerminated;
                    return false;
                }

                if (verification == null || verification.Code != code)
                {
                    responseCode = ResponseCode.InvalidCode;
                    return false;
                }
                else if (verification != null && (verification.ExpiryDate < DateTime.Now || verification.Status == 2))
                {
                    responseCode = ResponseCode.VerificationCodeHasBeenExpired;
                    return false;
                }

                #endregion ---------Validations----------

                Booked_Numbers ActiveNumber = bookednumber.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit && p.IsPrimary == true);

                #region ---------Update email in SC,SRE,CRM,CAS,Notification-Engine----------

                #region ---------Update email in CAS & SRE----------

                if (ActiveNumber != null)
                {
                    iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, updateEmailRequest.NewEmail);
                }

                #endregion ---------Update email in CAS & SRE----------

                if (iSEmailUpdatedInCAS)
                {
                    #region ---------Send-Notification And Update Email----------

                    string deviceId = string.IsNullOrEmpty(user.DeviceId) ? HttpClientContext.Get("Virgin-Device-Id") : user.DeviceId;

                    if (!string.IsNullOrWhiteSpace(deviceId))
                    {
                        #region --------- Save Update-Email-Request and Generate verficationCode ----------

                        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == user.ID && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)MonitoredProcesses.VerificationCode);
                        if (ExistVerification != null)
                            verficationCode = ExistVerification.Code;
                        else
                        {
                            verficationCode = CommonUtilites.GeneratePin();
                            //ADD RECORD TO VERFICATION TABLE
                            Verification verficationTbl = (new Verification
                            {
                                RegID = user.ID,
                                Code = verficationCode,
                                CodeDateTime = DateTime.Now,
                                MonitoredProcessID = (int)MonitoredProcesses.VerificationCode,
                                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(_VerficationCodeExpiryPeriod)),
                                Status = 1
                            });
                            db.Verification.Add(verficationTbl);
                            db.SaveChanges();
                        }

                        #endregion --------- Save Update-Email-Request and Generate verficationCode ----------

                        string InvokedMethodName = string.IsNullOrEmpty(ClientContext.InvokedMethodName()) ? System.Web.HttpContext.Current.Items["MethodName"].ToString() : ClientContext.InvokedMethodName();
                        NotificationEngine notification = new NotificationEngine();
                        List<EventParam> parameterList = new List<EventParam>();
                        parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = currentEmail });
                        parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "FALSE" });
                        parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "TRUE" });
                        parameterList.Add(new EventParam() { Name = "NewEmail", Value = updateEmailRequest.NewEmail });
                        notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", currentEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.OldEmail").GetAwaiter().GetResult();

                        if (!CommonUtilites.UpdateNotification(user.ID, deviceId, "UpdateEmail", null, updateEmailRequest.NewEmail))
                        {
                            LP.Core.Utilities.Logging.LPLogger.Error("UpdateNotificationFailed,UpdateEmail");
                            iSEmailUpdatedInNotificationEngine = false;
                        }

                        DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                        List<@params> param = new List<@params>();
                        param.Add(new @params { key = "email", value = updateEmailRequest.NewEmail });
                        param.Add(new @params { key = "code", value = verficationCode });
                        string Url = deepLinkingGeneration.GetDeepLinking("profile", "verify_email_only", param);

                        parameterList = new List<EventParam>();
                        parameterList.Add(new EventParam() { Name = "URL_VerificationCode_DP", Value = Url });
                        parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = updateEmailRequest.NewEmail });
                        parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "TRUE" });
                        parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "FALSE" });
                        parameterList.Add(new EventParam() { Name = "ScheduleTime", Value = "0.00:00:01" });
                        parameterList.Add(new EventParam() { Name = "NewEmail", Value = updateEmailRequest.NewEmail });
                        notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", updateEmailRequest.NewEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.NewEmail").GetAwaiter().GetResult();
                    }

                    #endregion ---------Send-Notification And Update Email----------

                    if (iSEmailUpdatedInNotificationEngine)
                    {


                        #region ---------Update email in selfCare DB----------
                        if (updateEmailRequest.NewEmail == null)
                        {
                            updateEmailRequest.NewEmail = updateEmailRequest.NewEmail;
                            updateEmailRequest.UpdateEmailDate = DateTime.Now;
                        }
                        else
                        {
                            db.UpdateEmailRequest.Add(new DataAccess.UpdateEmailRequest()
                            {
                                Code = code,
                                Email = currentEmail,
                                RegId = user.ID,
                                RequestDate = DateTime.Now,
                                CodeExpiryDate = updateEmailRequest.CodeExpiryDate,
                                NewEmail = updateEmailRequest.NewEmail,
                                UpdateEmailDate = DateTime.Now
                            });
                        }
                        user.Email = updateEmailRequest.NewEmail;
                        user.IsEmailVerified = false;
                        foreach (var item in bookednumber)
                        {
                            item.Email = updateEmailRequest.NewEmail;
                        }
                        string CurrentsessionID = ClientContext.APISessionId();
                        System.Threading.Tasks.Task.Run(() => CommonSession.ClearSessionsDBExceptSessionID(currentEmail, CurrentsessionID));

                        //-----------------------Old Table ---------------------------
                        //var currentSession = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(z => z.APIKey == "Email" && (z.APIValue == currentEmail) && z.WSCAPISessionID == CurrentsessionID);
                        //if (currentSession != null)
                        //{
                        //    currentSession.APIValue = updateEmailRequest.NewEmail;
                        //}
                        //db.SaveChanges();
                        //---------------------- ---------------------------
                        //-------------New Table ---------------------

                        var currentSession = db.WSCSession/*.Include("WSCSessionData")*/.OrderByDescending(p => p.ID).FirstOrDefault(z => /*z.APIKey == "Email" && (z.APIValue == currentEmail) &&*/ z.WSCAPISessionID == CurrentsessionID);
                        if (currentSession != null && currentSession.WSCSessionData.Count > 0)
                        {
                            currentSession.WSCSessionData.FirstOrDefault(x => x.APIKey == "Email").APIValue = updateEmailRequest.NewEmail;
                        }
                        db.SaveChanges();

                        //---------------------------------------------

                        #endregion ---------Update email in TaxInvoiceSystem DB----------

                        //#region ---------Update email in TaxInvoiceSystem----------

                        //TaxInvoiceSystemWrapper.Customer(new Core.TaxInvoiceSystemIntegration.CustomerRequest { CRMCustomerID = user.CustomerID, Email = updateEmailRequest.NewEmail, MSISDN = ActiveNumber.BookedNumber, Name = readCustomerObj?.Data?.firstname });

                        //#endregion ---------Update email in TaxInvoiceSystem----------

                        #region ---------Update email in SRE----------


                        client.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = ActiveNumber.BookedNumber, Email = updateEmailRequest.NewEmail }, out resultCode);

                        #endregion ---------Update email in SRE----------
                        #region ---------Update email in CRM----------
                        if (user.AccountNumber != null)
                        {
                            AccountNumber = user.AccountNumber;
                        }
                        else
                        {
                            AccountNumber = user.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID).CRMAccountID;
                        }



                        if (!productcategory.Contains("Family"))
                        {

                            CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = updateEmailRequest.NewEmail, Action_Level = 1 });
                        }
                        else
                        {

                            CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = updateEmailRequest.NewEmail, accountno = AccountNumber, Action_Level = 2 });
                        }

                        #endregion ---------Update email in CRM----------

                        #region ---------Update email in NE----------
                        NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                        UpdateCustomerPreferences.ChangeEmail(new Core.NotificationIntegration.NotificationContract.ChangEmailRequest()
                        {
                            oldEmail = currentEmail,
                            NewEmail = updateEmailRequest.NewEmail,
                            WaitResponse = true
                        }
                       );

                        #endregion ---------Update email in NE----------

                    }
                    else
                    {
                        // CAS-Rollback
                        iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, currentEmail);
                        responseCode = ResponseCode.FAILED;
                        return false;
                    }
                }
                else
                {
                    responseCode = ResponseCode.FAILED;
                    return false;
                }

                #endregion ---------Update email in SC,SRE,CRM,CAS,Notification-Engine----------







                responseCode = ResponseCode.Success;
                return true;
            }
        }

        private void VerifiEmailAddress(string email)
        {
            using (WSCEntities db = new WSCEntities())
            {
                DateTime verificationAcceptedDate = DateTime.Now.AddDays(int.Parse(ConfigurationManager.AppSettings["VerificationExpiery"]) * -1);
                HippoVerifiedEmails VerifiedEmail = db.HippoVerifiedEmails.Where(h => h.Email.ToLower() == email.ToLower() && h.VerificationDate >= verificationAcceptedDate).OrderByDescending(h => h.VerificationDate).FirstOrDefault();

                APIResultResponse = new DataContract.UpdateEmail.APIResponse();
                if (VerifiedEmail == null)
                {
                    if (!bool.Parse(ConfigurationManager.AppSettings["disableHippo"]))
                    {
                        var requestUrl = string.Format("{0}?e={1}&k={2}", APIURl, email, APIKey);
                        var myRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                        WebResponse webResponse = null;

                        try
                        {
                            webResponse = myRequest.GetResponse();

                            using (var reader = new StreamReader(webResponse.GetResponseStream()))
                            {
                                dynamic result = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<dynamic>(reader.ReadToEnd());
                                APIResultResponse.result = result["result"];
                                if (_acceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                                {
                                    db.HippoVerifiedEmails.Add(new HippoVerifiedEmails { Email = email, VerificationDate = DateTime.Now });
                                    db.SaveChanges();
                                }
                            }
                        }
                        catch (Exception exception)
                        {
                            LP.WSC.Core.Logs.Logs.Error(exception, "Email : " + email);
                            LP.WSC.Core.Logs.Logs.IntegrationError("the check email- " + APIURl, "Email : " + email);
                        }
                        finally
                        {
                            if (webResponse != null)
                            {
                                webResponse.Dispose();
                            }
                        }
                    }
                    else
                    {
                        if (bool.Parse(ConfigurationManager.AppSettings["UseCheckInternalService"]))
                        {
                            var requestUrl = string.Format("{0}?email={1}", Internal_APIURl, email);
                            var myRequest = (HttpWebRequest)WebRequest.Create(requestUrl);

                            String username = ConfigurationManager.AppSettings["InternalEmailCheck_UserName"];
                            String password = ConfigurationManager.AppSettings["InternalEmailCheck_Password"];
                            String encoded = System.Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(username + ":" + password));
                            myRequest.Headers.Add("Authorization", "Basic " + encoded);

                            HttpWebResponse webResponse = null;

                            try
                            {
                                webResponse = (HttpWebResponse)myRequest.GetResponse();

                                if (webResponse.StatusCode == HttpStatusCode.OK)
                                {
                                    APIResultResponse.result = "success";
                                }
                                //using (var reader = new StreamReader(webResponse.GetResponseStream()))
                                //{
                                //    dynamic result = new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<dynamic>(reader.ReadToEnd());
                                //    APIResultResponse.result = result["result"];
                                //    if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                                //    {
                                //        db.HippoVerifiedEmails.Add(new HippoVerifiedEmails { Email = email, VerificationDate = DateTime.Now });
                                //        db.SaveChanges();
                                //    }
                                //}
                            }
                            catch (Exception exception)
                            {
                                APIResultResponse.result = "failed";
                                LP.WSC.Core.Logs.Logs.Error(exception, "Email : " + email);
                                LP.WSC.Core.Logs.Logs.IntegrationError("the check email- " + Internal_APIURl, "Email : " + email);
                            }
                            finally
                            {
                                if (webResponse != null)
                                {
                                    webResponse.Dispose();
                                }
                            }
                        }
                    }
                }
                else
                {

                    APIResultResponse.result = "success";
                }
            }
        }


        public bool Update(string newEmail, string CurrentEmail, string password, out ResponseCode responseCode)
        {
            UpdateNewEmailResponse CRMResponse = new UpdateNewEmailResponse();
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            List<string> productcategory = new List<string>();
            RegexUtilities regUtil = new RegexUtilities();
            string verficationCode = string.Empty;
            Core.Integration.CAS_ServicesIntegration CAS = new Core.Integration.CAS_ServicesIntegration();
            POPlanServices client = new POPlanServices();
            Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
            List<Core.ExternalProductAPIs.Product> products = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters());
            string AccountNumber = null;
            string Lang = (string)HttpClientContext.Get("Lang");
            using (WSCEntities db = new WSCEntities())
            {

                Registration user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(p => p.Email == CurrentEmail && p.ID == RegId);
                //-------------------------------------------validate The Password ------------------------------------------------------------------
                if (string.IsNullOrWhiteSpace(password))
                {
                    responseCode = ResponseCode.PasswordNotSet;
                    return false;
                }
                if (user.Password == CommonSecurity.EncryptPassword(password))
                {
                    List<Booked_Numbers> bookednumber = db.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
                    bool iSEmailUpdatedInCAS = true;
                    bool iSEmailUpdatedInNotificationEngine = true;

                    List<string> listOfProdactCodes = bookednumber.Select(x => x.ProductCode).Distinct().ToList();
                    foreach (var listOfProdactCode in listOfProdactCodes)
                    {
                        int productId = int.Parse(listOfProdactCode);
                        if (productId == 0)
                        {
                            productId = int.Parse(user.ProductCode);
                        }
                        Core.ExternalProductAPIs.Product product = products.FirstOrDefault(x => x.ProductCode == productId);
                        productcategory.Add(product?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.UIProductCategory.ToString().ToLower())?.Value);

                    }
                    if (db.Registration.Any(p => p.Email.Equals(newEmail, StringComparison.CurrentCultureIgnoreCase) && (p.IsActive || p.AccountStatus == (int)AccountStatus.Active)))
                    {
                        var registration = db.Registration.FirstOrDefault(x => x.Email == newEmail);
                        List<Booked_Numbers> bookednumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && (x.BookingExpiryDate > DateTime.Now || x.BookingStatus == 1)).ToList();
                        if (bookednumbers == null || bookednumbers.Count == 0)
                        {
                            CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = registration.CustomerID, AccountNo = registration.AccountNumber, Action_Level = (int)Action_Level.Account });
                            if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in UpdateEmail API , Email=" + registration.Email, "ErrorCode: " + DeleteCusomer.StatusCode + " message: " + DeleteCusomer.Status, DeleteCusomer.Data);
                                responseCode = ResponseCode.thisEmailAlreadyExistInCRM;
                                return false;
                            }
                            else
                            {
                                List<Booked_Numbers> canceledNumbers = db.Booked_Numbers.Where(x => x.RegId == registration.ID && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList();
                                if (canceledNumbers != null || canceledNumbers.Count > 0)
                                {
                                    foreach (Booked_Numbers canceledNumber in canceledNumbers)
                                    {
                                        canceledNumber.Email = string.Empty;
                                    }
                                }
                                registration.Email = string.Empty;
                                registration.DeviceId = string.Empty;
                                db.SaveChanges();

                            }
                        }
                    }

                    var readCustomerObj = CRMWrapper.ReadCustomer(new ReadCustomerRequest { contactid = user.CustomerID });

                    #region ---------Validations----------


                    if (!regUtil.IsValidEmail(newEmail))
                    {
                        responseCode = ResponseCode.InvalidEmail;
                        return false;
                    }
                    else
                    {
                        VerifiEmailAddress(newEmail);
                    }
                    if (!bool.Parse(ConfigurationManager.AppSettings["disableHippo"]))
                    {
                        if (!_acceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                        {
                            responseCode = ResponseCode.InvalidEmail;
                            return false;
                        }
                    }

                    else if (db.Registration.Any(p => p.Email.Equals(newEmail, StringComparison.CurrentCultureIgnoreCase) && (p.IsActive || p.AccountStatus == (int)AccountStatus.Active)))
                    {
                        responseCode = ResponseCode.ThisEmailIsAlreadyInUse;
                        return false;
                    }
                    else if (db.Registration.Any(p => p.Email.Equals(newEmail, StringComparison.CurrentCultureIgnoreCase) && (!p.IsActive)))
                    {
                        responseCode = ResponseCode.YourEmailAlreadyTerminated;
                        return false;
                    }



                    #endregion ---------Validations----------

                    Booked_Numbers ActiveNumber = bookednumber.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit && p.IsPrimary == true);

                    #region ---------Update email in SC,SRE,CRM,CAS,Notification-Engine----------

                    #region ---------Update email in CAS & SRE----------

                    //if (ActiveNumber != null)
                    //{
                    //    iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, newEmail);
                    //}

                    #endregion ---------Update email in CAS & SRE----------

                    if (iSEmailUpdatedInCAS)
                    {
                        #region ---------Send-Notification And Update Email----------

                        string deviceId = string.IsNullOrEmpty(user.DeviceId) ? HttpClientContext.Get("Virgin-Device-Id") : user.DeviceId;

                        #endregion ---------Send-Notification And Update Email----------

                        //if (iSEmailUpdatedInNotificationEngine)
                        //{


                        #region ---------Update email in CRM----------
                        if (user.AccountNumber != null)
                        {
                            AccountNumber = user.AccountNumber;
                        }
                        else
                        {
                            AccountNumber = user.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID).CRMAccountID;
                        }

                        if (!productcategory.Contains("Family"))
                        {

                            CRMResponse = CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = newEmail, Action_Level = 1, oldemail = CurrentEmail, accountno = AccountNumber });
                        }
                        else
                        {

                            CRMResponse = CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest { contactid = user.CustomerID, newemail = newEmail, accountno = AccountNumber, Action_Level = 2 });
                        }

                        #endregion ---------Update email in CRM----------
                        if (CRMResponse.Status == "200" && CRMResponse.StatusCode == 10001)
                        {
                            #region ---------Update email in SRE----------
                            client.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = ActiveNumber.BookedNumber, Email = newEmail }, out resultCode);
                            #endregion ---------Update email in SRE----------
                            #region ---------Update email in selfCare DB----------

                            user.Email = newEmail;
                            user.IsEmailVerified = false;
                            foreach (var item in bookednumber)
                            {
                                item.Email = newEmail;
                            }
                            string CurrentsessionID = ClientContext.APISessionId();
                            System.Threading.Tasks.Task.Run(() => CommonSession.ClearSessionsDBExceptSessionID(CurrentEmail, CurrentsessionID));
                            //------------------------------Old Table------------------------------
                            //var currentSession = db.WSCAPISession.OrderByDescending(p => p.ID).FirstOrDefault(z => z.APIKey == "Email" && (z.APIValue == CurrentEmail) && z.WSCAPISessionID == CurrentsessionID);
                            //if (currentSession != null)
                            //{
                            //    currentSession.APIValue = newEmail;
                            //}
                            //db.SaveChanges();
                            //------------------------------------------------------------
                            //-------------------------New Table-----------------------------------
                            var currentSession = db.WSCSession/*.Include("WSCSessionData")*/.OrderByDescending(p => p.ID).FirstOrDefault(z => /*z.APIKey == "Email" && (z.APIValue == currentEmail) &&*/ z.WSCAPISessionID == CurrentsessionID);
                            if (currentSession != null && currentSession.WSCSessionData.Count > 0)
                            {
                                currentSession.WSCSessionData.FirstOrDefault(x => x.APIKey == "Email").APIValue = newEmail;
                            }
                            db.UpdateEmailRequest.Add(new UpdateEmailRequest
                            {
                                Code = verficationCode,
                                Email = user.Email,
                                NewEmail = newEmail,
                                RegId = user.ID,
                                RequestDate = DateTime.Now,
                                CodeExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(_VerficationCodeExpiryPeriod)),
                            });

                            db.SaveChanges();
                            //------------------------------------------------------------
                            #endregion ---------Update email in selfCare DB ---------
                            #region ---------Update email in NE----------
                            NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                            UpdateCustomerPreferences.ChangeEmail(new Core.NotificationIntegration.NotificationContract.ChangEmailRequest()
                            {
                                oldEmail = CurrentEmail,
                                NewEmail = newEmail,
                                WaitResponse = true
                            }
                           );

                            string InvokedMethodName = string.IsNullOrEmpty(ClientContext.InvokedMethodName()) ? System.Web.HttpContext.Current.Items["MethodName"].ToString() : ClientContext.InvokedMethodName();
                            NotificationEngine notification = new NotificationEngine();
                            List<EventParam> parameterList = new List<EventParam>();
                            parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = CurrentEmail });
                            parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "FALSE" });
                            parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "TRUE" });
                            parameterList.Add(new EventParam() { Name = "NewEmail", Value = newEmail });
                            parameterList.Add(new EventParam() { Name = "lang", Value = Lang });
                            notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", CurrentEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.OldEmail").GetAwaiter().GetResult();

                            if (!CommonUtilites.UpdateNotification(user.ID, deviceId, "UpdateEmail", null, newEmail))
                            {
                                LP.Core.Utilities.Logging.LPLogger.Error("UpdateNotificationFailed,UpdateEmail");
                                iSEmailUpdatedInNotificationEngine = false;
                            }

                            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                            List<@params> param = new List<@params>();
                            param.Add(new @params { key = "email", value = newEmail });
                            param.Add(new @params { key = "code", value = verficationCode });
                            string Url = deepLinkingGeneration.GetDeepLinking("profile", "verify_email_only", param);

                            parameterList = new List<EventParam>();
                            parameterList.Add(new EventParam() { Name = "URL_VerificationCode_DP", Value = Url });
                            parameterList.Add(new EventParam() { Name = "uniqueDeviceId", Value = newEmail });
                            parameterList.Add(new EventParam() { Name = "IsNewEmail", Value = "TRUE" });
                            parameterList.Add(new EventParam() { Name = "IsOldEmail", Value = "FALSE" });
                            parameterList.Add(new EventParam() { Name = "ScheduleTime", Value = "0.00:00:01" });
                            parameterList.Add(new EventParam() { Name = "NewEmail", Value = newEmail });
                            notification.CallNotification("UpdateEmail/ConfirmUpdateEmail", newEmail, new PostEventData() { EventParam = parameterList }, "ConfirmUpdateEmail.NewEmail").GetAwaiter().GetResult();

                            #endregion ---------Update email in NE----------


                            //-------------






                        }
                        else
                        {
                            iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, CurrentEmail);
                            responseCode = ResponseCode.FaildToUpdateInCRM;
                            return false;
                        }
                        //}
                        //else
                        //{
                        //    // CAS-Rollback
                        //    iSEmailUpdatedInCAS = CAS.UpdateCustomerEmail(ActiveNumber.BookedNumber, CurrentEmail);
                        //    responseCode = ResponseCode.FAILED;
                        //    return false;
                        //}
                    }
                    else
                    {
                        responseCode = ResponseCode.FAILED;
                        return false;
                    }

                    #endregion ---------Update email in SC,SRE,CRM,CAS,Notification-Engine----------


                    responseCode = ResponseCode.Success;
                    return true;


                }
                else
                {
                    responseCode = ResponseCode.WrongUserNameOrPassword;
                    return true;
                }

            }
        }
    }
}
