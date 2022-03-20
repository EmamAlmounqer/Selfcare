using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.NBO.CancelCommitReservation;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.CancelCommitReservation
{
    public class _CancelCommitReservation : ICancelCommitReservation
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICancelCommitReservation";

        private Service<ISCCancelCommitReservation> service;
        public _CancelCommitReservation()
        {
            service = new Service<ISCCancelCommitReservation>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        booleanResult ICancelCommitReservation.CancelCommitReservation(string bookingCode)
        {
            booleanResult returnData = null;
            service.Use(client =>
            {
                returnData = client.CancelCommitReservation(bookingCode);
            });
            return returnData;

        }
    }
}