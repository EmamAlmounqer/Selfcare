using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.CancelCommitReservation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using LP.Core.Utilities.Logging;
using System.Threading.Tasks;

namespace LP.WSC.Micro.NBO.CancelCommitReservation
{
    public class CancelCommitReservationOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        public booleanResult CancelCommitReservation(string bookingCode)
        {
            booleanResult Result = new booleanResult();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            using (WSCEntities db = new WSCEntities())
            {
                string MSISDN = string.Empty;
                var bookedNumber = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(z => z.NumberBookingCode == bookingCode && z.RegId == regId && z.ReservationStatus == (int)ReservationType.commit);
                if (bookedNumber == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
                    return Result;
                }
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(bookedNumber.BookedNumber);
                int responseCode = -1;
                bool isNumberReserved = false;
                if (bookedNumber.ReservationStatus == (int)ReservationType.commit && bookedNumber.Registration.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) && bookedNumber.BookingStatus == 0)
                {
                    responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                    if (responseCode == 0)
                    {
                        try
                        {
                            isNumberReserved = true;
                            bookedNumber.ReservationStatus = (int)ReservationType.cancel;
                            bookedNumber.CancelReservationTime = DateTime.Now;
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, bookedNumber.BookedNumber);
                        }
                    }
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.YouCantCancelRedeemedNumber].Result;
                    return Result;

                }
                if (isNumberReserved)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Result;
                }
                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
                    return Result;
                }
            }
        }
    }
}