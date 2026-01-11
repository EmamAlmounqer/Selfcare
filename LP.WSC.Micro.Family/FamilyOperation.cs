using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.Family.DataContract;
using VMSA.Common.AuditLog;
using System.Configuration;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SecurityManagement;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using RestSharp;
using System.Web.Script.Serialization;
using Newtonsoft.Json;
using LP.WSC.Core;
using LP.WSC.Core.POPlanServices;
using static LP.WSC.Core.CRMIntegration.CRMEnums;
using LP.WSC.Core.NotificationIntegration;
using System.IO;
using System.Text.RegularExpressions;
using System.Data.Entity;
using static LP.WSC.Core.POPlanServices.POPlanServicesDataContract;

namespace LP.WSC.Micro.Family
{
    public class FamilyOperation : OperationBase

    {
        private string ExtendedInitialReservePeriod = ConfigurationManager.AppSettings["ExtendedInitialReservePeriod"];
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int DefaultProduct = Convert.ToInt32(ConfigurationManager.AppSettings.Get("DeflateProduct") ?? "1");
        private List<int> exceptPaymentId = (ConfigurationManager.AppSettings.Get("exceptPaymentId") ?? "6").ToIntegerList();
        private List<string> ProcessRestrictionExcludedList = ConfigurationManager.AppSettings.Get("ProcessRestrictionExcludedList").ToStringList() ?? new List<string>();
        private ValidationMsg validationMsg = new ValidationMsg();
        private string APIURl = ConfigurationManager.AppSettings["APIURl"];
        private string APIKey = ConfigurationManager.AppSettings["APIKey"];
        APIResponse APIResultResponse = null;
        private string[] AcceptedEmailStatus = ConfigurationManager.AppSettings["AcceptedEmailStatus"].Split('|');
        private static string Internal_APIURl = ConfigurationManager.AppSettings["Internal_APIURl"];
        private static string TestOTP = ConfigurationManager.AppSettings["TestOTP"];
        private static bool AllowedTestOTP = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowedTestOTP"]);
        private static string _customerTagName = ConfigurationManager.AppSettings["CustomerTagName"];
        private static bool IsKSA = bool.Parse(ConfigurationManager.AppSettings["IsKSA"] ?? "false");
        private static bool IsForAuthPayment = bool.Parse(ConfigurationManager.AppSettings["IsForAuthPayment"] ?? "false");

        public CommitResult commitReservation(List<string> bookingCode)
        {
            CommitResult commitResult = new CommitResult();
            Family numberBookingObj = new Family();
            RegexUtilities regexUtilities = new RegexUtilities();

            int responseCode = 0;
            string errorMsg = string.Empty;
            string Email = string.Empty;



            commitResult = numberBookingObj.commitReservation(bookingCode, out responseCode);
            errorMsg = commitResult.Response.ErrorMessage;
            if (commitResult != null && responseCode == 1)
                commitResult.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            else if (commitResult != null && responseCode == 2)
                commitResult.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
            else if (commitResult != null && responseCode == 4)
                commitResult.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (commitResult != null && responseCode == 5)
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                commitResult.Response.ErrorMessage = errorMsg;
            }
            else if (commitResult != null && responseCode == 6)
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                commitResult.Response.ErrorMessage = errorMsg;
            }
            else if (commitResult != null && responseCode == 7)
                commitResult.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;

