using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using LP.WSC.Micro.DataContract.NBO.CancelReservation;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.NBO.CancelReservation
{
    public class NumberBooking 
    {
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"] ;
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;

        public bool cancelReservation(string MSISDN, out int responseCode)
        {
            responseCode = 2;

            if (!MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = COUNTRY_CODE + MSISDN;
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers booked_numbers = new Booked_Numbers();
                booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID && x.ReservationStatus != refunded && x.ReservationStatus != Termination));
                if (booked_numbers != null)
                {
                   responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                    if (db.Booked_Numbers.Where(y => y.BookedNumber == MSISDN && (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)).Count() == 0)
                    {
                        responseCode = '0';// NumberBookingAPIs.UnReserveNumber(MSISDN, MSISDN);
                        if (responseCode == 0 || responseCode == 5)
                        {
                            try
                            {
                                booked_numbers.ReservationStatus = (int)ReservationType.cancel;
                                booked_numbers.CancelReservationTime = DateTime.Now;
                                //db.Booked_Numbers.Remove(booked_numbers);
                                db.SaveChanges();
                                result = true;
                            }
                            catch (Exception )
                            {
                                responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, booked_numbers.BookedNumber);
                                result = false;
                            }
                        }
                    }
                    else
                    {
                        if (booked_numbers.ReservationStatus != (int)ReservationType.commit && booked_numbers.ReservationStatus != (int)ReservationType.CommitedWaitingPayment)
                        {
                            booked_numbers.ReservationStatus = (int)ReservationType.cancel;
                            db.SaveChanges();
                            responseCode = 0;
                            result = true;
                        }
                        else
                        {
                            responseCode = 2;
                            result = false;
                        }
                    }
                }
            }

            return result;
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