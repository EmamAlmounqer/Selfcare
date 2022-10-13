using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.ConfirmDelivery;
using System.Configuration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.wsPaymentGateWay;
using CallDeliveryAPIs.CarryDataContracts;
using LP.WSC.Core.TaxInvoiceSystem;
using LP.WSC.Core.TaxInvoiceSystemIntegration;
using LP.WSC.Core.POPlanServices;
using RestSharp;
using LP.WSC.Micro.DataContract.Cart;
using LP.WSC.Micro.DataContract.SaveSelectedPlansV3;

namespace LP.WSC.Micro.NBO.ConfirmDelivery.API
{
    public class ConfirmDelivery
    {
        private string CancellationFees = System.Configuration.ConfigurationManager.AppSettings["CancellationFees"];
        private string DeliveryETA = System.Configuration.ConfigurationManager.AppSettings["DeliveryETA"];
        private static int ExpectedTimeOfDelivery = Convert.ToInt32(ConfigurationManager.AppSettings["ExpectedTimeOfDeliveryInMin"]);
        private string NoDeliveryFoundWaitInMin = System.Configuration.ConfigurationManager.AppSettings["NoDeliveryFoundWaitInMin"] ?? "10";
        private static int EventId = Convert.ToInt32(ConfigurationManager.AppSettings["NobillEventNumber_DeliveryCancelFee"]);
        private static decimal VATAmount = Convert.ToDecimal(ConfigurationManager.AppSettings["VATAmount"]);
        private static string VATApplied = ConfigurationManager.AppSettings["VATApplied"];
        private int NumberOfCancelDeliveryWithoutFee = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["NumberOfCancelDeliveryWithoutFee"] ?? "5");
        private string InvoiceDescription = System.Configuration.ConfigurationManager.AppSettings["InvoiceDescription"];
        private static int defaultProductID = Convert.ToInt32(ConfigurationManager.AppSettings["defaultProductID"] ?? "0");
        private static string SCAPIPendingReservationtURL = ConfigurationManager.AppSettings["SCAPIPendingReservationtURL"];
        private static string PendingReservationApiURL = ConfigurationManager.AppSettings["PendingReservationApiURL"];
        private static string SCAPIConfirmationURL = ConfigurationManager.AppSettings["SCAPIConfirmationURL"];
        private static string ConfirmationApiURL = ConfigurationManager.AppSettings["ConfirmationApiURL"];
        private static Boolean AllowedCOD = Convert.ToBoolean(ConfigurationManager.AppSettings["AllowedCOD"]);
        private static Boolean disableAbsher = Convert.ToBoolean(ConfigurationManager.AppSettings["disableAbsher"]);

        public string PackageDescription = string.Empty;
        public string PackageName = string.Empty;
        public decimal AmountToCollect = 0;

