using CallDeliveryAPIs.CarryDataContracts;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.NobillCommunicator;
using LP.WSC.NobillCommunicator.VMNobillAPIs;
using Microsoft.ServiceBus.Messaging;
using System;
using System.Configuration;
using System.Linq;
using System.ServiceModel;


namespace LP.WSC.Micro.NBO.CheckDeliveryStatus
{
    public class CheckDeliveryStatus
    {

        private int ExpectedTime_TripEndedInMin = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTime_TripEndedInMin"] ?? "10");
        private string[] CarryDummyDrivers = System.Configuration.ConfigurationManager.AppSettings["CarryDummyDrivers"].Split(',');

        public bool CheckStatus(string bookingID, string regId)
        {
            bool isActivationPending = false;
            int RegID = String.IsNullOrEmpty(regId) ? 0 : Convert.ToInt32(regId);
            DeliveryCommunicator.TrackInformationResponse TrackInformationResponseobj = new DeliveryCommunicator.TrackInformationResponse();
            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.CareemBookingID == bookingID);
                DeliveryTrackingStatus status = db.DeliveryTrackingStatus.OrderByDescending(p => p.LastUpdateDate).FirstOrDefault(p => p.CourierBookingID == bookingID);
                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    bool isTripEnded = IsTripEnded(bookingID, RegID,out isActivationPending);

                    if (isTripEnded == true && isActivationPending == true)
                    {
                        return true;
                    }
                    
                    TrackInformationResponseobj = Client.GetTrackInformation(bookingID, RegID);

                    if (string.IsNullOrEmpty(TrackInformationResponseobj.code))//will not check the isTripEnded => to make sure the delivery will not assign to another driver 
                    {
                        if (CarryDummyDrivers.Any(p => p == deliveryRequest.DriverName) && TrackInformationResponseobj.driver_details!=null && !CarryDummyDrivers.Any(p => p == TrackInformationResponseobj.driver_details.driver_name))
                        {
                            if (TrackInformationResponseobj.driver_details != null)
                            {
                                deliveryRequest.DriverName = TrackInformationResponseobj.driver_details.driver_name;
                                deliveryRequest.DriverImageURL = TrackInformationResponseobj.driver_details.driver_picture;
                                deliveryRequest.DriverPhoneNumber = TrackInformationResponseobj.driver_details.driver_number;
                            }
                            if (TrackInformationResponseobj.vehicle_details != null)
                            {
                                deliveryRequest.VehicleColor = TrackInformationResponseobj.vehicle_details.color;
                                deliveryRequest.VehicleMake = TrackInformationResponseobj.vehicle_details.make;
                                deliveryRequest.VehiclePlateNumber = TrackInformationResponseobj.vehicle_details.license_plate;
                                deliveryRequest.VehicleModel = TrackInformationResponseobj.vehicle_details.model;
                            }
                            db.SaveChanges();
                        }
                            if (status == null)
                        {
                            if (TrackInformationResponseobj.driver_location_details == null)
                            {
                                TrackInformationResponseobj.driver_location_details = new DeliveryCommunicator.DriverLocationDetails();
                            }
                            status = new DeliveryTrackingStatus() { CourierBookingID = bookingID, IsTripEnded = isTripEnded, LastUpdateDate = DateTime.Now, Status = TrackInformationResponseobj.status, ETA = TrackInformationResponseobj.eta.ToString(), Latitude = TrackInformationResponseobj.driver_location_details.latitude.ToString(), Longitude = TrackInformationResponseobj.driver_location_details.longitude.ToString(), RegId = RegID, DeliveryRequestId = deliveryRequest.ID };
                            db.DeliveryTrackingStatus.Add(status);
                            UpdateDeliveryRequest(deliveryRequest.ID, TrackInformationResponseobj.status, TrackInformationResponseobj.eta, false);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(TrackInformationResponseobj.status))
                            {
                                if (TrackInformationResponseobj.status == status.Status)
                                {
                                    if (TrackInformationResponseobj.driver_location_details == null)
                                    {
                                        TrackInformationResponseobj.driver_location_details = new DeliveryCommunicator.DriverLocationDetails();
                                    }

                                    status.LastUpdateDate = DateTime.Now;
                                    status.ETA = TrackInformationResponseobj.eta.ToString();
                                    status.Latitude = TrackInformationResponseobj.driver_location_details.latitude.ToString();
                                    status.Longitude = TrackInformationResponseobj.driver_location_details.longitude.ToString();
                                    status.IsTripEnded = isTripEnded;

                                }
                                else
                                {
                                    if (TrackInformationResponseobj.driver_location_details == null)
                                    {
                                        TrackInformationResponseobj.driver_location_details = new DeliveryCommunicator.DriverLocationDetails();
                                    }
                                    status = new DeliveryTrackingStatus() { CourierBookingID = bookingID, IsTripEnded = isTripEnded, LastUpdateDate = DateTime.Now, Status = TrackInformationResponseobj.status, ETA = TrackInformationResponseobj.eta.ToString(), Latitude = TrackInformationResponseobj.driver_location_details.latitude.ToString(), Longitude = TrackInformationResponseobj.driver_location_details.longitude.ToString(),RegId=RegID,DeliveryRequestId= deliveryRequest.ID };
                                    UpdateDeliveryRequest(deliveryRequest.ID, TrackInformationResponseobj.status, TrackInformationResponseobj.eta, false);
                                    db.DeliveryTrackingStatus.Add(status);
                                }
                            }
                        }

