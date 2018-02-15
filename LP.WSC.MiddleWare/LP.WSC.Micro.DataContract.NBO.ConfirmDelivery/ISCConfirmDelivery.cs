using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NBO.ConfirmDelivery
{
    [ServiceContract]
    public interface ISCConfirmDelivery
    {
        [OperationContract]
        ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation, bool customerHasSIM);
        [OperationContract]
        ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason);
        [OperationContract]
        CancelDeliveryOnlinePaymentResponse CancelDeliveryOnlinePayment(string deliverybookingID,string CVV, string reason);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/ConfirmDelivery/V1")]
    public interface IConfirmDelivery
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmDeliverSIMNow?longitude={longitude}&latitude={latitude}&navigationInstruction={navigationInstruction}&mobileNumber={mobileNumber}&customerName={customerName}&operation={operation}&customerHasSIM={customerHasSIM}")]
        ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation, bool customerHasSIM);

        [OperationContract()]
        [WebInvoke(Method = "GET",
       ResponseFormat = WebMessageFormat.Json,
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmDeliverSIMNowCancellation?deliverybookingID={deliverybookingID}&reason={reason}")]
        ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelDeliveryOnlinePayment?deliverybookingID={deliverybookingID}&CVV={CVV}&reason={reason}")]
        CancelDeliveryOnlinePaymentResponse CancelDeliveryOnlinePayment(string deliverybookingID, string CVV, string reason);
    }
}
