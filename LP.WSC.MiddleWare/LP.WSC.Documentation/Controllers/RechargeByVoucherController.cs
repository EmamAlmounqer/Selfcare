using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class RechargeByVoucherController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: RechargeByVoucher
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pinCode"></param>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RechargeByVoucher_v1")]
        public RechargeByVoucher_V1.RechargeByVoucherResponse RechargeByVoucher(string voucherCode, string MSISDN, string sessionID, string loginId)
        {
            RechargeByVoucher_V1.RechargeByVoucherResponse ObjRechargeByVoucherResult = null;
            using (RechargeByVoucher_V1.SCRechargeByVoucherClient client = new RechargeByVoucher_V1.SCRechargeByVoucherClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjRechargeByVoucherResult = client.RechargeByVoucher(voucherCode,MSISDN);
                }
            }
            return ObjRechargeByVoucherResult;
        }
    }
}