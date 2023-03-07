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
using LP.WSC.Core.NotificationIntegration;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.Family.V2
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


        public CommitResult commitReservation(List<string> bookingCode)
        {
            CommitResult commitResult = new CommitResult();
            NumberBooking numberBookingObj = new NumberBooking();
            RegexUtilities regexUtilities = new RegexUtilities();

            int responseCode = 0;
            string errorMsg = string.Empty;
            string Email = string.Empty;
            //if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            //{
            //    Email = ClientContext.Instance["Email"].Trim();
            //}
            //else
            //{
            //    commitResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return commitResult;
            //}

            //string RegId = ClientContext.Instance["RegId"];
            //bool IsSocialLoginExpired = regexUtilities.IsSocialLoginExpired(RegId);
            //if (IsSocialLoginExpired == false)
            //{
            //    commitResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            //    return commitResult;
            //}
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
            booleanResult result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {


                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    //int FatherRegidInt = int.Parse(FatherRegid);
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                    var FatherBookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == FatherRegidInt && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    var checkEmail = db.Booked_Numbers.FirstOrDefault(x => x.Email == Email && x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1);
                    POPlanServices cleint = new POPlanServices();
                    var prodact = cleint.GetProductByCode(Int32.Parse(FatherRegistration.ProductCode), out resultCode);
                    var Category = prodact.ProductAttributes.FirstOrDefault(x => x.Key == "ProductCategory" && x.Value == "Family");
                    Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();
                    Dictionary<string, string> customerDetails = new Dictionary<string, string>();
                    customerDetails["FamilyMember"] = "true";
                    product = cleint.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = customerDetails });
                    string familyProduct = product.ProductCode.ToString();


                    if (Category == null)
                    {
                        if (checkEmail != null)
                        {

                            //AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { emailaddress = Email, accounttype = "Prepaid", contactid = FatherRegistration.CustomerID });
                            //if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                            //{
                            //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                            //    result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                            //    return result;

                            //}
                            //reg = db.Registration.FirstOrDefault(x => x.Email == Email);
                            //bookedNumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == reg.ID);
                            //bookedNumber.CRMAccountID = /*Int32.Parse(AddAccounts.Data.AccountNo)*/1;
                            //bookedNumber.BookingExpiryDate = InitialexpiryDate;
                            //db.SaveChanges();

                            if ((!db.Booked_Numbers.Any(p => p.RegId == checkEmail.ID && p.ReservationStatus == (int)ReservationType.commit && (p.BookingExpiryDate > DateTime.Now || p.BookingStatus == 1) && p.ProductCode == familyProduct && p.Registration.ProductCode == familyProduct))
                            || !db.Access.Any(p => p.RegID == checkEmail.ID && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && (p.Booked_Numbers.BookingExpiryDate > DateTime.Now || p.Booked_Numbers.BookingStatus == 1) && p.Booked_Numbers.ProductCode == familyProduct && p.Registration.ProductCode == familyProduct && p.AccessTypeID == 1))
                            {
                                checkEmail.ProductCode = product.ProductCode.ToString();
                                checkEmail.Email = Email;
                                checkEmail.Registration.CustomerID = FatherRegistration.CustomerID;
                                db.Registration.Add(reg);
                            }

                            result.Response = validationMsg[ResponseCode.registeredEmail].Result;
                            return result;

                        }

                        else
                        {

                            //AddAccountsResponse AddAccounts = CRMWrapper.AddAccounts(new AddAccountsRequest() { emailaddress = Email, accounttype = "PrePaid", contactid = FatherRegistration.CustomerID });
                            //// AddAccountsResponse AddAccount = CRMWrapper.AddAccounts(new AddAccountsRequest() { emailaddress = Email,  accounttype = "PrePaid", contactid = FatherRegistration.CustomerID });
                            //if (AddAccounts.StatusCode != (int)CRMEnums.CRM_Response.Success || AddAccounts.Data == null || string.IsNullOrEmpty(AddAccounts.Data.AccountNo))
                            //{
                            //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                            //    result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                            //    return result;
                            //}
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
                                    IsEmailValidated = true


                                };
                                //if (AddAccounts.Data != null && AddAccounts.Data.AccountNo != null && AddAccounts.Data != null)
                                //{


                                // reg.AccountNumber = /*AddAccounts.Data.AccountNo = AddAccounts.Data.AccountNo*/"";
                                reg.CustomerID = FatherRegistration.CustomerID;

                                //}
                                //else
                                //{
                                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                                //    result.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                                //    return result;
                                //}
                                db.Registration.Add(reg);
                            }
                            else
                            {
                                reg.Email = Email;
                                reg.AcountStatus = (int)StatusCode.RegisteredInWSC;
                                reg.DateTime = DateTime.Now;
                                reg.IsActive = true;
                                reg.ChannelID = ChannelID;
                                reg.ProductCode = product.ProductCode.ToString();
                                reg.IsEmailValidated = true;

                                //if (AddAccounts.Data != null && AddAccounts.Data.AccountNo != null && AddAccounts.Data != null)
                                //{
                                // reg.AccountNumber = /*AddAccounts.Data.AccountNo = AddAccounts.Data.AccountNo;*/"";
                                reg.CustomerID = FatherRegistration.CustomerID;
                                //}
                                //else
                                //{
                                //    LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddAccounts.StatusCode + " message: " + AddAccounts.Status, AddAccounts.Data);
                                //    result.Response = validationMsg[ResponseCode.CRMGeneralError].Result;
                                //    return result;
                                //}
                            }

                            db.SaveChanges();
                            RegistarionId = reg.ID;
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
                // CommonUtilites.UpdateNotification(reg.ID, /*DeviceID*/Email, "Register");
                //  CommonUtilites.CallNotification("Register", null, email);
            }
            HttpClientContext.Add("Email",/* DeviceID*/Email);
            result.Response = validationMsg[ResponseCode.Success].Result;
            return result;
        }

        public ReservationResponse Reservation(string MSISDN, string Email, string process)
        {
            ReservationResponse Result = new ReservationResponse();
            NumberBooking_Reservation numberBookingObj = new NumberBooking_Reservation();
            int result = 0;
            string lang = "en";
            string bookingCode = string.Empty;

            // int regId = -1;
            //if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            //{
            //    Email = ClientContext.Instance["Email"];
            //   // regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            //}
            string _bookingCode = string.Empty;
            string ReservationDate = string.Empty;
            bool initialreservation = numberBookingObj.InitialReservation(Email, MSISDN, lang, process, out _bookingCode, out ReservationDate, out result);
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
                Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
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

        public ReservationRandomDetailsResponse ReservRandomNumber(string Email, string productcategory)
        {
            ReservationRandomDetailsResponse Result = new ReservationRandomDetailsResponse();
            NumberBooking_Reservation numberBookingObj = new NumberBooking_Reservation();
            int result = 0;

            int regId = -1;
            //if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            //{
            //    Email = ClientContext.Instance["Email"];
            //    regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            //}
            //else if ((!string.IsNullOrEmpty(HttpClientContext.Get("Email")) || !string.IsNullOrEmpty(HttpClientContext.Get("RegId"))))
            //{
            //    Email = HttpClientContext.Get("Email");
            //    regId = Convert.ToInt32(HttpClientContext.Get("RegId"));
            //}

            BookedNumber bookingnumber = new BookedNumber();
            bool initialreservation = numberBookingObj.ReservRandomNumber(Email, productcategory, out bookingnumber, out result);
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
            else if (result == 14)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.ThereisNoMainNumberforthisUser].Result;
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
                    string OldMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == FatherRegidInt && x.IsPrimary == true).BookedNumber;
                    var FatherRegistration = db.Registration.FirstOrDefault(x => x.ID == FatherRegidInt);
                    var bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (bookedNumberId == null)
                    {

                        result.Response = validationMsg[ResponseCode.InvalidMSISDN].Result;
                        return result;

                    }
                    else
                    {
                        access = db.Access.Where(x => x.RegID == FatherRegidInt && x.AccessTypeID == 1).ToList<Access>();
                        foreach (Access number in access)
                        {
                            if (number.BookedNumberID == bookedNumberId.ID)
                            {
                                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == number.BookedNumberID);
                                bookednumber.IsPrimary = true;
                                db.SaveChanges();
                            }
                            else
                            {

                                var bookednumber = db.Booked_Numbers.FirstOrDefault(x => x.ID == number.BookedNumberID && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                                if (bookednumber != null)
                                {
                                    bookednumber.IsPrimary = false;
                                    db.SaveChanges();
                                }
                            }

                        }
                        result.Response = validationMsg[ResponseCode.Success].Result;
                        //NotificationWrapper ChangNumber = new NotificationWrapper();
                        // ChangNumber.ChangeNumber(new Core.NotificationIntegration.NotificationContract.ChangeNumberRequest()
                        // {

                        //   oldmsisdn= OldMSISDN,
                        //   newmsisdn= MSISDN,
                        //   WaitResponse=false

                        // });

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
                    var bookedNumberId = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial) && x.Email == Email);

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
                            var assesRecord = db.Access.FirstOrDefault(x => x.BookedNumberID == bookedNumberId.ID && x.RegID == FatherRegidInt && x.AccessTypeID == 1);//if for the child the tage name save in the Accessmo on the booked number table
                            if (assesRecord != null)
                            {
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

        public booleanResult RemoveBooking(List<string> MSISDN)
        {
            booleanResult Result = new booleanResult();
            int regId = 0;
            Registration user = null;
            using (WSCEntities db = new WSCEntities())
            {
                //List<string> MSISDNByProcess = db.Booked_Numbers.Where(y => (MSISDN.Contains(y.BookedNumber) && y.ReservationStatus == 1 && y.ProductCode == "3"));
                string msisdn1;
                foreach (string msisdn in MSISDN)
                {
                    if (!msisdn.StartsWith(COUNTRY_CODE))
                    {
                        msisdn1 = CommonUtilites.AddCountryCodeToMSISDN(msisdn);

                    }
                    else
                    {
                        msisdn1 = msisdn;
                    }
                    string FatherSessionid = (string)HttpClientContext.Get("APISessionId");
                    //string FatherRegid = db.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == FatherSessionid && x.APIKey == "RegId").APIValue;
                    //int FatherRegidInt = int.Parse(FatherRegid);
                    int FatherRegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);

                    var userEmail = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == msisdn1 && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.initial));
                    if (userEmail != null)
                    {
                        user = db.Registration.FirstOrDefault(x => x.Email == userEmail.Email);
                        var access = db.Access.FirstOrDefault(x => x.BookedNumberID == userEmail.ID && x.AccessTypeID == 1);
                        if ((access != null && access.RegID == FatherRegidInt) || (access != null && user.ID == FatherRegidInt))
                        {
                            if (user != null)
                            {
                                regId = user.ID;
                            }
                            else
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
                                return Result;
                            }


                            if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == userEmail.BookedNumber && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
                            {
                                Result.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
                                //Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                return Result;
                            }
                            Booked_Numbers ActiveNumber = db.Booked_Numbers.FirstOrDefault(p => p.RegId == regId && p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

                            if (ActiveNumber != null && msisdn1 == ActiveNumber.BookedNumber)
                            {
                                Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == ActiveNumber.ID && p.ReservationStatus == (int)ReservationType.MNPInitial);
                                if (MNPNumber != null)
                                {
                                    MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                                    MNPNumber.CancelReservationTime = DateTime.Now;
                                    db.SaveChanges();
                                }
                            }

                            var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == msisdn1 && z.RegId == regId && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
                            int responseCode = -1;
                            bool isNumberReserved = false;
                            foreach (var number in bookedNumber)
                            {
                                Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                                if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && (number.Registration.Email.Equals(userEmail.Email, StringComparison.CurrentCultureIgnoreCase) || number.RegId == regId))
                                {
                                    responseCode = NumberBookingAPIs.UnReserveNumber(msisdn);
                                    if (responseCode == 0)
                                    {
                                        try
                                        {
                                            if (ActiveNumber != null && (number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.MNPInitial))
                                            {
                                                UpdatePromoCode(ActiveNumber.PromotionID ?? 0);
                                                ActiveNumber.PromotionID = null;
                                            }
                                            isNumberReserved = true;
                                            number.ReservationStatus = (int)ReservationType.cancel;
                                            number.CancelReservationTime = DateTime.Now;
                                            //ValidateVanityNumberWithPlans.CancelUserSelectedPlan(regId);
                                            if (MNPNumber != null)
                                            {
                                                MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                                                MNPNumber.CancelReservationTime = DateTime.Now;
                                            }
                                            UpdatePromoCode(number.PromotionID ?? 0);
                                            db.SaveChanges();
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
                            }
                            //if (isNumberReserved)
                            //{
                            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

                        }


                        else
                        {
                            Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;

                        }
                    }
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
                    var FatherMSISDN = db.Booked_Numbers.FirstOrDefault(x => x.RegId == access.RegID);
                    if (bookedNumberId != null && access != null)
                    {
                        List<EventParam> param = new List<EventParam>();
                        param.Add(new EventParam { Name = "Amount", Value = Amount.ToString() });
                        param.Add(new EventParam { Name = "MSISDN", Value = MSISDN });
                        param.Add(new EventParam { Name = "FatherMSISDN", Value = FatherMSISDN.BookedNumber });

                        HttpClientContext.Add("AlternativeEmail", FatherMSISDN.Email);
                        HttpClientContext.Add("RequestTopUP", param);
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


        public booleanResult SaveSelectedPlan(string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode)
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
                                            if ((oBooked_Numbers == null) || (oBooked_Numbers.BookingStatus == 1 && oBooked_Numbers.ReservationStatus == (int)ReservationType.commit))
                                            {
                                                UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                                {
                                                    CreationDate = DateTime.Now,
                                                    IsDiscounted = false,
                                                    SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                                    PromotionIDs = PromotionCodes,
                                                    RegId = MainRegId,
                                                    ProductCode = productCode,
                                                    BookedNumberId = Convert.ToInt32(oCustomerAgeRange.BookedNumberId),
                                                };
                                                db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                                //oBooked_Numbers.ProductCode = productCode;
                                                if (oCustomerAgeRange.Booked_Numbers != null)
                                                    oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                                db.SaveChanges();
                                                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            }
                                            else if (oCustomerAgeRange.Booked_Numbers != null && oCustomerAgeRange.Booked_Numbers.BookingStatus == 0 && oCustomerAgeRange.Booked_Numbers.ReservationStatus == (int)ReservationType.commit)
                                            {
                                                Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                            }
                                            else
                                            {
                                                vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                                //oBooked_Numbers.ProductCode = productCode;
                                                oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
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
                                                ProductCode = productCode,
                                            };
                                            db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                            if (oBooked_Numbers != null && !(oBooked_Numbers != null && oBooked_Numbers.ReservationStatus == 3 && oBooked_Numbers.BookingStatus == 1))
                                                oBooked_Numbers.ProductCode = productCode;
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                            //vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes);
                                            //db.SaveChanges();
                                            //Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                        db.SaveChanges();
                                        Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                    }
                                }
                                else
                                {
                                    var ChildNumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.ReservationStatus == 1 && x.RegId == MainRegId);


                                    UserSelectedPlan UserSelectedPlanobj = new UserSelectedPlan
                                    {
                                        CreationDate = DateTime.Now,
                                        IsDiscounted = false,
                                        SubscriptionTypeIDs = selectedSubscriptionTypeIDs,
                                        PromotionIDs = PromotionCodes,
                                        RegId = MainRegId,
                                        IsProductB = false,
                                        ProductCode = productCode,
                                        BookedNumberId = ChildNumber?.ID
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                    db.SaveChanges();
                                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                }
                            }
                            else
                            {
                                UserSelectedPlan oUserSelectedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == oCustomerAgeRange.SubRegId);
                                if (oUserSelectedPlan != null)
                                {
                                    if (oUserSelectedPlan.BookedNumberId != null && oUserSelectedPlan.BookedNumberId != 0)
                                    {
                                        if (oUserSelectedPlan.ServicePaymentId == null || oUserSelectedPlan.ServicePayment.IsConfirmed == true)
                                        {
                                            vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);
                                            var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                            if (registration != null)
                                                registration.ProductCode = productCode;
                                            Booked_Numbers oBooked_Numbers = db.Booked_Numbers.FirstOrDefault(x => x.ID == oUserSelectedPlan.BookedNumberId);
                                            //oBooked_Numbers.ProductCode = productCode;
                                            oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                            db.SaveChanges();
                                            Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                                        }
                                        else
                                            Results.Response = (new ValidationMsg())[ResponseCode.PendingPlans].Result;
                                    }
                                    else
                                    {
                                        vUpdateUserSelectedPlan(oUserSelectedPlan, selectedSubscriptionTypeIDs, PromotionCodes, productCode);

                                        var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                        if (registration != null)
                                            registration.ProductCode = productCode;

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
                                        BookedNumberId = Convert.ToInt32(oCustomerAgeRange.BookedNumberId),
                                        IsProductB = false,
                                        ProductCode = productCode,
                                    };
                                    db.UserSelectedPlan.Add(UserSelectedPlanobj);
                                    if (oCustomerAgeRange.Booked_Numbers != null)
                                        oCustomerAgeRange.Booked_Numbers.ProductCode = productCode;
                                    var registration = db.Registration.FirstOrDefault(x => x.ID == oCustomerAgeRange.SubRegId);
                                    if (registration != null)
                                        registration.ProductCode = productCode;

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
                Results.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Results;
            }
        }

        private void vUpdateUserSelectedPlan(UserSelectedPlan oUserSelectedPlan, string selectedSubscriptionTypeIDs, string PromotionCodes, string productCode)
        {
            oUserSelectedPlan.CreationDate = DateTime.Now;
            oUserSelectedPlan.SubscriptionTypeIDs = selectedSubscriptionTypeIDs;
            oUserSelectedPlan.PromotionIDs = PromotionCodes;
            oUserSelectedPlan.ProductCode = productCode;
        }

    }
}