                        if (status != null && status.TripEndedDate == null && (TrackInformationResponseobj.status.ToLower() == "trip_ended"))
                        {
                            status.TripEndedDate = DateTime.Now;
                            UpdateDeliveryRequest(deliveryRequest.ID, TrackInformationResponseobj.status,-1, false);
                        }
                        db.SaveChanges();
                        if (isTripEnded)
                        {
                            var incomingProperties = OperationContext.Current.IncomingMessageProperties;
                            BrokeredMessageProperty property = (BrokeredMessageProperty)incomingProperties[BrokeredMessageProperty.Name];
                            property.Message.Complete();
                            if (deliveryRequest.RequestStatus == 3 && TrackInformationResponseobj.status.ToLower() == "canceled")
                            {
                                _CheckDeliveryStatus.NotificationIntegration notificationIntegration = new _CheckDeliveryStatus.NotificationIntegration();
                                try
                                {
                                    string CancelationReason = TrackInformationResponseobj.cancelation_reason;
                                    int CancelationReasonID = -1;

                                    if (!String.IsNullOrEmpty(TrackInformationResponseobj.cancelation_reason) && int.TryParse(TrackInformationResponseobj.cancelation_reason, out CancelationReasonID))
                                    {
                                        DeliveryCancellationReason deliveryCancellationReason = db.DeliveryCancellationReason.FirstOrDefault(p => p.ID == CancelationReasonID);
                                        if (deliveryCancellationReason != null)
                                        {
                                            CancelationReason = deliveryCancellationReason.Value;
                                        }
                                    }

                                    UpdateDeliveryRequest(deliveryRequest.ID, TrackInformationResponseobj.status, -1, true, CancelationReason, CancelationReasonID);
                                    notificationIntegration.CallNotification("CheckDeliveryStatus", deliveryRequest.Registration.Email ?? "");

                                }
                                catch { };
                            }
                            return true;
                        }
                        return true;
                    }
                    else
                    {
                        if (TrackInformationResponseobj.code == "BK-0013")
                        {
                            status = new DeliveryTrackingStatus() { CourierBookingID = bookingID, IsTripEnded = true, LastUpdateDate = DateTime.Now, Status = "CANCELED", ETA = "-1", Latitude = "0", Longitude = "0", RegId = RegID, DeliveryRequestId = deliveryRequest.ID };
                            db.DeliveryTrackingStatus.Add(status);
                            db.SaveChanges();
                            UpdateDeliveryRequest(deliveryRequest.ID, "CANCELED", -1, true);
                        }
                        var incomingProperties = OperationContext.Current.IncomingMessageProperties;
                        BrokeredMessageProperty property = (BrokeredMessageProperty)incomingProperties[BrokeredMessageProperty.Name];
                        property.Message.Complete();
                        return true;
                    }
                }
            }
        }

        public bool IsTripEnded(string bookingId, int regId, out bool isActivationPending)
        {
            isActivationPending = false;
            DeliveryTrackingStatus DeliveryTracking = null;
            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.CareemBookingID == bookingId);
                if (deliveryRequest != null)
                    DeliveryTracking = db.DeliveryTrackingStatus.OrderByDescending(p => p.LastUpdateDate).FirstOrDefault(p => p.CourierBookingID == bookingId);//&& (p.Status.ToLower() == "trip_ended" || p.Status.ToLower() == "trip_started"));

                if (DeliveryTracking != null && DeliveryTracking.Status != null && (DeliveryTracking.Status.ToLower() == "canceled" || DeliveryTracking.Status.ToLower() == "rejected_due_to_capacity" || DeliveryTracking.Status.ToLower() == "rejected_due_to_black_out" || DeliveryTracking.Status.ToLower() == "rejected_due_to_no_drivers"))
                {
                    return true;
                }
                else if (DeliveryTracking != null && DeliveryTracking.Status != null && (DeliveryTracking.Status.ToLower() == "trip_ended"))
                {

                      isActivationPending = IsActivationPending(deliveryRequest.ID, DeliveryTracking.TripEndedDate.Value, deliveryRequest.OperationType.Value);
                    return true;
                }
                return false;
            }
        }

        private void UpdateDeliveryRequest(int id, string status, int ETA = -1, bool IsCanceledByDriver = false, string DriverCancelationReason = "", int DriverCancelationReasonId = -1)
        {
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

                        delivery.DeliveryStatusId = (int)HomeDeliveryStatus.DriverComing;
                    }
                    if (delivery.DriverHereDateTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.DRIVER_HERE.ToString().ToLower())
                    {
                        delivery.DriverHereDateTime = DateTime.Now;
                        delivery.DeliveryStatusId = (int)HomeDeliveryStatus.DriverHere;

                        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "DeliveryDriverArrived");
                    }
                    if (delivery.TripEndedDateTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower())
                    {
                        delivery.TripEndedDateTime = DateTime.Now;
                    }
                    if (delivery.DriverCancelationTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() && IsCanceledByDriver)
                    {
                        delivery.DriverCancelationTime = DateTime.Now;
                        delivery.DeliveryClosingReason = (int)ClosingReason.CanceledByDriver;
                        delivery.ClosedDateTime = DateTime.Now;
                        delivery.DeliveryStatusId = (int)HomeDeliveryStatus.Closed;
                        LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "DeliveryCancelledByDriver");
                        if (!string.IsNullOrEmpty(DriverCancelationReason))
                        {
                            delivery.DriverCancelationReason = DriverCancelationReason;
                            if (DriverCancelationReasonId != -1)
                                delivery.DriverCancellationID = DriverCancelationReasonId;
                        }
                    }
                    db.SaveChanges();
                }
            }
        }

        public bool IsActivationPending(int id, DateTime tripEndedDate,int opreationType)
        {
            bool IsPending = true;
            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest delivery = db.DeliveryRequest.FirstOrDefault(p => p.ID == id);

                int CommitReservationStatus = (int)ReservationType.commit;
                if (delivery.OperationType == (int)OperationType.ActivationSIM || delivery.OperationType == (int)OperationType.CustomerHasSIM)
                {

                    if (db.Booked_Numbers.Any(p => p.RegId == delivery.RegID && p.ReservationStatus == CommitReservationStatus && p.BookingStatus == 1))
                    {
                        delivery.DeliveryClosingReason = (int)ClosingReason.ActivationDone;
                        delivery.ClosedDateTime = DateTime.Now;
                        delivery.DeliveryStatusId = (int)HomeDeliveryStatus.Closed;
                        IsPending = false;
                    }
                    else
                    {
                        if (tripEndedDate.AddMinutes(30) < DateTime.Now)
                        {
                            delivery.DeliveryClosingReason = (int)ClosingReason.ActivationFailed;
                            delivery.ClosedDateTime = DateTime.Now;
                            delivery.DeliveryStatusId = (int)HomeDeliveryStatus.Closed;
                            IsPending = false;
                        }                      
                    }
                }
                else if (delivery.OperationType == (int)OperationType.LostSIM)
                {
                    try
                    {
                        Booked_Numbers Number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == delivery.RegID && p.ReservationStatus == CommitReservationStatus && p.BookingStatus == 1);
                        if (Number != null)
                        {
                            SubscribtionData subscribtionDetails = null;
                            int result = NobillCustomerDetails.GetSubscribtionData(Number.BookedNumber, out subscribtionDetails);

                            if (subscribtionDetails.blocked== blocked.notBlocked)
                            {
                                delivery.DeliveryClosingReason = (int)ClosingReason.SimRepalcementDone;
                                delivery.ClosedDateTime = DateTime.Now;
                                delivery.DeliveryStatusId = (int)HomeDeliveryStatus.Closed;
                                IsPending = false;
                            }
                        }
                        else
                        {
                            if (tripEndedDate.AddMinutes(30) < DateTime.Now)
                            {
                                delivery.DeliveryClosingReason = (int)ClosingReason.SimRepalcementFailed;
                                delivery.ClosedDateTime = DateTime.Now;
                                delivery.DeliveryStatusId = (int)HomeDeliveryStatus.Closed;
                                IsPending = false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        LP.WSC.Core.Logs.Logs.Error(ex, string.Format("Operation:{0} RegID:{1} Step:{2}", delivery.OperationType, delivery.RegID, CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString()));
                    }
                }
                db.SaveChanges();
                return IsPending;
            }
        }
    }
}
