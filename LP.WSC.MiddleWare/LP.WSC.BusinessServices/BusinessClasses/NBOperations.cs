using System;
using System.Collections.Generic;
using System.Configuration;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System.Web;
using LP.Core.Utilities.Logging;
//using LP.WSC.BusinessLogic.Modules;
//using LP.WSC.DataAccess;
using LP.WSC.DataContracts;

using LP.WSC.BusinessLogic.Modules.NumberBooking;
using LP.WSC.DataAccess;

//using LP.Core.Utilities.Logging;

namespace LP.WSC.BusinessServices.BusinessClasses
{
    public class NBOperations : OperationBase
    {
        //private string defaultSearchPattern = "*.*";//ConfigurationManager.AppSettings.Get("");
        //private string defaultVanityLevel = "-2";//ConfigurationManager.AppSettings.Get("");
        private static string COUNTRY_CODE = ConfigurationManager.AppSettings["COUNTRY_CODE"];
        private string defaultVanityLevel = ConfigurationManager.AppSettings.Get("DEFAULT_VANITY_LEVEL");
        private string defaultALLVanityLevel = ConfigurationManager.AppSettings.Get("DEFAULT_All_VANITY_LEVEL");
        private string defaultSearchPattern = ConfigurationManager.AppSettings.Get("DEFAULT_SEARCH_PATTERN");

     //   private string STAR = ConfigurationManager.AppSettings.Get("STAR");

        internal NBOperations(WCF.Validation.Engine.ModelState ModelState)
            : base(ModelState) { }

        public AvailableNumbersResponse GetAvailableNumbersByVanityLevel(string vanityLevel)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            var vanityLevels = numberBookingObj.GetVanityLevel(vanityLevel);

            AvailableNumbersResponse availableNumber = new AvailableNumbersResponse();
            if (vanityLevels != null)
            {
                int responseCode;
                if (vanityLevel == VanityLevel.All.ToString())
                    availableNumber.ListResult = numberBookingObj.GetAvailableNumbersByVanityLevel(defaultSearchPattern, defaultVanityLevel, out responseCode);
                else
                    availableNumber.ListResult = numberBookingObj.GetAvailableNumbersByVanityLevel(defaultSearchPattern, vanityLevels.VanityID.ToString(), out responseCode);

                if (availableNumber.ListResult == null || availableNumber.ListResult.Count == 0)
                {
                    availableNumber.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
                }

                else
                {
                    availableNumber.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
            }
            else
            {
                availableNumber.Response = (new ValidationMsg())[ResponseCode.VanityLevelIsNotSupported].Result;
            }
            return availableNumber;
        }

