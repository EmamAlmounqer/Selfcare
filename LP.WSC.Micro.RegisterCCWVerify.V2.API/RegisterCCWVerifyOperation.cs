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

namespace LP.WSC.Micro.RegisterCCWVerify.V2.API
{
    public class RegisterCCWVerifyOperation : OperationBase
    {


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

        public RegisterCreditCardWithVerificationResults PayOnboarding(string ALIAS, string CustomerName, string CVV, bool SaveCard = false, bool AutoTopup = false)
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
            RegisterCreditCardWithVerificationResults = RegisterCCWVerify.PayOnboarding(ALIAS, CustomerName, CVV, SaveCard, regId, AutoTopup, out responseCode);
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
            else
            {
                RegisterCreditCardWithVerificationResults.Response = (new ValidationMsg())[responseCode].Result;
            }
            return RegisterCreditCardWithVerificationResults;
        }




    }
}