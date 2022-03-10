using LP.WSC.Micro.DataContract.NBO.AvailableNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.AvailableNumbers
{
    public class _AvailableNumbers : IAvailableNumbers
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IAvailableNumbers";

        private Service<ISCAvailableNumbers> service;
        public _AvailableNumbers()
        {
            service = new Service<ISCAvailableNumbers>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public AvailableNumbersResponse GetAvailableNumbers(int pageSize)
        {
            AvailableNumbersResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetAvailableNumbers(pageSize);
            });
            return returnData;
        }

    }
}