using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.UnFreeze;

namespace LP.WSC.ServiceAPIHost.RestWrapper.UnFreeze
{
    public class _UnFreezeAccount : IUnFreezeAccount
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_UnFreezeAccount";

        private Service<LP.WSC.Micro.DataContract.UnFreeze.IUnFreezeAccount> service;
        public _UnFreezeAccount()
        {
            service = new Service<LP.WSC.Micro.DataContract.UnFreeze.IUnFreezeAccount>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }

        public UnFreezeAccountResponse UnFreezeMyAccount(string MSISDN)
        {
            UnFreezeAccountResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.UnFreezeMyAccount(MSISDN);
            });
            return returnData;
        }



    }
}