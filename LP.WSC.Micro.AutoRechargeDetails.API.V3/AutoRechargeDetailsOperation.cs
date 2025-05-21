using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;


namespace LP.WSC.Micro.AutoRechargeDetails.API
{
    public class AutoRechargeDetailsOperation : OperationBase
    {

        private string COUNTRY_CODE = System.Configuration.ConfigurationManager.AppSettings["COUNTRY_CODE"];

        public GetAutoRechargeDetailsV2Response GetAutoRechargeDetails(string MSISDN)
        {
            GetAutoRechargeDetailsV2Response result = new GetAutoRechargeDetailsV2Response();
            int responseCode = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
                result = autoRechargeDetails.GetAutoRechargeDetails(MSISDN, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);
                if (result.Response.IsSuccess == true && responseCode == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (responseCode == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
                }
                else if (responseCode == -3)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                }
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }

        public SetAutoRechargeDetailsResponse SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool AutoRechargeStatus, bool TopUpPlanAmount, int PaymentMethodId)
        {
            SetAutoRechargeDetailsResponse result = new SetAutoRechargeDetailsResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int response = -1;
                AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
                result.Response.IsSuccess = autoRechargeDetails.SetAutoRechargeDetails(MSISDN, minimumRechargeBalance, Amount, AutoRechargeStatus, Convert.ToInt32(ClientContext.Instance["RegId"]), TopUpPlanAmount, PaymentMethodId, out response);
                if (result.Response.IsSuccess = true && response == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (response == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                }
                else if (response == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                }
                else if (response == -3)
                {
                    // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
                }
                else if (response == -4)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
                }
                else if (response == -5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                }
                else if (response == -13)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FailedtoAddAutoRechargeService].Result;
                }
                else if (response == -14)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FailedtoRemoveAutoRechargeService].Result;
                }
                else if (response == -15)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentMethodNotSupportingtheRecurringPayment].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }
        public SetAutoRechargeDetailsResponse SetScheduledRecharge(string MSISDN, decimal amount,int PaymentMethodId)
        {
            SetAutoRechargeDetailsResponse result = new SetAutoRechargeDetailsResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int response = -1;
                AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
                result.Response.IsSuccess = autoRechargeDetails.SetScheduleRechargeDetails(MSISDN, amount, PaymentMethodId, out response);
                if (result.Response.IsSuccess = true && response == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (response == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                }
                else if (response == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                }
                else if (response == -3)
                {
                    // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
                }
                else if (response == -4)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
                }
                else if (response == -5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                }
                else if (response == -13)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FailedtoAddAutoRechargeService].Result;
                }
                else if (response == -14)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FailedtoRemoveAutoRechargeService].Result;
                }
                else if (response == -15)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentMethodNotSupportingtheRecurringPayment].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }
        public SetAutoRechargeDetailsResponse OneTime(string MSISDN, decimal amount)
        {
            SetAutoRechargeDetailsResponse result = new SetAutoRechargeDetailsResponse();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int response = -1;
                AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
                result.Response.IsSuccess = autoRechargeDetails.OneTime(MSISDN, amount, out response);
                if (result.Response.IsSuccess = true && response == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (response == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
                }
                else if (response == -2)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                }
                else if (response == -3)
                {
                    // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
                }
                else if (response == -4)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
                }
                else if (response == -5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                }
                else if (response == -13)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FailedtoAddAutoRechargeService].Result;
                }
                else if (response == -14)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FailedtoRemoveAutoRechargeService].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }


        public ConfirmRechargeResponse ConfirmRecharge(int TransactionNumber)
        {
            ConfirmRechargeResponse result = new ConfirmRechargeResponse();

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
                result = autoRechargeDetails.ConfirmRecharge(TransactionNumber);
                if (result != null)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }


        public AutomaticRechargeFromCardResponse AutomaticRechargeFromCard(string MSISDN)
        {
            AutomaticRechargeFromCardResponse result = new AutomaticRechargeFromCardResponse();
            int responseCode = -1;

            AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
            result.Response.IsSuccess = autoRechargeDetails.AutomaticRechargeFromCard(MSISDN, out responseCode);
            if (result.Response.IsSuccess == true && responseCode == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -2)
            {
                result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
            }
            else if (responseCode == -3)
            {
                //result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                result.Response.ErrorMessage = "Saved credit card not found.";
                result.Response.Code = -7099;
                result.Response.IsSuccess = true;
                result.Response.SuccessMessage = "";

            }
            else if (responseCode == -5)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -6)
            {
                result.Response = (new ValidationMsg())[ResponseCode.PaidNotCharged].Result;
            }
            else if (responseCode == -7)
            {
                //result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -12)
            {
                //result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -13)
            {
                result.Response = (new ValidationMsg())[ResponseCode.FailedtoAddAutoRechargeService].Result;
            }
            else if (responseCode == -14)
            {
                result.Response = (new ValidationMsg())[ResponseCode.FailedtoRemoveAutoRechargeService].Result;
            }
            else if (responseCode == -15)
            {
                result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return result;

        }

        public Scheduled Scheduled(string MSISDN)
        {
            Scheduled result = new Scheduled();
            int responseCode = -1;

            AutoRechargeDetails _scheduled = new AutoRechargeDetails();
            result = _scheduled.Scheduled(MSISDN);
            if (result.Response.IsSuccess == true && responseCode == 0)
            {
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else
            {
                return result;
            }
            return result;
        }

        public ConfirmRechargeResponse ApplePayTopup(string apple_data, string apple_signature, string apple_transactionId, string apple_ephemeralPublicKey, string apple_publicKeyHash, string apple_displayName, string apple_network, string apple_type, string Apple_ApplicationData, decimal TopupAmount, string MSISDN)
        {
            ConfirmRechargeResponse result = new ConfirmRechargeResponse();
            int responseCode;
            AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();

            string TestPhoneNumber = System.Configuration.ConfigurationManager.AppSettings["TestPhoneNumber"];

            MSISDN = MSISDN.StartsWith(COUNTRY_CODE) ? MSISDN : COUNTRY_CODE + MSISDN;
           
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                autoRechargeDetails.ApplePayTopup(apple_data, apple_signature, apple_transactionId, apple_ephemeralPublicKey, apple_publicKeyHash, apple_displayName, apple_network, apple_type, Apple_ApplicationData, TopupAmount, MSISDN, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);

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

        public AvailableTopupDenominationsResponseV2 AvailableTopupDenominations(string MSISDN, out Core.General.ResponseResult ListResult)
        {
            AvailableTopupDenominationsResponseV2 result = new AvailableTopupDenominationsResponseV2();
            int responseCode = -1;
            //ResponseResult ListResult = new ResponseResult();
            AutoRechargeDetails AvailableTopupDenominations = new AutoRechargeDetails();
            result = AvailableTopupDenominations.AvailableTopupDenominations(MSISDN, out ListResult);
            if (ListResult.IsSuccess == true && responseCode == 0)
            {
                ListResult = (new ValidationMsg())[ResponseCode.Success].Result;
            }

            else
            {
                return result;
            }
            return result;
        }


    }
}