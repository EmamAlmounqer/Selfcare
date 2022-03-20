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
    public class ActivationController : ApiController
    {

        /// <summary>
        /// to activate sim card.
        /// </summary>
        /// <param name="bookingcode">booked number reference code</param>
        /// <param name="SIMnumber">The SIM Number </param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns>
        /// </returns>
        // GET: Activation_v1
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ActivationSIM_v1")]
        public Activation_V1.ActivationResult ActivationSIM_v1(string bookingcode, string SIMnumber, string loginId)
        {
            Activation_V1.ActivationResult ObjCheckEmailResponse = null;
            using (Activation_V1.SCActivationSIMClient client = new Activation_V1.SCActivationSIMClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(null, loginId);
                    ObjCheckEmailResponse = client.ActivationSIM(bookingcode, SIMnumber);
                }
            }
            return ObjCheckEmailResponse;

        }

        /// <summary>
        /// to deactivate sim card.
        /// </summary>
        /// <param name="MSISDN">phone number</param>
        /// <param name="reason"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("DeactivateSIM_v1")]
        public Activation_V1.booleanResult DeactivateSIM_v1(string MSISDN, string loginId, string sessionID, string reason = null)
        {
            Activation_V1.booleanResult booleanResultResponse = null;
            using (Activation_V1.SCActivationSIMClient client = new Activation_V1.SCActivationSIMClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    booleanResultResponse = client.DeactivateSIM(MSISDN, reason);
                }
            }
            return booleanResultResponse;

        }
        /// <summary>
        /// to check is the number is activated using reservation code.
        /// </summary>
        /// <param name="bookingcode">reservation code</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("IsActivated_v1")]
        public Activation_V1.IsActivated IsActivated(string bookingcode, string loginId, string sessionID)
        {
            Activation_V1.IsActivated booleanResultResponse = null;
            using (Activation_V1.SCActivationSIMClient client = new Activation_V1.SCActivationSIMClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    booleanResultResponse = client.IsActivated(bookingcode);
                }
            }
            return booleanResultResponse;

        }

        /// <summary>
        /// to get post signup processing status.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetPostSignupProcessingStatus_v1")]
        public Activation_V1.GetPostSignupProcessingStatusResult GetPostSignupProcessingStatus(string loginId, string sessionID)
        {
            Activation_V1.GetPostSignupProcessingStatusResult GetPostSignupProcessingStatusResponse = null;
            using (Activation_V1.SCActivationSIMClient client = new Activation_V1.SCActivationSIMClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    GetPostSignupProcessingStatusResponse = client.GetPostSignupProcessingStatus();
                }
            }
            return GetPostSignupProcessingStatusResponse;

        }

        /// <summary>
        /// Reactivate terminated Account.
        /// </summary>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="email">email address</param>
        /// <param name="msisdn">phone number</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ReactivateAccount_v1")]
        public Activation_V1.booleanResult ReactivateAccount(string loginId, string email, string msisdn = null, string sessionID = null)
        {
            Activation_V1.booleanResult ReactivateAccountResponse = null;
            using (Activation_V1.SCActivationSIMClient client = new Activation_V1.SCActivationSIMClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ReactivateAccountResponse = client.ReactivateAccount(email, msisdn);
                }
            }
            return ReactivateAccountResponse;
        }
    }
}