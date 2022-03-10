using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.AutoRechargeDetails;


namespace LP.WSC.Micro.AutoRechargeDetails.API.v4
{
    public class AutoRechargeDetailsOperation : OperationBase
    {



        //public GetAutoRechargeDetailsResponse GetAutoRechargeDetails(string MSISDN)
        //{
        //    GetAutoRechargeDetailsResponse result = new GetAutoRechargeDetailsResponse();
        //    int responseCode = -1;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
        //        result = autoRechargeDetails.GetAutoRechargeDetails(MSISDN, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode);
        //        if (result.Response.IsSuccess == true && responseCode == 0)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        }
        //        else if (responseCode == -2)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
        //        }
        //        else if (responseCode == -3)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return result;
        //    }
        //}

        //public SetAutoRechargeDetailsResponse SetAutoRechargeDetails(string MSISDN, float minimumRechargeBalance, decimal Amount, bool AutoRechargeStatus)
        //{
        //    SetAutoRechargeDetailsResponse result = new SetAutoRechargeDetailsResponse();
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        int response = -1;
        //        AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
        //        result.Response.IsSuccess = autoRechargeDetails.SetAutoRechargeDetails(MSISDN, minimumRechargeBalance, Amount, AutoRechargeStatus, Convert.ToInt32(ClientContext.Instance["RegId"]), out response);
        //        if (result.Response.IsSuccess = true && response == 0)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        }
        //        else if (response == -1)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
        //        }
        //        else if (response == -2)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
        //        }
        //        else if (response == -3)
        //        {
        //            // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
        //            result.Response.ErrorMessage = "Saved credit card not found.";
        //            result.Response.Code = -7099;
        //            result.Response.IsSuccess = true;
        //            result.Response.SuccessMessage = "";
        //        }
        //        else if (response == -4)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
        //        }
        //        else if (response == -5)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //        }
        //        else if (response == -13)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FailedtoAddAutoRechargeService].Result;
        //        }
        //        else if (response == -14)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FailedtoRemoveAutoRechargeService].Result;
        //        }
        //        else
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return result;
        //    }
        //}
        //public SetAutoRechargeDetailsResponse SetScheduledRecharge(string MSISDN, decimal amount)
        //{
        //    SetAutoRechargeDetailsResponse result = new SetAutoRechargeDetailsResponse();
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        int response = -1;
        //        AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
        //        result.Response.IsSuccess = autoRechargeDetails.SetScheduleRechargeDetails(MSISDN, amount, out response);
        //        if (result.Response.IsSuccess = true && response == 0)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        }
        //        else if (response == -1)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
        //        }
        //        else if (response == -2)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
        //        }
        //        else if (response == -3)
        //        {
        //            // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
        //            result.Response.ErrorMessage = "Saved credit card not found.";
        //            result.Response.Code = -7099;
        //            result.Response.IsSuccess = true;
        //            result.Response.SuccessMessage = "";
        //        }
        //        else if (response == -4)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
        //        }
        //        else if (response == -5)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //        }
        //        else if (response == -13)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FailedtoAddAutoRechargeService].Result;
        //        }
        //        else if (response == -14)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FailedtoRemoveAutoRechargeService].Result;
        //        }
        //        else
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return result;
        //    }
        //}
        //public SetAutoRechargeDetailsResponse OneTime(string MSISDN, decimal amount)
        //{
        //    SetAutoRechargeDetailsResponse result = new SetAutoRechargeDetailsResponse();
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        int response = -1;
        //        AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
        //        result.Response.IsSuccess = autoRechargeDetails.OneTime(MSISDN, amount, out response);
        //        if (result.Response.IsSuccess = true && response == 0)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        }
        //        else if (response == -1)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
        //        }
        //        else if (response == -2)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
        //        }
        //        else if (response == -3)
        //        {
        //            // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
        //            result.Response.ErrorMessage = "Saved credit card not found.";
        //            result.Response.Code = -7099;
        //            result.Response.IsSuccess = true;
        //            result.Response.SuccessMessage = "";
        //        }
        //        else if (response == -4)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.YouarealreadyNotsubscribed].Result;
        //        }
        //        else if (response == -5)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
        //        }
        //        else if (response == -13)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FailedtoAddAutoRechargeService].Result;
        //        }
        //        else if (response == -14)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FailedtoRemoveAutoRechargeService].Result;
        //        }
        //        else
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return result;
        //    }
        //}


        //public ConfirmRechargeResponse ConfirmRecharge(int TransactionNumber)
        //{
        //    ConfirmRechargeResponse result = new ConfirmRechargeResponse();

        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
        //        result = autoRechargeDetails.ConfirmRecharge(TransactionNumber);
        //        if (result != null)
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        }
        //        else
        //        {
        //            result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
        //        }
        //        return result;
        //    }
        //    else
        //    {
        //        result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return result;
        //    }
        //}


        public AutomaticRechargeFromCardResponse AutomaticRechargeFromCard(string MSISDN, decimal Amount)
        {
            AutomaticRechargeFromCardResponse result = new AutomaticRechargeFromCardResponse();
            int responseCode = -1;

            AutoRechargeDetails autoRechargeDetails = new AutoRechargeDetails();
            result.Response.IsSuccess = autoRechargeDetails.AutomaticRechargeFromCard(MSISDN, Amount, out responseCode);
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
            else if (responseCode == -16)
            {
                result.Response = (new ValidationMsg())[ResponseCode.PaymentMethodNotSupportingtheRecurringPayment].Result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return result;

        }

        //public Scheduled Scheduled(string MSISDN)
        //{
        //    Scheduled result = new Scheduled();
        //    int responseCode = -1;

        //    AutoRechargeDetails _scheduled = new AutoRechargeDetails();
        //    result = _scheduled.Scheduled(MSISDN);
        //    if (result.Response.IsSuccess == true && responseCode == 0)
        //    {
        //        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //    }
          
        //    else
        //    {
        //        return result;
        //    }
        //    return result;
        //}

    }
}