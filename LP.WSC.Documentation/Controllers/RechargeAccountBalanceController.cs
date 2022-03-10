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
    public class RechargeAccountBalanceController : ApiController
    {
        /// <summary>
        /// This method to recharge the balance.
        /// </summary>
        /// <param name="MSISDN">The phone number</param>
        /// <param name="amount">the amount to recharge</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: RechargeAccountBalance_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RechargeBalance_v1")]
        public RechargeAccountBalance_V1.booleanResult RechargeBalance(string MSISDN, decimal amount, string sessionID, string loginId)
        {
            RechargeAccountBalance_V1.booleanResult ObjCommitResult = null;
            using (RechargeAccountBalance_V1.SCRechargeAccountBalanceClient client = new RechargeAccountBalance_V1.SCRechargeAccountBalanceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.RechargeBalance(MSISDN, amount);
                }
            }
            return ObjCommitResult;
        }
        /// <summary>
        /// This method to set limit for spend value
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="Spendlimitvalue">the limit for spend value</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SetSpendinglimit_v1")]
        public RechargeAccountBalance_V1.booleanResult SetSpendinglimit(string MSISDN, int Spendlimitvalue, string sessionID, string loginId)
        {
            RechargeAccountBalance_V1.booleanResult ObjCommitResult = null;
            using (RechargeAccountBalance_V1.SCRechargeAccountBalanceClient client = new RechargeAccountBalance_V1.SCRechargeAccountBalanceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.SetSpendinglimit(MSISDN, Spendlimitvalue);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method to get limit for spend value
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetSpendinglimit_v1")]
        public RechargeAccountBalance_V1.spendingResponse GetSpendinglimit(string MSISDN, string sessionID, string loginId)
        {
            RechargeAccountBalance_V1.spendingResponse ObjCommitResult = null;
            using (RechargeAccountBalance_V1.SCRechargeAccountBalanceClient client = new RechargeAccountBalance_V1.SCRechargeAccountBalanceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetSpendinglimit(MSISDN);
                }
            }
            return ObjCommitResult;
        }


        /// <summary>
        /// This method to set limit for spend value
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="Spendlimitvalue">the limit for spend value</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SetSpendinglimit_v2")]
        public RechargeAccountBalance_V2.booleanResult SetSpendinglimit_v2(string MSISDN, int Spendlimitvalue, string sessionID, string loginId)
        {
            RechargeAccountBalance_V2.booleanResult ObjCommitResult = null;
            using (RechargeAccountBalance_V2.SCRechargeAccountBalanceClient client = new RechargeAccountBalance_V2.SCRechargeAccountBalanceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.SetSpendinglimit(MSISDN, Spendlimitvalue);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method to get limit for spend value
        /// </summary>
        /// <param name="MSISDN">the phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetSpendinglimit_v2")]
        public RechargeAccountBalance_V2.spendingResponse GetSpendinglimit_v2(string MSISDN, string sessionID, string loginId)
        {
            RechargeAccountBalance_V2.spendingResponse ObjCommitResult = null;
            using (RechargeAccountBalance_V2.SCRechargeAccountBalanceClient client = new RechargeAccountBalance_V2.SCRechargeAccountBalanceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetSpendinglimit(MSISDN);
                }
            }
            return ObjCommitResult;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="CVV"></param>
        /// <param name="MSISDN"></param>
        /// <param name="amount"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RechargeBalanceOnlinePayment_v2")]
        public RechargeAccountBalance_V2.PaymentOneTimeResults RechargeBalanceOnlinePayment_v2(string CVV,string MSISDN,decimal amount, string sessionID, string loginId)
        {
            RechargeAccountBalance_V2.PaymentOneTimeResults ObjCommitResult = null;
            using (RechargeAccountBalance_V2.SCRechargeAccountBalanceClient client = new RechargeAccountBalance_V2.SCRechargeAccountBalanceClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.RechargeBalanceOnlinePayment(CVV,MSISDN,amount);
                }
            }
            return ObjCommitResult;
        }

    }
}