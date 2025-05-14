using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using System.Configuration;
using LP.WSC.Micro.DataContact.Register;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core.POPlanServices;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.GetPlans;
using static LP.WSC.Core.CRMIntegration.CRMEnums;
using System.Diagnostics;

namespace LP.WSC.Micro.Register.API
{
    public class RegisterOperation
    {
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private static List<string> _lstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["DigitalSubsriptionTypes"]?.Split(',').ToList();

        private static List<string> DigitalSubsriptionFor5GTypes = ConfigurationManager.AppSettings["DigitalSubsriptionFor5GTypes"]?.Split(',').ToList();

        private static string Domain = ConfigurationManager.AppSettings["Domain"].ToString();
        private ValidationMsg validationMsg = new ValidationMsg();

        public booleanResult Register(string Email, string password, string lang, string ChannelID, string DeviceID, bool isSocial)
        {
            var UserAgent = HttpClientContext.Get("User-Agent");
            var Appversion = HttpClientContext.Get("Appversion");
            //string Lang1 = HttpClientContext.Get(" Virgin-Lan");   
            HttpClientContext.Add("Virgin-Device-Id", DeviceID);
            string VDeviceID = HttpClientContext.Get("Virgin-Device-Id");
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
            Stopwatch processStopwatch = null;

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    regUsingDeviceID = db.Registration.FirstOrDefault(p => p.DeviceId == DeviceID && p.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    processStopwatch = new Stopwatch();
                    processStopwatch.Start();

                    AddCustomerResponse AddCusomer = CRMWrapper.AddCusomer(new AddCustomerRequest() { emailaddress = Email });
                    CRMWrapper.UpdateCustomer(new UpdateCustomerRequest());

                    processStopwatch.Stop();
                    LP.WSC.Core.Logs.Logs.Information("AddCusomer Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");

                    //if (AddCusomer.StatusCode != (int)processStopwatch.ElapsedMilliseconds(int)CRMEnums.CRM_Response.Success || AddCusomer.Data == null || string.IsNullOrEmpty(AddCusomer.Data.ContactId) || string.IsNullOrEmpty(AddCusomer.Data.AccountNo))
                    //{
                    // if the user regist with email have  no number commited or initial the api will delet the email from the crm and regist Again for the new user and delete the email for the old user
                    var registration = db.Registration.FirstOrDefault(x => x.Email == Email);
                    if (registration != null)
                    {

                        List<Booked_Numbers> bookednumber = db.Booked_Numbers.Where(x => x.RegId == registration.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && (x.BookingExpiryDate > DateTime.Now || x.BookingStatus == 1)).ToList();
                        if (bookednumber == null || bookednumber.Count <= 0)
                        {

                            if (!(db.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.Termination && x.RegId == registration.ID)))
                            {
                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = registration.CustomerID, AccountNo = registration.AccountNumber, Action_Level = (int)Action_Level.Account });
                                processStopwatch.Stop();
                                LP.WSC.Core.Logs.Logs.Information("CleanupOnboardingActivation Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                                if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success) /*|| DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))*/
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

                                    processStopwatch = new Stopwatch();
                                    processStopwatch.Start();
                                    AddCusomer = CRMWrapper.AddCusomer(new AddCustomerRequest() { emailaddress = Email });
                                    processStopwatch.Stop();
                                    LP.WSC.Core.Logs.Logs.Information("AddCusomer Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                                    if (AddCusomer.StatusCode == (int)CRMEnums.CRM_Response.Success || AddCusomer.Data != null || !string.IsNullOrEmpty(AddCusomer.Data.ContactId) || !string.IsNullOrEmpty(AddCusomer.Data.AccountNo))
                                    {
                                        registration.Email = string.Empty;
                                        registration.DeviceId = string.Empty;
                                        processStopwatch = new Stopwatch();
                                        processStopwatch.Start();
                                        db.SaveChanges();
                                        processStopwatch.Stop();
                                        LP.WSC.Core.Logs.Logs.Information("db SaveChanges Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                                    }
                                    else
                                    {
                                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                                        result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                                        return result;
                                    }

                                }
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

                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                db.SaveChanges();
                                processStopwatch.Stop();
                                LP.WSC.Core.Logs.Logs.Information("db SaveChanges Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");

                            }


                        }
                        else
                        {
                            //LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                            result.Response = validationMsg[ResponseCode.ThisEmailAlreadyExists].Result;
                            return result;
                        }
                    }
                    else if (AddCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || AddCusomer.Data == null || string.IsNullOrEmpty(AddCusomer.Data.ContactId) || string.IsNullOrEmpty(AddCusomer.Data.AccountNo))
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                        result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                        return result;
                    }


                    //}

                    //-------prodact code By Type -----------
                    string brand = HttpClientContext.Get("Virgin-Brand");
                    string process = "Virgin";
                    if (brand != null && brand.ToLower() == "friendi")
                        process = "Friendi";

                    else
                        process = "Virgin";
                    //POPlanServices client = new POPlanServices();


                    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                    dicSelectorConfig["Brand"] = process;
                    //---------------------------------------
                    //customerDetails["DeviceID"] = DeviceID;
                    product = cleint.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });

