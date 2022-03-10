using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.CancelReservation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.NBO.CancelReservation
{
    public class CancelReservationOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];

        public booleanResult CancelReservation(string MSISDN) {

            booleanResult Result = new booleanResult();
         
            NumberBooking numberBookingObj = new NumberBooking();
#pragma warning disable CS0219 // Variable is assigned but its value is never used
            int result = 0;
#pragma warning restore CS0219 // Variable is assigned but its value is never used
            string Email = string.Empty;
            //    Email = "alzubialaa@gmail.com";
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
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }
                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.RegId==regId &&( z.ReservationStatus==(int)ReservationType.initial||z.ReservationStatus==(int)ReservationType.InitialToChangeNumber)).ToList();
                int responseCode=-1;
                bool isNumberReserved = false;
                foreach (var number in bookedNumber)
                {

                    if ((number.ReservationStatus == (int)ReservationType.initial ||number.ReservationStatus == (int)ReservationType.InitialToChangeNumber) && number.Registration.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase))
                    {

                        responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);

                        if (responseCode == 0)
                        {
                            try
                            {
                                isNumberReserved = true;
                                number.ReservationStatus = (int)ReservationType.cancel;
                                db.SaveChanges();
                            }
                            catch (Exception)
                            {
                                responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                            
                            }
                        }
                    }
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

            //bool initialreservation = numberBookingObj.cancelReservation(MSISDN, out result);
            //if (result == 0)
            //{
            //    Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //    return Result;
            //}
            //else if (result == 1)
            //{
            //    Result.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
            //    return Result;
            //}
            //else if (result == 2)
            //{
            //    Result.Response = (new ValidationMsg())[ResponseCode.YouCantCancelCommitedReservation].Result;
            //    return Result;
            //}
            //else if (result == 5)
            //{
            //    Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
            //    return Result;
            //}
            //else
            //{
            //    Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            //      return Result;
            //}

            //Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            //  return Result;
        }

    }
}