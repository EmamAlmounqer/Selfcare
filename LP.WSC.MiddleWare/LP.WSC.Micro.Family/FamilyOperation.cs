using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.ServiceModel;
using LP.WSC.Core.General;
using static LP.WSC.Micro.Family.DataContract.FamilyDataContracts;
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

namespace LP.WSC.Micro.Family
{
    public class FamilyOperation : OperationBase
    
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static string VerficationCodeExpiryPeriod = ConfigurationManager.AppSettings["VerficationCodeExpiryPeriod"].ToString();
        private ValidationMsg validationMsg = new ValidationMsg();

        public CommitResult commitReservation(string bookingCode)
        {
            CommitResult commitResult = new CommitResult();
            NumberBooking numberBookingObj = new NumberBooking();
            RegexUtilities regexUtilities = new RegexUtilities();

            int responseCode = 0;
            string errorMsg = string.Empty;
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return commitResult;
            }

            string RegId = ClientContext.Instance["RegId"];
            bool IsSocialLoginExpired = regexUtilities.IsSocialLoginExpired(RegId);
            if (IsSocialLoginExpired == false)
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return commitResult;
            }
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
            else
                commitResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return commitResult;
        }

        public booleanResult Register(string Email, string lang, string ChannelID)
        {
            Registration reg = new Registration();
            Registration regUsingDeviceID = null;
            int RegistarionId = 0;
            booleanResult result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                try
                {
                   
                    AddCustomerResponse AddCusomer = CRMWrapper.AddCusomer(new AddCustomerRequest() { emailaddress = Email });
                    if (AddCusomer.StatusCode != (int)CRMEnums.CRM_Response.Success || AddCusomer.Data == null || string.IsNullOrEmpty(AddCusomer.Data.ContactId) || string.IsNullOrEmpty(AddCusomer.Data.AccountNo))
                    {
                        LP.WSC.Core.Logs.Logs.IntegrationError("CRM-AddCusomer, in Register API , Email=" + Email, "ErrorCode: " + AddCusomer.StatusCode + " message: " + AddCusomer.Status, AddCusomer.Data);
                        result.Response = validationMsg[ResponseCode.thisEmailAlreadyExistInCRM].Result;
                        return result;
                    }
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
                    }
                    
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
                CommonUtilites.CallNotification("Register", null, Email);
            }
            HttpClientContext.Add("Email",/* DeviceID*/Email);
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

            Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return Result;
        }

        public ReservationRandomDetailsResponse ReservRandomNumber( string Email)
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
            Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return Result;
        }
    }
}