                    processStopwatch.Stop();
                    LP.WSC.Core.Logs.Logs.Information("PO SelectProducts Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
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
                        //reg.ProductCode = productList.FirstOrDefault().ProductCode.ToString();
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

                   
                    db.SaveChanges();


                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["UpdateCRMOnboardingStatusForKuwait"]))
                    {
                        #region Update CRM Onboarding Status

                        string Channel = HttpClientContext.Get(ChannelID);
                        string CRMOnboardingType = ConfigurationManager.AppSettings["CRMOnboardingStatus_Type"];
                        string CRMChannel = ConfigurationManager.AppSettings["CRMOnboardingStatus_Channel"];
                        string CRMBooking = ConfigurationManager.AppSettings["CRMOnboardingStatus_NumberBooking"];
                        string CRMPlans = ConfigurationManager.AppSettings["CRMOnboardingStatus_SelectedPlans"];

                        Booked_Numbers number = db.Booked_Numbers.Where(n => n.RegId == reg.ID && n.ReservationStatus == 1 && n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                        //if (number != null)
                        //{
                        //    number.ProductCode = prodactcode;
                        //}
                        processStopwatch = new Stopwatch();
                        processStopwatch.Start();
                        db.SaveChanges();
                        processStopwatch.Stop();
                        LP.WSC.Core.Logs.Logs.Information("db SaveChanges Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                        UserSelectedPlan plan = db.UserSelectedPlan.Where(p => p.RegId == reg.ID).FirstOrDefault();

                        processStopwatch = new Stopwatch();
                        processStopwatch.Start();
                        CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMOnboardingType, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Normal On-Boarding" });
                        processStopwatch.Stop();
                        LP.WSC.Core.Logs.Logs.Information("CRMFlowStatus Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                        processStopwatch = new Stopwatch();
                        processStopwatch.Start();
                        CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMChannel, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = Channel });
                        processStopwatch.Stop();
                        LP.WSC.Core.Logs.Logs.Information("CRMFlowStatus Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                        if (number != null)
                        {
                            processStopwatch = new Stopwatch();
                            processStopwatch.Start();
                            CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMBooking, customerjourneystatusdate = number.ReservationTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Number: " + number.BookedNumber + ", Vanity: " + number.VanityLevels.Description });
                            processStopwatch.Stop();
                            LP.WSC.Core.Logs.Logs.Information("CRMFlowStatus Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                        }
                        if (plan != null)
                        {
                            var PlanDetails = new List<LP.WSC.Core.POPlanServices.Service>();
                            using (PlanServiceClient client = new PlanServiceClient())
                            {
                                List<int> ListIDs = plan.SubscriptionTypeIDs.ToIntegerList();
                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                PlanDetails = client.GetServices(new ServiceRequest { ServiceIds = ListIDs, IncludeDisabledServices = true });
                                processStopwatch.Stop();
                                LP.WSC.Core.Logs.Logs.Information("PO GetServices Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                            }
                            if (PlanDetails.Count > 0)
                            {
                                List<String> ListOfPlanIds = new List<string>();
                                foreach (var Servic in PlanDetails)
                                {
                                    ListOfPlanIds.Add(Servic.Name);
                                }
                                string strListOfPlan = string.Join(",", ListOfPlanIds);
                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMPlans, customerjourneystatusdate = plan.CreationDate.ToString("dd/MM/yyyy HH:mm:ss"), description = strListOfPlan });
                                processStopwatch.Stop();
                                LP.WSC.Core.Logs.Logs.Information("CRMFlowStatus Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                            }
                            else
                            {
                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMPlans, customerjourneystatusdate = plan.CreationDate.ToString("dd/MM/yyyy HH:mm:ss"), description = plan.SubscriptionTypeIDs });
                                processStopwatch.Stop();
                                LP.WSC.Core.Logs.Logs.Information("CRMFlowStatus Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                            }
                        }
                        else
                        {
                            processStopwatch = new Stopwatch();
                            processStopwatch.Start();
                            CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMPlans, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), description = "PAYG" });
                            processStopwatch.Stop();
                            LP.WSC.Core.Logs.Logs.Information("CRMFlowStatus Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                        }

                        #endregion Update CRM Onboarding Status 

                        #region Update CRM Customer
                        try
                        {
                            var identity = db.UserIdentity.Include("IdentityImages").FirstOrDefault(x => x.RegId == reg.ID);
                            var identityAddress = identity?.IdentityAddresses.FirstOrDefault();
                            if (identity != null)
                            {
                                List<Documents> docs = new List<Documents>();



                                foreach (var image in identity.IdentityImages)
                                    docs.Add(new Documents { DocumentType = Enum.GetName(typeof(IdentityImageType), image.Type), Key = image.Base64String });

                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                //if (identity.Provider == 2)
                                //{
                                //    PACIRequests PACIRequest = db.PACIRequests.FirstOrDefault(x => x.RegId == reg.ID && x.IsActive);
                                //    string _verificationchannel;
                                //    if (PACIRequest.VerificationLevel == 30)
                                //    {
                                //        _verificationchannel = "High";
                                //    }
                                //    else if (PACIRequest.VerificationLevel == 20)
                                //    {
                                //        _verificationchannel = "Medium";
                                //    }
                                //    else if (PACIRequest.VerificationLevel == 10)
                                //    {
                                //        _verificationchannel = "Low";
                                //    }
                                //    else
                                //    {
                                //        _verificationchannel = "None";
                                //    }

                                //    CRMWrapper.UpdateCustomer(new UpdateCustomerRequest()
                                //    {
                                //        contactid = reg.CustomerID,
                                //        emailaddress = reg.Email,
                                //        mobilephone = identity.ContactNumber,
                                //        firstname = identity.FirstName,
                                //        lastname = identity.LastName,
                                //        idnumber = identity.IDNumber,
                                //        idtype = identity.IDType.ToString(),
                                //        nationality = identity.NationalityName,
                                //        GenderCode = identity.Gender.GetValueOrDefault().ToString(),
                                //        birthdate = identity.DateOfBirth.GetValueOrDefault(),
                                //        expirydate = identity.ExpiryDate.GetValueOrDefault(),
                                //        issueddate = Convert.ToDateTime(identity.DateOfBirth),
                                //        verificationdate = PACIRequest.CallBackTime ?? DateTime.Now,
                                //        verificationstatus = "Verified",
                                //        verificationchannel = "SC-PACI-" + _verificationchannel,
                                //        LanguagePreference = lang,
                                //        Document = docs,
                                //        Governerate = identityAddress?.Governorates.Name,
                                //        Area = identityAddress?.GovernorateAreas.Name,
                                //        BlockNumber = identityAddress?.Block,
                                //        BuildingNumber = identityAddress?.Building,
                                //        FloorNumber = identityAddress?.Floor,
                                //        PaciBuildingNumber = identity?.PACINumber,
                                //        StreetName = identityAddress?.Street,
                                //        address = identityAddress?.Governorates.Name + " - " + identityAddress?.GovernorateAreas.Name + " - " + identityAddress?.Street,
                                //    });
                                //}
                                //else
                                //{
                                //    CRMWrapper.UpdateCustomer(new UpdateCustomerRequest()
                                //    {
                                //        contactid = reg.CustomerID,
                                //        emailaddress = reg.Email,
                                //        mobilephone = identity.ContactNumber,
                                //        firstname = identity.FirstName,
                                //        lastname = identity.LastName,
                                //        idnumber = identity.IDNumber,
                                //        idtype = identity.IDType.ToString(),
                                //        nationality = identity.NationalityName,
                                //        GenderCode = identity.Gender.GetValueOrDefault().ToString(),
                                //        birthdate = identity.DateOfBirth.GetValueOrDefault(),
                                //        expirydate = identity.ExpiryDate.GetValueOrDefault(),
                                //        issueddate = Convert.ToDateTime(identity.DateOfBirth),
                                //        LanguagePreference = lang,
                                //        Document = docs,
                                //        Governerate = identityAddress?.Governorates.Name,
                                //        Area = identityAddress?.GovernorateAreas.Name,
                                //        BlockNumber = identityAddress?.Block,
                                //        BuildingNumber = identityAddress?.Building,
                                //        FloorNumber = identityAddress?.Floor,
                                //        PaciBuildingNumber = identity?.PACINumber,
                                //        StreetName = identityAddress?.Street,
                                //        address = identityAddress?.Governorates.Name + " - " + identityAddress?.GovernorateAreas.Name + " - " + identityAddress?.Street,

                                //    });
                                //}
                            }
                            processStopwatch.Stop();
                            LP.WSC.Core.Logs.Logs.Information("CRM UpdateCustomer Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                        }
                        catch { }
                        #endregion
                    }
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

                    // update bookednumber
                    Booked_Numbers booked = db.Booked_Numbers.Where(x => x.ReservationStatus == 1 && x.RegId == regUsingDeviceID.ID).FirstOrDefault();
                    if (booked != null)
                    {
                        booked.RegId = reg.ID;
                        booked.Email = reg.Email;
                    }
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                // CommonUtilites.UpdateNotification(reg.ID, /*DeviceID*/Email, "Register");
                Task.Run(() => CommonUtilites.UpdateNotification(reg.ID, DeviceID, "Register", null, Email));
            }

            HttpClientContext.Add("Email",/* DeviceID*/Email);
            HttpClientContext.Add("Lang", lang);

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

        //public ResponseResult ConfirmRegistrationOTP(string MSISDN)
        //{
        //    int regId;
        //    string verficationCode = string.Empty;
        //    NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails;
        //    ResponseResult Response = new ResponseResult();
        //    if (!MSISDN.StartsWith(COUNTRY_CODE))
        //    {
        //        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    }

        //    int customerDetails = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDataDetails);
        //    if (customerDetails == 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {

        //            var user1 = db.Booked_Numbers.FirstOrDefault(z => z.BookedNumber.Equals(MSISDN) && z.ReservationStatus == 3);
        //            var user = db.Registration.FirstOrDefault(y => y.ID == user1.RegId);
        //            if (string.IsNullOrEmpty(user.Password) && string.IsNullOrEmpty(user.Email))
        //            {
        //                regId = user.ID;

        //                #region --------- Save Registration OTP and Generate verficationCode ----------


        //                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ConfirmRegistrationOTP);
        //                if (ExistVerification != null)
        //                    verficationCode = ExistVerification.Code;
        //                else
        //                {
        //                    verficationCode = CommonUtilites.GeneratePin();
        //                    //ADD RECORD TO VERFICATION TABLE
        //                    Verification verficationTbl = (new Verification
        //                    {
        //                        RegID = regId,
        //                        Code = verficationCode,
        //                        CodeDateTime = DateTime.Now,
        //                        MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.ConfirmRegistrationOTP,
        //                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
        //                        Status = 1
        //                    });
        //                    db.Verification.Add(verficationTbl);
        //                    db.SaveChanges();
        //                }



        //                #endregion --------- Save Registration OTP and Generate verficationCode ----------


        //                HttpClientContext.Add("ResponseCode", "OTP");
        //                HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                HttpClientContext.Add("VerficationCode", verficationCode);

        //                return (new ValidationMsg())[ResponseCode.Success].Result;

        //            }

        //            return (new ValidationMsg())[ResponseCode.ThisNumberAlreadyRegistered].Result;
        //        }
        //        return (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

        //    }

        //}

        public ResponseResult RegisterByMSISDN(string MSISDN, string Email, string password, string OTP, string lang)
        {
            string ProductCode = "1";
            AvailablePlansResponse availableAllPlans = new AvailablePlansResponse();
            ResultCode resultCode = new ResultCode();
            CustomerSubscriptionInfo currents = null;
            Registration reg = new Registration();
            Registration regUsingDeviceID = null;
            int RegistarionId = 0;
            ResponseResult result = new ResponseResult();
            string ChannelID = HttpClientContext.Get("ChannelID");
            string DeviceID = HttpClientContext.Get("Virgin-Device-Id");
            string brand = HttpClientContext.Get("Virgin-Brand");

            if (brand != null && brand.ToLower() == "friendi")
                ProductCode = "5";

            else
                ProductCode = "1";



            string subscriptionType = null;
            using (WSCEntities db = new WSCEntities())
            {
                try
                {

                    regUsingDeviceID = db.Registration.FirstOrDefault(p => p.DeviceId == DeviceID && p.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");

                    if (!MSISDN.StartsWith(COUNTRY_CODE))
                    {
                        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                    }

                    if (MSISDN.Length > 12 && ProductCode == "1" && !MSISDN.Remove(0, 3).StartsWith("57"))
                        ProductCode = "8";

                    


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
                                    if (canceledNumbers != null && canceledNumbers.Count > 0)
                                    {
                                        foreach (Booked_Numbers canceledNumber in canceledNumbers)
                                        {
                                            canceledNumber.Email = string.Empty;
                                        }
                                    }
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

                            //Core.ActvationService.ActivationServiceClient client = new Core.ActvationService.ActivationServiceClient();
                            if (checkResponse.ErrorCode == "-3")
                            {
                                string value;
                                string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);
                               
                                int PropertyValue = NobillCustomerDetails.GetPropertyValue(MSISDN, "ProductCode", out value);
                                if (value != null)
                                    ProductCode = value;

                                //Validate the subscription type before proceed with registrtion
                                if (!_lstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                {
                                    result = (new ValidationMsg())[ResponseCode.SubscriptionTypeIsNotDigital].Result;
                                    return result;
                                }

                                //if(DigitalSubsriptionFor5GTypes.Any(s => s == subscriptionType))
                                //{
                                //    ProductCode = "8";
                                //}

                                if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                {
                                    Core.CRMIntegration.ActivationDetailsResponse CRMResp = Core.CRMIntegration.CRMWrapper.GetActivationDetails(NobillAccountNo);
                                    if (CRMResp != null && !string.IsNullOrEmpty(CRMResp.ContactID))

                                    {

                                        //Get Prodact Code forom nobill //


                                        reg = new Registration()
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
                                            ProductCode = ProductCode, //the customer is already active no need to select the product
                                            IsEmailValidated = true,
                                        };
                                        reg.Booked_Numbers.Add(
                                            new Booked_Numbers()
                                            {
                                                BookedNumber = MSISDN,
                                                BookingStatus = 1,//the customer is already active no need to select the product
                                                ReservationStatus = (int)ReservationType.commit,
                                                Email = Email,
                                                RedemptionTime = DateTime.Now,
                                                UserIP = HttpClientContext.Get("UserIP"),
                                                VanityLevelId = 1,
                                                ProductCode = ProductCode,
                                                IsPrimary = true
                                            }
                                        );
                                        db.Registration.Add(reg);
                                        db.SaveChanges();
                                        RegistarionId = reg.ID;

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
                if (regUsingDeviceID != null)
                {
                    Booked_Numbers number = regUsingDeviceID.Booked_Numbers.FirstOrDefault(p => p.RegId == regUsingDeviceID.ID && p.ReservationStatus == (int)ReservationType.initial);
                    if (number != null)
                        BookedNumber = number.BookedNumber;
                    HttpClientContext.Add("BookedNumber", BookedNumber);
                }
                Task.Run(() => CommonUtilites.UpdateNotification(reg.ID, DeviceID/*Email*/, "Register"));
                //CommonUtilites.CallNotification("Register", null, Email, "Register");
            }
            HttpClientContext.Add("uniqueDeviceId", Email);

            ///checking if this customer have plan or not for notification request


            using (POPlanServices planServices = new POPlanServices())
            {


                var current = planServices.GetCustomerSubscriptionInfo(MSISDN, out resultCode);
                if (current != null && current.CustomerServices != null && current.CustomerServices.Any(p => p.ServiceChargingType == eServiceChargingType.RenewableBundle))
                {
                    planServices.UpdateCustomerInfo(new SRECustomerInfo { MSISDN = MSISDN, Email = Email }, out resultCode);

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




        //public ResponseResult SendOTPCodeToMSISDN(string MSISDN)
        //{
        //    int regId;
        //    string verficationCode = string.Empty;
        //    NobillCommunicator.VMNobillAPIs.CustomerData customerDataDetails;
        //    ResponseResult Response = new ResponseResult();
        //    if (!MSISDN.StartsWith(COUNTRY_CODE))
        //    {
        //        MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
        //    }

        //    int customerDetails = NobillCustomerDetails.GetCustomerData(MSISDN, out customerDataDetails);
        //    if (customerDetails == 0)
        //    {
        //        using (WSCEntities db = new WSCEntities())
        //        {

        //            var user1 = db.Booked_Numbers.FirstOrDefault(z => z.BookedNumber.Equals(MSISDN) && z.ReservationStatus == 3);
        //            var user = db.Registration.FirstOrDefault(y => y.ID == user1.RegId);
        //            if (string.IsNullOrEmpty(user.Password) && string.IsNullOrEmpty(user.Email))
        //            {
        //                regId = user.ID;

        //                #region --------- Save Registration OTP and Generate verficationCode ----------


        //                Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ConfirmRegistrationOTP);
        //                if (ExistVerification != null)
        //                    verficationCode = ExistVerification.Code;
        //                else
        //                {
        //                    verficationCode = CommonUtilites.GeneratePin();
        //                    //ADD RECORD TO VERFICATION TABLE
        //                    Verification verficationTbl = (new Verification
        //                    {
        //                        RegID = regId,
        //                        Code = verficationCode,
        //                        CodeDateTime = DateTime.Now,
        //                        MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.ConfirmRegistrationOTP,
        //                        ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
        //                        Status = 1
        //                    });
        //                    db.Verification.Add(verficationTbl);
        //                    db.SaveChanges();
        //                }



        //                #endregion --------- Save Registration OTP and Generate verficationCode ----------


        //                HttpClientContext.Add("ResponseCode", "OTP");
        //                HttpClientContext.Add("uniqueDeviceId", MSISDN);
        //                HttpClientContext.Add("VerficationCode", verficationCode);

        //                return (new ValidationMsg())[ResponseCode.Success].Result;

        //            }

        //            return (new ValidationMsg())[ResponseCode.ThisNumberAlreadyRegistered].Result;

        //        }




        //    }
        //    return (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

        //}

        private void RedeemCustomerPromosOnSignUp(WSCEntities db, string MSISDN, int RegistarionId)
        {
            try
            {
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

        public GenerateEmailByMSISDNResponse GenerateEmailByMSISDN(string MSISDN)
        {
            string regId = (string)HttpClientContext.Get("RegId");

            string ChannelID = HttpClientContext.Get("ChannelID");
            string Email;
            GenerateEmailByMSISDNResponse results = new GenerateEmailByMSISDNResponse();
            if (MSISDN != null)
            {
                Email = MSISDN + Domain;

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
                WSCEntities db = new WSCEntities();
                if (checkResponse.ErrorCode == "-3" && !db.Registration.Any(x => x.Email == Email))
                {
                    results.Email = Email;
                    results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return results;
                }
                else
                {
                    Email = MSISDN + "_" + regId + Domain;
                    results.Email = Email;
                    results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return results;
                }
            }
            else
            {

                results.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                return results;
            }
        }


        public booleanResult RegisterWithoutCRM(string Email, string password, string lang, string ChannelID, string DeviceID, bool isSocial, string productCode)
        {
            var UserAgent = HttpClientContext.Get("User-Agent");
            var Appversion = HttpClientContext.Get("Appversion");
            //string Lang1 = HttpClientContext.Get(" Virgin-Lan");   
            HttpClientContext.Add("Virgin-Device-Id", DeviceID);
            string VDeviceID = HttpClientContext.Get("Virgin-Device-Id");
            POPlanServices cleint = new POPlanServices();
            List<Core.ExternalProductAPIs.Product> productList = new List<Core.ExternalProductAPIs.Product>();
            Registration reg = new Registration();
            Registration regUsingDeviceID = null;
            int RegistarionId = 0;
            booleanResult result = new booleanResult();
            Dictionary<string, string> customerDetails = new Dictionary<string, string>();
            customerDetails["UserAgent"] = UserAgent;
            customerDetails["Appversion"] = Appversion;
            customerDetails["Email"] = Email;
            Stopwatch processStopwatch = null;

            using (WSCEntities db = new WSCEntities())
            {
                try
                {

                    var registration = db.Registration.FirstOrDefault(x => x.Email == Email);
                    if (registration != null)
                    {

                        List<Booked_Numbers> bookednumber = db.Booked_Numbers.Where(x => x.RegId == registration.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && (x.BookingExpiryDate > DateTime.Now || x.BookingStatus == 1)).ToList();
                        if (bookednumber == null || bookednumber.Count <= 0)
                        {

                            if (!(db.Booked_Numbers.Any(x => x.ReservationStatus == (int)ReservationType.Termination && x.RegId == registration.ID)))
                            {
                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = registration.CustomerID, AccountNo = registration.AccountNumber, Action_Level = (int)Action_Level.Account });
                                processStopwatch.Stop();
                                LP.WSC.Core.Logs.Logs.Information("CleanupOnboardingActivation Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");
                                if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success) /*|| DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))*/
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

                                    processStopwatch = new Stopwatch();
                                    processStopwatch.Start();

                                    processStopwatch.Stop();

                                }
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

                                processStopwatch = new Stopwatch();
                                processStopwatch.Start();
                                db.SaveChanges();
                                processStopwatch.Stop();
                                LP.WSC.Core.Logs.Logs.Information("db SaveChanges Time Elapsed: " + (int)processStopwatch.ElapsedMilliseconds, "RegisterTimeTracer");

                            }


                        }
                        else
                        {
                            //LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                            result.Response = validationMsg[ResponseCode.ThisEmailAlreadyExists].Result;
                            return result;
                        }
                    }



                    //}

                    //-------prodact code By Type -----------
                    string brand = HttpClientContext.Get("Virgin-Brand");
                    string process = "Virgin";
                    if (brand != null && brand.ToLower() == "friendi")
                        process = "Friendi";

                    else
                        process = "Virgin";
                    //POPlanServices client = new POPlanServices();


                    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                    dicSelectorConfig["Brand"] = process;
                    //---------------------------------------
                    //customerDetails["DeviceID"] = DeviceID;
                    // productList = cleint.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });

                    string prodactcode = productCode;
                    if (!string.IsNullOrEmpty(DeviceID))
                        reg = db.Registration.FirstOrDefault(p => p.DeviceId == DeviceID && p.Email.Trim() == "");
                    else
                        reg = null;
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
                            ProductCode = productCode,
                            IsEmailValidated = true,

                        };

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
                        //reg.ProductCode = productList.FirstOrDefault().ProductCode.ToString();

                        reg.IsEmailValidated = true;
                    }
                    reg.IsEmailVerified = isSocial ? true : false;
                    db.SaveChanges();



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
            HttpClientContext.Add("Lang", lang);

            result.Response = validationMsg[ResponseCode.Success].Result;
            return result;
        }


    }
}


