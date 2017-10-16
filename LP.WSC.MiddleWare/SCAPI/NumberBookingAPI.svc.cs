using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.ServiceModel.Web;
using LP.WSC.DataContracts.ServicesContracts;
using LP.WSC.DataContracts;

namespace SCAPI
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "NumberBookingAPI" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select NumberBookingAPI.svc or NumberBookingAPI.svc.cs at the Solution Explorer and start debugging.
    public class NumberBookingAPI : INumberBookingService
    {
        private const string SERVICE_ENDPOINT = "ServiceEndpointNumberBooking";

        private Service<INumberBookingService> service;
        public NumberBookingAPI()
        {
            service = new Service<INumberBookingService>();
        }


        public AvailableNumbersResponse GetAvailableNumbersByVanityLevel(string VanityLevel)
        {
            AvailableNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailableNumbersByVanityLevel(VanityLevel);
            });
            return returnData;
        }

        public SearchNumbersResponse searchAvailableNumber(string searchNumber)
        {
            SearchNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.searchAvailableNumber(searchNumber);
            });
            return returnData;

        }

        public AvailableNumbersResponse getFeelingLuckyNumber()
        {
            AvailableNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.getFeelingLuckyNumber();
            });
            return returnData;

        }

        public stringResult initialReservation(string MSISDN, string vanityLevel)
        {
            stringResult returnData = null;
            service.Use(client =>
            {
                returnData = client.initialReservation(MSISDN, vanityLevel);
            });
            return returnData;
        }

        public booleanResult extendReservation(string bookingCode, string salutation, string name, string nationality, string ID, string IDType, string existingMSISDN, string email, string address, string city, string lang, string province, string subscriptionType)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.extendReservation(bookingCode, salutation, name, nationality, ID, IDType, existingMSISDN, email, address, city, lang, province,subscriptionType);
            });
            return returnData;
        }

        public CommitResult commitReservation(string bookingCode, string ALIAS, string paymenttypeid, bool requiredDelivery, string landmark, string address, string buildingNumber, string idExpiryDate, string preferableTime, CopyCustomersID objDocument)
        {
            CommitResult returnData = null;
            service.Use(client =>
            {
                returnData = client.commitReservation(bookingCode, ALIAS, paymenttypeid, requiredDelivery, landmark, address, buildingNumber, idExpiryDate, preferableTime, objDocument);
            });
            return returnData;
        }


        public booleanResult cancelReservation(string MSISDN)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.cancelReservation(MSISDN);
            });
            return returnData;
        }

        public booleanResult cancelReservationByBookingCode(string BookingCode)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.cancelReservationByBookingCode(BookingCode);
            });
            return returnData;
        }

      


        public LookUpResponse getLookUps(string lang)
        {
            LookUpResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.getLookUps(lang);
            });
            return returnData;

        }


        public CitiesResponce GetCities(string Lang)
        {
            CitiesResponce returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCities(Lang);
            });
            return returnData;

        }

        public booleanResult ConfirmCommitReservation(string orderId, string status)
        {

            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmCommitReservation(orderId, status);
            });
            return returnData;
        }

        public ReservationInfoResponse GetReservedNumbers(string idNumber, idType idType)
        {

            ReservationInfoResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetReservedNumbers(idNumber, idType);
            });
            return returnData;
        }

        public ReservationResponse GetReservedNumber(string idNumber, idType idType, string bookingCode, string DealerCode)
        {

            ReservationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetReservedNumber(idNumber, idType, bookingCode, DealerCode);
            });
            return returnData;
        }

        public ReservationByBookingCode GetReservationByBookingCode(string bookingCode)
        {
            ReservationByBookingCode returnData = null;
            service.Use(client =>
            {
                returnData = client.GetReservationByBookingCode(bookingCode);
            });
            return returnData;
        }

        public ReservationByBookedNumberID GetReservedNumberByBookedNumberID(int bookedNumberID)
        {
            ReservationByBookedNumberID returnData = null;
            service.Use(client =>
            {
                returnData = client.GetReservedNumberByBookedNumberID(bookedNumberID);
            });
            return returnData;
        }


        public booleanResult ExtendReservations(string bookingCode, int ExtendDays)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ExtendReservations(bookingCode, ExtendDays);
            });
            return returnData;
        }

        public booleanResult PayForReservedNumber(string BookingCode, string ReceiptNumber)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.PayForReservedNumber(BookingCode, ReceiptNumber);
            });
            return returnData;
        }

        public booleanResult ReturnVanityNumber(string reservationCode)
        {

            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ReturnVanityNumber(reservationCode);
            });
            return returnData;
        }
        public booleanResult ReturnVanityNumberWithReason(string reservationCode, string returnByUser, string returnReason)
        {

            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ReturnVanityNumber(reservationCode);
            });
            return returnData;
        }

        public ReturnReasonResult GetReturnReasons()
        {

            ReturnReasonResult returnData = null;
            service.Use(client =>
            {
                returnData = client.GetReturnReasons();
            });
            return returnData;
        }
        public booleanResult UpdateBookingStatus(string BookingCode)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateBookingStatus(BookingCode);
            });
            return returnData;
        }

        public booleanResult SendSMS(string desMSISDN, string message, bool isLatin)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.SendSMS(desMSISDN, message, isLatin);
            });
            return returnData;
        }

        public booleanResult UpdateRedemptionStatus(string BookingCode, string DealerCode, RedemptionChannel Channel)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateRedemptionStatus(BookingCode, DealerCode, Channel);
            });
            return returnData;
        }

        public WCF.Validation.Engine.ModelState ModelState
        {
            get;
            set;
        }


        public booleanResult ResendBookingCodes(string idNumber, string email)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.ResendBookingCodes(idNumber, email);
            });
            return returnData;
        }


        public booleanResult UpdateWorkFlowTransactionsesStatus(int recordid, bool status)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.UpdateWorkFlowTransactionsesStatus(recordid, status);
            });
            return returnData;
        }

        public WorkFlowTransactionsResponse GetAllFlowTransactionses(int numberOfRecord)
        {
            WorkFlowTransactionsResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAllFlowTransactionses(numberOfRecord);
            });
            return returnData;
        }
    }
}
