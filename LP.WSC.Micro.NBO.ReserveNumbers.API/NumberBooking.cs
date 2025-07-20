using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;
using LP.WSC.NobillCommunicator;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.General;
using System.Runtime.Caching;
using LP.WSC.NobillCommunicator.NumberManagementCalls;
using LP.WSC.Core;
using System.ServiceModel;
using System.Runtime.Remoting.Messaging;
using LP.WSC.Core.POPlanServices;
using System.Configuration;
using LP.WSC.Core.eNETIntegration;

namespace LP.WSC.Micro.NBO.ReserveNumbers.API
{
    public class NumberBooking
    {
        private static string VanityVersion = System.Configuration.ConfigurationManager.AppSettings["VanityVersion"];
        private string InitialReservePeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriod"];
        private string InitialReservePeriodBeforConfirmation = System.Configuration.ConfigurationManager.AppSettings["InitialReservePeriodBeforConfirmation"];
        private string InitialReserveAfterAccountCreation = System.Configuration.ConfigurationManager.AppSettings["InitialReserveAfterAccountCreation"];
        private string InitialReserveUsingdeviceIdPeriod = System.Configuration.ConfigurationManager.AppSettings["InitialReserveUsingdeviceIdPeriod"];
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string ReservationCustomerNumber = System.Configuration.ConfigurationManager.AppSettings["RESERVATION_CUSTOMERNO"];
        private int MaximumCountOfReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfReservedNumbers"]);
        private int MaximumCountOfCommitReservedNumbers = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["MaximumCountOfCommitReservedNumbers"]);
        private static string Response_Code = System.Configuration.ConfigurationManager.AppSettings["NOBILL_Response_Code"];
        private string DefaultSearchPattern = System.Configuration.ConfigurationManager.AppSettings["DEFAULT_SEARCH_PATTERN"];
        private static string DeliveryFees = System.Configuration.ConfigurationManager.AppSettings["DELIVERY_FEES"];
        private static int UpSellingBoosterIds = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["UpSellingBoosterIds"]);
        private string Plan_Type = System.Configuration.ConfigurationManager.AppSettings["Plan_Type"];
        private static int BusinessSettingsIDforTheGoldPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheGoldPlanIDs"]);
        private static int BusinessSettingsIDforTheSilverPlanIDs = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["BusinessSettingsIDforTheSilverPlanIDs"]);
        private static bool SavePlanFlag = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["SavePlanFlag"]);
        private string CommitexpiryDateWithPromo = System.Configuration.ConfigurationManager.AppSettings["commitexpiryDateWithPromo"];
        private string NumPrefix = System.Configuration.ConfigurationManager.AppSettings["NumPrefix"] ?? "0";
        private string searchPattern = System.Configuration.ConfigurationManager.AppSettings["searchPattern"];
        private List<int> lstVanityIds = System.Configuration.ConfigurationManager.AppSettings["lstVanityIds"].ToIntegerList();
        private int pageSize = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["pageSize"]);
        private int pageIndex = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["pageIndex"]);
        private List<string> productcategoryfor5G = (System.Configuration.ConfigurationManager.AppSettings["productcategoryfor5G"]).ToStringList() ?? null;

        public bool InitialReservation(string Email, string MSISDN, string lang, out string _bookingCode, out string reservationDate, out int responseCode)
        {
            string IsRandomOrResserveWitheNumber = "InitialReservation";
            reservationDate = string.Empty;
            _bookingCode = string.Empty;
            if (string.IsNullOrEmpty(MSISDN))
            {
                responseCode = 14;
                return false;
            }
            //DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            while (MSISDN.StartsWith("0"))
            {
                MSISDN = MSISDN.Remove(0, 1);
            }
            if (string.IsNullOrEmpty(lang) || lang.ToLower() != "ar")
            {
                lang = "en";
            }

            MSISDN = CommonUtilites.AddCountryCodeToMSISDN(MSISDN);
            //string MSISDN_returnFromNobill = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN.Remove(0, 3) : MSISDN;
            //MSISDN_returnFromNobill = "0" + MSISDN_returnFromNobill;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers BookedNumber = db.Booked_Numbers.FirstOrDefault(p => p.BookedNumber == MSISDN && (p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit || p.ReservationStatus == (int)ReservationType.InitialToChangeNumber));
                if (BookedNumber != null && (BookedNumber.ReservationStatus == (int)ReservationType.initial || BookedNumber.ReservationStatus == (int)ReservationType.InitialToChangeNumber))
                {
                    responseCode = 3;
                    return false;
                }
                else if (BookedNumber != null && BookedNumber.ReservationStatus == (int)ReservationType.commit)
                {
                    responseCode = 2;
                    return false;
                }

                int RegId = -1;
                string DeviceID = null;
                if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                {
                    RegId = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                }

                Registration registrationTbl = db.Registration/*.Include("Booked_Numbers")*/.FirstOrDefault(x => x.ID == RegId);
                if (registrationTbl != null)
                {
                    if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.initial && x.BookingExpiryDate > DateTime.Now) >= MaximumCountOfReservedNumbers)
                    {// MAXIMUM NUMBER OF  Reservation
                        responseCode = 6;
                        return false;
                    }
                    if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) >= MaximumCountOfCommitReservedNumbers)
                    {// MAXIMUM NUMBER OF  Commit Reservation
                        responseCode = 9;
                        return false;
                    }


                    //Commented out by Adham --will be checked later with promotions release
                    //if (!ValidateVanityNumberWithPlans.ValidateNumberWithPaidPlan(RegId, MSISDN))
                    //{
                    //    responseCode = 11;
                    //    return false;
                    //}

                    responseCode = Reserve(MSISDN, registrationTbl, Email, lang, IsRandomOrResserveWitheNumber, db, true, out _bookingCode, out reservationDate);
                    return true;
                }
                else if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                {
                    DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id");
                    registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && string.IsNullOrEmpty(x.Email));
                    if (registrationTbl == null)
                    {
                        registrationTbl = new Registration
                        {
                            DeviceId = DeviceID,
                            Email = "",
                            IsActive = true,
                        };
                        db.Registration.Add(registrationTbl);
                        db.SaveChanges();
                    }
                    if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) >= MaximumCountOfCommitReservedNumbers)
                    {
                        responseCode = 9;
                        return false;
                    }

                    responseCode = Reserve(MSISDN, registrationTbl, Email, lang, IsRandomOrResserveWitheNumber, db, false, out _bookingCode, out reservationDate);
                    HttpClientContext.Add("BookingCode", _bookingCode);

                    return true;
                }
                else
                {
                    responseCode = 10;
                    return false;
                }
            }
        }

        public bool ReserveRandomForMNP(string email, string externalNumber, int operatorId, string lang, out BookedNumber bookedNumber, out int responseCode)
        {
            if (string.IsNullOrEmpty(lang) || lang.ToLower() != "ar")
            {
                lang = "en";
            }
            bookedNumber = new BookedNumber();
            bookedNumber.BookingStatus = LP.WSC.Core.Utilites.ReservationType.initial;
            int RegId = 0;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            using (WSCEntities db = new WSCEntities())
            {
                if (externalNumber.StartsWith("0"))
                {
                    externalNumber = externalNumber.Remove(0, 1);
                }
                if (!externalNumber.StartsWith(COUNTRY_CODE))
                {
                    externalNumber = COUNTRY_CODE + externalNumber;
                }
                if (externalNumber.Length != 12)
                {
                    responseCode = 12;
                    return false;
                }
                Booked_Numbers external = db.Booked_Numbers.OrderByDescending(p => p.ID).FirstOrDefault(p => p.BookedNumber == externalNumber);
                if (external != null)
                {
                    if (external.BookingExpiryDate > DateTime.Now && external.ReservationStatus == (int)ReservationType.MNPInitial)
                    {
                        if (external.RegId == RegId)
                        {
                            responseCode = 0;
                        }
                        else
                        {
                            responseCode = 11;
                            return false;
                        }
                    }
                }


                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == RegId);

                string DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id");/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/

                if (string.IsNullOrEmpty(DeviceID) && registrationTbl == null)
                {
                    responseCode = 10;
                    return false;
                }

                else if (!string.IsNullOrEmpty(DeviceID) && registrationTbl == null)
                {
                    DeviceID = (string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
                    registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == DeviceID && string.IsNullOrEmpty(x.Email));
                    if (registrationTbl == null)
                    {
                        registrationTbl = new Registration
                        {
                            DeviceId = DeviceID,
                            Email = "",
                            IsActive = true,
                        };
                        db.Registration.Add(registrationTbl);
                        db.SaveChanges();
                    }
                }
                RegId = registrationTbl.ID;
                responseCode = 0;
                Booked_Numbers bookedNumbers = db.Booked_Numbers.FirstOrDefault(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.MNPInitial && p.BookingExpiryDate > DateTime.Now);
                if (bookedNumbers != null)
                {
                    responseCode = 1;
                    return false;
                }

                // validate External Number
                DateTime InitialexpiryDate = Intervalfun(InitialReservePeriod);
                string bookingCode = string.Empty;
                Booked_Numbers RandomNumbers = null;
                Booked_Numbers activeNumber = registrationTbl?.Booked_Numbers.FirstOrDefault(p => p.BookingStatus == 1 && p.ReservationStatus == (int)ReservationType.commit);
                if (activeNumber == null && registrationTbl.ChannelID != "DST")
                {
                    #region GetRandom
                    List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
                    NobillCommunicator.NumberManagementCalls.Response numberCollection = NumberBookingAPIs.GetAndReserveFreeNumber((int)VanityLevelId.Free, "Numbers_ReserveRandomForMNP", (string)HttpClientContext.Get("APISessionId"), email);
                    if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
                    {
                        AvailableNumberList = convertToList(numberCollection.Numbers);
                    }
                    else
                    {
                        responseCode = 13;
                        return false;
                    }
                    string MSISDN = AvailableNumberList[0].phoneNumber; while (MSISDN.StartsWith("0")) MSISDN = MSISDN.Remove(0, 1); if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;

                    #endregion
                    #region ReserveRandomNumber
                    bookingCode = BookingCodeGenerator.GetBookingCode(AvailableNumberList[0].phoneNumber.Substring(AvailableNumberList[0].phoneNumber.Length - 7, 7));
                    RandomNumbers = new Booked_Numbers();
                    RandomNumbers.RegId = registrationTbl.ID;
                    RandomNumbers.BookedNumber = MSISDN;
                    RandomNumbers.ReservationTime = DateTime.Now;
                    RandomNumbers.ReservationStatus = (int)ReservationType.initial;
                    RandomNumbers.BookingStatus = 0;
                    RandomNumbers.NumberBookingCode = bookingCode;
                    RandomNumbers.BookingExpiryDate = InitialexpiryDate;
                    RandomNumbers.Email = email;
                    RandomNumbers.UserIP = HttpContext.Current.Items["UserIP"].ToString();
                    RandomNumbers.VanityLevelId = 1;
                    RandomNumbers.Language = lang;
                    RandomNumbers.OperatorId = operatorId;
                    db.Booked_Numbers.Add(RandomNumbers);
                    db.SaveChanges();
                    #endregion
                }
                else
                {
                    RandomNumbers = activeNumber;
                    bookingCode = activeNumber.NumberBookingCode;
                    MNPStaging MNPStagingobj = new MNPStaging() { CreationDate = DateTime.Now, MSISDN = externalNumber, RegId = RegId, BookedNumberId = RandomNumbers.ID, Opreator = (byte)operatorId, Status = (byte)MNPStatus.Pending };

                    MNPChangeNumberLog MNPChangeNumberLogObj = new MNPChangeNumberLog()
                    {
                        BookedNumbers = RandomNumbers.BookedNumber,
                        DataTime = DateTime.Now,
                        ExternalNumber = externalNumber,
                        Operator = operatorId,
                        RegId = RegId,
                        // SignatureId = Signature.ContentBase64,//to do call mnp system
                    };
                    db.MNPChangeNumberLog.Add(MNPChangeNumberLogObj);
                    db.MNPStaging.Add(MNPStagingobj);
                    db.SaveChanges();
                    bookedNumber.TransferStatus = (int)LP.WSC.Core.Utilites.TransferStatus.noSubmitted;
                }
                #region ReserveExternalNumber
                Booked_Numbers ExternalNumber = new Booked_Numbers();
                ExternalNumber.RegId = registrationTbl.ID;
                ExternalNumber.BookedNumber = externalNumber;
                ExternalNumber.ReservationTime = DateTime.Now;
                ExternalNumber.ReservationStatus = (int)ReservationType.MNPInitial;
                ExternalNumber.BookingStatus = 0;
                ExternalNumber.NumberBookingCode = bookingCode;
                ExternalNumber.BookingExpiryDate = InitialexpiryDate;
                ExternalNumber.Email = email;
                ExternalNumber.UserIP = HttpContext.Current.Items["UserIP"].ToString();
                ExternalNumber.VanityLevelId = 1;
                ExternalNumber.Language = lang;
                ExternalNumber.MNPReferenceId = RandomNumbers.ID;
                ExternalNumber.OperatorId = operatorId;
                db.Booked_Numbers.Add(ExternalNumber);
                db.SaveChanges();
                #endregion

                bookedNumber.BookingCode = RandomNumbers.NumberBookingCode;
                bookedNumber.ReservationDate = RandomNumbers.ReservationTime.ToWSCFormat();
                bookedNumber.PUKCode = ViewPUKcode(RandomNumbers.BookedNumber);
                bookedNumber.InTransferTo = externalNumber;
                bookedNumber.MSISDN = RandomNumbers.BookedNumber;
                bookedNumber.BookingStatus = LP.WSC.Core.Utilites.ReservationType.initial;
                bookedNumber.StatusDesc = LP.WSC.Core.Utilites.ReservationType.initial.ToString();
                bookedNumber.OperatorId = operatorId;
                bookedNumber.VanityLevelId = RandomNumbers.VanityLevels.VanityID /*== (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : (int)RandomNumbers.VanityLevelId*/;
                bookedNumber.MNPRecentStatus = (int)TransferStatus.noSubmitted;
                bookedNumber.ExpiryDate = Intervalfun(InitialReservePeriod).ToWSCFormat();
                bookedNumber.Status = 1;
                bookedNumber.TransferStatus = (int)MNPStatus.Pending;
                bookedNumber.NumberStatus = 1;


                List<Booked_Numbers> countOfInitialBooking = registrationTbl.Booked_Numbers.Where(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.initial).ToList();
                List<Booked_Numbers> countOfCommitedBooking = registrationTbl.Booked_Numbers.Where(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.commit).ToList();
                List<Booked_Numbers> MNPNumbers = registrationTbl.Booked_Numbers.Where(p => p.RegId == RegId && p.ReservationStatus == (int)ReservationType.MNPInitial).ToList();
                if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                {
                    if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                    {
                        countOfCommitedBooking = countOfCommitedBooking.OrderBy(p => p.ID).Take((countOfInitialBooking.Count + countOfCommitedBooking.Count) - MaximumCountOfReservedNumbers).ToList();

                        foreach (Booked_Numbers number in countOfCommitedBooking)
                        {
                            CancelReserveExtraNumber(number.BookedNumber, registrationTbl.ID, MNPNumbers);
                        }
                    }
                    if (MaximumCountOfReservedNumbers < (countOfInitialBooking.Count + countOfCommitedBooking.Count))
                    {
                        countOfInitialBooking = countOfInitialBooking.OrderBy(p => p.ID).Take((countOfInitialBooking.Count) - MaximumCountOfReservedNumbers).ToList();
                        foreach (Booked_Numbers item in countOfInitialBooking)
                        {
                            CancelReserveExtraNumber(item.BookedNumber, registrationTbl.ID, MNPNumbers);
                        }
                    }
                }
                HttpClientContext.Add("MNPExternalNumber", externalNumber);
            }
            return true;
        }

        private int Reserve(string MSISDN, Registration registration, string Email, string lang, string IsRandomOrResserveWitheNumber, WSCEntities db, bool isUserHaveEmail, out string _bookingCode, out string ReservationDate, bool IsRandomNumber = false)
        {
            lang = !string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Lang")) ? (string)HttpClientContext.Get("Virgin-Lang") : "en";

            int responseCode = -1;
            _bookingCode = string.Empty;
            ReservationDate = string.Empty;
            DateTime InitialexpiryDate;
            if (db.Booked_Numbers.Any(x => ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now && x.RegId == registration.ID))
            {
                return responseCode = 6;
            }
            try
            {
                string bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));
                NumberResponse numberResponse = NumberBookingAPIs.GetNumberDetails(MSISDN);
                if (IsRandomNumber)
                {
                    responseCode = 0;
                }
                else
                {
                    if (numberResponse.Message != Response_Code && numberResponse.Number.BookingStatus == 1)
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
                }

                if (!isUserHaveEmail)
                {

                    InitialexpiryDate = Intervalfun(InitialReserveUsingdeviceIdPeriod);
                    HttpClientContext.Add("InitialReservePeriod", InitialReserveUsingdeviceIdPeriod);
                    var IMSE_Details = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true);
                    if (IMSE_Details != null)
                    {
                        HttpClientContext.Add("ResponseCode", "QuickActivation");
                    }
                    else
                    {
                        HttpClientContext.Add("ResponseCode", "9");
                    }

                }
                else
                {
                    if (IsRandomOrResserveWitheNumber == "ReservRandomNumber") { InitialexpiryDate = Intervalfun(InitialReservePeriodBeforConfirmation); }
                    else
                    {
                        if (!string.IsNullOrEmpty(registration.Email)/* && registration.Password != null*/) InitialexpiryDate = Intervalfun(InitialReserveAfterAccountCreation);

                        else InitialexpiryDate = Intervalfun(InitialReservePeriod);
                    }
                    HttpClientContext.Add("InitialReservePeriod", InitialReservePeriod);
                    HttpClientContext.Add("BookedNumberExpiresWithin", System.Configuration.ConfigurationManager.AppSettings["BookedNumberExpiresWithin"] ?? string.Empty);
                    var IMSE_Details = db.ESimDetails.FirstOrDefault(x => x.RegID == registration.ID && x.IsValid == true);
                    if (IMSE_Details != null)
                    {
                        HttpClientContext.Add("ResponseCode", "QuickActivation");
                    }
                }
                POPlanServices client = new POPlanServices();
                Core.ExternalProductAPIs.Product product = new Core.ExternalProductAPIs.Product();

                //---------------Prodact Type ---------------------
                string brand = HttpClientContext.Get("Virgin-Brand");
                string process = "Virgin";
                if (brand != null && brand.ToLower() == "friendi")
                    process = "Friendi";

                else
                    process = "Virgin";


                Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();
                dicSelectorConfig["Brand"] = process;

                product = client.SelectProduct(new Core.ExternalProductAPIs.CustomerParameters { ExtraData = dicSelectorConfig });

                //vanity change 
                VanityLevels vanityDetails = db.VanityLevels.FirstOrDefault(x => x.VanityID == numberResponse.Number.Category && (x.Version == VanityVersion || x.Version == null));
                //------------------------------
                HttpClientContext.Add("BookedNumber", MSISDN);
                HttpClientContext.Add("uniqueDeviceId", registration?.DeviceId);
                Booked_Numbers booked_numbers = new Booked_Numbers();
                booked_numbers.RegId = registration.ID;
                booked_numbers.BookedNumber = MSISDN;
                booked_numbers.ReservationTime = DateTime.Now;
                booked_numbers.ReservationStatus = (int)ReservationType.initial;
                booked_numbers.BookingStatus = 0;
                booked_numbers.NumberBookingCode = bookingCode;
                booked_numbers.BookingExpiryDate = InitialexpiryDate;
                booked_numbers.Email = Email;
                booked_numbers.UserIP = (string)HttpClientContext.Get("UserIP");/*HttpContext.Current.Items["UserIP"].ToString();*/
                booked_numbers.VanityLevelId = vanityDetails == null ? 0 : vanityDetails.Id;  // change to save the vanitylevel Table Id insted of the vanity level ID 
                booked_numbers.Language = lang;
                booked_numbers.IsPrimary = true;
                booked_numbers.ProductCode = product.ProductCode.ToString();//"1";

                //--------------Check If A canceld Or expired Paied For the Customer ----------------------
                int vanityId = vanityDetails == null ? 0 : vanityDetails.Id;
                Booked_Numbers paidNumber = db.Booked_Numbers.Where(x => x.RegId == registration.ID && x.IsPrimary && x.ServicePaymentId != null && x.ServicePayment.PaymentStatus!= (int)Core.Utilites.PaymentStatus.Void && x.VanityLevelId == vanityId && (x.ReservationStatus == (int)ReservationType.cancel || x.ReservationStatus == (int)ReservationType.autoCancel) && x.BookingStatus != 1).OrderByDescending(y => y.ReservationTime).FirstOrDefault();
                if (paidNumber != null && IsRandomOrResserveWitheNumber != "ReservRandomNumber")
                {

                    booked_numbers.ReservationStatus = (int)ReservationType.commit;
                    booked_numbers.ServicePaymentId = paidNumber.ServicePaymentId;

                    VanityLevels vanitylevels = new VanityLevels();

                    string commitPeriod = "";
                    commitPeriod = vanityDetails.CommitPeriod;
                    booked_numbers.CommitReservationTime = DateTime.Now;
                    DateTime commitexpiryDate = Intervalfun(commitPeriod);
                    booked_numbers.BookingExpiryDate = commitexpiryDate;
                    booked_numbers.ProductCode = paidNumber.ProductCode;


                }



                db.Booked_Numbers.Add(booked_numbers);
                Registration UserRegistration = db.Registration.FirstOrDefault(x => x.ID == registration.ID);

                if (UserRegistration.ProductCode == null)
                {
                    var POProdact = client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null);
                    UserRegistration.ProductCode = Convert.ToString(POProdact.FirstOrDefault().ProductCode);
                }
                else if (UserRegistration.ProductCode != booked_numbers.ProductCode)
                {
                    UserRegistration.ProductCode = booked_numbers.ProductCode;
                }

                db.SaveChanges();
                HttpClientContext.Add("VanityLevelId", vanityDetails == null ? "0" : vanityDetails.Id.ToString());
                HttpClientContext.Add("VanityName", vanityDetails == null ? "free" : vanityDetails.Description.ToString());
                //if ((numberResponse.Number.Category == (int)VanityLevelId.Gold || numberResponse.Number.Category == (int)VanityLevelId.Silver))
                //{
                //  ValidateVanityNumberWithPlans.POSavePlanForTheVanityNumber(registration.ProductCode, MSISDN, registration.ID, db, registration.DeviceId, true, CommonUtilites.GetVanityLevelsMapping(numberResponse.Number.Category));
                //}
                var SavedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == registration.ID);
                var EsimDetails = db.ESimDetails.FirstOrDefault(x => x.IsValid == true && x.RegID == registration.ID);
                if (SavedPlan != null)
                {

                    SavedPlan.BookedNumberId = booked_numbers.ID;
                    if (SavedPlan.ProductCode != null)
                    {
                        UserRegistration.ProductCode = SavedPlan.ProductCode;
                        booked_numbers.ProductCode = SavedPlan.ProductCode;
                    }


                    if (SavedPlan.IsPlanPaid)
                    {
                        DateTime commitexpiryDateWithPromo = Intervalfun(CommitexpiryDateWithPromo);
                        booked_numbers.BookingExpiryDate = commitexpiryDateWithPromo;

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


                try
                {
                    using (PromotionService.PromotionServiceClient promotionService = new PromotionService.PromotionServiceClient())
                    {
                        int productCode = product.ProductCode;
                        PromotionService.PromotionDetails promotionDetails = promotionService.GetPromotionDetailsWithFilters(productCode, 7, new Dictionary<string, string> { { "VanityLevelID", vanityDetails.Id.ToString() } });
                        if (promotionDetails.PromotionBenefit.RenewablePackage != null)
                        {
                            string servicesIDs = string.Join(",", promotionDetails.PromotionBenefit.RenewablePackage.ServiceIDs);

                            db.UserSelectedPlan.Add(new UserSelectedPlan()
                            {
                                RegId = registration.ID,
                                MSISDN = MSISDN,
                                BookedNumberId = booked_numbers.ID,
                                CreationDate = DateTime.Now,
                                SubscriptionTypeIDs = servicesIDs,
                                ProductCode = productCode.ToString(),
                                PromotionId = vanityDetails.PromotionID
                            });


                            Booked_Numbers booked_number = db.Booked_Numbers.FirstOrDefault(x => x.ID == booked_numbers.ID && x.RegId == registration.ID);
                            if (booked_number != null)
                            {
                                booked_number.ProductCode = productCode.ToString();
                            }

                            Registration reg = db.Registration.FirstOrDefault(x => x.ID == registration.ID);
                            if (reg != null)
                            {
                                registration.ProductCode = productCode.ToString();
                            }


                            db.SaveChanges();
                        }
                    }
                }
                catch (Exception)
                {
                    return 0;
                }

                return 0;
            }
            catch (Exception ex)
            {
                int NumbermangmentResponse = -1;
                Booked_Numbers unreservednumber = db.Booked_Numbers.FirstOrDefault(x => x.BookedNumber == MSISDN && (x.ReservationStatus == 1 || x.ReservationStatus == 3));
                if (unreservednumber == null)
                    NumbermangmentResponse = NumberBookingAPIs.UnReserveNumber(MSISDN);
                LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id"), ex + "Numbermangmentresponse" + '=' + NumbermangmentResponse);
                return 0;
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

        private List<AvailableNumbers> convertToList(string[] numberList)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            VanityLevels MainVanityLevel = GetAllVanityLevel().FirstOrDefault();
            string[] numberArray = Array.FindAll<string>(numberList, delegate (string nameValuePair)
            {
                string[] numberArr = nameValuePair.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (numberArr.Length == 2 && !string.IsNullOrEmpty(numberArr[0]))
                {
                    AvailableNumbers AvailableNumber = new AvailableNumbers();
                    string num = NumPrefix + numberArr[0].Substring(3);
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

        private List<VanityLevels> GetAllVanityLevel()
        {
            using (WSCEntities db = new WSCEntities())
            {
                var vanitLevel = db.VanityLevels.Where(v => v.IsActive == true).ToList();
                return vanitLevel;
            }
        }

        public string ViewPUKcode(string msisdn)
        {
            string ViewPUKcode = null;
            msisdn = CommonUtilites.AddCountryCodeToMSISDN(msisdn);
            LP.WSC.NobillCommunicator.VMNobillAPIs.SIMData SIMDataDetails = null;
            int result = -1;
            result = NobillCustomerDetails.GetSimeData(msisdn, out SIMDataDetails);
            if (result == 0)
            {
                ViewPUKcode = SIMDataDetails.puk1;
            }
            return ViewPUKcode;
        }

        private void CancelReserveExtraNumber(string MSISDN, int regId, List<Booked_Numbers> MNPlist)
        {
            using (WSCEntities db = new WSCEntities())
            {
                if (!MSISDN.StartsWith(COUNTRY_CODE))
                {
                    MSISDN = COUNTRY_CODE + MSISDN;
                }
                var bookedNumber = db.Booked_Numbers.Where(z => z.BookedNumber == MSISDN && (z.ReservationStatus == (int)ReservationType.initial || z.ReservationStatus == (int)ReservationType.MNPInitial || z.ReservationStatus == (int)ReservationType.commit) && z.BookingStatus != 1).ToList();
                int responseCode = -1;
                foreach (var number in bookedNumber)
                {
                    int? ReservationStatus = number.ReservationStatus;
                    responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN);
                    if (responseCode == 0)
                    {
                        try
                        {
                            number.ReservationStatus = (int)ReservationType.autoCancel;
                            number.CancelReservationTime = DateTime.Now;

                            Booked_Numbers MNP = MNPlist.FirstOrDefault(p => p.MNPReferenceId == number.ID);
                            if (MNP != null)
                            {
                                Booked_Numbers MNPnumber = db.Booked_Numbers.FirstOrDefault(p => p.ID == MNP.ID);
                                MNPnumber.ReservationStatus = (int)ReservationType.autoCancel;
                                MNPnumber.CancelReservationTime = DateTime.Now;
                            }
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, number.BookedNumber);
                            number.ReservationStatus = ReservationStatus;
                            db.SaveChanges();
                        }
                    }
                }
            }
        }

        private List<AvailableNumbers> convertToList(NobillCommunicator.NumberManagementCalls.Number[] numberList)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            foreach (NobillCommunicator.NumberManagementCalls.Number item in numberList)
            {
                AvailableNumbers AvailableNumber = new AvailableNumbers();
                string num = NumPrefix + item.Value.Substring(3);
                AvailableNumbersList.Add(new AvailableNumbers() { phoneNumber = num });
            }
            return AvailableNumbersList;
        }

        public bool ReservRandomNumber(string Email, out BookedNumber bookedNumber, out int responseCode)
        {
            string IsRandomOrResserveWitheNumber = "ReservRandomNumber";
            using (WSCEntities db = new WSCEntities())
            {
                string MSISDN = string.Empty;
                string ReservationDate = string.Empty;
                string _bookingCode = string.Empty;
                bookedNumber = new BookedNumber();
                int regId = -1;
                string deviceID = null;
                responseCode = 0;
                deviceID = (string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
                if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                {
                    regId = Convert.ToInt32(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                }
                if (!string.IsNullOrEmpty(Email) || regId != -1)
                {


                    var booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.BookingExpiryDate >= DateTime.Now && x.ReservationStatus == (int)ReservationType.initial);
                    if (booked_numbers != null)
                    {
                        bookedNumber = GetUserInitialBookedNumbers((int)booked_numbers.RegId);
                        responseCode = 0;
                        return true;
                    }
                }
                else
                {
                    var booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.Registration.DeviceId == deviceID && string.IsNullOrEmpty(x.Registration.Email) & x.BookingExpiryDate >= DateTime.Now && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.commit));
                    if (booked_numbers != null)
                    {
                        if (booked_numbers.ReservationStatus == (int)ReservationType.initial)
                        {
                            bookedNumber = GetUserInitialBookedNumbers((int)booked_numbers.RegId);
                            responseCode = 0;
                            return true;
                        }
                    }
                }
                if (db.Booked_Numbers.Any(x => x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now))
                {
                    responseCode = 6;
                    return false;
                }
                //------------------------------add logic to reserve 5g number if the numbes is expired --------------------
                bool IS5G = false;

                UserSelectedPlan plandetails = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId);
                if (plandetails != null)
                {
                    if (plandetails.ProductCode != null ? productcategoryfor5G.Contains(plandetails.ProductCode) ? true : false : false)
                    {
                        IS5G = true;

                        var Available5GNumbers = NumberBookingAPIs.SearchNumbersWithVanity(searchPattern, lstVanityIds.ToArray(), pageSize, pageIndex);

                        if (Available5GNumbers != null && Available5GNumbers.Code == 0 && Available5GNumbers.Numbers.Count() >= 1)
                        {
                            int Reserve5GNumber = NumberBookingAPIs.ReserveVanityNumber(Available5GNumbers.Numbers.FirstOrDefault().Value.ToString(), lstVanityIds.FirstOrDefault());
                            if (Reserve5GNumber == 0)
                            {
                                MSISDN = Available5GNumbers.Numbers.FirstOrDefault().Value.ToString();
                            }
                            else
                            {
                                responseCode = 11;
                                LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers-numberCollection-NULL", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id"));
                                return false;
                            }
                        }
                        else
                        {
                            responseCode = 11;
                            LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers-numberCollection-NULL", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id"));
                            return false;
                        }

                    }
                }
                //----------------------------------------------------------------------------------------------------------
                if (!IS5G)
                {
                    if (db.Booked_Numbers.Any(x => x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial) && x.BookingExpiryDate >= DateTime.Now))
                    {
                        responseCode = 6;
                        return false;
                    }
                    var numberCollection = NumberBookingAPIs.GetAndReserveFreeNumber((int)VanityLevelId.Free, "Numbers_ReserveRandom", (string)HttpClientContext.Get("APISessionId"), !string.IsNullOrEmpty(Email) ? Email : null);
                    if (numberCollection != null && numberCollection.Message.ToLower() == Response_Code.ToLower())
                    {
                        if (numberCollection.Numbers[0].Value != null)
                        {
                            MSISDN = numberCollection.Numbers[0].Value; if (MSISDN.StartsWith("0")) MSISDN.Remove(0, 1); if (!MSISDN.StartsWith(COUNTRY_CODE)) MSISDN = COUNTRY_CODE + MSISDN;
                        }
                        else
                        {
                            responseCode = 11;
                            LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers-numberCollection-NULL", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id"));
                            return false;
                        }
                    }
                    else
                    {
                        responseCode = 12;
                        LP.WSC.Core.Logs.Logs.IntegrationError("ReservRandomNumber-GetRandomNumbers", "DeviceID =" + (string)HttpClientContext.Get("Virgin-Device-Id") + " Message:" + numberCollection.Message);
                        return false;
                    }
                }
                Registration registrationTbl = db.Registration.FirstOrDefault(x => x.ID == regId);
                if (registrationTbl != null && regId != -1)
                {
                    responseCode = Reserve(MSISDN, registrationTbl, Email, "en", IsRandomOrResserveWitheNumber, db, true, out _bookingCode, out ReservationDate, true);
                    bookedNumber = GetUserInitialBookedNumbers(regId);
                    HttpClientContext.Add("ResponseCode", "Reserve");
                    return true;
                }
                else if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                {
                    registrationTbl = db.Registration.FirstOrDefault(x => x.DeviceId == deviceID && x.Email == "DC58BCCFFAE04B1DA89E76E05BAA54A2");
                    if (registrationTbl == null)
                    {
                        registrationTbl = new Registration
                        {
                            DeviceId = deviceID,
                            Email = "DC58BCCFFAE04B1DA89E76E05BAA54A2",
                            IsActive = true,
                        };
                        db.Registration.Add(registrationTbl);
                        db.SaveChanges();
                    }
                    if (registrationTbl.Booked_Numbers.Count(x => x.ReservationStatus == (int)ReservationType.commit) >= MaximumCountOfCommitReservedNumbers)
                    {
                        responseCode = 9;
                        return false;
                    }
                    responseCode = Reserve(MSISDN, registrationTbl, registrationTbl.Email, "en", IsRandomOrResserveWitheNumber, db, false, out _bookingCode, out ReservationDate, true);
                    HttpClientContext.Add("BookingCode", _bookingCode);
                    HttpClientContext.Add("BookedNumber", MSISDN);
                    bookedNumber = GetUserInitialBookedNumbers(registrationTbl.ID);
                    HttpClientContext.Add("ResponseCode", "Reserve");
                    return true;
                }
                else
                {
                    responseCode = 4;
                    return false;
                }
            }
        }

        public BookedNumber GetUserInitialBookedNumbers(int regId)
        {

            BookedNumber bookednumber = new BookedNumber();
            using (WSCEntities db = new WSCEntities())
            {
                var bookednumbers = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.initial) || (x.ReservationStatus == (int)ReservationType.initial && x.BookingStatus == 2) || (x.ReservationStatus == (int)ReservationType.commit)) && x.BookingExpiryDate >= DateTime.Now);
                if (bookednumbers != null)
                {
                    bookednumber = new BookedNumber
                    {
                        BookingCode = bookednumbers.NumberBookingCode,
                        BookingStatus = ReservationType.initial, // (ReservationType)Enum.Parse(typeof(ReservationType), bookednumbers.ReservationStatus.ToString());
                        ExpiryDate = bookednumbers.BookingExpiryDate.ToWSCFormat(), // as per SA (Lope) request, the dates needed in ISO 8601 Format.
                        MSISDN = bookednumbers.BookedNumber,
                        NumberStatus = 1,
                        ReservationDate = bookednumbers.ReservationTime.ToWSCFormat(), // as per SA (Lope) request, the dates needed in ISO 8601 Format.
                        Status = 1,
                        StatusDesc = Convert.ToString(ReservationType.initial), //  Convert.ToString((ReservationType)Enum.Parse(typeof(ReservationType), bookednumbers.ReservationStatus.ToString()))
                        SubscriptionStatus = 0,
                        SubscriptionStatusChangeDays = 0,
                        TransferStatus = 0,
                        VanityLevelId = bookednumbers.VanityLevelId == (int)VanityLevelId.Bronze ? (int)VanityLevelId.Free : (int)bookednumbers.VanityLevelId,
                        MNPRecentStatus = (int)TransferStatus.noSubmitted
                    };

                    bookednumber.MSISDN = NumPrefix + bookednumber.MSISDN.Remove(0, 3);
                }
            }
            return bookednumber;
        }



    }
}
