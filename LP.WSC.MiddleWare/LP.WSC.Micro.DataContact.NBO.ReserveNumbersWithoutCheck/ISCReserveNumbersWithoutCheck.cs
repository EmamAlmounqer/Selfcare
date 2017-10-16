using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.NBO.ReserveNumbersWithoutCheck
{
    [ServiceContract]
    public interface ISCReserveNumbersWithoutCheck
    {
        [OperationContract]
        ReservationResponse ReservationWithoutCheck(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ReserveNumbersWithoutCheck/V1")]
    public interface IReserveNumbersWithoutCheck
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
           ResponseFormat = WebMessageFormat.Json,
           BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ReservationWithoutCheck?MSISDN={MSISDN}")]
        ReservationResponse ReservationWithoutCheck(string MSISDN);
    }
}