            else if (commitResult != null && responseCode == 8)
                commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentUnderProcessing].Result;
            else if (commitResult != null && responseCode == 9)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseenteralias].Result;
            else if (commitResult != null && responseCode == 10)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseenterpaymenttype].Result;
            else if (commitResult != null && responseCode == 11)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Thisreservationalreadycommitedbutwaitingpayment].Result;
            else if (commitResult != null && responseCode == 12)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseentercorrectpaymenttype].Result;
            else if (commitResult != null && responseCode == -1)
                return commitResult;

            else if (commitResult != null && responseCode == 14)
                commitResult.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;


            else if (commitResult != null && responseCode == 13)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (commitResult != null && responseCode == 15)
                commitResult.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

            else if (commitResult != null && responseCode == 100)
                return commitResult;
            else
                commitResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return commitResult;
        }

        public booleanResult Register(string Email, string lang, string ChannelID)
        {
            ResultCode resultCode;
            DateTime InitialexpiryDate = Intervalfun(ExtendedInitialReservePeriod);
            Booked_Numbers bookedNumber = new Booked_Numbers();
            Registration reg = new Registration();
            Registration regUsingDeviceID = null;
            int RegistarionId = 0;
            string Brand = "";
            booleanResult result = new booleanResult();
            RegexUtilities regUtil = new RegexUtilities();

            int regid = Convert.ToInt32(ClientContext.Instance["RegId"]);

            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    if (HttpClientContext.Get("Virgin-Brand") != null && HttpClientContext.Get("Virgin-Brand") != "")
                    {
                        Brand = HttpClientContext.Get("Virgin-Brand");
                    }
                    else
                        Brand = "Virgin";
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    //int FatherRegidInt = int.Parse(FatherRegid);
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt); // to get the crmId
                                                                                                          // var checkEmail = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1); //check if the email exist
                    var checkEmailRegistration = db.Registration.FirstOrDefault(x => x.Email == Email);
                    //if (FatherRegistration.ProductCode == null)
                    //{
                    //    FatherRegistration.ProductCode = "1";
                    //}
                    POPlanServices cleint = new POPlanServices();
                    var prodact = cleint.GetProductByCode(Int32.Parse(FatherRegistration.ProductCode), out resultCode);
                    var Category = prodact.ProductAttributes.FirstOrDefault(x => x.Key == "ProductCategory" && x.Value == "Family");
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    Dictionary<string, string> customerDetails = new Dictionary<string, string>();
                    string process = "family_new_email_onboarding";
                    Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                    dicSelectorConfig["OnBoardingSubflowName"] = process;
                    dicSelectorConfig["Brand"] = Brand;

                    product = cleint.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });

                    //customerDetails["FamilyMember"] = "true";
                    //productList = cleint.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = customerDetails });
                    string familyProduct = product.ProductCode.ToString();    //geting the product code for the family member

                    if (Category == null)
                    {
                        if (checkEmailRegistration != null)
                        {
                            List<Booked_Numbers> bookednumber = db.Booked_Numbers.Where(x => x.RegId == checkEmailRegistration.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && (x.BookingExpiryDate > DateTime.Now || x.BookingStatus == 1)).ToList();
                            if (bookednumber == null || bookednumber.Count <= 0)
                            {
                                if (checkEmailRegistration.AccountNumber == null)
                                {
                                    checkEmailRegistration.AccountNumber = bookednumber.Select(x => x.CRMAccountID).FirstOrDefault();
                                }
                                CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = checkEmailRegistration.CustomerID, AccountNo = checkEmailRegistration.AccountNumber, Action_Level = (int)Action_Level.Account });
                                if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in RegisterByMSISDN API , Email=" + checkEmailRegistration.Email, "ErrorCode: " + DeleteCusomer.StatusCode + " message: " + DeleteCusomer.Status, DeleteCusomer.Data);
                                    result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                                    return result;
                                }
                                else
                                {

                                    List<Booked_Numbers> canceledNumbers = db.Booked_Numbers.Where(x => x.RegId == checkEmailRegistration.ID && !(x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList();
                                    foreach (Booked_Numbers canceledNumber in canceledNumbers)
                                    {
                                        canceledNumber.Email = string.Empty;

                                    }

                                    checkEmailRegistration.Email = string.Empty;
                                    checkEmailRegistration.DeviceId = string.Empty;
                                    db.SaveChanges();
                                }
                            }
                            else
                            {

                                result.Response = validationMsg[ResponseCode.registeredEmail].Result;
                                return result;
                            }

                        }



                        //if (!regUtil.IsValidEmail(Email))
                        //{
                        //    result.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                        //    logindata.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                        //    return result;
                        //}

                        if (!regUtil.IsValidEmail(Email))
                        {
                            result.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                            //logindata.Response = validationMsg[ResponseCode.InvalidEmail].Result;
                            return result;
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

                            reg = db.Registration.FirstOrDefault(x => x.Email == Email);
                            if (reg == null)
                            {

                                reg = new Registration()
                                {
                                    Email = Email,
                                    AcountStatus = (int)StatusCode.RegisteredInWSC,
                                    DateTime = DateTime.Now,
                                    IsActive = true,
                                    ChannelID = ChannelID,
                                    ProductCode = product.ProductCode.ToString(),
                                    IsEmailValidated = true,

                                };

                                reg.CustomerID = FatherRegistration.CustomerID;
                                db.Registration.Add(reg);

                                string Channel = HttpClientContext.Get(ChannelID);

                                string CRMOnboardingType = ConfigurationManager.AppSettings["CRMOnboardingStatus_Type"];
                                string CRMChannel = ConfigurationManager.AppSettings["CRMOnboardingStatus_Channel"];
                                string CRMEmail = ConfigurationManager.AppSettings["CRMOnboardingStatus_FamilyEmail"];

                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMOnboardingType, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Family On-Boarding" });
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMChannel, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = Channel });
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest { contactid = reg.CustomerID.ToString(), customerjourneystatus = CRMEmail, customerjourneystatusdate = reg.DateTime?.ToString("dd/MM/yyyy HH:mm:ss"), description = "Email: " + reg.Email });
                            }
                            else
                            {

                                reg.Email = Email;
                                reg.AcountStatus = (int)StatusCode.RegisteredInWSC;
                                reg.DateTime = DateTime.Now;
                                reg.IsActive = true;
                                reg.ChannelID = ChannelID;
                                reg.ProductCode = product.ProductCode.ToString();
                                reg.CustomerID = FatherRegistration.CustomerID;
                                reg.IsEmailValidated = true;
                            }

                            db.SaveChanges();
                            RegistarionId = reg.ID;

                            CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == FatherRegidInt);
                            if (oCustomerAgeRange != null)
                            {
                                oCustomerAgeRange.SubRegId = RegistarionId;

                            }
                            db.SaveChanges();

                            Booked_Numbers booked_Number = db.Booked_Numbers.Where(x => (x.ReservationStatus.Value == 1 /*|| x.ReservationStatus.Value == 3*/) && x.RegId == FatherRegidInt).OrderByDescending(x => x.ID).FirstOrDefault();

                            if (oCustomerAgeRange != null && booked_Number != null)
                            {
                                oCustomerAgeRange.SubRegId = RegistarionId;


                                if (booked_Number != null)
                                {
                                    booked_Number.RegId = RegistarionId;
                                    booked_Number.Email = Email;
                                }
                                List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => (x.RegId == FatherRegidInt && (x.BookedNumberId == null || x.BookedNumberId == booked_Number.ID)) || x.RegId == FatherRegidInt && x.BookedNumberId == booked_Number.ID).ToList();
                                if (Customeroffer != null && Customeroffer.Count > 0)
                                {
                                    Customeroffer.ForEach(x => x.BookedNumberId = booked_Number.ID);
                                    //db.SaveChanges();
                                }

                                if (booked_Number != null)
                                {
                                    Access acces = new Access();
                                    acces.RegID = FatherRegidInt;
                                    acces.BookedNumberID = booked_Number.ID;
                                    acces.AccessTypeID = 1;
                                    acces.TagName = booked_Number.TagName;
                                    db.Access.Add(acces);
                                    //add booked Number Id in user selected plan table 
                                    UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == FatherRegidInt && x.BookedNumberId == booked_Number.ID);
                                    int newCode = 0;
                                    if (Convert.ToInt16(UserPlan.ProductCode) == 1)
                                        newCode = 2;
                                    if (Convert.ToInt16(UserPlan.ProductCode) == 10)
                                        newCode = 11;
                                    if (Convert.ToInt16(UserPlan.ProductCode) == 8)
                                        newCode = 9;

                                    if (UserPlan != null)
                                    {
                                        UserPlan.BookedNumberId = booked_Number.ID;
                                        UserPlan.RegId = RegistarionId;
                                        UserPlan.ProductCode = newCode.ToString();

                                        var ProductsCategory = System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"];
                                        POPlanServices POClient = new POPlanServices();
                                        var POFamilyProdact = POClient.GetProductsByCategory(ProductsCategory);
                                        var productcodes = POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString()).FirstOrDefault();

                                        if (UserPlan.ProductCode != null && productcodes.Contains(UserPlan.ProductCode))
                                            booked_Number.ProductCode = newCode.ToString();


                                    }
                                    booked_Number.IsPrimary = true;
                                }
                                ESimDetails SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsValid == true);
                                if (SimDetails != null)
                                {
                                    SimDetails.BookedNumberID = booked_Number.ID;
                                }
                                //-------------------ReAssigne Extras ----//
                                List<UserSelectedAddOns> userAddOns = db.UserSelectedAddOns.Where(x => x.BookedNumberId == booked_Number.ID).ToList();
                                userAddOns.ForEach(x => x.BookedNumberId = booked_Number.ID);
                                //-------------------ReAssigne Extras ----//

                                PromoForLater _promoforlater = db.PromoForLater.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegID == FatherRegidInt && x.IsReserved == true && (x.BookedNumberID == null || x.BookedNumberID == booked_Number.ID));
                                if (_promoforlater != null)
                                {
                                    _promoforlater.BookedNumberID = booked_Number.ID;
                                    _promoforlater.RegID = RegistarionId;
                                }
                                db.SaveChanges();
                            }

                            if (oCustomerAgeRange.TagName == _customerTagName)
                            {

                            }
                        }
                        else
                        {
                            result.Response.Code = int.Parse(checkResponse.ErrorCode);
                            result.Response.ErrorMessage = checkResponse.ErrorMessage;
                            result.Response.IsSuccess = false;
                            return result;
                        }


                    }



                    else
                    {
                        result.Response = validationMsg[ResponseCode.InvalidMSISDN].Result;
                        return result;
                    }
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

            }
            HttpClientContext.Add("Email", Email);
            result.Response = validationMsg[ResponseCode.Success].Result;
            return result;

        }

        public ReservationResponse Reservation(string MSISDN, string lang, string Email)
        {
            ReservationResponse Result = new ReservationResponse();
            NumberBooking_Reservation numberBookingObj = new NumberBooking_Reservation();
            int result = 0;
            string bookingCode = string.Empty;

            // int regId = -1;
            //if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            //{
            //    Email = ClientContext.Instance["Email"];
            //   // regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            //}
            string _bookingCode = string.Empty;
            string ReservationDate = string.Empty;
            bool initialreservation = numberBookingObj.InitialReservation(Email, MSISDN, lang, out _bookingCode, out ReservationDate, out result);
            Result.bookingCode = _bookingCode;
            Result.ReservationDate = ReservationDate;
            if (result == 0 && initialreservation)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (result == 1)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
                return Result;
            }
            else if (result == 2)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                return Result;
            }
            else if (result == 3)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReservedButNotCommited].Result;
                return Result;
            }
            else if (result == 4)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
                return Result;
            }
            else if (result == 5)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VanityLevelIsNotSupported].Result;
                return Result;
            }
            else if (result == 6)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                return Result;
            }
            else if (result == 7)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                return Result;
            }
            else if (result == 8)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;
                return Result;
            }
            else if (result == 9)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;
                return Result;
            }
            else if (result == 10)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Result;
            }
            else if (result == 11)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.TheVanityNumberIsNotMatchWithThePaidPlan].Result;
                return Result;
            }
            else if (result == 12)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                return Result;
            }

            else if (result == 13)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThisEmailAlreadyExists].Result;
                return Result;
            }

            else if (result == 14)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThisCustomerHasActiveNumber].Result;
                return Result;
            }

            Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return Result;
        }

        public ReservationRandomDetailsResponse ReservRandomNumber(string Email)
        {
            ReservationRandomDetailsResponse Result = new ReservationRandomDetailsResponse();
            NumberBooking_Reservation numberBookingObj = new NumberBooking_Reservation();
            int result = 0;

            int regId = -1;


            BookedNumber bookingnumber = new BookedNumber();
            bool initialreservation = numberBookingObj.ReservRandomNumber(Email, out bookingnumber, out result);
            Result.RandomNumberDetails = bookingnumber;
            if (result == 0 && initialreservation)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (result == 1)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
                return Result;
            }
            else if (result == 2)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                return Result;
            }
            else if (result == 3)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReservedButNotCommited].Result;
                return Result;
            }
            else if (result == 4)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
                return Result;
            }
            else if (result == 5)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VanityLevelIsNotSupported].Result;
                return Result;
            }
            else if (result == 6)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                return Result;
            }
            else if (result == 7)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                return Result;
            }
            else if (result == 8)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;
                return Result;
            }
            else if (result == 9)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;
                return Result;
            }
            else if (result == 10)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Result;
            }
            else if (result == 11)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Result;
            }

            else if (result == 12)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThisEmailAlreadyExists].Result;
                return Result;
            }
            else if (result == 13)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThisCustomerHasActiveNumber].Result;
                return Result;
            }
            Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return Result;
        }

        private DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }

        public booleanResult SetPrimary(string MSISDN)
        {
            ResultCode resultCode;
            List<Access> access = new List<Access>();
            booleanResult result = new booleanResult();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    //int FatherRegidInt = int.Parse(FatherRegid);
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                    var bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (bookedNumberId == null)
                    {

                        result.Response = validationMsg[ResponseCode.InvalidMSISDN].Result;
                        return result;

                    }
                    else
                    {
                        List<int> numbersforAccess = db.Access.Where(z => z.RegID == FatherRegidInt && z.AccessTypeID == 1).Select(b => b.BookedNumberID).ToList();
                        // List<Booked_Numbers> numbersWitheAcces = db.Booked_Numbers.Include("Registration").Where(y => numbersforAccess.Contains(y.ID) && (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.initial)).ToList<Booked_Numbers>();
                        List<Booked_Numbers> Numbers = db.Booked_Numbers.Where(x => x.RegId == bookedNumberId.RegId && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial)).ToList<Booked_Numbers>();
                        //if (numbersWitheAcces.Count > 0)
                        //{
                        // Numbers.AddRange(numbersWitheAcces);
                        // }


                        foreach (Booked_Numbers number in Numbers)
                        {
                            if (number.ID == bookedNumberId.ID)
                            {
                                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == number.ID);
                                bookednumber.IsPrimary = true;
                                db.SaveChanges();
                                //----------------------Update Notification engine with new Primary Number ---------------------------------------------
                                try
                                {
                                    NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                                    bool callNotification = UpdateCustomerPreferences.ToParent(bookednumber.Email, MSISDN, false);
                                }
                                catch (Exception e)
                                {

                                }
                                //---------------------Update Prodact Offering with new Primary Number--------------------------------------------------
                                POPlanServices POPlanClient = new POPlanServices();
                                POPlanClient.UpdateCustomerInfo(new SRECustomerInfo() { Email = bookednumber.Email, SponsorCustomerMSISDN = MSISDN }, out resultCode);

                            }
                            else
                            {

                                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == number.ID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                if (bookednumber != null)
                                {
                                    bookednumber.IsPrimary = false;
                                    db.SaveChanges();
                                }
                            }

                        }

                        result.Response = validationMsg[ResponseCode.Success].Result;
                        //return result;

                    }

                }
                catch (Exception ex)
                {

                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    //return result;
                }

            }
            return result;
        }

        public booleanResult UpdateTagName(string MSISDN, string Email, string TagName)
        {
            booleanResult result = new booleanResult();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    //int FatherRegidInt = int.Parse(FatherRegid);
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);

                    Booked_Numbers bookedNumberId = new Booked_Numbers();
                    if (string.IsNullOrEmpty(Email))
                    {
                        bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    }
                    else
                    {
                        bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.Email == Email);
                    }
                    if (bookedNumberId != null)
                    {
                        if (bookedNumberId.RegId == FatherRegidInt)//if for the father the tage name save in the booked number on the booked number table
                        {
                            if (!string.IsNullOrWhiteSpace(bookedNumberId.DeviceIdentifier))
                            {
                                using (Core.TraccarProxy.ServiceClient client = new Core.TraccarProxy.ServiceClient())
                                {
                                    client.UpdateDeviceAsync(new Core.TraccarProxy.Device { uniqueId = bookedNumberId.DeviceIdentifier, name = TagName });
                                }
                            }
                            CustomerAgeRange customerAgeRange = new CustomerAgeRange();
                            var assesRecord = bookedNumberId.Access.FirstOrDefault(x => x.BookedNumberID == bookedNumberId.ID && x.RegID == FatherRegidInt);
                            if (assesRecord == null)
                                customerAgeRange = db.CustomerAgeRange.FirstOrDefault(x => x.SubRegId == FatherRegidInt && x.BookedNumberId == bookedNumberId.ID);//logged by child account
                            else
                                customerAgeRange = db.CustomerAgeRange.FirstOrDefault(x => x.MainRegId == FatherRegidInt && x.BookedNumberId == bookedNumberId.ID);
                            //check CustomerAgeRange Table and update 
                            if (customerAgeRange != null)
                            {
                                customerAgeRange.TagName = TagName;
                            }
                            bookedNumberId.TagName = TagName;

                            db.SaveChanges();
                            result.Response = validationMsg[ResponseCode.Success].Result;
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(bookedNumberId.DeviceIdentifier))
                            {
                                using (Core.TraccarProxy.ServiceClient client = new Core.TraccarProxy.ServiceClient())
                                {
                                    client.UpdateDeviceAsync(new Core.TraccarProxy.Device { uniqueId = bookedNumberId.DeviceIdentifier, name = TagName });
                                }
                            }
                            var assesRecord = bookedNumberId.Access.FirstOrDefault(x => x.BookedNumberID == bookedNumberId.ID && x.RegID == FatherRegidInt);//if for the child the tage name save in the Accessmo on the booked number table
                            if (assesRecord != null)
                            {
                                CustomerAgeRange customerAgeRange = db.CustomerAgeRange.FirstOrDefault(x => x.MainRegId == FatherRegidInt && x.BookedNumberId == bookedNumberId.ID);
                                if (customerAgeRange != null)
                                {
                                    customerAgeRange.TagName = TagName;
                                }
                                bookedNumberId.TagName = TagName;
                                assesRecord.TagName = TagName;
                                db.SaveChanges();
                                result.Response = validationMsg[ResponseCode.Success].Result;

                            }


                            else
                            {

                                result.Response = validationMsg[ResponseCode.InvalidMSISDN].Result;

                            }
                        }
                    }
                    else
                    {
                        result.Response = validationMsg[ResponseCode.ThereNoBookedNumberForThisUser].Result;

                    }

                    return result;


                }

                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                    return result;
                }
            }
        }

        //public booleanResult RemoveBooking(List<string> MSISDN)
        //{
        //    booleanResult Result = new booleanResult();
        //    int regId = 0;
        //    List<Registration> UsersRegistrationDetails = null;
        //    using (WSCEntities db = new WSCEntities())
        //    {
        //        string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
        //        string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
        //        int FatherRegidInt = int.Parse(FatherRegid);
        //        List<Booked_Numbers> userEmail = db.Booked_Numbers.Where(x => MSISDN.Contains(x.BookedNumber) && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.autoCancel) || (x.ReservationStatus == (int)ReservationType.commit && x.IsDealerReg == true) && x.RegId == FatherRegidInt).ToList<Booked_Numbers>();

        //        List<string> UsersEmails = userEmail.Select(x => x.Email).ToList<string>();
        //        List<int> UserRegIds = userEmail.Select(x => x.RegId ?? 0).ToList<int>();
        //        UsersRegistrationDetails = db.Registration.Where(x => UsersEmails.Contains(x.Email) && UserRegIds.Contains(x.ID)).ToList<Registration>();
        //        string msisdn1;
        //        foreach (string msisdn in MSISDN)
        //        {
        //            if (!msisdn.StartsWith(COUNTRY_CODE))
        //            {
        //                msisdn1 = CommonUtilites.AddCountryCodeToMSISDN(msisdn);

        //            }
        //            else
        //            {
        //                msisdn1 = msisdn;
        //            }

        //            Booked_Numbers UserEmail = userEmail.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.BookedNumber == msisdn1 && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.autoCancel) && x.RegId == FatherRegidInt);
        //            if (UserEmail != null)
        //            {
        //                Registration user = UsersRegistrationDetails.FirstOrDefault(x => x.Email == UserEmail.Email && x.ID == UserEmail.RegId);
        //                var access = db.Access.FirstOrDefault(x => x.BookedNumberID == UserEmail.ID);
        //                if ((access != null && access.RegID == FatherRegidInt) || (user.ID == FatherRegidInt))
        //                {
        //                    if (user != null)
        //                    {
        //                        regId = user.ID;
        //                    }
        //                    else
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
        //                        return Result;
        //                    }


        //                    if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == UserEmail.BookedNumber && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
        //                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //                        return Result;
        //                    }
        //                    Booked_Numbers ActiveNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

        //                    if (ActiveNumber != null && msisdn1 == ActiveNumber.BookedNumber)
        //                    {
        //                        Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == ActiveNumber.ID && p.ReservationStatus == (int)ReservationType.MNPInitial);
        //                        if (MNPNumber != null)
        //                        {
        //                            MNPNumber.ReservationStatus = (int)ReservationType.cancel;
        //                            MNPNumber.CancelReservationTime = DateTime.Now;
        //                            db.SaveChanges();
        //                        }
        //                    }


        //                    int responseCode = -1;
        //                    bool isNumberReserved = false;
        //                    var number = userEmail.OrderByDescending(x => x.ReservationTime).FirstOrDefault(z => z.BookedNumber == msisdn1 && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber || z.ReservationStatus == (int)ReservationType.autoCancel || (z.ReservationStatus == (int)ReservationType.commit && z.IsDealerReg == true) || (z.ReservationStatus == (int)ReservationType.commit && z.BookingStatus == 0)));
        //                    number = db.Booked_Numbers.Where(z => MSISDN.Contains(z.BookedNumber) && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber || (z.ReservationStatus == (int)ReservationType.commit && z.IsDealerReg == true))).ToList();
        //                    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
        //                    if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber) || (number.ReservationStatus == (int)ReservationType.commit && number.IsDealerReg == true) || (number.ReservationStatus == (int)ReservationType.commit && number.BookingStatus == 0) && (number.Registration.Email.Equals(UserEmail.Email, StringComparison.CurrentCultureIgnoreCase) || number.RegId == regId))
        //                    {
        //                        if (!userEmail.Any(x => x.IsMNP)) responseCode = NumberBookingAPIs.UnReserveNumber(msisdn);
        //                        else responseCode = 0;
        //                        if (responseCode == 0)
        //                        {
        //                            try
        //                            {
        //                                if (number != null && (number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.MNPInitial))
        //                                {
        //                                    UpdatePromoCode(number.PromotionID ?? 0);
        //                                    number.PromotionID = null;
        //                                }
        //                                isNumberReserved = true;
        //                                number.ReservationStatus = (int)ReservationType.cancel;
        //                                number.CancelReservationTime = DateTime.Now;
        //                                ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);
        //                                ESimDetails SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == number.RegId && x.BookedNumberID == number.ID && x.IsValid == true);
        //                                if (SimDetails != null)
        //                                {
        //                                    SimDetails.IsValid = false;
        //                                }
        //                                UpdatePromoCode(number.PromotionID ?? 0);
        //                                db.SaveChanges();
        //                            }
        //                            catch (Exception ex)
        //                            {
        //                                LP.WSC.Core.Logs.Logs.Error(ex, null);
        //                                responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
        //                                number.ReservationStatus = (int)ReservationType.initial;
        //                                db.SaveChanges();
        //                            }
        //                        }
        //                    }

        //                    cancel expired number not to hide from the app

        //                   var ExpiredNumbers = userEmail.Where(x => x.BookedNumber == msisdn1 && x.ReservationStatus == (int)ReservationType.autoCancel && x.RegId == regId).ToList();
        //                    foreach (var ExpiredNumber in ExpiredNumbers)
        //                    {
        //                        ExpiredNumber.ReservationStatus = (int)ReservationType.Return;
        //                        ExpiredNumber.CancelReservationTime = DateTime.Now;
        //                        db.SaveChanges();
        //                    }
        //                    end cancel expired number not to hide from the app

        //                    if (isNumberReserved)
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

        //                    }


        //                    else
        //                    {
        //                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

        //                    }
        //                }
        //                else
        //                {
        //                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

        //                }

        //            }
        //            return Result;
        //        }
        //        else
        //        {
        //            Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
        //            return Result;
        //        }
        //    }
        //}

        public bool UpdatePromoCode(int promoCodeId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                PromoCode promoCode = db.PromoCode.FirstOrDefault(p => p.ID == promoCodeId);
                if (promoCode != null && promoCode.ExpiryDate > DateTime.Now)
                {
                    if (db.Booked_Numbers.Where(p => p.PromotionID == promoCode.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).Count() <= promoCode.MaxNumberOfUses)
                    {
                        promoCode.Status = 1;
                        db.SaveChanges();
                        return true;
                    }
                    return true;
                }
                return false;
            }
        }

        public booleanResult RequestTopUP(string MSISDN, int Amount)
        {
            booleanResult result = new booleanResult();
            if (!MSISDN.StartsWith(COUNTRY_CODE))
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            }
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                    var bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var access = db.Access.FirstOrDefault(x => x.BookedNumberID == bookedNumberId.ID && x.AccessTypeID == 1);
                    var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == access.RegID && x.IsPrimary);
                    if (bookedNumberId != null && access != null)
                    {
                        List<LP.WSC.Core.NotificationContract.EventParam> param = new List<LP.WSC.Core.NotificationContract.EventParam>();
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "Amount", Value = Amount.ToString() });
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "MSISDN", Value = MSISDN });
                        param.Add(new LP.WSC.Core.NotificationContract.EventParam { Name = "FatherMSISDN", Value = FatherMSISDN.BookedNumber });

                        HttpClientContext.Add("AlternativeEmail", FatherMSISDN.Email);
                        HttpClientContext.Add("RequestTopUP", param);

                        List<@params> Deeplinkparam = new List<@params>();

                        Deeplinkparam.Add(new @params { key = "amount", value = Amount.ToString() });
                        Deeplinkparam.Add(new @params { key = "MSISDN", value = MSISDN });
                        Deeplinkparam.Add(new @params { key = "Type", value = "OneOffAllowance" });

                        DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
                        string Url = deepLinkingGeneration.GetDeepLinking("OneOffAllowance", "OneOffAllowance", Deeplinkparam);
                        HttpClientContext.Add("DP_AddPaymentDetails_URL", Url);
                        result.Response = validationMsg[ResponseCode.Success].Result;
                    }
                    else
                    {
                        result.Response = validationMsg[ResponseCode.InvalidMSISDN].Result;
                    }

                }
                catch
                {
                    result.Response = validationMsg[ResponseCode.LpGeneralerror].Result;
                }

            }
            return result;
        }

        public booleanResult RemoveAllBookings(string UIProcess)
        {
            booleanResult Result = new booleanResult();
            List<string> productcodes = new List<string>();
            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            using (Core.ExternalProductAPIs.ExternalProductAPIsClient client = new Core.ExternalProductAPIs.ExternalProductAPIsClient())
            {
                Dictionary<string, string> processDic = new Dictionary<string, string>();
                processDic.Add("OnBoardingSubflowName", UIProcess);
                if (UIProcess.ToLower() == "family")
                {
                    POPlanServices POClient = new POPlanServices();
                    var POProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"]);
                    var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                    productcodes = POProdact.ConvertAll<string>(y => y.ProductCode.ToString());
                    productcodes.AddRange(POFamilyProdact.ConvertAll<string>(y => y.ProductCode.ToString()));

                }
                else
                {
                    product = client.GetProducts(new Core.ExternalProductAPIs.CustomerParameters()).FirstOrDefault(p => p.ProductAttributes.Where(pt => pt.Key == "UIProductCategory").FirstOrDefault()?.Value.ToLower() == UIProcess.ToLower());
                    productcodes.Add(product.ProductCode.ToString());
                }



            }

            using (WSCEntities context = new WSCEntities())
            {
                string OwnerSessionid = (string)HttpClientContext.Get("APISessionId");
                string OwnerRegid = context.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == OwnerSessionid && x.APIKey == "RegId").APIValue;
                int OwnerRegidInt = int.Parse(OwnerRegid);

                //List<int> numbersforAccess = context.Access.Where(z => z.RegID == OwnerRegidInt).Select(b => b.BookedNumberID).ToList();

                List<Booked_Numbers> Numbers = context.Booked_Numbers.Where(x => x.RegId == OwnerRegidInt && x.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial && productcodes.Contains(x.ProductCode) && x.BookingExpiryDate > DateTime.Now).ToList<Booked_Numbers>();

                //List<string> numbersWitheAcces = context.Booked_Numbers.Include("Registration").Where(y => numbersforAccess.Contains(y.ID) && (y.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial && productcodes.Contains(y.ProductCode)) && y.BookingExpiryDate > DateTime.Now).Select(x => x.BookedNumber).ToList<string>();


                List<Booked_Numbers> numbersWitheAccess = context.Access.Include("Booked_Numbers").Where(z => z.RegID == OwnerRegidInt && z.Booked_Numbers.ReservationStatus == (int)LP.WSC.Core.Utilites.ReservationType.initial && productcodes.Contains(z.Booked_Numbers.ProductCode) && z.Booked_Numbers.BookingExpiryDate > DateTime.Now && z.AccessTypeID == 1).Select(x => x.Booked_Numbers).ToList<Booked_Numbers>();
                //if(numbersWitheAcces == null && Numbers == null.Booked_Numbers
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                //    return Result;
                //}

                if (numbersWitheAccess.Count > 0)
                {
                    Numbers.AddRange(numbersWitheAccess);
                }
                if (Numbers.Count > 0)
                    RemoveAllMSISDN(Numbers, OwnerRegidInt);
                context.SaveChanges();
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
        }

        public booleanResult RemoveAllMSISDN(List<Booked_Numbers> MSISDN, int FatherRegidInt)
        {


            booleanResult Result = new booleanResult();
            int regId = 0;
            // List<Registration> UsersRegistrationDetails = null;
            using (WSCEntities db = new WSCEntities())
            {
                //string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                //int FatherRegidInt = int.Parse(FatherRegid);
                //List<Booked_Numbers> userEmail = db.Booked_Numbers.Where(x => MSISDN.Contains(x.BookedNumber) && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) || (x.ReservationStatus == (int)ReservationType.commit && x.IsDealerReg == true)).ToList<Booked_Numbers>();

                //List<string> UsersEmails = userEmail.Select(x => x.Email).ToList<string>();
                //List<int> UserRegIds = userEmail.Select(x => x.RegId ?? 0).ToList<int>();
                //UsersRegistrationDetails = db.Registration.Where(x => UsersEmails.Contains(x.Email) && UserRegIds.Contains(x.ID)).ToList<Registration>();
                string msisdn1;
                List<string> BookedMSISDN = MSISDN.Select(x => x.BookedNumber).ToList<string>();
                foreach (Booked_Numbers msisdn in MSISDN)
                {
                    if (!msisdn.BookedNumber.StartsWith(COUNTRY_CODE))
                    {
                        msisdn1 = CommonUtilites.AddCountryCodeToMSISDN(msisdn.BookedNumber);

                    }
                    else
                    {
                        msisdn1 = msisdn.BookedNumber;
                    }

                    Booked_Numbers UserEmail = MSISDN.FirstOrDefault(x => x.BookedNumber == msisdn1 && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (UserEmail != null)
                    {
                        Registration user = msisdn.Registration;
                        //var access = MSISDN.Access.FirstOrDefault(x => x.BookedNumberID == UserEmail.ID);
                        //if (( msisdn.RegId == FatherRegidInt) || (user.ID == FatherRegidInt))
                        //{
                        if (user != null)
                        {
                            regId = user.ID;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
                            return Result;
                        }


                        if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == UserEmail.BookedNumber && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
                            //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        //  Booked_Numbers ActiveNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

                        //if (ActiveNumber != null && msisdn1 == ActiveNumber.BookedNumber)
                        //{
                        //    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == ActiveNumber.ID && p.ReservationStatus == (int)ReservationType.MNPInitial);
                        //    if (MNPNumber != null)
                        //    {
                        //        MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                        //        MNPNumber.CancelReservationTime = DateTime.Now;
                        //        db.SaveChanges();
                        //    }
                        //}


                        int responseCode = -1;
                        bool isNumberReserved = false;
                        var number = MSISDN.FirstOrDefault(z => z.BookedNumber == msisdn1 && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber || (z.ReservationStatus == (int)ReservationType.commit && z.IsDealerReg == true)));
                        //number= db.Booked_Numbers.Where(z => MSISDN.Contains(z.BookedNumber) && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber || (z.ReservationStatus == (int)ReservationType.commit && z.IsDealerReg == true))).ToList();
                        // Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                        if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber) || (number.ReservationStatus == (int)ReservationType.commit && number.IsDealerReg == true) && (number.Registration.Email.Equals(UserEmail.Email, StringComparison.CurrentCultureIgnoreCase) || number.RegId == regId))
                        {
                            /*if (number.IsMNP == false)*/
                            responseCode = NumberBookingAPIs.UnReserveNumber(msisdn.BookedNumber);
                            if (responseCode == 0 /*|| number.IsMNP==true*/)
                            {
                                try
                                {
                                    if (number != null && (number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.MNPInitial))
                                    {
                                        UpdatePromoCode(number.PromotionID ?? 0);
                                        number.PromotionID = null;
                                    }
                                    isNumberReserved = true;
                                    number.ReservationStatus = (int)ReservationType.cancel;
                                    number.CancelReservationTime = DateTime.Now;
                                    // ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);

                                    UpdatePromoCode(number.PromotionID ?? 0);

                                    // db.SaveChanges();
                                }
                                catch (Exception ex)
                                {
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                    responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                                    number.ReservationStatus = (int)ReservationType.initial;
                                    db.SaveChanges();
                                }
                            }
                        }

                        //if (isNumberReserved)
                        //{
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                    }


                    //else
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                    //}
                    //}
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                    }

                }
                return Result;
                //}
                //else
                //{
                //    Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
                //    return Result;
                //}
            }
        }

        public booleanResult ChangeNumber(string OldMSISDN, string NewMSISDN)
        {
            booleanResult Results = new booleanResult();
            if (!OldMSISDN.StartsWith(COUNTRY_CODE)) OldMSISDN = CommonUtilites.AddCountryCodeToMSISDN(OldMSISDN);
            if (!NewMSISDN.StartsWith(COUNTRY_CODE)) NewMSISDN = CommonUtilites.AddCountryCodeToMSISDN(NewMSISDN);
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (regId != 0)
            {
                //-------------------------------------cancel Old Number-------------------------------------------------------------------------- 
                using (WSCEntities db = new WSCEntities())
                {
                    //------------------------------------------Extra Check for The New Number if it Available Or not ------------------------------------------------------
                    bool CheckNumberAvailability = db.Booked_Numbers.Any(x => x.BookedNumber == NewMSISDN && (x.ReservationStatus == 3 || x.ReservationStatus == 1));
                    if (CheckNumberAvailability)
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.NewNumberNotAvailableAnyMore].Result;
                        return Results;
                    }
                    //-------------------------------------------------------------------------------------------------------------------------
                    Booked_Numbers OldNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == OldMSISDN && /*(x.ReservationStatus == (int)ReservationType.commit ||*/ x.ReservationStatus == (int)ReservationType.initial/*)*/ && x.BookingStatus == 0);
                    if (OldNumberDetails != null)
                    {
                        Access AccessDetails = OldNumberDetails.Access.FirstOrDefault(x => x.RegID == regId && x.AccessTypeID == 1);
                        List<string> NumbersforCanceled = new List<string>();
                        if (AccessDetails != null)
                        {
                            regId = AccessDetails.Booked_Numbers.RegId ?? 0;
                        }
                        NumbersforCanceled.Add(OldMSISDN);
                        if ((OldNumberDetails.RegId != null && OldNumberDetails.RegId == regId) || (AccessDetails != null && AccessDetails.BookedNumberID == OldNumberDetails.ID))
                        {
                            var RemoveBookingResponse = RemoveBooking(NumbersforCanceled);
                            if (!RemoveBookingResponse.Response.IsSuccess)
                            {
                                Results.Response = RemoveBookingResponse.Response;
                                return Results;
                            }
                            //------------------------------------------------Reserve The new Number for the Same Account  ------------------------------------------------
                            var ReserveNewNumberRespons = Reservation(NewMSISDN, "en", OldNumberDetails.Email);
                            if (!ReserveNewNumberRespons.Response.IsSuccess)
                            {
                                Results.Response = ReserveNewNumberRespons.Response;
                                return Results;
                            }
                            Booked_Numbers NewNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == NewMSISDN && x.ReservationStatus == (int)ReservationType.initial && x.RegId == regId);
                            List<string> NewNumberBookigCode = new List<string>();
                            NewNumberBookigCode.Add(NewNumberDetails.NumberBookingCode);
                            //if (OldNumberDetails.ReservationStatus == (int)ReservationType.commit)
                            //{
                            //    var commitNewNumberRespons = commitReservation(NewNumberBookigCode);
                            //    if (!commitNewNumberRespons.Response.IsSuccess)
                            //    {
                            //        Results.Response = commitNewNumberRespons.Response;
                            //        return Results;
                            //    }
                            //}
                            //--------------------------------------------Replace Access Booked Number Id with the new one -------------------------
                            if (AccessDetails != null)
                            {
                                AccessDetails.BookedNumberID = NewNumberDetails.ID;

                            }
                            //--------------------------------------------Replace Tag Name --------------------------------------------------------
                            if (OldNumberDetails.TagName != null)
                            {
                                NewNumberDetails.TagName = OldNumberDetails.TagName;
                            }
                            //--------------------------------------------Assign one time  Allowance For the new Number ----------------------------
                            UserSelectedAddOns UserAddOns = db.UserSelectedAddOns.FirstOrDefault(x => x.RegID == regId && x.BookedNumberId == OldNumberDetails.ID);
                            if (UserAddOns != null)
                            {
                                UserAddOns.BookedNumberId = NewNumberDetails.ID;
                            }
                            //------------------------------------------Assign monthly Allowance For The New Number -----------------------
                            if (OldNumberDetails.Threshold.Count != 0)
                            {
                                Threshold ThresholdDetails = OldNumberDetails.Threshold.Select(x => x).FirstOrDefault();
                                ThresholdDetails.BookedNumberID = NewNumberDetails.ID;
                            }

                            //---------------------------------------Assign IMSI If The Old  Number Had one ----------------------------------------

                            ESimDetails OldNumberIMSI = db.ESimDetails.FirstOrDefault(x => x.IsValid == true && x.RegID == regId && x.BookedNumberID == OldNumberDetails.ID);
                            if (OldNumberIMSI != null)
                            {
                                OldNumberIMSI.BookedNumberID = NewNumberDetails.ID;
                            }

                            db.SaveChanges();

                        }
                        else
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.OldNumberNotfound].Result;
                            return Results;
                        }
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.OldNumberNotfound].Result;
                        return Results;
                    }

                }

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

        }

        public FamilyChangeEmailResponse FamilyChangeEmail(string MSISDN, string NewEmail, bool IsMainAccount)
        {
            //--IsMainAccount : if it is true it will back to the main Account if not it will be new Email 
            FamilyChangeEmailResponse Results = new FamilyChangeEmailResponse();
            if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            int MainAccountRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            int SubAccountRegid = 0;
            string lang = "en";
            string ChannelID = HttpClientContext.Get("ChannelID");
            POPlanServices client = new POPlanServices();
            Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
            Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
            string process;
            if (MainAccountRegId != 0)
            {
                //----------------Extra Check on the Number if it Reserve for the Account or not -----------------------------------------
                using (WSCEntities db = new WSCEntities())
                {
                    Booked_Numbers bookedNumberDetails = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (bookedNumberDetails != null)
                    {
                        if (bookedNumberDetails.RegId != MainAccountRegId)
                        {
                            Access AccessDetails = bookedNumberDetails.Access.FirstOrDefault(x => x.BookedNumberID == bookedNumberDetails.ID && x.RegID == MainAccountRegId && x.AccessTypeID == 1);
                            if (AccessDetails != null) SubAccountRegid = bookedNumberDetails.RegId ?? 0;
                        }
                        if (!IsMainAccount)
                        {

                            booleanResult RegistNewEmailResponse = Register(NewEmail, lang, ChannelID);
                            if (!RegistNewEmailResponse.Response.IsSuccess && RegistNewEmailResponse.Response.Code != 0)
                            {
                                Results.Response = RegistNewEmailResponse.Response;
                                return Results;
                            }

                            //------------------------Assigne Number for the New Registartion --------------------------
                            Registration NewRegistrationDetails = db.Registration.FirstOrDefault(x => x.Email == NewEmail);
                            //process = "family_new_email_onboarding";
                            //dicSelectorConfig["OnBoardingSubflowName"] = process;
                            //product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });
                            POPlanServices POClient = new POPlanServices();
                            var POproduct = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"]);
                            var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                            if (!IsKSA)
                            {
                                int CurrentCommitment = Convert.ToInt32(POproduct.FirstOrDefault(x => x.ProductCode == Convert.ToInt32(bookedNumberDetails.ProductCode))?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value);
                                int productcode = 0;
                                foreach (Core.ExternalProductAPIs.Product item in POFamilyProdact)
                                {
                                    if (item.ProductAttributes.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value == CurrentCommitment.ToString())
                                    {
                                        productcode = item.ProductCode;
                                        break;
                                    }
                                }



                                bookedNumberDetails.RegId = NewRegistrationDetails.ID;
                                bookedNumberDetails.ProductCode = productcode.ToString();
                                bookedNumberDetails.IsPrimary = true;
                                bookedNumberDetails.Email = NewRegistrationDetails.Email;
                                NewRegistrationDetails.ProductCode = productcode.ToString();
                            }
                            else
                            {

                                var bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                                bookedNumberDetails.RegId = NewRegistrationDetails.ID;
                                bookedNumberDetails.IsPrimary = true;
                                bookedNumberDetails.Email = NewRegistrationDetails.Email;
                                NewRegistrationDetails.ProductCode = bookedNumber.ProductCode;
                            }
                            //------------------------Create Access Record--------------------------------------------
                            Access acces = new Access();
                            acces.RegID = MainAccountRegId;
                            acces.BookedNumberID = bookedNumberDetails.ID;
                            acces.AccessTypeID = 1;
                            acces.TagName = bookedNumberDetails.TagName ?? "";
                            db.Access.Add(acces);

                            //-------------------------delete Tage Name from the Booked Number For the Sub Account --------------------------
                            bookedNumberDetails.TagName = string.Empty;
                            //-------------------------delete Account from CRM And Create New One for the New Email if the Number Is Commited --------------------------
                            if (bookedNumberDetails.ReservationStatus == (int)ReservationType.commit)
                            {
                                if (bookedNumberDetails.CRMAccountID == null)
                                {
                                    bookedNumberDetails.CRMAccountID = db.Registration.FirstOrDefault(x => x.ID == MainAccountRegId).AccountNumber;
                                }
                                //CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = bookedNumberDetails.Registration.CustomerID, AccountNo = bookedNumberDetails.CRMAccountID, Action_Level = (int)Action_Level.Account });
                                //if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))
                                //{
                                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in RegisterByMSISDN API , Email=" + bookedNumberDetails.Email, "ErrorCode: " + DeleteCusomer.StatusCode + " message: " + DeleteCusomer.Status, DeleteCusomer.Data);
                                //    Results.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                                //    return Results;
                                //}

                                //AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { EmailAddress = NewEmail, ContactID = Convert.ToInt32(bookedNumberDetails.Registration.CustomerID) });


                                //if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                                //{
                                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccount, in Register API , Email=" + NewEmail, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                                //    throw new ApplicationException();
                                //}
                                var CustomerID = db.Registration.FirstOrDefault(x => x.ID == MainAccountRegId).CustomerID;
                                UpdateNewEmailResponse UdateEmail = CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest() { contactid = CustomerID, accountno = bookedNumberDetails.CRMAccountID, oldemail = bookedNumberDetails.Email, newemail = NewEmail, Action_Level = (int)Action_Level.Account });
                                if (UdateEmail.StatusCode != (int)CRMEnums.CRM_Response.Success /*|| UdateEmail.Data == null || string.IsNullOrEmpty(UdateEmail.Data.ContactId)*/)
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in RegisterByMSISDN API , Email=" + bookedNumberDetails.Email, "ErrorCode: " + UdateEmail.StatusCode + " message: " + UdateEmail.Status, UdateEmail.Data);
                                    Results.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                                    return Results;
                                }

                                //bookedNumberDetails.CRMAccountID = AddAccounts.Data.AccountNo;
                            }

                            //-------------------------Modify the Allowance with the New Registration---------------------------------------
                            UserSelectedAddOns AllowanceDetails = db.UserSelectedAddOns.FirstOrDefault(x => x.RegID == MainAccountRegId && x.BookedNumberId == bookedNumberDetails.ID);
                            if (AllowanceDetails != null)
                            {
                                AllowanceDetails.RegID = NewRegistrationDetails.ID;
                            }
                            //-------------------------Modify the monthly Allowance with the New Registration---------------------------------------
                            Threshold ThresholdDetails = db.Threshold.FirstOrDefault(x => x.RegId == MainAccountRegId && x.BookedNumberID == bookedNumberDetails.ID);
                            if (ThresholdDetails != null)
                            {
                                ThresholdDetails.RegId = NewRegistrationDetails.ID;
                            }
                            //-----------------Modify E-sim Details Table ------------------------------------------
                            ESimDetails UserSim = db.ESimDetails.FirstOrDefault(x => x.RegID == MainAccountRegId && x.BookedNumberID == bookedNumberDetails.ID && x.IsValid == true);
                            if (UserSim != null)
                            {
                                UserSim.RegID = NewRegistrationDetails.ID;
                            }

                            //--------------------------Notify notification Engine for the change ------------------------------------------------------------
                            NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                            bool callNotification = UpdateCustomerPreferences.SplitAccount(bookedNumberDetails.Email, NewEmail, MSISDN, false, false);

                            db.SaveChanges();
                        }
                        //-------------------------In Case of join  Sub Account to  Main Account Email --------------------------
                        else
                        {
                            Registration MainAccountDetails = db.Registration.FirstOrDefault(x => x.Email == NewEmail && x.ID == MainAccountRegId);
                            Registration SubAccountDetails = db.Registration.FirstOrDefault(x => x.ID == bookedNumberDetails.RegId);

                            //------------------------Delete the Sub Account Registration Record ----------------------------------
                            SubAccountDetails.Email = string.Empty;

                            //-------------------------Modify booked number Details  for the sub Account --------------------
                            process = "family_same_email_onboarding";
                            //dicSelectorConfig["OnBoardingSubflowName"] = process;
                            //product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });
                            //bookedNumberDetails.ProductCode = product.ProductCode.ToString();
                            if (!IsKSA)
                            {
                                POPlanServices POClient = new POPlanServices();
                                var POproduct = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"]);
                                var POFamilyProdact = POClient.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]);
                                int CurrentCommitment = Convert.ToInt32(POFamilyProdact.FirstOrDefault(x => x.ProductCode == Convert.ToInt32(bookedNumberDetails.ProductCode))?.ProductAttributes?.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value);
                                int productcode = 0;
                                foreach (Core.ExternalProductAPIs.Product item in POproduct)
                                {
                                    if (item.ProductAttributes.FirstOrDefault(x => x.Key.ToLower() == POPlanServicesDataContract.ProductKeys.CommitmentPeriodMonths.ToString().ToLower())?.Value == CurrentCommitment.ToString())
                                    {
                                        productcode = item.ProductCode;
                                        break;
                                    }
                                }
                                bookedNumberDetails.ProductCode = productcode.ToString();
                            }
                            else
                            {
                                string value = "";
                                NobillCustomerDetails.GetPropertyValue(MSISDN, "ProductCode", out value);
                                bookedNumberDetails.ProductCode = (!string.IsNullOrEmpty(value) ? value : "1");
                            }
                            //-------------------------modify CRM Account Number -------------------
                            if (bookedNumberDetails.ReservationStatus == (int)ReservationType.commit)
                            {

                                //CleanupOnboardingActivationResponse DeleteCusomer = CRMWrapper.CleanupOnboardingActivation(new CleanupOnboardingActivationRequest() { contactid = bookedNumberDetails.Registration.CustomerID, AccountNo = bookedNumberDetails.CRMAccountID, Action_Level = (int)Action_Level.Account });
                                //if (DeleteCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || DeleteCusomer.Data == null || string.IsNullOrEmpty(DeleteCusomer.Data.ContactID))
                                //{
                                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in RegisterByMSISDN API , Email=" + bookedNumberDetails.Email, "ErrorCode: " + DeleteCusomer.StatusCode + " message: " + DeleteCusomer.Status, DeleteCusomer.Data);
                                //    Results.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                                //    return Results;
                                //}

                                //AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { EmailAddress = NewEmail, ContactID = Convert.ToInt32(bookedNumberDetails.Registration.CustomerID) });


                                //if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                                //{
                                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddAccount, in Register API , Email=" + NewEmail, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                                //    throw new ApplicationException();
                                //}

                                //bookedNumberDetails.CRMAccountID = AddAccounts.Data.AccountNo;

                                UpdateNewEmailResponse UdateEmail = CRMWrapper.UpdateNewEmail(new UpdateNewEmailRequest() { contactid = SubAccountDetails.CustomerID, accountno = bookedNumberDetails.CRMAccountID, oldemail = bookedNumberDetails.Email, newemail = NewEmail, Action_Level = (int)Action_Level.Account });
                                if (UdateEmail.StatusCode != (int)CRMEnums.CRM_Response.Success /*|| UdateEmail.Data == null || string.IsNullOrEmpty(UdateEmail.Data.ContactId)*/)
                                {
                                    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-CleanupOnboardingActivation, in RegisterByMSISDN API , Email=" + bookedNumberDetails.Email, "ErrorCode: " + UdateEmail.StatusCode + " message: " + UdateEmail.Status, UdateEmail.Data);
                                    Results.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                                    return Results;
                                }
                            }
                            if (MainAccountDetails.Booked_Numbers.Any(x => x.IsPrimary == true && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial))) bookedNumberDetails.IsPrimary = false;

                            else bookedNumberDetails.IsPrimary = true;
                            bookedNumberDetails.Email = MainAccountDetails.Email;
                            bookedNumberDetails.RegId = MainAccountDetails.ID;

                            //-----------------------------------------------------------------------
                            //-------------------------Delete Access Record -------------------------
                            Access AccessSubAccountDetails = db.Access.FirstOrDefault(x => x.RegID == MainAccountDetails.ID && x.BookedNumberID == bookedNumberDetails.ID && x.AccessTypeID == 1);
                            if (AccessSubAccountDetails != null)
                            {
                                bookedNumberDetails.TagName = AccessSubAccountDetails.TagName ?? "";
                                db.Access.Remove(AccessSubAccountDetails);
                            }

                            //-------------------------Modify the Allowance with the Main Account Registration---------------------------------------
                            UserSelectedAddOns AllowanceDetails = db.UserSelectedAddOns.FirstOrDefault(x => x.RegID == SubAccountRegid && x.BookedNumberId == bookedNumberDetails.ID);
                            if (AllowanceDetails != null)
                            {
                                AllowanceDetails.RegID = MainAccountDetails.ID;
                            }
                            //-------------------------Modify the monthly Allowance with the New Registration---------------------------------------
                            Threshold ThresholdDetails = db.Threshold.FirstOrDefault(x => x.RegId == SubAccountRegid && x.BookedNumberID == bookedNumberDetails.ID);
                            if (ThresholdDetails != null)
                            {
                                ThresholdDetails.RegId = MainAccountDetails.ID;
                            }

                            //-----------------Modify E-sim Details Table ------------------------------------------
                            ESimDetails UserSim = db.ESimDetails.FirstOrDefault(x => x.RegID == SubAccountRegid && x.BookedNumberID == bookedNumberDetails.ID && x.IsValid == true);
                            if (UserSim != null)
                            {
                                UserSim.RegID = MainAccountRegId;
                            }
                            //-----------------Modify UserSelectedPlan Table ------------------------------------------
                            UserSelectedPlan UserPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == SubAccountRegid && x.BookedNumberId == bookedNumberDetails.ID);
                            if (UserPlan != null)
                            {
                                UserPlan.RegId = MainAccountRegId;
                            }

                            //--------------------------Notify notification Engine for the change ------------------------------------------------------------
                            NotificationWrapper UpdateCustomerPreferences = new NotificationWrapper();
                            bool callNotification = UpdateCustomerPreferences.MergeAccount(bookedNumberDetails.Email, NewEmail, MSISDN, true, false);

                            db.SaveChanges();

                        }


                    }

                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.BookedNumberNotExistOrNotCommited].Result;
                        return Results;
                    }
                }

                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

        }

        public booleanResult RemoveBooking(List<string> MSISDN)
        {
            booleanResult Results = new booleanResult();
            int MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            int responseCode = -1;
            if (MainRegId != 0)
            {
                List<string> MSISDNWithCOUNTRY_CODE = new List<string>();
                foreach (string msisdn in MSISDN)
                {
                    if (!msisdn.StartsWith(COUNTRY_CODE)) MSISDNWithCOUNTRY_CODE.Add(CommonUtilites.AddCountryCodeToMSISDN(msisdn));
                    else MSISDNWithCOUNTRY_CODE.Add(msisdn);
                }
                using (WSCEntities db = new WSCEntities())
                {
                    List<Booked_Numbers> NumberDetails = db.Booked_Numbers.Where(x => MSISDNWithCOUNTRY_CODE.Contains(x.BookedNumber) && (x.ReservationStatus == (int)ReservationType.autoCancel || x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.initial || (x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || (x.ReservationStatus == (int)ReservationType.commit && x.IsDealerReg == true))).ToList();

                    //-----------------------------------------------MainAccount Numbers-----------------------------------------------------------------

                    List<Booked_Numbers> MainAccountNumbersDetails = NumberDetails.Where(x => x.RegId == MainRegId).ToList();
                    if (MainAccountNumbersDetails != null && MainAccountNumbersDetails.Count != 0)
                    {
                        foreach (Booked_Numbers MainAccountNumber in MainAccountNumbersDetails)
                        {
                            if (MainAccountNumber.DeliveryRequestId != null)
                            {
                                var DeliveryInfo = db.DeliveryRequest.FirstOrDefault(x => x.ID == MainAccountNumber.DeliveryRequestId);
                                if (DeliveryInfo != null && (DeliveryInfo.RequestStatus != 4 || DeliveryInfo.RequestStatus != 5))
                                {
                                    Results.Response = (new ValidationMsg())[ResponseCode.YouAlreadyRequestedDeliveryYourDeliveryInProgress].Result;
                                    return Results;
                                }
                            }
                            if (!(MainAccountNumber.ReservationStatus == (int)ReservationType.autoCancel))
                            {
                                if (!MainAccountNumber.IsMNP == true) responseCode = NumberBookingAPIs.UnReserveNumber(MainAccountNumber.BookedNumber);
                                else responseCode = 0;
                                if (responseCode == 0 || responseCode == 20)
                                {
                                    MainAccountNumber.ReservationStatus = (int)ReservationType.cancel;
                                    MainAccountNumber.CancelReservationTime = DateTime.Now;
                                    MainAccountNumber.IsHidden = true;
                                }
                            }
                            else
                            {
                                MainAccountNumber.IsHidden = true;

                            }

                        }

                    }

                    //--------------------------------------Sub Account Numbers -----------------------------------------------------------------------------------
                    List<int> AccessBookedNumberId = db.Access.Where(x => x.RegID == MainRegId && x.AccessTypeID == 1).Select(x => x.BookedNumberID).ToList();
                    List<Booked_Numbers> SubAccountNumbersDetails = NumberDetails.Where(x => AccessBookedNumberId.Contains(x.ID)).ToList();
                    if (SubAccountNumbersDetails != null && SubAccountNumbersDetails.Count != 0)
                    {
                        foreach (Booked_Numbers SubAccountNumber in SubAccountNumbersDetails)
                        {
                            if (SubAccountNumber.DeliveryRequestId != null)
                            {
                                var DeliveryInfo = db.DeliveryRequest.FirstOrDefault(x => x.ID == SubAccountNumber.DeliveryRequestId);
                                if (DeliveryInfo != null && (DeliveryInfo.RequestStatus != 4 || DeliveryInfo.RequestStatus != 5))
                                {
                                    Results.Response = (new ValidationMsg())[ResponseCode.YouAlreadyRequestedDeliveryYourDeliveryInProgress].Result;
                                    return Results;
                                }
                            }
                            if (!(SubAccountNumber.ReservationStatus == (int)ReservationType.autoCancel))
                            {
                                if (!SubAccountNumber.IsMNP == true) responseCode = NumberBookingAPIs.UnReserveNumber(SubAccountNumber.BookedNumber);
                                else responseCode = 0;
                                if (responseCode == 0 || responseCode == 20)
                                {
                                    SubAccountNumber.ReservationStatus = (int)ReservationType.cancel;
                                    SubAccountNumber.CancelReservationTime = DateTime.Now;
                                    SubAccountNumber.IsHidden = true;
                                }
                            }
                            else
                            {
                                SubAccountNumber.IsHidden = true;

                            }

                        }

                    }
                    db.SaveChanges();
                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Results;
                }


            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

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
                    }
                }
                else
                {

                    APIResultResponse.result = "success";
                }
            }
        }

        public booleanResult Onboarding()
        {
            booleanResult Results = new booleanResult();
            int MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            int responseCode = -1;
            if (MainRegId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    CustomerAgeRange PendingCustomer = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);
                    if (PendingCustomer != null)
                    {
                        //// checking if there is paid number or paid plan, we should not clear anything
                        if (PendingCustomer.BookedNumberId != null  && ((IsForAuthPayment && PendingCustomer.Booked_Numbers.ReservationStatus == 3 && PendingCustomer.Booked_Numbers.BookingStatus == 1) 
                            || (!IsForAuthPayment && (PendingCustomer.Booked_Numbers.ServicePaymentId != null || PendingCustomer.Booked_Numbers.ReservationStatus == 3))))
                        {
                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Results;
                        }
                        if (PendingCustomer.BookedNumberId != null)
                        {
                            var customerPlan = db.UserSelectedPlan.Where(x => x.BookedNumberId == PendingCustomer.BookedNumberId && x.ServicePaymentId != null).FirstOrDefault();

                            if (!IsForAuthPayment && customerPlan != null)

                            {
                                var paymnetDetails = db.ServicePayment.FirstOrDefault(x => x.ID == customerPlan.ServicePaymentId);
                                if (paymnetDetails != null && paymnetDetails.IsServiceDelivered == true && paymnetDetails.ServiceId == 34)
                                {
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    return Results;
                                }
                            }
                        }
                        if (PendingCustomer.BookedNumberId != null && (IsForAuthPayment || PendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit))
                        {
                            //delete the number 
                            //Booked_Numbers numberdetails = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.initial);

                            List<string> Numbers = new List<string>();
                            Numbers.Add(PendingCustomer.Booked_Numbers.BookedNumber);
                            RemoveBooking(Numbers);
                            //db.Booked_Numbers.Remove(PendingCustomer.Booked_Numbers);

                        }

                        //Delete Plan ---------------------------------------------------------
                        int? bookednumberid = PendingCustomer.BookedNumberId;
                        if (PendingCustomer.SubRegId == MainRegId)
                        {
                            UserSelectedPlan oPlanDetails = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == PendingCustomer.MainRegId && (x.ServicePaymentId == null || x.ServicePayment.IsServiceDelivered == false || x.ServicePayment.ServiceId== (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard || x.ServicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment));
                            if (oPlanDetails != null && oPlanDetails.BookedNumberId == null)
                            {
                                db.UserSelectedPlan.Remove(oPlanDetails);
                                Access oAccessDetail = db.Access.FirstOrDefault(x => x.BookedNumberID == PendingCustomer.Booked_Numbers.ID && x.RegID == PendingCustomer.MainRegId);
                                if (oAccessDetail != null)
                                {
                                    if (oAccessDetail != null)
                                        db.Access.Remove(oAccessDetail);
                                }
                                if (PendingCustomer.Booked_Numbers != null)
                                    db.Booked_Numbers.Remove(PendingCustomer.Booked_Numbers);

                                ESimDetails esimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingCustomer.SubRegId && x.IsValid == true && x.BookedNumberID == null);
                                if (esimDetails != null)
                                {
                                    esimDetails.IsValid = false;
                                }
                                List<CustomersOffers> Customeroffers = db.CustomersOffers.Where(x => x.RegId == PendingCustomer.SubRegId && x.BookedNumberId == null).ToList();
                                if (Customeroffers != null)
                                {
                                    foreach (var Customeroffer in Customeroffers)
                                    {
                                        if (Customeroffer.BookedNumberId == null)
                                        {
                                            db.CustomersOffers.Remove(Customeroffer);
                                        }
                                    }
                                }
                                List<PromoForLater> lstPromoForLater = db.PromoForLater.Where(x => x.RegID == PendingCustomer.SubRegId && x.BookedNumberID == null).ToList();
                                if (lstPromoForLater != null)
                                {
                                    foreach (var oPromoForLater in lstPromoForLater)
                                    {
                                        db.PromoForLater.Remove(oPromoForLater);
                                    }
                                }
                                db.CustomerAgeRange.Remove(PendingCustomer);


                            }
                            else
                            {
                                if (PendingCustomer.BookedNumberId != null && (IsForAuthPayment || PendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit))
                                {
                                    if (oPlanDetails != null)
                                        db.UserSelectedPlan.Remove(oPlanDetails);


                                    ESimDetails esimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingCustomer.SubRegId && x.IsValid == true && x.BookedNumberID == PendingCustomer.BookedNumberId);
                                    if (esimDetails != null)
                                    {
                                        esimDetails.IsValid = false;
                                    }

                                    List<CustomersOffers> Customeroffers = db.CustomersOffers.Where(x => x.RegId == PendingCustomer.SubRegId && x.BookedNumberId == PendingCustomer.BookedNumberId).ToList();
                                    if (Customeroffers != null)
                                    {
                                        foreach (var Customeroffer in Customeroffers)
                                        {
                                            if (Customeroffer.BookedNumberId == PendingCustomer.BookedNumberId)
                                            {
                                                db.CustomersOffers.Remove(Customeroffer);
                                            }
                                        }
                                    }
                                    List<PromoForLater> lstPromoForLater = db.PromoForLater.Where(x => x.RegID == PendingCustomer.SubRegId && x.BookedNumberID == PendingCustomer.BookedNumberId).ToList();
                                    if (lstPromoForLater != null)
                                    {
                                        foreach (var oPromoForLater in lstPromoForLater)
                                        {
                                            db.PromoForLater.Remove(oPromoForLater);
                                        }
                                    }
                                    Access oAccessDetail = db.Access.FirstOrDefault(x => x.BookedNumberID == PendingCustomer.Booked_Numbers.ID && x.RegID == PendingCustomer.MainRegId);
                                    if (oAccessDetail != null)
                                    {
                                        if (oAccessDetail != null)
                                            db.Access.Remove(oAccessDetail);
                                    }
                                    if (PendingCustomer.Booked_Numbers != null)
                                        db.Booked_Numbers.Remove(PendingCustomer.Booked_Numbers);
                                    db.CustomerAgeRange.Remove(PendingCustomer);



                                }
                                else
                                {
                                    List<CustomersOffers> Customeroffers = db.CustomersOffers.Where(x => x.RegId == PendingCustomer.SubRegId && x.BookedNumberId == null).ToList();
                                    if (Customeroffers != null)
                                    {
                                        foreach (var Customeroffer in Customeroffers)
                                        {
                                            if (Customeroffer.BookedNumberId == null)
                                            {
                                                db.CustomersOffers.Remove(Customeroffer);
                                            }
                                        }
                                    }
                                    List<PromoForLater> lstPromoForLater = db.PromoForLater.Where(x => x.RegID == PendingCustomer.SubRegId && x.BookedNumberID == null).ToList();
                                    if (lstPromoForLater != null)
                                    {
                                        foreach (var oPromoForLater in lstPromoForLater)
                                        {
                                            db.PromoForLater.Remove(oPromoForLater);
                                        }
                                    }
                                    db.CustomerAgeRange.Remove(PendingCustomer);
                                }
                            }
                        }
                        else
                        {
                            UserSelectedPlan oPlanDetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == PendingCustomer.SubRegId && (x.ServicePaymentId == null || x.ServicePayment.IsServiceDelivered == false || x.ServicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPaymentWithSaveCard || x.ServicePayment.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForFamilyPayment));
                            if (oPlanDetails != null)
                            {
                                db.UserSelectedPlan.Remove(oPlanDetails);

                                // Delete Access Record 
                                if (bookednumberid.HasValue)
                                {
                                    Access AccessDetail = db.Access.FirstOrDefault(x => x.BookedNumberID == bookednumberid.Value && x.RegID == PendingCustomer.MainRegId);
                                    if (AccessDetail != null)
                                        db.Access.Remove(AccessDetail);

                                    //Delete Add On Record 
                                    UserSelectedAddOns AddOns = db.UserSelectedAddOns.FirstOrDefault(x => x.BookedNumberId == bookednumberid && x.RegID == PendingCustomer.SubRegId);
                                    if (AddOns != null)
                                    {
                                        UserSelectedAddOnsDetails AddOnsDetails = db.UserSelectedAddOnsDetails.FirstOrDefault(x => x.UserSelectedAddOnID == AddOns.ID);
                                        if (AddOnsDetails != null)
                                        {
                                            db.UserSelectedAddOnsDetails.Remove(AddOnsDetails);
                                        }
                                        db.UserSelectedAddOns.Remove(AddOns);
                                    }
                                }
                                // check if the customer select Esim 
                                ESimDetails esimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingCustomer.SubRegId && x.IsValid == true);
                                if (esimDetails != null)
                                {
                                    esimDetails.IsValid = false;
                                }

                                if (PendingCustomer.Booked_Numbers != null)
                                    db.Booked_Numbers.Remove(PendingCustomer.Booked_Numbers);

                                List<CustomersOffers> Customeroffers = db.CustomersOffers.Where(x => x.RegId == PendingCustomer.SubRegId).ToList();
                                if (Customeroffers != null)
                                {
                                    foreach (var Customeroffer in Customeroffers)
                                    {

                                        db.CustomersOffers.Remove(Customeroffer);

                                    }
                                }
                                List<PromoForLater> lstPromoForLater = db.PromoForLater.Where(x => x.RegID == PendingCustomer.SubRegId).ToList();
                                if (lstPromoForLater != null)
                                {
                                    foreach (var oPromoForLater in lstPromoForLater)
                                    {
                                        db.PromoForLater.Remove(oPromoForLater);
                                    }
                                }
                                PendingCustomer.Registration.Email = "";
                                db.CustomerAgeRange.Remove(PendingCustomer);
                            }
                            if (PendingCustomer.BookedNumberId != null && (IsForAuthPayment || PendingCustomer.Booked_Numbers.ReservationStatus != (int)ReservationType.commit))
                            {
                                ESimDetails esimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == PendingCustomer.SubRegId && x.IsValid == true && x.BookedNumberID == PendingCustomer.BookedNumberId);
                                if (esimDetails != null)
                                {
                                    esimDetails.IsValid = false;
                                }

                                List<CustomersOffers> Customeroffers = db.CustomersOffers.Where(x => x.RegId == PendingCustomer.SubRegId && x.BookedNumberId == PendingCustomer.BookedNumberId).ToList();
                                if (Customeroffers != null)
                                {
                                    foreach (var Customeroffer in Customeroffers)
                                    {
                                        if (Customeroffer.BookedNumberId == PendingCustomer.BookedNumberId)
                                        {
                                            db.CustomersOffers.Remove(Customeroffer);
                                        }
                                    }
                                }
                                List<PromoForLater> lstPromoForLater = db.PromoForLater.Where(x => x.RegID == PendingCustomer.SubRegId && x.BookedNumberID == PendingCustomer.BookedNumberId).ToList();
                                if (lstPromoForLater != null)
                                {
                                    foreach (var oPromoForLater in lstPromoForLater)
                                    {
                                        db.PromoForLater.Remove(oPromoForLater);
                                    }
                                }
                            }
                            else
                            {
                                List<CustomersOffers> Customeroffers = db.CustomersOffers.Where(x => x.RegId == PendingCustomer.SubRegId && x.BookedNumberId == null).ToList();
                                if (Customeroffers != null)
                                {
                                    foreach (var Customeroffer in Customeroffers)
                                    {
                                        if (Customeroffer.BookedNumberId == null)
                                        {
                                            db.CustomersOffers.Remove(Customeroffer);
                                        }
                                    }
                                }
                                List<PromoForLater> lstPromoForLater = db.PromoForLater.Where(x => x.RegID == PendingCustomer.SubRegId && x.BookedNumberID == null).ToList();
                                if (lstPromoForLater != null)
                                {
                                    foreach (var oPromoForLater in lstPromoForLater)
                                    {
                                        db.PromoForLater.Remove(oPromoForLater);
                                    }
                                }
                            }
                        }
                        if (PendingCustomer != null && PendingCustomer.SubRegId != null && PendingCustomer.SubRegId != MainRegId)
                        {
                            PendingCustomer.Registration.Email = "";
                        }

                        if (PendingCustomer != null)
                        {
                            db.CustomerAgeRange.Remove(PendingCustomer);
                        }

                        db.SaveChanges();
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    else
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                }

            }
            return Results;
        }

        public booleanResult SetAgeRange(int AgeRangID, string TagName)
        {
            try
            {
                booleanResult Results = new booleanResult();
                int MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                if (MainRegId != 0)
                {

                    using (WSCEntities db = new WSCEntities())
                    {
                        CustomerAgeRange DBCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);
                        if (DBCustomerAgeRange != null)
                        {
                            if (DBCustomerAgeRange != null && (DBCustomerAgeRange.BookedNumberId == null || (DBCustomerAgeRange.BookedNumberId != null && DBCustomerAgeRange.Booked_Numbers.BookingStatus == 0)))
                            {
                                // if the record is dummy we will update the creationdate
                                if (DBCustomerAgeRange.TagName == _customerTagName)
                                    DBCustomerAgeRange.CreationDate = DateTime.Now;

                                DBCustomerAgeRange.AgeRangeId = AgeRangID;
                                DBCustomerAgeRange.TagName = TagName;
                                db.SaveChanges();
                            }
                            else
                            {
                                CustomerAgeRange oCustomerAgeRange = new CustomerAgeRange();
                                oCustomerAgeRange.MainRegId = MainRegId;
                                oCustomerAgeRange.SubRegId = MainRegId;
                                oCustomerAgeRange.AgeRangeId = AgeRangID;
                                oCustomerAgeRange.CreationDate = DateTime.Now;
                                oCustomerAgeRange.TagName = TagName;
                                db.CustomerAgeRange.Add(oCustomerAgeRange);
                                db.SaveChanges();
                            }
                        }
                        else
                        {
                            CustomerAgeRange oCustomerAgeRange = new CustomerAgeRange();
                            oCustomerAgeRange.SubRegId = MainRegId;
                            oCustomerAgeRange.MainRegId = MainRegId;
                            oCustomerAgeRange.AgeRangeId = AgeRangID;
                            oCustomerAgeRange.TagName = TagName;
                            oCustomerAgeRange.CreationDate = DateTime.Now;
                            db.CustomerAgeRange.Add(oCustomerAgeRange);
                            db.SaveChanges();
                        }
                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Results;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Results;
                }

            }
            catch (Exception ex)
            {
                booleanResult Results = new booleanResult();
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

        }

        public AgeRangesResponse GetAgeRanges()
        {
            AgeRangesResponse Results = new AgeRangesResponse();
            int nRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            if (nRegId != 0)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    List<AgeRangeLookup> lstAgeRangeLookup = db.AgeRangeLookup.ToList();
                    Results.AgeRanges = new List<AgeRanges>();
                    foreach (AgeRangeLookup item in lstAgeRangeLookup)
                    {
                        Results.AgeRanges.Add(new AgeRanges() { ID = item.Id, Value = item.AgeRange, IsPreselected = item.IsPreselected });
                    }
                }
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }

        }

        public booleanResult SaveSelectedPlan(string selectedSubscriptionTypeIDs, string PromotionCodes)
        {
            try
            {
                booleanResult Results = new booleanResult();
                int MainRegId = 0;
                if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                {
                    MainRegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                }
                if (MainRegId != 0)
                {
                    if (string.IsNullOrEmpty(selectedSubscriptionTypeIDs) || selectedSubscriptionTypeIDs.StartsWith(",") || !(Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9],[0-9])$").Success || Regex.Match(selectedSubscriptionTypeIDs.Trim(), @"([0-9]){1}$").Success))
                    {
                        Results.Response = (new ValidationMsg())[ResponseCode.InvalidselectedSubscriptionTypeIDsFormat].Result;
                        return Results;
                    }
                    using (WSCEntities db = new WSCEntities())
                    {
                        CustomerAgeRange oCustomerAgeRange = db.CustomerAgeRange.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.MainRegId == MainRegId);
                        if (oCustomerAgeRange != null)
                        {
                            if (oCustomerAgeRange.SubRegId == MainRegId)
                            {
                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == MainRegId);
                                if (oUserSelectedPlan != null)
                                {
                                    if (oUserSelectedPlan.BookedNumberId != null && oUserSelectedPlan.BookedNumberId != 0)
                                    {
                                        Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == oUserSelectedPlan.BookedNumberId);
                                        if (oCustomerAgeRange.BookedNumberId != null)
                                        {
                                            if (oBooked_Numbers.BookingStatus == 1 && oBooked_Numbers.ReservationStatus == (int)ReservationType.commit)
                                            {
                                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                                {
                                                    CreationDate = DateTime.Now,
                                                    IsDiscounted = false,
                                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                                    PromotionIDs = PromotionCodes,
                                                    RegId = MainRegId,

                                                };
                                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                                db.SaveChanges();
                                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            }
                                            else if (oCustomerAgeRange.Booked_Numbers.BookingStatus == 0 && oCustomerAgeRange.Booked_Numbers.ReservationStatus == (int)ReservationType.commit)
                                            {
                                                Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                            }
                                            else
                                            {
                                                vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                                db.SaveChanges();
                                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            }
                                        }
                                        else
                                        {
                                            UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                            {
                                                CreationDate = DateTime.Now,
                                                IsDiscounted = false,
                                                SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                                PromotionIDs = PromotionCodes,
                                                RegId = MainRegId,

                                            };
                                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            //vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                            //db.SaveChanges();
                                            //Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = false,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        PromotionIDs = PromotionCodes,
                                        RegId = MainRegId,
                                        IsProductB = false
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                            }
                            else
                            {
                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId);
                                if (oUserSelectedPlan != null)
                                {
                                    if (oUserSelectedPlan.BookedNumberId != null)
                                    {
                                        if (oUserSelectedPlan.ServicePaymentId == null)
                                        {
                                            vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                        else
                                            Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = false,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        PromotionIDs = PromotionCodes,
                                        RegId = (int)oCustomerAgeRange.SubRegId,
                                        IsProductB = false
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }

                            }
                        }
                        else
                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                }
                return Results;

            }
            catch (Exception ex)
            {
                booleanResult Results = new booleanResult();
                Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Results;
            }
        }

        private void vUpdateUserSelectedPlan(UserSelectedPlan oUserSelectedPlan, string selectedSubscriptionTypeIDs, string PromotionCodes)
        {
            oUserSelectedPlan.CreationDate = DateTime.Now;
            oUserSelectedPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
            oUserSelectedPlan.PromotionIDs = PromotionCodes;
            //oUserSelectedPlan.ProductCode = productCode;
        }

        public booleanResult SendOTP()
        {
            booleanResult Result = new booleanResult();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

            if (regId == 0)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            using (WSCEntities db = new WSCEntities())
            {
                string verficationCode = string.Empty;
                ResponseResult Response = new ResponseResult();

                Registration user = db.Registration.FirstOrDefault(y => y.ID == regId);
                if (user != null)
                {
                    Booked_Numbers MainAccountNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == user.ID && x.IsPrimary && x.BookingStatus == 1 && x.ReservationStatus == (int)ReservationType.commit);

                    if (MainAccountNumber != null)
                    {
                        Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.ExpiryDate > DateTime.Now && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ActivationOTP);
                        if (ExistVerification != null)
                            verficationCode = ExistVerification.Code;
                        else
                        {
                            verficationCode = CommonUtilites.GeneratePin();
                            Verification verficationTbl = (new Verification
                            {
                                RegID = regId,
                                Code = verficationCode,
                                CodeDateTime = DateTime.Now,
                                MonitoredProcessID = (int)Core.Utilites.MonitoredProcesses.ActivationOTP,
                                ExpiryDate = DateTime.Now.AddMinutes(Convert.ToInt32(VerficationCodeExpiryPeriod)),
                                Status = 1
                            });
                            db.Verification.Add(verficationTbl);
                            db.SaveChanges();
                        }

                        HttpClientContext.Add("ResponseCode", "OTP");
                        HttpClientContext.Add("uniqueDeviceId", MainAccountNumber.BookedNumber);
                        HttpClientContext.Add("VerficationCode", verficationCode);

                        HttpClientContext.Add("App_Lang", (string)HttpClientContext.Get("Lang"));

                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.NoActivation].Result;
                        return Result;
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }




            }

        }
        public booleanResult ValidateOTP(string OTP)
        {
            booleanResult Result = new booleanResult();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

            if (regId == 0)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            using (WSCEntities db = new WSCEntities())
            {
                string verficationCode = string.Empty;
                ResponseResult Response = new ResponseResult();

                Registration user = db.Registration.FirstOrDefault(y => y.ID == regId);
                if (user != null)
                {
                    Verification ExistVerification = db.Verification.OrderByDescending(p => p.CodeDateTime).FirstOrDefault(p => p.RegID == regId && p.Status == 1 && p.MonitoredProcessID == (int)Core.Utilites.MonitoredProcesses.ActivationOTP && p.Code == OTP);
                    if (ExistVerification != null || (OTP == TestOTP && AllowedTestOTP))
                    {
                        if ((OTP == TestOTP && AllowedTestOTP) || ExistVerification.ExpiryDate > DateTime.Now)
                        {
                            if (ExistVerification != null)
                                ExistVerification.Status = 0;

                            db.SaveChanges();

                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.VerificationCodeHasBeenExpired].Result;
                            return Result;
                        }
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.InvalidOTP].Result;
                        return Result;
                    }


                }

                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                    return Result;
                }
                //-------------Main Account --------------------------



            }

        }

        private void AddingDummyAgeRange(int mainId, int subId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                List<AgeRangeLookup> ageRangeList = db.AgeRangeLookup.ToList();

                CustomerAgeRange oCustomerAgeRange = new CustomerAgeRange();
                oCustomerAgeRange.SubRegId = subId;
                oCustomerAgeRange.MainRegId = mainId;
                oCustomerAgeRange.AgeRangeId = ageRangeList != null && ageRangeList.Count() > 0 ? ageRangeList.FirstOrDefault().AgeRangeId : 1;
                oCustomerAgeRange.TagName = _customerTagName;
                oCustomerAgeRange.CreationDate = DateTime.Now;
                db.CustomerAgeRange.Add(oCustomerAgeRange);
                db.SaveChanges();
            }
        }
        public booleanResult StartFamilyOnboarding()
        {
            booleanResult Result = new booleanResult();
            int regId = 0;
            try
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            catch (Exception ex)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

            if (regId == 0)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            using (WSCEntities db = new WSCEntities())
            {
                string verficationCode = string.Empty;

                ResponseResult Response = new ResponseResult();
                // if we have number is initial will not insert dummy
                // if we have selected plan with null bookied number
                // old behaviour reach set age range
                CustomerAgeRange customerAgeRange = db.CustomerAgeRange.Where(x => x.MainRegId == regId && x.TagName == _customerTagName).FirstOrDefault();
                CustomerAgeRange existAgeRange = db.CustomerAgeRange.Include(x => x.Booked_Numbers).Where(x => x.MainRegId == regId).OrderByDescending(x => x.Id).FirstOrDefault();

                List<Booked_Numbers> numberList = db.Booked_Numbers.Where(x => x.RegId == regId && x.ReservationStatus == 1).ToList();
                UserSelectedPlan userSelectedPlan = db.UserSelectedPlan.Where(x => x.RegId == regId && x.ServicePaymentId == null).FirstOrDefault();

                // getting the parent data
                Booked_Numbers parentNumber = db.Booked_Numbers.Where(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 1).FirstOrDefault();
                UserSelectedPlan parentPlan = null;
                if (parentNumber != null) parentPlan = db.UserSelectedPlan.Where(x => x.BookedNumberId == parentNumber.ID && x.IsPlanPaid == false && x.ServicePaymentId == null).FirstOrDefault();
                // if the parent used PayForLater will have no unpaid number and no unpaid plan
                // or he will  no plan
                if ((parentNumber != null && parentNumber.ServicePaymentId == null && parentPlan != null) || (parentNumber != null && parentNumber.ServicePaymentId == null && parentPlan == null) || (parentNumber != null && parentNumber.ServicePaymentId != null && parentPlan != null))
                {
                    // first family onboarding
                    // for the 1st time he will not have exist customeragerange
                    if (existAgeRange == null)
                    {
                        // for old flow
                        // will be skipped for the else

                        //for the new flow
                        AddingDummyAgeRange(regId, regId);
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    else
                    {
                        // for old flow
                        if (existAgeRange.TagName != _customerTagName && existAgeRange.BookedNumberId == null)
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        // means the last child is active
                        else if (existAgeRange.TagName != _customerTagName && existAgeRange.BookedNumberId != null &&
                            (db.Booked_Numbers.Where(x => x.ID == existAgeRange.BookedNumberId && x.ReservationStatus == 3 && x.BookingStatus == 1).FirstOrDefault() != null)
                            && (db.UserSelectedPlan.Where(x => x.BookedNumberId == existAgeRange.BookedNumberId).FirstOrDefault() != null))
                        {
                            AddingDummyAgeRange(regId, regId);
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                            return Result;
                        }
                    }
                }
                else
                {
                    //exist active(not dummy) age range with no bookednumber will not insert, will effect on flow, means not reacg SF yet
                    //// if customer cancel the plan and number, will not insert dummy will use the active
                    if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.Booked_Numbers.ReservationStatus == 3 && existAgeRange.Booked_Numbers.BookingStatus == 1))
                    {
                        List<AgeRangeLookup> ageRangeList = db.AgeRangeLookup.ToList();

                        CustomerAgeRange oCustomerAgeRange = new CustomerAgeRange();
                        oCustomerAgeRange.SubRegId = regId;
                        oCustomerAgeRange.MainRegId = regId;
                        oCustomerAgeRange.AgeRangeId = ageRangeList != null && ageRangeList.Count() > 0 ? ageRangeList.FirstOrDefault().AgeRangeId : 1;
                        oCustomerAgeRange.TagName = _customerTagName;
                        oCustomerAgeRange.CreationDate = DateTime.Now;
                        db.CustomerAgeRange.Add(oCustomerAgeRange);
                        db.SaveChanges();
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    if (existAgeRange != null && existAgeRange.TagName != _customerTagName && existAgeRange.BookedNumberId == null)
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return Result;
                    }
                    if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId != null && userSelectedPlan != null))
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    }
                    //if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId != null && userSelectedPlan == null))
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //}
                    //if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId == null && userSelectedPlan != null))
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //    return Result;
                    //}
                    //if (existAgeRange != null && existAgeRange.TagName != _customerTagName && existAgeRange.BookedNumberId == null)
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //    return Result;
                    //}
                    //if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId == null && userSelectedPlan != null))
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //    return Result;
                    //}
                    //if (existAgeRange != null && existAgeRange.TagName != _customerTagName && (existAgeRange.BookedNumberId != null && userSelectedPlan == null))
                    //{
                    //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    //    return Result;
                    //}
                    if (customerAgeRange == null && (userSelectedPlan == null && (numberList != null && numberList.Count() == 0)))
                    {
                        List<AgeRangeLookup> ageRangeList = db.AgeRangeLookup.ToList();

                        CustomerAgeRange oCustomerAgeRange = new CustomerAgeRange();
                        oCustomerAgeRange.SubRegId = regId;
                        oCustomerAgeRange.MainRegId = regId;
                        oCustomerAgeRange.AgeRangeId = ageRangeList != null && ageRangeList.Count() > 0 ? ageRangeList.FirstOrDefault().AgeRangeId : 1;
                        oCustomerAgeRange.TagName = _customerTagName;
                        oCustomerAgeRange.CreationDate = DateTime.Now;
                        db.CustomerAgeRange.Add(oCustomerAgeRange);
                        db.SaveChanges();
                    }
                }
            }
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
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
}