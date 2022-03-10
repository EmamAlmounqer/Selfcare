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
            int regId = 0;
            string DeviceID = null;
            string Email = string.Empty;
            //    Email = "alzubialaa@gmail.com";
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = int.Parse(ClientContext.Instance["RegId"]);
            }
            else if (!string.IsNullOrEmpty(System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]))
            {
                DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                using (WSCEntities db = new WSCEntities())
                {
                    var user = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && x.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    if (user != null)
                    {
                        regId = user.ID;
                    }
                    else
                    {
                        Result.Response = (new ValidationMsg())[ResponseCode.ThereisnoReservedforthisDeviceId].Result;
                        return Result;
                    }
                }
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Result;
            }
           
            using (WSCEntities db = new WSCEntities())
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }
                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.RegId==regId && (z.ReservationStatus==(int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.InitialToChangeNumber|| z.ReservationStatus == (int)ReservationType.autoCancel)).ToList();
                int responseCode=-1;
                bool isNumberReserved = false;
                foreach (var number in bookedNumber)
                {
                    Booked_Numbers MNPNumber = db.Booked_Numbers.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                    if ((number.ReservationStatus == (int)ReservationType.initial || number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || number.ReservationStatus == (int)ReservationType.autoCancel) && (number.Registration.Email.Equals(Email, StringComparison.CurrentCultureIgnoreCase) || number.Registration.DeviceId == DeviceID))
                    {

                        responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);

                        if (responseCode == 0)
                        {
                            try
                            {
                                isNumberReserved = true;
                                number.ReservationStatus = (int)ReservationType.cancel;
                                number.CancelReservationTime =DateTime.Now;
                                if (MNPNumber != null)
                                {
                                    MNPNumber.ReservationStatus = (int)ReservationType.cancel;
                                    MNPNumber.CancelReservationTime = DateTime.Now;
                                }
                                db.SaveChanges();
                            }
                            catch (Exception)
                            {
                                responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                                number.ReservationStatus = (int)ReservationType.initial;
                                db.SaveChanges();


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