        public AvailableNumbersResponse searchAvailableNumber(string searchNumber)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            int responseCode;
            AvailableNumbersResponse availableNumber = new AvailableNumbersResponse();
            availableNumber.ListResult = numberBookingObj.GetAvailableNumbersByVanityLevel(searchNumber, defaultVanityLevel, out responseCode);
            if (availableNumber.ListResult == null || availableNumber.ListResult.Count == 0)
            {
                availableNumber.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
            }
            else
            {
                availableNumber.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return availableNumber;
        }
        public SearchNumbersResponse searchAvailableNumberByVanityLevel(string searchNumber)
        {
            //LPLogger.Information("searchNumber:" + searchNumber);
            int responseCode = 0;
            int responseCodeUniOrAvi = 0;
            bool fullNumber = false;

            if (searchNumber.StartsWith("0"))
            {
                searchNumber = searchNumber.Remove(0, 1);
            }
            if (!searchNumber.StartsWith(COUNTRY_CODE))
                searchNumber = COUNTRY_CODE + searchNumber;




            //if (searchNumber.Trim().Length == 10 && searchNumber.StartsWith("0"))
            //{
            //    searchNumber = searchNumber.Remove(0, 1);
            //    fullNumber = true;
            //}
            bool IsNumberAvailable = false;
            NumberBooking numberBookingObj = new NumberBooking();
            VanityLevel AvailableVanityLevel = new VanityLevel();
            string sAvailableVanityLevel = string.Empty;
            SearchNumbersResponse response = new SearchNumbersResponse();
            bool IsUnique = false;

            //if (searchNumber.Length >= 9)
            //{
            IsUnique = numberBookingObj.IsUniqueNumber(searchNumber, out sAvailableVanityLevel, out responseCodeUniOrAvi);
            IsNumberAvailable = IsUnique ? IsUnique
            : numberBookingObj.isNumberAvailable(searchNumber, out AvailableVanityLevel, out responseCodeUniOrAvi);
            //}

            response.closetNumbers = new List<AvailableNumbers>();
            if (IsNumberAvailable)
            {
                response.AvailableNumberVanity = IsUnique ? sAvailableVanityLevel : AvailableVanityLevel.ToString();
                response.isNumberAvailable = IsNumberAvailable;
                response.AvailableNumberPrice = IsUnique ? null : numberBookingObj.getNumberPrice(AvailableVanityLevel.ToString());
                response.ExpectedSubscriptionType = numberBookingObj.getExpectedSubscriptionType(AvailableVanityLevel.ToString());
                response.DeliveryFees = "0";
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                AvailableVanityLevel = (VanityLevel)Enum.Parse(typeof(VanityLevel), defaultALLVanityLevel);
                response.isNumberAvailable = false;
                response.closetNumbers = numberBookingObj.getClosestNumbers(searchNumber, fullNumber, out responseCode, AvailableVanityLevel);
                if (response.closetNumbers == null || response.closetNumbers.Count == 0)
                {
                    response.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
            }
            //if (IsNumberAvailable && fullNumber)
            //{
            //    searchNumber = searchNumber.Substring(0, searchNumber.Length - 4);

            //}
            //Response.closetNumbers = numberBookingObj.getClosestNumbers(searchNumber, fullNumber, out responseCode, AvailableVanityLevel);

            //Response.closetNumbers = new List<AvailableNumbers>();

            //if (Response.closetNumbers != null && Response.closetNumbers.Count > 1)
            //{
            //    //string comMSISDN = searchNumber.Remove(0, 3);
            //    string searchMsisdn = searchNumber;
            //    if (!searchNumber.StartsWith("0"))
            //        searchMsisdn = "0" + searchNumber;
            //    var itemToRemove = Response.closetNumbers.FirstOrDefault(r => r.phoneNumber == searchMsisdn);
            //    if (itemToRemove != null)
            //        Response.closetNumbers.Remove(itemToRemove);

            //}

            //if (Response.closetNumbers == null || Response.closetNumbers.Count == 0)
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
            //}
            //else
            //{
            //    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //}


            return response;
        }
        public VanityResult isNumberAvailable(string searchPattern)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            VanityLevel vanityLevel;
            int responseCode = 0;
            VanityResult vanityResult = new VanityResult();
            bool result = numberBookingObj.isNumberAvailable(searchPattern, out vanityLevel, out responseCode);
            if (!result)
            {

                if (responseCode == 1)
                {
                    vanityResult.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;

                }
                else
                {
                    vanityResult.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
                }

            }
            else
            {
                vanityResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return vanityResult;
        }
        public AvailableNumbersResponse getClosestNumbers(string searchNumber)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            AvailableNumbersResponse availableNumber = new AvailableNumbersResponse();
            int responseCode;
            //List<AvailableNumbers> AvailableNumbers = new List<AvailableNumbers>();
            availableNumber.ListResult = numberBookingObj.GetAvailableNumbersByVanityLevel(searchNumber, defaultVanityLevel, out responseCode);
            if (availableNumber.ListResult == null || availableNumber.ListResult.Count == 0)
            {
                availableNumber.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
            }
            else
            {
                availableNumber.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return availableNumber;
        }
        public AvailableNumbersResponse getFeelingLuckyNumber()
        {

            AvailableNumbersResponse availableNumber = new AvailableNumbersResponse();
            NumberBooking numberBookingObj = new NumberBooking();
            availableNumber.ListResult = numberBookingObj.getFeelingLuckyNumber();

            if (availableNumber.ListResult == null || availableNumber.ListResult.Count == 0)
            {

                availableNumber.Response = (new ValidationMsg())[ResponseCode.NoAvailablePhoneNumbersFound].Result;
            }
            else
            {

                availableNumber.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return availableNumber;
        }
        public stringResult initialReservation(string MSISDN, string vanityLevel)
        {
            PayForReservedNumber(MSISDN, vanityLevel);

            NumberBooking numberBookingObj = new NumberBooking();
            stringResult Reservation = new stringResult();
            int result = 0;
            string bookingCode = string.Empty;
            bool initialreservation = numberBookingObj.initialReservation(MSISDN, vanityLevel, out bookingCode, out result);
            Reservation.result = string.Empty;
            if (result == 0 && initialreservation)
            {
                Reservation.result = bookingCode;
                Reservation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (result == 1)
            {
                Reservation.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
            }
            else if (result == 2)
            {
                Reservation.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
            }
            else if (result == 3)
            {
                Reservation.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReservedButNotCommited].Result;
            }
            else if (result == 4)
            {
                Reservation.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            }
            else if (result == 5)
            {
                Reservation.Response = (new ValidationMsg())[ResponseCode.VanityLevelIsNotSupported].Result;
            }
            else if (result == 6)
            {
                Reservation.Response = (new ValidationMsg())[ResponseCode.UserIPReachedMaximumNumberOfReservations].Result;
            }
            else
            {
                Reservation.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;
            }
            //    resp.Result = initialreservation;

            return Reservation;
        }
        public booleanResult extendReservation(string bookingCode, string salutation, string Name, string nationality, string ID, string IDType, string existingMSISDN, string email, string address, string city, string lang, string province,string subscriptionType)
        {

            string MSISDN = "";
            NumberBooking numberBookingObj = new NumberBooking();
            booleanResult Reservation = new booleanResult();
            int result = 0;

            bool extendreservation = numberBookingObj.extendReservation(bookingCode, MSISDN, salutation, Name, nationality, ID, IDType, existingMSISDN, email, address, city, out result, lang, province,subscriptionType);
            if (result == 0)
            {
                Reservation.result = true;
                Reservation.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (result == 1)
            {
                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.PhoneNumberAlreadyReserved].Result;
            }
            else if (result == 2)
            {
                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            }
            else if (result == 4)
            {
                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;
            }
            else if (result == 8)
            {
                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForIDNumber].Result;
            }
            else if (result == 5)
            {

                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.InvalidParameter].Result;
            }
            else if (result == 7)
            {
                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.thisreservationalreadycommited].Result;
            }
            else if (result == 6)
            {
                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.pleasecalltheinitialreservationmethodsfirst].Result;
            }
            else
            {
                Reservation.result = false;
                Reservation.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            }

