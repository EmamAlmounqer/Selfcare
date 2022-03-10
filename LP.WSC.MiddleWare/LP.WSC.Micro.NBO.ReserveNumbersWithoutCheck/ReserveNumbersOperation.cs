using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbersWithoutCheck;
using System;
using System.Configuration;
using System.Linq;

namespace LP.WSC.Micro.NBO.ReserveNumbersWithoutCheck
{
    public class ReserveNumbersWithoutCheckOperation : OperationBase
    {
        public ReservationResponse ReservationWithoutCheck(string MSISDN)
        {
            ReservationResponse Result = new ReservationResponse();
            NumberBooking numberBookingObj = new NumberBooking();   
            int result = 0;
            string bookingCode = string.Empty;
            string Email =null;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            string _bookingCode=string.Empty;
            string ReservationDate = string.Empty;
            string _MSISDN = string.Empty;
            bool initialreservation = numberBookingObj.initialReservation(regId, Email, MSISDN, out _MSISDN, out _bookingCode, out ReservationDate, out result);
            Result.bookingCode = _bookingCode;
            Result.ReservationDate = ReservationDate;
            Result.MSISDN = _MSISDN;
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
            else if (result == 7)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.NotRegisteredInWSC].Result;
                  return Result;
            }
            else if (result == 10)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.youAlreadyHaveReservedNumberToChange].Result;
                return Result;
            }
            else if (result == 11)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.youMustHaveActiveNumberToChangeIt].Result;
                return Result;
            }
            else if (result == 13)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.YouReservedNumberToChangeMNP].Result;
                return Result;
            }
            Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return Result;
        }
    }
}