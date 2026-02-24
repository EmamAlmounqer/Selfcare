using CallDeliveryAPIs.CarryDataContracts;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.DeliveryInformation;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using RestSharp;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using System.Threading.Tasks;

namespace LP.WSC.Micro.NBO.DeliveryInformation.API
{
    public class DeliveryInformation
    {
        private string CancellationFees = System.Configuration.ConfigurationManager.AppSettings["CancellationFees"];
        private string DeliveryETA = System.Configuration.ConfigurationManager.AppSettings["DeliveryETA"];
        private string NoDeliveryFoundWaitInSec = System.Configuration.ConfigurationManager.AppSettings["NoDeliveryFoundWaitInSec"] ?? "30";
        private static int ExpectedTimeOfDelivery = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["ExpectedTimeOfDeliveryInMin"]);
        private bool GetDataFromTrackingAPI = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["GetDataFromTrackingAPI"] ?? "False");

        private static string SCAPIPendingReservationtURL = ConfigurationManager.AppSettings["SCAPIPendingReservationtURL"];
        private static string PendingReservationApiURL = ConfigurationManager.AppSettings["PendingReservationApiURL"];
        private static string SCAPIConfirmationURL = ConfigurationManager.AppSettings["SCAPIConfirmationURL"];
        private static string ConfirmationApiURL = ConfigurationManager.AppSettings["ConfirmationApiURL"];
        private static string FixDriverPhoneNumber = ConfigurationManager.AppSettings["FixDriverPhoneNumber"];
        
        private static Boolean AllowedCOD = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowedCOD"]);


        private string UPCOMING = CallDeliveryAPIs.DeliverBookingStatus.UPCOMING.ToString().ToLower();
        private string DRIVER_ASSIGNED = CallDeliveryAPIs.DeliverBookingStatus.DRIVER_ASSIGNED.ToString().ToLower();
        private string DRIVER_COMING = CallDeliveryAPIs.DeliverBookingStatus.DRIVER_COMING.ToString().ToLower();
        private string DRIVER_HERE = CallDeliveryAPIs.DeliverBookingStatus.DRIVER_HERE.ToString().ToLower();
        private string TRIP_STARTED = CallDeliveryAPIs.DeliverBookingStatus.TRIP_STARTED.ToString().ToLower();
        private string TRIP_ENDED = CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower();
        private string CANCELED = CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower();
        private string REJECTED_DUE_TO_CAPACITY = CallDeliveryAPIs.DeliverBookingStatus.REJECTED_DUE_TO_CAPACITY.ToString().ToLower();
        private string REJECTED_DUE_TO_BLACK_OUT = CallDeliveryAPIs.DeliverBookingStatus.REJECTED_DUE_TO_BLACK_OUT.ToString().ToLower();
        private string REJECTED_DUE_TO_NO_DRIVERS = CallDeliveryAPIs.DeliverBookingStatus.REJECTED_DUE_TO_NO_DRIVERS.ToString().ToLower();

        private static bool _disableSimDelivery = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["DisableSIMDelivery"] ?? "False");

        public GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude, int RegId, out string responsecode)
        {
            GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNowobj = new GetnearestdriverfordelivernowResponse();
            DeliveryCommunicator.ProductsResponse ProductsResponseobj = new DeliveryCommunicator.ProductsResponse();
            DeliveryCommunicator.TimeResponse TimeResponseobj = new DeliveryCommunicator.TimeResponse();

            using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
            {
                System.Diagnostics.Stopwatch sw_GetAvaiableCars = System.Diagnostics.Stopwatch.StartNew();
                ProductsResponseobj = Client.GetAvaiableCars(longitude, latitude, RegId);
                sw_GetAvaiableCars.Stop();
                if (ProductsResponseobj == null)
                {
                    LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetAvaiableCars", "courier is disabled" + ",Elapsed=" + sw_GetAvaiableCars.Elapsed.TotalMilliseconds, TimeResponseobj);
                    responsecode = "-9"; //courier is disabled
                    return GetETAforDeliverSIMNowobj;
                }
                if (string.IsNullOrEmpty(ProductsResponseobj.code))
                {
                    int product_id = ProductsResponseobj.products.OrderBy(x => x.display_order).FirstOrDefault().product_id;
                    System.Diagnostics.Stopwatch sw_GetETAInformation = System.Diagnostics.Stopwatch.StartNew();

                    TimeResponseobj = Client.GetETAInformation(latitude, longitude, product_id, RegId);
                    sw_GetETAInformation.Stop();
                    if (string.IsNullOrEmpty(TimeResponseobj.code))
                    {
                        if (TimeSpan.FromSeconds(TimeResponseobj.times[0].eta).TotalMinutes > Convert.ToInt32(DeliveryETA))
                        {
                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetETAInformation", "the total of minutes more than:" + DeliveryETA);
                            responsecode = "-3";
                            return GetETAforDeliverSIMNowobj;
                        }
                        GetETAforDeliverSIMNowobj = new GetnearestdriverfordelivernowResponse()
                        {
                            ETA = TimeResponseobj.times[0].eta
                        };
                        responsecode = TimeResponseobj.code;
                        return GetETAforDeliverSIMNowobj;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetETAInformation", "Code=" + TimeResponseobj.code + ",Message=" + TimeResponseobj.message + ",Elapsed=" + sw_GetETAInformation.Elapsed.TotalMilliseconds, TimeResponseobj);
                        responsecode = TimeResponseobj.code;
                        return GetETAforDeliverSIMNowobj;
                    }

                }
                else
                {
                    LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetAvaiableCars", "Code=" + TimeResponseobj.code + ",Message=" + TimeResponseobj.message + ",Elapsed=" + sw_GetAvaiableCars.Elapsed.TotalMilliseconds, ProductsResponseobj);
                    responsecode = ProductsResponseobj.code;
                    return GetETAforDeliverSIMNowobj;
                }

            }

        }


        public GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking(string deliveryBookingID, int regId, out string responsecode)
        {
            try
            {
                DateTime dt;
                if (DateTime.TryParse(deliveryBookingID, out dt))
                    deliveryBookingID = string.Empty;
            }
            catch { }
            string Email = null;
            Email = ClientContext.Instance["Email"];
            NotificationEngine notification = new NotificationEngine();
            DeliveryCommunicator.TrackInformationResponse TrackInformationResponseobj = new DeliveryCommunicator.TrackInformationResponse();
            DeliveryCommunicator.TripInformationResponse TripInformationResponseobj = new DeliveryCommunicator.TripInformationResponse();
            DeliveryTrackingStatus DeliveryTracking = null;
            using (WSCEntities db = new WSCEntities())
            {
                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    DeliveryRequest deliveryRequest = null;
                    responsecode = string.Empty;
                    if (string.IsNullOrWhiteSpace(deliveryBookingID))
                    {
                        deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId);
                        if (deliveryRequest != null)
                        {
                            deliveryBookingID = deliveryRequest.CareemBookingID;
                        }
                    }
                    else
                    {
                        deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && p.CareemBookingID == deliveryBookingID);
                    }

                    bool disableAbsher = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["disableAbsher"]);
                    AbsherDetails AbsherDetail = db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.IsValid && x.ExpiryTime > DateTime.Now);
                    bool haveActiveBookedNumber = db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.IsPrimary);

                    GetDeliveryTripTrackingResponse GetDeliverSIMTripTrackingobj = new GetDeliveryTripTrackingResponse() { ETA = -1, Latitude = Convert.ToDouble(deliveryRequest?.Latitude), Longitude = Convert.ToDouble(deliveryRequest?.Longitude), Status = UIRequestStatus.NoDeliveryFound.ToString(), DisableCancelDelivery = _disableSimDelivery };
                    TimeSpan TimeOfDay = DateTime.Now.TimeOfDay;
                    List<Courier> lstCourier = db.Courier.Where(p => p.IsEnabled && (p.CourierWorkingTime.Any(x => x.WorkingStartTime <= TimeOfDay && x.WorkingEndTime >= TimeOfDay))).ToList();
                    lstCourier.Add(new Courier() { ID = 3, Name = "STC", ArabicName = "ستسي", Prioirty = 3, WorkingEndTime = TimeSpan.Parse("022:00"), WorkingStartTime = TimeSpan.Parse("08:00"), IsEnabled = true, NumberOfRetries = 5, CourierWorkingTime = new List<CourierWorkingTime>() { new CourierWorkingTime() { Id = 11, CourierId = 3, WorkingStartTime = TimeSpan.Parse("10:00"), WorkingEndTime = TimeSpan.Parse("23:59") } } });
                    bool IsDeliveryWorkingHours = lstCourier.Any(p => p.IsEnabled && (p.CourierWorkingTime.Any(x => x.WorkingStartTime <= TimeOfDay && x.WorkingEndTime >= TimeOfDay)));

                    if (deliveryRequest == null || ((deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.AutoCanceled || deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Canceled || deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial) && deliveryRequest.RequestDateTime.AddSeconds(Convert.ToInt32(NoDeliveryFoundWaitInSec)) < DateTime.Now))
                    {
                        if (!IsDeliveryWorkingHours)
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.OutsideDeliveryTime.ToString();
                        }
                        else
                        {
                            if (!disableAbsher && AbsherDetail == null && !haveActiveBookedNumber)
                            {
                                GetDeliverSIMTripTrackingobj.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                                responsecode = "-856";

                            }
                            else
                            {
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDeliveryFound.ToString();
                            }

                        }
                        return GetDeliverSIMTripTrackingobj;
                    }
                    else if (deliveryRequest == null || (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery && deliveryRequest.RequestDateTime.AddSeconds(Convert.ToInt32(NoDeliveryFoundWaitInSec) * 2) < DateTime.Now))
                    {
                        if (!IsDeliveryWorkingHours)
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.OutsideDeliveryTime.ToString();
                        }
                        else
                        {
                            if (!disableAbsher && AbsherDetail == null && !haveActiveBookedNumber)
                            {
                                GetDeliverSIMTripTrackingobj.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                                responsecode = "-856";
                            }
                            else
                            {
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDeliveryFound.ToString();
                            }
                        }
                        return GetDeliverSIMTripTrackingobj;
                    }
                    else if (deliveryRequest != null && deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial && deliveryRequest.CourierID == 0 && string.IsNullOrEmpty(deliveryRequest.CareemBookingID) && deliveryRequest.CustomerCancelationReason != "NotOperatingInThisArea")
                    {
                        GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDriverAvailable.ToString();
                        return GetDeliverSIMTripTrackingobj;
                    }
                    if (deliveryRequest != null)
                    {
                        if (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial && deliveryRequest.CustomerCancelationReason == UIRequestStatus.NotOperatingInThisArea.ToString())
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NotOperatingInThisArea.ToString();
                            return GetDeliverSIMTripTrackingobj;
                        }
                        else if (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.AutoCanceled || deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial)
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDriverAvailable.ToString();
                            return GetDeliverSIMTripTrackingobj;
                        }
                        else if (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery /*&&!string.IsNullOrEmpty(deliveryRequest.CareemBookingID)*/)
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.Requesting.ToString();
                            return GetDeliverSIMTripTrackingobj;
                        }
                        else if (deliveryRequest != null && deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial && string.IsNullOrEmpty(deliveryRequest.CareemBookingID))
                        {
                            if (!IsDeliveryWorkingHours)
                            {
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.OutsideDeliveryTime.ToString();
                            }
                            else
                            {
                                if (!disableAbsher && AbsherDetail == null && !haveActiveBookedNumber)
                                {
                                    GetDeliverSIMTripTrackingobj.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                                    responsecode = "-856";
                                }
                                else
                                {
                                    GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDeliveryFound.ToString();
                                }
                            }
                            return GetDeliverSIMTripTrackingobj;
                        }


                        DeliveryTracking = db.DeliveryTrackingStatus.OrderByDescending(p => p.LastUpdateDate).FirstOrDefault(p => p.CourierBookingID == deliveryBookingID && p.TripEndedDate != null && (p.Status.ToLower() == TRIP_ENDED || p.Status == TRIP_STARTED || p.Status.ToLower() == DRIVER_HERE));
                    }
                    System.Diagnostics.Stopwatch sw_GetTrackInformation = System.Diagnostics.Stopwatch.StartNew();
                    DeliveryTrackingStatus TrackingStatus = db.DeliveryTrackingStatus.OrderByDescending(p => p.LastUpdateDate).FirstOrDefault(p => p.CourierBookingID == deliveryBookingID);

                    if (GetDataFromTrackingAPI)
                    {
                        TrackInformationResponseobj = Client.GetTrackInformation(deliveryBookingID, regId);

                        if (TrackInformationResponseobj.code == "BK-0015")
                            TripInformationResponseobj = Client.GetTripInformation(deliveryBookingID, regId);

                        if (deliveryRequest.DriverName != TrackInformationResponseobj.driver_details.driver_name)
                        {
                            deliveryRequest.DriverName = TrackInformationResponseobj.driver_details.driver_name;
                            deliveryRequest.DriverPhoneNumber = TrackInformationResponseobj.driver_details.driver_number;
                            deliveryRequest.DriverImageURL = TrackInformationResponseobj.driver_details.driver_picture;

                            deliveryRequest.VehicleColor = TrackInformationResponseobj.vehicle_details.color;
                            deliveryRequest.VehicleMake = TrackInformationResponseobj.vehicle_details.make;
                            deliveryRequest.VehiclePlateNumber = TrackInformationResponseobj.vehicle_details.license_plate;
                            deliveryRequest.VehicleModel = TrackInformationResponseobj.vehicle_details.model;
                        }
                        db.SaveChanges();

                    }
                    else
                    {
                        if (TrackingStatus != null)
                        {
                            TrackInformationResponseobj.driver_location_details = new DeliveryCommunicator.DriverLocationDetails();
                            TrackInformationResponseobj.eta = Convert.ToInt32(TrackingStatus.ETA.ToString());
                            TrackInformationResponseobj.status = TrackingStatus.Status;
                            TrackInformationResponseobj.driver_location_details.latitude = Convert.ToDouble(TrackingStatus.Latitude);
                            TrackInformationResponseobj.driver_location_details.longitude = Convert.ToDouble(TrackingStatus.Longitude);
                        }
                        else
                        {
                            TrackInformationResponseobj = Client.GetTrackInformation(deliveryBookingID, regId);
                        }
                    }
                    sw_GetTrackInformation.Stop();
                    //if (TrackInformationResponseobj.code == "BK-0015")
                    //{
                    //    if ((deliveryRequest.CourierID == (int)CourierType.Careem && (TrackInformationResponseobj.status.ToLower() == UPCOMING)))
                    //    {
                    //        GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.AssigningDriver.ToString();
                    //    }
                    //    return GetDeliverSIMTripTrackingobj;
                    //}
                    if (string.IsNullOrEmpty(TrackInformationResponseobj.code))
                    {
                        SaveDeliveryRequestTracking(TrackInformationResponseobj, regId);
                        GetDeliverSIMTripTrackingobj = new GetDeliveryTripTrackingResponse()
                        {
                            ETA = TrackInformationResponseobj.eta,
                            Latitude = TrackInformationResponseobj.driver_location_details.latitude,
                            Longitude = TrackInformationResponseobj.driver_location_details.longitude,
                            Status = TrackInformationResponseobj.status,
                            DisableCancelDelivery = _disableSimDelivery

                        };

                        responsecode = TrackInformationResponseobj.code;
                        if (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed && GetDeliverSIMTripTrackingobj.Status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() /*&& deliveryRequest.RequestDateTime.AddSeconds(Convert.ToInt32(NoDeliveryFoundWaitInSec)) > DateTime.Now*/)
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.CanceledByDriver.ToString();
                            return GetDeliverSIMTripTrackingobj;
                        }
                        else if (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Canceled && GetDeliverSIMTripTrackingobj.Status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() && deliveryRequest.DriverCancelationReason != null)
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.CanceledByDriver.ToString();
                            return GetDeliverSIMTripTrackingobj;
                        }
                        else if (TrackInformationResponseobj != null && ((TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() && deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed) || TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.REJECTED_DUE_TO_CAPACITY.ToString().ToLower() || TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.REJECTED_DUE_TO_BLACK_OUT.ToString().ToLower() || TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.REJECTED_DUE_TO_NO_DRIVERS.ToString().ToLower()) && deliveryRequest.RequestDateTime.AddSeconds(Convert.ToInt32(NoDeliveryFoundWaitInSec)) > DateTime.Now)
                        {
                            GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDriverAvailable.ToString();
                            return GetDeliverSIMTripTrackingobj;
                        }
                        if (TrackInformationResponseobj != null && (TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() && (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed || deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.OldData)) && deliveryRequest.RequestDateTime.AddSeconds(Convert.ToInt32(NoDeliveryFoundWaitInSec)) < DateTime.Now)
                        {
                            if (!IsDeliveryWorkingHours)
                            {
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.OutsideDeliveryTime.ToString();
                            }
                            else
                            {
                                if (!disableAbsher && AbsherDetail == null && !haveActiveBookedNumber)
                                {
                                    GetDeliverSIMTripTrackingobj.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                                    responsecode = "-856";
                                }
                                else
                                {
                                    GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDeliveryFound.ToString();
                                }
                            }
                            return GetDeliverSIMTripTrackingobj;
                        }
                        //else if (DeliveryTracking != null && DeliveryTracking.TripEndedDate.HasValue && TrackInformationResponseobj != null && TrackInformationResponseobj.status != null && (TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_HERE.ToString().ToLower() || TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_COMING.ToString().ToLower()) && DeliveryTracking.TripEndedDate.Value.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                        //{
                        //    if (!IsDeliveryWorkingHours)
                        //    {
                        //        GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.OutsideDeliveryTime.ToString();
                        //    }
                        //    else
                        //    {
                        //        GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDeliveryFound.ToString();
                        //    }
                        //    return GetDeliverSIMTripTrackingobj;
                        //}
                        else if (TrackInformationResponseobj != null && ((TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower()) && (deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed || deliveryRequest.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.OldData)))
                        {
                            if (!IsDeliveryWorkingHours)
                            {
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.OutsideDeliveryTime.ToString();
                            }
                            else
                            {
                                if (!disableAbsher && AbsherDetail == null && !haveActiveBookedNumber)
                                {
                                    GetDeliverSIMTripTrackingobj.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                                    responsecode = "-856";
                                }
                                else
                                {
                                    GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDeliveryFound.ToString();
                                }
                            }
                            return GetDeliverSIMTripTrackingobj;
                        }
                        //else if (deliveryRequest != null && deliveryRequest.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now)
                        //{
                        //    if (!IsDeliveryWorkingHours)
                        //    {
                        //        GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.OutsideDeliveryTime.ToString();
                        //    }
                        //    else
                        //    {
                        //        GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.NoDeliveryFound.ToString();
                        //    }
                        //    return GetDeliverSIMTripTrackingobj;
                        //}
                        else
                        {
                            if (deliveryRequest.DeliveryStatusId == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery)
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.AssigningDriver.ToString();
                            else
                            {
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.DeliveryInProgress.ToString();
                            }


                            if ((deliveryRequest.CourierID == (int)CourierType.STC && (TrackInformationResponseobj.status.ToLower() == TRIP_ENDED || TrackInformationResponseobj.status.ToLower() == TRIP_STARTED)) || (deliveryRequest.CourierID == (int)CourierType.Carry && (TrackInformationResponseobj.status.ToLower() == TRIP_ENDED || TrackInformationResponseobj.status.ToLower() == DRIVER_HERE)))
                            {
                                GetDeliverSIMTripTrackingobj.Status = UIRequestStatus.DriverArrived.ToString();
                                // notification.CallNotification("CheckStatus", Email, new PostEventData(), "DeliveryDriverArrived").GetAwaiter().GetResult();
                            }
                            if (TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_HERE.ToString().ToLower() || TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower() || TrackInformationResponseobj.status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_STARTED.ToString().ToLower())
                            {
                                GetDeliverSIMTripTrackingobj.DisableCancelDelivery = true;
                            }
                        }

                        return GetDeliverSIMTripTrackingobj;

                        //---------------------------------------------New COD part ------------------------------------------------------------------


                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetTrackInformation", "Code=" + TrackInformationResponseobj.code + ",Message=" + TrackInformationResponseobj.message + ",Elapsed=" + sw_GetTrackInformation.Elapsed.TotalMilliseconds, TrackInformationResponseobj);
                        responsecode = TrackInformationResponseobj.code;
                        return GetDeliverSIMTripTrackingobj;
                    }

                }
            }

        }


        public GetDeliveryTripInformationResponse GetDeliverSIMTripInformation(string deliveryBookingID, int regid, out string responsecode)
        {
            GetDeliveryTripInformationResponse GetDeliverSIMTripInformationobj = new GetDeliveryTripInformationResponse();
            DriverDetails DriverDetailsobj = new DriverDetails();
            LP.WSC.Micro.DataContract.NBO.DeliveryInformation.vehicleDetails vehicleDetailsobj = new vehicleDetails();
            DeliveryCommunicator.TripInformationResponse TripInformationResponseobj = new DeliveryCommunicator.TripInformationResponse();
            DeliveryRequest deliveryRequest = new DeliveryRequest();

            try
            {
                DateTime dt;
                if (DateTime.TryParse(deliveryBookingID, out dt))
                    deliveryBookingID = string.Empty;
            }
            catch { }
            using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (string.IsNullOrWhiteSpace(deliveryBookingID))
                    {
                        deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regid && (p.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed || p.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery) && !string.IsNullOrEmpty(p.CareemBookingID));
                        if (deliveryRequest != null)
                        {
                            deliveryBookingID = deliveryRequest.CareemBookingID;
                        }
                        else
                        {
                            responsecode = "SB-0002";
                            return GetDeliverSIMTripInformationobj;
                        }
                    }
                    System.Diagnostics.Stopwatch sw_GetTripInformation = System.Diagnostics.Stopwatch.StartNew();
                    TripInformationResponseobj = Client.GetTripInformation(deliveryBookingID, regid);
                    sw_GetTripInformation.Stop();
                    if (string.IsNullOrEmpty(TripInformationResponseobj.code))
                    {
                        var deliveryrequest = db.DeliveryRequest.FirstOrDefault(x => x.CareemBookingID == deliveryBookingID);
                        if (TripInformationResponseobj.driver_details != null)
                        {

                            DriverDetailsobj = new DriverDetails()
                            {
                                DriverImage = TripInformationResponseobj.driver_details.driver_picture,
                                DriverName = TripInformationResponseobj.driver_details.driver_name,
                                DriverPhoneNumber = TripInformationResponseobj.driver_details.driver_number
                            };
                            if (DriverDetailsobj.DriverPhoneNumber == "unknown driver_number")
                            {
                                DriverDetailsobj.DriverPhoneNumber = FixDriverPhoneNumber;
                            }

                        }
                        if (TripInformationResponseobj.vehicle_details != null)
                        {
                            vehicleDetailsobj = new vehicleDetails()
                            {
                                Color = TripInformationResponseobj.vehicle_details.color,
                                LicensePlate = TripInformationResponseobj.vehicle_details.license_plate,
                                Make = TripInformationResponseobj.vehicle_details.make,
                                Model = TripInformationResponseobj.vehicle_details.model,
                            };
                        }

                        GetDeliverSIMTripInformationobj = new GetDeliveryTripInformationResponse()
                        {
                            DeliveryBookingId = deliveryBookingID,
                            Latitude = TripInformationResponseobj.dropoff_details.latitude,
                            Longitude = TripInformationResponseobj.dropoff_details.longitude,
                            MobileNumber = deliveryrequest.MobileNumber,
                            NavigationInstructions = deliveryrequest.NavigationInstructions,
                            CustomerName = deliveryrequest.CustomerName,
                            CancellationFees = CancellationFees,
                            DriverDetails = DriverDetailsobj,
                            VehicleDetails = vehicleDetailsobj,
                            Operation = deliveryrequest.OperationType

                        };
                        responsecode = TripInformationResponseobj.code;
                        return GetDeliverSIMTripInformationobj;
                    }
                    else
                    {
                        LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetTripInformation", "Code=" + TripInformationResponseobj.code + ",Message=" + TripInformationResponseobj.message + ",Elapsed=" + sw_GetTripInformation.Elapsed.TotalMilliseconds, TripInformationResponseobj);
                        responsecode = TripInformationResponseobj.code;
                        return GetDeliverSIMTripInformationobj;
                    }
                }

            }

        }


        public void SaveDeliveryRequestTracking(DeliveryCommunicator.TrackInformationResponse TrackInformationResponseobj, int regId)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.ID).FirstOrDefault(x => x.RegID == regId);
                if (TrackInformationResponseobj.driver_location_details == null)
                {
                    TrackInformationResponseobj.driver_location_details = new DeliveryCommunicator.DriverLocationDetails();
                }
                var SaveDeliveryRequest = new DeliveryRequestTracking()
                {
                    DateTime = DateTime.Now,
                    DeliveryRequestID = deliveryRequest.ID,
                    Status = TrackInformationResponseobj.status,
                    ETA = TrackInformationResponseobj.eta.ToString(),
                    Latitude = TrackInformationResponseobj.driver_location_details.latitude.ToString(),
                    Longitude = TrackInformationResponseobj.driver_location_details.longitude.ToString()
                };

                db.DeliveryRequestTracking.Add(SaveDeliveryRequest);
                db.SaveChanges();

                int DriverCancelationReasonId = -1;
                int.TryParse(TrackInformationResponseobj.cancelation_reason, out DriverCancelationReasonId);

                UpdateDeliveryRequest(deliveryRequest.ID, TrackInformationResponseobj.status, TrackInformationResponseobj.eta, !string.IsNullOrEmpty(TrackInformationResponseobj.cancelation_reason), TrackInformationResponseobj.cancelation_reason, DriverCancelationReasonId);

            }




        }


        private void UpdateDeliveryRequest(int id, string status, int ETA = -1, bool IsCanceledByDriver = false, string DriverCancelationReason = "", int DriverCancelationReasonId = -1)
        {
            NotificationEngine notification = new NotificationEngine();
            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest delivery = db.DeliveryRequest.FirstOrDefault(p => p.ID == id);
                if (delivery != null)
                {
                    if (delivery.DriverComingDateTime == null && delivery.DriverArrivingETA == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_COMING.ToString().ToLower())
                    {
                        delivery.DriverComingDateTime = DateTime.Now;

                        if (ETA > 0)
                        {
                            delivery.DriverArrivingETA = DateTime.Now.AddSeconds(ETA);
                        }

                        delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.DriverComing;
                    }
                    if (delivery.DriverHereDateTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_HERE.ToString().ToLower())
                    {

                        delivery.DriverHereDateTime = DateTime.Now;
                        delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.DriverHere;

                        Task.Run(() => notification.CallNotification("CheckStatus", new PostEventData(), "DeliveryDriverArrived").GetAwaiter().GetResult());


                    }
                    if (delivery.TripEndedDateTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower())
                    {
                        delivery.TripEndedDateTime = DateTime.Now;
                    }
                    if (status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower())
                    {
                        //---------------------------------------------New COD part ------------------------------------------------------------------
                        bool UserServesPayment = db.ServicePayment.Any(x => x.ID == delivery.ServicePaymentId && x.IsConfirmed == true && x.PaymentStatus == 4);
                        if (delivery.AmountToCollect > 0 && !UserServesPayment) logPaymentRecord(delivery);
                        //-----------------------------------------------------------------------------------------------------------------------------
                    }
                    if (delivery.DriverCancelationTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() && IsCanceledByDriver)
                    {
                        delivery.DriverCancelationTime = DateTime.Now;
                        delivery.DeliveryClosingReason = (int)ClosingReason.CanceledByDriver;
                        delivery.ClosedDateTime = DateTime.Now;
                        delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                        Task.Run(() => notification.CallNotification("CheckStatus", new PostEventData(), "DeliveryCancelledByDriver").GetAwaiter().GetResult());
                        if (!string.IsNullOrEmpty(DriverCancelationReason))
                        {
                            delivery.DriverCancelationReason = DriverCancelationReason;
                            if (DriverCancelationReasonId != -1)
                                delivery.DriverCancellationID = DriverCancelationReasonId;
                        }

                    }
                    //if (status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() && IsCanceledByDriver)
                    //{
                    //    ServicePayment UserServesPayment = db.ServicePayment.OrderByDescending(z => z.CreationDate).FirstOrDefault(x => x.PaymentTypeId == (int)LP.WSC.Core.Utilites.ePaymentTypes.COD && x.RegId == delivery.RegID);
                    //    if (delivery.AmountToCollect > 0 && UserServesPayment != null && UserServesPayment.PaymentStatus == 4 && UserServesPayment.IsConfirmed == true) UpdatePaymentRecord(delivery, UserServesPayment);
                    //}
                    db.SaveChanges();
                }
            }
        }

        private void logPaymentRecord(DeliveryRequest delivery)
        {
            using (PaymentGateWayAPIs Client = new PaymentGateWayAPIs())
            {
                List<string> FamilyNumbers = new List<string>();
                int serviceId = 0;
                string plansList = string.Empty;
                string SimsList = "Payment For ";
                decimal amount = 0;
                decimal paymentAmount = 0;
                var lstpayment = new List<PaymentItem>();
                decimal multiplier = (decimal)Math.Pow(10, 2);
                bool isPlansSelected = false;
                WSCEntities db = new WSCEntities();
                Registration UserInformation = db.Registration.FirstOrDefault(x => x.ID == delivery.RegID);
                string OrderDescription = "ActivationType" + ":" + "Digital activation Cash On Delivery" + "MSISDN" + ":" + UserInformation.Booked_Numbers.FirstOrDefault(x => x.IsPrimary == true).BookedNumber + "TotalTransactionAmount" + ":" + delivery.AmountToCollect;
                LP.WSC.Core.wsPaymentGateWay.PaymentItem[] PaymentItems = new Core.wsPaymentGateWay.PaymentItem[0];
                Booked_Numbers number = UserInformation.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == (int)ReservationType.initial || p.ReservationStatus == (int)ReservationType.commit);
                bool ActiveNumber = UserInformation.Booked_Numbers.Any(p => p.ReservationStatus == (int)ReservationType.commit && p.BookingStatus == 1);

                if (!ActiveNumber)//------- Main Account to Activate ------------------------
                {
                    List<string> ListOfMSISDN = new List<string>();
                    RestClient ConfirmationClient = new RestClient(ConfigurationManager.AppSettings["SCAPIConfirmationURL"]);
                    RestRequest ConfirmationRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], Method.GET);
                    ConfirmationRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    ConfirmationRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    ConfirmationRequest.AddHeader("Content-Type", "application/json");
                    ConfirmationRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    ConfirmationRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    ConfirmationRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    ConfirmationRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    ConfirmationRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    IRestResponse ConfirmationResponse = ConfirmationClient.Execute(ConfirmationRequest);
                    if (ConfirmationResponse.IsSuccessful)
                    {
                        var Results = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(ConfirmationResponse.Content);
                        paymentAmount = Results.TotalAmountVatIncluded;
                        isPlansSelected = Results.SavedPlans.Count() > 0 && Results.SavedPlans.Sum(p => p.DiscountedPriceVATExc) > 0;
                        plansList = Results.NumberDetails.Cateogry;
                        plansList += "-" + string.Join("-", Results.SavedPlans[0].Plans.Select(p => p.Name).ToList());

                        if (Results.SavedPlans != null && Results.SavedPlans.Count > 0)
                        {
                            decimal planCost = (decimal)Results.SavedPlans.Sum(p => p.DiscountedPriceVATExc);
                            decimal planFinalCost = Math.Ceiling((planCost * multiplier)) / multiplier;
                            decimal plansVATAmount = Math.Ceiling(((planFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal plansCostVatIncluded = Math.Ceiling((planFinalCost + plansVATAmount) * multiplier) / multiplier;

                            if (plansCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = plansCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.PLAN_SUBSCRIPTION, ExtraDetails = number.BookedNumber });
                            amount += plansCostVatIncluded;
                        }
                        if (Results.Extras != null && Results.Extras.Count > 0)
                        {
                            decimal ExtrasCost = (decimal)Results.Extras.Sum(p => p.Price);
                            decimal ExtrasFinalCost = Math.Ceiling((ExtrasCost * multiplier)) / multiplier;
                            decimal ExtrasVATAmount = Math.Ceiling(((ExtrasFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal ExtrasCostVatIncluded = Math.Ceiling((ExtrasFinalCost + ExtrasVATAmount) * multiplier) / multiplier;
                            amount += ExtrasCostVatIncluded;
                            lstpayment.Add(new PaymentItem() { Amount = ExtrasCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.EXTRAS_TOPUP, ExtraDetails = number.BookedNumber });

                        }

                        decimal NumberCost = (decimal)Results.NumberDetails.Price;
                        decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                        decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;
                        amount += NumberCostVatIncluded;
                        if (NumberCostVatIncluded > 0)
                            lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.VANITY_NUMBER, ExtraDetails = number.BookedNumber });


                        decimal SIMCost = !isPlansSelected ? (decimal)Results.NumberDetails.SimPrice : 0;
                        decimal SIMFinalCost = Math.Ceiling((SIMCost * multiplier)) / multiplier;
                        decimal SIMVATAmount = Math.Ceiling(((SIMFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                        decimal SIMCostVatIncluded = Math.Ceiling((SIMFinalCost + SIMVATAmount) * multiplier) / multiplier;
                        amount += NumberCostVatIncluded;
                        if (SIMCostVatIncluded > 0)
                            lstpayment.Add(new PaymentItem() { Amount = SIMCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.SIM_PRICE, ExtraDetails = number.BookedNumber });

                    }
                    serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;

                }
                else//------------------------------Sub Accounts to Activate-----------
                {
                    List<string> ListOfMSISDN = new List<string>();
                    CartSummary Results;
                    RestClient SummaryClient = new RestClient(ConfigurationManager.AppSettings["SCAPIPendingReservationtURL"]);
                    RestRequest SummaryRequest = new RestRequest(ConfigurationManager.AppSettings["SummaryApiURL"], Method.GET);
                    SummaryRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                    SummaryRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                    SummaryRequest.AddHeader("Content-Type", "application/json");
                    SummaryRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                    SummaryRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                    SummaryRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                    SummaryRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                    SummaryRequest.AddParameter("UIProcess", "family,iot", ParameterType.QueryString);
                    SummaryRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);

                    IRestResponse ConfirmationResponse = SummaryClient.Execute(SummaryRequest);
                    if (ConfirmationResponse.IsSuccessful)
                    {
                        Results = Newtonsoft.Json.JsonConvert.DeserializeObject<CartSummary>(ConfirmationResponse.Content);


                        paymentAmount = Results.Payment.TotalVatIncluded;

                        foreach (FamilySimCard sim in Results.SimCards)
                        {
                            SimsList += "--" + sim.MSISDN;

                            if (sim.Allowance != 0)
                            {
                                decimal Allowance = (decimal)sim.Allowance;
                                decimal AllowanceFinalCost = Math.Ceiling((Allowance * multiplier)) / multiplier;
                                decimal AllowanceVATAmount = Math.Ceiling(((AllowanceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal AllowanceCostVatIncluded = Math.Ceiling((AllowanceFinalCost + AllowanceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = AllowanceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_ALLOWANCE, ExtraDetails = sim.MSISDN });
                                amount += AllowanceCostVatIncluded;
                                FamilyNumbers.Add(sim.MSISDN);
                            }

                            if (sim.DevicePrice != 0)
                            {
                                decimal DevicePrice = (decimal)sim.DevicePrice;
                                decimal DevicePriceFinalCost = Math.Ceiling((DevicePrice * multiplier)) / multiplier;
                                decimal DevicePriceVATAmount = Math.Ceiling(((DevicePriceFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                                decimal DevicePriceCostVatIncluded = Math.Ceiling((DevicePriceFinalCost + DevicePriceVATAmount) * multiplier) / multiplier;

                                lstpayment.Add(new PaymentItem() { Amount = DevicePriceCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.DEVICE_PRICE, ExtraDetails = sim.MSISDN });
                                amount += DevicePriceCostVatIncluded;
                                FamilyNumbers.Add(sim.MSISDN);
                            }

                            decimal NumberCost = sim.NumberPrice;
                            decimal NumberFinalCost = Math.Ceiling((NumberCost * multiplier)) / multiplier;
                            decimal NumberVATAmount = Math.Ceiling(((NumberFinalCost * decimal.Parse(ConfigurationManager.AppSettings["VATPercent"])) * multiplier)) / multiplier;
                            decimal NumberCostVatIncluded = Math.Ceiling((NumberFinalCost + NumberVATAmount) * multiplier) / multiplier;

                            if (NumberCostVatIncluded > 0)
                                lstpayment.Add(new PaymentItem() { Amount = NumberCostVatIncluded, CallbackData = string.Empty, ServiceType = Core.wsPaymentGateWay.eServiceTypes.FAMILY_NUMBER, ExtraDetails = sim.MSISDN });
                            amount += NumberCostVatIncluded;
                            FamilyNumbers.Add(sim.MSISDN);
                        }
                    }
                    serviceId = (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment;

                }


                if (UserInformation != null)
                {
                    //ServicePayment UserServesPayment = db.ServicePayment.OrderByDescending(z => z.CreationDate).FirstOrDefault(x => x.PaymentTypeId == (int)LP.WSC.Core.Utilites.ePaymentTypes.COD && x.RegId == delivery.RegID);
                    //if (UserServesPayment == null)
                    //{
                    //--------------------------------------------------Add payment transactions ----------------------------------------------------------------------
                    PaymentClientResponse paymentLog = Client.LogPayment(UserInformation.AccountNumber + "-" + delivery.ID, LP.WSC.Core.wsPaymentGateWay.eMethodID.COD_PAYMENT,
                    UserInformation.Email, string.Empty, string.Empty, string.Empty, UserInformation.AccountNumber, OrderDescription, lstpayment.ToArray(), string.Empty);

                    //-------------------------------------------------Add Service Payment ---------------------------------------------------------------------------
                    if (paymentLog.response.Code == 0)
                    {
                        var servicePayment = new ServicePayment
                        {
                            PaymentTransactionId = paymentLog.PaymentTransactionsId,
                            ServiceId = serviceId,
                            MSISDN = number.BookedNumber,
                            CreationDate = DateTime.Now,
                            RegId = UserInformation.ID,
                            PaymentTypeId = (int)LP.WSC.Core.Utilites.ePaymentTypes.COD,
                            Amount = amount,
                            PAYID = paymentLog.PAYID,
                            OrderID = UserInformation.AccountNumber + "-" + delivery.ID,
                            IsConfirmed = true,
                            IsServiceDelivered = true,
                            PaymentStatus = (int)Core.Utilites.PaymentStatus.PaymentConfirmed,

                        };
                        db.ServicePayment.Add(servicePayment);
                        DeliveryRequest userdeliveryRequest = db.DeliveryRequest.FirstOrDefault(x => x.ID == delivery.ID);
                        userdeliveryRequest.ServicePaymentId = servicePayment.ID;

                        if (!ActiveNumber)
                        {
                            var savedPlan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == number.RegId && x.BookedNumberId == number.ID);
                            if (savedPlan != null)
                            {
                                savedPlan.ServicePayment = servicePayment;
                                number.ServicePaymentId = servicePayment.ID;

                                var vanitylevels = db.VanityLevels.FirstOrDefault(p => p.Id == number.VanityLevelId);
                                string commitPeriod = "";
                                commitPeriod = vanitylevels.CommitPeriod;
                                DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                number.CommitReservationTime = DateTime.Now;
                                number.BookingStatus = 0;
                                number.ReservationStatus = (int)ReservationType.commit;
                                number.BookingExpiryDate = commitexpiryDate;

                            }
                        }

                        if (FamilyNumbers != null && FamilyNumbers.Count > 0)
                        {
                            List<VanityLevels> vanitylevels = db.VanityLevels.ToList();
                            List<Booked_Numbers> paidNumbers = db.Booked_Numbers.Where(n => FamilyNumbers.Contains(n.BookedNumber) && n.ReservationStatus == 1 && n.BookingStatus == 0).ToList<Booked_Numbers>();
                            foreach (var paidNumber in paidNumbers)
                            {
                                paidNumber.ServicePaymentId = servicePayment.ID;
                                var vanitylevel = vanitylevels.FirstOrDefault(x => x.Id == paidNumber.VanityLevelId);
                                string commitPeriod = "";
                                commitPeriod = vanitylevel.CommitPeriod;
                                DateTime commitexpiryDate = Intervalfun(commitPeriod);
                                paidNumber.CommitReservationTime = DateTime.Now;
                                paidNumber.BookingStatus = 0;
                                paidNumber.ReservationStatus = (int)ReservationType.commit;
                                paidNumber.BookingExpiryDate = commitexpiryDate;
                            }
                        }


                        db.SaveChanges();
                    }
                    else
                    {

                        LP.WSC.Core.Logs.Logs.IntegrationError("PaymentGetWay-LogPayment", "ErrorCode: " + paymentLog.response.Code + " message: " + paymentLog.response.ErrorMessage);

                    }


                }

            }
        }

        public DateTime Intervalfun(string resarvationPeriod)
        {
            string[] splitSpace = resarvationPeriod.Split(new Char[] { ' ' });
            string partOne = splitSpace[0];
            string partTwo = splitSpace[1];
            string[] splitColonPartOne = partOne.Split(new Char[] { ':' });
            int MonthS = int.Parse(splitColonPartOne[0]);
            int DayS = int.Parse(splitColonPartOne[1]);

            string[] splitColonPartTwo = partTwo.Split(new Char[] { ':' });
            int HourS = int.Parse(splitColonPartTwo[0]);
            int MinuteS = int.Parse(splitColonPartTwo[1]);

            DateTime ExpiryreservationDate = DateTime.Now;
            ExpiryreservationDate = DateTime.Now.AddMinutes(MinuteS);
            ExpiryreservationDate = ExpiryreservationDate.AddHours(HourS);
            ExpiryreservationDate = ExpiryreservationDate.AddDays(DayS);
            ExpiryreservationDate = ExpiryreservationDate.AddMonths(MonthS);

            return ExpiryreservationDate;
        }
        private void UpdatePaymentRecord(DeliveryRequest delivery, ServicePayment UserServesPaymentRecord)
        {
            using (PaymentGateWayAPIs Client = new PaymentGateWayAPIs())
            {

                WSCEntities db = new WSCEntities();

                //ServicePayment UserServesPayment = db.ServicePayment.OrderByDescending(z => z.CreationDate).FirstOrDefault(x => x.PaymentTypeId == (int)LP.WSC.Core.Utilites.ePaymentTypes.COD && x.RegId == delivery.RegID);
                if (UserServesPaymentRecord != null)
                {
                    //UserSelectedPlan userplan = db.UserSelectedPlan.FirstOrDefault(x => x.ServicePaymentId == UserServesPaymentRecord.ID);
                    //if (userplan != null)
                    //{
                    //    userplan.ServicePaymentId = null;
                    //}

                    bool updatePaymentLog = Client.UpdatePaymentStatus(UserServesPaymentRecord.PaymentTransactionId ?? 0, LP.WSC.Core.wsPaymentGateWay.PaymentStatus.AuthorisedAndCancelled, UserServesPaymentRecord.PAYID, 0, "COD-Refound", "COD-Refound");
                    if (updatePaymentLog)
                    {
                        UserServesPaymentRecord.IsConfirmed = false;
                        UserServesPaymentRecord.PaymentStatus = 7;
                        //db.ServicePayment.Remove(UserServesPaymentRecord);
                    }

                    db.SaveChanges();

                }

            }
        }

        public GetPendingDeliveryResponse GetPendingDeliveryReuest(int RegId)
        {
            GetPendingDeliveryResponse response = new GetPendingDeliveryResponse();
            DeliveryCommunicator.ProductsResponse ProductsResponseobj = new DeliveryCommunicator.ProductsResponse();
            DeliveryCommunicator.TimeResponse TimeResponseobj = new DeliveryCommunicator.TimeResponse();

            using (WSCEntities db = new WSCEntities())
            {
                var request = db.DeliveryRequest.Where(x => x.RegID == RegId && 
                (x.IsSimAttached.HasValue && x.IsSimAttached ==true && 
                (x.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial
                || x.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery
                || x.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed) &&
                //( x.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery
                //)
                x.CustomerCancelationTime == null 
                )
                ||
                 (x.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial
                || x.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery
                || x.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed) &&
                x.CustomerCancelationTime == null
                
                ).FirstOrDefault();

                if (request != null)
                {
                    response.DeliveryRequestId = request.ID;
                    response.DeliveryBookingId = request.CareemBookingID;
                }
            }


            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public GetDeliveryAddressResponse GetDeliveryAddress(int regId)
        {
            GetDeliveryAddressResponse response = 
                new GetDeliveryAddressResponse();

            using (WSCEntities db = new WSCEntities())
            {
                var request = db.OnboardingCustomerAddress
                    .Where(a => a.RegId == regId).FirstOrDefault();

                if (request == null)
                {
                    response.Response = 
                        (new ValidationMsg())[ResponseCode.Notfoundanydata].Result;
                    return response;
                }

                double latitude;
                if (!string.IsNullOrEmpty(request.Latitude) &&
                    double.TryParse(request.Latitude, out latitude))
                {
                    response.Latitude = latitude;
                }

                double longitude;
                if (!string.IsNullOrEmpty(request.Longitude) &&
                    double.TryParse(request.Longitude, out longitude))
                {
                    response.Longitude = longitude;
                }

                response.CustomerName = request.CustomerName;
                response.MobileNumber = request.MobileNumber;
                response.AddressDetails = request.AddressDetails;
                response.NavigationInstructions = request.NavigationInstruction;
            }

            response.Response = 
                (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }

        public EndDeliveryResponse EndDeliveryReuest(int bookingId)
        {
            EndDeliveryResponse response = new EndDeliveryResponse();

            using (WSCEntities db = new WSCEntities())
            {
                var request = db.DeliveryRequest.Where(x => x.CareemBookingID == bookingId.ToString()).FirstOrDefault();
                if (request != null)
                {
                    request.IsSimAttached = true;
                    db.SaveChanges();
                }
                else
                {
                    response.Response = (new ValidationMsg())[ResponseCode.Bookingdoesnotexist].Result;
                    return response;
                }
            }
            response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return response;
        }
    }
}
