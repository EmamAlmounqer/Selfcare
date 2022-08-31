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
        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string customerName)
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.RegisterCCWVerificationPayFort(regId, ALIAS, customerName, out responseCode);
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
            else if (responseCode == 7)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.TheCreditCardIsNotEligibile].Result;
            }
            else if (responseCode == 8)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
            }
            else if (responseCode == 16)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result;
            }

            else
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return RegisterCreditCardWithVerificationResults;
        }

        public RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS, string CVV, string customerName)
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
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.PayForPlansWithCCRegistration(ALIAS,CVV, customerName,regId, out responseCode);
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
            else if (responseCode == 7)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.TheCreditCardIsNotEligibile].Result;
            }
            else if (responseCode == 8)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.NoReservedNumber].Result;
            }
            else if (responseCode == 9)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.YourCreditCardAlreadyRegistered].Result;
            }
            else if (responseCode == 10)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.NoPlansSelected].Result;
            }
            else if (responseCode == 16)
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result;

            else
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return RegisterCreditCardWithVerificationResults;

        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCreditCardWithVerificationPayFort(string orderId, string status)
        {
            string Email = string.Empty;
            int responseCode = -1;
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
            response = RegisterCCWVerifyObj.ConfirmUIPaymentAsync(orderId, status, Convert.ToInt32(ClientContext.Instance["RegId"]),out responseCode);
            Result.result = response;
            if (responseCode == 0)
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else if (responseCode == -2)
                Result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardIsNotEligibile].Result;
            else if (responseCode == -3)
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -1)
                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else
                Result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;


            return Result;
        }

        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayPal(bool addNewCreditCard)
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.RegisterCCWVerifyPayPal(regId, addNewCreditCard, out responseCode);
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
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.YouAreAlreadyHaveCreditCard].Result;
                // RegisterCreditCardWithVerificationResults.Response.ErrorMessage = errormsg;
            }
            else if (responseCode == 6)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                RegisterCreditCardWithVerificationResults.Response.ErrorMessage = errormsg;
            }
            else if (responseCode == 16)
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.PaymentOrderIdNotExist].Result;
            else
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

            return RegisterCreditCardWithVerificationResults;
        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayPal(string payerID)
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
            string regId = ClientContext.Instance["RegId"];
            bool response = false;
            RegisterCCWVerify RegisterCCWVerifyObj = new RegisterCCWVerify();
            response = RegisterCCWVerifyObj.ConfirmRegisterCCWVerifyPayPal(payerID, Convert.ToInt32(regId));
            Result.result = response;
            if (response)
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
                Result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;


            return Result;
        }

        public CreditCardInfo GetCreditCardInfo()
        {
            string errorMsg = string.Empty;
            string Email = string.Empty;
            CreditCardInfo CreditCardInfo = new CreditCardInfo();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                CreditCardInfo.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return CreditCardInfo;
            }
            string MSISDN = ClientContext.Instance["MSISDN"];
            string regId = ClientContext.Instance["RegId"];
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            CreditCardInfo = RegisterCCWVerify.GetCreditCardInfo(Convert.ToInt32(regId));
            if (CreditCardInfo != null)
                CreditCardInfo.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
            {
                //CreditCardInfo = new DataContact.SimReplacement.CreditCardInfo() { ALIAS = "", CARDNO = "", CardType = "", ExpiryDate = "", HolderName = "", ID = 0 };
                // CreditCardInfo.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                CreditCardInfo.Response.ErrorMessage = "Saved credit card not found.";
                CreditCardInfo.Response.Code = -7099;
                CreditCardInfo.Response.IsSuccess = true;
                CreditCardInfo.Response.SuccessMessage = "";
            }
            return CreditCardInfo;
        }

        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse)
        {
            string errorMsg = string.Empty;
            string Email = string.Empty;
            int responseCode = -1;
            CheckCCEligibilityResult CheckCCEligibilityResult = new CheckCCEligibilityResult();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                CheckCCEligibilityResult = RegisterCCWVerify.CheckCCEligibility(ALIAS, fortResponse, out responseCode);
                if (responseCode == 0)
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


        public PaymentTransactionByOrderIDResultForCreditCard CheckPaymentStatusWithConfirmRegisterCC(string orderID)
        {
            PaymentTransactionByOrderIDResultForCreditCard Response = new PaymentTransactionByOrderIDResultForCreditCard();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response = RegisterCCWVerify.CheckPaymentStatusWithConfirmRegisterCC(orderID, regId);
                return Response;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

        }
    }
}