using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;

namespace LP.WSC.Micro.RegisterCCWVerify
{
    public class RegisterCCWVerifyOperation : OperationBase
    {
        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string fortResponse)
        {
            int responseCode = 0;
            string errorMsg = string.Empty;
            string Email = string.Empty;
            var RegisterCreditCardWithVerificationResults = new RegisterCreditCardWithVerificationResults();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return RegisterCreditCardWithVerificationResults;
            }

            string MSISDN = ClientContext.Instance["MSISDN"];
            string regId = ClientContext.Instance["RegId"];
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.RegisterCCWVerificationPayFort(regId, ALIAS, fortResponse, out responseCode);
            string errormsg = RegisterCreditCardWithVerificationResults.Response.ErrorMessage;
            if (responseCode == 0)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;

            }
            else if (responseCode == 1)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
            }

            else if (responseCode == 2)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.Thecardisalreadyinuse].Result;
            }
            else if (responseCode == 4)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
            }
            else if (responseCode == 5)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
            }
            else if (responseCode == 6)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
            }
            else if (responseCode == 16)
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result;

            else
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return RegisterCreditCardWithVerificationResults;
        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerificationPayFort(string orderId, string status, string fortResponse)
        {
            string Email = string.Empty;
            ConfirmRegisterCreditCardWithVerificationResult Result = new ConfirmRegisterCreditCardWithVerificationResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Result;
            }

            bool response = false;
            RegisterCCWVerify RegisterCCWVerifyObj = new RegisterCCWVerify();
            response = RegisterCCWVerifyObj.ConfirmUIPaymentAsync(orderId, status,fortResponse, Convert.ToInt32(ClientContext.Instance["RegId"]));
            Result.result = response;
            if (response)
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                Result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;


            return Result;
        }

        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse)
        {
            string errorMsg = string.Empty;
            string Email = string.Empty;
            CheckCCEligibilityResult CheckCCEligibilityResult = new CheckCCEligibilityResult();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                CheckCCEligibilityResult = RegisterCCWVerify.CheckCCEligibility(ALIAS,fortResponse);
                if (CheckCCEligibilityResult.Response.IsSuccess)
                {
             
                    CheckCCEligibilityResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return CheckCCEligibilityResult;
                }
                else
                {
                    CheckCCEligibilityResult.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return CheckCCEligibilityResult;
                }
            }
            else
            {
                CheckCCEligibilityResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return CheckCCEligibilityResult;

            }
        }
    }
}