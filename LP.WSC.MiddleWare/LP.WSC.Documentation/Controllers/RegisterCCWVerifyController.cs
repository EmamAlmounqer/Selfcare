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
    public class RegisterCCWVerifyController : ApiController
    {
        /// <summary>
        /// To register the credit card With Verification
        /// </summary>
        /// <param name="ALIAS">unique id Payfort</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="customerName"> </param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
       [System.Web.Http.Route("RegisterCCWVerifyPayFort_v1")]
        public RegisterCCWVerify_V1.RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string sessionID, string loginId,string customerName=null)
        {
            RegisterCCWVerify_V1.RegisterCreditCardWithVerificationResults ObjLoginResponse = null;

            using (RegisterCCWVerify_V1.SCRegisterCCWVerifyClient client = new RegisterCCWVerify_V1.SCRegisterCCWVerifyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.RegisterCCWVerifyPayFort(ALIAS,customerName);
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// Confirm Register CCWVerify
        /// </summary>
        /// <param name="orderId"> Payment order id</param>
        /// <param name="status">Payment status</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmRegisterCCWVerifyPayFort_v1")]
        public RegisterCCWVerify_V1.ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status, string sessionID, string loginId)
        {
            RegisterCCWVerify_V1.ConfirmRegisterCreditCardWithVerificationResult ObjLoginResponse = null;

            using (RegisterCCWVerify_V1.SCRegisterCCWVerifyClient client = new RegisterCCWVerify_V1.SCRegisterCCWVerifyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.ConfirmRegisterCCWVerifyPayFort(orderId, status);
                }
            }
            return ObjLoginResponse;
        }


        /// <summary>
        /// To Register Credit Card With Verification using PayPal getway
        /// </summary>
        /// <param name="addNewCreditCard">add new credit card</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RegisterCCWVerifyPayPal_v1")]
        public RegisterCCWVerify_V1.RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayPal(bool addNewCreditCard, string sessionID, string loginId)
        {
            RegisterCCWVerify_V1.RegisterCreditCardWithVerificationResults ObjLoginResponse = null;

            using (RegisterCCWVerify_V1.SCRegisterCCWVerifyClient client = new RegisterCCWVerify_V1.SCRegisterCCWVerifyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.RegisterCCWVerifyPayPal(addNewCreditCard);
                }
            }
            return ObjLoginResponse;
        }



        /// <summary>
        /// To Confirm Register Credit Card With Verification using PayPal getway
        /// </summary>
        /// <param name="payerID">reference key for confirmation payment order</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmRegisterCCWVerifyPayPal_v1")]
        public RegisterCCWVerify_V1.ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayPal(string payerID, string sessionID, string loginId)
        {
            RegisterCCWVerify_V1.ConfirmRegisterCreditCardWithVerificationResult ObjLoginResponse = null;

            using (RegisterCCWVerify_V1.SCRegisterCCWVerifyClient client = new RegisterCCWVerify_V1.SCRegisterCCWVerifyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.ConfirmRegisterCCWVerifyPayPal(payerID);
                }
            }
            return ObjLoginResponse;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetCreditCardInfo_v1")]
        public RegisterCCWVerify_V1.CreditCardInfo GetCreditCardInfo(string sessionID, string loginId)
        {
            RegisterCCWVerify_V1.CreditCardInfo ObjLoginResponse = null;

            using (RegisterCCWVerify_V1.SCRegisterCCWVerifyClient client = new RegisterCCWVerify_V1.SCRegisterCCWVerifyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetCreditCardInfo();
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ALIAS">unique id Payfort</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="fortResponse"> </param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CheckCCEligibility_v1")]
        public RegisterCCWVerify_V1.CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string sessionID, string loginId, string fortResponse )
        {
            RegisterCCWVerify_V1.CheckCCEligibilityResult ObjLoginResponse = null;

            using (RegisterCCWVerify_V1.SCRegisterCCWVerifyClient client = new RegisterCCWVerify_V1.SCRegisterCCWVerifyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.CheckCCEligibility(ALIAS,fortResponse);
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ALIAS"></param>
        /// <param name="CVV"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <param name="customerName"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("PayForPlansWithCCRegistration_v1")]
        public RegisterCCWVerify_V1.RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS,string CVV, string sessionID, string loginId, string customerName = null)
        {
            RegisterCCWVerify_V1.RegisterCreditCardWithVerificationResults ObjLoginResponse = null;

            using (RegisterCCWVerify_V1.SCRegisterCCWVerifyClient client = new RegisterCCWVerify_V1.SCRegisterCCWVerifyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.PayForPlansWithCCRegistration(ALIAS,CVV, customerName);
                }
            }
            return ObjLoginResponse;
        }

    }
}
