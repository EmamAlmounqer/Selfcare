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
        /// <param name="skipPendingPaymentCheck">to skip pending payment</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SubmitPlanTransactionOnlinePayment_v1")]
        public PaymentManagement_V1.SubmitPlanTransactionOnlinePaymentResult SubmitPlanTransactionOnlinePayment(string planIds, string MSISDN, string CVV,int transactionType,bool skipPendingPaymentCheck, string sessionID, string loginId)
        {
            PaymentManagement_V1.SubmitPlanTransactionOnlinePaymentResult ObjbooleanResult = null;
            using (PaymentManagement_V1.SCPaymentManagementClient client = new PaymentManagement_V1.SCPaymentManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.SubmitPlanTransactionOnlinePayment(planIds, MSISDN,CVV,transactionType, skipPendingPaymentCheck);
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

        /// <summary>
        /// To retry failed payment
        /// </summary>
        /// <param name="msisdn">customer phone number</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RetryPayment_v1")]
        public PaymentManagement_V1.RetryPaymentResponse RetryPayment(string msisdn, string sessionID, string loginId)
        {
            PaymentManagement_V1.RetryPaymentResponse ObjRetryPaymentResponse = null;
            using (PaymentManagement_V1.SCPaymentManagementClient client = new PaymentManagement_V1.SCPaymentManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjRetryPaymentResponse = client.RetryPayment(msisdn);
                }
            }
            return ObjRetryPaymentResponse;
        }

        /// <summary>
        /// To get pending payments
        /// </summary>
        /// <param name="serviceType">serviceType : PlanRenewal = 20,RetryRenewal = 19,SubscribeResumePlan = 18, PlanSubscription = 11, SubscribeBooster = 17, OneTimeRecharge = 2, SubscribeRoaming = 17</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPendingPayments_v1")]
        public PaymentManagement_V1.PaymentTransactionResult GetPendingPayments(int serviceType, string sessionID, string loginId)
        {
            PaymentManagement_V1.PaymentTransactionResult ObjPaymentTransactionResult = null;
            using (PaymentManagement_V1.SCPaymentManagementClient client = new PaymentManagement_V1.SCPaymentManagementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjPaymentTransactionResult = client.GetPendingPayments(serviceType);
                }
            }
            return ObjPaymentTransactionResult;
        }


    }
}