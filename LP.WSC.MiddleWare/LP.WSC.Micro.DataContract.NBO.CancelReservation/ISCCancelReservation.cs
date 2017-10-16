using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NBO.CancelReservation
{
    [ServiceContract]
    public interface ISCCancelReservation
    {
        [OperationContract]
        booleanResult CancelReservation(string MSISDN);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelReservation/V1")]
    public interface ICancelReservation
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelReservation?MSISDN={MSISDN}")]
        booleanResult CancelReservation(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelReservation/V2")]
    public interface ICancelReservationV2
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelReservation?MSISDN={MSISDN}")]
        booleanResult CancelReservation(string MSISDN);
    }
    [ServiceContract]
    public interface ISCCancelReservationV3
    {
        [OperationContract]
        booleanResult CancelReservation(string MSISDN);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CancelReservation/V3")]
    public interface ICancelReservationV3
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelReservation?MSISDN={MSISDN}")]
        booleanResult CancelReservation(string MSISDN);
    }

}
