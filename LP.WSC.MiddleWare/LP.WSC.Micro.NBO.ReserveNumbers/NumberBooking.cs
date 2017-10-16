using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System.Text.RegularExpressions;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.NBO.ReserveNumbers
{
    public class NumberBooking
    {
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int MaximumCountOfReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbers"]);
        private int MaximumCountOfCommitReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfCommitReservedNumbers"]);
        private string DefaultVanityLevel = System.Configuration.ConfigurationManager.AppSettings["DEFAULT_VANITY_LEVEL"];
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"];
        private static string DeliveryFees = System.Configuration.ConfigurationManager.AppSettings["DELIVERY_FEES"];
        private string DefaultSearchPattern = System.Configuration.ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;
        public bool initialReservation(string Email, string MSISDN, string lang, out string _bookingCode, out string ReservationDate, out int responseCode)
        {
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
#pragma warning disable CS0219 // Variable is assigned but its value is never used
            bool flag = false;
#pragma warning restore CS0219 // Variable is assigned but its value is never used
            param.Add(new @params{ key="email",value= Email });
            while (MSISDN.StartsWith("0"))
            {
                MSISDN.Remove(0);
            }
            if (string.IsNullOrEmpty(lang) || lang.ToLower() != "ar")
            {
                lang = "en";
            }
            //if (!((Regex.Match(MSISDN.Trim(), @"" + COUNTRY_CODE + "([0-9]{9})$").Success &&MSISDN.Length==12) || (Regex.Match(MSISDN.Trim(), "([0-9]{9})$").Success&&MSISDN.Length==9)))
            //{
            //    responseCode = 1;
            //    return false;
            //}
            ReservationDate = string.Empty;
            _bookingCode = string.Empty;
            if (!MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = COUNTRY_CODE + MSISDN;
            string MSISDN_returnFromNobill = MSISDN.StartsWith(COUNTRY_CODE)?MSISDN.Remove(0,3):MSISDN;
            MSISDN_returnFromNobill="0"+MSISDN_returnFromNobill;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (BookedNumber != null && (BookedNumber.ReservationStatus == (int)ReservationType.initial || BookedNumber.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                {
                    responseCode = 3;
                    return false;
                }
                if (BookedNumber != null && BookedNumber.ReservationStatus == (int)ReservationType.commit)
                {
                    responseCode = 2;
                    return false;
                }
                List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
                NobillCommunicator.NumberManagementCalls.Response numberCollection = NumberBookingAPIs.SearchNumber(MSISDN, 1, 1);
                if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
                {
                    //if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                    //{
                        AvailableNumberList = convertToList(numberCollection.Numbers);
                    //}
                }
                else
                {
                    responseCode = 2;
                    return false;
                }
                if (AvailableNumberList.Count > 0 && AvailableNumberList.FirstOrDefault().phoneNumber == MSISDN_returnFromNobill)
                {
                    Registration registrationTbl = db.Registration.FirstOrDefault(x => x.Email == Email);

                    if (registrationTbl != null)
                    {

                        if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate > DateTime.Now).Count() >= MaximumCountOfReservedNumbers)
                        {// MAXIMUM NUMBER OF  Reservation

                            responseCode = 6;
                            return false;
                        }

                        if (registrationTbl.Booked_Numbers.Where(x => x.ReservationStatus == (int)ReservationType.commit).Count() >= MaximumCountOfCommitReservedNumbers)
                        {// MAXIMUM NUMBER OF  Commit Reservation

                            responseCode = 9;
                            return false;
                        }
                        string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));

                       // var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && z.BookingStatus == 1);

                         responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, MSISDN); // NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, MSISDN, MSISDN);
                        if (responseCode != 0)
                        {
                            responseCode = 2;
                            return false;
                        }
                        DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
                        Booked_Numbers booked_numbers = new Booked_Numbers();
                        booked_numbers.RegId = registrationTbl.ID;
                        booked_numbers.BookedNumber = MSISDN;
                        booked_numbers.ReservationTime = DateTime.Now;
                        booked_numbers.ReservationStatus = (int)ReservationType.initial;
                        booked_numbers.BookingStatus = 0;
                        booked_numbers.NumberBookingCode = bookingCode;
                        booked_numbers.BookingExpiryDate = InitialexpiryDate;
                        booked_numbers.Email = Email;
                        booked_numbers.UserIP = HttpContext.Current.Items["UserIP"].ToString();
                        booked_numbers.VanityLevelId = 1;
                        booked_numbers.Language = lang;
                        db.Booked_Numbers.Add(booked_numbers);
                        db.SaveChanges();
                        _bookingCode = booked_numbers.NumberBookingCode;
                        ReservationDate = String.Format("{0:dd-MM-yyyy HH:mm:ss}", Convert.ToDateTime(booked_numbers.ReservationTime.Value.ToUniversalTime().ToString()));
                        responseCode = 0;
                        HttpClientContext.Add("BookedNumber", MSISDN);
                        HttpClientContext.Add("uniqueDeviceId", registrationTbl.DeviceId);
                        HttpClientContext.Add("InitialReservePeriod", InitialReservePeriod);
                        //for (int i = 0; i < 9; i++)
                        //{
                        //    if (flag == false)
                        //    {
                        //        try
                        //        {
                        //            Url = deepLinkingGeneration.GetDeepLinking("abc", "abc", param);
                        //            flag = true;
                        //        }
                        //        catch
                        //        {
                        //            flag = false;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        break;
                        //    }
                        //}
                        //HttpClientContext.Add("DP_BuilsYourPlan_URL", Url);

                        return true;
                    }
                    else
                    {
                        responseCode = 7;
                        return false;
                    }
                }
                else
                {
                    responseCode = 4;
                    return false;
                }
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
                    //responseCode ='0';// NumberBookingAPIs.UnReserveNumber(MSISDN, MSISDN);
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
        private List<AvailableNumbers> convertToList(string[] numberList)
        {

            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            VanityLevels MainVanityLevel = GetAllVanityLevel().FirstOrDefault();

            string[] numberArray = Array.FindAll<string>(numberList, delegate(string nameValuePair)
            {
                string[] numberArr = nameValuePair.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (numberArr.Length == 2 && !string.IsNullOrEmpty(numberArr[0]))
                {
                    AvailableNumbers AvailableNumber = new AvailableNumbers();
                    string num = "0" + numberArr[0].Substring(3);
                    AvailableNumber.phoneNumber = num;
                    AvailableNumber.price = MainVanityLevel.Price.ToString();
                    AvailableNumber.DeliveryFees = DeliveryFees;
                    AvailableNumbersList.Add(AvailableNumber);
                    return true;
                }

                return false;
            });

            return AvailableNumbersList;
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
        private List<VanityLevels> GetAllVanityLevel()
        {
            using (WSCEntities db = new WSCEntities())
            {
                //var vanitLevel = db.VanityLevels.ToList();
                var vanitLevel = db.VanityLevels.Where(v => v.IsActive == true).ToList();

                return vanitLevel;
            }
        }

    }
}