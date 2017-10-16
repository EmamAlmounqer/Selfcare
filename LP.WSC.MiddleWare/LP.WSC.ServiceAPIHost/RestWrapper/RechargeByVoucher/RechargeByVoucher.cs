using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Micro.DataContract.GetPlans;
using LP.WSC.Micro.DataContract.RechargeByVoucher;

namespace LP.WSC.ServiceAPIHost.RestWrapper.RechargeByVoucher
{
    public class _RechargeByVoucher : IRechargeByVoucher
    {
        private const string SERVICE_ENDPOINT = "BasicHttpBinding_IRechargeByVoucher";
        private Service<ISCRechargeByVoucher> service;
        public _RechargeByVoucher()
        {

            service = new Service<ISCRechargeByVoucher>();
            service.ServiceEndPoint = SERVICE_ENDPOINT;
        }
        public RechargeByVoucherResponse RechargeByVoucher(string voucherCode, string MSISDN)
        {
            RechargeByVoucherResponse returnData = null;
            service.Use(client =>
            {
                returnData = client.RechargeByVoucher(voucherCode, MSISDN);
            });
            return returnData;
        } 
    }
}