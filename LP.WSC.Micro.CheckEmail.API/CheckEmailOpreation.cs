using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.CheckEmail;
using LP.WSC.NobillCommunicator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Web;

namespace LP.WSC.Micro.CheckEmail.API
{
    public class CheckEmailOpreation : OperationBase
    {
        private string APIURl = ConfigurationManager.AppSettings["APIURl"];
        private string APIKey = ConfigurationManager.AppSettings["APIKey"];
        private string[] AcceptedEmailStatus = ConfigurationManager.AppSettings["AcceptedEmailStatus"].Split('|');
        private static bool SkipVerificationEmail = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SkipVerificationEmail"]);
        private string _VVIP_ProductCategoryValue = ConfigurationManager.AppSettings["VVIP_ProductCategoryValue"];
        private string _productCategoryKey = ConfigurationManager.AppSettings["ProductCategoryKey"];
        private bool _SREWrapperFlag = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SREWrapperFlag"] ?? "false");
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _DigitalSubsriptionFor5GTypes = ConfigurationManager.AppSettings["DigitalSubsriptionFor5GTypes"]?.Split(',').ToList();

        private static string Internal_APIURl = ConfigurationManager.AppSettings["Internal_APIURl"];
        private static bool IsOmanOperation = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsOmanOperation"]);
        private static int RetryRequestOTPCount = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPCount"] ?? "5");
        private static int RetryRequestOTPBlockTime = Convert.ToInt16(ConfigurationManager.AppSettings["RetryRequestOTPBlockTime"] ?? "30");

        private static bool SendOTPForEmail = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SendOTPForEmail"]);
        private static bool SendOTPForExistingNumber = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SendOTPForExistingNumber"]);
        private readonly string _expiryPeriodForOTP = System.Configuration.ConfigurationManager.AppSettings["ExpiryPeriodForOTP"];
        private readonly string _expiryPeriodForOTPinMin = System.Configuration.ConfigurationManager.AppSettings["ExpiryPeriodForOTPinMin"];
        private readonly bool _enableTestOTP = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["EnableTestOTP"]);
        private readonly string _testOTP = System.Configuration.ConfigurationManager.AppSettings["TestOTP"];

