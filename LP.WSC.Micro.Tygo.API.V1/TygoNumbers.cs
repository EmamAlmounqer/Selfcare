using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;
using LP.WSC.Core.POPlanServices;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.Tygo.V1;
using LP.WSC.Micro.NBO.AvailableNumbers;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;

namespace LP.WSC.Micro.Tygo.API.V1
{
    public class TygoNumbers
    {
        private static readonly string _countryCode = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private static readonly string _numPrefix = ConfigurationManager.AppSettings["NumPrefix"] ?? "0";
        private static readonly string _responseCode = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"];
        private static readonly string _reservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private static readonly int _maximumCountOfReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbers"]);
        private static readonly int _maximumCountOfCommitReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfCommitReservedNumbers"]);
        private static readonly string _vanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];

        public bool GetAvailableNumberList(int pageNumber, int pageSize, string vanityLevelIDs, out int result, out List<AvailableNumbersWithVanityLevel> AvailableNumbers)
        {
            AvailableNumbers = new List<AvailableNumbersWithVanityLevel>();
            result = 0; ;

            if (vanityLevelIDs != "0") { vanityLevelIDs = "0"; }

            NumberManager NumberManagerObj = new NumberManager();
            foreach (var numbers in NumberManagerObj.GetAvailableNumbers(pageSize, vanityLevelIDs, pageNumber).OrderByDescending(x => x.VanityLevel).ToList())
            {
                AvailableNumbers.Add(new AvailableNumbersWithVanityLevel { MSISDN = numbers.PhoneNumber, VanityLevel = numbers.VanityLevel });
            }

            if (AvailableNumbers == null || AvailableNumbers.Count == 0)
            {
                AvailableNumbers = new System.Collections.Generic.List<AvailableNumbersWithVanityLevel>();
            }
            return true;

        }
        public bool ReserveNumber(string MSISDN, string deviceId, out int responseCode, out string reservationDate, out string bookingCode)
        {

            reservationDate = string.Empty;
            bookingCode = string.Empty;

            if (string.IsNullOrEmpty(MSISDN))
            {
                responseCode = 14;
                return false;
            }
            while (MSISDN.StartsWith("0"))
            {
                MSISDN = MSISDN.Remove(0, 1);
            }
            using (WSCEntities db = new WSCEntities())
            {
                MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                Registration registrationTbl = db.Registration.Where(x => x.DeviceId == deviceId).FirstOrDefault();
                int regId = registrationTbl.ID;

                // Removed restriction preventing multiple reservations per Registration
                // Multiple Booked_Numbers records can now be linked to the same RegId
                // Maximum reservation limits are still enforced below (lines 92-101)

                Booked_Numbers bookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (bookedNumber != null && (bookedNumber.ReservationStatus == (int)ReservationType.initial || bookedNumber.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                {
                    responseCode = 3;
                    return false;
                }
                else if (bookedNumber != null && bookedNumber.ReservationStatus == (int)ReservationType.commit)
                {
                    responseCode = 2;
                    return false;
                }


                if (registrationTbl != null)
                {
                    if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate > DateTime.Now) >= _maximumCountOfReservedNumbers)
                    {// MAXIMUM NUMBER OF  Reservation
                        responseCode = 6;
                        return false;
                    }
                    if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) >= _maximumCountOfCommitReservedNumbers)
                    {// MAXIMUM NUMBER OF  Commit Reservation
                        responseCode = 9;
                        return false;
                    }
                    responseCode = Reserve(MSISDN, registrationTbl, out bookingCode, out reservationDate);
                    return true;
                }


