using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using LP.WSC.Micro.DataContract.Promotion;
using Newtonsoft.Json;
using RestSharp;

namespace LP.WSC.Micro.RegisterCCWVerify.API
{
    public class RegisterCCWVerifyOperation : OperationBase
    {
        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string customerName)
        {
            ResponseCode responseCode;
            string Email = null;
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
            if (responseCode == ResponseCode.WaitingPaymentIdentification)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
            }
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[responseCode].Result;
            }
            return RegisterCreditCardWithVerificationResults;
        }

        public RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS, string CVV, string customerName)
        {
            ResponseCode responseCode;
            string Email = null;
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.PayForPlansWithCCRegistration(ALIAS, CVV, customerName, regId, out responseCode);
            if (responseCode == ResponseCode.WaitingPaymentIdentification)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
            }
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[responseCode].Result;
            }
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
            response = RegisterCCWVerifyObj.ConfirmUIPaymentAsync(orderId, status, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);
            Result.result = response;
            if (responseCode == 0)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
                Result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardIsNotEligibile].Result;
            else if (responseCode == -30)
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
            else if (responseCode == -10)
                Result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
            else if (responseCode == -8)
                Result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
            else if (responseCode == -40)
                Result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
            else if (responseCode == -50)
                Result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
            else if (responseCode == -60)
                Result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
            else
                Result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;





            return Result;
        }

        public RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayPal(bool addNewCreditCard)
        {
            var RegisterCreditCardWithVerificationResults = new RegisterCreditCardWithVerificationResults();
            RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return RegisterCreditCardWithVerificationResults;
        }

        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayPal(string payerID)
        {
            ConfirmRegisterCreditCardWithVerificationResult Result = new ConfirmRegisterCreditCardWithVerificationResult();
            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            return Result;
        }

        public CreditCardInfo GetCreditCardInfo()
        {
            string Email = null;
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
                CreditCardInfo = new CreditCardInfo(); //{ ALIAS = "", CARDNO = "", CardType = "", ExpiryDate = "", HolderName = "", ID = 0 };
                CreditCardInfo.Response.ErrorMessage = "Saved credit card not found.";
                CreditCardInfo.Response.Code = -7099;
                CreditCardInfo.Response.IsSuccess = true;
                CreditCardInfo.Response.SuccessMessage = "";
            }
            return CreditCardInfo;
        }

        public CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse)
        {
            CheckCCEligibilityResult CheckCCEligibilityResult = new CheckCCEligibilityResult();
            ResponseCode responseCode;


            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                CheckCCEligibilityResult = RegisterCCWVerify.CheckCCEligibility(ALIAS, fortResponse, out responseCode);
                CheckCCEligibilityResult.Response = (new ValidationMsg())[responseCode].Result;
                return CheckCCEligibilityResult;
            }
            else
            {
                CheckCCEligibilityResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return CheckCCEligibilityResult;

            }
        }

        public DataContact.RegisterCCWVerify.booleanResult RemoveCreditCard()
        {
            DataContact.RegisterCCWVerify.booleanResult booleanResult = new DataContact.RegisterCCWVerify.booleanResult();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                return RegisterCCWVerify.RemoveCreditCard(Convert.ToInt32(ClientContext.Instance["RegId"]));
            }
            else
            {
                booleanResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return booleanResult;
            }
        }

        public RegisterCreditCardWithVerificationResults RegisterCardWithRecharge(string ALIAS, string CVV, string customerName)
        {
            ResponseCode responseCode;
            string Email = null;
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.RegisterCardWithRecharge(ALIAS, CVV, customerName, regId, out responseCode);
            if (responseCode == ResponseCode.WaitingPaymentIdentification)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
            }
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[responseCode].Result;
            }
            return RegisterCreditCardWithVerificationResults;
        }

        public DataContact.RegisterCCWVerify.booleanResult RemovePaymentMethod(int PaymentMethodID)
        {
            DataContact.RegisterCCWVerify.booleanResult booleanResult = new DataContact.RegisterCCWVerify.booleanResult();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                return RegisterCCWVerify.RemovePaymentMethod(Convert.ToInt32(ClientContext.Instance["RegId"]), PaymentMethodID);
            }
            else
            {
                booleanResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return booleanResult;
            }
        }

        public PaymentMethodsResponse UserPaymentMethods()
        {
            int RegId = 0;
            PaymentMethodsResponse Results = new PaymentMethodsResponse();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Results = RegisterCCWVerify.UserPaymentMethods(RegId);
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
        }

        public DataContact.RegisterCCWVerify.booleanResult RegisterAndPayApple(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation)
        {
            ResponseCode responseCode;
            string orderID;
            string statusID;
            string Email = null;
            var responseResult = new DataContact.RegisterCCWVerify.booleanResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                responseResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return responseResult;
            }

            string MSISDN = ClientContext.Instance["MSISDN"];
            int regId = int.Parse(ClientContext.Instance["RegId"]);
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            responseResult = RegisterCCWVerify.RegisterAndPayApple(regId, apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, paymentOperation, out responseCode, out orderID, out statusID);
            //if (responseCode == ResponseCode.WaitingPaymentIdentification)
            //{
            //    RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            //    RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
            //}
            //else
            //{
            if (responseCode == ResponseCode.Success)
                responseResult.Response = ConfirmRegisterCreditCardWithVerificationPayFort(orderID, statusID).Response;
            else
                responseResult.Response = (new ValidationMsg())[responseCode].Result;
            //}
            return responseResult;
        }

        public PayForEsimResponse PayForEsim(string ALIAS, string CVV, string customerName,string MSISDN)
        {
            ResponseCode responseCode;
            string Email = null;
            var RegisterCreditCardWithVerificationResults = new PayForEsimResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return RegisterCreditCardWithVerificationResults;
            }
            if(MSISDN == null)
            {
               MSISDN = ClientContext.Instance["MSISDN"];
            }
           
            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.PayForPlansWithCCRegistration(ALIAS, CVV, customerName, regId, MSISDN , out responseCode);
            if (responseCode == ResponseCode.WaitingPaymentIdentification)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
            }
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[responseCode].Result;
            }
            return RegisterCreditCardWithVerificationResults;
        }
    }
}