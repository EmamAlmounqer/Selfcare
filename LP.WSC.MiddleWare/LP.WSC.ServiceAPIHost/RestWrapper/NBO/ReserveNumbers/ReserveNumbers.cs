using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbers;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.ReserveNumbers
{
    public class _ReserveNumbers : IReserveNumbers
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IReserveNumbers";

        private Service<ISCReserveNumbers> service;
        public _ReserveNumbers()
        {
            service = new Service<ISCReserveNumbers>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public ReservationResponse Reservation(string MSISDN, string lang)
        {
            ReservationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.Reservation(MSISDN,lang);
            });
            return returnData;
        }

    }

    public class _ReserveNumbersV2 : IReserveNumbersV2
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IReserveNumbersV2";

        private Service<ISCReserveNumbersV2> service;
        public _ReserveNumbersV2()
        {
            service = new Service<ISCReserveNumbersV2>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public ReservationResponse Reservation(string MSISDN, string lang)
        {
            ReservationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.Reservation(MSISDN, lang);
            });
            return returnData;
        }

        ReservationRandomResponse IReserveNumbersV2.ReserveRandomForMNP(string externalNumber,int operatorId, string lang)
        {
            ReservationRandomResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ReserveRandomForMNP(externalNumber,operatorId, lang);
            });
            return returnData;
        }
    }
}