using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using LP.WSC.DataContracts;

using System.ServiceModel.Web;
using WCF.Validation.Engine;

namespace LP.WSC.DataContracts.ServicesContracts.Restful
{   
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "INumberBookingService" in both code and config file together.
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI")]
    public interface INumberBookingRESTService : IHasModelStateService
    {
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
            UriTemplate = "GetAvailableNumbersByVanityLevel?vanitylevel={vanitylevel}")]
        AvailableNumbersResponse GetAvailableNumbersByVanityLevel(string VanityLevel);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
    UriTemplate = "searchAvailableNumber?searchNumber={searchNumber}")]
        SearchNumbersResponse searchAvailableNumber(string searchNumber);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "getFeelingLuckyNumber")]
        AvailableNumbersResponse getFeelingLuckyNumber();
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "initialReservation?MSISDN={MSISDN}&VanityLevel={VanityLevel}")]
        stringResult initialReservation(string MSISDN, string vanityLevel);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "extendReservation?bookingCode={bookingCode}&salutation={salutation}&Name={Name}&nationality={nationality}&ID={ID}&IDType={IDType}&existingMSISDN={existingMSISDN}&email={email}&address={address}&city={city}&lang={lang}&province={province}&subscriptionType={subscriptionType}")]
        booleanResult extendReservation(string bookingCode, string salutation, string name, string nationality, string ID, string IDType, string existingMSISDN, string email, string address, string city, string lang, string province, string subscriptionType);
        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "POST", ResponseFormat = WebMessageFormat.Json, RequestFormat = WebMessageFormat.Json,
UriTemplate = "commitReservation?bookingCode={bookingCode}&ALIAS={ALIAS}&PaymentType={PaymentType}&requiredDelivery={requiredDelivery}&landmark={landmark}&address={address}&buildingNumber={buildingNumber}&idExpiryDate={idExpiryDate}&preferableTime={preferableTime}")]
        CommitResult commitReservation(string bookingCode, string ALIAS, string paymenttype, bool requiredDelivery, string landmark, string address, string buildingNumber, string idExpiryDate, string preferableTime, CopyCustomersID objDocument);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "cancelReservation?MSISDN={MSISDN}")]
        booleanResult cancelReservation(string MSISDN);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "cancelReservationByBookingCode?BookingCode={BookingCode}")]
        booleanResult cancelReservationByBookingCode(string BookingCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "getLookUps?lang={lang}")]
        LookUpResponse getLookUps(string lang);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "GetCities?lang={lang}")]
        CitiesResponce GetCities(string Lang);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "ConfirmCommitReservation?orderId={orderId}&status={status}")]
        booleanResult ConfirmCommitReservation(string orderId, string status);

        //        [FaultContract(typeof(ValidationFault))]
        //        [OperationContract]
        //        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        //UriTemplate = "GetReservedNumbers?idNumber={idNumber}&idType={idType}")]
        //        ReservationInfoResponse GetReservedNumbers(string idNumber, idType idType);

        //        [FaultContract(typeof(ValidationFault))]
        //        [OperationContract]
        //        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        //UriTemplate = "GetReservedNumber?idNumber={idNumber}&idType={idType}&bookingCode={bookingCode}")]
        //        ReservationResponse GetReservedNumber(string idNumber, idType idType, string bookingCode);

        //        [FaultContract(typeof(ValidationFault))]
        //        [OperationContract]
        //        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        //UriTemplate = "ReturnVanityNumber?reservationCode={reservationCode}")]
        //        booleanResult ReturnVanityNumber(string reservationCode);


        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
UriTemplate = "UpdateBookingStatus?BookingCode={BookingCode}")]
        booleanResult UpdateBookingStatus(string BookingCode);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "SendSMS?desMSISDN={desMSISDN}&message={message}&isLatin={isLatin}")]
        booleanResult SendSMS(string desMSISDN, string message, bool isLatin);

        [FaultContract(typeof(ValidationFault))]
        [OperationContract]
        [WebInvoke(Method = "GET", ResponseFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
        UriTemplate = "ResendBookingCodes?idNumber={idNumber}&email={email}")]
        booleanResult ResendBookingCodes(string idNumber, string email);
    }
}

