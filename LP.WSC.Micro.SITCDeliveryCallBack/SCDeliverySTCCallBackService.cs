using System;
using System.Collections.Generic;
using System.ServiceModel;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContact.ExternalApis;
using VMSA.Common.AuditLog;
using LP.WSC.Core.Utilites;
using System.ServiceModel.Web;
using System.Linq;
using RestSharp;
using System.Configuration;
using Newtonsoft.Json;
using LP.WSC.Micro.DataContact.DeliverySTCCallBackService;
using System.ServiceModel.Description;
using LP.WSC.DataAccess;
using LP.WSC.Core.wsPaymentGateWay;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;


namespace LP.WSC.Micro.DeliverySTCCallBackService
{

    public class SCDeliverySTCCallBackService : SCDeliverySTCCallBackServicecs
    {
        private static string SCAPIPendingReservationtURL = ConfigurationManager.AppSettings["SCAPIPendingReservationtURL"];
        private static string PendingReservationApiURL = ConfigurationManager.AppSettings["PendingReservationApiURL"];
        private static string SCAPIConfirmationURL = ConfigurationManager.AppSettings["SCAPIConfirmationURL"];
        private static string ConfirmationApiURL = ConfigurationManager.AppSettings["ConfirmationApiURL"];
        private static Boolean AllowedCOD = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowedCOD"]);

        //public Boolean ShipaCallBackService(string deliverybookingID, string status, string eta, string Longitude, string Latitude, string CancellationReason, bool CODAmountCollected)
        //{
        //    //using (cs.DeliveryCallBack.DeliveryCallbackClient client = new cs.DeliveryCallBack.DeliveryCallbackClient())
        //    //{
        //    //    client.ClientCredentials.UserName.UserName = "Shipa";
        //    //    client.ClientCredentials.UserName.Password = "$=9u,F#v";
        //    //    client.UpdateDeliveryRequest(deliverybookingID, status, eta, Longitude, Latitude, CancellationReason, CODAmountCollected);
        //    //}
        //    //DeliveryRequest DeliveryDetails = new DeliveryRequest();
        //    //WSCEntities db = new WSCEntities();
        //    //if (deliverybookingID!=null && deliverybookingID!=string.Empty ) DeliveryDetails = db.DeliveryRequest.FirstOrDefault(x => x.CareemBookingID == deliverybookingID);

        //    //if (status == "DRIVER_HERE")
        //    //{
        //    //    Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == DeliveryDetails.RegID);
        //    //    NotificationEngine notification = new NotificationEngine();
        //    //    notification.CallNotification("CheckStatus", UserDetails.Email, new PostEventData() { }, "DeliveryDriverArrived").GetAwaiter().GetResult();
        //    //}

        //    //if (status == "CANCELED" && DeliveryDetails.DriverCancellationID!=null)
        //    //{
        //    //    Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == DeliveryDetails.RegID);
        //    //    NotificationEngine notification = new NotificationEngine();
        //    //    notification.CallNotification("CheckStatus", UserDetails.Email, new PostEventData() { }, "DeliveryCancelledByDriver").GetAwaiter().GetResult();
        //    //}

        //    ////------------------------------------Add payment record in Delivery Arrived And it is COD ----------------------------------------------------

        //    //if (status.ToLower() == CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString().ToLower())
        //    //{
        //    //    //---------------------------------------------New COD part ------------------------------------------------------------------
        //    //    bool UserServesPayment = db.ServicePayment.Any(x => x.ID == DeliveryDetails.ServicePaymentId && x.IsConfirmed == true && x.PaymentStatus == 4);
        //    //    if (DeliveryDetails.AmountToCollect > 0 && !UserServesPayment) logPaymentRecord(DeliveryDetails);
        //    //    //-----------------------------------------------------------------------------------------------------------------------------
        //    //}

        //    return true;
        //}
      
