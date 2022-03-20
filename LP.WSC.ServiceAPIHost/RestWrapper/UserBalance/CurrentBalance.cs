using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetCurrentBalance;

namespace LP.WSC.ServiceAPIHost.RestWrapper.CurrentBalance
{
    public class _CurrentBalance : ICurrentBalance
    {

        private const string SERVICE_ENDPOINT = "BasicHttpBinding_ICurrentBalance";

        private Service<ISCCurrentBalance> service;
        public _CurrentBalance()
        {
            service = new Service<ISCCurrentBalance>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        CurrentBalanceResponse ICurrentBalance.GetCurrentBalance(string MSISDN)
        {
            CurrentBalanceResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.GetCurrentBalance(MSISDN);
            });
            return returnData;
        }
    }
}