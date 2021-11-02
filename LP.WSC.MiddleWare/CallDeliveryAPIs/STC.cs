using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CallDeliveryAPIs.STCDataContracts;
using LP.WSC.DataAccess;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using System.Configuration;

namespace CallDeliveryAPIs
{
    class STC : BaseCourier
    {
        public override CallDeliveryAPIs.CarryDataContracts.activateOrderResult ActivateOrder(string bookingId, string IMSI, int regId, string DealerCode)
        {
            return new CallDeliveryAPIs.CarryDataContracts.activateOrderResult();
        }

        public override ResponseResult BookingCancellation(string bookingId, int regId, string cancellationReason = "1")
        {
            return new ResponseResult();
        }

        public override BookingsResponse Bookings(int product_id, double longitude, double latitude, string NavigationInstruction, string MobileNumber, int RegId, string email, string customerName, string PackageDescription, string PackageName, decimal AmountToCollect, int SaveDeliveryRequestId)
        {
            if (MobileNumber != null)
                MobileNumber = MobileNumber.Replace("+", string.Empty).Replace(" ", string.Empty);
            Request request = new Request()
            {
                organization_code = ConfigurationManager.AppSettings.Get("organization_code"),
                lmd_code = ConfigurationManager.AppSettings.Get("lmd_code"),
                journey_code = ConfigurationManager.AppSettings.Get("journey_code"),
                sender_full_name = ConfigurationManager.AppSettings.Get("sender_full_name"),
                sender_long = ConfigurationManager.AppSettings.Get("sender_long"),
                sender_lat = ConfigurationManager.AppSettings.Get("sender_lat"),
                sender_mobile = ConfigurationManager.AppSettings.Get("sender_mobile"),
                receiver_full_name = customerName,
                receiver_long = longitude.ToString(),
                receiver_lat = latitude.ToString(),
                receiver_mobile = MobileNumber,
                bill_reference_no = ConfigurationManager.AppSettings.Get("bill_reference_no") + SaveDeliveryRequestId.ToString(),
                items = "[{\"name\":" + "\"" + ConfigurationManager.AppSettings.Get("Item_Name") + "\"" + ",\"serial\":  " + "\"" + ConfigurationManager.AppSettings.Get("serial") + "\"" + ",\"barcoode\":" + "\"" + ConfigurationManager.AppSettings.Get("barcoode") + "\"" + ",\"item_code\": " + "\"" + ConfigurationManager.AppSettings.Get("Item_Code") + "\"" + ",\"item_business_id\":" + "\"" + ConfigurationManager.AppSettings.Get("item_business_id") + "\"" + ",\"price\": " + "\"" + AmountToCollect.ToString() + "\"" + ",\"requires_scan_before_dispatch\":" + "\"" + ConfigurationManager.AppSettings.Get("requires_scan_before_dispatch") + "\"" + ",\"requires_scan_upon_delivery\":  " + "\"" + ConfigurationManager.AppSettings.Get("requires_scan_upon_delivery") + "\"" + ",\"requires_activation\": " + "\"" + ConfigurationManager.AppSettings.Get("requires_activation") + "\"" + ",\"requires_set_serial_upon_delivery\": " + "\"" + ConfigurationManager.AppSettings.Get("requires_set_serial_upon_delivery") + "\"" + "}]",
                //items = "[{​​​​​​​\"name\":" + "\"" + ConfigurationManager.AppSettings.Get("Item_Name")+ "\"" + ",\"serial\": " + "\"" + ConfigurationManager.AppSettings.Get("serial") + "\"" + ",\"barcoode\":" + "\"" + ConfigurationManager.AppSettings.Get("barcoode") + "\"" + ",\"item_code\": " + "\"" + ConfigurationManager.AppSettings.Get("Item_Code") + "\"" + ",\"item_business_id\":" + "\"" + ConfigurationManager.AppSettings.Get("item_business_id") + "\"" + ",\"price\": " + "\"" + AmountToCollect.ToString() + "\"" + ",\"requires_scan_before_dispatch\": " + "\"" + ConfigurationManager.AppSettings.Get("requires_scan_before_dispatch") + "\"" + ",\"requires_scan_upon_delivery\": " + "\"" + ConfigurationManager.AppSettings.Get("requires_scan_upon_delivery") + "\"" + ",\"requires_activation\": " + "\"" + ConfigurationManager.AppSettings.Get("requires_activation") + "\"" + "}]",
                bill_amount = AmountToCollect.ToString(),
                collect_amount = AmountToCollect.ToString(),
                sender_address = ConfigurationManager.AppSettings.Get("sender_address"),
                receiver_address = NavigationInstruction,
                external_otp = ConfigurationManager.AppSettings.Get("external_otp"),
                notes = ConfigurationManager.AppSettings.Get("notes"),
                sender_email = ConfigurationManager.AppSettings.Get("sender_email"),
                receiver_email = email,
                created_manually = ConfigurationManager.AppSettings.Get("created_manually"),
                agent_groups = ConfigurationManager.AppSettings.Get("agent_groups"),
                sla_code = ConfigurationManager.AppSettings.Get("sla_code"),

            };



            int logId = DeliveryServiceAddRequestLog(RegId, "Bookings", "- PostData" + (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(request)).ToString());
            var response = CallDeliveryAPIs.STCIntegration.CallAPI(request);
            DeliveryServiceAddResponseLog(logId, (new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(response)).ToString());
            BookingsResponse objResponse = new BookingsResponse();
            if (response != null /*&& !string.IsNullOrEmpty(response.error_msg)*/ && response.is_successful == true)
            {


                objResponse = new BookingsResponse() { booking_id = response.response.shipment_id.ToString(), message = response.error_msg };
                DeliveryServiceEntities db = new DeliveryServiceEntities();

                db.DeliveryLookUPs.FirstOrDefault(x => x.Key == "LastDeliveryDoneBy").Value = CourierType.STC.ToString();
                db.SaveChanges();
            }
            else
            {
                objResponse.code = response.error_code.ToString();
            }
            return objResponse;
        }

