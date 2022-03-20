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
    public class PaymentHistoryController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="MSISDN"></param>
        /// <param name="code"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        // GET: PaymentHistory
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetSpendingTransactions_v1")]
        public PaymentHistory_V1.GetSpendingTransactionResponse GetOutMoney(string fromDate,string toDate,string MSISDN, string sessionID, string loginId)
        {
            PaymentHistory_V1.GetSpendingTransactionResponse ObjbooleanResult = null;
            using (PaymentHistory_V1.SCPaymentHistoryClient client = new PaymentHistory_V1.SCPaymentHistoryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.GetSpendingTransactions(fromDate,toDate,MSISDN);
                }
            }
            return ObjbooleanResult;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPaymentTransactionsHistory_v1")]
        public PaymentHistory_V1.GetPaymentTransactionsHistoryResponse GetPaymentHistory(string fromDate, string toDate, string MSISDN, string sessionID, string loginId)
        {
            PaymentHistory_V1.GetPaymentTransactionsHistoryResponse ObjbooleanResult = null;
            using (PaymentHistory_V1.SCPaymentHistoryClient client = new PaymentHistory_V1.SCPaymentHistoryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.GetPaymentTransactionsHistory(fromDate, toDate, MSISDN);
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="MSISDN"></param>
        /// <param name="code"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        // GET: PaymentHistory
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetSpendingTransactions_v2")]
        public PaymentHistory_V2.GetSpendingTransactionResponse GetOutMoney_v2(string fromDate, string toDate, string MSISDN, string sessionID, string loginId)
        {
            PaymentHistory_V2.GetSpendingTransactionResponse ObjbooleanResult = null;
            using (PaymentHistory_V2.SCPaymentHistoryV2Client client = new PaymentHistory_V2.SCPaymentHistoryV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.GetSpendingTransactions(fromDate, toDate, MSISDN);
                }
            }
            return ObjbooleanResult;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPaymentTransactionsHistory_v2")]
        public PaymentHistory_V2.PaymentTransactionsLogs GetPaymentHistory_v2(string fromDate, string toDate, string MSISDN, string sessionID, string loginId)
        {
            PaymentHistory_V2.PaymentTransactionsLogs ObjbooleanResult = null;
            using (PaymentHistory_V2.SCPaymentHistoryV2Client client = new PaymentHistory_V2.SCPaymentHistoryV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.GetPaymentTransactionsHistory(fromDate, toDate, MSISDN);
                }
            }
            return ObjbooleanResult;
        }
    }
}