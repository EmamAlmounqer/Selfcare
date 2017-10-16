using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{/// <summary>
/// 
/// </summary>
    public class PaymentManagementController : ApiController
    {
        // GET: PaymentManagement
        /// <summary>
        /// 
        /// </summary>
        /// <param name="planIds">you can passing this parameter like : 1,2</param>
        /// <param name="MSISDN"></param>
        /// <param name="CVV"></param>
        /// <param name="transactionType">transactionType :Booster = 1,Roaming = 2,ResumePlan = 3, RetryRenewal = 4</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SubmitPlanTransactionOnlinePayment_v1")]
        public PaymentManagement_V1.SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransactionOnlinePayment(string planIds, string MSISDN, string CVV,int transactionType, string sessionID, string loginId)
        {
            PaymentManagement_V1.SubmitPlanTransactionOnlinePaymentResult ObjbooleanResult = null;
            using (PaymentManagement_V1.SCPaymentManagementClient client = new PaymentManagement_V1.SCPaymentManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.SubmitPlanTransactionOnlinePayment(planIds, MSISDN,CVV,transactionType);
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="status"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmOnlinePaymentTransaction_v1")]
        public PaymentManagement_V1.ConfirmOnlinePaymentTransactionResult ConfirmOnlinePaymentTransaction(string orderId, string status,string sessionID, string loginId)
        {
            PaymentManagement_V1.ConfirmOnlinePaymentTransactionResult ObjbooleanResult = null;
            using (PaymentManagement_V1.SCPaymentManagementClient client = new PaymentManagement_V1.SCPaymentManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.ConfirmOnlinePaymentTransaction(orderId, status);
                }
            }
            return ObjbooleanResult;
        }
    }
}