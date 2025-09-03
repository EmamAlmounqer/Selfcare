using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using System.Configuration;
using System.Runtime.Remoting.Messaging;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.NBO.ReserveNumbers.API
{
    public class ReserveNumbersOperation : OperationBase
    {
        private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];
        private string InitialReserveUsingdeviceIdPeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReserveUsingdeviceIdPeriod"];
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string InitialReserveAfterAccountCreation = System.Configuration.ConfigurationManager.AppSettings["InitialReserveAfterAccountCreation"];
        public ReservationResponse Reservation(string MSISDN, string lang)
        {
            ReservationResponse Result = new ReservationResponse();
            NumberBooking numberBookingObj = new NumberBooking();
            int result = 0;
            string bookingCode = string.Empty;
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            MSISDN = MSISDN.Replace(" ", "");
            string _bookingCode = string.Empty;
            string ReservationDate = string.Empty;
            MSISDN = MSISDN.Replace(" ", "");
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

        public ReservationRandomResponse ReserveRandomForMNP(string externalNumber, int operatorId, string lang)
        {
            ReservationRandomResponse Result = new ReservationRandomResponse();
            NumberBooking numberBookingObj = new NumberBooking();

            int result = 0;
            string bookingCode = string.Empty;
            string Email = null;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
            }
            string _bookingCode = string.Empty;
            string ReservationDate = string.Empty;
            BookedNumber bookedNumber;
            bool initialreservation = numberBookingObj.ReserveRandomForMNP(Email, externalNumber, operatorId, lang, out bookedNumber, out result);
            Result.ListResult = bookedNumber;
            if (result == 0 && initialreservation)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (result == 1)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.YouAlreadyHaveInitialNumberToMNP].Result;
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
            else if (result == 10)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.VirginDeviceIdShouldBeProvided].Result;
                return Result;
            }
            else if (result == 11)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.TheExternalNumberAlreadyReserved].Result;
                return Result;
            }
            else if (result == 12)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.InvalidLengthForExternalNumber].Result;
                return Result;
            }
            else if (result == 13)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Result;
            }

            Result.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            return Result;
        }


        public booleanResult ExtendReservations(string MSISDN, int ExtendDays)
        {
            booleanResult Result = new booleanResult();
            try
            {
                using (WSCEntities context = new WSCEntities())
                {
                    Booked_Numbers numbers = context.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN);

                    numbers.BookingExpiryDate = numbers.BookingExpiryDate.Value.AddDays(ExtendDays);
                    context.SaveChanges();
                }

                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            catch
            {

                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Result;

        }

        public ReservationRandomDetailsResponse ReservRandomNumber()
        {
            ReservationRandomDetailsResponse Result = new ReservationRandomDetailsResponse();
            NumberBooking numberBookingObj = new NumberBooking();
            int result = 0;
            string Email = null;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else if ((!string.IsNullOrEmpty(HttpClientContext.Get("Email")) || !string.IsNullOrEmpty(HttpClientContext.Get("RegId"))))
            {
                Email = HttpClientContext.Get("Email");
                regId = Convert.ToInt32(HttpClientContext.Get("RegId"));
            }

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


        public booleanResult RandomConfirmation()
        {
            NumberBooking numberBookingObj = new NumberBooking();
            string SessionId = (string)HttpClientContext.Get("APISessionId");

            DateTime InitialexpiryDate = numberBookingObj.Intervalfun(InitialReservePeriod);
            booleanResult Result = new booleanResult();
            //try
            //{
            using (WSCEntities context = new WSCEntities())
            {
                //string Regid = context.WSCAPISession.FirstOrDefault(x => x.WSCAPISessionID == SessionId && x.APIKey == "RegId").APIValue;
                //int RegidInt = int.Parse(Regid);
                int RegidInt = Convert.ToInt32(ClientContext.Instance["RegId"]);
                var bookedNumber = context.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegId == RegidInt && x.ReservationStatus == 1);
                if (bookedNumber == null)
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }
                Registration RegistrationDetails = context.Registration.FirstOrDefault(x => x.ID == RegidInt);
                string userEmail = RegistrationDetails.Email;
                string UsePassword = RegistrationDetails.Password;

                if ((userEmail != null && UsePassword != null) || (RegistrationDetails.RegistrationLoginProvider != null && RegistrationDetails.RegistrationLoginProvider.Count() != 0)) InitialexpiryDate = numberBookingObj.Intervalfun(InitialReserveAfterAccountCreation);

                if (bookedNumber != null)
                {
                    var IMSE_Details = context.ESimDetails.FirstOrDefault(x => x.RegID == RegidInt && x.IsValid == true);


                    if (IMSE_Details != null)
                    {
                        bookedNumber.BookingExpiryDate = InitialexpiryDate;

                        Booked_Numbers paidNumber = context.Booked_Numbers.Where(x => x.RegId == RegistrationDetails.ID && x.IsPrimary && x.ServicePaymentId != null && x.ServicePayment.PaymentStatus!=(int)Core.Utilites.PaymentStatus.Void && x.VanityLevelId == bookedNumber.VanityLevelId && (x.ReservationStatus == (int)ReservationType.cancel|| x.ReservationStatus == (int)ReservationType.autoCancel) && x.BookingStatus!=1).OrderByDescending(y => y.ReservationTime).FirstOrDefault();
                        if (paidNumber != null)
                        {
                            VanityLevels vanityDetails = context.VanityLevels.FirstOrDefault(x => x.VanityID == bookedNumber.VanityLevelId && (x.Version == VanityVersion || x.Version == null));
                            bookedNumber.ReservationStatus = (int)ReservationType.commit;
                            bookedNumber.ServicePaymentId = paidNumber.ServicePaymentId;

                            VanityLevels vanitylevels = new VanityLevels();

                            string commitPeriod = "";
                            commitPeriod = vanityDetails.CommitPeriod;
                            bookedNumber.CommitReservationTime = DateTime.Now;
                            DateTime commitexpiryDate = Intervalfun(commitPeriod);
                            bookedNumber.BookingExpiryDate = commitexpiryDate;
                            bookedNumber.ProductCode = paidNumber.ProductCode;


                        }
                        context.SaveChanges();

                        HttpClientContext.Add("BookedNumber", bookedNumber.BookedNumber.Remove(0, 3));
                        HttpClientContext.Add("ResponseCode", "QuickActivation");
                    }
                    else
                    {
                        bookedNumber.BookingExpiryDate = InitialexpiryDate;

                        Booked_Numbers paidNumber = context.Booked_Numbers.Where(x => x.RegId == RegistrationDetails.ID && x.IsPrimary && x.ServicePaymentId != null && x.ServicePayment.PaymentStatus != (int)Core.Utilites.PaymentStatus.Void && x.VanityLevelId == bookedNumber.VanityLevelId && x.ReservationStatus != (int)ReservationType.Termination).OrderByDescending(y => y.ReservationTime).FirstOrDefault();
                        if (paidNumber != null)
                        {
                            VanityLevels vanityDetails = context.VanityLevels.FirstOrDefault(x => x.VanityID == bookedNumber.VanityLevelId && (x.Version == VanityVersion || x.Version == null));
                            bookedNumber.ReservationStatus = (int)ReservationType.commit;
                            bookedNumber.ServicePaymentId = paidNumber.ServicePaymentId;

                            VanityLevels vanitylevels = new VanityLevels();

                            string commitPeriod = "";
                            commitPeriod = vanityDetails.CommitPeriod;
                            bookedNumber.CommitReservationTime = DateTime.Now;
                            DateTime commitexpiryDate = Intervalfun(commitPeriod);
                            bookedNumber.BookingExpiryDate = commitexpiryDate;
                            bookedNumber.ProductCode = paidNumber.ProductCode;


                        }

                        context.SaveChanges();
                        HttpClientContext.Add("BookedNumber", bookedNumber.BookedNumber.Remove(0, 3));
                        HttpClientContext.Add("ResponseCode", "8");
                    }

                }

                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Result;
                }
            }

            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
            //}
            //catch
            //{

            //    Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            //}
            //return Result;

        }


        public DateTime Intervalfun(string resarvationPeriod)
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
    }
}