        APIResponse APIResultResponse = null;
        public CheckEmailResponse CheckEmail(string email)
        {
            bool IfHaveBookedNumber = true;
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id") /*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            CheckEmailResponse checkemailresp = new CheckEmailResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result
            };
            ResponseResult status = null;
            RegexUtilities regUtil = new RegexUtilities();
            if (!regUtil.IsValidEmail(email))
            {
                status = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                checkemailresp.Status.Code = status.Code;
                checkemailresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
                return checkemailresp;
            }

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).OrderByDescending(x => x.DateTime).FirstOrDefault();
                if (user != null)
                {
                    IfHaveBookedNumber = db.Booked_Numbers.Any(x => x.RegId == user.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.BookingStatus == 1));
                }

                if (user != null)
                {
                    POPlanServices Client = new POPlanServices();
                    // var POProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null).Select(x => x.ProductCode.ToString()).ToList();
                    if (DeviceId != null)
                    {
                        new System.Threading.Tasks.Task(() => CommonUtilites.UpdateNotification(user.ID, DeviceId, "CheckEmail")).Start();
                    }
                    if (user != null && user.TerminationDate != null)
                    {
                        status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                    }
                    else if (user.IsEmailVerified == false && string.IsNullOrEmpty(user.Password) && !SkipVerificationEmail)
                    {
                        status = (new ValidationMsg())[ResponseCode.NotVerifiedEmaild].Result;
                    }
                    else if (!IfHaveBookedNumber)
                    {
                        status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    }
                    else if (db.Booked_Numbers.Any(x => x.RegId == user.ID && (x.ReservationStatus == (int)ReservationType.Termination)) && !(db.Booked_Numbers.Any(x => x.RegId == user.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial))))
                    {
                        List<Booked_Numbers> UserBookedNumber = db.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
                        if (!(UserBookedNumber.Any(y => y.RegId == user.ID && (y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.AccessTypeID == 1 /*&& (p.Booked_Numbers.BookingExpiryDate > DateTime.Now || p.Booked_Numbers.BookingStatus == 1)*/))))
                            status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;

                        else if (UserBookedNumber.Any(y => y.RegId == user.ID && (y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.AccessTypeID == 1 /*&& (p.Booked_Numbers.BookingExpiryDate > DateTime.Now || p.Booked_Numbers.BookingStatus == 1)*/)))
                        {
                            status = (new ValidationMsg())[ResponseCode.PrimayTermienatedAndhadAnotherActiveNumber].Result;
                        }
                    }
                    else if (IfHaveBookedNumber && user.Booked_Numbers.Any(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary))
                    {
                        var UserActiveNumber = user.Booked_Numbers.FirstOrDefault(x => x.BookingStatus == 1 && x.IsPrimary);
                        if (UserActiveNumber != null && !string.IsNullOrEmpty(user.Password))
                        {
                            string subscriptionType = string.Empty;
                            string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(UserActiveNumber.BookedNumber, out subscriptionType);
                            if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                            {
                                string brand = HttpClientContext.Get("Virgin-Brand");
                                if (brand != null && brand.ToLower() == "friendi")
                                {
                                    //Validate the subscription type before proceed with registrtion
                                    if (!_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    {
                                        status = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotFRiENDiDigital].Result;

                                    }
                                    else
                                    {
                                        status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                    }
                                }
                                else
                                {
                                    if (!_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    {
                                        status = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;

                                    }
                                    else if (subscriptionType == "Virgin_Postpaid_Voice_Cust")
                                    {
                                        string[] customerServices;
                                        int returnValue = 0;
                                        bool NobillCustomerService = NobillCustomerDetails.GetCustomerServicesList(UserActiveNumber.BookedNumber, out customerServices, out returnValue);

                                        if (NobillCustomerService)
                                        {
                                            List<string> customerServicesList = customerServices.ToList();

                                            if (customerServicesList.Any(y => y == "CS_VM_Postpaid_Standard" || y == "CS_VM_Postpaid_Premium"))
                                            {
                                                status = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;

                                            }
                                            else
                                            {
                                                status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                            }
                                        }
                                        else
                                        {
                                            status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                        }
                                    }
                                    else
                                    {
                                        status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                    }

                                }
                            }
                        }
                        else if (string.IsNullOrEmpty(user.Password))
                            status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                    }
                    else if (!string.IsNullOrEmpty(user.Password))
                    {
                        status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                    }
                    else
                    {
                        if (_SREWrapperFlag)
                        {
                            // because of this story(BA-8780)
                            using (POPlanServices client = new POPlanServices())
                            {
                                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                if (client.GetProductByCode(client.GetProductCode(user), out resultCode).ProductAttributes.Any(p => p.Key == _productCategoryKey && p.Value == _VVIP_ProductCategoryValue))
                                {
                                    status = (new ValidationMsg())[ResponseCode.VVIP_PasswordIsNotSet].Result;
                                }
                                else
                                {
                                    status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                                }
                            }
                        }

                        else
                        {
                            status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                        }

                    }


                }
                else
                {
                    //-----------------------------

                    VerifiEmailAddress(email);
                    user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase));


                    if (user != null && user.TerminationDate != null && user.IsActive == false)
                    {
                        status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                    }
                    //else if (!bool.Parse(ConfigurationManager.AppSettings["disableHippo"]))
                    //{
                    if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                    {
                        status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    }
                    else
                    {
                        status = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                    }
                    //}
                    //else
                    //{
                    //    status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    //}


                }
            }

            checkemailresp.Status.Code = status.Code;
            checkemailresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
            return checkemailresp;

        }

        private void VerifiEmailAddress(string email)
        {
            using (WSCEntities db = new WSCEntities())
            {
                DateTime verificationAcceptedDate = DateTime.Now.AddDays(int.Parse(ConfigurationManager.AppSettings["VerificationExpiery"]) * -1);
                HippoVerifiedEmails VerifiedEmail = db.HippoVerifiedEmails.Where(h => h.Email.ToLower() == email.ToLower() && h.VerificationDate >= verificationAcceptedDate).OrderByDescending(h => h.VerificationDate).FirstOrDefault();

                APIResultResponse = new APIResponse();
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
                                if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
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
                        else
                        {
                            APIResultResponse.result = "success";
                        }
                    }
                }
                else
                {

                    APIResultResponse.result = "success";
                }
            }
        }

        public CheckMSISDNResponse CheckMSISDN(string MSISDN, bool sendOTP)
        {
            //*** mmnp
            string brand = HttpClientContext.Get("Virgin-Brand");
            string verficationCode = string.Empty;
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id") /*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            CheckMSISDNResponse checkmsisdnresp = new CheckMSISDNResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result
            };
            ResponseResult status = null;
            RegexUtilities regUtil = new RegexUtilities();

            string email = null;
            MSISDN = LP.WSC.Core.Utilites.CommonUtilites.ArabicConverter(MSISDN);
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }

            using (WSCEntities db = new WSCEntities())
            {
                var BookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber.Equals(MSISDN, StringComparison.CurrentCultureIgnoreCase) && z.ReservationStatus == (int)ReservationType.commit).FirstOrDefault();

                if (BookedNumber != null)
                {
                    var user = db.Registration.Where(z => z.ID == BookedNumber.RegId && z.IsActive == true).FirstOrDefault();

                    if (user != null)
                    {
                        email = user.Email;

                        //if (DeviceId != null)
                        //{
                        //    new System.Threading.Tasks.Task(() => CommonUtilites.UpdateNotification(user.ID, DeviceId, "CheckEmail")).Start();
                        //}
                        if (user != null && user.TerminationDate != null)
                        {
                            status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                        }
                        else if (user.IsEmailVerified == false && string.IsNullOrEmpty(user.Password) && !SkipVerificationEmail)
                        {
                            status = (new ValidationMsg())[ResponseCode.NotVerifiedEmaild].Result;
                        }
                        else if (!string.IsNullOrEmpty(user.Password) || IsOmanOperation || (brand != null && brand.ToLower() == "friendi"))
                        {
                            if (sendOTP)
                            {
                                VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1/* && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.SendOTPCodeToMSISDN*/);
                                if (ExistVerification != null)
                                {
                                    if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                                    {
                                        checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                                        return checkmsisdnresp;
                                    }
                                    ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                                    if (ExistVerification.RetryCount > RetryRequestOTPCount)
                                    {
                                        ExistVerification.RetryCount = 1;
                                    }
                                    ExistVerification.LastRetryDatetime = DateTime.Now;
                                    verficationCode = ExistVerification.Code;
                                    db.SaveChanges();

                                }
                                else
                                {
                                    int retryCount = 1;
                                    VerificationOTP oldVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1);
                                    if (oldVerification != null)
                                    {
                                        if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                                        {
                                            checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                                            return checkmsisdnresp;
                                        }
                                        retryCount = (oldVerification.RetryCount ?? 1) + 1;
                                        if (retryCount > RetryRequestOTPCount)
                                        {
                                            retryCount = 1;
                                        }
                                    }

                                    verficationCode = CommonUtilites.GeneratePin();
                                    //ADD RECORD TO VERFICATION TABLE
                                    VerificationOTP verficationOTPTbl = (new VerificationOTP
                                    {
                                        MSISDN = MSISDN,
                                        Code = verficationCode,
                                        CodeDateTime = DateTime.Now,
                                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                                        Status = 1,
                                        RetryCount = retryCount,
                                        LastRetryDatetime = DateTime.Now
                                    });
                                    db.VerificationOTP.Add(verficationOTPTbl);
                                    db.SaveChanges();
                                }

                                HttpClientContext.Add("ResponseCode", "OTP");
                                HttpClientContext.Add("uniqueDeviceId", MSISDN);
                                HttpClientContext.Add("VerficationCode", verficationCode);
                                HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);

                                status = (new ValidationMsg())[ResponseCode.Success].Result;
                            }

                            if (BookedNumber.BookingStatus == 1)
                            {
                                string subscriptionType = string.Empty;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);
                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    Core.CRMIntegration.ActivationDetailsResponse crmresponse = Core.CRMIntegration.CRMWrapper.GetActivationDetails(NobillAccountNo);
                                    if (crmresponse != null && !string.IsNullOrWhiteSpace(crmresponse.AccountNo))
                                        brand = HttpClientContext.Get("Virgin-Brand");
                                    if (brand != null && brand.ToLower() == "friendi")
                                    {
                                        //Validate the subscription type before proceed with registrtion
                                        if (!_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                        {
                                            checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotFRiENDiDigital].Result;
                                            return checkmsisdnresp;
                                        }
                                    }
                                    else
                                    {
                                        if (!_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                        {
                                            checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;
                                            return checkmsisdnresp;
                                        }
                                        else if (subscriptionType == "Virgin_Postpaid_Voice_Cust")
                                        {
                                            string[] customerServices;
                                            int returnValue = 0;
                                            bool NobillCustomerService = NobillCustomerDetails.GetCustomerServicesList(MSISDN, out customerServices, out returnValue);

                                            if (NobillCustomerService)
                                            {
                                                List<string> customerServicesList = customerServices.ToList();

                                                if (customerServicesList.Any(y => y == "CS_VM_Postpaid_Standard" || y == "CS_VM_Postpaid_Premium"))
                                                {
                                                    checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;
                                                    return checkmsisdnresp;
                                                }
                                            }
                                        }



                                    }
                                }
                            }
                            status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                        }
                        else
                        {
                            if (_SREWrapperFlag)
                            {
                                // because of this story(BA-8780)
                                using (POPlanServices client = new POPlanServices())
                                {
                                    Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                    if (client.GetProductByCode(client.GetProductCode(user), out resultCode).ProductAttributes.Any(p => p.Key == _productCategoryKey && p.Value == _VVIP_ProductCategoryValue))
                                    {
                                        status = (new ValidationMsg())[ResponseCode.VVIP_PasswordIsNotSet].Result;
                                    }
                                    else
                                    {
                                        status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                                    }
                                }
                            }
                            else
                            {
                                if (BookedNumber.BookingStatus == 1)
                                {
                                    string subscriptionType = string.Empty;
                                    string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);
                                    if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                    {
                                        brand = HttpClientContext.Get("Virgin-Brand");
                                        if (brand != null && brand.ToLower() == "friendi")
                                        {
                                            //Validate the subscription type before proceed with registrtion
                                            if (!_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                            {
                                                checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotFRiENDiDigital].Result;
                                                return checkmsisdnresp;
                                            }
                                        }
                                        else
                                        {
                                            if (!_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                            {
                                                checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;
                                                return checkmsisdnresp;
                                            }
                                            else if (subscriptionType == "Virgin_Postpaid_Voice_Cust")
                                            {
                                                string[] customerServices;
                                                int returnValue = 0;
                                                bool NobillCustomerService = NobillCustomerDetails.GetCustomerServicesList(MSISDN, out customerServices, out returnValue);

                                                if (NobillCustomerService)
                                                {
                                                    List<string> customerServicesList = customerServices.ToList();

                                                    if (customerServicesList.Any(y => y == "CS_VM_Postpaid_Standard" || y == "CS_VM_Postpaid_Premium"))
                                                    {
                                                        checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;
                                                        return checkmsisdnresp;

                                                    }
                                                }
                                            }




                                        }

                                    }
                                }
                                status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                            }

                        }
                    }
                }
                else
                {
                    //Core.ActvationService.ActivationServiceClient client = new Core.ActvationService.ActivationServiceClient();

                    //Core.ActvationService.ActivationDetailsResponse response = client.GetActivationDetails(MSISDN);
                    string subscriptionType = string.Empty;
                    string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);
                    if (subscriptionType == ConfigurationManager.AppSettings["HBBSubType"])
                    {

                        checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.HBBSubscriptionNotAllowed].Result;
                        return checkmsisdnresp;

                    }
                    if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                    {
                        brand = HttpClientContext.Get("Virgin-Brand");
                        if (brand != null && brand.ToLower() == "friendi")
                        {
                            //Validate the subscription type before proceed with registrtion
                            if (!_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                            {
                                checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotFRiENDiDigital].Result;
                                return checkmsisdnresp;
                            }
                        }
                        else
                        {
                            if (!_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                            {
                                checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;
                                return checkmsisdnresp;
                            }

                            else if (subscriptionType == "Virgin_Postpaid_Voice_Cust")
                            {
                                string[] customerServices;
                                int returnValue = 0;
                                bool NobillCustomerService = NobillCustomerDetails.GetCustomerServicesList(MSISDN, out customerServices, out returnValue);

                                if (NobillCustomerService)
                                {
                                    List<string> customerServicesList = customerServices.ToList();

                                    if (customerServicesList.Any(y => y == "CS_VM_Postpaid_Standard" || y == "CS_VM_Postpaid_Premium"))
                                    {
                                        checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;
                                        return checkmsisdnresp;

                                    }
                                }
                            }
                        }

                        Core.CRMIntegration.ActivationDetailsResponse CRMResp = Core.CRMIntegration.CRMWrapper.GetActivationDetails(NobillAccountNo);
                        if (CRMResp != null && !string.IsNullOrEmpty(CRMResp.ContactID))
                        {
                            status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                            email = CRMResp?.EmailAddress;
                            if (sendOTP)
                            {
                                VerificationOTP ExistVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now && p.Status == 1/* && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.SendOTPCodeToMSISDN*/);
                                if (ExistVerification != null)
                                {
                                    if (RetryRequestOTPCount <= (ExistVerification.RetryCount ?? 1) && ExistVerification.LastRetryDatetime != null && ExistVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                                    {
                                        checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                                        return checkmsisdnresp;
                                    }
                                    ExistVerification.RetryCount = (ExistVerification.RetryCount == null ? 1 : ExistVerification.RetryCount) + 1;
                                    if (ExistVerification.RetryCount > RetryRequestOTPCount)
                                    {
                                        ExistVerification.RetryCount = 1;
                                    }
                                    ExistVerification.LastRetryDatetime = DateTime.Now;
                                    verficationCode = ExistVerification.Code;
                                    db.SaveChanges();

                                }

                                else
                                {
                                    int retryCount = 1;
                                    VerificationOTP oldVerification = db.VerificationOTP.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.MSISDN == MSISDN && p.Status == 1/* && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.SendOTPCodeToMSISDN*/);
                                    if (oldVerification != null)
                                    {
                                        if (RetryRequestOTPCount <= (oldVerification.RetryCount ?? 1) && oldVerification.LastRetryDatetime != null && oldVerification.LastRetryDatetime.Value.AddMinutes(RetryRequestOTPBlockTime) >= DateTime.Now)
                                        {
                                            checkmsisdnresp.Response = (new ValidationMsg())[ResponseCode.YouReachedTheMaximumNumberOfRetry].Result;
                                            return checkmsisdnresp;
                                        }
                                        retryCount = (oldVerification.RetryCount ?? 1) + 1;
                                        if (retryCount > RetryRequestOTPCount)
                                        {
                                            retryCount = 1;
                                        }
                                    }

                                    verficationCode = CommonUtilites.GeneratePin();
                                    //ADD RECORD TO VERFICATION TABLE
                                    VerificationOTP verficationOTPTbl = (new VerificationOTP
                                    {
                                        MSISDN = MSISDN,
                                        Code = verficationCode,
                                        CodeDateTime = DateTime.Now,
                                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                                        Status = 1,
                                        RetryCount = retryCount,
                                        LastRetryDatetime = DateTime.Now
                                    });
                                    db.VerificationOTP.Add(verficationOTPTbl);
                                    db.SaveChanges();
                                }

                                HttpClientContext.Add("ResponseCode", "OTP");
                                HttpClientContext.Add("uniqueDeviceId", MSISDN);
                                HttpClientContext.Add("VerficationCode", verficationCode);
                                HttpClientContext.Add("ExpiryInMin", VerficationCodeExpiryPeriod);

                                status = (new ValidationMsg())[ResponseCode.Success].Result;
                            }


                        }
                        else
                        {
                            status = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                        }
                    }
                    else
                    {
                        status = (new ValidationMsg())[ResponseCode.NumberIsNotActiveOrBlocked].Result;
                    }
                }
            }

            checkmsisdnresp.Status.Code = status.Code == 21 ? 8 : status.Code;
            checkmsisdnresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
            checkmsisdnresp.Status.Email = email;
            return checkmsisdnresp;
        }

        public CheckCredentialsResponse Credentials(string email, string password)
        {
            CheckCredentialsResponse Results = new CheckCredentialsResponse();
            Results.Response = new DataContact.CheckEmail.Response();
            using (WSCEntities db = new WSCEntities())
            {
                Registration UserDetails = db.Registration.Where(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase)).FirstOrDefault();
                if (UserDetails != null)
                {
                    if ((string.IsNullOrWhiteSpace(UserDetails.Password)))
                    {
                        Results.Response.Response = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                        return Results;
                    }
                    if (UserDetails.Password != CommonSecurity.EncryptPassword(password))
                    {
                        Results.Response.Response = (new ValidationMsg())[ResponseCode.WrongUserNameOrPassword].Result;
                        return Results;
                    }
                    Results.Response.IsSuccess = true;
                    Results.Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Results;
                }
                else
                {
                    Results.Response.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    return Results;
                }

            }



        }

        public MSISDNByIMSIResponse MSISDNByIMSI(string IMSI)
        {
            MSISDNByIMSIResponse result = new MSISDNByIMSIResponse();
            NobillCommunicator.VMNobillAPIs.SubscribtionData customerDetails = new NobillCommunicator.VMNobillAPIs.SubscribtionData();
            int getAccountDetailsRespomse = NobillCustomerDetails.GetSubscribtionDataByImsi(IMSI, out customerDetails);
            if (getAccountDetailsRespomse == 0)
            {
                result.MSISDN = customerDetails.phone_numbers;
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                return result;
            }
        }

        public CheckEmailResponse EmailWithOTP(string email)
        {
            bool IfHaveBookedNumber = true;
            List<Booked_Numbers> numbersWitheAcces = new List<Booked_Numbers>();
            string DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id") /*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
            CheckEmailResponse checkemailresp = new CheckEmailResponse()
            {
                Response = (new ValidationMsg())[ResponseCode.Success].Result
            };
            ResponseResult status = null;
            RegexUtilities regUtil = new RegexUtilities();
            if (!regUtil.IsValidEmail(email))
            {
                status = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                checkemailresp.Status.Code = status.Code;
                checkemailresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
                return checkemailresp;
            }

            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase) && z.IsActive == true).OrderByDescending(x => x.DateTime).FirstOrDefault();
                if (user != null)
                {
                    IfHaveBookedNumber = db.Booked_Numbers.Any(x => x.RegId == user.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commitToChangeNumber || x.ReservationStatus == (int)ReservationType.InitialToChangeNumber || x.BookingStatus == 1));
                }

                if (user != null)
                {
                    POPlanServices Client = new POPlanServices();
                    // var POProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null).Select(x => x.ProductCode.ToString()).ToList();
                    if (DeviceId != null)
                    {
                        new System.Threading.Tasks.Task(() => CommonUtilites.UpdateNotification(user.ID, DeviceId, "CheckEmail")).Start();
                    }
                    if (user != null && user.TerminationDate != null)
                    {
                        status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                    }
                    else if (user.IsEmailVerified == false && string.IsNullOrEmpty(user.Password) && !SkipVerificationEmail)
                    {
                        status = (new ValidationMsg())[ResponseCode.NotVerifiedEmaild].Result;
                    }
                    else if (!IfHaveBookedNumber)
                    {
                        status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                    }
                    else if (db.Booked_Numbers.Any(x => x.RegId == user.ID && (x.ReservationStatus == (int)ReservationType.Termination)) && !(db.Booked_Numbers.Any(x => x.RegId == user.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial))))
                    {
                        List<Booked_Numbers> UserBookedNumber = db.Booked_Numbers.Where(x => x.RegId == user.ID).ToList();
                        if (!(UserBookedNumber.Any(y => y.RegId == user.ID && (y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.AccessTypeID == 1 /*&& (p.Booked_Numbers.BookingExpiryDate > DateTime.Now || p.Booked_Numbers.BookingStatus == 1)*/))))
                            status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;

                        else if (UserBookedNumber.Any(y => y.RegId == user.ID && (y.ReservationStatus == (int)ReservationType.commit && y.BookingStatus == 1) || db.Access.Any(p => p.RegID == user.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && p.AccessTypeID == 1 /*&& (p.Booked_Numbers.BookingExpiryDate > DateTime.Now || p.Booked_Numbers.BookingStatus == 1)*/)))
                        {
                            status = (new ValidationMsg())[ResponseCode.PrimayTermienatedAndhadAnotherActiveNumber].Result;
                        }
                    }
                    else if (IfHaveBookedNumber && user.Booked_Numbers.Any(x => x.ReservationStatus == 3 && x.BookingStatus == 1 && x.IsPrimary))
                    {
                        var UserActiveNumber = user.Booked_Numbers.FirstOrDefault(x => x.BookingStatus == 1 && x.IsPrimary);
                        if (UserActiveNumber != null && !string.IsNullOrEmpty(user.Password))
                        {
                            string subscriptionType = string.Empty;
                            string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(UserActiveNumber.BookedNumber, out subscriptionType);
                            if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                            {
                                string brand = HttpClientContext.Get("Virgin-Brand");
                                if (brand != null && brand.ToLower() == "friendi")
                                {
                                    //Validate the subscription type before proceed with registrtion
                                    if (!_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    {
                                        status = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotFRiENDiDigital].Result;

                                    }
                                    else
                                    {
                                        status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                    }
                                }
                                else
                                {
                                    if (!_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    {
                                        status = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;

                                    }
                                    else if (subscriptionType == "Virgin_Postpaid_Voice_Cust")
                                    {
                                        string[] customerServices;
                                        int returnValue = 0;
                                        bool NobillCustomerService = NobillCustomerDetails.GetCustomerServicesList(UserActiveNumber.BookedNumber, out customerServices, out returnValue);

                                        if (NobillCustomerService)
                                        {
                                            List<string> customerServicesList = customerServices.ToList();

                                            if (customerServicesList.Any(y => y == "CS_VM_Postpaid_Standard" || y == "CS_VM_Postpaid_Premium"))
                                            {
                                                status = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotVirginDigital].Result;

                                            }
                                            else
                                            {
                                                status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                            }
                                        }
                                        else
                                        {
                                            status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                        }
                                    }
                                    else
                                    {
                                        status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                    }

                                }
                            }

                            ///-----------------------send teh otp to the activae number  ----------
                            if(status.Code==2)
                            {
                                if (SendOTPForExistingNumber)
                                {

                                    var existingOTP = db.OTP.Where(x => x.MSISDN == UserActiveNumber.BookedNumber && !x.IsUsed && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                                    if (existingOTP != null)
                                    {
                                        if (!string.IsNullOrEmpty(UserActiveNumber.BookedNumber))
                                        {
                                            NotificationEngine notification = new NotificationEngine();
                                            List<EventParam> parameterList = new List<EventParam>();

                                            parameterList = new List<EventParam>();
                                            parameterList.Add(new EventParam() { Name = "VerficationCode", Value = existingOTP.Code });
                                            parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = _expiryPeriodForOTPinMin });

                                            notification.CallNotification("Auction/OTP", UserActiveNumber.BookedNumber, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                                        }


                                    }
                                    else
                                    {
                                        LP.WSC.DataAccess.OTP newOTP = new LP.WSC.DataAccess.OTP();
                                        newOTP.Code = _enableTestOTP ? _testOTP : CommonUtilites.GeneratePin();
                                        newOTP.Email = UserActiveNumber.BookedNumber;

                                        newOTP.CreationDate = DateTime.Now;
                                        newOTP.ExpiryDate = DateTime.Now.Add(ConvertToTimeSpan(_expiryPeriodForOTP));
                                        db.OTP.Add(newOTP);
                                        db.SaveChanges();



                                        // NETriggers

                                        if (!string.IsNullOrEmpty(UserActiveNumber.BookedNumber))
                                        {
                                            NotificationEngine notification = new NotificationEngine();
                                            List<EventParam> parameterList = new List<EventParam>();

                                            parameterList = new List<EventParam>();
                                            parameterList.Add(new EventParam() { Name = "VerficationCode", Value = newOTP.Code });
                                            parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = _expiryPeriodForOTPinMin });

                                            notification.CallNotification("Auction/OTP", UserActiveNumber.BookedNumber, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                                        }

                                        ////--------------------------------------------------------------------------------
                                    }

                                }
                            }
                            //------------------------------------------------------------------------

                        }
                        else if (string.IsNullOrEmpty(user.Password))
                            status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                    }
                    else if (!string.IsNullOrEmpty(user.Password))
                    {
                        status = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                    }
                    else
                    {
                        if (_SREWrapperFlag)
                        {
                            // because of this story(BA-8780)
                            using (POPlanServices client = new POPlanServices())
                            {
                                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                                if (client.GetProductByCode(client.GetProductCode(user), out resultCode).ProductAttributes.Any(p => p.Key == _productCategoryKey && p.Value == _VVIP_ProductCategoryValue))
                                {
                                    status = (new ValidationMsg())[ResponseCode.VVIP_PasswordIsNotSet].Result;
                                }
                                else
                                {
                                    status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                                }
                            }
                        }

                        else
                        {
                            status = (new ValidationMsg())[ResponseCode.yourPasswordIsNotSet].Result;
                        }

                    }


                }
                else
                {
                    //-----------------------------

                    VerifiEmailAddress(email);
                    user = db.Registration.OrderByDescending(p => p.DateTime).FirstOrDefault(z => z.Email.Equals(email, StringComparison.CurrentCultureIgnoreCase));


                    if (user != null && user.TerminationDate != null && user.IsActive == false)
                    {
                        status = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                    }
                    //else if (!bool.Parse(ConfigurationManager.AppSettings["disableHippo"]))
                    //{
                    if (AcceptedEmailStatus.Contains(APIResultResponse.result.ToLower()))
                    {
                        status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                        if (SendOTPForEmail)
                        {

                            var existingOTP = db.OTP.Where(x => x.Email == email && !x.IsUsed && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                            if (existingOTP != null)
                            {
                                if (!string.IsNullOrEmpty(email))
                                {
                                    NotificationEngine notification = new NotificationEngine();
                                    List<EventParam> parameterList = new List<EventParam>();

                                    parameterList = new List<EventParam>();
                                    parameterList.Add(new EventParam() { Name = "VerficationCode", Value = existingOTP.Code });
                                    parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = _expiryPeriodForOTPinMin });

                                    notification.CallNotification("Auction/OTP", email, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                                }


                            }
                            else
                            {
                                LP.WSC.DataAccess.OTP newOTP = new LP.WSC.DataAccess.OTP();
                                newOTP.Code = _enableTestOTP ? _testOTP : CommonUtilites.GeneratePin();
                                newOTP.Email = email;

                                newOTP.CreationDate = DateTime.Now;
                                newOTP.ExpiryDate = DateTime.Now.Add(ConvertToTimeSpan(_expiryPeriodForOTP));
                                db.OTP.Add(newOTP);
                                db.SaveChanges();



                                // NETriggers

                                if (!string.IsNullOrEmpty(email))
                                {
                                    NotificationEngine notification = new NotificationEngine();
                                    List<EventParam> parameterList = new List<EventParam>();

                                    parameterList = new List<EventParam>();
                                    parameterList.Add(new EventParam() { Name = "VerficationCode", Value = newOTP.Code });
                                    parameterList.Add(new EventParam() { Name = "ExpiryInMin", Value = _expiryPeriodForOTPinMin });

                                    notification.CallNotification("Auction/OTP", email, new PostEventData() { EventParam = parameterList }, "OTP").GetAwaiter().GetResult();

                                }

                                ////--------------------------------------------------------------------------------
                            }

                        }
                        else
                        {
                            status = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
                        }
                        //}
                        //else
                        //{
                        //    status = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                        //}


                    }
                }

                checkemailresp.Status.Code = status.Code;
                checkemailresp.Status.Name = status.IsSuccess ? status.SuccessMessage : status.ErrorMessage;
                return checkemailresp;

            }
        }

        public static TimeSpan ConvertToTimeSpan(string timeString)
        {
            string[] parts = timeString.Split(' ');

            string[] firstPart = parts[0].Split(':');
            int days = int.Parse(firstPart[0]);
            int hours = int.Parse(firstPart[1]);

            string[] secondPart = parts[1].Split(':');
            int minutes = int.Parse(secondPart[0]);
            int seconds = int.Parse(secondPart[1]);

            return new TimeSpan(days, hours, minutes, seconds);
        }

        public booleanResult VerifyOTPForEmail(string oTP, string email)
        {
            booleanResult response = new booleanResult();

            if (string.IsNullOrEmpty(oTP) && string.IsNullOrEmpty(email))
            {
                response.Response = (new ValidationMsg())[ResponseCode.InvalidData].Result;
                return response;
            }


            using (WSCEntities db = new WSCEntities())
            {
                if (_enableTestOTP && oTP == _testOTP)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                var existingOTP = db.OTP.Where(x => x.Code == oTP && x.Email == email && !x.IsUsed && x.ExpiryDate > DateTime.Now).FirstOrDefault();
                if (existingOTP != null)
                {
                    existingOTP.IsUsed = true;
                    db.SaveChanges();
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;

                }
                return response;
            }
        }
    }
    internal class APIResponse
    {
        public string result { get; set; }
        public string reason { get; set; }
        public bool role { get; set; }
        public bool free { get; set; }
        public string email { get; set; }
        public bool success { get; set; }
    }
}