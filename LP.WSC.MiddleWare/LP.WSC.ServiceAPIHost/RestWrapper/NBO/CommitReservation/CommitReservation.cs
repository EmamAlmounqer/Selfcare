using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.NBO.CommitReservation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.CommitReservation
{
    public class _CommitReservation : ICommitReservation
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICommitReservation";

        private Service<ISCCommitReservation> service;
        public _CommitReservation()
        {
            service = new Service<ISCCommitReservation>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public CommitResult CommitReservation(string bookingCode)
        {
            CommitResult returnData = null;
            service.Use(client =>
            {
                returnData = client.commitReservation(bookingCode);
            });
            return returnData;
        }

        //public booleanResult ConfirmCommitReservation(string orderId, string status)
        //{
        //    booleanResult returnData = null;
        //    service.Use(client =>
        //    {
        //        returnData = client.ConfirmCommitReservation(orderId, status);
        //    });
        //    return returnData;
        //}

        CommitResult ICommitReservation.commitReservationForMNP(string bookingCode, string externalNumber, int Operator)
        {
            CommitResult returnData = null;
            service.Use(client =>
            {
                returnData = client.commitReservationForMNP(bookingCode, externalNumber, Operator);
            });
            return returnData;
        }
    }
}