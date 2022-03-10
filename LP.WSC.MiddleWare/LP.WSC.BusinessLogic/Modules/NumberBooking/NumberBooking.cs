using System.Collections;
using System.Text;
using LP.Core.Utilities.Logging;
using LP.WSC.BusinessLogic.Modules.Nobill;
using LP.WSC.BusinessLogic.SendEmail;
using LP.WSC.BusinessLogic.VMNobillAPIs;
using LP.WSC.DataAccess;
using LP.WSC.DataContracts;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Globalization;
using MailChimpHelper;
using System.Data.SqlClient;
using System.Data;


namespace LP.WSC.BusinessLogic.Modules.NumberBooking
{
    public class NumberBooking
    {
        #region Members of NumberBooking (34)

        private static string MaximumNumberToDisplay = ConfigurationManager.AppSettings.Get("MAXIMUM_AVAILABLE_NUMBERS_TO_DISPLAY");
        private static string Response_Code = ConfigurationManager.AppSettings.Get("NOBILL_Response_Code");
        private string defaultSearchPattern = ConfigurationManager.AppSettings.Get("DEFAULT_SEARCH_PATTERN");
        private string STAR = ConfigurationManager.AppSettings.Get("STAR");
        private string DefultAllVanityLevels = ConfigurationManager.AppSettings.Get("DEFAULT_All_VANITY_LEVEL");
        private string ReservationCustomerNumber = ConfigurationManager.AppSettings.Get("RESERVATION_CUSTOMERNO");
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        private string defaultVanityLevel = ConfigurationManager.AppSettings.Get("DEFAULT_VANITY_LEVEL");
        private string initialBookingTime = ConfigurationManager.AppSettings.Get("initialBookingTime");
        private string extendBookingTime = ConfigurationManager.AppSettings.Get("extendBookingTime");
        private string commitlBookingTime = ConfigurationManager.AppSettings.Get("commitlBookingTime");
        private string ClosestNumbersRemovedDigites = ConfigurationManager.AppSettings.Get("ClosestNumbersRemovedDigites");
        private string WSC_SMTP_HOST = ConfigurationManager.AppSettings.Get("WSC_SMTP_HOST");
        private string WSC_SMTP_PORT = ConfigurationManager.AppSettings.Get("WSC_SMTP_PORT");
        private string NUMBER_BOOKING_SMTP_USERNAME = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_USERNAME");
        private string NUMBER_BOOKING_SMTP_PASSWORD = ConfigurationManager.AppSettings.Get("NUMBER_BOOKING_SMTP_PASSWORD");
        private string EMAIL_SENDER = ConfigurationManager.AppSettings.Get("EMAIL_SENDER");
        private string changeNumberFee = ConfigurationManager.AppSettings.Get("changeNumberFee");
        private string MaxBookedNumbers = ConfigurationManager.AppSettings.Get("MaxBookedNumbers");
        private string MaxBookedNumbersPerIDNumber = ConfigurationManager.AppSettings.Get("MaxBookedNumbersPerIDNumber");
        private string Vanity_Prices = ConfigurationManager.AppSettings.Get("Vanity_Prices");
        private string UserIpWhiteList_Reservation = ConfigurationManager.AppSettings.Get("UserIpWhiteList_Reservation");
        private string IDNumberWhiteList_Reservation = ConfigurationManager.AppSettings.Get("IDNumberWhiteList_Reservation");
        private string EmailWhiteList_Reservation = ConfigurationManager.AppSettings.Get("EmailWhiteList_Reservation");
        private string MSISDNWhiteList_SMS = ConfigurationManager.AppSettings.Get("MSISDNWhiteList_SMS");
        private string UserIpWhiteList_SMS = ConfigurationManager.AppSettings.Get("UserIpWhiteList_SMS");
        private string Max_SMS_IP = ConfigurationManager.AppSettings.Get("Max_SMS_IP");
        private string Max_SMS_MSISDN = ConfigurationManager.AppSettings.Get("Max_SMS_MSISDN");
        private string ENABLE_Check_DealerCode = ConfigurationManager.AppSettings.Get("ENABLE_Check_DealerCode");
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private int cancelResID = (int)ReservationType.cancel;
        private int autCancelResID = (int)ReservationType.autoCancel;
        private int refunded = (int)ReservationType.Return;
        private int Termination = (int)ReservationType.Termination;
        private string MAXIMUM_ALLOWED_RESERVE_NUMBERS = ConfigurationManager.AppSettings.Get("MAXIMUM_ALLOWED_RESERVE_NUMBERS");
        private string Allow_Payment_At_Shop = ConfigurationManager.AppSettings.Get("Allow_Payment_At_Shop");
        private int initialMonths;
        private int initialDays;
        private int initialHours;
        private int initialMinutes;

        private string Max_FreeCommited = ConfigurationManager.AppSettings.Get("Max_FreeCommited");
        private string Max_PaidCommited = ConfigurationManager.AppSettings.Get("Max_PaidCommited");
        //public static List<AvailableNumbers> AvailableNumberList_Gold          = null;
        //public static List<AvailableNumbers> AvailableNumberList_Silver        = null;
        //public static List<AvailableNumbers> AvailableNumberList_Free          = null;
        //public static List<AvailableNumbers> AvailableNumberList_ClassicSilver = null;
        //public static List<AvailableNumbers> AvailableNumberList_Special       = null;
        //private static Object _LockObj                                         = new Object();

        #endregion Members of NumberBooking (34)

        #region Methods of NumberBooking (35)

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
                        if (!(booked_numbers.PaymentTransactionId != null && (booked_numbers.PaymentTransactions.StatusID == (int)PaymentStatus.WaitingPINVerification || booked_numbers.PaymentTransactions.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid || booked_numbers.PaymentTransactions.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain)))
                        {
                            responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN, MSISDN);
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
                                catch (Exception ex)
                                {
                                    responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, booked_numbers.BookedNumber, booked_numbers.BookedNumber);
                                    result = false;
                                }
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

