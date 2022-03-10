using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Globalization;
using CallDeliveryAPIs.CarryDataContracts;
namespace CallDeliveryAPIs
{
    public class Carry : BaseCourier
    {
        static string _dateFromat = "dd/MM/yyyy hh:mm:ss tt"; //Config
        static int _userId = 48520;
        static string _cancellationReason = "1";

         static Carry()
        {
            _dateFromat = ConfigurationManager.AppSettings["dateFromat"];
            _userId = int.Parse(ConfigurationManager.AppSettings["userId"]);
            _cancellationReason = ConfigurationManager.AppSettings["cancellationReason"];
        }

       // Request request = new Request()
       //{
       //    action = "AddOrder",
       //    externalid = Guid.NewGuid().ToString(),
       //    userid = 48520,//config
       //    data = new Data()
       //    {
       //        amount_to_collect = 0,
       //        dispatcher_address = "VM Stores",
       //        dispatcher_contact_number = "971524773347",
       //        dispatcher_location = "25.0601976,55.2093505",
       //        dropoff_time = DateTime.Now.ToString(dateFromat),
       //        handling_type = "[]",
       //        package_description = "SIM Activation",
       //        package_name = "VM Activation KIT",
       //        pickup_time = DateTime.Now.ToString(dateFromat),
       //        receiver_address = "Tecom , The one tower",
       //        receiver_contact_name = "Ala'aldin",
       //        receiver_contact_number = "971558195681",
       //        receiver_location = "25.060197,55.2093505",
       //        location = "25.060197,55.2093505", // needed onlt for Get ETA
       //        vehicle_type = 1,
       //        cancellation_reason = "1" // Needed Only for Cancel order
       //    }
       //};


        //   request.action = "AddOrder";
        //var response = CallDeliveryAPIs.CarryIntegration.CallAPI(request);

        //request.action = "TrackOrder";
        //var response2 = CallDeliveryAPIs.CarryIntegration.TrackOrder(request);

        //request.action = "getETA";
        //var response3 = CallDeliveryAPIs.CarryIntegration.CallAPI(request);

        //request.action = "cancelOrder";
        //var response4 = CallDeliveryAPIs.CarryIntegration.CallAPI(request);

        public override ProductsResponse GetAvaiableCars(double longitude, double latitude, int regId)
        {
            ProductsResponse response = new ProductsResponse() { products = new List<Product>() };
            response.products.Add(new Product());
            response.products[0].product_id = 0;
            return response;
        }

        public override BookingsResponse Bookings(int product_id, double longitude, double latitude, string NavigationInstruction, string MobileNumber, int RegId, string email, string customerName,string PackageDescription,string PackageName,decimal AmountToCollect,int SaveDeliveryRequestId)
        {
            string _package_description;
            string _package_name;
            string BookingId = Guid.NewGuid().ToString();
            if(PackageDescription!=null && PackageName!=null)
            {
                _package_description = PackageDescription;
                _package_name = PackageName;
            }
            else
            {
                _package_description = "SIM Activation";
                _package_name = "VM Activation KIT";
            }

            Request request = new Request()
            {
                externalid = BookingId,
                userid = _userId,
                action = CarryAction.AddOrderTest.ToString(),
                data = new Data()
                {

                    amount_to_collect = AmountToCollect,
                    dispatcher_address = NavigationInstruction,
                    dispatcher_contact_number = MobileNumber,
                    dispatcher_location = latitude.ToString() + "," + longitude.ToString(),
                    dropoff_time = DateTime.Now.ToString(_dateFromat),
                    handling_type = "[]",
                    package_description = _package_description,
                    package_name = _package_name,
                    pickup_time = DateTime.Now.ToString(_dateFromat),
                    receiver_address = NavigationInstruction,
                    receiver_contact_name = customerName,
                    receiver_contact_number = MobileNumber,
                    receiver_location = latitude.ToString() + "," + longitude.ToString(),
                    vehicle_type = 1
                }
            };

            int logId = DeliveryServiceAddRequestLog(RegId, "Bookings", "- PostData" +( new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request)).ToString());
            var response = CallDeliveryAPIs.CarryIntegration.CallAPI(request);
            DeliveryServiceAddResponseLog(logId, (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(response)).ToString());
            BookingsResponse objResponse = new BookingsResponse();
            if (response != null && !string.IsNullOrEmpty(response.status) && response.status == "success")
            {
                objResponse = new BookingsResponse() { booking_id = BookingId, message = response.status };
                DeliveryServiceEntities db = new DeliveryServiceEntities();
                db.DeliveryLookUPs.FirstOrDefault(x => x.Key == "LastDeliveryDoneBy").Value = CourierType.Carry.ToString();
                db.SaveChanges();
            }
            else
            {
                objResponse.code = response.code.ToString();
            }
            return objResponse;
        }