        public DataContact.DeliverySTCCallBackService.booleanResult UpdateDeliveryRequest(string shipment_id, string status_code, string agent_first_name, string agent_last_name, string agent_mobile, string agent_national_id)
        {
            DataContact.DeliverySTCCallBackService.booleanResult results = new DataContact.DeliverySTCCallBackService.booleanResult();
            try
            {

                DeliverBookingStatus RequestStatus = DeliverBookingStatus.DRIVER_COMING;
                if (status_code.ToLower() == "assigned" || status_code.ToLower() == "confirmed")
                    RequestStatus = DeliverBookingStatus.DRIVER_COMING;
                //if (status_code.ToLower() == "confirmed")
                //    RequestStatus = DeliverBookingStatus.DRIVER_HERE;
                if (status_code.ToLower() == "delivered" || status_code.ToLower() == "complete")
                    RequestStatus = DeliverBookingStatus.TRIP_ENDED;
                if (status_code.ToLower() == "cancel" || status_code.ToLower() == "cancelled" || status_code.ToLower() == "rejected after dispatch" || status_code.ToLower() == "dropoff cancel")
                    RequestStatus = DeliverBookingStatus.CANCELED;

                using (WSCEntities db = new WSCEntities())
                {
                    var deliveryrequest = db.DeliveryRequest.FirstOrDefault(x => x.CareemBookingID == shipment_id);

                    var SaveDeliveryRequest = new DataAccess.DeliveryRequestTracking()
                    {
                        DateTime = DateTime.Now,
                        DeliveryRequestID = deliveryrequest.ID,
                        Status = RequestStatus.ToString(),
                        ETA = "0",
                        Latitude = deliveryrequest.Longitude,
                        Longitude = deliveryrequest.Longitude
                    };
                    db.DeliveryRequestTracking.Add(SaveDeliveryRequest);
                    if (deliveryrequest != null)
                    {
                        // deliveryrequest.RequestStatus = (int)RequestStatus;
                        if (/*deliveryrequest.DriverComingDateTime == null*/ /*&& deliveryrequest.DriverArrivingETA == null*/ /*&&*/ (int)RequestStatus == (int)CallDeliveryAPIs.DeliverBookingStatus.DRIVER_COMING)
                        {
                            deliveryrequest.DriverComingDateTime = DateTime.Now;
                            deliveryrequest.RequestStatus = (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed;
                            //if (int.Parse(eta) > 0)
                            //{
                            //    deliveryrequest.DriverArrivingETA = DateTime.Now.AddSeconds(int.Parse(eta));
                            //}

                            deliveryrequest.DeliveryStatusId = (int)DataContact.DeliverySTCCallBackService.HomeDeliveryStatus.DriverComing;

                            DeliveryTrackingStatus status = new DeliveryTrackingStatus() { CourierBookingID = shipment_id, IsTripEnded = false, LastUpdateDate = DateTime.Now, Status = RequestStatus.ToString(), ETA = "0", Latitude = deliveryrequest.Latitude.ToString(), Longitude = deliveryrequest.Longitude.ToString(), RegId = deliveryrequest.RegID, DeliveryRequestId = deliveryrequest.ID };
                            db.DeliveryTrackingStatus.Add(status);

                        }
                        if (deliveryrequest.DriverHereDateTime == null && (int)RequestStatus == (int)CallDeliveryAPIs.DeliverBookingStatus.DRIVER_HERE)
                        {
                            deliveryrequest.DriverHereDateTime = DateTime.Now;
                            deliveryrequest.DeliveryStatusId = (int)DataContact.DeliverySTCCallBackService.HomeDeliveryStatus.DriverHere;
                            deliveryrequest.RequestStatus = (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed;
                            Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == deliveryrequest.RegID);
                            NotificationEngine notification = new NotificationEngine();
                            notification.CallNotification("CheckStatus", UserDetails.Email, new PostEventData() { }, "DeliveryDriverArrived").GetAwaiter().GetResult();
                            //LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "DeliveryDriverArrived");
                            DeliveryTrackingStatus status = new DeliveryTrackingStatus() { CourierBookingID = shipment_id, IsTripEnded = false, LastUpdateDate = DateTime.Now, Status = RequestStatus.ToString(), ETA = "0", Latitude = deliveryrequest.Latitude.ToString(), Longitude = deliveryrequest.Longitude.ToString(), RegId = deliveryrequest.RegID, DeliveryRequestId = deliveryrequest.ID };
                            db.DeliveryTrackingStatus.Add(status);

                        }
                        if (deliveryrequest.TripEndedDateTime == null && (int)RequestStatus == (int)CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED)
                        {
                            deliveryrequest.TripEndedDateTime = DateTime.Now;
                            deliveryrequest.DeliveryStatusId = (int)DataContact.DeliverySTCCallBackService.HomeDeliveryStatus.Closed;
                            deliveryrequest.DeliveryClosingReason = (int)ClosingReason.ActivationDone;

                            bool UserServesPayment = db.ServicePayment.Any(x => x.ID == deliveryrequest.ServicePaymentId && x.IsConfirmed == true && x.PaymentStatus == 4);
                            if (deliveryrequest.AmountToCollect > 0 && !UserServesPayment/* && CODAmountCollected*/) logPaymentRecord(deliveryrequest);
                            DeliveryTrackingStatus status = new DeliveryTrackingStatus() { CourierBookingID = shipment_id, IsTripEnded = true, LastUpdateDate = DateTime.Now, Status = RequestStatus.ToString(), ETA = "0", Latitude = deliveryrequest.Latitude.ToString(), Longitude = deliveryrequest.Longitude.ToString(), RegId = deliveryrequest.RegID, DeliveryRequestId = deliveryrequest.ID };
                            db.DeliveryTrackingStatus.Add(status);
                        }
                        if (deliveryrequest.DriverCancelationTime == null && RequestStatus.ToString().ToLower() == CallDeliveryAPIs.DeliverBookingStatus.CANCELED.ToString().ToLower() /*&& IsCanceledByDriver*/)
                        {
                            deliveryrequest.DriverCancelationTime = DateTime.Now;
                            deliveryrequest.DeliveryClosingReason = (int)ClosingReason.CanceledByDriver;
                            deliveryrequest.ClosedDateTime = DateTime.Now;
                            deliveryrequest.DeliveryStatusId = (int)DataContact.DeliverySTCCallBackService.HomeDeliveryStatus.Closed;
                            deliveryrequest.RequestStatus = (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Canceled;
                            //LP.WSC.Core.SessionsManagement.HttpClientContext.Add("ResponseCode", "DeliveryCancelledByDriver");
                            //if (!string.IsNullOrEmpty(CancellationReason))
                            //{
                            //    deliveryrequest.DriverCancelationReason = CancellationReason;
                            //    if (cancellationReasonID != -1)
                            //        deliveryrequest.DriverCancellationID = cancellationReasonID;
                            //}


                            Registration UserDetails = db.Registration.FirstOrDefault(x => x.ID == deliveryrequest.RegID);
                            NotificationEngine notification = new NotificationEngine();
                            notification.CallNotification("CheckStatus", UserDetails.Email, new PostEventData() { }, "DeliveryCancelledByDriver").GetAwaiter().GetResult();
                            DeliveryTrackingStatus status = new DeliveryTrackingStatus() { CourierBookingID = shipment_id, IsTripEnded = true, LastUpdateDate = DateTime.Now, Status = RequestStatus.ToString(), ETA = "0", Latitude = deliveryrequest.Latitude.ToString(), Longitude = deliveryrequest.Longitude.ToString(), RegId = deliveryrequest.RegID, DeliveryRequestId = deliveryrequest.ID };
                            db.DeliveryTrackingStatus.Add(status);
                        }
                        db.SaveChanges();
                        results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                        return results;

                    }

                }
                results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return results;
            }

            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.Error(ex, string.Format("Operation:{0} shipment_id:{1} Step:{2}", "opertion", shipment_id, CallDeliveryAPIs.DeliverBookingStatus.TRIP_ENDED.ToString()));
                results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return results;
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
                //-----------------Old Table---------------
                //string RequestSessionid = db.WSCAPISession.OrderByDescending(s => s.ID).FirstOrDefault(s => s.APIValue == UserInformation.ID.ToString() && s.APIKey == "RegId").WSCAPISessionID;
                //string RequestDevice = db.WSCAPISession.FirstOrDefault(s => s.WSCAPISessionID == RequestSessionid && s.APIKey == "DeviceID").APIValue;
                //-----------------------------------------
                //-----------------New Table---------------
                string RequestSessionid = db.WSCSession.Include("WSCSessionData").OrderByDescending(s => s.ID).FirstOrDefault(s => s.WSCSessionData.FirstOrDefault(x => x.APIValue == UserInformation.ID.ToString()) != null && s.WSCSessionData.FirstOrDefault(c => c.APIKey == "RegId") != null).WSCAPISessionID;
                string RequestDevice = db.WSCSession.Include("WSCSessionData").FirstOrDefault(s => s.WSCAPISessionID == RequestSessionid && s.WSCSessionData.FirstOrDefault(x => x.APIKey == "DeviceID") != null).WSCSessionData.FirstOrDefault().APIValue;
                //-----------------------------------------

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
                    ConfirmationRequest.AddHeader("Sessionid", RequestSessionid /*HttpClientContext.Get("APISessionId")*/);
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
                    SummaryRequest.AddHeader("Sessionid", RequestSessionid/*HttpClientContext.Get("APISessionId")*/);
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
