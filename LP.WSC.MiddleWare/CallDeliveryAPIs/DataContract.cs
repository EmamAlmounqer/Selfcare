using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace CallDeliveryAPIs
{
    [Serializable]
    [DataContract]
    public class ResponseResult
    {
        [DataMember]
        public string code { set; get; }
        [DataMember]
        public string message { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CancelatioRequest
    {
        [DataMember]
        public string shipment_id { set; get; }
        [DataMember]
        public string comment { set; get; }

        public string bill_reference_no { set; get; }
        
    }



    [Serializable]
    [DataContract]
    public class PriceDetails
    {
        [DataMember]
        public int base_now { get; set; }
        [DataMember]
        public int base_later { get; set; }
        [DataMember]
        public int cost_per_distance { get; set; }
        [DataMember]
        public string distance_unit { get; set; }
        [DataMember]
        public string currency_code { get; set; }
        [DataMember]
        public int minimum_now { get; set; }
        [DataMember]
        public int minimum_later { get; set; }
        [DataMember]
        public int cost_per_hour { get; set; }
        [DataMember]
        public int cancellation_fee_later { get; set; }
        [DataMember]
        public int cancellation_fee_now { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Product
    {
        [DataMember]
        public int capacity { get; set; }
        [DataMember]
        public string image { get; set; }
        [DataMember]
        public string display_name { get; set; }
        [DataMember]
        public bool availibility_now { get; set; }
        [DataMember]
        public bool availibility_later { get; set; }
        [DataMember]
        public int minimum_time_to_book { get; set; }
        [DataMember]
        public int maximum_time_to_cancel_now { get; set; }
        [DataMember]
        public int maximum_time_to_cancel_later { get; set; }
        [DataMember]
        public PriceDetails price_details { get; set; }
        [DataMember]
        public int product_id { get; set; }
        [DataMember]
        public int display_order { get; set; }
    }


    [Serializable]
    [DataContract]
    public class ProductsResponse : ResponseResult
    {
        [DataMember]
        public List<Product> products { get; set; }
    }

    [Serializable]
    [DataContract]
    public class BookingsResponse : ResponseResult
    {
        [DataMember]
        public string booking_id { get; set; }
        [DataMember]
        public string surge_multiplier { get; set; }
        [DataMember]
        public int Courier { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PickupDetails
    {
        [DataMember]
        public double longitude { get; set; }
        [DataMember]
        public double latitude { get; set; }
        [DataMember]
        public string nickname { get; set; }
    }
    [Serializable]
    [DataContract]
    public class DropoffDetails
    {
        [DataMember]
        public double longitude { get; set; }
        [DataMember]
        public double latitude { get; set; }
        [DataMember]
        public string nickname { get; set; }
    }
    [Serializable]
    [DataContract]
    public class CustomerDetails
    {
        [DataMember]
        public string uuid { get; set; }
        [DataMember]
        public string name { get; set; }
        [DataMember]
        public string email { get; set; }
        [DataMember]
        public string phone_number { get; set; }
    }

    [Serializable]
    [DataContract]
    public class BookingsPostData
    {
        [DataMember]
        public int product_id { get; set; }
        [DataMember]
        public PickupDetails pickup_details { get; set; }
        [DataMember]
        public DropoffDetails dropoff_details { get; set; }
        [DataMember]
        public string driver_notes { get; set; }
        [DataMember]
        public string booking_type { get; set; }
        [DataMember]
        public int pickup_time { get; set; }
        [DataMember]
        public string promo_code { get; set; }
        [DataMember]
        public CustomerDetails customer_details { get; set; }
        [DataMember]
        public string surge_confirmation_id { get; set; }
    }
    [Serializable]
    [DataContract]
    public class TripInformationResponse : ResponseResult
    {
        [DataMember]
        public string booking_id { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public int product_id { get; set; }
        [DataMember]
        public string product_name { get; set; }
        [DataMember]
        public VehicleDetails vehicle_details { get; set; }
        [DataMember]
        public DriverDetails driver_details { get; set; }
        [DataMember]
        public PickupDetails pickup_details { get; set; }
        [DataMember]
        public DropoffDetails dropoff_details { get; set; }
        //[DataMember]
        //public long pickup_time { get; set; }
        [DataMember]
        public string promo_code { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Time
    {
        [DataMember]
        public int product_id { get; set; }
        [DataMember]
        public string display_name { get; set; }
        [DataMember]
        public int eta { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TimeResponse : ResponseResult
    {
        [DataMember]
        public List<Time> times { get; set; }
    }

    [Serializable]
    [DataContract]
    public class VehicleDetails
    {
        [DataMember]
        public string model { get; set; }
        [DataMember]
        public string make { get; set; }
        [DataMember]
        public string license_plate { get; set; }
        [DataMember]
        public string color { get; set; }
    }
    [Serializable]
    [DataContract]
    public class DriverDetails
    {
        [DataMember]
        public string driver_name { get; set; }
        [DataMember]
        public string driver_number { get; set; }
        [DataMember]
        public string driver_picture { get; set; }
        [DataMember]
        public string notes_to_driver { get; set; }
    }
    [Serializable]
    [DataContract]
    public class DriverLocationDetails
    {
        [DataMember]
        public double latitude { get; set; }
        [DataMember]
        public double longitude { get; set; }
    }
    [Serializable]
    [DataContract]
    public class TrackInformationResponse : ResponseResult
    {
        [DataMember]
        public int eta { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public VehicleDetails vehicle_details { get; set; }
        [DataMember]
        public DriverDetails driver_details { get; set; }
        [DataMember]
        public DriverLocationDetails driver_location_details { get; set; }
        [DataMember]
        public string cancelation_reason { get; set; }
    }
}

namespace CallDeliveryAPIs.CarryDataContracts
{
    public class BaseResponse
    {
        public string status { get; set; }
        public int carryid { get; set; }
        public string error { get; set; }
        public string ETA { get; set; }
        public int code { get; set; }// would be filled only in case of get ETA.
    }

    public class Request
    {
        public int userid { get; set; }
        public string action { get; set; }
        public string externalid { get; set; }
        public Data data { get; set; }
    }

    public class Data
    {
        public string receiver_location { get; set; }
        public string receiver_address { get; set; }
        public string receiver_contact_name { get; set; }
        public string receiver_contact_number { get; set; }
        public string dispatcher_location { get; set; }
        public string dispatcher_address { get; set; }
        public string dispatcher_contact_number { get; set; }
        public string package_name { get; set; }
        public string package_description { get; set; }
        public string pickup_time { get; set; }
        public string dropoff_time { get; set; }
        public decimal amount_to_collect { get; set; }
        public int vehicle_type { get; set; }
        public string handling_type { get; set; }
        public string cancellation_reason { get; set; }
        public string location { get; set; }
    }


    public class TrackResponse
    {
        public string status { get; set; }
        public Order order { get; set; }
        public string error { get; set; }
        public int code { get; set; }
    }

    public class Order
    {
        public Details details { get; set; }
        public From from { get; set; }
        public To to { get; set; }
        public Driver driver { get; set; }
        public Vehicle vehicle { get; set; }
        public Track track { get; set; }
    }

    public class Details
    {
        public string estimated_pickup_time { get; set; }
        public string estimated_dropoff_time { get; set; }
        public string delivery_code { get; set; }
        public string package_name { get; set; }
        public string description { get; set; }
        public string confirmation_time { get; set; }
        public string order_place_time { get; set; }
        public string payment_method { get; set; }
        public string amount { get; set; }
    }

    public class From
    {
        public string name { get; set; }
        public string contact_no { get; set; }
        public string address { get; set; }
        public string address_extra_details { get; set; }
        public string coordinates { get; set; }
    }

    public class To
    {
        public string name { get; set; }
        public string contact_no { get; set; }
        public string address { get; set; }
        public string address_extra_details { get; set; }
        public string coordinates { get; set; }
    }

    public class Driver
    {
        public string name { get; set; }
        public string phone { get; set; }
        public string profile_image { get; set; }
    }

    public class Vehicle
    {
        public string make { get; set; }
        public string plate_no { get; set; }
        public string type { get; set; }
        public string model { get; set; }
        public string color { get; set; }
    }

    public class Track
    {
        public string is_started { get; set; }
        public string is_pickedup { get; set; }
        public string is_droppedoff { get; set; }
        public string is_returned { get; set; }
        public string cancelation_reason { get; set; }
        public string order_status { get; set; }
        public string actual_pickup_time { get; set; }
        public string actual_dropoff_time { get; set; }
        public string driver_location { get; set; }
        public int driver_eta { get; set; }
    }

    public enum CarryAction
    {
        TrackOrder,
        getETA,
        cancelOrder,
        AddOrder,
        activateOrder,
        AddOrderTest
    }

    public enum CourierType
    {
        Carry = 1,
        Careem = 2,
        STC=3
    }
    public enum DeliveryRequestStatus
    {
        Initial = 1,
        WaitingToAssignToDelivery = 2,
        Confirmed = 3,
        Canceled = 4,
        AutoCanceled = 5,
        OldData = 6
    }

    public enum UIRequestStatus
    {
        NoDeliveryFound = 1,
        Requesting = 2,
        NoDriverAvailable = 3,
        CanceledByDriver = 4,
        NotOperatingInThisArea = 5,
        DeliveryInProgress = 6,
        OutsideDeliveryTime = 7,
        DriverArrived = 8,
        AssigningDriver = 9

    }


    public enum HomeDeliveryStatus
    {
        Requested = 1,
        DriverAssign = 2,
        DriverComing = 3,
        DriverHere = 4,
        Closed = 5,
    }

    public enum ClosingReason
    {
        CanceledByCustomer = 1,
        CanceledByDriver = 2,
        ActivationDone = 3,
        ActivationFailed = 4,
        SimRepalcementDone = 5,
        SimRepalcementFailed = 6,
        TerminatedBySystem = 7,

    }

    [DataContract]
    [Serializable]
    public class ProvinceObject
    {
        [DataMember]
        public Result[] results { get; set; }
        [DataMember]
        public string status { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Result
    {
        [DataMember]
        public Address_Components[] address_components { get; set; }
        [DataMember]
        public string formatted_address { get; set; }
        [DataMember]
        public Geometry geometry { get; set; }
        [DataMember]
        public string place_id { get; set; }
        [DataMember]
        public string[] types { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Geometry
    {
        [DataMember]
        public Location bounds { get; set; }
        [DataMember]
        public Location location { get; set; }
        [DataMember]
        public string location_type { get; set; }
        [DataMember]
        public Viewport viewport { get; set; }
    }

    [DataContract]
    [Serializable]
    public class Location
    {
        [DataMember]
        public float lat { get; set; }
        [DataMember]
        public float lng { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Viewport
    {
        [DataMember]
        public Location northeast { get; set; }
        [DataMember]
        public Location southwest { get; set; }
    }

    [DataContract]
    [Serializable]
    public class Address_Components
    {
        [DataMember]
        public string long_name { get; set; }
        [DataMember]
        public string short_name { get; set; }
        [DataMember]
        public string[] types { get; set; }
    }




    public class activateOrderRequest
    {
        public int userid { get; set; }
        public string action { get; set; }
        public string externalid { get; set; }
        public activateOrderData data { get; set; }
    }

    public class activateOrderData
    {
        public string sim_serial { get; set; }
    }


    [Serializable]
    [DataContract]
    public class activateOrderResult
    {
        [DataMember]
        public string code { set; get; }
        [DataMember]
        public string message { set; get; }
    }



}
namespace CallDeliveryAPIs.STCDataContracts
{
    public class BaseResponse
    {
        public bool is_successful { get; set; }
        public int error_code { get; set; }
        public string error_msg { get; set; }
        public response response { get; set; }
    }

    public class response
    {
        public string shipment_id { get; set; }
       
    }


    [Serializable]
    [DataContract]
    public class activateOrderResult
    {
        [DataMember]
        public string code { set; get; }
        [DataMember]
        public string message { set; get; }
    }

    public class activateOrderData
    {
        public string sim_serial { get; set; }
    }

    public class activateOrderRequest
    {
        public int userid { get; set; }
        public string action { get; set; }
        public string externalid { get; set; }
        public activateOrderData data { get; set; }
    }

    public class Request
    {
        public string organization_code { get; set; }
        public string lmd_code { get; set; }
        public string journey_code { get; set; }
        public string sender_full_name { get; set; }
        public string sender_long { get; set; }
        public string sender_lat { get; set; }
        public string sender_mobile { get; set; }
        public string receiver_full_name { get; set; }
        public string receiver_long { get; set; }
        public string receiver_lat { get; set; }
        public string receiver_mobile { get; set; }
        public string bill_reference_no { get; set; }
        public string bill_amount { get; set; }
        public string collect_amount { get; set; }
        public string items { get; set; }
        public string sender_address { get; set; }
        public string receiver_address { get; set; }
        public string external_otp { get; set; }
        public string notes { get; set; }
        public string sender_email { get; set; }
        public string receiver_email { get; set; }
        public string created_manually { get; set; }
        public string agent_groups { get; set; }
        public string sla_code { get; set; }
        

    }

    public class item
    {
        public string name { get; set; }
        public string serial { get; set; }
        public string price { get; set; }
        public bool requires_scan_before_dispatch { get; set; }
        public bool requires_scan_upon_delivery { get; set; }
        public bool requires_activation { get; set; }
        
    }
    [Serializable]
    [DataContract]
    public class TripInformationResponse : ResponseResult
    {
        [DataMember]
        public string booking_id { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public int product_id { get; set; }
        [DataMember]
        public string product_name { get; set; }
        [DataMember]
        public VehicleDetails vehicle_details { get; set; }
        [DataMember]
        public DriverDetails driver_details { get; set; }
        [DataMember]
        public PickupDetails pickup_details { get; set; }
        [DataMember]
        public DropoffDetails dropoff_details { get; set; }
        //[DataMember]
        //public long pickup_time { get; set; }
        [DataMember]
        public string promo_code { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TrackInformationResponse : ResponseResult
    {
        [DataMember]
        public int eta { get; set; }
        [DataMember]
        public string status { get; set; }
        [DataMember]
        public VehicleDetails vehicle_details { get; set; }
        [DataMember]
        public DriverDetails driver_details { get; set; }
        [DataMember]
        public DriverLocationDetails driver_location_details { get; set; }
        [DataMember]
        public string cancelation_reason { get; set; }
    }

    public enum CourierType
    {
        Carry = 1,
        Careem = 2,
        STC = 3
    }


    [Serializable]
    [DataContract]
    public class STCCancelationResponse : ResponseResult
    {
        [DataMember]
        public bool is_successful { get; set; }
        [DataMember]
        public int error_code { get; set; }
        [DataMember]
        public string error_msg { get; set; }
        [DataMember]
        public dynamic response { get; set; }
       
    }


}