        public ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation, int regId, string email, bool customerHasSIM, out string Response_Code)
        {
            ConfirmDeliveryResponse ConfirmDeliveryResponseobj = new ConfirmDeliveryResponse();
            DeliveryCommunicator.ProductsResponse ProductsResponseobj = new DeliveryCommunicator.ProductsResponse();
            DeliveryCommunicator.BookingsResponse BookingsResponseobj = new DeliveryCommunicator.BookingsResponse();
            DeliveryCommunicator.TripInformationResponse TripInformationResponseobj = new DeliveryCommunicator.TripInformationResponse();
            DeliveryCommunicator.TimeResponse TimeResponseobj = new DeliveryCommunicator.TimeResponse();
            DeepLinkingGeneration deepLinkingGeneration = new DeepLinkingGeneration();
            List<@params> param = new List<@params>();
            string Url = string.Empty;
            bool flag = false;
            if (ClientContext.Instance["Email"] != null)
                param.Add(new @params { key = "email", value = ClientContext.Instance["Email"] });
            //---------------Check Absher ---------------------

            using (WSCEntities db = new WSCEntities())
            {
                bool haveActiveBookedNumber = db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.IsPrimary);

                if (!disableAbsher && db.AbsherDetails.FirstOrDefault(x => x.RegID == regId && x.ExpiryTime > DateTime.Now && x.IsValid) == null && !haveActiveBookedNumber)
                {
                    Response_Code = "-6";
                    return ConfirmDeliveryResponseobj;
                }

            }

            if (!customerHasSIM)
            {

                if (operation != (int)Core.Utilites.OperationType.ActivationSIM && operation != (int)Core.Utilites.OperationType.VerificationOnly && operation != (int)Core.Utilites.OperationType.LostSIM && operation != (int)Core.Utilites.OperationType.SIMOnly && operation != (int)Core.Utilites.OperationType.SimReplacement)
                {
                    LP.WSC.Core.Logs.Logs.CourierErrorLogs("ConfirmDeliverSIMNow", "Invalid operation Type.", null);
                    Response_Code = "-3";
                    return ConfirmDeliveryResponseobj;
                }
                using (WSCEntities db = new WSCEntities())
                {
                    Registration user = db.Registration.FirstOrDefault(p => p.ID == regId);
                    if (user != null && user.AccountStatus == (int)AccountStatus.AccountRecoveryWithNewSIMActivation)
                    {

                        operation = (int)Core.Utilites.OperationType.ActivationSIM;


                    }
                    else
                    {
                        if (user != null && user.AccountStatus == (int)AccountStatus.AccountRecovery)
                        {
                            operation = (int)Core.Utilites.OperationType.LostSIM;

                        }
                    }
                }
            }
            else
            {
                if (operation == (int)Core.Utilites.OperationType.SimReplacement) operation = (int)Core.Utilites.OperationType.SimReplacement;
                else operation = (int)Core.Utilites.OperationType.CustomerHasSIM;
                operation = (int)Core.Utilites.OperationType.CustomerHasSIM;
            }

            using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
            {
                //string PackageDescription = string.Empty;
                //string PackageName = string.Empty;
                Booked_Numbers booking = null;
                int SaveDeliveryRequestId = 0;
                try
                {
                    DeliveryRequest delivery = null;
                    bool IsTripEnded = false;
                    string CustomerID = string.Empty;
                    using (WSCEntities db = new WSCEntities())
                    {
                        CustomerID = db.Registration.FirstOrDefault(p => p.ID == regId).CustomerID;
                        booking = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3);
                        if (booking == null)
                        {
                            //Response_Code = "-1";
                            //return new ConfirmDeliveryResponse();
                            booking = new Booked_Numbers();
                        }
                        delivery = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId);
                        if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID))
                        {
                            IsTripEnded = Client.IsTripEnded(delivery.CareemBookingID, regId);
                        }
                        if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) < DateTime.Now || IsTripEnded)
                        {
                            delivery = null;
                        }
                        else
                        {
                            if (delivery != null && delivery.RequestDateTime.AddMinutes(ExpectedTimeOfDelivery) > DateTime.Now && !IsTripEnded && (delivery.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed || delivery.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery))
                            {
                                Response_Code = string.Empty;
                                ConfirmDeliveryResponseobj.DeliveryBookingID = delivery.CareemBookingID;
                                return ConfirmDeliveryResponseobj;
                            }
                        }
                    }
                    if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID) && (delivery.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed || delivery.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery) && delivery.RequestDateTime.AddMinutes(Convert.ToInt32(NoDeliveryFoundWaitInMin)) > DateTime.Now)
                    {
                        if (delivery != null && !IsTripEnded)
                        {
                            ConfirmDeliveryResponseobj.DeliveryBookingID = delivery.CareemBookingID;
                            Response_Code = string.Empty;
                            return ConfirmDeliveryResponseobj;
                        }
                    }

                    //if (delivery != null && !string.IsNullOrEmpty(delivery.CareemBookingID) && (delivery.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.UIRequestStatus.DriverArrived || delivery.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery) && delivery.RequestDateTime.AddMinutes(Convert.ToInt32(NoDeliveryFoundWaitInMin)) > DateTime.Now)
                    //{
                    //    if (delivery != null && !IsTripEnded)
                    //    {
                    //        ConfirmDeliveryResponseobj.DeliveryBookingID = delivery.CareemBookingID;
                    //        Response_Code = string.Empty;
                    //        return ConfirmDeliveryResponseobj;
                    //    }
                    //}
                    int responsecode = 0;

                    SaveDeliveryRequestId = SaveDeliveryRequest(booking.ID, BookingsResponseobj.booking_id ?? string.Empty, longitude, latitude, navigationInstruction, mobileNumber, customerName, regId, email, null, operation, BookingsResponseobj.Courier, customerHasSIM, out responsecode);
                    if (responsecode == -9)
                    {
                        Response_Code = "-9";
                        return ConfirmDeliveryResponseobj;
                    }
                    System.Diagnostics.Stopwatch sw_GetAvaiableCars = System.Diagnostics.Stopwatch.StartNew();
                    if (defaultProductID == 0)
                    {
                        ProductsResponseobj = Client.GetAvaiableCars(longitude, latitude, regId);
                        sw_GetAvaiableCars.Stop();
                        if (ProductsResponseobj == null)
                        {
                            SaveDeliveryRequest(booking.ID, BookingsResponseobj.booking_id ?? string.Empty, longitude, latitude, navigationInstruction, mobileNumber, customerName, regId, email, null, operation, BookingsResponseobj.Courier, customerHasSIM, out responsecode, SaveDeliveryRequestId, "CouriersIsDisabled", CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial);
                            Response_Code = "-9"; //courier is disabled
                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetAvaiableCars", "couriers is disabled" + ",Elapsed=" + sw_GetAvaiableCars.Elapsed.TotalMilliseconds, null);
                            return ConfirmDeliveryResponseobj;
                        }
                    }
                    if (defaultProductID != 0 || string.IsNullOrEmpty(ProductsResponseobj.code))//we got a product
                    {
                        int product_id = defaultProductID == 0 ? ProductsResponseobj.products.OrderBy(x => x.display_order).FirstOrDefault().product_id : defaultProductID;
                        TimeResponseobj = Client.GetETAInformation(latitude, longitude, product_id, regId);
                        if (string.IsNullOrEmpty(TimeResponseobj?.code))
                        {
                            bool disableAbsher = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["disableAbsher"]);

                            if (!disableAbsher && TimeSpan.FromSeconds(TimeResponseobj.times[0].eta).TotalMinutes > Convert.ToInt32(DeliveryETA))
                            {
                                SaveDeliveryRequest(booking.ID, BookingsResponseobj.booking_id ?? string.Empty, longitude, latitude, navigationInstruction, mobileNumber, customerName, regId, email, null, operation, BookingsResponseobj.Courier, customerHasSIM, out responsecode, SaveDeliveryRequestId, "CouriersWillTakesAlongTime", CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial);
                                Response_Code = "-6";
                                return ConfirmDeliveryResponseobj;
                            }
                        }
                        else
                        {
                            SaveDeliveryRequest(booking.ID, BookingsResponseobj.booking_id ?? string.Empty, longitude, latitude, navigationInstruction, mobileNumber, customerName, regId, email, null, operation, BookingsResponseobj.Courier, customerHasSIM, out responsecode, SaveDeliveryRequestId, "CanNotGetETA", CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial);
                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetETAInformation", "Code=" + TimeResponseobj.code + ",Message=" + TimeResponseobj.message, TimeResponseobj);
                            Response_Code = TimeResponseobj.code;
                            return ConfirmDeliveryResponseobj;
                        }

                        System.Diagnostics.Stopwatch sw_Bookings = System.Diagnostics.Stopwatch.StartNew();

                        BookingsResponseobj = Client.Bookings(product_id, longitude, latitude, navigationInstruction, mobileNumber, regId, email, customerName, operation, booking.ID, SaveDeliveryRequestId, CustomerID, PackageDescription, PackageName, AmountToCollect, out TripInformationResponseobj);

                        sw_Bookings.Stop();

                        if (string.IsNullOrEmpty(BookingsResponseobj.code))
                        {

                            if (string.IsNullOrEmpty(TripInformationResponseobj.code))
                            {
                                ConfirmDeliveryResponseobj = new ConfirmDeliveryResponse()
                                {
                                    DeliveryBookingID = BookingsResponseobj.booking_id,
                                };
                                Response_Code = TripInformationResponseobj.code;
                                try
                                {
                                    for (int i = 0; i < 9; i++)
                                    {
                                        if (flag == false)
                                        {
                                            try
                                            {
                                                Url = deepLinkingGeneration.GetDeepLinking(string.Empty, "flow_status", param);
                                                flag = true;
                                            }
                                            catch
                                            {
                                                flag = false;
                                            }
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                    switch (operation)
                                    {
                                        case (int)Core.Utilites.OperationType.ActivationSIM:
                                            HttpClientContext.Add("ResponseCode", "1000");
                                            break;
                                        case (int)Core.Utilites.OperationType.VerificationOnly:
                                            HttpClientContext.Add("ResponseCode", "2000");
                                            break;
                                        case (int)Core.Utilites.OperationType.LostSIM:
                                            HttpClientContext.Add("ResponseCode", "3000");
                                            break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                                }
                                return ConfirmDeliveryResponseobj;
                            }
                            else
                            {
                                LP.WSC.Core.Logs.Logs.CourierErrorLogs("Bookings", "Code=" + TripInformationResponseobj.code + ",Message=" + TripInformationResponseobj.message + ",Elapsed=" + sw_Bookings.Elapsed.TotalMilliseconds, TripInformationResponseobj);
                                Response_Code = TripInformationResponseobj.code;
                                return ConfirmDeliveryResponseobj;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("Bookings", "Code=" + BookingsResponseobj.code + ",Message=" + BookingsResponseobj.message + ",Elapsed=" + sw_Bookings.Elapsed.TotalMilliseconds, BookingsResponseobj);
                            Response_Code = BookingsResponseobj.code;
                            return ConfirmDeliveryResponseobj;
                        }

                    }
                    else
                    {
                        if (ProductsResponseobj.code == "-7")
                        {
                            SaveDeliveryRequest(booking.ID, BookingsResponseobj.booking_id ?? string.Empty, longitude, latitude, navigationInstruction, mobileNumber, customerName, regId, email, null, operation, BookingsResponseobj.Courier, customerHasSIM, out responsecode, SaveDeliveryRequestId, "NotOperatingInThisArea", CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial);
                        }
                        else
                        {
                            SaveDeliveryRequest(booking.ID, BookingsResponseobj.booking_id ?? string.Empty, longitude, latitude, navigationInstruction, mobileNumber, customerName, regId, email, null, operation, BookingsResponseobj.Courier, customerHasSIM, out responsecode, SaveDeliveryRequestId, "NoAvaiableCars", CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial);
                        }
                        LP.WSC.Core.Logs.Logs.CourierErrorLogs("GetAvaiableCars", "Code=" + ProductsResponseobj.code + ",Message=" + ProductsResponseobj.message + ",Elapsed=" + sw_GetAvaiableCars.Elapsed.TotalMilliseconds, ProductsResponseobj);
                        Response_Code = ProductsResponseobj.code;
                        return ConfirmDeliveryResponseobj;
                    }
                }
                catch (Exception ex)
                {
                    LP.WSC.Core.Logs.Logs.Error(ex, "BookingId=" + BookingsResponseobj.booking_id);
                    int responsecode = 0;
                    SaveDeliveryRequest(booking.ID, BookingsResponseobj.booking_id ?? string.Empty, longitude, latitude, navigationInstruction, mobileNumber, customerName, regId, email, null, operation, BookingsResponseobj.Courier, customerHasSIM, out responsecode, SaveDeliveryRequestId, "exception occurred", CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial);
                    using (WSCEntities db = new WSCEntities())
                    {
                        var SaveDeliveryRequest = db.DeliveryRequest.FirstOrDefault(p => p.ID == SaveDeliveryRequestId);
                        SaveDeliveryRequest.Exception = ex.ToString();
                        db.SaveChanges();
                    }
                    if (!string.IsNullOrEmpty(BookingsResponseobj.booking_id))
                    {
                        Client.BookingCancellation(BookingsResponseobj.booking_id, regId, "exception occurred");
                        Response_Code = "-2";
                        return ConfirmDeliveryResponseobj;
                    }
                    else
                    {
                        Response_Code = "-2";
                        return ConfirmDeliveryResponseobj;
                    }
                }
            }

        }

        public ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason, int regId, out string Response_Code)
        {
            decimal CreditCard = 0;
            decimal Balance = 0;
            decimal priceByEventId;
            ResultCode resultCode;
            try
            {
                DateTime dt;
                if (DateTime.TryParse(deliverybookingID, out dt))
                    deliverybookingID = string.Empty;
            }
            catch { }

            ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellationobj = new ConfirmdelivernowcancellationResponse();
            DeliveryCommunicator.ResponseResult responseresultobj = new DeliveryCommunicator.ResponseResult();
            DeliveryCommunicator.BookingsResponse BookingsResponseobj = new DeliveryCommunicator.BookingsResponse();
            DeliveryCommunicator.TrackInformationResponse TrackInformationResponseobj = new DeliveryCommunicator.TrackInformationResponse();
            PaymentClientResponse paymentresponse = new PaymentClientResponse();
            PaymentGateWayAPIs paymentGateWayAPIsObj = new PaymentGateWayAPIs();
            string ChannelID = "Web";
            if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
            {
                ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
            }
            using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
            {
                using (WSCEntities db = new WSCEntities())
                {
                    if (string.IsNullOrWhiteSpace(deliverybookingID))
                    {
                        DeliveryRequest deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed || (p.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery && !string.IsNullOrEmpty(p.CareemBookingID))));
                        if (deliveryRequest != null)
                        {
                            deliverybookingID = deliveryRequest.CareemBookingID;
                        }
                        else
                        {
                            Response_Code = "-345";
                            return ConfirmDeliverSIMNowCancellationobj;
                        }
                    }
                    int deliveryrequest = db.DeliveryRequest.Where(x => x.CustomerCancelationTime != null && x.RegID == regId && x.RequestStatus == 4 && (x.CustomerCancelationReason != "SimActivated" || x.CustomerCancelationReason != "exception occurred" || x.CustomerCancelationReason != "NotOperatingInThisArea" || x.CustomerCancelationReason != "CanNotGetETA" || x.CustomerCancelationReason != "CouriersWillTakesAlongTime" || x.CustomerCancelationReason != "CouriersIsDisabled" || x.CustomerCancelationReason != "NoAvaiableCars")).Count();
                    bool DeliverCancellationFees = GetEventPaymentDetails(EventId, out priceByEventId);
                    if (deliveryrequest >= NumberOfCancelDeliveryWithoutFee && DeliverCancellationFees && priceByEventId > 0)
                    {
                        Registration userreg = db.Registration.FirstOrDefault(x => x.ID == regId && x.IsActive);
                        Booked_Numbers bookednumber = userreg.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == (int)ReservationType.commit);

                        TrackInformationResponseobj = Client.GetTrackInformation(deliverybookingID, regId);
                        if (string.IsNullOrEmpty(TrackInformationResponseobj.code) && (TrackInformationResponseobj.status.ToLower() != "canceled" || TrackInformationResponseobj.status.ToLower() != "cancelled"))
                        {

                            var usercredit = db.UserCreditCard.FirstOrDefault(x => x.RegID == regId && x.IsActive && x.PaymentType == (int)ePaymentTypes.CreditCardPayfort);
                            if (usercredit != null)
                            {
                                using (POPlanServices client = new POPlanServices())
                                {
                                    List<PaymentHistory> paymentHistory = client.PayForEvent(new SRECustomerInfo() { UID = userreg.AccountNumber, MSISDN = bookednumber?.BookedNumber, Email = userreg.Email, CardId = usercredit.CreditID, ProductCode = client.GetProductCode(userreg) }, EventId, eServiceTypes.CancellationDeliveryFees.ToString(), (int)eServiceTypes.CancellationDeliveryFees, out resultCode);
                                    if (resultCode.ErrorCode == "000")
                                    {
                                        CustomerInvoiceResponse customerInvoiceResponse = TaxInvoiceSystemWrapper.CustomerInvoice(new Core.TaxInvoiceSystemIntegration.CustomerInvoiceRequest { VATAmount = (CreditCard + Balance) - ((CreditCard + Balance) / VATAmount), Quantity = 1, GrossAmount = CreditCard + Balance, NetAmount = (CreditCard + Balance) / VATAmount, Description = InvoiceDescription, InvoiceDate = DateTime.Now.ToString("yyyy-MM-dd"), Recipient = new Core.TaxInvoiceSystemIntegration.Recipient { Email = userreg.Email, CRMCustomerID = userreg.CustomerID, MSISDN = bookednumber.BookedNumber } });
                                        HttpClientContext.Add("InvoiceNumber", customerInvoiceResponse?.Number ?? "");
                                        HttpClientContext.Add("VATApplied", VATApplied);
                                        HttpClientContext.Add("ResponseCode", "9");
                                        System.Diagnostics.Stopwatch sw_BookingCancellation = System.Diagnostics.Stopwatch.StartNew();
                                        responseresultobj = Client.BookingCancellation(deliverybookingID, regId, reason);
                                        sw_BookingCancellation.Stop();
                                        if (string.IsNullOrEmpty(responseresultobj.code))
                                        {
                                            Response_Code = responseresultobj.code;
                                            return ConfirmDeliverSIMNowCancellationobj;

                                        }
                                        else
                                        {
                                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "RegId=" + regId.ToString() + "Code=" + responseresultobj.code + ",Message=" + responseresultobj.message + ",Elapsed=" + sw_BookingCancellation.Elapsed.TotalMilliseconds, responseresultobj);
                                            Response_Code = responseresultobj.code;
                                            return ConfirmDeliverSIMNowCancellationobj;

                                        }
                                    }
                                    else
                                    {
                                        LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "Payment error.PaymentStatus=" + paymentresponse.Status + ",PaymentError=" + paymentresponse.NCERROR, null);
                                        LP.WSC.Core.Logs.Logs.IntegrationError("ConfirmDeliverSIMNowCancellation-PayForEvent", "MSISDN=" + bookednumber.BookedNumber + ", Code=" + resultCode.ErrorCode + "MessageDetails=" + resultCode.MessageDetails);
                                        Response_Code = resultCode.ErrorCode; // Payment error    
                                        return ConfirmDeliverSIMNowCancellationobj;
                                    }

                                }
                            }

                            else
                            {
                                LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "credit card not found", null);

                                Response_Code = "-5"; // crdit card Expired  
                                return ConfirmDeliverSIMNowCancellationobj;
                            }
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "booing already canceled.", null);
                            Response_Code = "BK-0016";//booking canceled
                            return ConfirmDeliverSIMNowCancellationobj;
                        }
                    }
                    else
                    {
                        System.Diagnostics.Stopwatch sw_BookingCancellation = System.Diagnostics.Stopwatch.StartNew();
                        responseresultobj = Client.BookingCancellation(deliverybookingID, regId, reason);
                        if (!string.IsNullOrEmpty(responseresultobj.code))
                        {
                            Response_Code = responseresultobj.code;
                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "Code=" + responseresultobj.code + ",Message=" + responseresultobj.message + ",Elapsed=" + sw_BookingCancellation.Elapsed.TotalMilliseconds, responseresultobj);
                        }
                        else
                        {
                            LP.WSC.Core.Logs.Logs.CourierErrorLogs("BookingCancellation", "booing already canceled.", null);
                            Response_Code = "BK-0016";//booking canceled
                            return ConfirmDeliverSIMNowCancellationobj;
                        }
                        sw_BookingCancellation.Stop();

                    }
                    if (!string.IsNullOrEmpty(responseresultobj.code))
                    {
                        Response_Code = responseresultobj.code;
                        return ConfirmDeliverSIMNowCancellationobj;
                    }
                    Response_Code = responseresultobj.code;
                    return ConfirmDeliverSIMNowCancellationobj;
                }
            }
        }



        public int SaveDeliveryRequest(int bookedNumberId, string booking_id, double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int regId, string email, DeliveryCommunicator.TripInformationResponse TripInformationResponseobj, int operation, int courier, bool customerHasSIM, out int ResponseCode, int id = 0, string canceltionReason = "", CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus status = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery)
        {
            int IOTDeviceNumbetCount;
            int FamilySimNumbetCount;
            using (WSCEntities db = new WSCEntities())
            {
                if (TripInformationResponseobj == null)
                {
                    TripInformationResponseobj = new DeliveryCommunicator.TripInformationResponse();
                }
                var SaveDeliveryRequest = db.DeliveryRequest.FirstOrDefault(p => p.ID == id);
                ResponseCode = 0;
                CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus requestStatus = status;
                if (string.IsNullOrEmpty(booking_id))
                {
                    if (TripInformationResponseobj.driver_details == null || TripInformationResponseobj.vehicle_details == null)
                    {

                        TripInformationResponseobj.driver_details = new DeliveryCommunicator.DriverDetails();
                        TripInformationResponseobj.vehicle_details = new DeliveryCommunicator.VehicleDetails();
                    }
                }
                else if (TripInformationResponseobj.driver_details == null || TripInformationResponseobj.vehicle_details == null)
                {

                    TripInformationResponseobj.driver_details = new DeliveryCommunicator.DriverDetails();
                    TripInformationResponseobj.vehicle_details = new DeliveryCommunicator.VehicleDetails();
                    requestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery;
                }
                else
                {
                    requestStatus = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed;
                }


                if (SaveDeliveryRequest == null)
                {
                    SaveDeliveryRequest = new DeliveryRequest()
                    {
                        Latitude = latitude.ToString(),
                        Longitude = longitude.ToString(),
                        RegID = regId,
                        NumberBookingID = bookedNumberId,
                        MobileNumber = mobileNumber,
                        NavigationInstructions = navigationInstruction,
                        CustomerName = customerName,
                        CareemBookingID = booking_id,
                        DriverName = TripInformationResponseobj.driver_details.driver_name ?? "unknown driver_name",
                        DriverPhoneNumber = TripInformationResponseobj.driver_details.driver_number ?? "unknown driver_number",
                        DriverImageURL = TripInformationResponseobj.driver_details.driver_picture ?? "unknown driver_picture",
                        VehiclePlateNumber = TripInformationResponseobj.vehicle_details.license_plate ?? "unknown license_plate",
                        VehicleModel = TripInformationResponseobj.vehicle_details.model ?? "unknown model",
                        VehicleMake = TripInformationResponseobj.vehicle_details.make ?? "unknown make",
                        VehicleColor = TripInformationResponseobj.vehicle_details.color ?? "unknown color",
                        OperationType = operation,
                        RequestDateTime = DateTime.Now,
                        CourierID = courier,
                        RequestStatus = (int)requestStatus,
                        DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Requested,
                    };
                    PackageName = "SimOnly";
                    PackageDescription = "Sims Count = " + " " + '1';
                    SaveDeliveryRequest.PackageDescription = PackageDescription;
                    SaveDeliveryRequest.PackageName = PackageName;
                    db.DeliveryRequest.Add(SaveDeliveryRequest);

                    db.SaveChanges();
                    //--------------------------------------------------------- getting the pending reservation for the Customer if he Ask for delivery for sub Accounts ---------------------------------------------------------
                    bool CustomerHasSIM = db.Booked_Numbers.Any(x => x.RegId == regId && x.BookingStatus == 1 && x.ReservationStatus == (int)ReservationType.commit);
                    if (CustomerHasSIM)
                    {
                        List<string> ListOfMSISDN = new List<string>();
                        List<FamilyBookedNumber> Results;
                        //call pendingResirvation Api to get the Number That not Deliverd 

                        RestClient PendingReservationClient = new RestClient(ConfigurationManager.AppSettings["SCAPIPendingReservationtURL"]);
                        RestRequest PendingReservationRequest = new RestRequest(ConfigurationManager.AppSettings["PendingReservationApiURL"], Method.GET);
                        PendingReservationRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        PendingReservationRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        PendingReservationRequest.AddHeader("Content-Type", "application/json");
                        PendingReservationRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                        PendingReservationRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                        PendingReservationRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        PendingReservationRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        PendingReservationRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        PendingReservationRequest.AddParameter("process", "family,iot", ParameterType.QueryString);
                        IRestResponse PendingReservationResponse = PendingReservationClient.Execute(PendingReservationRequest);
                        if (PendingReservationResponse.IsSuccessful)
                        {
                            Results = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FamilyBookedNumber>>(PendingReservationResponse.Content);
                            if (Results.Count != 0) ListOfMSISDN = Results.Where(x => x.IsEsim == false && x.IsDelivered == false).Select(x => x.MSISDN).ToList();

                            if (ListOfMSISDN.Count != 0 && operation != (int)Core.Utilites.OperationType.SimReplacement)
                            {
                                List<Booked_Numbers> BookedNumbersDetails = db.Booked_Numbers.Where(x => ListOfMSISDN.Contains(x.BookedNumber) && x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == (int)ReservationType.initial)).ToList();
                                BookedNumbersDetails.ForEach(x => x.DeliveryRequestId = SaveDeliveryRequest.ID);
                                //----------------------------------------Get Product Code From PO System ----------------------------------------------------------------------------------------
                                //string process= "family_same_email_onboarding";
                                //POPlanServices client = new POPlanServices();
                                //List<Core.ExternalProductAPIs.Product> productList = new List<Core.ExternalProductAPIs.Product>();
                                //Dictionary<string, string> dicSelectorConfig = new Dictionary<string, string>();

                                //dicSelectorConfig["OnBoardingSubflowName"] = process;
                                //productList = client.SelectProducts(new Core.ExternalProductAPIs.CustomerParameters());
                                //productList.Where(x => x. == dicSelectorConfig);
                                //----------------------------------------------------------------------------------------------------------------------------------------------------------------
                                POPlanServices Client = new POPlanServices();
                                var POMainProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null);
                                var POFamiltProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["FamilyAttribute"]*/);
                                var POiotProdact = Client.GetProductsByCategory(System.Configuration.ConfigurationManager.AppSettings["productAttribute"] ?? null/*, System.Configuration.ConfigurationManager.AppSettings["IOTAttribute"]*/);
                                IOTDeviceNumbetCount = BookedNumbersDetails.Where(x => POiotProdact.Any(n => n.ProductCode == Convert.ToInt32(x.ProductCode))).Count();
                                FamilySimNumbetCount = BookedNumbersDetails.Where(x => POMainProdact.Any(y => y.ProductCode == Convert.ToInt16(x.ProductCode)) || POFamiltProdact.Any(y => y.ProductCode == Convert.ToInt16(x.ProductCode))).Count();
                                if (IOTDeviceNumbetCount != 0 && FamilySimNumbetCount != 0)
                                {
                                    PackageName = "SimAndDevice";
                                    PackageDescription = "Sims Count = " + " " + FamilySimNumbetCount + " " + "Devices Count =" + "" + IOTDeviceNumbetCount;
                                    SaveDeliveryRequest.PackageDescription = PackageDescription;
                                    SaveDeliveryRequest.PackageName = PackageName;
                                }
                                else if (IOTDeviceNumbetCount != 0)
                                {
                                    PackageName = "DeviceOnly";
                                    PackageDescription = "Devices Count =" + "" + IOTDeviceNumbetCount;
                                    SaveDeliveryRequest.PackageDescription = PackageDescription;
                                    SaveDeliveryRequest.PackageName = PackageName;
                                }
                                else if (FamilySimNumbetCount != 0)
                                {
                                    PackageName = "SimOnly";
                                    PackageDescription = "Sims Count = " + "" + FamilySimNumbetCount;
                                    SaveDeliveryRequest.PackageDescription = PackageDescription;
                                    SaveDeliveryRequest.PackageName = PackageName;
                                }


                                db.SaveChanges();
                            }
                            //-simReplacment Save Delivey Request
                            if (operation == (int)Core.Utilites.OperationType.SimReplacement)
                            {
                                List<Booked_Numbers> UserActiveNumber = new List<Booked_Numbers>();
                                List<int> UserSubAccoutActive = new List<int>();
                                UserSubAccoutActive = db.Access.Where(p => p.RegID == regId && p.Booked_Numbers.ReservationStatus == (int)ReservationType.commit && (p.Booked_Numbers.BookingExpiryDate > DateTime.Now || p.Booked_Numbers.BookingStatus == 1) && p.AccessTypeID == 1).Select(x => x.BookedNumberID).ToList();
                                UserActiveNumber = db.Booked_Numbers.Where(x => (x.RegId == regId || UserSubAccoutActive.Contains(x.ID)) && x.BookingStatus == 1 && x.ReservationStatus == (int)ReservationType.commit && x.SimReplacement != null).ToList();

                                foreach (Booked_Numbers number in UserActiveNumber)
                                {
                                    number.SimReplacement.DeliveryRequestId = SaveDeliveryRequest.ID;
                                }

                            }

                        }
                    }

                    //--------------------------------------------------------New Change for adding the Amount To Collegt in the Delivery request for COD ----------------------------------
                    if (!CustomerHasSIM )
                    {
                        List<string> ListOfMSISDN = new List<string>();
                        ConfirmationResponse Results;
                        //call pendingResirvation Api to get the Number That not Deliverd 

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
                            Results = Newtonsoft.Json.JsonConvert.DeserializeObject<ConfirmationResponse>(ConfirmationResponse.Content);

                            if (Results.isPlanPaid)
                            {
                                SaveDeliveryRequest.AmountToCollect = 0;
                                AmountToCollect = 0;
                            }
                            else
                            {
                                ResponseCode = -9;
                                //SaveDeliveryRequest.AmountToCollect = Results.TotalAmountVatIncluded;
                                //AmountToCollect = Results.TotalAmountVatIncluded;
                            }

                            Booked_Numbers userbookednumber = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && ((x.ReservationStatus == (int)ReservationType.commit && x.BookingStatus == 0) || x.ReservationStatus == 1));
                            if (userbookednumber != null) userbookednumber.DeliveryRequestId = SaveDeliveryRequest.ID;
                        }
                        db.SaveChanges();
                    }
                    else
                    {
                        List<string> ListOfMSISDN = new List<string>();
                        CartSummary Results;
                        //call pendingResirvation Api to get the Number That not Deliverd 

                        RestClient SummaryClient = new RestClient(ConfigurationManager.AppSettings["SCAPIPendingReservationtURL"]);
                        RestRequest SummaryRequest = new RestRequest(ConfigurationManager.AppSettings["SummaryApiURL"], Method.GET);
                        SummaryRequest.AddHeader("Sectokn", HttpClientContext.Get("SecTokn"));
                        SummaryRequest.AddHeader("Loginid", HttpClientContext.Get("LoginId"));
                        SummaryRequest.AddHeader("Content-Type", "application/json");
                        SummaryRequest.AddHeader("Virgin-Device-Id", HttpClientContext.Get("Virgin-Device-Id"));
                        SummaryRequest.AddHeader("Channelid", HttpClientContext.Get("ChannelID"));
                        SummaryRequest.AddHeader("Sessionid", HttpClientContext.Get("APISessionId"));
                        SummaryRequest.AddHeader("Userip", HttpClientContext.Get("UserIP"));
                        SummaryRequest.AddParameter("application/json; charset=utf-8", ParameterType.RequestBody);
                        SummaryRequest.AddParameter("UIProcess", "family,iot", ParameterType.QueryString);
                        IRestResponse PendingReservationResponse = SummaryClient.Execute(SummaryRequest);

                        IRestResponse ConfirmationResponse = SummaryClient.Execute(SummaryRequest);
                        if (ConfirmationResponse.IsSuccessful)
                        {
                            Results = Newtonsoft.Json.JsonConvert.DeserializeObject<CartSummary>(ConfirmationResponse.Content);

                            if (AllowedCOD)
                            {
                                SaveDeliveryRequest.AmountToCollect = Results.Payment.PaymnetAmount;

                                AmountToCollect = Results.Payment.PaymnetAmount;
                            }
                            else
                            {
                                if (Results.isPlanPaid)
                                    ResponseCode = 0;
                                else
                                    ResponseCode = -9;
                            }
                        }
                        db.SaveChanges();
                    }
                    //------------------------------------------------------------------------------------------------------------------------------------------------
                }
                else
                {
                    SaveDeliveryRequest.Latitude = latitude.ToString();
                    SaveDeliveryRequest.Longitude = longitude.ToString();
                    SaveDeliveryRequest.RegID = regId;
                    SaveDeliveryRequest.NumberBookingID = bookedNumberId;
                    SaveDeliveryRequest.MobileNumber = mobileNumber;
                    SaveDeliveryRequest.NavigationInstructions = navigationInstruction;
                    SaveDeliveryRequest.CustomerName = customerName;
                    SaveDeliveryRequest.CareemBookingID = booking_id;
                    SaveDeliveryRequest.DriverName = TripInformationResponseobj.driver_details.driver_name ?? "unknown driver_name";
                    SaveDeliveryRequest.DriverPhoneNumber = TripInformationResponseobj.driver_details.driver_number ?? "unknown driver_number";
                    SaveDeliveryRequest.DriverImageURL = TripInformationResponseobj.driver_details.driver_picture ?? "unknown driver_picture";
                    SaveDeliveryRequest.VehiclePlateNumber = TripInformationResponseobj.vehicle_details.license_plate ?? "unknown license_plate";
                    SaveDeliveryRequest.VehicleModel = TripInformationResponseobj.vehicle_details.model ?? "unknown model";
                    SaveDeliveryRequest.VehicleMake = TripInformationResponseobj.vehicle_details.make ?? "unknown make";
                    SaveDeliveryRequest.VehicleColor = TripInformationResponseobj.vehicle_details.color ?? "unknown color";
                    SaveDeliveryRequest.OperationType = operation;
                    SaveDeliveryRequest.CourierID = courier;

                    SaveDeliveryRequest.RequestStatus = (int)requestStatus;
                }
                if (!string.IsNullOrEmpty(canceltionReason))
                {
                    SaveDeliveryRequest.CustomerCancelationReason = canceltionReason;
                    SaveDeliveryRequest.DeliveryClosingReason = (int)ClosingReason.TerminatedBySystem;
                    SaveDeliveryRequest.DeliveryStatusId = (int)CallDeliveryAPIs.CarryDataContracts.HomeDeliveryStatus.Closed;
                    SaveDeliveryRequest.ClosedDateTime = DateTime.Now;
                }
                db.SaveChanges();
                return SaveDeliveryRequest.ID;
            }

        }

        public void UpdateDeliveryRequest(string deliverybookingID, string reason)
        {
            using (WSCEntities db = new WSCEntities())
            {
                var deliveryrequest = db.DeliveryRequest.FirstOrDefault(x => x.CareemBookingID == deliverybookingID);
                if (deliveryrequest != null)
                {
                    deliveryrequest.CustomerCancelationTime = DateTime.Now;
                    deliveryrequest.CustomerCancelationReason = reason;
                    db.SaveChanges();
                }

            }
        }


        private bool GetEventPaymentDetails(int eventId, out decimal priceByEventId)
        {
            ResultCode resultCode;
            using (POPlanServices client = new POPlanServices())
            {
                EventCharging eventCharging = client.GetEventChargingDetails(eventId, out resultCode);
                if (resultCode.ErrorCode == "000")
                {
                    priceByEventId = 0;
                    //return eventpaymentdetails.Enabled;
                    if (eventCharging != null && eventCharging.Price > 0)
                    {
                        priceByEventId = eventCharging.Price;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    LP.WSC.Core.Logs.Logs.CourierErrorLogs("cancelDelivery-GetEventPaymentDetails", "Code=" + resultCode.ErrorCode + ",Message=" + resultCode.Message);
                    priceByEventId = 0;
                    return true;
                }
            }
        }

        public CancelDeliveryOnlinePaymentResponse CancelDeliveryOnlinePayment(string deliverybookingID, string CVV, string reason, int regId, out string responseCode)
        {

            CancelDeliveryOnlinePaymentResponse CancelDeliveryOnlinePaymentobj = new CancelDeliveryOnlinePaymentResponse();

            using (WSCEntities db = new WSCEntities())
            {

                DeliveryRequest deliveryRequest = null;
                if (string.IsNullOrWhiteSpace(deliverybookingID))
                {
                    deliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId && (p.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Confirmed || (p.RequestStatus == (int)CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.WaitingToAssignToDelivery && !string.IsNullOrEmpty(p.CareemBookingID))));
                    if (deliveryRequest != null)
                    {
                        deliverybookingID = deliveryRequest.CareemBookingID;
                    }
                    else
                    {
                        responseCode = "-345";
                        return CancelDeliveryOnlinePaymentobj;
                    }
                }
                else
                {
                    deliveryRequest = db.DeliveryRequest.FirstOrDefault(p => p.CareemBookingID == deliverybookingID);
                }

                decimal priceByEventId = 0;
                int deliveryrequest = db.DeliveryRequest.Where(x => x.CustomerCancelationTime != null && x.RegID == regId && x.RequestStatus == 4 && (x.CustomerCancelationReason != "SimActivated" || x.CustomerCancelationReason != "exception occurred" || x.CustomerCancelationReason != "NotOperatingInThisArea" || x.CustomerCancelationReason != "CanNotGetETA" || x.CustomerCancelationReason != "CouriersWillTakesAlongTime" || x.CustomerCancelationReason != "CouriersIsDisabled" || x.CustomerCancelationReason != "NoAvaiableCars")).Count();
                bool DeliverCancellationFees = GetEventPaymentDetails(EventId, out priceByEventId);
                if (deliveryrequest >= NumberOfCancelDeliveryWithoutFee && DeliverCancellationFees && priceByEventId > 0)
                {
                    string comment = null;
                    if (!string.IsNullOrEmpty(CVV))
                    {
                        int paymentTransactionID = -1;
                        if (deliveryRequest.ServicePayment != null && deliveryRequest.ServicePayment.PaymentTransactionId != null)
                        {
                            paymentTransactionID = deliveryRequest.ServicePayment.PaymentTransactionId.HasValue ? deliveryRequest.ServicePayment.PaymentTransactionId.Value : -1;
                        }
                        PaymentClientResponse paymentresponse;
                        var paymentgateway = new PaymentGateWayAPIs();

                        var lstpayment = new List<PaymentItem>() { new PaymentItem() { Amount = priceByEventId, CallbackData = reason, ServiceType = Core.wsPaymentGateWay.eServiceTypes.CancellationDeliveryFees } };
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == regId && p.IsActive && p.PaymentType == 1);

                        string emailAddresss = ClientContext.Instance["Email"];
                        string userIp = "10.10.10.10";
                        if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["UserIP"] != null)
                        {
                            HttpContext.Current.Items["UserIP"].ToString();
                        }
                        string DeviceId = string.Empty;
                        if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")))
                        {
                            DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id");
                        }
                        string ChannelID = "Web";
                        if (HttpContext.Current != null && HttpContext.Current.Items != null && HttpContext.Current.Items["ChannelID"] != null)
                        {
                            ChannelID = HttpContext.Current.Items["ChannelID"].ToString();
                        }
                        string MSISDN = string.Empty;
                        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == 3 || p.ReservationStatus == 1);
                        if (number != null)
                        {
                            MSISDN = number.BookedNumber;
                        }
                        if (userCreditCard == null)
                        {
                            responseCode = "25";
                            return CancelDeliveryOnlinePaymentobj;
                        }
                        if (paymentgateway.CheckAndDeleteExpiredCreditCard(userCreditCard.CreditID) != 3)
                        {
                            responseCode = "-26";
                            return CancelDeliveryOnlinePaymentobj;
                        }
                        paymentresponse = paymentgateway.PaymentOnline(userCreditCard.CreditID, CVV, Core.wsPaymentGateWay.eServiceTypes.CancellationDeliveryFees.ToString(), emailAddresss, -1, string.Empty, string.Empty, MSISDN, string.Empty, string.Empty, userIp, lstpayment.ToArray(), number.Registration.AccountNumber);

                        if (Convert.ToInt32(paymentresponse.Status) == -100)
                        {
                            responseCode = "-27";
                            return CancelDeliveryOnlinePaymentobj;
                        }
                        else if (Convert.ToInt32(paymentresponse.Status) == 13)
                        {
                            responseCode = "-7";
                            return CancelDeliveryOnlinePaymentobj;
                        }
                        var obj = new ServicePayment
                        {
                            ServiceId = (int)Core.wsPaymentGateWay.eServiceTypes.CancellationDeliveryFees,
                            MSISDN = MSISDN,
                            PaymentTransactionId = paymentresponse.PaymentTransactionsId,
                            Amount = Convert.ToDecimal(priceByEventId),
                            ChannelId = ChannelID,
                            CreationDate = DateTime.Now,
                            RegId = regId,
                            PAYID = paymentresponse.PAYID,
                            PaymentTypeId = 1,

                        };
                        db.ServicePayment.Add(obj);
                        db.SaveChanges();
                        CancelDeliveryOnlinePaymentobj.Status = paymentresponse.Status;
                        try
                        {
                            if (Convert.ToInt32(paymentresponse.Status) == 9)
                            {
                                LP.WSC.Core.Logs.Logs.IntegrationError("CancelDeliveryOnlinePayment", "Error while Call payment online, RegId=" + regId.ToString() + ", PaymentTransactionsId=" + paymentresponse.PaymentTransactionsId);
                                paymentgateway.ConfirmPaymentByOrderId(paymentresponse.OrderId);
                                var cardInfo = paymentgateway.GetCreditCardInfo(userCreditCard.CreditID);
                                DateTime ExpiryDate = DateTime.Parse(cardInfo.ExpiryDate);
                                comment = cardInfo.CARDNO.Substring(Math.Max(0, cardInfo.CARDNO.Length - 4)) + ";" + ExpiryDate.ToString("yy-MM") + ";" + paymentresponse.PAYID;
                                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                                {
                                    DeliveryCommunicator.ResponseResult responseresultobj = Client.BookingCancellation(deliverybookingID, regId, reason);
                                    if (string.IsNullOrEmpty(responseresultobj.code))
                                    {
                                        responseCode = "0";
                                        var paymentTransaction = db.ServicePayment.FirstOrDefault(pay => pay.PaymentTransactionId == paymentresponse.PaymentTransactionsId);
                                        if (paymentTransaction != null)
                                        {
                                            using (POPlanServices client = new POPlanServices())
                                            {
                                                // client.PayForEventByTxdId(MSISDN, emailAddresss, userCreditCard.ID, EventId, PlanServices.eServiceTypes.CancellationDeliveryFees.ToString(), PlanServices.eServiceTypes.CancellationDeliveryFees, paymentresponse.PaymentTransactionsId);
                                            }
                                            paymentTransaction.IsServiceDelivered = true;
                                            paymentTransaction.IsConfirmed = true;
                                            deliveryRequest.ServicePaymentId = obj.ID;
                                            db.SaveChanges();
                                        }
                                        return CancelDeliveryOnlinePaymentobj;
                                    }
                                    else
                                    {
                                        responseCode = responseresultobj.code;
                                        return CancelDeliveryOnlinePaymentobj;
                                    }
                                }
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 20)
                            {
                                responseCode = "1000";
                                CancelDeliveryOnlinePaymentobj.HTML_ANSWER = paymentresponse.HtmlAnswer;
                                CancelDeliveryOnlinePaymentobj.OrderID = paymentresponse.OrderId;
                                deliveryRequest.ServicePaymentId = obj.ID;
                                CancelDeliveryOnlinePaymentobj.Status = "2";
                                db.SaveChanges();
                            }
                            else if (Convert.ToInt32(paymentresponse.Status) == 5)
                            {
                                CancelDeliveryOnlinePaymentobj.Response.ErrorMessage = paymentresponse.Ncerrorplus;
                                deliveryRequest.ServicePaymentId = obj.ID;
                                db.SaveChanges();
                                responseCode = "4";
                            }
                            else
                            {
                                CancelDeliveryOnlinePaymentobj.Response.ErrorMessage = paymentresponse.Ncerrorplus;
                                deliveryRequest.ServicePaymentId = obj.ID;
                                responseCode = "4";
                                db.SaveChanges();
                            }

                            return CancelDeliveryOnlinePaymentobj;
                        }

                        catch (Exception ex)
                        {
                            LP.WSC.Core.Logs.Logs.Error(ex, null);
                            responseCode = "-99";
                            return CancelDeliveryOnlinePaymentobj;
                        }
                    }
                    else
                    {
                        responseCode = "-1";//CVV is empty
                        return CancelDeliveryOnlinePaymentobj;
                    }
                }
                else
                {
                    using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                    {
                        DeliveryCommunicator.ResponseResult responseresultobj = Client.BookingCancellation(deliverybookingID, regId, reason);

                        if (string.IsNullOrEmpty(responseresultobj.code))
                        {
                            responseCode = "0";
                            return CancelDeliveryOnlinePaymentobj;
                        }

                        else
                        {
                            LP.WSC.Core.Logs.Logs.IntegrationError("CancelDeliveryOnlinePayment", "Code=" + responseresultobj.code + ",Message=" + responseresultobj.message);
                            responseCode = responseresultobj.code;
                            return CancelDeliveryOnlinePaymentobj;

                        }
                    }

                }
            }
        }

        public bool ConfirmCancelDeliveryOnlinePaymentCallBack(int PaymentTransactionId, string orderId, ePaymentStatus status, string CancelltionReason, out int responseCode)
        {
            PaymentsManagement paymentsManagement = new PaymentsManagement();
            responseCode = 0;
            bool result = false;
            if (status == ePaymentStatus.COMPLETED)
            {
                using (WSCEntities db = new WSCEntities())
                {

                    ServicePayment servicePayment = db.ServicePayment.OrderByDescending(p => p.ID).FirstOrDefault(p => p.PaymentTransactionId == PaymentTransactionId);
                    DeliveryRequest DeliveryRequestObj = db.DeliveryRequest.FirstOrDefault(p => p.ServicePaymentId == servicePayment.ID);
                    if (DeliveryRequestObj != null)
                    {
                        Registration user = db.Registration.FirstOrDefault(p => p.ID == servicePayment.RegId);
                        UserCreditCard userCreditCard = db.UserCreditCard.FirstOrDefault(p => p.RegID == user.ID && p.IsActive && p.PaymentType == 1);
                        string MSISDN = string.Empty;
                        Booked_Numbers number = db.Booked_Numbers.FirstOrDefault(p => p.ReservationStatus == 3 || p.ReservationStatus == 1);
                        if (number != null)
                        {
                            MSISDN = number.BookedNumber;
                        }
                        using (var pay = new PaymentGateWayAPIs())
                        {
                            var payment = (pay.GetPaymentTransactionById(PaymentTransactionId));
                            try
                            {
                                using (DeliveryCommunicator.DeliveryCommunicatorClient Client = new DeliveryCommunicator.DeliveryCommunicatorClient())
                                {
                                    DeliveryCommunicator.ResponseResult responseresultobj = Client.BookingCancellation(DeliveryRequestObj.CareemBookingID, DeliveryRequestObj.RegID, CancelltionReason);
                                    if (string.IsNullOrEmpty(responseresultobj.code))
                                    {
                                        using (POPlanServices client = new POPlanServices())
                                        {
                                            ResultCode resultCode = new ResultCode();
                                            // resultCode = client.PayForEventByTxdId(MSISDN, user.Email, userCreditCard.ID, EventId, PlanServices.eServiceTypes.CancellationDeliveryFees.ToString(), PlanServices.eServiceTypes.CancellationDeliveryFees, PaymentTransactionId);
                                            if (resultCode.ErrorCode != "000")
                                            {
                                                LP.WSC.Core.Logs.Logs.ESBErrorLogs("RenewalSubscription-PayForEventByTxdId, API name=ConfirmCancelDeliveryOnlinePaymentCallBack", "MSISDN=" + MSISDN + ", Code=" + resultCode.ErrorCode + "MessageDetails=" + resultCode.MessageDetails);
                                            }
                                            servicePayment.IsConfirmed = true;
                                            servicePayment.IsServiceDelivered = true;
                                            responseCode = 0;
                                            result = true;
                                        }
                                    }
                                    else if (responseresultobj.code == "BK-0016" || responseresultobj.code == "-337")
                                    {
                                        servicePayment.IsConfirmed = true;
                                        servicePayment.IsServiceDelivered = true;
                                        result = true;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                Core.Logs.Logs.ESBErrorLogs("ConfirmCancelDeliveryOnlinePaymentCallBack", "methodName=ConfirmCancelDeliveryOnlinePaymentCallBack,regid=" + servicePayment.RegId + ",PaymentTransactionId=" + PaymentTransactionId);
                                servicePayment.IsConfirmed = false;
                                servicePayment.IsServiceDelivered = false;
                                result = false;
                            }
                            db.SaveChanges();
                        }
                    }
                }
            }
            else
            {
                Core.Logs.Logs.Error(null, "methodName = ConfirmCancelDeliveryOnlinePaymentCallBack,payment doesn't completed yet, PaymentTransactionId = " + PaymentTransactionId);
                responseCode = 0;
                result = true;
            }
            return result;
        }
    }
}