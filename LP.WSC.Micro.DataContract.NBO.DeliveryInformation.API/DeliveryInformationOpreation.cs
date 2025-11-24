using System;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.NBO.DeliveryInformation;
using LP.WSC.Core.SessionsManagement;


namespace LP.WSC.Micro.NBO.DeliveryInformation.API
{
    public class DeliveryInformationOpreation : OperationBase
    {
        public GetDeliveryTripInformationResponse GetDeliverSIMTripInformation(string deliveryBookingID)
        {
            GetDeliveryTripInformationResponse Response = new GetDeliveryTripInformationResponse();
            DeliveryInformation DeliveryInformationobj = new DeliveryInformation();
            string Email = null;
            string Response_Code;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            Response = DeliveryInformationobj.GetDeliverSIMTripInformation(deliveryBookingID, regId, out Response_Code);

            if (string.IsNullOrEmpty(Response_Code))
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            if (Response_Code == "BK-0001")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidBookingId].Result;
                return Response;
            }
            else if (Response_Code == "BK-0002")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Anerroroccurredwhileprocessingthebooking].Result;
                return Response;
            }
            else if (Response_Code == "BK-0019")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Youarenotauthorizedtoviewthisbooking].Result;
                return Response;
            }
            else if (Response_Code == "BK-0027")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Applicationcannotaccessrequestedbooking].Result;
                return Response;
            }
            else if (Response_Code == "SB-0002" || Response_Code == "-345")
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
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }

        }

        public GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking(string deliveryBookingID)
        {
            GetDeliveryTripTrackingResponse Response = new GetDeliveryTripTrackingResponse();
            DeliveryInformation DeliveryInformationobj = new DeliveryInformation();

            string Email = null;
            int regId = -1;
            string Response_Code;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            Response = DeliveryInformationobj.GetDeliverSIMTripTracking(deliveryBookingID, regId, out Response_Code);

            if (string.IsNullOrEmpty(Response_Code))
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            if (Response_Code == "BK-0001")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidBookingId].Result;
                return Response;
            }
            else if (Response_Code == "BK-0002")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Anerroroccurredwhileprocessingthebooking].Result;
                return Response;
            }
            else if (Response_Code == "-400")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.nodriverfoundfordeliverynowTryagainlater].Result;
                return Response;
            }
            else if (Response_Code == "BK-0012")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Thebookingdoesnothavetherequiredstatusthatenablesittobetracked].Result;
                return Response;
            }
            else if (Response_Code == "BK-0013")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoDriverassignedtothebooking].Result;
                return Response;
            }
            else if (Response_Code == "BK-0014")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Nocarisassignedtothebooking].Result;
                return Response;
            }
            else if (Response_Code == "BK-0015")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Unabletolocatedriverslocation].Result;
                return Response;
            }
            else if (Response_Code == "BK-0019")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Youarenotauthorizedtoviewthisbooking].Result;
                return Response;
            }
            else if (Response_Code == "BK-0027")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Applicationcannotaccessrequestedbooking].Result;
                return Response;
            }
            else if (Response_Code == "SB-0002")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Bookingdoesnotexist].Result;
                return Response;
            }
            else if (Response_Code == "-345")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.nodriverfoundfordeliverynowTryagainlater].Result;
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
            else if (Response_Code == "-856")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveAbsherToken].Result;
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }


        }

        public GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude)
        {
            GetnearestdriverfordelivernowResponse Response = new GetnearestdriverfordelivernowResponse();
            DeliveryInformation DeliveryInformationobj = new DeliveryInformation();

            string Email = null;
            int regId = -1;
            string Response_Code;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            //Product

            Response = DeliveryInformationobj.GetETAforDeliverSIMNow(longitude, latitude, regId, out Response_Code);
            if (string.IsNullOrEmpty(Response_Code))
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Response;
            }
            if (Response_Code == "PR-0001" || Response_Code == "-300")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.NoProductsareavailableinthelocation].Result;
                return Response;
            }
            else if (Response_Code == "PR-0002")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Argumentsareinvalid].Result;
                return Response;
            }
            else if (Response_Code == "PR-0003")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Anerroroccuredwhilegettingtheproducts].Result;
                return Response;
            }
            else if (Response_Code == "SA-0001")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Careemdoesnotoperateinthisarea].Result;
                return Response;
            }
            else if (Response_Code == "CO-0001")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Invalidlatitude].Result;
                return Response;
            }
            else if (Response_Code == "CO-0002")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Invalidlongitude].Result;
                return Response;
            }
            //endProduct
            //Time
            else if (Response_Code == "ET-0004")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Nocaptainsfoundforgivenproductneargivenlocation].Result;
                return Response;
            }
            else if (Response_Code == "ET-0004")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Nocaptainsfoundneargivenlocation].Result;
                return Response;
            }
            else if (Response_Code == "-300" || Response_Code == "-3")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.nodeliveryavailableintheselectedlocationChangethe].Result;
                return Response;
            }
            else if (Response_Code == "-7")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.nodeliveryavailableintheselectedlocationChangethe].Result;
                return Response;
            }
            else if (Response_Code == "-9")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.nodriverfoundfordeliverynowTryagainlater].Result;
                return Response;
            }

            else if (Response_Code == "-858")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CarryWrongPaymentType].Result;
                return Response;
            }
            else if (Response_Code == "-859")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CarryWrongVehicleType].Result;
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

            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return Response;
            }
        }


        public GetPendingDeliveryResponse GetPendingDeliveryRequest()
        {
            GetPendingDeliveryResponse Response = new GetPendingDeliveryResponse();
            DeliveryInformation DeliveryInformationobj = new DeliveryInformation();

            string Email = null;
            string responseCode;
            int regId;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            Response = DeliveryInformationobj.GetPendingDeliveryReuest(regId);
          return Response;
        }

        public GetDeliveryAddressResponse GetDeliveryAddress()
        {
            GetDeliveryAddressResponse response = 
                new GetDeliveryAddressResponse();
            DeliveryInformation deliveryInformationObj = 
                new DeliveryInformation();

            int regId = -1;
            if (ClientContext.Instance != null && 
                (ClientContext.Instance["Email"] != null || 
                ClientContext.Instance["RegId"] != null))
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                response.Response = 
                    (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return response;
            }

            response = deliveryInformationObj.GetDeliveryAddress(regId);
            return response;
        }

        public EndDeliveryResponse EndDelivery(int bookingId)
        {
            EndDeliveryResponse Response = new EndDeliveryResponse();
            DeliveryInformation DeliveryInformationobj = new DeliveryInformation();

            string Email = null;
            string responseCode;
            int regId = -1;
            if (ClientContext.Instance != null && (ClientContext.Instance["Email"] != null || ClientContext.Instance["RegId"] != null))
            {
                Email = ClientContext.Instance["Email"];
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            Response = DeliveryInformationobj.EndDeliveryReuest(bookingId);
            return Response;
        }

    }
}
