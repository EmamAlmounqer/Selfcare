using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using CallDeliveryAPIs;
using CallDeliveryAPIs.CarryDataContracts;

namespace DeliveryService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IDeliveryCalls" in both code and config file together.
    [ServiceContract]
    public interface IDeliveryCommunicator
    {
        [OperationContract]
        ProductsResponse GetAvaiableCars(double longitude, double latitude, int regId);
        [OperationContract]
        BookingsResponse Bookings(int product_id, double longitude, double latitude, string NavigationInstruction, string MobileNumber, int RegId, string email, string customerName, int operation, int bookingId, int SaveDeliveryRequestId, out TripInformationResponse TripInformation, string CustomerID, string PackageDescription, string PackageName,decimal AmountToCollect);
        [OperationContract]
        TripInformationResponse GetTripInformation(string bookingId, int regId);
        [OperationContract]
        TrackInformationResponse GetTrackInformation(string bookingId, int regId);
        [OperationContract]
        TimeResponse GetETAInformation(double start_latitude, double start_longitude, int product_id, int regId);
        [OperationContract]
        ResponseResult BookingCancellation(string bookingId, int regId, string cancellationReason);
        [OperationContract]
        activateOrderResult ActivateOrder(string bookingId, string IMSI, string DealerCode, int regId);
        [OperationContract]
        bool IsTripEnded(string bookingId, int regId);
        //[OperationContract]
        //void UpdateDeliveryRequest(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected);
        [OperationContract]
        bool IsTripCompleted(string bookingId, int regId);


    }

}
