using LP.WSC.Micro.DataContact.Connect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.NBO.DeliveryInformation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.DeliveryInformation
{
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
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/DeliveryInformation/V2")]
    public interface IDeliveryInformationV2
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
