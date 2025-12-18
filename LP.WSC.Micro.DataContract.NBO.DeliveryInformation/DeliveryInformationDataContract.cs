using System;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.NBO.DeliveryInformation
{
    [Serializable]
    [DataContract]
    public class GetDeliveryTripInformationResponse : ReturnResponse
    {
        [DataMember]
        public string NavigationInstructions { set; get; }
        [DataMember]
        public string MobileNumber { set; get; }
        [DataMember]
        public string DeliveryBookingId { set; get; }
        [DataMember]
        public string CancellationFees { set; get; }
        [DataMember]
        public double Longitude { set; get; }
        [DataMember]
        public double Latitude { set; get; }
        [DataMember]
        public vehicleDetails VehicleDetails { set; get; }
        [DataMember]
        public DriverDetails DriverDetails { set; get; }
        [DataMember]
        public string CustomerName { set; get; }
        [DataMember]
        public int? Operation { set; get;}

    }
    [Serializable]
    [DataContract]
    public class vehicleDetails
    {
        [DataMember]
        public string Model { set; get; }
        [DataMember]
        public string Make { set; get; }
        [DataMember]
        public string Color { set; get; }
        [DataMember]
        public string LicensePlate { set; get; }
    }
    [Serializable]
    [DataContract]
    public class DriverDetails
    {
        [DataMember]
        public string DriverPhoneNumber { set; get; }
         [DataMember]
         public string DriverName { set; get; }
         [DataMember]
         public string DriverImage { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetDeliveryTripTrackingResponse : ReturnResponse
    {
        [DataMember]
        public int ETA { set; get; }
        [DataMember]
        public string Status { set; get; }
        [DataMember]
        public double Longitude { set; get; }
        [DataMember]
        public double Latitude { set; get; }
        [DataMember]
        public bool DisableCancelDelivery { set; get; }
    }
    [Serializable]
    [DataContract]
    public class GetnearestdriverfordelivernowResponse : ReturnResponse
    {
        [DataMember]
        public int ETA { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPendingDeliveryResponse : ReturnResponse
    {
        [DataMember]
        public int DeliveryRequestId { set; get; }
        [DataMember]
        public string DeliveryBookingId { set; get; }
    }


    [Serializable]
    [DataContract]
    public class EndDeliveryResponse : ReturnResponse
    {
     
    }

    [Serializable]
    [DataContract]
    public class GetDeliveryAddressResponse : ReturnResponse
    {
        [DataMember]
        public double Latitude { get; set; }
        [DataMember]
        public double Longitude { get; set; }
        [DataMember]
        public string MobileNumber { get; set; }
        [DataMember]
        public string AddressDetails { get; set; }
        [DataMember]
        public string CustomerName { get; set; }
        [DataMember]
        public string NavigationInstructions { get; set; }
    }
}
