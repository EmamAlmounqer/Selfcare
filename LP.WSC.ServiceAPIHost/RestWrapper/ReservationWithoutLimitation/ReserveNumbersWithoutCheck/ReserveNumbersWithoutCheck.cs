using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using LP.WSC.Core.General;
using System.ServiceModel.Activation;
using LP.WSC.Micro.DataContact.NBO.ReserveNumbersWithoutCheck;

namespace LP.WSC.ServiceAPIHost.RestWrapper.ReserveNumbersWithoutCheck
{
    [AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
    public class _ReserveNumbersWithoutCheck : IReserveNumbersWithoutCheck
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IReserveNumbersWithoutCheck";

        private Service<ISCReserveNumbersWithoutCheck> service;
        public _ReserveNumbersWithoutCheck()
        {
            service = new Service<ISCReserveNumbersWithoutCheck>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public ReservationResponse ReservationWithoutCheck(string MSISDN)
        {
            ReservationResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.ReservationWithoutCheck(MSISDN);
            });
            return returnData;
        }
    }
}