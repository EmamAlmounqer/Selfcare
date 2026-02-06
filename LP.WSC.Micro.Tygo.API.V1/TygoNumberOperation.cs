using LP.WSC.Core;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.V1;
using LP.WSC.Micro.DataContact.Tygo.V1.Validators;
using LP.WSC.NobillCommunicator;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;


namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoNumberOperation : IDisposable
    {

        public AvailableNumbersWithVanityLevelResponse GetAvailableNumbersByVanityId(int pageNumber, int pageSize, string vanityLevelIDs)
        {
            AvailableNumbersWithVanityLevelResponse response = new AvailableNumbersWithVanityLevelResponse();
            TygoNumbers TygoPlansObj = new TygoNumbers();
            int result = 0;
            List<AvailableNumbersWithVanityLevel> AvailableNumbers;
            bool numberListResponse = TygoPlansObj.GetAvailableNumberList(pageNumber, pageSize, vanityLevelIDs, out result, out AvailableNumbers);
            if (result == 0 && numberListResponse)
            {
                response.AvailableNumbers = AvailableNumbers;
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.Failed].Result;
            }
            return response;
        }


        public ReserveNumberResponse ReserveNumber(string MSISDN)
        {
            ReserveNumberResponse response = new ReserveNumberResponse();
            
            // Validate MSISDN format using reusable validation helper
            // This prevents injection of special characters or non-numeric values
            string errorMessage;
            if (!MSISDNValidationHelper.IsValidMSISDN(MSISDN, out errorMessage))
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                }
                return response;
            }

            TygoNumbers numberBookingObj = new TygoNumbers();
            TygoRegistrationOperation tygoRegistration = new TygoRegistrationOperation();
            int result = 0;
            string bookingCode = string.Empty;
            // MSISDN is already validated and contains only digits, no need to clean
            string _bookingCode = string.Empty;
            string ReservationDate = string.Empty;
            bool initialreservation = false;
            // calling registration
            string deviceId = HttpClientContext.Get("device-Id");
            
            // Validate device-id: must not be empty and must be at least 2 characters long(randomly choose this)
            if (string.IsNullOrEmpty(deviceId) || deviceId.Length < 2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                response.Response.ErrorMessage = "Please provide a device-id to reserve a number";
                return response;
            }
            
            var registration = tygoRegistration.Register();
            if (registration.Response.IsSuccess == true)
            {
                initialreservation = numberBookingObj.ReserveNumber(MSISDN, deviceId, out result, out ReservationDate, out bookingCode);

                response.BookingCode = bookingCode;
                response.ReservationDate = ReservationDate;
            }
            if (result == 0 && initialreservation)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return response;
            }
            else if (result == 1)
            {
                response.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
                return response;
            }
            else if (result == 2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
                return response;
            }
            else if (result == 3)
            {
                response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReservedButNotCommited].Result;
                return response;
            }
            else if (result == 4)
            {
                response.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
                return response;
            }
            else if (result == 5)
            {
                response.Response = (new ValidationMsg())[ResponseCode.VanityLevelIsNotSupported].Result;
                return response;
            }
            else if (result == 6)
            {
                response.Response = (new ValidationMsg())[ResponseCode.youhavependingreservations].Result;
                return response;
            }
            else if (result == 7)
            {
                response.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                return response;
            }
            else if (result == 8)
            {
                response.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;
                return response;
            }
            else if (result == 9)
            {
                response.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;
                return response;
            }
            else if (result == 10)
            {
                response.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return response;
            }
            else if (result == 11)
            {
                response.Response = (new ValidationMsg())[ResponseCode.TheVanityNumberIsNotMatchWithThePaidPlan].Result;
                return response;
            }
            else if (result == 12)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                return response;
            }

            response.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return response;
        }


        public booleanResult UnReserveNumber(string MSISDN)
        {
            booleanResult response = new booleanResult();
            
            // Validate MSISDN format using reusable validation helper
            string errorMessage;
            if (!MSISDNValidationHelper.IsValidMSISDN(MSISDN, out errorMessage))
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                    response.IsSuccess = false;
                    response.Response.ErrorMessage = "MSISDN is required";
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    response.IsSuccess = false;
                    response.Response.ErrorMessage = errorMessage ?? "MSISDN must contain only digits without spaces or formatting characters";
                }
                return response;
            }

            TygoNumbers tygoNumbers = new TygoNumbers();
            string bookingCode = string.Empty;
            int result = 0;
            string deviceId = HttpClientContext.Get("device-Id");
            // MSISDN is already validated and contains only digits, no need to clean
            bool unReserveResult = tygoNumbers.UnReserveNumber(MSISDN, deviceId, out result);
            
            response.MSISDN = MSISDN; // Always include MSISDN in response
            
            if (unReserveResult && result == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                response.IsSuccess = true;
                response.Message = "Number successfully unreserved";
            }
            else if (result == 2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
                response.IsSuccess = false;
                response.Response.ErrorMessage = "No reservation found for this device";
            }
            else if (result == 3)
            {
                response.Response = (new ValidationMsg())[ResponseCode.YouCanNotCancelYourOwnNumber].Result;
                response.IsSuccess = false;
                response.Response.ErrorMessage = "Cannot cancel your own number";
            }
            else if (result == 4)
            {
                response.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                response.IsSuccess = false;
                response.Response.ErrorMessage = "Cannot unreserve number. Order is in a state that prevents unreservation.";
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.Failed].Result;
                response.IsSuccess = false;
                response.Response.ErrorMessage = "Failed to unreserve number";
            }
            
            return response;
        }


        public booleanResult ExtendNumberReservation(string MSISDN)
        {
            booleanResult response = new booleanResult();
            
            // Validate MSISDN format using reusable validation helper
            string errorMessage;
            if (!MSISDNValidationHelper.IsValidMSISDN(MSISDN, out errorMessage))
            {
                if (string.IsNullOrEmpty(MSISDN))
                {
                    response.Response = (new ValidationMsg())[ResponseCode.MissingRequiredFields].Result;
                    response.IsSuccess = false;
                    response.Response.ErrorMessage = "MSISDN is required";
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Incorrect_PhoneNumber].Result;
                    response.IsSuccess = false;
                    response.Response.ErrorMessage = errorMessage ?? "MSISDN must contain only digits without spaces or formatting characters";
                }
                return response;
            }

            TygoNumbers tygoNumbers = new TygoNumbers();
            string bookingCode = string.Empty;
            string deviceId = HttpClientContext.Get("device-Id");
            int result = 0;
            // MSISDN is already validated and contains only digits, no need to clean
            bool extentResult = tygoNumbers.ExtendNumberReservation(MSISDN, deviceId, out result);
            if (extentResult && result == 0)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (result == 2)
            {
                response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
            }
            else
            {
                response.Response = (new ValidationMsg())[ResponseCode.Failed].Result;
            }
            return response;
        }



        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}