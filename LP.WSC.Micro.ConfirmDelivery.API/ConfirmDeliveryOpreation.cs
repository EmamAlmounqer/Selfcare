using CallDeliveryAPIs.CarryDataContracts;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.TapPaymentsIntegration;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.ConfirmDelivery;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.ServiceModel.Channels;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.NBO.ConfirmDelivery.API
{
    public class ConfirmDeliveryOpreation : OperationBase
    {
        public ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation, bool customerHasSIM)
        {
            ConfirmDeliveryResponse Response = new ConfirmDeliveryResponse();
            ConfirmDelivery confirmdelivery = new ConfirmDelivery();
            string Email = null;
            int regId = -1;
            string Response_Code;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                HttpClientContext.Add("uniqueDeviceId", Email);
                Response = confirmdelivery.ConfirmDeliverSIMNow(longitude, latitude, navigationInstruction, mobileNumber, customerName, operation, regId, Email, customerHasSIM, out Response_Code);

                if (string.IsNullOrEmpty(Response_Code))
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    HttpClientContext.Add("ResponseCode", "8");
                    string DeviceId = string.Empty;
                    using (WSCEntities db = new WSCEntities())
                    {
                        Registration user = db.Registration.FirstOrDefault(p => p.ID == regId);
                        if (!string.IsNullOrEmpty((string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/))
                            DeviceId = (string)HttpClientContext.Get("Virgin-Device-Id")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["Virgin-Device-Id"]*/;
                        else
                        {


                            if (user != null && !string.IsNullOrEmpty(user.DeviceId))
                            {
                                DeviceId = user.DeviceId;
                            }
                        }

                        HttpClientContext.Add("uniqueDeviceId", Email);

                        if (!string.IsNullOrWhiteSpace(Response.DeliveryBookingID))
                        {
                            string CRMDelieveryRequested = ConfigurationManager.AppSettings["CRMDeliveryRequested_Type"];
                            LP.WSC.Core.CRMIntegration.CRMFlowStatusResponse CustomerData = new Core.CRMIntegration.CRMFlowStatusResponse();
                            LP.WSC.Core.CRMIntegration.CRMWrapper.CRMFlowStatus(new LP.WSC.Core.CRMIntegration.CRMFlowStatusRequest() { contactid = user.CustomerID, description = "longitude" + " " + longitude + " latitude" + " " + latitude + " navigationInstruction" + " " + navigationInstruction, customerjourneystatus = CRMDelieveryRequested, customerjourneystatusdate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") });
                        }
                    }
                    return Response;
                }
                else if (Response_Code == "-3")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidOperationType].Result;
                    return Response;
                }
                else if (Response_Code == "-4")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.ThisUserIsBlackList].Result;
                    return Response;
                }
                else if (Response_Code == "-7")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoDeliveryForThisLocation].Result;
                    return Response;
                }
                else if (Response_Code == "-5")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.NoDriverAvailable].Result;
                    return Response;
                }
                else if (Response_Code == "-6")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                    return Response;
                }
                else if (Response_Code == "-9")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CODNotAvailable].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.nodriverfoundfordeliverynowTryagainlater].Result;
                    return Response;
                }

            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;

            }
        }

        public ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason)
        {
            ConfirmdelivernowcancellationResponse Response = new ConfirmdelivernowcancellationResponse();
            ConfirmDelivery confirmdelivery = new ConfirmDelivery();
            string Email = string.Empty;
            int regId;
            string Response_Code;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response = confirmdelivery.ConfirmDeliverSIMNowCancellation(deliverybookingID, reason, regId, out Response_Code);

                if (string.IsNullOrEmpty(Response_Code))
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    HttpClientContext.Add("ResponseCode", "8");
                    HttpClientContext.Add("uniqueDeviceId", Email);
                    return Response;
                }
                else if (Response_Code == "BK-0001")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidBookingId].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0002")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Anerroroccurredwhileprocessingthebooking].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0003")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Youhavenotenoughrightstocancelthisbooking].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0004")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Bookingcannotbecancelled].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0016")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.BookingCancelled].Result;
                    return Response;
                }
                else if (Response_Code == "-337")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Bookingalreadycancelled].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0027")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Applicationcannotaccessrequestedbooking].Result;
                    return Response;
                }
                else if (Response_Code == "SB-0002" || Response_Code == "-354")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Bookingdoesnotexist].Result;
                    return Response;
                }
                else if (Response_Code == "-851")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryGeneralError].Result;
                    return Response;
                }
                else if (Response_Code == "-854")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryWrongAction].Result;
                    return Response;
                }
                else if (Response_Code == "-855")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryEmptyExternalId].Result;
                    return Response;
                }
                else if (Response_Code == "-857")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryInvalidcancelationreason].Result;
                    return Response;
                }
                else if (Response_Code == "-6")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    return Response;
                }
                else if (Response_Code == "-5" || Response_Code == ((int)ePaymentResponse.CardExpired).ToString())
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                    return Response;
                }
                else if (Response_Code == "-4")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                    return Response;
                }
                else if (Response_Code == "019")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                    return Response;
                }

                else if (Response_Code == "015" || Response_Code == ((int)ePaymentResponse.InsufficientFunds).ToString())
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                    return Response;
                }
                else if (Response_Code == "069")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                    return Response;
                }

                else if (Response_Code == "061" || Response_Code == "062" || Response_Code == "101")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.OfflinePaymentFailed].Result;
                    return Response;
                }
                else if (Response_Code == "2002")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidormissingShipmentID].Result;
                    return Response;
                }
                else if (Response_Code == "2027")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Youarenotauthorizedtoperformthisrequest].Result;
                    return Response;
                }
                else if (Response_Code == "2022")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Illegalstatusupdaterequest].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CancelDeliveryNotAllowed].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        public CancelDeliveryOnlinePaymentResponse CancelDeliveryOnlinePayment(string deliverybookingID, string CVV, string reason)
        {
            CancelDeliveryOnlinePaymentResponse Response = new CancelDeliveryOnlinePaymentResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                string Email = ClientContext.Instance["Email"].Trim();
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                ConfirmDelivery ConfirmDeliveryObj = new ConfirmDelivery();
                string Response_Code = "-1";
                Response = ConfirmDeliveryObj.CancelDeliveryOnlinePayment(deliverybookingID, CVV, reason, regId, out Response_Code);

                if (string.IsNullOrEmpty("0"))
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    HttpClientContext.Add("ResponseCode", "NoFees");
                    return Response;
                }
                else if (Response_Code == "1000")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0001")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidBookingId].Result;
                    return Response;
                }
                else if (Response_Code == "SB-0002" || Response_Code == "-345")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Bookingdoesnotexist].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0002")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Anerroroccurredwhileprocessingthebooking].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0003")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Youhavenotenoughrightstocancelthisbooking].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0004")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Bookingcannotbecancelled].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0016" || Response_Code == "-337")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Bookingalreadycancelled].Result;
                    return Response;
                }
                else if (Response_Code == "BK-0027")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Applicationcannotaccessrequestedbooking].Result;
                    return Response;
                }
                else if (Response_Code == "SB-0002" || Response_Code == "-354")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Bookingdoesnotexist].Result;
                    return Response;
                }
                else if (Response_Code == "-851")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryGeneralError].Result;
                    return Response;
                }
                else if (Response_Code == "-854")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryWrongAction].Result;
                    return Response;
                }
                else if (Response_Code == "-855")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryEmptyExternalId].Result;
                    return Response;
                }
                else if (Response_Code == "-857")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.CarryInvalidcancelationreason].Result;
                    return Response;
                }
                else if (Response_Code == "-25")
                {
                    Response.Response.ErrorMessage = "Saved credit card not found.";
                    Response.Response.Code = -7099;
                    Response.Response.IsSuccess = true;
                    Response.Response.SuccessMessage = "";
                    return Response;
                }
                else if (Response_Code == "-26")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                    return Response;
                }
                else if (Response_Code == "-4")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                    return Response;
                }
                else if (Response_Code == "27")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                    return Response;
                }
                else if (Response_Code == "-7")
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                    return Response;
                }
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
        }

        /// <summary>
        /// Save delivery request details
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="navigationInstruction"></param>
        /// <param name="mobileNumber"></param>
        /// <param name="customerName"></param>
        /// <param name="operation"></param>
        /// <param name="address"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        /// double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation, bool customerHasSIM
        public SaveDeliveryInfoResponse SaveDeliveryInfo(double longitude,
            double latitude,
            string navigationInstruction,
            string mobileNumber,
            string customerName,
            int operation,
            string address,
            CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus status = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial)
        {
            var response = new SaveDeliveryInfoResponse();
            DeliveryRequest saveDeliveryRequest;
            string customerID = string.Empty;
            Booked_Numbers booking = null;
            var regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            using (WSCEntities db = new WSCEntities())
            {
                customerID = db.Registration.FirstOrDefault(p => p.ID == regId).CustomerID;
                booking = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 1);
                if (booking == null)
                {
                    booking = new Booked_Numbers();
                }
                saveDeliveryRequest = db.DeliveryRequest.OrderByDescending(p => p.RequestDateTime).FirstOrDefault(p => p.RegID == regId);
                CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus requestStatus = status;


                if (saveDeliveryRequest == null)
                {
                    saveDeliveryRequest = new DeliveryRequest();
                    AddDeliveryInfo(saveDeliveryRequest,
                        regId,
                        booking.ID,
                        longitude,
                        latitude,
                        navigationInstruction,
                        mobileNumber,
                        customerName,
                        operation,
                        address,
                        requestStatus);
                    db.DeliveryRequest.Add(saveDeliveryRequest);
                }
                else
                {
                    if (saveDeliveryRequest.DeliveryStatusId != null)
                    {
                        response.Response = (new ValidationMsg())[ResponseCode.YouAlreadyRequestedDeliveryYourDeliveryInProgress].Result;
                        response.DeliveryRequestID = saveDeliveryRequest.ID;
                        return response;
                    }
                    UpdateDeliveryInfo(saveDeliveryRequest,
                        longitude,
                        latitude,
                        navigationInstruction,
                        mobileNumber,
                        customerName,
                        operation,
                        address,
                        requestStatus);
                }
                db.SaveChanges();
                response.DeliveryRequestID = saveDeliveryRequest.ID;

                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                HttpClientContext.Add("ResponseCode", "8");
                response.Response.Code = 8;
            }
            return response;
        }
        private void UpdateDeliveryInfo(DeliveryRequest deliveryRequest,
            double longitude,
            double latitude,
            string navigationInstruction,
            string mobileNumber,
            string customerName,
            int operation,
            string address,
            CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus status)
        {
            deliveryRequest.Latitude = latitude.ToString();
            deliveryRequest.Longitude = longitude.ToString();
            deliveryRequest.MobileNumber = mobileNumber;
            deliveryRequest.NavigationInstructions = navigationInstruction;
            deliveryRequest.CustomerName = customerName;
            deliveryRequest.OperationType = operation;
            deliveryRequest.RequestDateTime = DateTime.Now;
            deliveryRequest.RequestStatus = (int)status;
            deliveryRequest.AddressDetails = address;
        }
        private void AddDeliveryInfo(DeliveryRequest deliveryRequest,
            int regId,
            int bookingId,
            double longitude,
            double latitude,
            string navigationInstruction,
            string mobileNumber,
            string customerName,
            int operation,
            string address,
            CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus status)
        {
            deliveryRequest.Latitude = latitude.ToString();
            deliveryRequest.Longitude = longitude.ToString();
            deliveryRequest.RegID = regId;
            deliveryRequest.NumberBookingID = bookingId;
            deliveryRequest.CareemBookingID = "0";
            deliveryRequest.MobileNumber = mobileNumber;
            deliveryRequest.NavigationInstructions = navigationInstruction;
            deliveryRequest.DriverName = "unknown driver_name";
            deliveryRequest.DriverPhoneNumber = "unknown driver_number";
            deliveryRequest.VehiclePlateNumber = "unknown license_plate";
            deliveryRequest.CustomerName = customerName;
            deliveryRequest.OperationType = operation;
            deliveryRequest.RequestDateTime = DateTime.Now;
            deliveryRequest.RequestStatus = (int)status;
            deliveryRequest.DeliveryStatusId = null;
            deliveryRequest.AddressDetails = address;
        }
    }
}