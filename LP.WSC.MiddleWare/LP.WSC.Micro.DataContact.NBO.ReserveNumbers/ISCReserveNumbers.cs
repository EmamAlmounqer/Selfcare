using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.NBO.ReserveNumbers
{
    [ServiceContract]
    public interface ISCReserveNumbers
    {
        [OperationContract]
        ReservationResponse Reservation(string MSISDN,string lang);

        [OperationContract]
        booleanResult ExtendReservations(string MSISDN, int ExtendDays);
    }

    [ServiceContract]
    public interface ISCReserveNumbersV2
    {
        [OperationContract]
        ReservationResponse Reservation(string MSISDN, string lang);

        [OperationContract]
        ReservationRandomDetailsResponse ReservRandomNumber();

        [OperationContract]
        booleanResult ExtendReservations(string MSISDN, int ExtendDays);

        [OperationContract]
        ReservationRandomResponse ReserveRandomForMNP(string externalNumber,int operatorId, string lang);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ReserveNumbers/V1")]
    public interface IReserveNumbers
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
                   ResponseFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Reservation?MSISDN={MSISDN}&lang={lang}")]
        ReservationResponse Reservation(string MSISDN, string lang);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ReserveNumbers/V2")]
    public interface IReserveNumbersV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
                   ResponseFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Reservation?MSISDN={MSISDN}&lang={lang}")]
        ReservationResponse Reservation(string MSISDN, string lang);

        [OperationContract()]
        [WebInvoke(Method = "GET",
                   ResponseFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ReserveRandomForMNP?externalNumber={externalNumber}&operatorId={operatorId}&lang={lang}")]
        ReservationRandomResponse ReserveRandomForMNP(string externalNumber, int operatorId, string lang);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ReservRandomNumber")]
        ReservationRandomDetailsResponse ReservRandomNumber();
    }
}
