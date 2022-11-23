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
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.wsPaymentGateWay;
using System.Collections.Generic;

using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Extras;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;
using RestSharp;

namespace LP.WSC.Micro.NBO.CheckDeliveryStatus
{
    public class CheckDeliveryStatus
    {

        private int ExpectedTime_TripEndedInMin = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTime_TripEndedInMin"] ?? "10");
        private string[] CarryDummyDrivers = System.Configuration.ConfigurationManager.AppSettings["CarryDummyDrivers"].Split(',');
        private static List<string> _VirginlstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["VirginDigitalSubsriptionTypes"]?.Split(',').ToList();
        private static List<string> _FRiENDilstDigitalSubsriptionTypes = ConfigurationManager.AppSettings["FRiENDiDigitalSubsriptionTypes"]?.Split(',').ToList();


        private static string NotificationBrandFriendi = ConfigurationManager.AppSettings["NotificationBrandFriendi"] ?? "friendi";
        private static string NotificationBrandVirgin = ConfigurationManager.AppSettings["NotificationBrandVirgin"] ?? "virgin";

        public bool CheckStatus(string bookingID, string regId)
        {
            bool isActivationPending = false;
            int RegID = String.IsNullOrEmpty(regId) ? 0 : Convert.ToInt32(regId);
            string subscriptionType, brand = string.Empty;

            LP.WSC.Micro.NBO.CheckDeliveryStatus.DeliveryCommunicator.TrackInformationResponse TrackInformationResponseobj = new LP.WSC.Micro.NBO.CheckDeliveryStatus.DeliveryCommunicator.TrackInformationResponse();
            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.CareemBookingID == bookingID);
                DeliveryTrackingStatus status = db.DeliveryTrackingStatus.OrderByDescending(p => p.LastUpdateDate).FirstOrDefault(p => p.CourierBookingID == bookingID);
                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                {
                    bool isTripEnded = IsTripEnded(bookingID, RegID, out isActivationPending);

                    if (isTripEnded == true && isActivationPending == true)
                    {
                        return true;
                    }

                    TrackInformationResponseobj = Client.GetTrackInformation(bookingID, RegID);

                    if (string.IsNullOrEmpty(TrackInformationResponseobj.code))//will not check the isTripEnded => to make sure the delivery will not assign to another driver 
                    {
                        if (CarryDummyDrivers.Any(p => p == deliveryRequest.DriverName) && TrackInformationResponseobj.driver_details != null && !CarryDummyDrivers.Any(p => p == TrackInformationResponseobj.driver_details.driver_name))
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
                                    //if (TrackInformationResponseobj.driver_location_details == null)
                                    //{
                                    //    TrackInformationResponseobj.driver_location_details = new IDeliveryCommunicator.DriverLocationDetails();
                                    //}
                                    status = new DeliveryTrackingStatus() { CourierBookingID = bookingID, IsTripEnded = isTripEnded, LastUpdateDate = DateTime.Now, Status = TrackInformationResponseobj.status, ETA = TrackInformationResponseobj.eta.ToString(), Latitude = TrackInformationResponseobj.driver_location_details.latitude.ToString(), Longitude = TrackInformationResponseobj.driver_location_details.longitude.ToString(), RegId = RegID, DeliveryRequestId = deliveryRequest.ID };
                                    UpdateDeliveryRequest(deliveryRequest.ID, TrackInformationResponseobj.status, TrackInformationResponseobj.eta, false);
                                    db.DeliveryTrackingStatus.Add(status);
                                }
                            }
                        }

                        if (status != null && status.TripEndedDate == null && (TrackInformationResponseobj.status.ToLower() == "trip_ended"))
                        {
                            status.TripEndedDate = DateTime.Now;
                            UpdateDeliveryRequest(deliveryRequest.ID, TrackInformationResponseobj.status, -1, false);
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

                                    int RegId = Convert.ToInt32(regId);
                                    var MSISDN = db.Booked_Numbers.Where(x => x.RegId.Value == RegId).FirstOrDefault().BookedNumber;

                                    string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);

                                    if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                                    {
                                        if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                            brand = NotificationBrandVirgin;

                                        if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                            brand = NotificationBrandFriendi;
                                    }


                                    notificationIntegration.CallNotification("CheckDeliveryStatus", deliveryRequest.Registration.Email ?? "", brand);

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

