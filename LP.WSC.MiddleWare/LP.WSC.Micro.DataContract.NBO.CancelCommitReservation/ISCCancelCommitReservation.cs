using System.ServiceModel;
using System.ServiceModel.Web;


namespace LP.WSC.Micro.DataContract.NBO.CancelCommitReservation
{
    [ServiceContract]
    public interface ISCCancelCommitReservation
    {
        [OperationContract]
        booleanResult CancelCommitReservation(string bookingCode);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelCommitReservation/V1")]
    public interface ICancelCommitReservation
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelCommitReservation?bookingCode={bookingCode}")]
        booleanResult CancelCommitReservation(string bookingCode);
    }
    [ServiceContract]
    public interface ISCCancelCommitReservationV2
    {
        [OperationContract]
        booleanResult CancelCommitReservation(string bookingCode);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelCommitReservation/V2")]
    public interface ICancelCommitReservationV2
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelCommitReservation?bookingCode={bookingCode}")]
        booleanResult CancelCommitReservation(string bookingCode);
    }
}
