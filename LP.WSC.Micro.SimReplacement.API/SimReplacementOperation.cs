using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContact.SimReplacement;
using Newtonsoft.Json;
using RestSharp;

namespace LP.WSC.Micro.SimReplacement.API
{
    public class SimReplacementOperation : OperationBase
    {
        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public booleanResult BlockSIM(string MSISDN, bool block)
        {
            booleanResult result = new booleanResult();
            SimReplacement objSimReplacement = new SimReplacement();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int code;
                if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                result.Response.IsSuccess = objSimReplacement.BlockSIM(MSISDN, block, ClientContext.Instance["Email"], Convert.ToInt32(ClientContext.Instance["RegId"]), out code);
                if (result.Response.IsSuccess == true && code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return result;
                }
                else if (code == 3)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SUBSCRIPTION_NOT_FOUND].Result;
                    return result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return result;
                }
                else if (code == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FaildToUpdateInCRM].Result;
                    return result;
                }
                else if (code == -4)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SimIsAlreadyBlocked].Result;
                    return result;
                }
                else if (code == -5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.SimIsNotBlocked].Result;
                    return result;
                }

                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return result;
                }
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }

        public SummaryResponse Summary(string MSISDN, bool isIntoEsim)
        {
            SummaryResponse Results = new SummaryResponse();
            SimReplacement objSimReplacement = new SimReplacement();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int code;
                if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                Results = objSimReplacement.Summary(MSISDN, isIntoEsim, Convert.ToInt32(ClientContext.Instance["RegId"]), out code);
                if (Results.Response.IsSuccess == true && code == 0)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                    return Results;
                }
                else if (code == 3)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.ThereIsNoSimReplacementRequest].Result;
                    return Results;
                }
                else if (code == -1)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                    return Results;
                }
                else if (code == -2)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.FaildToUpdateInCRM].Result;
                    return Results;
                }
                else if (code == -4)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.SimIsAlreadyBlocked].Result;
                    return Results;
                }
                else if (code == -5)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.SimIsNotBlocked].Result;
                    return Results;
                }
                else if (code == -6)
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.SIMReplacementRequestIsAlreadyInProgress].Result;
                    return Results;
                }
                else
                {
                    Results.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Results;
                }
            }
            else
            {
                Results.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Results;
            }
        }

        public Payment Payment(string MSISDN, bool isIntoEsim, string CVV, int? PaymentMethodId = 0)
        {
            ResponseCode responseCode;
            string Email = null;
            var Payment = new Payment();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Payment.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Payment;
            }
            if (MSISDN == null)
            {
                MSISDN = ClientContext.Instance["MSISDN"];
            }

            int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            SimReplacement objSimReplacement = new SimReplacement();
            if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
            Payment = objSimReplacement.Payment(MSISDN, isIntoEsim, CVV, PaymentMethodId ?? 0, regId, out responseCode);
            if (responseCode == ResponseCode.WaitingPaymentIdentification)
            {
                Payment.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                Payment.Response.IsSuccess = true;
            }
            else
            {
                Payment.Response = (new ValidationMsg())[responseCode].Result;
            }
            return Payment;
        }

        public booleanResult PaymentApplePay(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, int paymentOperation, string MSISDN, bool isIntoEsim)
        {
            booleanResult result = new booleanResult();
            int responseCode;

            SimReplacement objSimReplacement = new SimReplacement();
            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];
            if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;


            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                objSimReplacement.PaymentApplePay(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, paymentOperation, MSISDN, isIntoEsim, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);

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

        public ReplacmentSimActivationResponse Activation(string MSISDN)
        {
            ReplacmentSimActivationResponse result = new ReplacmentSimActivationResponse();
            SimReplacement objSimReplacement = new SimReplacement();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                int code;
                if (MSISDN != null) MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
                result = objSimReplacement.Activation(MSISDN, ClientContext.Instance["Email"], Convert.ToInt32(ClientContext.Instance["RegId"]));
                return result;
                //    if (result.Response.IsSuccess == true )
                //    {
                //        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                //        return result;
                //    }
                //    else if (code == 3)
                //    {
                //        result.Response = (new ValidationMsg())[ResponseCode.SUBSCRIPTION_NOT_FOUND].Result;
                //        return result;
                //    }
                //    else if (code == -1)
                //    {
                //        result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                //        return result;
                //    }
                //    else if (code == -2)
                //    {
                //        result.Response = (new ValidationMsg())[ResponseCode.FaildToUpdateInCRM].Result;
                //        return result;
                //    }
                //    else if (code == -3)
                //    {
                //        result.Response = (new ValidationMsg())[ResponseCode.InvalidIAMToken].Result;
                //        return result;
                //    }
                //    else if (code == -4)
                //    {
                //        result.Response = (new ValidationMsg())[ResponseCode.ThereIsNoActiveIMSI].Result;
                //        return result;
                //    }

                //    else
                //    {
                //        result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                //        return result;
                //    }
                //}

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }

        }
    }
}