        public bool cancelReservationByBookingCode(string BookingCode, out int responseCode)
        {
            responseCode = 2;
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {

                Booked_Numbers booked_numbers = new Booked_Numbers();
                booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == BookingCode && (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID && x.ReservationStatus != refunded && x.ReservationStatus != Termination));
                if (booked_numbers != null)
                {
                    if (db.Booked_Numbers.Where(y => y.BookedNumber == booked_numbers.BookedNumber && (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)).Count() == 0)
                    {
                        if (!(booked_numbers.PaymentTransactionId != null && (booked_numbers.PaymentTransactions.StatusID == (int)PaymentStatus.WaitingPINVerification || booked_numbers.PaymentTransactions.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_IncompleteInvalid || booked_numbers.PaymentTransactions.StatusID == (int)PaymentStatus.WaitingPINVerification_Extended_PaymentUncertain)))
                        {
                            responseCode = NumberBookingAPIs.UnReserveNumber(booked_numbers.BookedNumber, booked_numbers.BookedNumber);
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
                                catch (Exception ex)
                                {
                                    responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, booked_numbers.BookedNumber, booked_numbers.BookedNumber);
                                    result = false;
                                }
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



        private void Commit(Booked_Numbers booked_numbers, WSCEntities db, string pamenttype, bool requiredDelivery, out string MSISDN)
        {

            VanityLevels vanitylevels = new VanityLevels();
            //vanitylevels = db.VanityLevels.FirstOrDefault(p => p.VanityID == booked_numbers.VanityLevelId);
            vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
            string commitPeriod = "";
            commitPeriod = vanitylevels.CommitPeriod;
            DateTime commitexpiryDate = Intervalfun(commitPeriod);
            //booked_numbers.ReservationTime = DateTime.Now;
            booked_numbers.CommitReservationTime = DateTime.Now;
            //  booked_numbers.ReservationStatus = (int)ReservationType.commit;
            booked_numbers.BookingStatus = 0;
            if (pamenttype != null && pamenttype.ToLower().Equals((ePaymentTypes.Shop).ToString().ToLower(), StringComparison.OrdinalIgnoreCase) && vanitylevels.Price > 0)
            {
                booked_numbers.ReservationStatus = (int)ReservationType.CommitedWaitingPayment;
                booked_numbers.BookingExpiryDate = DateTime.Now.AddDays(5);
                db.SaveChanges();
            }
            else
            {
                booked_numbers.ReservationStatus = (int)ReservationType.commit;
                booked_numbers.BookingExpiryDate = commitexpiryDate;
                db.SaveChanges();
                if (!requiredDelivery)
                {
                    try
                    {
                        WorkFlow_Transactions WorkFlowTransaction = new WorkFlow_Transactions()
                        {
                            Booked_Number_Id = booked_numbers.ID,
                            IsSent = false,
                            CreationDate = DateTime.Now,
                            UpdateDate = DateTime.Now
                        };
                        db.WorkFlow_Transactions.Add(WorkFlowTransaction);
                        db.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            MSISDN = booked_numbers.BookedNumber;
            //SubscribeEmail(booked_numbers);

        }

        public void AddNewShipmentDetails(string Landmark, string Address, string buildingNumber, string idExpiryDate, string preferableTime, int booked_numbersID, CopyCustomersID CopyCustomersIDString)
        {
            string CopyCustomersID = null;
            if (CopyCustomersIDString != null && CopyCustomersIDString.Content != null)
            {
                CopyCustomersID = CopyCustomersIDString.Content;
            }
            using (WSCEntities db = new WSCEntities())
            {
                ShipmentDetails ShipmentDetailsObj = new ShipmentDetails
                {
                    BookedNumberID = booked_numbersID,
                    BuildingNumber = buildingNumber,
                    Landmark = Landmark,
                    IdNumberExpiryDate = idExpiryDate,
                    IsSend = false,
                    Address = Address,
                    PreferableTime = preferableTime,
                    CreationDate=DateTime.Now,
                    CopyCustomersID = CopyCustomersID
                };
                db.ShipmentDetails.Add(ShipmentDetailsObj);
                db.SaveChanges();
            }
        }
        #region ============================ Method:: commitReservation ===========================
        public CommitResult commitReservation(string bookingCode, string ALIAS, string paymenttype, bool requiredDelivery, string landmark, string address, string buildingNumber, string idExpiryDate, string preferableTime, CopyCustomersID copyCustomersIdObj, out int responseCode)
        {
          
            bool Is_Allow_Payment_At_Shop = false;
            bool.TryParse(Allow_Payment_At_Shop, out Is_Allow_Payment_At_Shop);

            #region ----------- members ----------
            CommitResult commitResult = new DataContracts.CommitResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            Booked_Numbers booked_numbers = null;
            string MSISDN = "";
            string currentMSISDN = "";
            bool result = false;
            responseCode = 1;
            string templet = string.Empty;


            #endregion

            using (WSCEntities db = new WSCEntities())
            {

                booked_numbers = db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination) & n.BookingExpiryDate > DateTime.Now).FirstOrDefault();
                string price = getNumberPriceByBookedNumberVanityLevelId(booked_numbers.VanityLevelId.Value);
                //اللهم صلي على سيدنا محمد
                DateTime dt = new DateTime();
                string errorMsg = string.Empty;
                requiredDelivery = requiredDelivery && Convert.ToDecimal(price) > 0;
                if (requiredDelivery)
                {

                    byte[] CopyCustomersIDBytes = null;
                    if (copyCustomersIdObj != null && copyCustomersIdObj.Content!=null)
                    {
                        try
                        {
                            CopyCustomersIDBytes = Convert.FromBase64String(copyCustomersIdObj.Content);
                        }
                        catch (Exception ex)
                        {
                            LPLogger.Error(ex);
                            commitResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                            commitResult.Response.Code = -10009;
                            commitResult.Response.ErrorMessage = "Invalid File Data.";
                            responseCode = -1;
                            return commitResult;
                        }

                    }
                    //  commitResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    //  return commitResult;
                    if (string.IsNullOrWhiteSpace(landmark))
                    {
                        commitResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        commitResult.Response.Code = -10007;
                        commitResult.Response.ErrorMessage = "You selected requiredDelivery so you must provide landmark.";
                        responseCode = -1;
                        return commitResult;
                    }
                    if (string.IsNullOrWhiteSpace(address))
                    {
                        commitResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        commitResult.Response.Code = -10008;
                        commitResult.Response.ErrorMessage = "You selected requiredDelivery so you must provide address.";
                        responseCode = -1;
                        return commitResult;
                    }
                    //if (string.IsNullOrWhiteSpace(idExpiryDate))
                    //{
                    //    commitResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    //    commitResult.Response.Code = -10009;
                    //    commitResult.Response.ErrorMessage = "You selected requiredDelivery so you must provide idExpiryDate.";
                    //    responseCode = -1;
                    //    return commitResult;
                    //}
                    if (string.IsNullOrWhiteSpace(preferableTime))
                    {
                        commitResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                        commitResult.Response.Code = -10010;
                        commitResult.Response.ErrorMessage = "You selected requiredDelivery so you must provide preferableTime.";
                        responseCode = -1;
                        return commitResult;
                    }
                }
                if (Convert.ToDecimal(price) == 0)
                {
                    paymenttype = "free";
                }
                if (!Is_Allow_Payment_At_Shop && paymenttype.ToLower().Equals(ePaymentTypes.Shop.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    responseCode = 12;
                    result = false;
                    return commitResult;
                }
                #region ---------- select email template ----------
                string searchSmSkey = "";
                //  string searchSmSkey = !string.IsNullOrEmpty(paymenttype) && paymenttype.ToLower() == ePaymentTypes.Shop.ToString().ToLower() ? "PaymentAtShop" : "BOOKING_MESSAGE";   
                string period = "";
                if (requiredDelivery)
                {
                    if (!string.IsNullOrEmpty(paymenttype) && paymenttype.ToLower() == ePaymentTypes.Shop.ToString().ToLower())
                    {
                        searchSmSkey = "RequiredDelivery_BOOKING_MESSAGE_PaymentAtShop";
                        templet = getSmsTamplate(db, booked_numbers, searchSmSkey);
                        templet = string.Format(templet, booked_numbers.BookedNumber, booked_numbers.NumberBookingCode);
                    }
                    else
                    {
                        searchSmSkey = "RequiredDelivery_BOOKING_MESSAGE_CreditCard";
                        templet = getSmsTamplate(db, booked_numbers, searchSmSkey);
                        period = Intervalfun_GetDays(booked_numbers.VanityLevels.CommitPeriod).ToString();

                        templet = string.Format(templet, booked_numbers.BookedNumber, booked_numbers.NumberBookingCode, period);
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(paymenttype) && paymenttype.ToLower() == ePaymentTypes.Shop.ToString().ToLower())
                    {
                        searchSmSkey = "PaymentAtShop";
                        templet = getSmsTamplate(db, booked_numbers, searchSmSkey);
                        templet = string.Format(templet, booked_numbers.BookedNumber, booked_numbers.NumberBookingCode);
                    }
                    else
                    {
                        searchSmSkey = "BOOKING_MESSAGE";
                        templet = getSmsTamplate(db, booked_numbers, searchSmSkey);
                        period = Intervalfun_GetDays(booked_numbers.VanityLevels.CommitPeriod).ToString();

                        templet = string.Format(templet, booked_numbers.BookedNumber, booked_numbers.NumberBookingCode, period);
                    }
                }
                //templet = getSmsTamplate(db, booked_numbers, searchSmSkey);
                //templet = string.Format(templet, booked_numbers.BookedNumber, booked_numbers.NumberBookingCode); 

                #endregion

                #region ---------------- members ------------------
                const int resType = (int)ReservationType.extend;
                const int commitResType = (int)ReservationType.commit;
                bool paymentProcessed = paymentsManagement.IsPaymentProcessed(booked_numbers);
                #endregion

                if (booked_numbers != null && !paymentProcessed)
                {
                    #region ----------------- if reservation status is extend ------------------
                    if (booked_numbers.ReservationStatus == resType)
                    {

                        currentMSISDN = booked_numbers.CurrentMSISDN;

                        #region ------------------------ if not free there is two way two payment may be by credit card or in shop ------------------
                        if (Convert.ToDecimal(price) > 0)
                        {
                            if (!string.IsNullOrEmpty(paymenttype))
                            {

                                #region ------------------- pay by credit card --------------------

                                if (paymenttype.ToLower().Equals(ePaymentTypes.CreditCard.ToString().ToLower(), StringComparison.OrdinalIgnoreCase))
                                {
                                    if (!string.IsNullOrEmpty(ALIAS))
                                    {

                                        int paymentTransactionID = booked_numbers.PaymentTransactionId.HasValue ? booked_numbers.PaymentTransactionId.Value : 0;

                                        bool addNewPaymentTransaction = !booked_numbers.PaymentTransactionId.HasValue;// on Double click
                                        PaymentResponse paymentresponse = paymentsManagement.PayByCreditCard(currentMSISDN, ALIAS, Convert.ToDecimal(price), "", booked_numbers.Email, booked_numbers.UserIP, bookingCode, "", addNewPaymentTransaction, ref paymentTransactionID, "Number_Booking_" + booked_numbers.BookedNumber);
                                        var paymentTransactionsRecord = db.PaymentTransactions.FirstOrDefault(x => x.OrderID == paymentresponse.orderID);
                                        if (paymentTransactionsRecord != null)
                                        {
                                            paymentTransactionsRecord.PaymentTypeId = (int)ePaymentTypes.CreditCard;
                                            db.SaveChanges();
                                        }
                                        if (paymentTransactionID != 0)
                                        {
                                            booked_numbers.PaymentTransactionId = paymentTransactionID;
                                            db.SaveChanges();
                                        }
                                        if (Convert.ToInt32(paymentresponse.STATUS) == 9)
                                        {

                                            Commit(booked_numbers, db, paymenttype, requiredDelivery, out MSISDN);
                                            if (requiredDelivery)
                                            {
                                                AddNewShipmentDetails(landmark, address, buildingNumber, idExpiryDate, preferableTime, booked_numbers.ID, copyCustomersIdObj);
                                            }
                                            paymentsManagement.UpdateserviceDelivery(paymentresponse.orderID);
                                            responseCode = 0;
                                            commitResult.OrderID = paymentresponse.orderID;
                                            result = true;
                                        }
                                        else if (Convert.ToInt32(paymentresponse.STATUS) == 46)
                                        {
                                            if (requiredDelivery)
                                            {
                                                AddNewShipmentDetails(landmark, address, buildingNumber, idExpiryDate, preferableTime, booked_numbers.ID,copyCustomersIdObj);
                                            }
                                            responseCode = 4;
                                            commitResult.HTML_ANSWER = paymentresponse.HTML_ANSWER;
                                            commitResult.OrderID = paymentresponse.orderID;
                                            result = false;
                                        }
                                        else if (Convert.ToInt32(paymentresponse.STATUS) == 5)
                                        {
                                            commitResult.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                            booked_numbers.ReservationStatus = (int)ReservationType.cancel;
                                            db.SaveChanges();
                                            responseCode = 5;
                                            result = false;
                                        }
                                        else
                                        {
                                            commitResult.Response.ErrorMessage = paymentresponse.NCERRORPLUS;
                                            responseCode = 6;
                                            result = false;
                                        }
                                        commitResult.Status = paymentresponse.STATUS;
                                    }
                                    //else
                                    //{
                                    //    responseCode = 9;
                                    //    result = false;
                                    //}
                                }
                                #endregion

                                #region ---------------------------pay by shop --------------------

                                else if (paymenttype.ToLower().Equals(ePaymentTypes.Shop.ToString(), StringComparison.OrdinalIgnoreCase))
                                {


                                    Commit(booked_numbers, db, paymenttype, requiredDelivery, out MSISDN);
                                    responseCode = 13;
                                    result = true;
                                    int transId = paymentsManagement.AddInitialPayment(booked_numbers.BookedNumber, string.Empty, Convert.ToDecimal(price), string.Empty, string.Empty, string.Empty, booked_numbers.Email, booked_numbers.UserIP, booked_numbers.NumberBookingCode, string.Empty);
                                    PaymentTransactions paymentTransactions = db.PaymentTransactions.FirstOrDefault(x => x.ID == transId);
                                    if (paymentTransactions != null)
                                    {
                                        if (requiredDelivery)
                                        {

                                            AddNewShipmentDetails(landmark, address, buildingNumber, idExpiryDate, preferableTime, booked_numbers.ID, copyCustomersIdObj);
                                        }
                                        paymentTransactions.PaymentTypeId = (int)ePaymentTypes.Shop;
                                        booked_numbers.PaymentTransactionId = transId;
                                    }
                                    db.SaveChanges();
                                }
                                #endregion

                                #region ------------------- wrong payment type --------------------
                                else
                                {
                                    responseCode = 12;
                                    result = false;
                                }

                                #endregion
                            }

                            else
                            {
                                responseCode = 10;
                                result = false;
                            }


                        }
                        #endregion

                        #region ----------------- if number is free committed directly --------------------
                        else
                        {
                            if (requiredDelivery)
                            {
                                AddNewShipmentDetails(landmark, address,buildingNumber, idExpiryDate, preferableTime, booked_numbers.ID, copyCustomersIdObj);
                            }
                            Commit(booked_numbers, db, paymenttype, requiredDelivery, out MSISDN);
                            responseCode = 0;
                            result = true;

                        }
                        #endregion
                    }
                    #endregion

                    #region ------------------ if reservation status is committed --------------
                    else if (booked_numbers.ReservationStatus == commitResType)
                    {
                        responseCode = 3;
                        result = false;
                    }
                    #endregion

                    #region ----------- if reservation status is committed but not paid---------
                    else if (booked_numbers.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)
                    {
                        responseCode = 11;
                        result = false;
                    }
                    #endregion

                    #region ---------- if reservation status is not committed or extend --------
                    else
                    {
                        responseCode = 2;
                        result = false;
                    }
                    #endregion
                }
                else if (paymentProcessed)
                {
                    responseCode = 8;
                    result = false;
                }
            }
            if (result)
            {

                #region -------------------------- send email and sms -------------------------
                //templet = string.Format(templet, "0" + MSISDN.Remove(0, 3), bookingCode);
                NumberBookingSendEmail EmailObj = new NumberBookingSendEmail();
                EmailObj.SendConfirmationEmail(MSISDN);

                currentMSISDN = currentMSISDN.TrimStart('0');
                if (currentMSISDN.Length == 9)
                    currentMSISDN = COUNTRY_CODE + currentMSISDN;
                else if (currentMSISDN.Length == 10 && currentMSISDN.StartsWith("0"))
                    currentMSISDN = COUNTRY_CODE + currentMSISDN.Substring(1, 9);

                sendSMS(currentMSISDN, templet, booked_numbers.Language.ToLower() == "ar");
                #endregion
            }
            return commitResult;
        }

        private string getSmsTamplate(WSCEntities db, Booked_Numbers booked_numbers, string searchKey)
        {
            string templet = string.Empty;
            MessagesTemplates messageTamplate = db.MessagesTemplates.FirstOrDefault(z => z.Message_Key == searchKey);
            if (messageTamplate != null)
                templet = booked_numbers.Language.ToLower().Equals("ar", StringComparison.OrdinalIgnoreCase)
                    ? messageTamplate.ArabicTemplet : messageTamplate.EnglishTemplet
                    ;
            else
                LPLogger.Information(
                    "Method Name : commitReservation ,The exception is messageTamplate for BOOKING_MESSAGE equal null");


            return templet;
        }
        #endregion


        public bool ConfirmCommitReservation(string orderId, string status, out int responseCode)
        {
            //CommitResult commitResult = new DataContracts.CommitResult();
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            string MSISDN = "";
            string currentMSISDN = "";
            string bookingCode = "";
            string period = "";
            bool result = false;
            bool isOrderExist = false;
            responseCode = 0;
            PaymentStatus paymentStatus = paymentsManagement.GetPaymentStatus(orderId);
            Booked_Numbers booked_numbers = null;
            //bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length -7, 7));
            string templet;
            if (status == "9")//&& paymentStatus == PaymentStatus.WaitingPINVerification)
            {
                using (WSCEntities db = new WSCEntities())
                {
                    bool isPaymentConfirmed = paymentsManagement.ConfirmPaymentByOrderID(orderId, db);
                    //if (!isOrderExist)
                    //{
                    //    responseCode = 7;
                    //    result = false;
                    //    return result;
                    //}
                    if (isPaymentConfirmed)
                    {
                        bookingCode = paymentsManagement.GetBookingCode(orderId);
                        booked_numbers = db.Booked_Numbers.FirstOrDefault(n => n.NumberBookingCode == bookingCode && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination));
                        period = Intervalfun_GetDays(booked_numbers.VanityLevels.CommitPeriod).ToString();

                        if (booked_numbers.Language.ToLower() == "ar")
                            templet = db.MessagesTemplates.FirstOrDefault(z => z.Message_Key == "BOOKING_MESSAGE").ArabicTemplet;
                        else
                            templet = db.MessagesTemplates.FirstOrDefault(z => z.Message_Key == "BOOKING_MESSAGE").EnglishTemplet;

                        currentMSISDN = booked_numbers.CurrentMSISDN;
                        int resType = (int)ReservationType.extend;
                        int CommitResType = (int)ReservationType.commit;
                        if (booked_numbers != null)
                        {
                            if (booked_numbers.ReservationStatus == resType)
                            {
                                bool requiredDelivery = db.ShipmentDetails.Any(x => x.BookedNumberID == booked_numbers.ID && !x.IsSend);
                                Commit(booked_numbers, db, ((ePaymentTypes)booked_numbers.PaymentTransactions.PaymentTypeId).ToString(), requiredDelivery, out MSISDN);
                                isOrderExist = paymentsManagement.UpdateserviceDelivery(orderId);
                                if (!isOrderExist)
                                {
                                    responseCode = 7;
                                    result = false;
                                    return result;
                                }
                                responseCode = 0;
                                result = true;
                            }
                            else if (booked_numbers.ReservationStatus == CommitResType)
                            {
                                responseCode = 3;
                                result = false;
                            }
                            else
                            {
                                responseCode = 2;
                                result = false;
                            }
                        }

                        if (result)
                        {
                            templet = string.Format(templet, "0" + MSISDN.Remove(0, 3), bookingCode, period);
                            NumberBookingSendEmail EmailObj = new NumberBookingSendEmail();
                            EmailObj.SendConfirmationEmail(MSISDN);


                            currentMSISDN = currentMSISDN.TrimStart('0');
                            if (currentMSISDN.Length == 9)
                                currentMSISDN = COUNTRY_CODE + currentMSISDN;
                            else if (currentMSISDN.Length == 10 && currentMSISDN.StartsWith("0"))
                                currentMSISDN = COUNTRY_CODE + currentMSISDN.Substring(1, 9);
                            sendSMS(currentMSISDN, templet, booked_numbers.Language.ToLower() == "ar");
                        }
                    }
                    else
                    {
                        responseCode = 0;
                        result = true;
                    }
                }
                return result;
            }
            else if (status == "2" || status == "93")
            {
                using (WSCEntities db = new WSCEntities())
                {
                    bookingCode = paymentsManagement.GetBookingCode(orderId);
                    booked_numbers = db.Booked_Numbers.FirstOrDefault(n => n.NumberBookingCode == bookingCode && (n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination));

                    if (booked_numbers != null)
                    {
                        if (db.Booked_Numbers.Where(y => y.BookedNumber == booked_numbers.BookedNumber && y.ReservationStatus == (int)ReservationType.commit).Count() == 0)
                        {
                            if (booked_numbers.ReservationStatus != (int)ReservationType.commit)
                            {
                                isOrderExist = paymentsManagement.PaymentDeclined(orderId);
                                if (!isOrderExist)
                                {
                                    responseCode = 7;
                                    result = false;
                                }
                                else
                                {
                                    responseCode = NumberBookingAPIs.UnReserveNumber(booked_numbers.BookedNumber, booked_numbers.BookedNumber);
                                    if (responseCode == 0 || responseCode == 5)
                                    {
                                        try
                                        {
                                            booked_numbers.ReservationStatus = cancelResID;
                                            booked_numbers.CancelReservationTime = DateTime.Now;
                                            db.SaveChanges();
                                            result = true;
                                        }
                                        catch (Exception ex)
                                        {
                                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, booked_numbers.BookedNumber, booked_numbers.BookedNumber);
                                            result = false;
                                        }

                                    }
                                }

                            }
                        }
                    }
                }
                return result;
            }
            else if (status == "0")
            {
                responseCode = 5;
                return result;
            }
            else
            {
                responseCode = 5;
                return result;
            }
        }

        private List<AvailableNumbers> convertToList(string[] numberList)
        {

            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            VanityLevels vanityLevel = null;
            List<VanityLevels> lstVanityLevels = GetAllVanityLevel();

            string[] numberArray = Array.FindAll<string>(numberList, delegate(string nameValuePair)
            {
                string[] numberArr = nameValuePair.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (numberArr.Length == 2 && !string.IsNullOrEmpty(numberArr[0]))
                {
                    //vanityLevel = GetVanityLevel(Convert.ToInt32(numberArr[1]));
                    vanityLevel = lstVanityLevels.OrderByDescending(a => a.Id).Where(x => x.VanityID == Convert.ToInt32(numberArr[1]) && x.IsActive == true).FirstOrDefault();
                    if (vanityLevel != null)
                    {
                        AvailableNumbers AvailableNumber = new AvailableNumbers();
                        string num = "0" + numberArr[0].Substring(3);
                        AvailableNumber.phoneNumber = num;
                        AvailableNumber.vanityLevel = vanityLevel.VanitLevel;
                        AvailableNumber.price = vanityLevel.Price.ToString();
                        AvailableNumber.ExpectedSubscriptionType = vanityLevel.ExpectedSubscriptionType.Split(',').Select(p => p.Trim()).ToArray();
                        AvailableNumber.DeliveryFees = "0";
                        AvailableNumbersList.Add(AvailableNumber);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }

                return false;
            });

            return AvailableNumbersList;
        }
        private List<AvailableNumbers> convertToList(string[] numberList, VanityLevels vanityLevel)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            string[] numberArray = Array.FindAll<string>(numberList, delegate(string nameValuePair)
            {
                string[] numberArr = nameValuePair.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
                if (numberArr.Length == 2 && !string.IsNullOrEmpty(numberArr[0]))
                {
                    AvailableNumbers AvailableNumber = new AvailableNumbers();
                    string num = "0" + numberArr[0].Substring(3);
                    AvailableNumber.phoneNumber = num;
                    AvailableNumber.vanityLevel = vanityLevel.VanitLevel;
                    AvailableNumber.price = vanityLevel.Price.ToString();
                    AvailableNumber.ExpectedSubscriptionType = vanityLevel.ExpectedSubscriptionType.Split(',').Select(p => p.Trim()).ToArray();
                    AvailableNumber.DeliveryFees = "0";
                    AvailableNumbersList.Add(AvailableNumber);
                    return true;

                }

                return false;
            });

            return AvailableNumbersList;
        }

        #region ============================ Method:: extendReservation ===========================
        public bool extendReservation(string bookingCode, string MSISDN, string salutation, string Name, string nationality, string ID
                    , string IDType, string existingMSISDN, string email, string address, string city, out int response, string lang, string province,string subscriptionType)
        {
            bool result = false;

            if (string.IsNullOrEmpty(bookingCode) || string.IsNullOrEmpty(ID) || string.IsNullOrEmpty(IDType) || string.IsNullOrEmpty(existingMSISDN) || string.IsNullOrEmpty(email))
            {
                response = 5;
                return false;
            }

            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            //bool result = false;
            response = 1;

            int intMaxBookedNumbers = Convert.ToInt32(MaxBookedNumbers);
            int intMaxBookedNumbersPerIDNumber = Convert.ToInt32(MaxBookedNumbersPerIDNumber);
            using (WSCEntities db = new WSCEntities())
            {


                List<Booked_Numbers> booked_number = (
               db.Booked_Numbers.Where(n => n.NumberBookingCode == bookingCode && n.ReservationStatus != cancelResID && n.ReservationStatus != autCancelResID && n.ReservationStatus != refunded && n.ReservationStatus != Termination)).ToList();
                Booked_Numbers booked_numbers = booked_number.FirstOrDefault(x => x.BookingExpiryDate > DateTime.Now);

                if (booked_numbers != null)
                {
                    string[] EmailwhiteList = new string[] { }; ;
                    if (!string.IsNullOrEmpty(EmailWhiteList_Reservation))
                    {
                        EmailwhiteList = EmailWhiteList_Reservation.Split(',').Select(s => s.Trim()).ToArray();
                    }

                    bool IsEmailInWhitelist = false;
                    foreach (var emailItem in EmailwhiteList)
                    {
                        if (emailItem == email.Trim())
                        {
                            IsEmailInWhitelist = true;
                            break;
                        }
                    }
                    //    Emailwhitelist=EmailwhiteList.Count(x => x == email) > 0 ? true : false;
                    //if (Emailwhitelist == false)
                    //{

                    //    if (db.Booked_Numbers.Where(x => x.Email == email && (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID && x.ReservationStatus != refunded)).Count() >= intMaxBookedNumbers)
                    //    {
                    //        Response = 4;
                    //        return false;
                    //    }
                    //}

                    if (IsEmailInWhitelist == false)
                    {
                        //if (db.Booked_Numbers.Where(x => x.Email == email && (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID && x.ReservationStatus != refunded && x.ReservationStatus != Termination) && x.NumberBookingCode != bookingCode).Count() >= intMaxBookedNumbers)
                        //{
                        //    Response = 4;
                        //    return false;
                        //}
                        #region ------------------- Set Max Number of reservation per email ------------------31-03-2015
                        var listBookedNumbersByEmail = db.Booked_Numbers.Where(x => x.Email == email).ToList();
                        if (listBookedNumbersByEmail.Any())
                        {
                            var listBookedNumbersByEmailNotFailed = listBookedNumbersByEmail.Where(
                                x =>
                                    (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID &&
                                     x.ReservationStatus != refunded && x.ReservationStatus != Termination) &&
                                    x.NumberBookingCode != bookingCode).ToList();
                            if (listBookedNumbersByEmailNotFailed.Count() >= intMaxBookedNumbers && listBookedNumbersByEmailNotFailed.Count(x => x.BookingStatus == 1) < listBookedNumbersByEmailNotFailed.Count())
                            {
                                response = 8;
                                return false;
                            }
                        }
                        #endregion
                    }
                    int intIDType = Convert.ToInt32(IDType);
                    string[] IdNumberWhiteList = new string[] { }; ;
                    if (!string.IsNullOrEmpty(IDNumberWhiteList_Reservation))
                    {
                        IdNumberWhiteList = IDNumberWhiteList_Reservation.Split(',').Select(s => s.Trim()).ToArray();
                    }

                    bool IsIdInWhiteList = false;
                    for (int i = 0; i < IdNumberWhiteList.Count(); i++)
                    {
                        if (IdNumberWhiteList[i] == ID.ToString().Trim())
                        {
                            IsIdInWhiteList = true;
                            break;
                        }
                    }

                    if (IsIdInWhiteList == false)
                    {
                        //if (db.Booked_Numbers.Where(x => x.IDType == intIDType && x.IDNumber == ID) != null && db.Booked_Numbers.Where(x => x.IDType == intIDType && x.IDNumber == ID && (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID && x.ReservationStatus != refunded && x.ReservationStatus != Termination) && x.NumberBookingCode != bookingCode).Count() >= intMaxBookedNumbersPerIDNumber)
                        //{
                        //    Response = 8;
                        //    return false;
                        //}
                        #region ------------------- Set Max Number of reservation per IdNumber ------------------31-03-2015
                        var listBookedNumbersByIdNumber = db.Booked_Numbers.Where(x => x.IDType == intIDType && x.IDNumber == ID).ToList();
                        if (listBookedNumbersByIdNumber.Any())
                        {

                            var listBookedNumbersByIdNumberNotFailed = listBookedNumbersByIdNumber.Where(
                                x =>
                                    (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID &&
                                     x.ReservationStatus != refunded && x.ReservationStatus != Termination) &&
                                    x.NumberBookingCode != bookingCode).ToList();
                            if (listBookedNumbersByIdNumberNotFailed.Count() >= intMaxBookedNumbersPerIDNumber && listBookedNumbersByIdNumberNotFailed.Count(x => x.BookingStatus == 1) < listBookedNumbersByIdNumberNotFailed.Count())
                            {
                                response = 8;
                                return false;
                            }
                        }

                        #endregion

                    }

                    int resType = (int)ReservationType.initial;


                    if (booked_numbers.ReservationStatus == resType || booked_numbers.ReservationStatus == (int)ReservationType.extend)
                    {
                        VanityLevels vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == booked_numbers.VanityLevelId);
                        if (booked_numbers.ReservationStatus == resType)
                        {
                            //VanityLevels vanitylevels = db.VanityLevels.FirstOrDefault(p => p.VanityID == booked_numbers.VanityLevelId);

                            string extendPeriod = vanitylevels.ExtendPeriod;
                            DateTime extendexpiryDate = Intervalfun(extendPeriod);
                            booked_numbers.BookingExpiryDate = extendexpiryDate;
                            booked_numbers.ExtendReservationTime = DateTime.Now;
                            booked_numbers.ReservationStatus = (int)ReservationType.extend;
                        }

                        string expectedSubscriptionType = string.Empty;
                        string[] vanityLevelArray = vanitylevels.ExpectedSubscriptionType.ToLower().Split(',').Select(p => p.Trim()).ToArray();
                        if (!string.IsNullOrEmpty(subscriptionType))
                        {
                            if (Array.IndexOf(vanityLevelArray, subscriptionType.ToLower()) <= -1)
                            {
                                expectedSubscriptionType = vanityLevelArray[0].ToLower();
                            }
                            else
                            {
                                expectedSubscriptionType = subscriptionType.ToLower();
                            }
                        }
                        else
                        {
                            expectedSubscriptionType = vanityLevelArray[0].ToLower();
                        }

                        booked_numbers.ExpectedSubscriptionType = expectedSubscriptionType;
                        //(x.ReservationStatus != cancelResID || x.ReservationStatus != autCancelResID)
                        booked_numbers.Salutation = Convert.ToInt32(salutation);
                        booked_numbers.Name = Name;
                        booked_numbers.IDNumber = ID;
                        booked_numbers.IDType = Convert.ToInt32(IDType);
                        booked_numbers.CurrentMSISDN = existingMSISDN.Length > 15 ? existingMSISDN.Substring(existingMSISDN.Length - 15, 15) : existingMSISDN;
                        booked_numbers.Email = email;
                        booked_numbers.Address = address;
                        if (!string.IsNullOrEmpty(city)) // delete it 
                        {
                            booked_numbers.City = Convert.ToInt32(city);
                            City Cityobj = new City();
                            Cityobj = db.City.FirstOrDefault(x => x.Id == booked_numbers.City);
                            booked_numbers.Province = Cityobj != null ? Cityobj.ProvinceID : response = 2;

                        }
                        else
                        {
                            booked_numbers.Province = Convert.ToInt32(province); // commint it 
                        }

                        if (!string.IsNullOrEmpty(nationality))
                            booked_numbers.Nationality = Convert.ToInt32(nationality);

                        //booked_numbers.ReservationTime = DateTime.Now;


                        booked_numbers.Language = lang;


                        db.SaveChanges();
                        result = true;
                        response = 0;
                    }
                    else if (booked_numbers.ReservationStatus == (int)ReservationType.commit || booked_numbers.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)
                    {
                        response = 7;
                        result = false;
                    }
                    else
                    {
                        response = 6;
                        result = false;
                    }

                }
                else
                {
                    response = 2;
                }
            }
            return result;
        }
        #endregion

        public bool ExtendReservations(string bookingCode, int ExtendDays)
        {
            try
            {
                using (WSCEntities context = new WSCEntities())
                {
                    Booked_Numbers numbers = context.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode);

                    numbers.BookingExpiryDate = numbers.BookingExpiryDate.Value.AddDays(ExtendDays);
                    context.SaveChanges();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

       public List<AvailableNumbers> GetAvailableNumbers(out int responseCode)
            {
                collectionData[] numberCollection = NumberBookingAPIs.GetAvailableNumbers(defaultSearchPattern, MaximumNumberToDisplay, defaultVanityLevel, out responseCode);
                List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
                if (numberCollection != null && numberCollection[0].key == Response_Code)
                {
                    if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                    {
                        AvailableNumberList = convertToList(numberCollection[2].values);
                    }
                }
                return AvailableNumberList;
            }

        public List<AvailableNumbers> GetAvailableNumbersByVanityLevel(string searchPattern, string vanityLevelId, out int responseCode)
        {
            DateTime dbef = DateTime.Now;

            if (searchPattern != defaultSearchPattern)
                searchPattern = STAR + searchPattern + STAR;
            //vanityLevelId = "-2";
            //searchPattern = "*.*";
            var vanityLevelObj = GetVanityLevel(Convert.ToInt32(vanityLevelId));
            responseCode = 0;
            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
            if (vanityLevelObj != null)
            {
                DateTime dBef = DateTime.Now;
                collectionData[] numberCollection = NumberBookingAPIs.GetAvailableNumbers(searchPattern, MaximumNumberToDisplay, vanityLevelId, out responseCode);
                if (numberCollection != null && numberCollection[0].key == Response_Code)
                {
                    if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                    {
                        AvailableNumberList = convertToList(numberCollection[2].values, vanityLevelObj);
                    }
                }
                DateTime dafter = DateTime.Now;

            }
            return AvailableNumberList;
        }

        private List<AvailableNumbers> GetAvailableNumbersByVanityLevel_Nobill(string searchPattern, string vanityLevelId, out int responseCode)
        {
            DateTime dBef = DateTime.Now;
            collectionData[] numberCollection = NumberBookingAPIs.GetAvailableNumbers(searchPattern, MaximumNumberToDisplay, vanityLevelId, out responseCode);
            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
            if (numberCollection != null && numberCollection[0].key == Response_Code)
            {
                if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                {
                    AvailableNumberList = convertToList(numberCollection[2].values);
                }
            }
            DateTime dafter = DateTime.Now;

            return AvailableNumberList;

        }

        private List<AvailableNumbers> CalculateClosestNumbers(string searchPattern, NumberOfDigits numberOfDigits, Direction direction, VanityLevel vanityLevel , List<AvailableNumbers> Numbers ,out int responseCode)
        {

            #region ----------Params------------

            collectionData[] numberCollection = null;
            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
            string closestVanityLevel = ((int)vanityLevel).ToString();
            responseCode = 0;
            int removedDigites = Convert.ToInt32(ClosestNumbersRemovedDigites);
            var rng = new Random();
            var values = Enumerable.Range(0, 6).OrderBy(x => rng.Next()).ToArray();
            int[] NoOfIndexForRmove = new int[removedDigites];

            string tobereplaced = searchPattern.Substring(searchPattern.Length - 6, 6);  // msisdn
            StringBuilder sbTobeReplaced = new StringBuilder(tobereplaced.ToString());


            #endregion ----------Params------------

            #region ----------Criteria-1------------


            if (numberOfDigits == NumberOfDigits.FourDigits && direction != Direction.Random)
            {
            
                switch (direction)
                {
                    case Direction.First:     //XXXX..
                        sbTobeReplaced[4] = '.';
                        sbTobeReplaced[5] = '.';
                        break;
                    case Direction.Middle:     //.XXXX.
                        sbTobeReplaced[0] = '.';
                        sbTobeReplaced[5] = '.';
                        break;
                    case Direction.Last:      //..XXXX
                        sbTobeReplaced[0] = '.';
                        sbTobeReplaced[1] = '.';
                        break;
                    default:
                        break;
                }                                   
            }
            #endregion ----------Criteria-1------------

            #region ----------Criteria-2------------

             if (numberOfDigits == NumberOfDigits.ThreeDigits)
            {
                if (direction == Direction.First) // left  XXX...
                {
                    sbTobeReplaced[3] = '.';
                    sbTobeReplaced[4] = '.';
                    sbTobeReplaced[5] = '.';
                }
                else if (direction == Direction.Last) // right   ...XXX
                {
                   sbTobeReplaced[0] = '.';
                    sbTobeReplaced[1] = '.';
                    sbTobeReplaced[2] = '.';
                }
            }

            #endregion ----------Criteria-2------------

            #region ----------Criteria-3------------
             if(direction == Direction.Random)      
            {
                for (int i = 0; i < NoOfIndexForRmove.Length; i++)
                {
                    sbTobeReplaced[values[i]] = '.';
                }
            }
            #endregion ----------Criteria-3------------

            tobereplaced = sbTobeReplaced.ToString();

            searchPattern = searchPattern.Substring(0, searchPattern.Length - 6) + tobereplaced;
            numberCollection = NumberBookingAPIs.GetAvailableNumbers(searchPattern, MaximumNumberToDisplay, closestVanityLevel, out responseCode);
            if (numberCollection != null && numberCollection[0].key == Response_Code)
            {
                if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                {
                    AvailableNumberList = (convertToList(numberCollection[2].values)).Where(x => !Numbers.Select(z => z.phoneNumber).Contains(x.phoneNumber)).ToList(); //.Where(x => !Numbers.Contains(x)).ToList();
                    //List<AvailableNumbers> avn = Numbers.Where(x=>!AvailableNumberList.Contains(x)).ToList();

                    foreach (var item in AvailableNumberList)
                    {
                        if (Numbers.Count < Convert.ToInt32(MaximumNumberToDisplay)) //&& !Numbers.Select(x=>x.phoneNumber).Contains(item.phoneNumber))
                        {
                            Numbers.Add(item);
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }
            return Numbers;
        }

        public List<AvailableNumbers> getClosestNumbers(string searchPattern, bool fullSearch, out int responseCode, VanityLevel vanityLevel)
        {
            List<AvailableNumbers> AvailableNumbersList = new List<AvailableNumbers>();
            AvailableNumbersList = CalculateClosestNumbers(searchPattern, NumberOfDigits.FourDigits, Direction.First, vanityLevel, AvailableNumbersList, out responseCode);

            if (AvailableNumbersList.Count < Convert.ToInt32(MaximumNumberToDisplay))
            {
                AvailableNumbersList = CalculateClosestNumbers(searchPattern, NumberOfDigits.FourDigits, Direction.Middle, vanityLevel,AvailableNumbersList, out responseCode);
                if (AvailableNumbersList.Count < Convert.ToInt32(MaximumNumberToDisplay))
                {
                    AvailableNumbersList = CalculateClosestNumbers(searchPattern, NumberOfDigits.FourDigits, Direction.Last, vanityLevel,AvailableNumbersList, out responseCode);
                    if (AvailableNumbersList.Count < Convert.ToInt32(MaximumNumberToDisplay)) 
                    {
                        AvailableNumbersList = CalculateClosestNumbers(searchPattern, NumberOfDigits.ThreeDigits, Direction.First, vanityLevel,AvailableNumbersList, out responseCode);
                        if (AvailableNumbersList.Count < Convert.ToInt32(MaximumNumberToDisplay))
                        {
                            AvailableNumbersList = CalculateClosestNumbers(searchPattern, NumberOfDigits.ThreeDigits, Direction.Last, vanityLevel,AvailableNumbersList, out responseCode);
                            if (AvailableNumbersList.Count < Convert.ToInt32(MaximumNumberToDisplay))
                            {
                                AvailableNumbersList = CalculateClosestNumbers(searchPattern, NumberOfDigits.FourDigits, Direction.Random, vanityLevel,AvailableNumbersList, out responseCode);
                            }
                        }
                    }
                }
            }      
                return AvailableNumbersList;
        }

        public List<AvailableNumbers> getFeelingLuckyNumber()
        {
            int responseCode = 0;
            Random rnd = new Random();
            List<AvailableNumbers> LuckyList = new List<AvailableNumbers>();
            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();
            collectionData[] numberCollection = null;
            AvailableNumbers Lucky = new AvailableNumbers();
            using (WSCEntities db = new WSCEntities())
            {
                //var vanitylevel = from p in db.VanityLevels
                //                  select new { p.ID, p.Price, p.Description };

                // string[] VanityLevel = ConfigurationManager.AppSettings["VanityLevel"].Split(',');
                var VanityIDValues = from p in db.VanityLevels
                                     where p.IsActive == true
                                     orderby p.Id descending
                                     select p.VanityID;

                int[] _VanityLevelList = VanityIDValues.ToArray();

                int index = rnd.Next(_VanityLevelList.Length);
                int vanitylevelID = Convert.ToInt32(_VanityLevelList[index]);

                numberCollection = NumberBookingAPIs.GetAvailableNumbers(defaultSearchPattern, "1", vanitylevelID.ToString(), out responseCode);
                if (numberCollection != null && numberCollection[0].key == Response_Code)
                {
                    if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                    {
                        AvailableNumberList = convertToList(numberCollection[2].values);
                    }
                }

            }

            if (AvailableNumberList != null && AvailableNumberList.Count > 0)
            {
                //AvailableNumberList = convertToList(numberCollection[2].values);
                Lucky.phoneNumber = AvailableNumberList[0].phoneNumber;
                Lucky.vanityLevel = AvailableNumberList[0].vanityLevel;
                Lucky.price = AvailableNumberList[0].price;
                Lucky.ExpectedSubscriptionType = AvailableNumberList[0].ExpectedSubscriptionType;
                Lucky.DeliveryFees = "0";
                LuckyList.Add(Lucky);
                // int rndNo = rnd.Next(AvailableNumberList.Count);
                // AvailableNumbers number = new AvailableNumbers();
                // number.phoneNumber = AvailableNumberList[rndNo].phoneNumber;
                //number.vanityLevel = AvailableNumberList[rndNo].vanityLevel;
                // number.price = AvailableNumberList[rndNo].price;
                // LuckyList.Add(number);
            }

            return LuckyList;
        }

        public List<LookUpObject> getLooKups(string lang)
        {
            DateTime dBef = DateTime.Now;
            List<LookUpObject> objectLsit = new List<LookUpObject>();
            LookUpObject lookUpObject = new LookUpObject();
            using (WSCEntities context = new WSCEntities())
            {
                var cityLookUps = context.City.OrderBy(n => n.EnglishDescription).ToList();
                var nationalityLookUps = context.Nationality.OrderBy(n => n.Id).ToList();
                var salutationLookUps = context.Salutation.OrderBy(n => n.EnglishDescription).ToList();
                var IDTypeLookUps = context.IDType.OrderBy(n => n.EnglishDescription).ToList();
                var ProvinceLookUps = context.Province.OrderBy(n => n.Id).ToList();

                if (lang.ToLower().Equals("ar"))
                {
                    cityLookUps = cityLookUps.OrderBy(n => n.ArabicDescription).ToList();
                    nationalityLookUps = nationalityLookUps.OrderBy(n => n.ArabicDescription).ToList();
                    MoveToTop(nationalityLookUps, 101);
                    salutationLookUps = salutationLookUps.OrderBy(n => n.ArabicDescription).ToList();
                    IDTypeLookUps = IDTypeLookUps.OrderBy(n => n.ArabicDescription).ToList();
                    ProvinceLookUps = ProvinceLookUps.OrderBy(n => n.Id).ToList();
                }

                lookUpObject = new LookUpObject();
                lookUpObject.lookupType = LookUpType.nationality.ToString();
                LooKUps LooKUp = null;
                List<LooKUps> lookUpsList = new List<LooKUps>();
                nationalityLookUps.ForEach(items =>
                {
                    LooKUp = new LooKUps { Text = lang.ToLower().Equals("ar") ? items.ArabicDescription : items.EnglishDescription, Value = items.Key };
                    lookUpsList.Add(LooKUp);
                });
                lookUpObject.lookup = lookUpsList;
                objectLsit.Add(lookUpObject);

                //Province
                lookUpsList = new List<LooKUps>();
                lookUpObject = new LookUpObject();
                lookUpObject.lookupType = LookUpType.Province.ToString();
                ProvinceLookUps.ForEach(items =>
                {
                    LooKUp = new LooKUps { Text = lang.ToLower().Equals("ar") ? items.ArabicDescription : items.EnglishDescription, Value = Convert.ToString(items.Id) };
                    lookUpsList.Add(LooKUp);
                });
                lookUpObject.lookup = lookUpsList;

                objectLsit.Add(lookUpObject);

                lookUpsList = new List<LooKUps>();
                lookUpObject = new LookUpObject();
                lookUpObject.lookupType = LookUpType.city.ToString();
                cityLookUps.ForEach(items =>
                {
                    LooKUp = new LooKUps { Text = lang.ToLower().Equals("ar") ? items.ArabicDescription : items.EnglishDescription, Value = Convert.ToString(items.Id) };
                    lookUpsList.Add(LooKUp);
                });
                lookUpObject.lookup = lookUpsList;

                objectLsit.Add(lookUpObject);

                lookUpsList = new List<LooKUps>();
                lookUpObject = new LookUpObject();
                lookUpObject.lookupType = LookUpType.salutation.ToString();
                salutationLookUps.ForEach(items =>
                {
                    LooKUp = new LooKUps { Text = lang.ToLower().Equals("ar") ? items.ArabicDescription : items.EnglishDescription, Value = Convert.ToString(items.Id) };

                    lookUpsList.Add(LooKUp);
                });
                lookUpObject.lookup = lookUpsList;

                objectLsit.Add(lookUpObject);

                lookUpsList = new List<LooKUps>();
                lookUpObject = new LookUpObject();
                lookUpObject.lookupType = LookUpType.IDType.ToString();
                IDTypeLookUps.ForEach(items =>
                {
                    LooKUp = new LooKUps { Text = lang.ToLower().Equals("ar") ? items.ArabicDescription : items.EnglishDescription, Value = Convert.ToString(items.Id) };
                    lookUpsList.Add(LooKUp);
                });
                lookUpObject.lookup = lookUpsList;

                objectLsit.Add(lookUpObject);
            }
            DateTime dafter = DateTime.Now;

            return objectLsit;
        }

        public string getNumberPriceByBookedNumberVanityLevelId(int vanityLevelId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                //VanityLevels vanitylevels = db.VanityLevels.FirstOrDefault(p => p.VanityID == vanityLevelId);
                VanityLevels vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == vanityLevelId);
                if (vanitylevels != null)
                    return vanitylevels.Price.ToString();
                else
                    return "";
            }
        }

        public string getNumberPrice(string vanityLevel)
        {
            using (WSCEntities db = new WSCEntities())
            {
                //VanityLevels vanitylevels = db.VanityLevels.FirstOrDefault(p => p.VanitLevel.ToLower() == vanityLevel.ToLower());
                VanityLevels vanitylevels = db.VanityLevels.OrderByDescending(a => a.Id).FirstOrDefault(p => p.VanitLevel.ToLower() == vanityLevel.ToLower() && p.IsActive == true);
                if (vanitylevels != null)
                    return vanitylevels.Price.ToString();
                else
                    return "";
            }
        }

        public string[] getExpectedSubscriptionType(string vanityLevel)
        {
            using (WSCEntities db = new WSCEntities())
            {
                //VanityLevels vanitylevels = db.VanityLevels.FirstOrDefault(p => p.VanitLevel.ToLower() == vanityLevel.ToLower());
                VanityLevels vanitylevels = db.VanityLevels.OrderByDescending(a => a.Id).FirstOrDefault(p => p.VanitLevel.ToLower() == vanityLevel.ToLower() && p.IsActive == true);
                if (vanitylevels != null)
                    return vanitylevels.ExpectedSubscriptionType.Split(',').Select(p => p.Trim()).ToArray();
                else
                    return null;
            }
        }

        public ReservationInfo GetReservedNumber(string idNumber, idType idType, string bookingCode, string DealerCode, out ExtendedService.DealerHasRightResponse DealerResponse)
        {
            //ReservationInfo info = new ReservationInfo();
            //return info;
            // OMSResult = -1;
            DealerResponse = ExtendedService.DealerHasRightResponse.Error;
            ReservationInfo info = null;
            using (WSCEntities context = new WSCEntities())
            {
                Booked_Numbers numbers = context.Booked_Numbers.FirstOrDefault(x => x.IDNumber == idNumber && x.IDType == (int)idType && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.CommitedWaitingPayment) && x.NumberBookingCode == bookingCode && x.BookingStatus == 0);

                if (numbers != null)
                {
                    //VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.VanityID == numbers.VanityLevelId);
                    VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.Id == numbers.VanityLevelId);
                    bool IsPaidValue = false;

                    //if (numbers.VanityLevelId != (int)VanityLevel.Free)
                    //{
                    IsPaidValue = true;
                    if (vanityLevelObject.Price > 0)//.VanityID != (int)VanityLevel.Free)
                    {
                        //PaymentTransactions PaymentTransactionsObj = context.PaymentTransactions.FirstOrDefault(p => p.BookingCode == numbers.NumberBookingCode);
                        PaymentTransactions PaymentTransactionsObj = context.PaymentTransactions.FirstOrDefault(p => p.ID == numbers.PaymentTransactionId);
                        IsPaidValue = (PaymentTransactionsObj != null && PaymentTransactionsObj.StatusID == (int)PaymentStatus.PaymentConfirmed);
                    }


                    if (!IsPaidValue && bool.Parse(ENABLE_Check_DealerCode.ToLower()))
                    {
                        if (string.IsNullOrEmpty(DealerCode))
                        {
                            DealerResponse = ExtendedService.DealerHasRightResponse.DealerNotFound;
                            info = null;
                            return info;
                        }
                        using (ExtendedService.ExtendedServiceClient Service = new ExtendedService.ExtendedServiceClient())
                        {
                            DealerResponse = Service.IsDealerHasRight(DealerCode, ExtendedService.Rights.ProcessPayLaterVanity);
                        }
                        if (DealerResponse == ExtendedService.DealerHasRightResponse.No || DealerResponse == ExtendedService.DealerHasRightResponse.DealerNotFound)
                        {
                            info = null;
                            return info;
                        }
                    }

                    string[] CRMDiscountPlanArray = vanityLevelObject.CRMDiscountPlanID.Split(',').Select(p => p.Trim()).ToArray();
                    string[] ExpectedSubscriptionTypeArray = vanityLevelObject.ExpectedSubscriptionType.ToLower().Split(',').Select(p => p.Trim()).ToArray();

                    string SubscriptionType = string.Empty;
                    if (string.IsNullOrEmpty(numbers.ExpectedSubscriptionType))
                    {
                        SubscriptionType = ExpectedSubscriptionTypeArray[0];
                    }
                    else
                    {
                        SubscriptionType = numbers.ExpectedSubscriptionType;
                    }
                    string CRMDiscountPlanID = CRMDiscountPlanArray[Array.IndexOf(ExpectedSubscriptionTypeArray, SubscriptionType.ToLower().Trim())];

                    List<AvailableSubscription> AvailableSubscription = new List<DataContracts.AvailableSubscription>();

                    for (int i = 0; i < ExpectedSubscriptionTypeArray.Length;i++ )
                    {
                        var availableSubscription = new AvailableSubscription { SubscriptionType = string.IsNullOrEmpty(ExpectedSubscriptionTypeArray[i]) ? string.Empty : ExpectedSubscriptionTypeArray[i], CRMDiscountPlan = string.IsNullOrEmpty(CRMDiscountPlanArray[i]) ? string.Empty : CRMDiscountPlanArray[i] };
                        if (availableSubscription.CRMDiscountPlan.ToLower() == "null")
                            availableSubscription.CRMDiscountPlan = null;

                        AvailableSubscription.Add(availableSubscription);
                    }
                    //for (int i = 0; i < CRMDiscountPlanArray.Length; i++)
                    //{
                    //    AvailableSubscription[i].CRMDiscountPlan = CRMDiscountPlanArray[i];
                    //}


                    info = new ReservationInfo
                    {
                        ExpiryDate = Convert.ToDateTime(numbers.BookingExpiryDate),
                        IsPaid = IsPaidValue,
                        MSISDN = numbers.BookedNumber,
                        reservationCode = numbers.NumberBookingCode,
                        ReservationDate = Convert.ToDateTime(numbers.ReservationTime),
                        Price = vanityLevelObject.Price.ToString(),
                        CommitmentPeriod = vanityLevelObject.CommitmentPeriod,
                        Discount = vanityLevelObject.Discount.ToString(),
                        Description = vanityLevelObject.Description,
                        CRMDiscountPlanID = CRMDiscountPlanID,
                        VanitLevel = vanityLevelObject.VanitLevel,
                        ExpectedSubscriptionType = SubscriptionType.ToLower(),
                        AvailableSubscription = AvailableSubscription
                    };
                }
                return info;
            }
        }

        public ReservationByBookingCode GetReservedNumberByBookingCode(string bookingCode)
        {
            ReservationByBookingCode ReservationByBookingCodeObj = null;
            using (WSCEntities context = new WSCEntities())
            {
                Booked_Numbers numbers = context.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == bookingCode && x.BookingStatus == 0 && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.CommitedWaitingPayment));

                if (numbers != null)
                {
                    //VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.VanityID == numbers.VanityLevelId);
                    VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.Id == numbers.VanityLevelId);

                    bool IsPaidValue = false;

                    //if (numbers.VanityLevelId != (int)VanityLevel.Free)
                    //{
                    if (vanityLevelObject.Price > 0)//.VanityID != (int)VanityLevel.Free)
                    {
                        //PaymentTransactions PaymentTransactionsObj = context.PaymentTransactions.FirstOrDefault(p => p.BookingCode == numbers.NumberBookingCode);
                        PaymentTransactions PaymentTransactionsObj = context.PaymentTransactions.FirstOrDefault(p => p.ID == numbers.PaymentTransactionId);
                        if (PaymentTransactionsObj != null)
                        {
                            if (PaymentTransactionsObj.StatusID == (int)PaymentStatus.PaymentConfirmed)
                            {
                                IsPaidValue = true;
                            }
                        }
                        else
                        {
                            IsPaidValue = false;
                        }
                    }
                    else
                    {
                        IsPaidValue = true;
                    }

                    if (numbers != null)
                    {

                        int index = 0;

                        // string CRMDiscountPlanID = (vanityLevelObject.CRMDiscountPlanID.Split(',').Select(p => p.Trim()).ToArray())[Array.IndexOf((vanityLevelObject.ExpectedSubscriptionType.ToLower().Split(',').Select(p => p.Trim()).ToArray()), numbers.ExpectedSubscriptionType.ToLower().Trim())];


                        string[] CRMDiscountPlanArray = vanityLevelObject.CRMDiscountPlanID.Split(',').Select(p => p.Trim()).ToArray();
                        string[] ExpectedSubscriptionTypeArray = vanityLevelObject.ExpectedSubscriptionType.ToLower().Split(',').Select(p => p.Trim()).ToArray();

                        string SubscriptionType = string.Empty;
                        if (string.IsNullOrEmpty(numbers.ExpectedSubscriptionType))
                        {
                            SubscriptionType = ExpectedSubscriptionTypeArray[0];
                        }
                        else
                        {
                            SubscriptionType = numbers.ExpectedSubscriptionType;
                        }
                        string CRMDiscountPlanID = CRMDiscountPlanArray[Array.IndexOf(ExpectedSubscriptionTypeArray, SubscriptionType.ToLower().Trim())];



                        if (string.IsNullOrEmpty(CRMDiscountPlanID))
                        {
                            CRMDiscountPlanID = (vanityLevelObject.CRMDiscountPlanID.Split(',').Select(p => p.Trim()).ToArray())[index];
                        }

                        ReservationByBookingCodeObj = new ReservationByBookingCode
                        {
                            idNumber = numbers.IDNumber.ToString(),
                            idType = numbers.IDType.ToString(),
                            ExpiryDate = Convert.ToDateTime(numbers.BookingExpiryDate),
                            IsPaid = IsPaidValue,
                            MSISDN = numbers.BookedNumber,
                            reservationCode = numbers.NumberBookingCode,
                            ReservationDate = Convert.ToDateTime(numbers.ReservationTime),
                            Price = vanityLevelObject.Price.ToString(),
                            CommitmentPeriod = vanityLevelObject.CommitmentPeriod,
                            Discount = vanityLevelObject.Discount.ToString(),
                            Description = vanityLevelObject.Description,
                            CRMDiscountPlanID = CRMDiscountPlanID,
                            VanitLevel = vanityLevelObject.VanitLevel,
                            ExpectedSubscriptionType = SubscriptionType
                        };
                    }
                }
            }
            return ReservationByBookingCodeObj;
        }

