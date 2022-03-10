using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NBO.CommitReservation
{
    [ServiceContract]
    public interface ISCCommitReservation
    {
        [OperationContract]
        CommitResult commitReservation(string bookingCode);
        [OperationContract]
        CommitResult commitReservationForMNP(string bookingCode, string externalNumber, int Operator);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CommitReservation/V1")]
    public interface ICommitReservation
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
                   ResponseFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CommitReservation?bookingCode={bookingCode}")]
        CommitResult commitReservation(string bookingCode);
        [OperationContract()]
        [WebInvoke(Method = "GET",
                   ResponseFormat = WebMessageFormat.Json,
                   BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "commitReservationForMNP?bookingCode={bookingCode}&externalNumber={externalNumber}&Operator={Operator}")]
        CommitResult commitReservationForMNP(string bookingCode, string externalNumber, int Operator);
    }
}