            // else
            //   Reservation.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            //   resp.Result = extendreservation;
            return Reservation;
        }
        public CommitResult commitReservation(string bookingCode, string ALIAS, string paymenttypeid, bool requiredDelivery, string landmark, string address, string buildingNumber, string idExpiryDate, string preferableTime, CopyCustomersID copyCustomersIdObj)
        {

            NumberBooking numberBookingObj = new NumberBooking();
            //booleanResult Reservation = new booleanResult();
            CommitResult commitResult = new DataContracts.CommitResult();
            string MSISDN = "";
            int responseCode = 0;
            string errorMsg = string.Empty;

            commitResult = numberBookingObj.commitReservation(bookingCode, ALIAS, paymenttypeid, requiredDelivery, landmark, address, buildingNumber, idExpiryDate, preferableTime, copyCustomersIdObj, out responseCode);
            errorMsg = commitResult.Response.ErrorMessage;
            if (commitResult != null && responseCode == 1)
                commitResult.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            else if (commitResult != null && responseCode == 2)
                commitResult.Response = (new ValidationMsg())[ResponseCode.pleasecalltheextendreservationmethodsfirst].Result;
            else if (commitResult != null && responseCode == 3)
                commitResult.Response = (new ValidationMsg())[ResponseCode.thisreservationalreadycommited].Result;
            else if (commitResult != null && responseCode == 4)
                commitResult.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (commitResult != null && responseCode == 5)
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                commitResult.Response.ErrorMessage = errorMsg;
            }
            else if (commitResult != null && responseCode == 6)
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                commitResult.Response.ErrorMessage = errorMsg;
            }
            else if (commitResult != null && responseCode == 8)
                commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentUnderProcessing].Result;
            else if (commitResult != null && responseCode == 9)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseenteralias].Result;
            else if (commitResult != null && responseCode == 10)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseenterpaymenttype].Result;
            else if (commitResult != null && responseCode == 11)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Thisreservationalreadycommitedbutwaitingpayment].Result;
            else if (commitResult != null && responseCode == 12)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseentercorrectpaymenttype].Result;
            else if (commitResult != null && responseCode == -1)
                return commitResult;

            else if (commitResult != null && responseCode == 13)
                commitResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                commitResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            //bookingCode = "XYUU78";
            return commitResult;
        }
        public booleanResult verfiyID(string ID, string IDtype, string mobileNumber)
        {

            booleanResult resp = new booleanResult();
            resp.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return resp;
        }
        public booleanResult cancelReservation(string MSISDN)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            booleanResult resp = new booleanResult();
            int responseCode;
            resp.result = numberBookingObj.cancelReservation(MSISDN, out responseCode);
            if (responseCode == 0)
                resp.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == 1)
                resp.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
            else if (responseCode == 2)
                resp.Response = (new ValidationMsg())[ResponseCode.YouCantCancelCommitedReservation].Result;
            else if (responseCode == 5)
                resp.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
            else
                resp.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;


            //  resp.Result = cancelreservation;
            return resp;
        }
        public booleanResult cancelReservationByBookingCode(string BookingCode)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            booleanResult resp = new booleanResult();
            int responseCode;
            resp.result = numberBookingObj.cancelReservationByBookingCode(BookingCode, out responseCode);
            if (responseCode == 0)
                resp.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == 1)
                resp.Response = (new ValidationMsg())[ResponseCode.IllegalFormatForPhoneNumber].Result;
            else if (responseCode == 2)
                resp.Response = (new ValidationMsg())[ResponseCode.YouCantCancelCommitedReservation].Result;
            else if (responseCode == 5)
                resp.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
            else
                resp.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;


            //  resp.Result = cancelreservation;
            return resp;
        }
        public booleanResult sendEmail(string MSISDN)
        {
            booleanResult resp = new booleanResult();
            string[] destinationEmailAddressList = null;
            string subject = "";
            string body = "";

            NumberBooking numberBookingObj = new NumberBooking();
            resp.result = numberBookingObj.sendEmail(MSISDN, destinationEmailAddressList, subject, body);
            if (resp.result)
                resp.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                resp.Response = (new ValidationMsg())[ResponseCode.UnkonwnError].Result;

            // resp.Result = sendemail;
            return resp;
        }
        public booleanResult sendSMS(string MSISDN)
        {
            booleanResult resp = new booleanResult();
            string message = "";
            NumberBooking numberBookingObj = new NumberBooking();
            bool sendsMs = numberBookingObj.sendSMS(MSISDN, message, false);
            resp.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return resp;
        }

        public booleanResult sendSMSWithLimited(string MSISDN, string message, bool isLatin)
        {
            booleanResult resp = new booleanResult();

            string userip = HttpContext.Current.Items["UserIP"].ToString();
            NumberBooking numberBookingObj = new NumberBooking();
            int resposeCode = 2;
            bool sendsMs = numberBookingObj.sendSMSWithLimited(MSISDN, message, userip, false, out resposeCode);
            if (sendsMs)
            {
                if (resposeCode == 0)
                {
                    resp.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    resp.result = true;
                }
                else
                {
                    resp.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    resp.result = false;
                }
            }
            else
            {
                if (resposeCode == 1)
                {
                    resp.Response =
                        (new ValidationMsg())[ResponseCode.youhavereachedthemaximumnumberofSMSmessagesperIP].Result;
                    resp.result = false;
                }
                else if (resposeCode == 3)
                {
                    resp.Response =
                        (new ValidationMsg())[ResponseCode.youhavereachedthemaximumnumberofSMSmessagesperdestination]
                            .Result;
                    resp.result = false;
                }
                else
                {

                    resp.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    resp.result = false;
                }
            }

            return resp;
        }
        public ResponseResult replacePhoneNumber(string oldPhoneNumber, string newPhoneNumber, string bookingCode)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            bool replacephonenumber = numberBookingObj.replacePhoneNumber(oldPhoneNumber, newPhoneNumber, bookingCode);
            ResponseResult resp = (new ValidationMsg())[ResponseCode.Success].Result;
            //  resp.Result = replacephonenumber;
            return resp;
        }
        public LookUpResponse getLookUps(string lang)
        {
            LookUpResponse lookups = new LookUpResponse();
            NumberBooking numberBookingObj = new NumberBooking();
            lookups.lookup = numberBookingObj.getLooKups(lang);
            lookups.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            //  resp.Result = getlookups;
            return lookups; //.Result =new List<LookUpObject> { new LookUpObject { lookupType = LookUpType.city, lookup = new List<LooKUps> { new LooKUps { Text = "MAKAH", Value = "1" } } } };
        }
        public CitiesResponce GetCities(string Lang)
        {
            int Result;
            CitiesResponce CitiesResponceObj = new CitiesResponce();
            NumberBooking numberBookingObj = new NumberBooking();
            CitiesResponceObj = numberBookingObj.GetCities(Lang, out Result);

            if (Result == 0)
            {
                CitiesResponceObj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (Result == 1 || Result == 2)
            {
                CitiesResponceObj.Response = (new ValidationMsg())[ResponseCode.NoRecordFound].Result;
            }
            else
            {
                CitiesResponceObj.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
            }

            return CitiesResponceObj;

        }


        public booleanResult ConfirmCommitReservation(string orderId, string status)
        {
            NumberBooking numberBookingObj = new NumberBooking();
            booleanResult Reservation = new booleanResult();
            int responseCode = 0;

            Reservation.result = numberBookingObj.ConfirmCommitReservation(orderId, status, out responseCode);

            if (Reservation != null && responseCode == 1)
                Reservation.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            else if (Reservation != null && responseCode == 2)
                Reservation.Response = (new ValidationMsg())[ResponseCode.pleasecalltheextendreservationmethodsfirst].Result;
            else if (Reservation != null && responseCode == 3)
                Reservation.Response = (new ValidationMsg())[ResponseCode.thisreservationalreadycommited].Result;
            else if (Reservation != null && responseCode == 5)
                Reservation.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
            else if (Reservation != null && responseCode == 7)
                Reservation.Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result;
            else
                Reservation.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return Reservation;
        }

        public ReservationInfoResponse GetReservedNumbers(string idNumber, idType idType)
        {
            ReservationInfoResponse Response = new ReservationInfoResponse();
            NumberBooking numberBookingObj = new NumberBooking();
            Response.ListResult = numberBookingObj.GetReservedNumbers(idNumber, idType);
            if (Response.ListResult != null && Response.ListResult.Count > 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                Response.Response.IsSuccess = true;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                Response.Response.IsSuccess = false;
            }
            return Response;
        }
        public ReservationResponse GetReservedNumber(string idNumber, idType idType, string bookingCode, string DealerCode)
        {
            ReservationResponse ReservationResponse = new ReservationResponse();
            NumberBooking numberBookingObj = new NumberBooking();
            LP.WSC.BusinessLogic.ExtendedService.DealerHasRightResponse oDealerResponse = BusinessLogic.ExtendedService.DealerHasRightResponse.DealerNotFound;
            ReservationResponse.result = numberBookingObj.GetReservedNumber(idNumber, idType, bookingCode, DealerCode, out oDealerResponse);
            if (ReservationResponse.result == null)
            {
                if (oDealerResponse == BusinessLogic.ExtendedService.DealerHasRightResponse.No)
                {
                    ReservationResponse.Response = (new ValidationMsg())[ResponseCode.DealerDoesNotHavePermission].Result;
                    ReservationResponse.Response.IsSuccess = false;
                }
                else if (oDealerResponse == BusinessLogic.ExtendedService.DealerHasRightResponse.DealerNotFound)
                {
                    ReservationResponse.Response = (new ValidationMsg())[ResponseCode.DealerCodeNotFound].Result;
                    ReservationResponse.Response.IsSuccess = false;
                }
                else
                {
                    ReservationResponse.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                    ReservationResponse.Response.IsSuccess = false;
                }

            }

            else
            {
                ReservationResponse.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                ReservationResponse.Response.IsSuccess = true;
            }

            return ReservationResponse;
        }

        public ReservationByBookingCode GetReservedNumberByBookingCode(string bookingCode)
        {
            ReservationByBookingCode ReservationByBookingCodeObj = new ReservationByBookingCode();
            NumberBooking numberBookingObj = new NumberBooking();

            ReservationByBookingCodeObj = numberBookingObj.GetReservedNumberByBookingCode(bookingCode);
            if (ReservationByBookingCodeObj != null)
            {
                ReservationByBookingCodeObj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                ReservationByBookingCodeObj.Response.IsSuccess = true;
            }
            else
            {
                ReservationByBookingCodeObj = new ReservationByBookingCode();
                ReservationByBookingCodeObj.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                ReservationByBookingCodeObj.Response.IsSuccess = false;
            }
            return ReservationByBookingCodeObj;
        }


        public ReservationByBookedNumberID GetReservedNumberByBookedNumberID(int bookedNumberID)
        {
            ReservationByBookedNumberID ReservationByBookedNumberIDObj = new ReservationByBookedNumberID();
            NumberBooking numberBookingObj = new NumberBooking();

            ReservationByBookedNumberIDObj = numberBookingObj.GetReservedNumberByBookedNumberID(bookedNumberID);
            if (ReservationByBookedNumberIDObj != null)
            {
                ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                ReservationByBookedNumberIDObj.Response.IsSuccess = true;
            }
            else
            {
                ReservationByBookedNumberIDObj = new ReservationByBookedNumberID();
                ReservationByBookedNumberIDObj.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
                ReservationByBookedNumberIDObj.Response.IsSuccess = false;
            }
            return ReservationByBookedNumberIDObj;
        }

        public booleanResult ReturnVanityNumber(string reservationCode)
        {
            booleanResult Result = new booleanResult();
            NumberBooking numberBookingObj = new NumberBooking();
            int VanityNumber = numberBookingObj.ReturnVanityNumber(reservationCode);
            if (VanityNumber == 1)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.RefundPeriodHasBeenExpired].Result;
                return Result;
            }
            else if (VanityNumber == 2)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.thisNumberIsAlreadyActivated].Result;
                return Result;
            }
            else if (VanityNumber == 3)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.thisNumberNotCommitted].Result;
                return Result;
            }
            else if (VanityNumber == 4)
            {
                Result.result = true;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (VanityNumber == 5)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Result;
            }
            else if (VanityNumber == 6)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.RefundWasRefused].Result;
                return Result;
            }
            else if (VanityNumber == 7)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentRefundError].Result;
                return Result;
            }
            else
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Result;
            }
        }

        public booleanResult ReturnVanityNumberWithReason(string reservationCode, string returnByUser, string returnReason)
        {
            booleanResult Result = new booleanResult();
            NumberBooking numberBookingObj = new NumberBooking();
            int VanityNumber = numberBookingObj.ReturnVanityNumberWithReason(reservationCode, returnByUser, returnReason);
            if (VanityNumber == 1)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.RefundPeriodHasBeenExpired].Result;
                return Result;
            }
            else if (VanityNumber == 2)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.thisNumberIsAlreadyActivated].Result;
                return Result;
            }
            else if (VanityNumber == 3)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.thisNumberNotCommitted].Result;
                return Result;
            }
            else if (VanityNumber == 4)
            {
                Result.result = true;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (VanityNumber == 5)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Result;
            }
            else if (VanityNumber == 6)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.RefundWasRefused].Result;
                return Result;
            }
            else if (VanityNumber == 7)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentRefundError].Result;
                return Result;
            }
            else
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Result;
            }
        }

        public ReturnReasonResult GetReturnReasons()
        {
            ReturnReasonResult ReturnReasonsObj = new ReturnReasonResult();
            NumberBooking numberBookingObj = new NumberBooking();
            ReturnReasonsObj = numberBookingObj.GetReturnReasons();
            if (ReturnReasonsObj != null)
            {
                ReturnReasonsObj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                ReturnReasonsObj.Response.IsSuccess = true;
            }
            else
            {
                ReturnReasonsObj.Response = (new ValidationMsg())[ResponseCode.NoRecordFound].Result;
                ReturnReasonsObj.Response.IsSuccess = false;
            }
            return ReturnReasonsObj;
        }


        public booleanResult ExtendReservations(string bookingCode, int ExtendDays)
        {
            booleanResult Result = new booleanResult();
            NumberBooking numberBookingObj = new NumberBooking();
            bool val = numberBookingObj.ExtendReservations(bookingCode, ExtendDays);
            if (val)
            {
                Result.result = true;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Result;
            }

        }
        public booleanResult PayForReservedNumber(string BookingCode, string ReceiptNumber)
        {

            booleanResult Result = new booleanResult();
            NumberBooking numberBookingObj = new NumberBooking();
            bool val = numberBookingObj.PayForReservedNumber(BookingCode, ReceiptNumber);
            if (val)
            {
                Result.result = true;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Result;
            }


        }

        public booleanResult UpdateBookingStatus(string BookingCode)
        {
            booleanResult Result = new booleanResult();
            NumberBooking numberBookingObj = new NumberBooking();
            int responseCode = 0;
            bool value = numberBookingObj.UpdateBookingStatus(BookingCode, out responseCode);
            if (responseCode == 0)
            {
                Result.result = true;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (responseCode == 1)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.BookedNumberNotExistOrNotCommited].Result;
                return Result;
            }
            else if (responseCode == 2)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.NumberAlreadyChanged].Result;
                return Result;
            }
            else
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Result;
            }

        }

        public booleanResult UpdateRedemptionStatus(string BookingCode, string DealerCode, LP.WSC.DataContracts.RedemptionChannel Channel)
        {
            booleanResult Result = new booleanResult();
            NumberBooking numberBookingObj = new NumberBooking();
            int responseCode = 0;
            bool value = numberBookingObj.UpdateRedemptionStatus(BookingCode, DealerCode, Channel, out responseCode);
            if (responseCode == 0)
            {
                Result.result = true;
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Result;
            }
            else if (responseCode == 1)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.BookedNumberNotExistOrNotCommited].Result;
                return Result;
            }
            else if (responseCode == 2)
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.NumberAlreadyChanged].Result;
                return Result;
            }
            else
            {
                Result.result = false;
                Result.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                return Result;
            }

        }


        public booleanResult ResendBookingCodes(string IdNumber, string Email)
        {
            var resp = new booleanResult{result = false};
            int response;
            var numberBookingObj = new NumberBooking();
            bool resendBookingCodesObj = numberBookingObj.ResendBookingCodes(IdNumber, Email, out response);
            if (resendBookingCodesObj && response == 0)
            {
                resp.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                resp.result = true;
            }
            else if (response == 2) resp.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            else if (response == 3) resp.Response = (new ValidationMsg())[ResponseCode.EmailDoesNotMatchIdorIdNotUsed].Result;
            else if (response == 4) resp.Response = (new ValidationMsg())[ResponseCode.YoureachedthemaxofResendOfEmailAndSms].Result;
            else resp.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
            return resp;
        }

        public booleanResult UpdateWorkFlowTransactionsesStatus(int recordid, bool status)
        {
            var response = new booleanResult { result = false };
            var numberBookingObj = new NumberBooking();
            bool result = numberBookingObj.UpdateWorkFlowTransactionsesStatus( recordid, status);
            if (result)
            {
                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                response.result = true;
            }
            else response.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
            return response;
        }

        public WorkFlowTransactionsResponse GetAllFlowTransactionses(int numberOfRecord)
        {
            var listOfWorkFlaw = new WorkFlowTransactionsResponse();
            var numberBooking = new NumberBooking();
            listOfWorkFlaw.result = numberBooking.GetAllFlowTransactionses(numberOfRecord);
            if (listOfWorkFlaw.result!=null)
            {
                listOfWorkFlaw.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else listOfWorkFlaw.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
            return listOfWorkFlaw;
        }
    }
}
