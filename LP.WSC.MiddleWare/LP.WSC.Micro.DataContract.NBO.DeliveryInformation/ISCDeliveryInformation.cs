using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NBO.DeliveryInformation
{
    [ServiceContract]
    public interface ISCDeliveryInformation
    {
        [OperationContract]
        GetDeliveryTripInformationResponse GetDeliverSIMTripInformation(string deliveryBookingID);
        [OperationContract]
        GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking(string deliveryBookingID);
        [OperationContract]
        GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/DeliveryInformation/V1")]
    public interface IDeliveryInformation
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetDeliverSIMTripInformation?deliveryBookingID={deliveryBookingID}")]
        GetDeliveryTripInformationResponse GetDeliverSIMTripInformation(string deliveryBookingID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetDeliverSIMTripTracking?deliveryBookingID={deliveryBookingID}")]
        GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking(string deliveryBookingID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetETAforDeliverSIMNow?longitude={longitude}&latitude={latitude}")]
        GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude);
    }
}
