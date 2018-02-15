using LP.WSC.Micro.DataContact.Connect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.NBO.ConfirmDelivery;

namespace LP.WSC.ServiceAPIHost.RestWrapper.ConfirmDelivery
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ConfirmDelivery/V1")]
    public interface IConfirmDelivery
    {
        //[OperationContract()]
        //[WebInvoke(Method = "GET",
        // ResponseFormat = WebMessageFormat.Json,
        // BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmDeliverSIMNow?longitude={longitude}&latitude={latitude}&navigationInstruction={navigationInstruction}&mobileNumber={mobileNumber}&customerName={customerName}&operation={operation}")]
        //ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation);

        [OperationContract()]
        [WebInvoke(Method = "GET",
       ResponseFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmDeliverSIMNowCancellation?deliverybookingID={deliverybookingID}&reason={reason}")]
        ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ConfirmDelivery/V2")]
    public interface IConfirmDeliveryV2
    {
        //[OperationContract()]
        //[WebInvoke(Method = "GET",
        //ResponseFormat = WebMessageFormat.Json,
        //BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmDeliverSIMNow?longitude={longitude}&latitude={latitude}&navigationInstruction={navigationInstruction}&mobileNumber={mobileNumber}&customerName={customerName}&operation={operation}")]
        //ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation);


        [OperationContract()]
        [WebInvoke(Method = "GET",
       ResponseFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmDeliverSIMNowCancellation?deliverybookingID={deliverybookingID}&reason={reason}")]
        ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason);
    }
}