        private bool UpdateDeliveryRequest(int id, string status, int ETA = -1, bool IsCanceledByDriver = false, string DriverCancelationReason = "", int DriverCancelationReasonId = -1)
        {
            try
            {
                string subscriptionType, brand = string.Empty;

                using (WSCEntities db = new WSCEntities())
                {
                    NotificationEngine notification = new NotificationEngine();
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

                            Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == delivery.RegID);

                            var MSISDN = db.Booked_Numbers.Where(x => x.RegId == UserDetails.ID).FirstOrDefault().BookedNumber;

                            string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);

                            if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                            {
                                if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    brand = NotificationBrandVirgin;

                                if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    brand = NotificationBrandFriendi;
                            }

                            notification.CallNotification("CheckStatus", UserDetails.Email, new PostEventData() { }, "DeliveryDriverArrived", brand).GetAwaiter().GetResult();
                        }
                        if (delivery.TripEndedDateTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower())
                        {
                            delivery.TripEndedDateTime = DateTime.Now;
                            delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                            delivery.DeliveryClosingReason = (int)ClosingReason.ActivationDone;

                            bool UserServesPayment = db.ServicePayment.Any(x => x.ID == delivery.ServicePaymentId && x.IsConfirmed == true && x.PaymentStatus == 4);
                            if (delivery.AmountToCollect > 0 && !UserServesPayment) logPaymentRecord(delivery);
                        }
                        if (delivery.DriverCancelationTime == null && status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() && IsCanceledByDriver)
                        {
                            delivery.DriverCancelationTime = DateTime.Now;
                            delivery.DeliveryClosingReason = (int)ClosingReason.CanceledByDriver;
                            delivery.ClosedDateTime = DateTime.Now;
                            delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                            Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == delivery.RegID);


                            var MSISDN = db.Booked_Numbers.Where(x => x.RegId == UserDetails.ID).FirstOrDefault().BookedNumber;

                            string NobillAccountNo = CommonUtilites.GetNobillAccountNumber(MSISDN, out subscriptionType);

