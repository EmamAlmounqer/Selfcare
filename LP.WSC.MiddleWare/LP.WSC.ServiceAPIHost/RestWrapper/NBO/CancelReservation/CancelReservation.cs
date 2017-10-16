using LP.WSC.Micro.DataContract.NBO.CancelReservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.CancelReservation
{
    public class _CancelReservation : ICancelReservation
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICancelReservation";

        private Service<ISCCancelReservation> service;
        public _CancelReservation()
        {
            service = new Service<ISCCancelReservation>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        booleanResult ICancelReservation.CancelReservation(string MSISDN)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CancelReservation(MSISDN);
            });
            return returnData;

        }
    }
    public class _CancelReservationV2 : ICancelReservationV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICancelReservationV2";

        private Service<ISCCancelReservation> service;
        public _CancelReservationV2()
        {
            service = new Service<ISCCancelReservation>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        booleanResult ICancelReservationV2.CancelReservation(string MSISDN)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CancelReservation(MSISDN);
            });
            return returnData;

        }
    }
}