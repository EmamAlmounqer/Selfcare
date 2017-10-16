using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using LP.WSC.DataContracts;
using WCF.Validation.Engine;
using System.ServiceModel.Web;



namespace LP.WSC.DataContracts.ServicesContracts
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "INumberBookingService" in both code and config file together.
    [ServiceContract]
    public interface INumberBookingService : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped)]
        AvailableNumbersResponse GetAvailableNumbersByVanityLevel(string VanityLevel);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        SearchNumbersResponse searchAvailableNumber(string searchNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        AvailableNumbersResponse getFeelingLuckyNumber();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        stringResult initialReservation(string MSISDN, string vanityLevel);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult extendReservation(string bookingCode, string salutation, string name, string nationality, string ID, string IDType, string existingMSISDN, string email, string address, string city, string lang, string province, string subscriptionType);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        CommitResult commitReservation(string bookingCode, string ALIAS,string paymenttypeid, bool requiredDelivery, string landmark, string address, string buildingNumber, string idExpiryDate, string preferableTime, CopyCustomersID objDocument);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult cancelReservation(string MSISDN);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult cancelReservationByBookingCode(string BookingCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        LookUpResponse getLookUps(string lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        CitiesResponce GetCities(string Lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
         booleanResult ConfirmCommitReservation(string orderId, string status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        ReservationInfoResponse GetReservedNumbers(string idNumber, idType idType);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        ReservationResponse GetReservedNumber(string idNumber, idType idType, string bookingCode,string DealerCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        ReservationByBookingCode GetReservationByBookingCode(string bookingCode);

        
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        ReservationByBookedNumberID GetReservedNumberByBookedNumberID(int bookedNumberID);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ReturnVanityNumber(string reservationCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ReturnVanityNumberWithReason(string reservationCode, string returnByUser, string returnReason);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        ReturnReasonResult GetReturnReasons();
        
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult PayForReservedNumber(string BookingCode, string ReceiptNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ExtendReservations(string bookingCode, int ExtendDays);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult UpdateBookingStatus(string BookingCode);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult SendSMS(string desMSISDN, string message, bool isLatin);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult UpdateRedemptionStatus(string BookingCode, string DealerCode, RedemptionChannel Channel);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult ResendBookingCodes(string idNumber, string email);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        booleanResult UpdateWorkFlowTransactionsesStatus(int recordid, bool status);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        WorkFlowTransactionsResponse GetAllFlowTransactionses(int numberOfRecord);
    }
}