                            if (!string.IsNullOrWhiteSpace(NobillAccountNo))
                            {
                                if (_VirginlstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    brand = NotificationBrandVirgin;

                                if (_FRiENDilstDigitalSubsriptionTypes.Any(s => s == subscriptionType))
                                    brand = NotificationBrandFriendi;
                            }

                            notification.CallNotification("CheckStatus", UserDetails.Email, new PostEventData() { }, "DeliveryCancelledByDriver", brand).GetAwaiter().GetResult();
                            if (!string.IsNullOrEmpty(DriverCancelationReason))
                            {
                                delivery.DriverCancelationReason = DriverCancelationReason;
                                if (DriverCancelationReasonId != -1)
                                    delivery.DriverCancellationID = DriverCancelationReasonId;
                            }
                        }
                        db.SaveChanges();
                        return true;
                    }
                    else return false;
                }
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, string.Format("Operation:{0} RegID:{1}", "UpdateDeliveryRequestInCheckStatus", id));
                return false;
            }
        }

        public bool IsActivationPending(int id, DateTime tripEndedDate, int opreationType)
        {
            bool IsPending = true;
            using (WSCEntities db = new WSCEntities())
            {
                DeliveryRequest delivery = db.DeliveryRequest.FirstOrDefault(p => p.ID == id);

                int CommitReservationStatus = (int)ReservationType.commit;
                if (delivery.OperationType == (int)Core.Utilites.OperationType.ActivationSIM || delivery.OperationType == (int)Core.Utilites.OperationType.CustomerHasSIM)
                {

                    if (db.Booked_Numbers.Any(p => p.RegId == delivery.RegID && p.ReservationStatus == CommitReservationStatus && p.BookingStatus == 1))
                    {
                        delivery.DeliveryClosingReason = (int)ClosingReason.ActivationDone;
                        delivery.ClosedDateTime = DateTime.Now;
                        delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                        IsPending = false;
                    }
                    else
                    {
                        if (tripEndedDate.AddMinutes(30) < DateTime.Now)
                        {
                            delivery.DeliveryClosingReason = (int)ClosingReason.ActivationFailed;
                            delivery.ClosedDateTime = DateTime.Now;
                            delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                            IsPending = false;
                        }
                    }
                }
                else if (delivery.OperationType == (int)Core.Utilites.OperationType.LostSIM)
                {
                    try
                    {
                        Booked_Numbers Number = db.Booked_Numbers.FirstOrDefault(p => p.RegId == delivery.RegID && p.ReservationStatus == CommitReservationStatus && p.BookingStatus == 1);
                        if (Number != null)
                        {
                            SubscribtionData subscribtionDetails = null;
                            int result = NobillCustomerDetails.GetSubscribtionData(Number.BookedNumber, out subscribtionDetails);

                            if (subscribtionDetails.blocked == blocked.notBlocked)
                            {
                                delivery.DeliveryClosingReason = (int)ClosingReason.SimRepalcementDone;
                                delivery.ClosedDateTime = DateTime.Now;
                                delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                                IsPending = false;
                            }
                        }
                        else
                        {
                            if (tripEndedDate.AddMinutes(30) < DateTime.Now)
                            {
                                delivery.DeliveryClosingReason = (int)ClosingReason.SimRepalcementFailed;
                                delivery.ClosedDateTime = DateTime.Now;
                                delivery.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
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

                string RequestSecTokn = db.SCChannels.FirstOrDefault(c => c.ChannelName == "Android").ChannelToken;
                string RequestLoginid = db.ConnectedUsers.OrderByDescending(c => c.ExpiryTime).FirstOrDefault().LoginID;
                //------------------Old Table---------------------
                //string RequestSessionid = db.WSCAPISession.OrderByDescending(s => s.ID).FirstOrDefault(s => s.APIValue == UserInformation.ID.ToString() && s.APIKey == "RegId").WSCAPISessionID;
                //string RequestDevice = db.WSCAPISession.FirstOrDefault(s => s.WSCAPISessionID == RequestSessionid && s.APIKey == "DeviceID").APIValue;
                //-------------------------------------------------

                //------------------ New Table---------------------
                int SessionId = db.WSCSessionData.OrderByDescending(s => s.ID).FirstOrDefault(s => s.APIKey == "RegId" && s.APIValue == UserInformation.ID.ToString()).SessionID;
                WSCSession RequestSession = db.WSCSession.FirstOrDefault(s => s.ID == SessionId);
                string RequestDevice = db.WSCSessionData.FirstOrDefault(s => s.SessionID == RequestSession.ID && s.APIKey == "DeviceID").APIValue;
                //-------------------------------------------------

                if (!ActiveNumber)//------- Main Account to Activate ------------------------
                {
                    List<string> ListOfMSISDN = new List<string>();
                    RestClient ConfirmationClient = new RestClient(ConfigurationManager.AppSettings["SCAPIConfirmationURL"]);
                    RestRequest ConfirmationRequest = new RestRequest(ConfigurationManager.AppSettings["ConfirmationApiURL"], Method.GET);
                    ConfirmationRequest.AddHeader("Sectokn", RequestSecTokn/* HttpClientContext.Get("SecTokn")*/);
                    ConfirmationRequest.AddHeader("Loginid", RequestLoginid/*HttpClientContext.Get("LoginId")*/);
                    ConfirmationRequest.AddHeader("Content-Type", "application/json");
                    ConfirmationRequest.AddHeader("Virgin-Device-Id", RequestDevice /*HttpClientContext.Get("Virgin-Device-Id")*/);
                    ConfirmationRequest.AddHeader("Channelid", "Android" /*HttpClientContext.Get("ChannelID")*/);
                    ConfirmationRequest.AddHeader("Sessionid", RequestSession.WSCAPISessionID /*HttpClientContext.Get("APISessionId")*/);
                    ConfirmationRequest.AddHeader("Userip", "1.1.1.1"/*HttpClientContext.Get("UserIP")*/);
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
                    SummaryRequest.AddHeader("Sectokn", RequestSecTokn /*HttpClientContext.Get("SecTokn")*/);
                    SummaryRequest.AddHeader("Loginid", RequestLoginid/*HttpClientContext.Get("LoginId")*/);
                    SummaryRequest.AddHeader("Content-Type", "application/json");
                    SummaryRequest.AddHeader("Virgin-Device-Id", RequestDevice/*HttpClientContext.Get("Virgin-Device-Id")*/);
                    SummaryRequest.AddHeader("Channelid", "Android"/* HttpClientContext.Get("ChannelID")*/);
                    SummaryRequest.AddHeader("Sessionid", RequestSession.WSCAPISessionID/*HttpClientContext.Get("APISessionId")*/);
                    SummaryRequest.AddHeader("Userip", "1.1.1.1"/*HttpClientContext.Get("UserIP")*/);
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
                                number.ServicePayment = servicePayment;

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
                                paidNumber.ServicePayment = servicePayment;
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

    }
}
