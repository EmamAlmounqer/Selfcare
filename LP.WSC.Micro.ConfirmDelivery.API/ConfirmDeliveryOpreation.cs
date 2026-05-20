using CallDeliveryAPIs.CarryDataContracts;
using LP.WSC.Core.ActvationService;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.TapPaymentsIntegration;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.ConfirmDelivery;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.ServiceModel.Channels;
using System.ServiceModel.Web;
using static System.Net.Mime.MediaTypeNames;

namespace LP.WSC.Micro.NBO.ConfirmDelivery.API
{
    public class ConfirmDeliveryOpreation : OperationBase
    {
        private static Boolean disableAbsher = Convert.ToBoolean(ConfigurationManager.AppSettings["disableAbsher"]);
        private static string DeliveryBaseUrl = ConfigurationManager.AppSettings["DeliveryBaseUrl"];
        private static string DeliveryUrl = ConfigurationManager.AppSettings["DeliveryUrl"];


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
            string national_address,
            bool IsHBB = false,
            CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus status = CallDeliveryAPIs.CarryDataContracts.DeliveryRequestStatus.Initial)

        {
            var response = new SaveDeliveryInfoResponse();
            int regId = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId == 0)
            {
                response.Response = new ValidationMsg()[ResponseCode.CallloginFirst].Result;
                return response;
            }
            bool isNew = true;
            using (WSCEntities db = new WSCEntities())
            {
                var customerAddress = db.OnboardingCustomerAddress.Where(a => a.RegId == regId).FirstOrDefault();

                if (customerAddress != null) isNew = false;
                else customerAddress = new OnboardingCustomerAddress();

                customerAddress.RegId = regId;
                customerAddress.MobileNumber = mobileNumber;
                customerAddress.CustomerName = customerName;
                customerAddress.Longitude = longitude.ToString();
                customerAddress.Latitude = latitude.ToString();
                customerAddress.AddressDetails = address;
                customerAddress.NavigationInstruction = navigationInstruction;

                if (isNew) db.OnboardingCustomerAddress.Add(customerAddress);

                db.SaveChanges();

                response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return response;
        }


        public HBBDeliveryResponse ConfirmHBBRequest()
        {
            int responsecode = 0;
            HBBDeliveryResponse Response = new HBBDeliveryResponse();
            ConfirmDelivery confirmdelivery = new ConfirmDelivery();
            int regId = 0;
            bool haveActiveBookedNumber = false;
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);

            if (regId == 0)
            {
                Response.Response = new ValidationMsg()[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            int operation = 0;
            operation = (int)Core.Utilites.OperationType.ActivationSIM;
            using (WSCEntities db = new WSCEntities())
            {
                Registration RegistrationDetails = db.Registration.FirstOrDefault(p => p.ID == regId);
                Booked_Numbers booking = db.Booked_Numbers.FirstOrDefault(x => x.RegId == regId && x.ReservationStatus == 3 && x.BookingStatus == 0 && x.ProductCode == "12");
                if (booking == null)
                {
                    CustomerAgeRange FamilyDetails = new CustomerAgeRange();
                    // check if family with different account --------
                    booking = db.Booked_Numbers.FirstOrDefault(x => x.ReservationStatus == 3 && x.BookingStatus == 0 && x.ProductCode == "12");
                    if (booking != null)
                    {
                        FamilyDetails = db.CustomerAgeRange.FirstOrDefault(x => x.MainRegId == regId && x.SubRegId == booking.RegId);
                        if (FamilyDetails == null)
                        {
                            Response.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                            return Response;
                        }

                    }

                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.NumberNotPaid].Result;
                        return Response;
                    }


                }

                UserSelectedPlan userplan = db.UserSelectedPlan.FirstOrDefault(x => x.RegId == regId && x.BookedNumberId == booking.ID);
                if (userplan == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.PlansNotPaid].Result;
                    return Response;
                }

                var CustomerInfo = db.CustomerContactInfo.FirstOrDefault(x => x.RegId == regId);

                PromissoryNoteDetails promissoryNoteDetails = db.PromissoryNoteDetails.FirstOrDefault(x => x.RegID == regId && x.BookedNumberID == booking.ID);
                if (promissoryNoteDetails == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.nopindingpromissoryNote].Result;
                    return Response;
                }
                var customerAddress = db.OnboardingCustomerAddress.Where(a => a.RegId == regId).FirstOrDefault();

                if (customerAddress == null)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Notfoundanydata].Result;
                    return Response;
                }

                string _shortAddressCode = string.IsNullOrWhiteSpace(customerAddress.AddressDetails)
    ? string.Empty
    : customerAddress.AddressDetails.Length <= 20
        ? customerAddress.AddressDetails
        : customerAddress.AddressDetails.Substring(0, 20);

                //-------------------------delivery integration 

                var client = new RestClient(DeliveryBaseUrl); 

                client.Authenticator = new HttpBasicAuthenticator(
    ConfigurationManager.AppSettings["delivery_username"],
    ConfigurationManager.AppSettings["delivery_password"]
);

                var request = new RestRequest(DeliveryUrl, Method.POST);

                request.AddHeader("Content-Type", "application/json");

                var body = new
                {
                    planId = 1048, //userplan.SubscriptionTypeIDs,
                    promissoryNoteId = promissoryNoteDetails.PromissoryID,
                    customerIdType = RegistrationDetails?.CustomerEligibililty.IDType,
                    customerId = RegistrationDetails?.CustomerEligibililty.IDNumber,
                    firstName = customerAddress.CustomerName,
                    lastName = customerAddress.CustomerName,
                    contactNumber = CustomerInfo.ContactNumber,
                    shortAddressCode = _shortAddressCode,
                    city = RegistrationDetails?.CustomerEligibililty.CityID,
                    address1 = customerAddress.AddressDetails,
                    email = RegistrationDetails.Email
                };
                request.AddJsonBody(body);


                var apiResponse = client.Execute<HBBDeliveryResponse>(request);

                if (apiResponse.IsSuccessful && apiResponse.Data != null)
                {

                    Response = apiResponse.Data;

                    // Submit Order API
                    var submitRequest = new RestRequest($"/api/v1/order/{apiResponse.Data.orderId}/submit",
                        Method.PATCH);

                    submitRequest.AddHeader("Content-Type", "application/json");

                    var submitResponse = client.Execute<HBBDeliveryResponse>(submitRequest);

                    if (submitResponse.IsSuccessful)
                    {
                        Response = apiResponse.Data;

                        double longitude = double.TryParse(customerAddress?.Longitude, out double result)? result: 0;
                        double Latitude = double.TryParse(customerAddress?.Latitude, out double _result) ? _result : 0;

                        confirmdelivery.SaveDeliveryRequest(
                            booking.ID,
                            Convert.ToString(apiResponse.Data.orderId) ?? string.Empty,
                            longitude,
                            Latitude,
                            customerAddress.AddressDetails,
                            CustomerInfo.ContactNumber,
                            customerAddress.CustomerName,
                            regId,
                            RegistrationDetails.Email,
                            null,
                            operation,
                            4,
                            false,
                            out responsecode);

                        Response.Response =
                            (new ValidationMsg())[ResponseCode.Success].Result;

                        return Response;




                    }
                    else
                    {
                        Response.Response = (new ValidationMsg())[ResponseCode.Failed].Result;
                        return Response;
                    }



                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Failed].Result;
                    return Response;
                }

            }
        }
    }
}