        public override TripInformationResponse GetTripInformation(string bookingId, int regId)
        {
            Request request = new Request()
            {
                externalid = bookingId,
                userid = _userId,
                action = CarryAction.TrackOrder.ToString()
            };
            int logId = DeliveryServiceAddRequestLog(regId, "GetTripInformation", "- PostData" + (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request)).ToString());

            var response = CallDeliveryAPIs.CarryIntegration.TrackOrder(request);
            DeliveryServiceAddResponseLog(logId, (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(response)).ToString());
            TripInformationResponse objResponse = new TripInformationResponse() { driver_details = new DriverDetails(), dropoff_details = new DropoffDetails(), pickup_details = new PickupDetails(), vehicle_details = new VehicleDetails(), };

            if (!string.IsNullOrEmpty(response.status) && response.status.ToLower() != "failed")
            {
                //vehicleDetails
                objResponse.vehicle_details.color = response.order.vehicle.color;
                objResponse.vehicle_details.license_plate = response.order.vehicle.plate_no;
                objResponse.vehicle_details.make = response.order.vehicle.type;
                objResponse.vehicle_details.model = response.order.vehicle.model;

                //driver_location_details

                //objResponse.driver_location_details.latitude = Convert.ToDouble((response.order.track.driver_location.Split(','))[0]);
                //objResponse.driver_location_details.longitude = Convert.ToDouble((response.order.track.driver_location.Split(','))[1]);

                //driver_details
                objResponse.driver_details.driver_name = response.order.driver.name;
                objResponse.driver_details.driver_number = response.order.driver.phone;
                objResponse.driver_details.driver_picture = response.order.driver.profile_image;

                objResponse.dropoff_details.latitude = Convert.ToDouble((response.order.to.coordinates.Split(','))[0]);
                objResponse.dropoff_details.longitude = Convert.ToDouble((response.order.to.coordinates.Split(','))[1]);
                objResponse.dropoff_details.nickname = response.order.to.name;
                objResponse.product_name = response.order.driver.name;

                objResponse.status = DeliverBookingStatus.UPCOMING.ToString();
                if (response.order != null && response.order.track != null)
                    objResponse.status = DeliverBookingStatus.DRIVER_ASSIGNED.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && response.order.track.is_started.ToUpper() == "T")
                    objResponse.status = DeliverBookingStatus.DRIVER_COMING.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && response.order.track.is_pickedup.ToUpper() == "T")
                    objResponse.status = DeliverBookingStatus.DRIVER_HERE.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && response.order.track.order_status.ToLower() == "delivered")
                    objResponse.status = DeliverBookingStatus.TRIP_ENDED.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && response.order.track.order_status.ToLower() == "cancel")
                    objResponse.status = DeliverBookingStatus.CANCELED.ToString();
            }
            else
            {
                objResponse.code = response.code.ToString();
            }
            return objResponse;
        }

        public override TrackInformationResponse GetTrackInformation(string bookingId, int regId)
        {

            Request request = new Request()
            {
                externalid = bookingId,
                userid = _userId,
                action = CarryAction.TrackOrder.ToString()
            };
            int logId = DeliveryServiceAddRequestLog(regId, "GetTrackInformation", "- PostData" + (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request)).ToString());
            var response = CallDeliveryAPIs.CarryIntegration.TrackOrder(request);
            DeliveryServiceAddResponseLog(logId, (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(response)).ToString());
            TrackInformationResponse objResponse = new TrackInformationResponse() { driver_details = new DriverDetails(), driver_location_details = new DriverLocationDetails(), vehicle_details = new VehicleDetails() };
            //vehicleDetails
            if (!string.IsNullOrEmpty(response.status) && response.status.ToLower() != "failed")
            {
                objResponse.vehicle_details.color = response.order.vehicle.color;
                objResponse.vehicle_details.license_plate = response.order.vehicle.plate_no;
                objResponse.vehicle_details.make = response.order.vehicle.type;
                objResponse.vehicle_details.model = response.order.vehicle.model;
                if (response.order != null && response.order.track != null)
                {
                    objResponse.cancelation_reason = response.order.track.cancelation_reason;
                }
                //driver_location_details
                if (!string.IsNullOrEmpty( response.order.track.driver_location ) && response.order.track.driver_location!="undefined,undefined")
                {

                    objResponse.driver_location_details.latitude = Convert.ToDouble((response.order.track.driver_location.Split(','))[0]);
                    objResponse.driver_location_details.longitude = Convert.ToDouble((response.order.track.driver_location.Split(','))[1]);
                }
                //driver_details
                objResponse.driver_details.driver_name = response.order.driver.name;
                objResponse.driver_details.driver_number = response.order.driver.phone;
                objResponse.driver_details.driver_picture = response.order.driver.profile_image;
                objResponse.eta = response.order.track.driver_eta;
                objResponse.message = response.status;
                objResponse.status = DeliverBookingStatus.UPCOMING.ToString();
                if(response.order!=null&&response.order.track!=null)
                    objResponse.status = DeliverBookingStatus.DRIVER_ASSIGNED.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && (response.order.track.is_started.ToUpper()=="T"|| response.order.track.is_pickedup.ToUpper() == "T" || response.order.track.order_status.ToLower() == "dropoff started"))
                    objResponse.status = DeliverBookingStatus.DRIVER_COMING.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && (response.order.track.order_status.ToLower() == "dropoff arrived"))
                    objResponse.status = DeliverBookingStatus.DRIVER_HERE.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && (response.order.track.order_status.ToLower() == "delivered"))
                    objResponse.status = DeliverBookingStatus.TRIP_ENDED.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && response.order.track.order_status.ToLower() == "cancel")
                    objResponse.status = DeliverBookingStatus.CANCELED.ToString();
                if (!string.IsNullOrEmpty(response.order.track.is_started) && (response.order.track.order_status.ToLower() == "cancelled"|| response.order.track.order_status.ToLower() == "canceled"))
                    objResponse.status = DeliverBookingStatus.CANCELED.ToString();
            }
            else
            {
                objResponse.code = response.code.ToString();
            }
            return objResponse;
        }

        public override TimeResponse GetETAInformation(double start_latitude, double start_longitude, int product_id, int regId)
        {
            Request request = new Request()
            {
                externalid = string.Empty,
                userid = _userId,
                action = CarryAction.getETA.ToString(),
                data = new Data()
                {
                    handling_type = "[3,2]",
                    location =  start_latitude.ToString()+","+start_longitude.ToString(), // needed onlt for Get ETA
                    vehicle_type = 1
                }
            };
            int logId = DeliveryServiceAddRequestLog(regId, "GetETAInformation", "- PostData" + (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request)).ToString());
            var response = CallDeliveryAPIs.CarryIntegration.CallAPI(request);
            DeliveryServiceAddResponseLog(logId, (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(response)).ToString());

            TimeResponse objResponse = new TimeResponse() { times = new List<Time>() { } };
            if (response != null && !string.IsNullOrEmpty(response.status) && response.status == "success")
            {
                objResponse.times.Add(new Time() { eta = Convert.ToInt32(Math.Round(Convert.ToDouble(response.ETA), MidpointRounding.AwayFromZero)), product_id = 0, display_name = "" });
            }
            else
            {
                objResponse.code = response.code.ToString();
            }
           
            return objResponse;
        }

        public override ResponseResult BookingCancellation(string bookingId, int regId, string cancellationReason= "1")
        {
            Request request = new Request()
            {
                externalid = bookingId,
                userid = _userId,
                action = CarryAction.cancelOrder.ToString(),
                data = new Data()
                {
                    cancellation_reason = cancellationReason // Needed Only for Cancel order
                }
            };
            int logId = DeliveryServiceAddRequestLog(regId, "BookingCancellation", "- PostData" + (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request)).ToString());
            var response = CallDeliveryAPIs.CarryIntegration.CallAPI(request);
            DeliveryServiceAddResponseLog(logId, (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(response)).ToString());
            ResponseResult objResponse = new ResponseResult();
            if (response != null && !string.IsNullOrEmpty(response.status) && response.status == "success")
            {
                objResponse = new ResponseResult() { message = response.status };
            }
            else
            {
                objResponse.code = response.code.ToString();
            }
           
            return objResponse;
        }

        public override activateOrderResult ActivateOrder(string bookingId, string IMSI, int regId, string DealerCode)
        {
            DealerCode = string.Empty;
            activateOrderRequest request = new activateOrderRequest()
            {
                externalid = bookingId,
                userid = _userId,
                action = CarryAction.activateOrder.ToString(),
                data = new  activateOrderData()
                {
                    sim_serial = IMSI 
                }
            };
            int logId = DeliveryServiceAddRequestLog(regId, "ActivateOrder", "- PostData" + (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request)).ToString());
            var response = CallDeliveryAPIs.CarryIntegration.ActivateOrder(request);
            DeliveryServiceAddResponseLog(logId, (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(response)).ToString());
            activateOrderResult objResponse = new activateOrderResult();
            if (response != null && !string.IsNullOrEmpty(response.status) && response.status == "success")
            {
                objResponse = new activateOrderResult() { message = response.status };
            }
            else
            {
                objResponse.code = response.code.ToString();
            }

            return objResponse;
        }

        private int DeliveryServiceAddRequestLog(int RegId, string MethodName, string Request)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                DeliveryServiceTransactionLog log = new DeliveryServiceTransactionLog
                {
                    MethodName = MethodName,
                    RegId = RegId,
                    Request = Request,
                    CreationDate = DateTime.Now
                };
                db.DeliveryServiceTransactionLog.Add(log);
                db.SaveChanges();
                return log.ID;
            }

        }

        private void DeliveryServiceAddResponseLog(int LogId, string response)
        {
            using (DeliveryServiceEntities db = new DeliveryServiceEntities())
            {
                DeliveryServiceTransactionLog log = db.DeliveryServiceTransactionLog.FirstOrDefault(p => p.ID == LogId);
                log.Response = response;
                db.SaveChanges();
            }
        }

    }
}
