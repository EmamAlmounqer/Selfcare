using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbersWithoutCheck;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.Core;

namespace LP.WSC.Micro.NBO.ReserveNumbersWithoutCheck
{
    public class NumberBooking
    {
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int MaximumCountOfReservedNumbersToChange = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbersToChange"]);
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"];
        private static string DeliveryFees = System.Configuration.ConfigurationManager.AppSettings["DELIVERY_FEES"];
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;
        public bool initialReservation(int regId,string Email, string MSISDN, out string _MSISDN, out string _bookingCode, out string ReservationDate, out int responseCode)
        {
            _MSISDN = string.Empty;
            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            ReservationDate = string.Empty;
            _bookingCode = string.Empty;

            string MSISDN_returnFromNobill = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN.Remove(0, 3) : MSISDN;
            MSISDN_returnFromNobill = "0" + MSISDN_returnFromNobill;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (BookedNumber != null && (BookedNumber.ReservationStatus == (int)ReservationType.initial || BookedNumber.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                {
                    responseCode = 3;
                    return false;
                }
                if (db.Booked_Numbers.Any(p=>p.RegId==regId && p.ReservationStatus==(int)ReservationType.MNPInitial))
                {
                    responseCode = 13;
                    return false;
                }
                //if (BookedNumber != null && BookedNumber.ReservationStatus == (int)ReservationType.commit)
                //{
                //    responseCode = 2;
                //    return false;
                //}
                //List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
                //NobillCommunicator.NumberManagementCalls.Response numberCollection = NumberBookingAPIs.SearchNumber(MSISDN, 1, 1);
                //if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
                //{
                //    AvailableNumberList = convertToList(numberCollection.Numbers);
                //}
                //else
                //{
                //    responseCode = 2;
                //    return false;
                //}
                //if (AvailableNumberList.Count > 0 && AvailableNumberList.FirstOrDefault().phoneNumber == MSISDN_returnFromNobill)
                //{
                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.Email == Email || x.ID == regId);

                if (registrationTbl != null)
                {
                    if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 1).Count() == 0)
                    {
                        responseCode = 11;
                        return false;
                    }
                    if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.InitialToChangeNumber && x.BookingExpiryDate > DateTime.Now).Count() >= MaximumCountOfReservedNumbersToChange)
                    {
                        responseCode = 10;// MAXIMUM NUMBER OF  Reservation
                        return false;
                    }
                }

                if (registrationTbl != null)
                {
                    string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
                    NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(MSISDN);
                    if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
                    {
                        responseCode = NumberBookingAPIs.ReserveVanityNumber(MSISDN, numberResponse.Number.Category);
                        if (responseCode != 0)
                        {
                            responseCode = 2;
                            return false;
                        }
                    }
                    else
                    {
                        responseCode = 2;
                        return false;
                    }

                    _MSISDN = MSISDN;
                    DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
                    Booked_Numbers booked_numbers = new Booked_Numbers();
                    booked_numbers.RegId = registrationTbl.ID;
                    booked_numbers.BookedNumber = MSISDN;
                    booked_numbers.ReservationTime = DateTime.Now;
                    booked_numbers.ReservationStatus = (int)ReservationType.InitialToChangeNumber;
                    booked_numbers.BookingStatus = 0;
                    booked_numbers.NumberBookingCode = bookingCode;
                    booked_numbers.BookingExpiryDate = InitialexpiryDate;
                    booked_numbers.Email = Email;
                    booked_numbers.UserIP = HttpContext.Current.Items["UserIP"].ToString();
                    booked_numbers.VanityLevelId = numberResponse.Number.Category;
                    booked_numbers.Language = "en";
                    db.Booked_Numbers.Add(booked_numbers);
                    db.SaveChanges();
                    _bookingCode = booked_numbers.NumberBookingCode;
                    ReservationDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(booked_numbers.ReservationTime.Value.ToUniversalTime().ToString()));
                    responseCode = 0;
                    if (numberResponse.Number.Category != (int)VanityLevelId.Free && numberResponse.Number.Category != (int)VanityLevelId.Bronze)
                    {
                        ValidateVanityNumberWithPlans.SavePlanForTheVanityNumber(numberResponse.Number.Category);
                    }
                    HttpClientContext.Add("BookedNumber", booked_numbers.BookedNumber);
                    string DeviceID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"];
                    HttpClientContext.Add("uniqueDeviceId", DeviceID);

                    return true;
                }
                else
                {
                    responseCode = 7;
                    return false;
                }
                //}
                //else
                //{
                //    responseCode = 4;
                //    return false;
                //}
            }
        }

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
                    if (db.Booked_Numbers.Where(y => y.BookedNumber == MSISDN && (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)).Count() == 0)
                    {
                        responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                        if (responseCode == 0 || responseCode == 5)
                        {
                            try
                            {
                                booked_numbers.ReservationStatus = (int)ReservationType.cancel;
                                booked_numbers.CancelReservationTime = DateTime.Now;
                                db.SaveChanges();
                                result = true;
                            }
                            catch (Exception ex)
                            {
                                LP.WSC.Core.Logs.Logs.Error(ex, null);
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

        private List<AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                AvailableNumbers AvailableNumber = new AvailableNumbers();
                string num = "0" + item.Value.Substring(3);
                AvailableNumbersList.Add(new AvailableNumbers() { phoneNumber = num });
            }

            return AvailableNumbersList;
        }
    }
}