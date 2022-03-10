using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NBO.CommitReservationWithoutCheck
{
     [ServiceContract]
    public interface ISCCommitReservationWithoutCheck
    {
         [OperationContract]
         CommitResult commitReservationWithoutCheck(string bookingCode);
    }
     [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CommitResrevationWithoutCheck/V1")]
     public interface ICommitResrevationWithoutCheck
     {
         [OperationContract()]
         [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "commitReservationWithoutCheck?bookingCode={bookingCode}")]
         CommitResult commitReservationWithoutCheck(string bookingCode);
     }
}
