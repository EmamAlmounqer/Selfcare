using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContract.NBO.DeliveryInformation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.DeliveryInformation
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _DeliveryInformation : IDeliveryInformation
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IDeliveryInformation";

        private Service<ISCDeliveryInformation> service;
        public _DeliveryInformation()
        {
            service = new Service<ISCDeliveryInformation>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude)
        {
            GetnearestdriverfordelivernowResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetETAforDeliverSIMNow(longitude, latitude);
            });
            return returnData;
        }

        GetDeliveryTripInformationResponse IDeliveryInformation.GetDeliverSIMTripInformation(string deliveryBookingID)
        {
            GetDeliveryTripInformationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetDeliverSIMTripInformation(deliveryBookingID);
            });
            return returnData;
        }

        GetDeliveryTripTrackingResponse IDeliveryInformation.GetDeliverSIMTripTracking(string deliveryBookingID)
        {
            GetDeliveryTripTrackingResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetDeliverSIMTripTracking(deliveryBookingID);
            });
            return returnData;
        }

      
    }
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _DeliveryInformationV2 : IDeliveryInformationV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IDeliveryInformationV2";

        private Service<ISCDeliveryInformation> service;
        public _DeliveryInformationV2()
        {
            service = new Service<ISCDeliveryInformation>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude)
        {
            GetnearestdriverfordelivernowResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetETAforDeliverSIMNow(longitude, latitude);
            });
            return returnData;
        }

        GetDeliveryTripInformationResponse IDeliveryInformationV2.GetDeliverSIMTripInformation(string deliveryBookingID)
        {
            GetDeliveryTripInformationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetDeliverSIMTripInformation(deliveryBookingID);
            });
            return returnData;
        }

        GetDeliveryTripTrackingResponse IDeliveryInformationV2.GetDeliverSIMTripTracking(string deliveryBookingID)
        {
            GetDeliveryTripTrackingResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetDeliverSIMTripTracking(deliveryBookingID);
            });
            return returnData;
        }


    }
}