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
    public class AutoRechargeDetailsController : ApiController
    {
        // GET: AutoRechargeDetail_v1
        /// <summary>
        /// This method to get the Details for auto recharge. 
        /// </summary>
        /// <param name="MSISDN">Phone number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAutoRechargeDetails_v1")]
        public AutoRechargeDetail_V1.GetAutoRechargeDetailsResponse GetAutoRechargeDetails(string MSISDN, string sessionID, string loginId)
        {
            AutoRechargeDetail_V1.GetAutoRechargeDetailsResponse ObjCommitResult = null;
            using (AutoRechargeDetail_V1.SCAutoRechargeDetailsClient client = new AutoRechargeDetail_V1.SCAutoRechargeDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAutoRechargeDetails(MSISDN);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method to get the Details for auto recharge.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="minimumRechargeBalance"></param>
        /// <param name="Amount"></param>
        /// <param name="autoRechargeStatus"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SetAutoRechargeDetails_v1")]
        public AutoRechargeDetail_V1.SetAutoRechargeDetailsResponse SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance,decimal Amount, bool autoRechargeStatus, string sessionID, string loginId)
        {
            AutoRechargeDetail_V1.SetAutoRechargeDetailsResponse ObjCommitResult = null;
            using (AutoRechargeDetail_V1.SCAutoRechargeDetailsClient client = new AutoRechargeDetail_V1.SCAutoRechargeDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.SetAutoRechargeDetails(MSISDN,minimumRechargeBalance,Amount,autoRechargeStatus);
                }
            }
            return ObjCommitResult;
        }


        /// <summary>
        /// This method to get Confirmation from user to recharge.
        /// </summary>
        /// <param name="transactionNumber">Transaction Number</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmRecharge_v1")]
        public AutoRechargeDetail_V1.ConfirmRechargeResponse ConfirmRecharge(int transactionNumber, string sessionID, string loginId)
        {
            AutoRechargeDetail_V1.ConfirmRechargeResponse ObjCommitResult = null;
            using (AutoRechargeDetail_V1.SCAutoRechargeDetailsClient client = new AutoRechargeDetail_V1.SCAutoRechargeDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.ConfirmRecharge(transactionNumber);
                }
                return ObjCommitResult;
            }

        }

            /// <summary>
            /// This method to get the Details for auto recharge. 
            /// </summary>
            /// <param name="MSISDN">Phone number</param>
            /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
            /// <param name="loginId">header data: Login Id (need to be generated first)</param>
            /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetAutoRechargeDetails_v2")]
        public AutoRechargeDetails_V2.GetAutoRechargeDetailsResponse GetAutoRechargeDetails_v2(string MSISDN, string sessionID, string loginId)
        {
            AutoRechargeDetails_V2.GetAutoRechargeDetailsResponse ObjCommitResult = null;
            using (AutoRechargeDetails_V2.SCAutoRechargeDetailsClient client = new AutoRechargeDetails_V2.SCAutoRechargeDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetAutoRechargeDetails(MSISDN);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// This method to get the Details for auto recharge.
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="minimumRechargeBalance"></param>
        /// <param name="Amount"></param>
        /// <param name="autoRechargeStatus"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SetAutoRechargeDetails_v2")]
        public AutoRechargeDetails_V2.SetAutoRechargeDetailsResponse SetAutoRechargeDetails_v2(string MSISDN, float minimumRechargeBalance, decimal Amount, bool autoRechargeStatus, string sessionID, string loginId)
        {
            AutoRechargeDetails_V2.SetAutoRechargeDetailsResponse ObjCommitResult = null;
            using (AutoRechargeDetails_V2.SCAutoRechargeDetailsClient client = new AutoRechargeDetails_V2.SCAutoRechargeDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.SetAutoRechargeDetails(MSISDN, minimumRechargeBalance, Amount, autoRechargeStatus);
                }
            }
            return ObjCommitResult;
        }
    }
}
