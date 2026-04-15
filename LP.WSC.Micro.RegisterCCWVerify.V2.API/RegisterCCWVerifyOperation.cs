using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.Utilites;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;
using LP.WSC.Micro.DataContract.Promotion;
using Newtonsoft.Json;
using RestSharp;

namespace LP.WSC.Micro.RegisterCCWVerify.V2.API
{
    public class RegisterCCWVerifyOperation : OperationBase
    {

        private static List<string> _PostPaidProductCode = ConfigurationManager.AppSettings["PostPaidProductCode"].ToStringList();
        public PaymentMethodsResponse UserPaymentMethods(string MSISDN)
        {
            int RegId = 0;
            PaymentMethodsResponse Results = new PaymentMethodsResponse();
            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Results = RegisterCCWVerify.UserPaymentMethods(MSISDN, RegId);
                Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return Results;
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
        }

        public CheckCCEligibilityResult CheckEligibility(string ALIAS, string CardNumber, string ExpiryDate)
        {
            CheckCCEligibilityResult CheckCCEligibilityResult = new CheckCCEligibilityResult();
            ResponseCode responseCode;


            RegisterCCWVerify RegisterCCWVerify = new RegisterCCWVerify();
            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                CheckCCEligibilityResult = RegisterCCWVerify.CheckEligibility(ALIAS, CardNumber, ExpiryDate, out responseCode);
                CheckCCEligibilityResult.Response = (new ValidationMsg())[responseCode].Result;
                return CheckCCEligibilityResult;
            }
            else
            {
                CheckCCEligibilityResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return CheckCCEligibilityResult;

            }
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
            else if (responseCode == 1)
                Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            else if (responseCode == 2)
                Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
            else if (responseCode == 4)
                Result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
            }
            else if (responseCode == 6)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
            }
            else if (responseCode == 7)
                Result.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;

            else if (responseCode == 8)
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentUnderProcessing].Result;
            else if (responseCode == 9)
                Result.Response = (new ValidationMsg())[ResponseCode.Pleaseenteralias].Result;
            else if (responseCode == 10)
                Result.Response = (new ValidationMsg())[ResponseCode.Pleaseenterpaymenttype].Result;
            else if (responseCode == 11)
                Result.Response = (new ValidationMsg())[ResponseCode.Thisreservationalreadycommitedbutwaitingpayment].Result;
            else if (responseCode == 12)
                Result.Response = (new ValidationMsg())[ResponseCode.Pleaseentercorrectpaymenttype].Result;
            //return commitResult;

            else if (responseCode == 14)
                Result.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;

            else if (responseCode == 13)
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            else
            {
                PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                if (paymentGateWayAPIs.PaymentResponseErrorMapping(responseCode) != null)
                {
                    Result.Response = (new ValidationMsg())[(ResponseCode)Enum.ToObject(typeof(ResponseCode), responseCode)].Result;
                    Result.Response.IsSuccess = false;
                }

                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                    Result.Response.IsSuccess = false;
                }

            }




            return Result;
        }
        public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool SaveCard = false)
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.PayOnboarding(ALIAS, CustomerName, CVV, SaveCard, regId, out responseCode);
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
                PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                if (paymentGateWayAPIs.PaymentResponseErrorMapping((int)responseCode) != null)
                {
                    RegisterCreditCardWithVerificationResults.Response.IsSuccess = false;
                }
            }
            return RegisterCreditCardWithVerificationResults;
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
            {
                responseResult.Response = (new ValidationMsg())[responseCode].Result;
                PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();

                if (paymentGateWayAPIs.PaymentResponseErrorMapping((int)responseCode) != null)
                {
                    responseResult.Response.IsSuccess = false;
                }
            }
            //}
            return responseResult;
        }
        public ConfirmRegisterCreditCardWithVerificationResult RetryConfirmRegisterCreditCardWithVerificationPayFort()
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
            int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            bool response = false;
            RegisterCCWVerify RegisterCCWVerifyObj = new RegisterCCWVerify();
            string orderId = "";
            string Status = "";
            using (WSCEntities db = new WSCEntities())
            {
                var servicePayment = db.ServicePayment.OrderByDescending(x => x.CreationDate).FirstOrDefault(x => x.RegId == RegId &&(x.IsConfirmed==null ||  x.IsConfirmed == false) && (x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.Onboarding || x.ServiceId == (int)LP.WSC.Core.Utilites.Services.VerifyCCWithPayment));
                if (servicePayment != null)
                {
                    orderId = servicePayment.OrderID;
                    PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                    var PaymentStatus = paymentGateWayAPIs.CheckPaymentStatus((int)servicePayment.PaymentTransactionId).PaymentStatus;
                    Status = ((int)PaymentStatus).ToString();
                }
            }

            if (!string.IsNullOrEmpty(orderId))
                response = RegisterCCWVerifyObj.ConfirmUIPaymentAsync(orderId, Status, RegId, out responseCode);
            Result.result = response;
            if (responseCode == 0)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
                Result.Response = (new ValidationMsg())[ResponseCode.Failed].Result;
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
            else if (responseCode == 1)
                Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
            else if (responseCode == 2)
                Result.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
            else if (responseCode == 4)
                Result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
            else if (responseCode == 5)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
            }
            else if (responseCode == 6)
            {
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
            }
            else if (responseCode == 7)
                Result.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;

            else if (responseCode == 8)
                Result.Response = (new ValidationMsg())[ResponseCode.PaymentUnderProcessing].Result;
            else if (responseCode == 9)
                Result.Response = (new ValidationMsg())[ResponseCode.Pleaseenteralias].Result;
            else if (responseCode == 10)
                Result.Response = (new ValidationMsg())[ResponseCode.Pleaseenterpaymenttype].Result;
            else if (responseCode == 11)
                Result.Response = (new ValidationMsg())[ResponseCode.Thisreservationalreadycommitedbutwaitingpayment].Result;
            else if (responseCode == 12)
                Result.Response = (new ValidationMsg())[ResponseCode.Pleaseentercorrectpaymenttype].Result;
            //return commitResult;

            else if (responseCode == 14)
                Result.Response = (new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;

            else if (responseCode == 13)
                Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            else
            {
                PaymentGateWayAPIs paymentGateWayAPIs = new PaymentGateWayAPIs();
                if (paymentGateWayAPIs.PaymentResponseErrorMapping(responseCode) != null)
                {
                    Result.Response = (new ValidationMsg())[(ResponseCode)Enum.ToObject(typeof(ResponseCode), responseCode)].Result;
                    Result.Response.IsSuccess = false;
                }

                else
                {
                    Result.Response = (new ValidationMsg())[ResponseCode.PaymentFailure].Result;
                }
            }
            return Result;
        }

        public OnboardingPaymentSummaryResponse GetOnboardingPaymentSummary()
        {
            OnboardingPaymentSummaryResponse result = new OnboardingPaymentSummaryResponse();
            int regId = 0;

            if (ClientContext.Instance != null && ClientContext.Instance["RegId"] != null)
            {
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }

            if (regId == 0)
            {
                result.Response = new ValidationMsg()[ResponseCode.CallloginFirst].Result;
                return result;
            }

            Booked_Numbers bookedNumber;
            
            using (WSCEntities db = new WSCEntities())
            {
                bookedNumber = db.Booked_Numbers.Where(bn => bn.RegId == regId
                    && (bn.ReservationStatus == (int)ReservationType.initial
                        || bn.ReservationStatus == (int)ReservationType.commit))
                    .FirstOrDefault();

                if (bookedNumber == null) {
                    result.Response = new ValidationMsg()[ResponseCode.PaymentOrderIdNotExist].Result;
                    return result;
                }

                ServicePayment servicePayment = db.ServicePayment
                    .Where(sp => 
                        (sp.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboarding
                            || sp.ServiceId == (int)Core.Utilites.Services.AuthorizeForOnboardingWithSaveCard)
                        && sp.RegId == regId
                        && sp.MSISDN == bookedNumber.BookedNumber
                        && sp.IsConfirmed == true)
                    .FirstOrDefault();
                if (servicePayment != null)
                {
                    result.ReferenceNumber = servicePayment.OrderID;
                    result.DateTime = servicePayment.CreationDate;
                    result.PaymentMethod = (int)servicePayment.PaymentTypeId;
                    result.Amount = Math.Round(servicePayment.Amount.GetValueOrDefault(), 2);
                }
                else if(servicePayment == null && _PostPaidProductCode.Contains(bookedNumber.ProductCode))
                {
                    result.ReferenceNumber = "";
                    result.DateTime = DateTime.Now;
                    result.PaymentMethod = 0;
                    result.Amount = 0;
                }
                else
                {
                    result.Response = new ValidationMsg()[ResponseCode.PaymentOrderIdNotExist].Result;
                    return result;
                }

            }

            result.Response = new ValidationMsg()[ResponseCode.Success].Result;
            return result;
        }
    }
}