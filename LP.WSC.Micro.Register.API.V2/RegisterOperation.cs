using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Register;
using LP.WSC.NobillCommunicator;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using static LP.WSC.Core.CRMIntegration.CRMEnums;

namespace LP.WSC.Micro.Register.API.V2
{
    public class RegisterOperation
    {

        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static List<string> _lstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["DigitalSubsriptionTypes"]?.Split(',').ToList();
        private string CVMBaseUrl = System.Configuration.ConfigurationManager.AppSettings["CVMBaseUrl"];


        private ValidationMsg validationMsg = new ValidationMsg();

        public booleanResult Register(string Email, string password, string lang, string ChannelID, string DeviceID, bool isSocial)
        {
            var UserAgent = HttpClientContext.Get("User-Agent");
            var Appversion = HttpClientContext.Get("Appversion");
            POPlanServices cleint = new POPlanServices();
            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            Registration reg = new Registration();
            Registration regUsingDeviceID = null;
            int RegistarionId = 0;
            booleanResult result = new booleanResult();
            Dictionary<string, string> customerDetails = new Dictionary<string, string>();
            customerDetails["UserAgent"] = UserAgent;
            customerDetails["Appversion"] = Appversion;
            customerDetails["Email"] = Email;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regUsingDeviceID = db.Registration.FirstOrDefault(p => p.DeviceId == DeviceID && p.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    AddCustomerResponse AddCusomer = CRMWrapper.AddCusomer(new AddCustomerRequest() { emailaddress = Email });
                    if (AddCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || AddCusomer.Data == null || string.IsNullOrEmpty(AddCusomer.Data.ContactId) || string.IsNullOrEmpty(AddCusomer.Data.AccountNo))
                    {
                        // if the user regist with email have  no number commited or initial the api will delet the email from the crm and regist Again for the new user and delete the email for the old user
                        var registration = db.Registration.FirstOrDefault(x => x.Email == Email);
                        if (registration != null)
                        {
                            List<Booked_Numbers> bookednumber = db.Booked_Numbers.Where(x => x.RegId == registration.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && (x.BookingExpiryDate > DateTime.Now || x.BookingStatus == 1)).ToList();
                            if (bookednumber == null || bookednumber.Count <= 0)
                            {
                                CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = registration.CustomerID, AccountNo = registration.AccountNumber, Action_Level = (int)Action_Level.Account });
                                if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in Register API , Email=" + registration.Email, "ErrorCode: " + DeleteCusomer.StatusCode + " message: " + DeleteCusomer.Status, DeleteCusomer.Data);
                                    result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                                    return result;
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
                                    AddCusomer = CRMWrapper.AddCusomer(new AddCustomerRequest() { emailaddress = Email });
                                    registration.Email = string.Empty;
                                    registration.DeviceId = string.Empty;
                                    db.SaveChanges();
                                }
                            }
                            else
                            {
                                //LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                                result.Response = validationMsg[ResponseCode.ThisEmailAlreadyExists].Result;
                                return result;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                            result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                            return result;
                        }
                    }
                    product = cleint.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = customerDetails });
                    string prodactcode = product.ProductCode.ToString();

                    reg = db.Registration.FirstOrDefault(p => p.DeviceId == DeviceID && p.Email.Trim() == "");
                    if (reg == null)
                    {
                        reg = new Registration()
                        {
                            Email = Email,
                            AcountStatus = (int)StatusCode.RegisteredInWSC,
                            DateTime = DateTime.Now,
                            IsActive = true,
                            ChannelID = ChannelID,
                            Password = (string.IsNullOrWhiteSpace(password) ? null : CommonSecurity.EncryptPassword(password)),
                            DeviceId = DeviceID,
                            ProductCode = product.ProductCode.ToString(),
                            IsEmailValidated = true,
                        };
                        if (AddCusomer.Data != null && AddCusomer.Data.AccountNo != null && AddCusomer.Data.ContactId != null)
                        {
                            reg.AccountNumber = AddCusomer.Data.AccountNo = AddCusomer.Data.AccountNo;
                            reg.CustomerID = AddCusomer.Data.ContactId = AddCusomer.Data.ContactId;
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                            result.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                            return result;
                        }
                        db.Registration.Add(reg);
                    }
                    else
                    {
                        reg.Email = Email;
                        reg.AcountStatus = (int)StatusCode.RegisteredInWSC;
                        reg.DateTime = DateTime.Now;
                        reg.IsActive = true;
                        reg.ChannelID = ChannelID;
                        reg.Password = (string.IsNullOrWhiteSpace(password) ? null : CommonSecurity.EncryptPassword(password));
                        reg.DeviceId = DeviceID;
                        reg.ProductCode = product.ProductCode.ToString();
                        if (AddCusomer.Data != null && AddCusomer.Data.AccountNo != null && AddCusomer.Data.ContactId != null)
                        {
                            reg.AccountNumber = AddCusomer.Data.AccountNo = AddCusomer.Data.AccountNo;
                            reg.CustomerID = AddCusomer.Data.ContactId = AddCusomer.Data.ContactId;
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                            result.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                            return result;
                        }
                        reg.IsEmailValidated = true;
                    }
                    reg.IsEmailVerified = isSocial ? true : false;
                    //db.SaveChanges();

                    #region Update CRM Onboarding Status

                    string Channel = HttpClientContext.Get(ChannelID);
                    string CRMOnboardingType = ConfigurationManager.AppSettings["CRMOnboardingStatus_Type"];
                    string CRMChannel = ConfigurationManager.AppSettings["CRMOnboardingStatus_Channel"];
                    string CRMBooking = ConfigurationManager.AppSettings["CRMOnboardingStatus_NumberBooking"];
                    string CRMPlans = ConfigurationManager.AppSettings["CRMOnboardingStatus_SelectedPlans"];

                    Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == reg.ID && n.ReservationStatus == 1 && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                    if (number != null)
                    {
                        number.ProductCode = prodactcode;
                    }
                    db.SaveChanges();
                    UserSelectedPlan plan = db.UserSelectedPlan.Where(p => p.RegId == reg.ID).FirstOrDefault();

                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMOnboardingType, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Normal On-Boarding" });
                    CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMChannel, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = Channel });
                    if (number != null)
                        CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMBooking, customerjourneystatusdate = number.ReservationTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Number: " + number.BookedNumber + ", Vanity: " + number.VanityLevels.Description });
                    if (plan != null)
                        CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMPlans, customerjourneystatusdate = plan.CreationDate.ToString("dd/MM/yyyy HH:mm:ss"), description = plan.SubscriptionTypeIDs });
                    else
                        CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMPlans, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "PAYG" });

                    #endregion Update CRM Onboarding Status

                    RegistarionId = reg.ID;
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    return result;
                }
                string BookedNumber = string.Empty;
                if (regUsingDeviceID != null)
                {
                    Booked_Numbers number = regUsingDeviceID.Booked_Numbers.FirstOrDefault(p => p.RegId == regUsingDeviceID.ID && p.ReservationStatus == (int)ReservationType.initial);
                    if (number != null)
                        BookedNumber = number.BookedNumber;
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                // CommonUtilites.UpdateNotification(reg.ID, /*DeviceID*/Email, "Register");
                Task.Run(() => CommonUtilites.UpdateNotification(reg.ID, DeviceID, "Register", null, Email));
            }
            HttpClientContext.Add("Email",/* DeviceID*/Email);
            result.Response = validationMsg[ResponseCode.Success].Result;
            return result;
        }

        public ResponseResult SendVerifyCodeToEmail(string Email, int? RegistarionId, string deviceID)
        {
            string code = CommonUtilites.GeneratePin();
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            param.Add(new @params { key = "email", value = Email });
            param.Add(new @params { key = "code", value = code });
            string Url = deepLinkingGeneration.GetDeepLinking("email_verification", "verify_email", param);
            HttpClientContext.Add("URl_VerificationCode_DP", Url);
            HttpClientContext.Add("uniqueDeviceId", deviceID);
            HttpClientContext.Add("ResponseCode", "9");
            using (WSCEntities db = new WSCEntities())
            {
                var allUserCodes = db.VerifyEmail.Where(z => z.AccountID == RegistarionId);
                db.VerifyEmail.RemoveRange(allUserCodes);
                if (RegistarionId == null)
                {
                    var user = db.Registration.FirstOrDefault(z => z.Email == Email);
                    if (user != null)
                        RegistarionId = user.ID;
                    else
                        return (new ValidationMsg())[ResponseCode.EmailNotregistered].Result;
                }
                //ADD RECORD TO VERFICATION TABLE
                Verification verficationTbl = (new Verification
                {
                    RegID = RegistarionId,
                    Code = code,
                    CodeDateTime = DateTime.Now,
                    MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.resetPassword,
                    ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                    Status = 1
                });
                db.Verification.Add(verficationTbl);
                db.SaveChanges();
                return (new ValidationMsg())[ResponseCode.Success].Result;
            }
        }

        public ResponseResult ConfirmRegistrationEmail(string Email, string Key)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.FirstOrDefault(z => z.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase));
                var verifyEmail = user.VerifyEmail.FirstOrDefault();
                if (verifyEmail != null)
                {
                    if (user.VerifyEmail.FirstOrDefault().Code == Key)
                    {
                        verifyEmail.IsVerified = true;
                        db.SaveChanges();
                        return (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    return (new ValidationMsg())[ResponseCode.InvalidCode].Result;
                }
                return (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
        }

        public ResponseResult RegisterByMSISDN(string MSISDN, string Email, string password, string OTP)
        {
            string ProductCode = "1";
            int RegistarionId = 0;
            ResponseResult result = new ResponseResult();
            string ChannelID = HttpClientContext.Get("ChannelID");
            string DeviceID = HttpClientContext.Get("Virgin-Device-Id");
            string brand = HttpClientContext.Get("Virgin-Brand");
            ProductCode = brand != null && brand.ToLower() == "friendi" ? "5" : "1";

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    //check verificatioon otp
                    bool allowTestOTP = bool.Parse(ConfigurationManager.AppSettings["AllowTestEnviromentRegisterationOTP"]);
                    string TestOTP = ConfigurationManager.AppSettings["TestEnviromentRegisterationOTP"];
                    VerificationOTP verficationOTPTbl = db.VerificationOTP.Where(p => p.MSISDN == MSISDN && p.ExpiryDate > DateTime.Now).FirstOrDefault();
                    if ((allowTestOTP && TestOTP == OTP) || verficationOTPTbl != null)
                    {
                        if ((allowTestOTP && TestOTP == OTP) || (verficationOTPTbl.Code == OTP && verficationOTPTbl.ExpiryDate > DateTime.Now && verficationOTPTbl.Status == 1))
                        {
                            var ExsistingNumber = db.Booked_Numbers.Where(z => z.BookedNumber.Equals(MSISDN, StringComparison.CurrentCultureIgnoreCase) && z.ReservationStatus == (int)ReservationType.commit).FirstOrDefault();
                            var exisitingReg = db.Registration.FirstOrDefault(p => p.Email == Email && p.IsActive == true);
                            if (ExsistingNumber != null)
                            {
                                result = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyRegistered].Result;
                                return result;
                            }
                            else if (exisitingReg != null)
                            {
                                List<Booked_Numbers> bookednumber = db.Booked_Numbers.Where(x => x.RegId == exisitingReg.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && (x.BookingExpiryDate > DateTime.Now || x.BookingStatus == 1)).ToList();
                                if (bookednumber == null || bookednumber.Count == 0)
                                {
                                    List<Booked_Numbers> canceledNumbers = db.Booked_Numbers.Where(x => x.RegId == exisitingReg.ID && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList();
                                    if (canceledNumbers != null && canceledNumbers.Count > 0) canceledNumbers.ForEach(x => x.Email = string.Empty);
                                    exisitingReg.Email = string.Empty;
                                    exisitingReg.DeviceId = string.Empty;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    result = (new ValidationMsg())[ResponseCode.registeredEmail].Result;
                                    return result;
                                }
                            }
                            IRestResponse response = null;
                            RestClient client1 = new RestClient(ConfigurationManager.AppSettings["SCAPIBaseCheckURL"]);
                            RestRequest request = new RestRequest(ConfigurationManager.AppSettings["CheckApiURL"], Method.POST);
                            request.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                            request.AddHeader("Channelid", ChannelID);
                            request.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                            request.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                            request.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                            request.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                            request.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                            request.AddParameter("Email", Email, ParameterType.QueryString);
                            response = client1.Execute(request);
                            var responseResult = new { ErrorCode = "", ErrorMessage = "" };
                            dynamic checkResponse = JsonConvert.DeserializeObject(response.Content, responseResult.GetType());
                            if (checkResponse.ErrorCode == "-3")
                            {
                                string subscriptionType = null;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);
                                if (!_lstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                {
                                    result = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotDigital].Result;
                                    return result;
                                }
                                string value;
                                int PropertyValue = NobillCustomerDetails.GetPropertyValue(MSISDN, "ProductCode", out value);
                                if (value != null)
                                    ProductCode = value;
                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    ActivationDetailsResponse CRMResp = CRMWrapper.GetActivationDetails(NobillAccountNo);
                                    if (CRMResp != null && !string.IsNullOrEmpty(CRMResp.ContactID))
                                    {
                                        Registration reg = new Registration
                                        {
                                            Email = Email,
                                            AcountStatus = (int)StatusCode.RegisteredInWSC,
                                            DateTime = DateTime.Now,
                                            IsActive = true,
                                            ChannelID = ChannelID,
                                            Password = (string.IsNullOrWhiteSpace(password) ? null : CommonSecurity.EncryptPassword(password)),
                                            DeviceId = DeviceID,
                                            AccountNumber = CRMResp.AccountNo,
                                            CustomerID = CRMResp.ContactID,
                                            ProductCode = ProductCode,//the customer is already active no need to select the product
                                            IsEmailValidated = true,
                                        };
                                        reg.Booked_Numbers.Add(new Booked_Numbers
                                        {
                                            BookedNumber = MSISDN,
                                            BookingStatus = 1,
                                            ReservationStatus = (int)ReservationType.commit,
                                            Email = Email,
                                            RedemptionTime = DateTime.Now,
                                            UserIP = HttpClientContext.Get("UserIP"),
                                            VanityLevelId = 1,
                                            ProductCode = ProductCode,//the customer is already active no need to select the product
                                            IsPrimary = true
                                        });
                                        db.Registration.Add(reg); db.SaveChanges(); RegistarionId = reg.ID;

                                        //--------------------check Contact CustomerContactInfo ------// 
                                        CustomerContactInfo customerContactInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == reg.ID);
                                        if (customerContactInfo == null && !string.IsNullOrEmpty(CRMResp.ContactNumber))
                                        {
                                            new CustomerContactInfo()
                                            {
                                                ContactNumber = CRMResp.ContactNumber,
                                                RegId = reg.ID,
                                                SubmitTime = DateTime.Now,
                                            };
                                            db.SaveChanges();
                                        }

                                    }
                                }
                            }
                            else
                            {
                                result.Code = int.Parse(checkResponse.ErrorCode);
                                result.ErrorMessage = checkResponse.ErrorMessage;
                                result.IsSuccess = false;
                                return result;
                            }
                        }
                        else
                        {
                            result = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                            return result;
                        }
                    }
                    else
                    {
                        result = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    result = validationMsg[ResponseCode.LpGeneralerror].Result;
                    return result;
                }
                //------ validate customer promocodes -------------------------------------
                RedeemCustomerPromosOnSignUp(db, MSISDN, RegistarionId);
                //------end validate customer promocodes -------------------------------------
                string BookedNumber = string.Empty;
                Registration regUsingDeviceID = db.Registration.FirstOrDefault(p => p.DeviceId == DeviceID && p.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                if (regUsingDeviceID != null)
                {
                    BookedNumber = regUsingDeviceID.Booked_Numbers.Where(p => p.RegId == regUsingDeviceID.ID && p.ReservationStatus == (int)ReservationType.initial).Select(x => x.BookedNumber).FirstOrDefault();
                    if (BookedNumber == null) BookedNumber = string.Empty;
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                Task.Run(() => CommonUtilites.UpdateNotification(RegistarionId, DeviceID, "Register"));
            }
            HttpClientContext.Add("uniqueDeviceId", Email);
            //checking if this customer have plan or not for notification request
            using (POPlanServices planServices = new POPlanServices())
            {
                Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                var current = planServices.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                if (current != null && current.CustomerServices != null && current.CustomerServices.Any(p => p.ServiceChargingType == eServiceChargingType.RenewableBundle))
                {
                    HttpClientContext.Add("ResponseCode", "ConfirmedWelcomeWithPlan");
                }
                else
                {
                    HttpClientContext.Add("ResponseCode", "ConfirmedWelcomeWithoutPlan");
                }
            }
            result = validationMsg[ResponseCode.Success].Result;
            return result;
        }

        private void RedeemCustomerPromosOnSignUp(WSCEntities db, string MSISDN, int RegistarionId)
        {
            try
            {
                //---------------------------------------------- CVM Integration ---------------------------------------------------------------------------------

                var client = new RestClient(CVMBaseUrl);
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/xml");
                request.AddHeader("Authorization", "Basic YWRtaW46QGRtaW4xMA==");
                request.AddParameter("application/xml", "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>\r\n<methodCall>\r\n<methodName>campaignmanager.getSubscribersCampaigns</methodName>\r\n<params>\r\n<param>\r\n<value>\r\n<authentication>\r\n<login>" + ConfigurationManager.AppSettings["CVMUserName"] + "</login>\r\n<password>" + ConfigurationManager.AppSettings["CVMPassword"] + "</password>\r\n</authentication>\r\n</value>\r\n</param>\r\n<param>\r\n<value>\r\n<string>" + MSISDN + "</string>\r\n</value>\r\n</param>\r\n<param>\r\n<value>\r\n<filterParameters>\r\n</filterParameters>\r\n</value>\r\n</param>\r\n</params>\r\n</methodCall>\r\n", ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);
                response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string ResponseContent = response.Content;
                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(ResponseContent);

                    string json = JsonConvert.SerializeXmlNode(doc);



                }

                //------------------------------------------------------------------------------------------------------------------------------------------------

                Booked_Numbers bookednumber = db.Booked_Numbers.Where(x => x.BookedNumber == MSISDN && x.RegId == RegistarionId).FirstOrDefault();
                if (bookednumber == null) return;
                List<CustomerPromoCodes> customerPromoCodes = db.CustomerPromoCodes.Where(x => x.MSISDN == MSISDN && x.PromoCode.ExpiryDate > DateTime.Now && x.PromoCode.PromoTypeID == (int)PromoTypeEnums.SignUpPromo).ToList();
                if (customerPromoCodes.Count == 0) return;
                using (POPlanServices poPlanService = new POPlanServices())
                {
                    List<PromoCode> promoCodes = customerPromoCodes.Select(x => x.PromoCode).ToList();
                    List<int> ServiceId = null; Core.POPlanServices.ResultCode resultCode = new Core.POPlanServices.ResultCode();
                    foreach (PromoCode promocode in promoCodes)
                    {
                        PromotionBenefit redeemPromotionResult = poPlanService.RedeemPromotion(Convert.ToInt16(bookednumber.ProductCode), Convert.ToInt16(promocode.PromoID), promocode.PluginCode, MSISDN, ServiceId, out resultCode);
                        if (resultCode.ErrorCode == "000")
                        {
                            CustomerPromoCodes CustomerPromoCode = customerPromoCodes.Where(x => x.PromoCodeID == promocode.ID).First();
                            CustomerPromoCode.IsUsed = true;
                            db.SaveChanges();
                        }
                        else//log error that the promo code is not redeemed correctly.......................
                        {
                            Core.Logs.Logs.IntegrationError("RedeemPromotion", string.Format("Could not Redeem the Promotion PluginCode ({0}) during registration for the MSISDN ({1})", promocode.PluginCode, MSISDN), null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("RedeemPromotion", string.Format("Could not Redeem the Promotion during registration for the MSISDN ({0}) due to this error: ({1})", MSISDN, (ex.InnerException != null ? ex.InnerException.Message : ex.Message)), null);
            }
        }




    }
}