                else
                {
                    responseCode = 10;
                    return false;
                }
            }


        }
        private string GetTygoConfiguration(string key)
        {
            using (WSCEntities db = new WSCEntities())
            {
                return db.TygoConfigurations.Where(x => x.Key == key).FirstOrDefault()?.Value;
            }
        }

        /// <summary>
        /// Gets Tygo configuration value as integer
        /// Configuration keys for multiple bookings support:
        /// - MaxBookedNumbersPerRegistration: Maximum connections per family account (default: use MaximumCountOfReservedNumbers)
        /// - AllowMultipleReservationsPerDevice: Enable/disable multiple reservations (default: true for recurring customers)
        /// </summary>
        private int GetTygoConfigurationInt(string key, int defaultValue)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var config = db.TygoConfigurations.Where(x => x.Key == key).FirstOrDefault();
                if (config != null && int.TryParse(config.Value, out int value))
                {
                    return value;
                }
                return defaultValue;
            }
        }
        private int Reserve(string MSISDN, Registration registration, out string _bookingCode, out string ReservationDate)
        {
            using (WSCEntities db = new WSCEntities())
            {
                int responseCode = -1;
                _bookingCode = string.Empty;
                ReservationDate = string.Empty;


                DateTime InitialexpiryDate;
                // Removed restriction preventing multiple reservations per Registration
                // Maximum reservation limits are enforced in ReserveNumber() method (lines 92-101)

                try
                {
                    string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
                    NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(MSISDN);

                    if (numberResponse.Message != _responseCode && numberResponse.Number.BookingStatus == (int)NumberBookingStatus.Initial)
                    {
                        responseCode = NumberBookingAPIs.ReserveVanityNumber(MSISDN, numberResponse.Number.Category);
                        if (responseCode != 0)
                        {
                            return responseCode = 2;
                        }
                    }
                    else
                    {
                        return responseCode = 2;
                    }


                    InitialexpiryDate = Intervalfun(GetTygoConfiguration("ReservationPeriodBeforeAccountCreation"));

                    //The following code is buggy but could be needed in the future.
                    /* 
                     Reasoning: userSelected plan is populated later during place order call 
                     resulting in null value being populated here.
                     */
                    //string productCode = db.UserSelectedPlan.Where(x => x.RegId == registration.ID).FirstOrDefault()?.ProductCode;
                    string productCode = "1"; // Since tygo default product code is 1

                    VanityLevels vanityDetails = db.VanityLevels.FirstOrDefault(x => x.VanityID == numberResponse.Number.Category && (x.Version == _vanityVersion || x.Version == null));
                    
                    // Check if there's already a primary number for this CustomerID (across all registrations)
                    // If yes, set IsPrimary = false for the new number; otherwise set it to true
                    // This ensures only one primary number per CustomerID (parent + child accounts)
                    bool hasExistingPrimaryNumber = false;
                    if (!string.IsNullOrEmpty(registration.CustomerID))
                    {
                        hasExistingPrimaryNumber = db.Booked_Numbers.Any(x => 
                            x.Registration.CustomerID == registration.CustomerID && 
                            x.IsPrimary == true && 
                            x.ReservationStatus == (int)ReservationType.commit);
                    }
                    else
                    {
                        // Fallback to RegId check if CustomerID is not available
                        hasExistingPrimaryNumber = db.Booked_Numbers.Any(x => 
                            x.RegId == registration.ID && 
                            x.IsPrimary == true && 
                            x.ReservationStatus == (int)ReservationType.commit);
                    }
                    
                    Booked_Numbers booked_numbers = new Booked_Numbers();
                    booked_numbers.RegId = registration.ID;
                    booked_numbers.BookedNumber = MSISDN;
                    booked_numbers.ReservationTime = DateTime.Now;
                    booked_numbers.ReservationStatus = (int)ReservationType.initial;
                    booked_numbers.BookingStatus = 0;
                    booked_numbers.NumberBookingCode = bookingCode;
                    booked_numbers.BookingExpiryDate = InitialexpiryDate;
                    booked_numbers.UserIP = string.Empty;
                    booked_numbers.VanityLevelId = vanityDetails == null ? 0 : vanityDetails.Id;
                    booked_numbers.Language = "en";
                    booked_numbers.IsPrimary = !hasExistingPrimaryNumber; // Set to false if primary exists, true otherwise
                    booked_numbers.ProductCode = productCode;
                    booked_numbers.IsTygoReg = true;

                    db.Booked_Numbers.Add(booked_numbers);


                    if (registration.ProductCode == null)
                    {
                        registration.ProductCode = productCode;
                    }
                    else if (registration.ProductCode != booked_numbers.ProductCode)
                    {
                        registration.ProductCode = booked_numbers.ProductCode;
                    }
                    db.SaveChanges();

                    var SavedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == registration.ID);
                    var EsimDetails = db.ESimDetails.FirstOrDefault(x => x.IsValid == true && x.RegID == registration.ID);

                    if (SavedPlan != null)
                    {
                        SavedPlan.BookedNumberId = booked_numbers.ID;
                        if (SavedPlan.ProductCode != null)
                        {
                            registration.ProductCode = SavedPlan.ProductCode;
                            booked_numbers.ProductCode = SavedPlan.ProductCode;
                        }

                        db.SaveChanges();

                    }
                    if (EsimDetails != null)
                    {
                        EsimDetails.BookedNumberID = booked_numbers.ID;
                        db.SaveChanges();
                    }

                    var SimDetails = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true);

                    if (SimDetails != null)
                    {

                        SimDetails.BookedNumberID = booked_numbers.ID;
                        db.SaveChanges();

                    }
                    List<CustomersOffers> Customeroffer = db.CustomersOffers.Where(x => x.RegId == registration.ID).ToList();
                    if (Customeroffer != null && Customeroffer.Count > 0)
                    {
                        Customeroffer.ForEach(x => x.BookedNumberId = booked_numbers.ID);
                        db.SaveChanges();
                    }

                    _bookingCode = booked_numbers.NumberBookingCode;
                    ReservationDate = booked_numbers.ReservationTime.ToWSCFormat();

                    return 0;

                }
                catch (Exception ex)
                {
                    int NumbermangmentResponse = -1;
                    Booked_Numbers unreservednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    if (unreservednumber == null)
                        NumbermangmentResponse = NumberBookingAPIs.UnReserveNumber(MSISDN);
                    LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers", "DeviceID =" + registration.DeviceId, ex + "Numbermangmentresponse" + '=' + NumbermangmentResponse);
                    return 0;
                }
            }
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
        public bool UnReserveNumber(string MSISDN, string deviceId, out int result)
        {
            booleanResult Result = new booleanResult();

            result = 0;
            string Email = null;
            int regId = 0;
            using (WSCEntities db = new WSCEntities())
            {

                Registration user = db.Registration.Where(x => x.DeviceId == deviceId).FirstOrDefault();
                regId = user.ID;
                if (user == null)
                {
                    result = 2;
                    return false;
                }
                if (!MSISDN.StartsWith(_countryCode))
                {
                    MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
                }

                if (user.AccountStatus == (int)AccountStatus.AccountRecovery && user.Booked_Numbers.Any(p => p.BookedNumber == MSISDN && p.BookingStatus == 2 && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit)))
                {
                    result = 3;

                    return false;
                }

                // Find specific booking by MSISDN and RegId (supports multiple bookings per Registration)
                // Filter by both MSISDN and RegId to ensure we unreserve the correct booking
                var bookedNumbers = db.Booked_Numbers.Where(z => 
                    z.BookedNumber == MSISDN && 
                    z.RegId == regId && 
                    (z.ReservationStatus == (int)ReservationType.initial || 
                     z.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).ToList();
                
                if (!bookedNumbers.Any())
                {
                    result = 2; // No reservation found for this device
                    return false;
                }

                int responseCode = -1;
                foreach (var number in bookedNumbers)
                {
                    // Check if there's a TygoOrder linked to this specific booking
                    var linkedOrder = db.TygoOrders.FirstOrDefault(x => x.BookedNumberID == number.ID);
                    
                    if (linkedOrder != null)
                    {
                        // Block unreserve if order is in a state that prevents it
                        if (linkedOrder.OrderStatus == OrderStatus.PaymentConfirmed ||
                            linkedOrder.OrderStatus == OrderStatus.Activated ||
                            linkedOrder.OrderStatus == OrderStatus.Cancelled)
                        {
                            // Return error on first invalid booking
                            result = 4; // New result code for "Cannot unreserve - order in invalid state"
                            return false;
                        }
                    }
                    
                    // Unreserve each matching booking (should typically be one, but handle multiple for safety)
                    responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                    if (responseCode == 0)
                    {
                        try
                        {
                            // Handle promo code if applicable
                            Booked_Numbers reservedNumber = db.Booked_Numbers.FirstOrDefault(p => 
                                p.RegId == regId && 
                                p.ReservationStatus == (int)ReservationType.commit && 
                                p.BookingStatus == (int)NumberBookingStatus.Initial);
                            
                            if (reservedNumber != null && 
                                (number.ReservationStatus == (int)ReservationType.InitialToChangeNumber || 
                                 number.ReservationStatus == (int)ReservationType.MNPInitial))
                            {
                                UpdatePromoCode(reservedNumber.PromotionID ?? 0);
                                reservedNumber.PromotionID = null;
                            }
                            
                            // Cancel the reservation
                            number.ReservationStatus = (int)ReservationType.cancel;
                            number.CancelReservationTime = DateTime.Now;
                            db.SaveChanges();

                            // Update CRM flow status if customer ID exists
                            string CRMNUmberCancellation = ConfigurationManager.AppSettings["CRMNUmberCancellation"];
                            if (user.CustomerID != null)
                            {
                                CRMWrapper.CRMFlowStatus(new CRMFlowStatusRequest 
                                { 
                                    contactid = user.CustomerID.ToString(), 
                                    customerjourneystatus = CRMNUmberCancellation, 
                                    customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), 
                                    description = "MSISDN: " + number.BookedNumber + " IsMNP: " + number.IsMNP 
                                });
                            }
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            // Attempt to restore reservation if cancellation failed
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(_reservationCustomerNumber, number.BookedNumber);
                            number.ReservationStatus = (int)ReservationType.initial;
                            db.SaveChanges();
                        }
                    }
                }
                return true;
            }
        }
        public bool UpdatePromoCode(int promoCodeId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                PromoCode promoCode = db.PromoCode.FirstOrDefault(p => p.ID == promoCodeId);
                if (promoCode != null && promoCode.ExpiryDate > DateTime.Now)
                {
                    if (db.Booked_Numbers.Where(p => p.PromotionID == promoCode.ID && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber)).Count() <= promoCode.MaxNumberOfUses)
                    {
                        promoCode.Status = 1;
                        db.SaveChanges();
                        return true;
                    }
                    return true;
                }
                return false;
            }
        }
        public bool ExtendNumberReservation(string MSISDN, string deviceId, out int result)
        {
            result = 0;
            string extendReservationType = string.Empty;

            DateTime expiryDate = new DateTime();

            booleanResult Result = new booleanResult();
            using (WSCEntities db = new WSCEntities())
            {
                var user = db.Registration.Where(x => x.DeviceId == deviceId).FirstOrDefault();

                var bookedNumber = db.Booked_Numbers.OrderByDescending(x => x.ReservationTime).FirstOrDefault(x => x.RegId == user.ID && x.ReservationStatus == (int)ReservationType.initial);
                if (bookedNumber == null)
                {
                    result = 2;
                    return false;
                }
                string email = user.Email;
                string password = user.Password;

                // after account creation
                if ((email != null && password != null))
                {
                    extendReservationType = GetTygoConfiguration("ReservationPeriodAfterAccountCreation");
                    expiryDate = Intervalfun(extendReservationType);
                }// before account creation
                else
                {
                    extendReservationType = GetTygoConfiguration("ReservationPeriodBeforeAccountCreation");
                    expiryDate = Intervalfun(extendReservationType);
                }
                bookedNumber.BookingExpiryDate = expiryDate;
                
                // Update TygoOrders.ExpiresAt for any active orders linked to this reservation
                try
                {
                    var tygoOrders = db.TygoOrders.Where(x => 
                        x.BookedNumberID == bookedNumber.ID && 
                        (x.OrderStatus == OrderStatus.Pending || x.OrderStatus == OrderStatus.PaymentConfirmed))
                        .ToList();
                    
                    foreach (var tygoOrder in tygoOrders)
                    {
                        tygoOrder.ExpiresAt = expiryDate;
                    }
                }
                catch (Exception ex)
                {
                    // Log error but continue - expiry extension should not fail if TygoOrder update fails
                    LP.WSC.Core.Logs.Logs.Error(new Exception($"Failed to update TygoOrders.ExpiresAt during ExtendNumberReservation: {ex.Message}", ex), null);
                }
                
                db.SaveChanges();
            }
            return true;
        }






    }
}