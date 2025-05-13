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
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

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
            else if (responseCode == 0)
            {
                RegisterCreditCardWithVerificationResults.Response = RegisterCreditCardWithVerificationResults.Response;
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
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;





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

        public PayForEsimResponse PayForEsim(string CVV, int PaymentMethodId, string MSISDN)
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
            if (MSISDN == null)
            {
                MSISDN = ClientContext.Instance["MSISDN"];
            }

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.PayForEsim(CVV, PaymentMethodId, regId, MSISDN, out responseCode);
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

        public DataContact.RegisterCCWVerify.booleanResult PayForEsimApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, string MSISDN)
        {
            DataContact.RegisterCCWVerify.booleanResult result = new DataContact.RegisterCCWVerify.booleanResult();
            int responseCode;

            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
            if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;


            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                RegisterCCWVerify.PayForEsimApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, MSISDN, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);

                if (responseCode == 0)
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                else if (responseCode == 1)
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                else if (responseCode == 5)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == 6)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == -7)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == -8)
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                else if (responseCode == 16)
                    result.Response = (new ValidationMsg())[ResponseCode.EmailIsNullOrEmpty].Result;
                else if (responseCode == 17)
                    result.Response = (new ValidationMsg())[ResponseCode.Invalidamount].Result;
                else if (responseCode == 25)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                }
                else if (responseCode == 26)
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                else if (responseCode == 27)
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                else if (responseCode == 28)
                    result.Response = (new ValidationMsg())[ResponseCode.chargeActivityBlocked].Result;
                else if (responseCode == 29)
                    result.Response = (new ValidationMsg())[ResponseCode.UnknownErrorFromNobil].Result;
                else if (responseCode == 33)
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                else if (responseCode == 31)
                    result.Response = (new ValidationMsg())[ResponseCode.PendingPayments].Result;
                else if (responseCode == 32)
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerReachedTheMaximumAllowedWalletAmount].Result;
                else if (responseCode == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                    //return Response;
                }
                else if (responseCode == -4)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (responseCode == -5)
                    result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (responseCode == -6)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else if (responseCode == -8)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TransactionBlockedByFraud].Result;
                    //return Response;
                }
                else if (responseCode == -30)
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentDeclined].Result;
                else if (responseCode == -10)
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                else if (responseCode == -40)
                    result.Response = (new ValidationMsg())[ResponseCode.WrongCardInfo].Result;
                else if (responseCode == -50)
                    result.Response = (new ValidationMsg())[ResponseCode.CardExpired].Result;
                else if (responseCode == -60)
                    result.Response = (new ValidationMsg())[ResponseCode.BankDoesntAllowOnlineTransactions].Result;
                else
                    result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;

                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
            return result;

        }


        public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool SaveCard = false/*,bool AutoTopup=false*/)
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.PayOnboarding(ALIAS, CustomerName, CVV, SaveCard, regId/*, AutoTopup*/, out responseCode);
            if (responseCode == ResponseCode.WaitingPaymentIdentification)
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                RegisterCreditCardWithVerificationResults.Response.IsSuccess = true;
            }
            else if (responseCode == 0)
            {
                RegisterCreditCardWithVerificationResults.Response = RegisterCreditCardWithVerificationResults.Response;
            }
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[responseCode].Result;
            }
            return RegisterCreditCardWithVerificationResults;
        }

        public RegisterCreditCardWithVerificationResults Knet()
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.KNet(regId, out responseCode);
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

        public KNETPaymentResults KNETPayment(string MSISDN, string Process, string Amount)
        {
            ResponseCode responseCode;
            string Email = null;
            var KNETPaymentResults = new KNETPaymentResults();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                KNETPaymentResults.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return KNETPaymentResults;
            }

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (string.IsNullOrWhiteSpace(Amount))
                Amount = "0";
            KNETPaymentResults = RegisterCCWVerify.KNETPayment(regId, MSISDN, Process, decimal.Parse(Amount), out responseCode);
            if (responseCode == ResponseCode.WaitingPaymentIdentification)
            {
                KNETPaymentResults.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                KNETPaymentResults.Response.IsSuccess = true;
            }
            else if (responseCode == ResponseCode.CustomerReachedTheMaximumAllowedRechargeAmount)
            {
                KNETPaymentResults.Response = (new ValidationMsg())[responseCode].Result;
                KNETPaymentResults.Response.IsSuccess = false;
            }
            else
            {
                KNETPaymentResults.Response = (new ValidationMsg())[responseCode].Result;
            }
            return KNETPaymentResults;
        }

        public DataContact.RegisterCCWVerify.booleanResult ConfirmZeroPayment()
        {
            DataContact.RegisterCCWVerify.booleanResult booleanResult = new DataContact.RegisterCCWVerify.booleanResult();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                return RegisterCCWVerify.ConfirmZeroPayment(Convert.ToInt32(ClientContext.Instance["RegId"]));
            }
            else
            {
                booleanResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return booleanResult;
            }
        }

        public RegisterCreditCardWithVerificationResults CompleteOnboardingPayment(string CVV, int PaymentMethodId)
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.CompleteOnboardingPayment(CVV, PaymentMethodId, regId, out responseCode);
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
        public DataContact.RegisterCCWVerify.checkAuthorizeStatusResponse checkAuthorizeStatus()
        {
            ResponseCode responseCode;
            string orderID;
            string statusID;
            string Email = null;
            var responseResult = new DataContact.RegisterCCWVerify.checkAuthorizeStatusResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                responseResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return responseResult;
            }

            int regId = int.Parse(ClientContext.Instance["RegId"]);
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            responseResult = RegisterCCWVerify.checkAuthorizeStatus(regId);

            return responseResult;
        }

        public DataContact.RegisterCCWVerify.booleanResult CancelOnboarding()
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

            int regId = int.Parse(ClientContext.Instance["RegId"]);
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            responseResult = RegisterCCWVerify.CancelOnboarding(regId);

            return responseResult;
        }
    }
}