        public override ProductsResponse GetAvaiableCars(double longitude, double latitude, int regId)
        {
            ProductsResponse response = new ProductsResponse() { products = new List<Product>() };
            response.products.Add(new Product());
            response.products[0].product_id = 0;
            return response;
        }

        public override TimeResponse GetETAInformation(double start_latitude, double start_longitude, int product_id, int regId)
        {
            TimeResponse objResponse = new TimeResponse() { times = new List<Time>() { } };

            objResponse.times.Add(new Time() { eta = 0 });
            return objResponse;
        }

        public override TrackInformationResponse GetTrackInformation(string bookingId, int regId)
        {
            TrackInformationResponse TrackInformation = new TrackInformationResponse();

            WSCEntities db = new WSCEntities();
            var DeliveryDetails = db.DeliveryRequest.FirstOrDefault(x => x.RegID == regId && x.CareemBookingID == bookingId);
            var DeliveryTrackingStatusDetails = db.DeliveryTrackingStatus.OrderByDescending(x => x.LastUpdateDate).FirstOrDefault(x => x.RegId == regId && x.CourierBookingID == bookingId);
            if (DeliveryDetails != null /*&& DeliveryTrackingStatusDetails != null*/)
            {
                TrackInformation.cancelation_reason = DeliveryDetails.DriverCancelationReason;

                TrackInformation.driver_details = new DriverDetails()
                {
                    driver_name = DeliveryDetails.DriverName,
                    driver_picture = DeliveryDetails.DriverImageURL,
                    driver_number = DeliveryDetails.DriverPhoneNumber,
                    notes_to_driver = "",
                };

                if (DeliveryTrackingStatusDetails == null)
                {
                    TrackInformation.driver_location_details = new DriverLocationDetails()
                    {
                        longitude = Convert.ToDouble(DeliveryDetails.Longitude),
                        latitude = Convert.ToDouble(DeliveryDetails.Latitude),
                    };
                }
                else
                {
                    TrackInformation.driver_location_details = new DriverLocationDetails()
                    {
                        longitude = Convert.ToDouble(DeliveryTrackingStatusDetails.Longitude),
                        latitude = Convert.ToDouble(DeliveryTrackingStatusDetails.Latitude),
                    };
                }

                TrackInformation.vehicle_details = new VehicleDetails()
                {
                    color = DeliveryDetails.VehicleColor,
                    license_plate = DeliveryDetails.VehiclePlateNumber,
                    make = DeliveryDetails.VehicleMake,
                    model = DeliveryDetails.VehicleModel
                };
                if (DeliveryTrackingStatusDetails == null)
                {
                    TrackInformation.status = "DRIVER_COMING";
                }
                else
                {
                    TrackInformation.status = DeliveryTrackingStatusDetails.Status;
                }

                TrackInformation.eta = Convert.ToInt16(0);
                return TrackInformation;

            }
            else
            {
                return TrackInformation;
            }
        }

        public override TripInformationResponse GetTripInformation(string bookingId, int regId)
        {
            TripInformationResponse TripInformationDetails = new TripInformationResponse();
            WSCEntities db = new WSCEntities();
            var DeliveryDetails = db.DeliveryRequest.FirstOrDefault(x => x.RegID == regId && x.CareemBookingID == bookingId);
            var DeliveryTrackingStatusDetails = db.DeliveryTrackingStatus.OrderByDescending(x => x.LastUpdateDate).FirstOrDefault(x => x.RegId == regId && x.CourierBookingID == bookingId);
            if (DeliveryDetails != null /*&& DeliveryTrackingStatusDetails != null*/)
            {
                TripInformationDetails.vehicle_details = new VehicleDetails();
                TripInformationDetails.vehicle_details.color = DeliveryDetails.VehicleColor;
                TripInformationDetails.vehicle_details.license_plate = DeliveryDetails.VehiclePlateNumber;
                TripInformationDetails.vehicle_details.make = DeliveryDetails.VehicleMake;
                TripInformationDetails.vehicle_details.model = DeliveryDetails.VehicleModel;

                //driver_location_details

                //objResponse.driver_location_details.latitude = Convert.ToDouble((response.order.track.driver_location.Split(','))[0]);
                //objResponse.driver_location_details.longitude = Convert.ToDouble((response.order.track.driver_location.Split(','))[1]);

                //driver_details
                TripInformationDetails.driver_details = new DriverDetails();
                TripInformationDetails.driver_details.driver_name = DeliveryDetails.DriverName;
                TripInformationDetails.driver_details.driver_number = DeliveryDetails.DriverPhoneNumber;
                TripInformationDetails.driver_details.driver_picture = DeliveryDetails.DriverImageURL;

                TripInformationDetails.dropoff_details = new DropoffDetails();
                TripInformationDetails.dropoff_details.latitude = Convert.ToDouble(DeliveryDetails.Latitude);
                TripInformationDetails.dropoff_details.longitude = Convert.ToDouble(DeliveryDetails.Longitude);
                TripInformationDetails.dropoff_details.nickname = "";
                TripInformationDetails.product_name = "";

                if (DeliveryTrackingStatusDetails == null)
                {
                    TripInformationDetails.status = "DRIVER_COMING";
                }
                else
                {
                    TripInformationDetails.status = DeliveryTrackingStatusDetails.Status;
                }

                return TripInformationDetails;


            }
            else
            {
                return TripInformationDetails;
            }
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