        public ReservationByBookedNumberID GetReservedNumberByBookedNumberID(int bookedNumberID)
        {
            ReservationByBookedNumberID ReservationByBookingCodeObj = null;
            using (WSCEntities context = new WSCEntities())
            {
                Booked_Numbers numbers = context.Booked_Numbers.FirstOrDefault(x => x.ID == bookedNumberID);

                if (numbers != null)
                {


                    VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.Id == numbers.VanityLevelId);
                    string[] CRMDiscountPlanArray = vanityLevelObject.CRMDiscountPlanID.Split(',').Select(p => p.Trim()).ToArray();
                    string[] ExpectedSubscriptionTypeArray = vanityLevelObject.ExpectedSubscriptionType.ToLower().Split(',').Select(p => p.Trim()).ToArray();
                    string SubscriptionType = string.Empty;
                    if (string.IsNullOrEmpty(numbers.ExpectedSubscriptionType))
                    {
                        SubscriptionType = ExpectedSubscriptionTypeArray[0];
                    }
                    else
                    {
                        SubscriptionType = numbers.ExpectedSubscriptionType;
                    }


                    ReservationByBookingCodeObj = new ReservationByBookedNumberID
                    {
                        UserBookedNumberId = numbers.ID,
                        BookedNumber = numbers.BookedNumber,
                        Salutation = numbers.Salutation,
                        Name = numbers.Name,
                        IDNumber = numbers.IDNumber,
                        IDType = numbers.IDType,
                        CurrentMSISDN = numbers.CurrentMSISDN,
                        Email = numbers.Email,
                        Aaddress = numbers.Address,
                        City = numbers.City,
                        ReservationStatus = numbers.ReservationStatus,
                        ReservationTime = numbers.ReservationTime,
                        BookingStatus = numbers.BookingStatus,
                        NumberBookingCode = numbers.NumberBookingCode,
                        VanityLevelId = numbers.VanityLevelId,
                        BookingExpiryDate = numbers.BookingExpiryDate,
                        Language = numbers.Language,
                        ExtendReservationTime = numbers.ExtendReservationTime,
                        CommitReservationTime = numbers.CommitReservationTime,
                        Nationality = numbers.Nationality,
                        Province = numbers.Province,
                        UserIP = numbers.UserIP,
                        PaymentTransactionId = numbers.PaymentTransactionId,
                        CancelReservationTime = numbers.CancelReservationTime,
                        RedemptionTime = numbers.RedemptionTime,
                        CancellationUser = numbers.CancellationUser,
                        CancellationReason = numbers.CancellationReason,
                        RedeemBy = numbers.RedeemBy,
                        RedemptionChannel = numbers.RedemptionChannel,
                        TerminationTime = numbers.TerminationTime,
                        ExpectedSubscriptionType = SubscriptionType.ToLower()

                    };
                }
            }
            return ReservationByBookingCodeObj;
        }

        #region Method :: GetAllFlowTransactionses

        public List<WorkFlowTransactions> GetAllFlowTransactionses(int numberofrecord = 50)
        {
            using (var db = new WSCEntities())
            {
                return db.WorkFlow_Transactions.Where(x => !x.IsSent).Select(x => new WorkFlowTransactions { Id = x.ID, BookedNumberId = x.Booked_Number_Id, IsSent = x.IsSent }).Take(numberofrecord).ToList();
            }
        }
        #endregion

        #region Method :: UpdateWorkFlowTransactionsesStatus
        public bool UpdateWorkFlowTransactionsesStatus(int recordid, bool status)
        {
            using (var db = new WSCEntities())
            {
                //var workflowTransaction = db.WorkFlow_Transactions.FirstOrDefault(x => x.ID == recordid);
                //if (workflowTransaction != null)
                //{
                //    workflowTransaction.IsSent = status;
                //    workflowTransaction.UpdateDate = DateTime.Now;
                //}
                //db.SaveChanges();
                //return true;
                ////////////////////////////////////////////////////////
                bool IsUpdateStatus = false;
                var sqlParamIDParam = new SqlParameter("@ID", recordid);
                sqlParamIDParam.Direction = ParameterDirection.Input;
                var sqlResultParam = new SqlParameter("@Result", SqlDbType.Bit);
                sqlResultParam.Direction = ParameterDirection.Output;
                db.Database.ExecuteSqlCommand("SP_IsSendStatus @ID, @Result out", sqlParamIDParam, sqlResultParam);
                IsUpdateStatus = (bool)sqlResultParam.Value;
                return IsUpdateStatus;
            }
            return false;
        }
        #endregion

        #region ============= Method :: GetReservedNumbers =============
        public List<ReservationInfo> GetReservedNumbers(string idNumber, idType idType)
        {
            ReservationInfo info = new ReservationInfo();
            List<ReservationInfo> list = new List<ReservationInfo>();
            using (WSCEntities context = new WSCEntities())
            {
                List<Booked_Numbers> numbers = context.Booked_Numbers.Where(x => x.IDNumber == idNumber && x.IDType == (int)idType && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.CommitedWaitingPayment) && x.BookingStatus == 0).ToList();

                foreach (Booked_Numbers number in numbers)
                {
                    //VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.VanityID == number.VanityLevelId);
                    VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.Id == number.VanityLevelId);

                    bool IsPaidValue = false;

                    //if (number.VanityLevelId != (int)VanityLevel.Free)
                    //{
                    if (vanityLevelObject.Price > 0)//.VanityID != (int)VanityLevel.Free)
                    {

                        //PaymentTransactions PaymentTransactionsObj = context.PaymentTransactions.FirstOrDefault(p => p.BookingCode == number.NumberBookingCode);
                        PaymentTransactions PaymentTransactionsObj = context.PaymentTransactions.FirstOrDefault(p => p.ID == number.PaymentTransactionId);
                        if (PaymentTransactionsObj != null)
                        {
                            if (PaymentTransactionsObj.StatusID == (int)PaymentStatus.PaymentConfirmed)
                            {
                                IsPaidValue = true;
                            }
                        }
                        else
                        {
                            IsPaidValue = false;
                        }
                    }
                    else
                    {
                        IsPaidValue = true;
                    }

                    string[] CRMDiscountPlanArray = vanityLevelObject.CRMDiscountPlanID.Split(',').Select(p => p.Trim()).ToArray();
                    string[] ExpectedSubscriptionTypeArray = vanityLevelObject.ExpectedSubscriptionType.ToLower().Split(',').Select(p => p.Trim()).ToArray();

                    string SubscriptionType = string.Empty;
                    if (string.IsNullOrEmpty(number.ExpectedSubscriptionType))
                    {
                        SubscriptionType = ExpectedSubscriptionTypeArray[0];
                    }
                    else
                    {
                        SubscriptionType = number.ExpectedSubscriptionType;
                    }
                    string CRMDiscountPlanID = CRMDiscountPlanArray[Array.IndexOf(ExpectedSubscriptionTypeArray, SubscriptionType.ToLower().Trim())];


                    info = new ReservationInfo
                    {
                        ExpiryDate = Convert.ToDateTime(number.BookingExpiryDate),
                        IsPaid = IsPaidValue,
                        MSISDN = number.BookedNumber,
                        reservationCode = number.NumberBookingCode,
                        ReservationDate = Convert.ToDateTime(number.ReservationTime),
                        Price = vanityLevelObject.Price.ToString(),
                        CommitmentPeriod = vanityLevelObject.CommitmentPeriod,
                        Discount = vanityLevelObject.Discount.ToString(),
                        Description = vanityLevelObject.Description,
                        CRMDiscountPlanID = CRMDiscountPlanID,
                        VanitLevel = vanityLevelObject.VanitLevel,
                        ExpectedSubscriptionType = SubscriptionType.ToLower()
                    };
                    list.Add(info);
                }
                return list;
            }
        }
        #endregion

        public List<VanityLevels> GetAllVanityLevel()
        {
            using (WSCEntities db = new WSCEntities())
            {
                //var vanitLevel = db.VanityLevels.ToList();
                var vanitLevel = db.VanityLevels.Where(v => v.IsActive == true).ToList();

                return vanitLevel;
            }
        }

        public VanityLevels GetVanityLevel(int vanityLevel)
        {
            using (WSCEntities db = new WSCEntities())
            {
                //var vanitLevel = db.VanityLevels.Where(x => x.VanityID == vanityLevel).FirstOrDefault();
                var vanitLevel = db.VanityLevels.OrderByDescending(a => a.Id).Where(x => x.VanityID == vanityLevel && x.IsActive == true).FirstOrDefault();

                return vanitLevel;
            }
        }

        public List<VanityLevels> GetAllVanityLevels()
        {
            using (WSCEntities db = new WSCEntities())
            {
                var vanitLevels = db.VanityLevels.ToList();

                return vanitLevels;
            }
        }

        public VanityLevels GetVanityLevel(string vanityLevel)
        {
            using (WSCEntities db = new WSCEntities())
            {

                //var vanitLevel = db.VanityLevels.Where(x => x.VanitLevel.ToLower() == vanityLevel.ToLower()).FirstOrDefault();
                var vanitLevel = db.VanityLevels.Where(x => x.VanitLevel.ToLower() == vanityLevel.ToLower() && x.IsActive == true).OrderByDescending(a => a.Id).FirstOrDefault();
                return vanitLevel;
            }
        }

        public bool initialReservation(string MSISDN, string vanityLevel, out string bookingCode, out int responseCode)
        {

            string MSISDN_returnFromNobill = "0" + MSISDN;
            if (!MSISDN.StartsWith(COUNTRY_CODE))
                MSISDN = COUNTRY_CODE + MSISDN;
            //bool result = false;
            bookingCode = string.Empty;

            string UserIP = HttpContext.Current.Items["UserIP"].ToString();
            string[] UserIpWhiteList = new string[] { }; ;
            if (!string.IsNullOrEmpty(UserIpWhiteList_Reservation))
            {
                UserIpWhiteList = UserIpWhiteList_Reservation.Split(',').Select(s => s.Trim()).ToArray();
            }

            bool IsUserIpInWhitelist = false;
            for (int i = 0; i < UserIpWhiteList.Count(); i++)
            {
                if (UserIpWhiteList[i] == UserIP.Trim())
                {
                    IsUserIpInWhitelist = true;
                    break;
                }
            }
            if (IsUserIpInWhitelist == false)
            {
                bool reachMaxRes = false;
                reachMaxRes = IsUserIPReachedMaxReservations(UserIP);
                if (reachMaxRes)
                {
                    responseCode = 6;
                    return false;
                }
            }

            collectionData[] numberCollection = NumberBookingAPIs.GetAvailableNumbers(MSISDN, "1", DefultAllVanityLevels, out responseCode);
            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();

            if (numberCollection != null && numberCollection[0].key == Response_Code)
            {
                if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                {
                    AvailableNumberList = convertToList(numberCollection[2].values);
                }
            }

            if (AvailableNumberList.Count > 0 && AvailableNumberList.FirstOrDefault().phoneNumber == MSISDN_returnFromNobill)
            {
                var vanityLevelObj = GetVanityLevel(AvailableNumberList.FirstOrDefault().vanityLevel);
                if (vanityLevelObj != null)
                {
                    bookingCode = BookingCodeGenerator.GetBookingCode(MSISDN.Substring(MSISDN.Length - 7, 7));

                    using (WSCEntities db = new WSCEntities())
                    {
                        if (((!db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN)) ||
                            (!db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID && x.ReservationStatus != refunded && x.ReservationStatus != Termination)))
                                )
                            //handle payments not confirmed
                            && !db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && (x.ReservationStatus == autCancelResID) && x.PaymentTransactionId != null && x.PaymentTransactions.StatusID == (int)PaymentStatus.WaitingPINVerification))
                        {
                            responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, MSISDN, MSISDN);
                            if (responseCode == 0)
                            {
                                try
                                {
                                    //get vanity levels
                                    //VanityLevels vanitylevels = db.VanityLevels.FirstOrDefault(p => p.VanityID == vanityLevelObj.VanityID);
                                    string initialPeriod = vanityLevelObj.InitialPeriod;

                                    //Interval interval = new Interval();
                                    //interval.Intervalfun(initialPeriod);
                                    //initialMonths = interval.Months;
                                    //initialDays = interval.Days;
                                    //initialHours = interval.Hours;
                                    //initialMinutes = interval.Minutes;
                                    DateTime InitialexpiryDate = Intervalfun(initialPeriod);
                                    /////////
                                    Booked_Numbers booked_numbers = new Booked_Numbers();
                                    booked_numbers.BookedNumber = MSISDN;
                                    booked_numbers.ReservationTime = DateTime.Now;
                                    booked_numbers.ReservationStatus = (int)ReservationType.initial;
                                    booked_numbers.BookingStatus = 0;
                                    //  booked_numbers.VanityLevelId = vanityLevelObj.VanityID;
                                    booked_numbers.VanityLevelId = vanityLevelObj.Id;//vanityLevelObj.VanityID;
                                    booked_numbers.BookingExpiryDate = InitialexpiryDate;
                                    booked_numbers.NumberBookingCode = bookingCode;
                                    booked_numbers.UserIP = UserIP;
                                    db.Booked_Numbers.Add(booked_numbers);
                                    db.SaveChanges();

                                    //ResetAvailableNumbersLists();
                                    return true;
                                }
                                catch (Exception ex)
                                {
                                    responseCode = NumberBookingAPIs.UnReserveNumber(MSISDN, MSISDN);
                                    return false;
                                }
                            }
                            else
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
                    }

                }
                else
                {
                    responseCode = 5;
                    return false;
                }
            }
            else
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.initial || x.ReservationStatus == (int)ReservationType.extend)))
                    {
                        responseCode = 3;
                        return false;
                    }
                    else if (db.Booked_Numbers.Any(x => x.BookedNumber == MSISDN && (x.ReservationStatus == (int)ReservationType.commit)))
                    {
                        responseCode = 2;
                        return false;
                    }
                    else
                    {
                        responseCode = 4;
                        return false;
                    }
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
        public int Intervalfun_GetDays(string resarvationPeriod)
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
            int ExpiryPeriod = MonthS > 0 ? ((MonthS * 30) + DayS) : DayS;

            return ExpiryPeriod;
        }


        public bool isNumberAvailable(string searchPattern, out VanityLevel vanityLevel, out int responseCode)
        {

            Stopwatch sw = new Stopwatch();
            sw.Start();

            collectionData[] numberCollection = NumberBookingAPIs.GetAvailableNumbers(searchPattern, "1", DefultAllVanityLevels, out responseCode);
            sw.Stop();


            List<AvailableNumbers> AvailableNumberList = new List<AvailableNumbers>();


            if (numberCollection != null && numberCollection[0].key == Response_Code)
            {
                if (Convert.ToInt32(numberCollection[0].values[0]) == 0)
                {
                    AvailableNumberList = convertToList(numberCollection[2].values);
                }
            }
            if (AvailableNumberList.Count > 0)
            {
                if (AvailableNumberList.Count > 1)
                {
                    vanityLevel = (VanityLevel)Enum.Parse(typeof(VanityLevel), AvailableNumberList[0].vanityLevel, true);
                }
                else
                {
                    vanityLevel = (VanityLevel)Enum.Parse(typeof(VanityLevel), AvailableNumberList.FirstOrDefault().vanityLevel, true);
                }
                return true;
            }
            else
            {
                vanityLevel = VanityLevel.Free;
                return false;
            }
        }

        public bool IsUniqueNumber(string searchPattern, out string sVanityLevel, out int responseCode)
        {
            //AvailableNumbers availableNumber = new AvailableNumbers();
            UniqueNumber availableNumber = null;
            bool resulte = false;
            using (WSCEntities db = new WSCEntities())
            {
                availableNumber = db.UniqueNumber.Where(x => x.Number.Equals(searchPattern)).FirstOrDefault();
            }
            if (availableNumber != null)
            {
                sVanityLevel = availableNumber.VanityLevelId.ToString();
                responseCode = 16;
                resulte = true;
            }
            else
            {
                responseCode = 85;
                sVanityLevel = string.Empty;
            }
            return resulte;
        }

        private bool IsUserIPReachedMaxReservations(string UserIP)
        {
            bool result = false;
            int todayYear = DateTime.Today.Year;
            int todayMounth = DateTime.Today.Month;
            int todayDay = DateTime.Today.Day;



            using (WSCEntities db = new WSCEntities())
            {
                result =
                    (db.Booked_Numbers.Count(
                        x => x.UserIP == UserIP && (x.CommitReservationTime.Value.Year == todayYear && x.CommitReservationTime.Value.Month == todayMounth && x.CommitReservationTime.Value.Day == todayDay) && (x.ReservationStatus == (int)ReservationType.commit || x.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)) >=
                     Convert.ToInt32(MAXIMUM_ALLOWED_RESERVE_NUMBERS));
            }
            return result;
        }

        private void MoveToTop(List<Nationality> nationalityLookUps, int index)
        {
            var nationalityKSAIndex = nationalityLookUps.FindIndex(nl => nl.Id == 101);
            var nationalityKSAItem = nationalityLookUps[nationalityKSAIndex];
            nationalityLookUps.RemoveAt(nationalityKSAIndex);
            nationalityLookUps.Insert(0, nationalityKSAItem);
        }
        #region ========== Method :: bool :: PayForReservedNumber ==========

        public bool PayForReservedNumber(string bookingCode, string receiptNumber)
        {
            using (WSCEntities db = new WSCEntities())
            {
                bool result = false;
                Booked_Numbers bookedNumber =
                    db.Booked_Numbers.FirstOrDefault(
                        x =>
                            x.NumberBookingCode == bookingCode && x.ReservationStatus != (int)ReservationType.cancel &&
                            x.ReservationStatus != (int)ReservationType.autoCancel &&
                            x.ReservationStatus != (int)ReservationType.Return);
                if (bookedNumber != null && bookedNumber.PaymentTransactionId != null)
                {
                    PaymentTransactions paymentTransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == bookedNumber.PaymentTransactionId);
                    if (paymentTransaction != null)
                    {
                        bookedNumber.ReservationStatus = (int)ReservationType.commit;
                        paymentTransaction.StatusID = (int)PaymentStatus.PaymentConfirmed;
                        paymentTransaction.IsServiceDelivered = true;
                        paymentTransaction.CardALIAS = receiptNumber;
                        var vanityLevels = db.VanityLevels.FirstOrDefault(x => x.Id == bookedNumber.VanityLevelId);
                        if (vanityLevels != null) bookedNumber.BookingExpiryDate = Intervalfun(vanityLevels.CommitPeriod);
                        bookedNumber.ReservationStatus = (int)RechargServiceStatus.Confirmcharged;
                        db.SaveChanges();
                        result = true;
                    }

                }
                return result;
            }

        }
        #endregion
        public bool PayForReservedNumberAndUpdateRedemptionStatus(string bookingCode, string receiptNumber, string DealerCode, LP.WSC.DataContracts.RedemptionChannel Channel, out int responseCode)
        {
            responseCode = 0;
            using (WSCEntities db = new WSCEntities())
            {
                bool result = false;
                Booked_Numbers bookedNumber =
                    db.Booked_Numbers.FirstOrDefault(
                        x =>
                            x.NumberBookingCode == bookingCode && x.ReservationStatus != (int)ReservationType.cancel &&
                            x.ReservationStatus != (int)ReservationType.autoCancel &&
                            x.ReservationStatus != (int)ReservationType.Return);
                if (bookedNumber != null && bookedNumber.PaymentTransactionId != null)
                {
                    PaymentTransactions paymentTransaction = db.PaymentTransactions.FirstOrDefault(x => x.ID == bookedNumber.PaymentTransactionId);
                    if (paymentTransaction != null)
                    {
                        bookedNumber.BookingStatus = 1;
                        bookedNumber.RedemptionTime = DateTime.Now;
                        bookedNumber.RedeemBy = DealerCode;
                        bookedNumber.RedemptionChannel = (int)Channel;

                        bookedNumber.ReservationStatus = (int)ReservationType.commit;
                        paymentTransaction.StatusID = (int)PaymentStatus.PaymentConfirmed;
                        paymentTransaction.IsServiceDelivered = true;
                        paymentTransaction.CardALIAS = receiptNumber;
                        var vanityLevels = db.VanityLevels.FirstOrDefault(x => x.Id == bookedNumber.VanityLevelId);
                        if (vanityLevels != null) bookedNumber.BookingExpiryDate = Intervalfun(vanityLevels.CommitPeriod);
                        bookedNumber.ReservationStatus = (int)RechargServiceStatus.Confirmcharged;
                        db.SaveChanges();
                        result = true;
                    }

                }
                else
                {
                    responseCode = 1;//bookedNumber not exist or not commited
                    result = false;
                }
                return result;
            }

        }
        public bool replacePhoneNumber(string oldPhoneNumber, string newPhoneNumber, string bookingCode)
        {
            int result = 0;
            int reservationCode;
            if (!oldPhoneNumber.StartsWith(COUNTRY_CODE))
                oldPhoneNumber = COUNTRY_CODE + oldPhoneNumber;

            if (!newPhoneNumber.StartsWith(COUNTRY_CODE))
                newPhoneNumber = COUNTRY_CODE + newPhoneNumber;
            result = CommonAPIs.reservEvent(COUNTRY_CODE + oldPhoneNumber, Convert.ToInt32(changeNumberFee), out reservationCode);
            if (result != 0)
            {
                return false;
            }

            bool UnReservedresult = true;
            //UnReservedresult = NumberBookingAPIs.UnReserveNumber(oldPhoneNumber, newPhoneNumber);

            int responseCode = NumberBookingAPIs.UnReserveNumber(newPhoneNumber, newPhoneNumber);
            UnReservedresult = (responseCode == 0);
            int response;
            if (UnReservedresult)
            {
                result = CommonAPIs.ChargeReservedEvent(COUNTRY_CODE + oldPhoneNumber, reservationCode);
                if (result == 0)
                {
                    response = CommonAPIs.ReplacePhoneNumber(COUNTRY_CODE + oldPhoneNumber, COUNTRY_CODE + newPhoneNumber);
                }
                else
                {
                    CommonAPIs.cancelReservation(COUNTRY_CODE + oldPhoneNumber, reservationCode);
                    NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, COUNTRY_CODE + oldPhoneNumber, COUNTRY_CODE + newPhoneNumber);
                }//cancel EVENT  reservation
            }

            return true;
        }

        //private void ResetAvailableNumbersLists()
        //{
        //    AvailableNumberList_Gold = null;
        //    AvailableNumberList_Silver = null;
        //    AvailableNumberList_Free = null;
        //    AvailableNumberList_ClassicSilver = null;
        //    AvailableNumberList_Special = null;
        //}

        public bool ReturnReservation(string NumberBookingCode, out int responseCode, string CancellationUser, string CancellationReason)
        {

            responseCode = 2;//failed
            bool result = false;
            using (WSCEntities db = new WSCEntities())
            {
                Booked_Numbers booked_numbers = new Booked_Numbers();
                booked_numbers = db.Booked_Numbers.FirstOrDefault(x => x.NumberBookingCode == NumberBookingCode && (x.ReservationStatus != cancelResID && x.ReservationStatus != autCancelResID && x.ReservationStatus != refunded && x.ReservationStatus != Termination) && x.BookingStatus == 0);
                if (booked_numbers != null)
                {
                    int commitedCount = db.Booked_Numbers.Where(y => y.BookedNumber == booked_numbers.BookedNumber && (y.ReservationStatus == (int)ReservationType.commit || y.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)).Count();
                    if (commitedCount == 1)// only one number should be committed
                    {
                        responseCode = NumberBookingAPIs.UnReserveNumber(booked_numbers.BookedNumber, booked_numbers.BookedNumber);

                        if (responseCode == 0 || responseCode == 5)
                        {
                            try
                            {
                                responseCode = 0;
                                booked_numbers.ReservationStatus = (int)ReservationType.Return;
                                booked_numbers.CancelReservationTime = DateTime.Now;
                                booked_numbers.CancellationUser = CancellationUser;
                                booked_numbers.CancellationReason = CancellationReason;
                                //db.Booked_Numbers.Remove(booked_numbers);
                                db.SaveChanges();
                                result = true;
                                //UnSubscribeEmail(booked_numbers);
                            }
                            catch (Exception ex)
                            {
                                if (!result)
                                {
                                    responseCode = NumberBookingAPIs.ReserveSpecialNumber(ReservationCustomerNumber, booked_numbers.BookedNumber, booked_numbers.BookedNumber);
                                }
                                //result = false;
                            }
                        }
                    }
                    else if (commitedCount == 0)
                    {
                        responseCode = 2;
                        result = false;
                    }
                    else
                    {
                        responseCode = 0;
                        booked_numbers.ReservationStatus = (int)ReservationType.Return;
                        booked_numbers.CancelReservationTime = DateTime.Now;
                        booked_numbers.CancellationUser = CancellationUser;
                        booked_numbers.CancellationReason = CancellationReason;
                        //db.Booked_Numbers.Remove(booked_numbers);
                        db.SaveChanges();
                        result = true;
                    }
                }

            }


            return result;
        }

        public int ReturnVanityNumber(string reservationCode)
        {

            using (WSCEntities context = new WSCEntities())
            {
                //PaymentTransactions transaction = context.PaymentTransactions.FirstOrDefault(x => x.BookingCode == reservationCode);
                Booked_Numbers bookedNumber = context.Booked_Numbers.FirstOrDefault(z => z.NumberBookingCode == reservationCode && (z.ReservationStatus != cancelResID && z.ReservationStatus != autCancelResID && z.ReservationStatus != refunded && z.ReservationStatus != Termination));
                if (bookedNumber != null)
                {
                    //VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.VanityID == bookedNumber.VanityLevelId);
                    VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.Id == bookedNumber.VanityLevelId);
                    int ReservedDays = (int)(DateTime.Now - Convert.ToDateTime(bookedNumber.ReservationTime)).TotalDays;
                    int responseCode = 0;

                    if (bookedNumber.BookingStatus != 0)
                    {
                        return 2;
                    }
                    if (bookedNumber.ReservationStatus != (int)ReservationType.commit && bookedNumber.ReservationStatus != (int)ReservationType.CommitedWaitingPayment)
                    {
                        return 3;
                    }
                    //if (bookedNumber.VanityLevelId != (int)VanityLevel.Free)
                    //{
                    if (vanityLevelObject.Price != 0 && bookedNumber.ReservationStatus == (int)ReservationType.commit)//.VanityID != (int)VanityLevel.Free)
                    {
                        if (bookedNumber.PaymentTransactionId != null && bookedNumber.PaymentTransactions.PaymentTypeId == (int)ePaymentTypes.Shop)
                        {
                            bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, "CRM", "CRMRelated");
                            if (responseCode == 0)
                            {

                                return 4; //Success
                            }
                            else
                            {
                                return 5; //FAILED
                            }
                        }
                        else
                        {


                            if (ReservedDays > vanityLevelObject.RefundPeriod)
                            {
                                return 1;
                            }
                            //  result =cancelReservation(bookedNumber.BookedNumber, out responseCode);
                            PaymentsManagement PaymentsManagementObj = new PaymentsManagement();

                            if (bookedNumber.PaymentTransactionId != null)
                            {
                                if (bookedNumber.PaymentTransactions != null && bookedNumber.PaymentTransactions.Amount <= 0)
                                {
                                    bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, "CRM", "CRMRelated");
                                    if (responseCode == 0)
                                    {

                                        return 4; //Success
                                    }
                                    else
                                    {
                                        return 5; //FAILED
                                    }
                                }
                                else
                                {
                                    PaymentResponse paymentResponseObj = PaymentsManagementObj.RefundByCreditCard(bookedNumber.PaymentTransactionId.Value);
                                    if (paymentResponseObj != null)
                                    {
                                        if (Convert.ToInt32(paymentResponseObj.STATUS) == 81)
                                        {
                                            bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, "CRM", "CRMRelated");
                                            if (responseCode == 0)
                                            {

                                                return 4; //Success
                                            }
                                            else
                                            {
                                                return 5; //FAILED
                                            }
                                        }
                                        else if (Convert.ToInt32(paymentResponseObj.STATUS) == 83)
                                            return 6;//refund  refused
                                        else
                                            return 7;//Refund Error
                                    }
                                    else
                                    {
                                        return 7;//Refund Error
                                    }
                                }
                            }
                            else
                            {
                                return 5;//Refund Error
                            }
                        }
                    }
                    else
                    {
                        bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, "CRM", "CRMRelated");

                        if (result == true)
                        {
                            if (bookedNumber.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)
                            {
                                if (bookedNumber.PaymentTransactions != null)
                                {
                                    bookedNumber.PaymentTransactions.StatusID = (int)PaymentStatus.PaymentDeclined;
                                    context.SaveChanges();
                                }
                            }
                            return 4;//Success
                        }
                        else
                        {
                            return 5;//FAILED
                        }
                    }
                }
                else
                {
                    return 3;
                }
            }

            return 0;//General Error
        }

        public CitiesResponce GetCities(string Lang, out int Response)
        {
            Response = -1;
            if (Lang.ToLower() != "ar" && Lang.ToLower() != "en")
                Lang = "en";

            CitiesResponce CitiesResponceObj = new CitiesResponce();
            List<CitiesByProvince> ListCitiesResponseObj = new List<CitiesByProvince>();
            CitiesByProvince CitiesByProvinceObj = new CitiesByProvince();

            CitiesList CitiesListObj = new CitiesList();

            using (WSCEntities db = new WSCEntities())
            {
                var cities = (from x in db.City select x);

                if (cities != null)
                {
                    List<Province> Provinces = new List<Province>();
                    Provinces = (from x in db.Province select x).ToList();

                    if (Provinces != null)
                    {
                        foreach (var item in Provinces)
                        {
                            var CitiesByBrovince = cities.Where(x => x.ProvinceID == item.Id).ToList();

                            CitiesListObj = new CitiesList();
                            foreach (var item2 in CitiesByBrovince)
                            {
                                if (Lang.ToLower() == "ar")
                                {
                                    CitiesListObj.Cities.Add(new LooKUps { Text = item2.ArabicDescription.ToString(), Value = item2.Id.ToString() });
                                }
                                else
                                {
                                    CitiesListObj.Cities.Add(new LooKUps { Text = item2.EnglishDescription.ToString(), Value = item2.Id.ToString() });
                                }
                            }
                            CitiesByProvinceObj = new CitiesByProvince();
                            CitiesByProvinceObj.ProvinceID = item.Id.ToString();
                            CitiesByProvinceObj.Citieslist = CitiesListObj;
                            ListCitiesResponseObj.Add(CitiesByProvinceObj);
                        }
                        CitiesResponceObj.Citieslist = ListCitiesResponseObj;

                    }
                    else
                    {
                        Response = 1;
                    }
                }
                else
                {
                    Response = 2;
                }
            }

            Response = 0;
            return CitiesResponceObj;

        }

        public int ReturnVanityNumberWithReason(string reservationCode, string returnByUser, string returnReason)
        {
            using (WSCEntities context = new WSCEntities())
            {
                //PaymentTransactions transaction = context.PaymentTransactions.FirstOrDefault(x => x.BookingCode == reservationCode);
                Booked_Numbers bookedNumber = context.Booked_Numbers.FirstOrDefault(z => z.NumberBookingCode == reservationCode && (z.ReservationStatus != cancelResID && z.ReservationStatus != autCancelResID && z.ReservationStatus != refunded && z.ReservationStatus != Termination));
                if (bookedNumber != null)
                {
                    //VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.VanityID == bookedNumber.VanityLevelId);
                    VanityLevels vanityLevelObject = context.VanityLevels.FirstOrDefault(p => p.Id == bookedNumber.VanityLevelId);
                    int ReservedDays = (int)(DateTime.Now - Convert.ToDateTime(bookedNumber.ReservationTime)).TotalDays;
                    int responseCode = 0;

                    if (bookedNumber.BookingStatus != 0)
                    {
                        return 2;
                    }
                    if (bookedNumber.ReservationStatus != (int)ReservationType.commit && bookedNumber.ReservationStatus != (int)ReservationType.CommitedWaitingPayment)
                    {
                        return 3;
                    }
                    //if (bookedNumber.VanityLevelId != (int)VanityLevel.Free)
                    //{
                    if (vanityLevelObject.Price != 0 && bookedNumber.ReservationStatus == (int)ReservationType.commit)//.VanityID != (int)VanityLevel.Free)
                    {
                        if (bookedNumber.PaymentTransactionId != null && bookedNumber.PaymentTransactions.PaymentTypeId == (int)ePaymentTypes.Shop)
                        {
                            bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, returnByUser, returnReason);
                            if (responseCode == 0)
                            {

                                return 4; //Success
                            }
                            else
                            {
                                return 5; //FAILED
                            }
                        }
                        else
                        {
                            if (ReservedDays > vanityLevelObject.RefundPeriod)
                            {
                                return 1;
                            }
                            //  result =cancelReservation(bookedNumber.BookedNumber, out responseCode);
                            PaymentsManagement PaymentsManagementObj = new PaymentsManagement();

                            if (bookedNumber.PaymentTransactionId != null)
                            {
                                if (bookedNumber.PaymentTransactions != null && bookedNumber.PaymentTransactions.Amount <= 0)
                                {
                                    bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, returnByUser, returnReason);
                                    if (responseCode == 0)
                                    {

                                        return 4; //Success
                                    }
                                    else
                                    {
                                        return 5; //FAILED
                                    }
                                }
                                else
                                {
                                    PaymentResponse paymentResponseObj = PaymentsManagementObj.RefundByCreditCard(bookedNumber.PaymentTransactionId.Value);
                                    if (paymentResponseObj != null)
                                    {
                                        if (Convert.ToInt32(paymentResponseObj.STATUS) == 81)
                                        {
                                            bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, returnByUser, returnReason);
                                            if (responseCode == 0)
                                            {

                                                return 4; //Success
                                            }
                                            else
                                            {
                                                return 5; //FAILED
                                            }
                                        }
                                        else if (Convert.ToInt32(paymentResponseObj.STATUS) == 83)
                                            return 6;//refund  refused
                                        else
                                            return 7;//Refund Error
                                    }
                                    else
                                    {
                                        return 7;//Refund Error
                                    }
                                }
                            }
                            else
                            {
                                return 5;//Refund Error
                            }
                        }
                    }
                    else
                    {
                        bool result = ReturnReservation(bookedNumber.NumberBookingCode.ToString(), out responseCode, returnByUser, returnReason);
                        if (result == true)
                        {
                            if (bookedNumber.ReservationStatus == (int)ReservationType.CommitedWaitingPayment)
                            {
                                if (bookedNumber.PaymentTransactions != null)
                                {
                                    bookedNumber.PaymentTransactions.StatusID = (int)PaymentStatus.PaymentDeclined;
                                    context.SaveChanges();
                                }
                            }
                            return 4;//Success
                        }
                        else
                        {
                            return 5;//FAILED
                        }
                    }
                }
                else
                {
                    return 3;
                }
            }

            return 0;//General Error
        }

        public ReturnReasonResult GetReturnReasons()
        {
            ReturnReasonResult ReturnReasons = new ReturnReasonResult();
            List<ReturnReason> ReturnReasonsList = new List<ReturnReason>();
            using (WSCEntities db = new WSCEntities())
            {

                ReturnReasonsList = db.Return_Reasons.Select(x =>
                    new ReturnReason { ID = x.ID, ArabicDescription = x.ArabicDescription, EnglishDescription = x.EnglishDescription }
                    ).ToList();

                ReturnReasons.ReturnReasons = ReturnReasonsList;
            }

            return ReturnReasons;

        }

        public bool sendEmail(string senderEmail,
                                      string[] destinationEmailAddressList,
                                      string subject,
                                      string body)
        {
            SmtpClient objSmtpClient = new SmtpClient();

            objSmtpClient.Host = WSC_SMTP_HOST;
            objSmtpClient.Port = Convert.ToInt32(WSC_SMTP_PORT);
            //objSmtpClient.UseDefaultCredentials = true;
            objSmtpClient.Credentials = new System.Net.NetworkCredential(NUMBER_BOOKING_SMTP_USERNAME, NUMBER_BOOKING_SMTP_PASSWORD);
            foreach (string destAddr in destinationEmailAddressList)
            {
                using (MailMessage message = new MailMessage(
                new MailAddress(senderEmail, EMAIL_SENDER),
                new MailAddress(destAddr, "customer")
                                        ))
                {
                    message.Subject = subject;
                    message.Body = body;
                    message.IsBodyHtml = true;
                    objSmtpClient.Send(message);
                }
            }
            return true;
        }

        public bool sendSMS(string MSISDN, string message, bool isArabic)
        {
            bool result = true;
            result = CommonAPIs.SendSMS(EMAIL_SENDER, MSISDN, message, isArabic);
            return result;
        }

        public bool sendSMSWithLimited(string desMSISDN, string message, string userIP, bool isLatin, out int responseCode)
        {
            int todayYear = DateTime.Today.Year;
            int todayMounth = DateTime.Today.Month;
            int todayDay = DateTime.Today.Day;

            responseCode = 2;
            desMSISDN = desMSISDN.TrimStart('0');
            if (desMSISDN.Length == 9)
                desMSISDN = COUNTRY_CODE + desMSISDN;
            else if (desMSISDN.Length == 10 && desMSISDN.StartsWith("0"))
                desMSISDN = COUNTRY_CODE + desMSISDN.Substring(1, 9);

            string[] UserIp_SMSWhiteList = new string[] { };
            if (!string.IsNullOrEmpty(UserIpWhiteList_SMS))
            {
                UserIp_SMSWhiteList = UserIpWhiteList_SMS.Split(',').Select(s => s.Trim()).ToArray();
            }

            string[] MSISDNSMSwhitelist = new string[] { }; ;
            if (!string.IsNullOrEmpty(MSISDNWhiteList_SMS))
            {
                MSISDNSMSwhitelist = MSISDNWhiteList_SMS.Split(',').Select(s => s.Trim()).ToArray();
            }

            bool result = true;
            bool IsMessagesPerIpInWhiteList = false;
            bool IsMessagePerdesMSISDNInWhiteList = false;
            using (WSCEntities db = new WSCEntities())
            {

                for (int i = 0; i < UserIp_SMSWhiteList.Count(); i++)
                {
                    if (UserIp_SMSWhiteList[i] == userIP.Trim())
                    {
                        IsMessagesPerIpInWhiteList = true;
                        break;
                    }
                }
                if (IsMessagesPerIpInWhiteList == false)
                    IsMessagesPerIpInWhiteList = (db.SMSLog.Count(x => x.CreatedDate.Value.Year == todayYear && x.CreatedDate.Value.Month == todayMounth && x.CreatedDate.Value.Day == todayDay && x.UserIp == userIP) <= Convert.ToInt32(Max_SMS_IP));


                for (int i = 0; i < MSISDNSMSwhitelist.Count(); i++)
                {
                    if (MSISDNSMSwhitelist[i] == desMSISDN.Trim())
                    {
                        IsMessagePerdesMSISDNInWhiteList = true;
                        break;
                    }
                }
                if (IsMessagePerdesMSISDNInWhiteList == false)
                    IsMessagePerdesMSISDNInWhiteList = (db.SMSLog.Count(x => x.CreatedDate.Value.Year == todayYear && x.CreatedDate.Value.Month == todayMounth && x.CreatedDate.Value.Day == todayDay && x.Msisdn == desMSISDN) <= Convert.ToInt32(Max_SMS_MSISDN));

                if (IsMessagesPerIpInWhiteList)
                {
                    if (IsMessagePerdesMSISDNInWhiteList)
                    {
                        result = CommonAPIs.SendSMS(EMAIL_SENDER, desMSISDN, message, !isLatin);
                        responseCode = 0;
                        SMSLog smsLog = new SMSLog()
                        {
                            Msisdn = desMSISDN,
                            UserIp = userIP,
                            CreatedDate = DateTime.Now,
                            Status = result
                        };
                        db.SMSLog.Add(smsLog);
                        db.SaveChanges();
                    }
                    else
                    {
                        responseCode = 3;
                        result = false;

                    }

                }


                else
                {
                    responseCode = 1;
                    result = false;
                }
            }
            return result;
        }

        public bool UpdateBookingStatus(string BookingCode, out int responseCode)
        {
            responseCode = 0;
            bool result = false;
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.Booked_Numbers Booked_NumbersObj = new Booked_Numbers();
                Booked_NumbersObj = context.Booked_Numbers.FirstOrDefault(p => p.NumberBookingCode == BookingCode && p.ReservationStatus == (int)ReservationType.commit);
                if (Booked_NumbersObj != null)
                {
                    if (Booked_NumbersObj.BookingStatus == 0)
                    {

                        Booked_NumbersObj.BookingStatus = 1;
                        Booked_NumbersObj.RedemptionTime = DateTime.Now;
                        context.SaveChanges();
                        result = true;
                        responseCode = 0;


                        //UnSubscribeEmail(Booked_NumbersObj);

                    }
                    else
                    {
                        responseCode = 2;//Number already changed.
                        result = false;
                    }
                }
                else
                {
                    responseCode = 1;//bookedNumber not exist or not commited
                    result = false;
                }
            }

            return result;
        }


        #region Method :: SubscribeEmail
        public void SubscribeEmail(Booked_Numbers booked_numbers)
        {
            try
            {

                SubscriberDetails subscriberDetails = new SubscriberDetails
                {
                    Email = booked_numbers.Email,
                    FirstName = booked_numbers.Name,
                    LastName = string.Empty,
                    VanityLevel = booked_numbers.VanityLevels.VanitLevel,
                    Province = booked_numbers.Province1.EnglishDescription,
                    ExistingPhoneNumber = booked_numbers.CurrentMSISDN,
                    VirginNumber = booked_numbers.BookedNumber,
                    ActivationCode = booked_numbers.NumberBookingCode,
                    Validity = booked_numbers.VanityLevels.Price > 0 ? "60" : "30",
                    ProvinceId = booked_numbers.Province.Value.ToString(),
                };

                //To Add Email into province 1
                MailChimpHelper.Helper.Subscribe(subscriberDetails);
            }
            catch (Exception ex)
            {

                LPLogger.Information(string.Format("this number {0} failed to send SubscribeEmail", booked_numbers.BookedNumber));
                LPLogger.Error(ex);
            }

        }
        #endregion

        #region Method :: UnSubscribeEmail
        public void UnSubscribeEmail(Booked_Numbers booked_numbers)
        {
            try
            {
                SubscriberDetails subscriberDetails = new SubscriberDetails
                {
                    Email = booked_numbers.Email,
                    FirstName = booked_numbers.Name,
                    LastName = "",
                    VanityLevel = booked_numbers.VanityLevels.VanitLevel,
                    Province = booked_numbers.Province1.EnglishDescription,
                    ExistingPhoneNumber = booked_numbers.CurrentMSISDN,
                    VirginNumber = booked_numbers.BookedNumber,
                    ActivationCode = booked_numbers.NumberBookingCode,
                    Validity = booked_numbers.VanityLevels.Price > 0 ? "60" : "30",
                    ProvinceId = booked_numbers.Province.Value.ToString(),
                };

                //To Add Email into province 1
                MailChimpHelper.Helper.Unsubscribe(subscriberDetails);
            }
            catch (Exception ex)
            {

                LPLogger.Information(string.Format("this number {0} failed to UnSubscribeEmail", booked_numbers.BookedNumber));
                LPLogger.Error(ex);
            }

        }
        #endregion


        public bool UpdateRedemptionStatus(string BookingCode, string DealerCode, LP.WSC.DataContracts.RedemptionChannel Channel, out int responseCode)
        {
            responseCode = 0;
            bool result = false;
            using (WSCEntities context = new WSCEntities())
            {
                DataAccess.Booked_Numbers Booked_NumbersObj = new Booked_Numbers();
                Booked_NumbersObj = context.Booked_Numbers.FirstOrDefault(p => p.NumberBookingCode == BookingCode && p.ReservationStatus == (int)ReservationType.commit);
                if (Booked_NumbersObj != null)
                {
                    if (Booked_NumbersObj.BookingStatus == 0)
                    {

                        Booked_NumbersObj.BookingStatus = 1;
                        Booked_NumbersObj.RedemptionTime = DateTime.Now;
                        Booked_NumbersObj.RedeemBy = DealerCode;
                        Booked_NumbersObj.RedemptionChannel = (int)Channel;
                        context.SaveChanges();
                        result = true;
                        responseCode = 0;
                        //UnSubscribeEmail(Booked_NumbersObj);

                    }
                    else
                    {
                        responseCode = 2;//Number already changed.
                        result = false;
                    }
                }
                else
                {
                    responseCode = 1;//bookedNumber not exist or not commited
                    result = false;
                }
            }

            return result;
        }

        #region Method :: ResendBookingCodes
        public bool ResendBookingCodes(string idNumber, string email, out int responseCode)
        {
            idNumber = idNumber.Trim();
            email = email.Trim();
            bool flag = false;
            responseCode = -1;
            int maxResendEmailAndSms = Convert.ToInt32(ConfigurationManager.AppSettings.Get("maxResendEmailAndSms"));
            using (var db = new WSCEntities())
            {
                if (FilterListByCreationDate(db, idNumber, email) < maxResendEmailAndSms)
                {
                    #region Not Arrive maximum time to use this service

                    #region ------------- get list of booked number was committed or payment but not committed --------------

                    List<Booked_Numbers> bookedNumbers =
                        db.Booked_Numbers.Where(x => x.Email == email && x.IDNumber == idNumber &&
                                                     (x.ReservationStatus == (int)ReservationType.commit ||
                                                      x.ReservationStatus ==
                                                      (int)ReservationType.CommitedWaitingPayment) && x.BookingStatus == 0).ToList();
                    #endregion
                    if (bookedNumbers.Any())
                    {
                        var numberBookingSendEmail = new NumberBookingSendEmail();
                        foreach (var bookednumberObj in bookedNumbers)
                        {
                            #region---------Send Email & SMS --------

                            string currentMSISDN = bookednumberObj.BookedNumber;
                            currentMSISDN = currentMSISDN.TrimStart('0');
                            if (currentMSISDN.Length == 9)
                                currentMSISDN = COUNTRY_CODE + currentMSISDN;
                            else if (currentMSISDN.Length == 10 && currentMSISDN.StartsWith("0"))
                                currentMSISDN = COUNTRY_CODE + currentMSISDN.Substring(1, 9);

                            numberBookingSendEmail.ResendBookingCodesEmail(currentMSISDN);
                            string templet = GetTemplate(bookednumberObj, db);
                            bool result = sendSMS(bookednumberObj.CurrentMSISDN, templet, bookednumberObj.Language.ToLower().Equals("ar", StringComparison.OrdinalIgnoreCase));
                            #endregion
                            if (result)
                            {
                                responseCode = 0;
                                flag = true;
                                var resendEmailAndSmsHistory = new ResendEmailAndSmsHistory
                                {
                                    Email = email,
                                    IdNumber = idNumber,
                                    CreationDate = DateTime.Now.Date
                                };
                                db.ResendEmailAndSmsHistory.Add(resendEmailAndSmsHistory);
                                db.SaveChanges();
                            }
                            else responseCode = 2;

                        }
                    }
                    else responseCode = 3;

                    #endregion
                }
                else responseCode = 4;
            }
            return flag;
        }

        #endregion

        #region Method :: FilterListByCreationDate

        private int FilterListByCreationDate(WSCEntities db, string idNumber, string email)
        {
            string today = string.Format("{0:D}", DateTime.Now.Date).ToString(CultureInfo.CurrentCulture);
            var listOfResendEmailAndSmsHistory = db.ResendEmailAndSmsHistory.Where(x => x.IdNumber == idNumber && x.Email == email).ToList();
            var listAfterDateFilter = (from item in listOfResendEmailAndSmsHistory where item.CreationDate.HasValue let creationDate = string.Format("{0:D}", item.CreationDate.Value).ToString(CultureInfo.CurrentCulture) where creationDate.Equals(today, StringComparison.CurrentCulture) select item).ToList();
            return listAfterDateFilter.Count;
        }
        #endregion

        #region Method :: GetTemplate
        private string GetTemplate(Booked_Numbers bookednumberObj, WSCEntities db)
        {
            string templet = string.Empty;        
            string messageKey = "ResendBookingCodes";
            var messagesTemplates = db.MessagesTemplates.FirstOrDefault(z => z.Message_Key == messageKey);

            string BookedNumber = string.Empty;
            string NumberBookingCode = string.Empty;
            string ExpiryPeriod = string.Empty;

            if (bookednumberObj.Language != null && bookednumberObj.Language.ToLower().Equals("ar", StringComparison.OrdinalIgnoreCase))
            {
                if (messagesTemplates != null)
                {
                    templet = messagesTemplates.ArabicTemplet;
                }
            }
            else
            {
                if (messagesTemplates != null)
                {
                    templet = messagesTemplates.EnglishTemplet;
                }
            }
            BookedNumber = bookednumberObj.BookedNumber.StartsWith(COUNTRY_CODE) ? "0" + bookednumberObj.BookedNumber.Remove(0, 3) : "0" + bookednumberObj.BookedNumber;
            NumberBookingCode = bookednumberObj.NumberBookingCode;
            var expiryDays = Math.Round(bookednumberObj.BookingExpiryDate.Value.Subtract(DateTime.Now).TotalDays);
            ExpiryPeriod =   expiryDays < 0 ? "0": expiryDays.ToString();

            templet = string.Format(templet, BookedNumber, NumberBookingCode, ExpiryPeriod);
          

            return templet;
        }

        #endregion

        #endregion Methods of NumberBooking (33)



    }

}