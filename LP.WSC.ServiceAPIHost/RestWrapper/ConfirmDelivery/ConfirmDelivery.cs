using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContract.NBO.ConfirmDelivery;

namespace LP.WSC.ServiceAPIHost.RestWrapper.ConfirmDelivery
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _ConfirmDelivery : IConfirmDelivery
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IConfirmDelivery";

        private Service<ISCConfirmDelivery> service;
        public _ConfirmDelivery()
        {
            service = new Service<ISCConfirmDelivery>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason)
        {
            ConfirmdelivernowcancellationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmDeliverSIMNowCancellation(deliverybookingID, reason);
            });
            return returnData;
        }

        //ConfirmDeliveryResponse IConfirmDelivery.ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName,int operation)
        //{
        //    ConfirmDeliveryResponse returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.ConfirmDeliverSIMNow(longitude, latitude, navigationInstruction, mobileNumber,customerName,operation);
        //    });
        //    return returnData;
        //}

      
    }


    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _ConfirmDeliveryV2 : IConfirmDeliveryV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IConfirmDeliveryV2";

        private Service<ISCConfirmDelivery> service;
        public _ConfirmDeliveryV2()
        {
            service = new Service<ISCConfirmDelivery>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID, string reason)
        {
            ConfirmdelivernowcancellationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ConfirmDeliverSIMNowCancellation(deliverybookingID, reason);
            });
            return returnData;
        }

        //ConfirmDeliveryResponse IConfirmDeliveryV2.ConfirmDeliverSIMNow(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName, int operation)
        //{
        //    ConfirmDeliveryResponse returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.ConfirmDeliverSIMNow(longitude, latitude, navigationInstruction, mobileNumber, customerName,operation);
        //    });
        //    return returnData;
        //}


    }
}