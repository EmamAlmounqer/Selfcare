using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.ActivationSIM;

namespace LP.WSC.Micro.ActivationSIM.API
{
    public class ActivationSIMOperation : OperationBase
    {

        public ActivationResult ActivationSIM(string bookingcode, string SIMnumber)
        {
            ActivationResult result = new ActivationResult();
            Activation_SIM objActivation_SIM = new Activation_SIM();
            ResponseCode responseCode = new ResponseCode();
            result = objActivation_SIM.ActivationSIM(bookingcode, SIMnumber, out responseCode);
            result.Response = (new ValidationMsg())[responseCode].Result;
            return result;
        }

        public booleanResult DeactivateSIM(string MSISDN, string reason)
        {
            booleanResult result = new booleanResult();
            Activation_SIM objActivation_SIM = new Activation_SIM();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int code;
                result.Response.IsSuccess = objActivation_SIM.DeActivate(MSISDN, reason, ClientContext.Instance["Email"], Convert.ToInt32(ClientContext.Instance["RegId"]), out code);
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
        
        public LostSimOnlinePaymentResult LostSimOnlinePayment(string MSISDN, string CVV, string reason)
        {
            LostSimOnlinePaymentResult result = new LostSimOnlinePaymentResult();
            Activation_SIM objActivation_SIM = new Activation_SIM();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                result.HTML_ANSWER = "https://a.abc.com.au/vpcpay?paymentId=8728843231673663294&amp;DOID=D744947748A4B8EA852F7EB79AAA93A6&amp;o=pt&amp;action=retry";
                result.OrderID = "105328102586920162813a46d-e768";
                result.Status = "2";
                return result;
            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }

        public IsActivated IsActivated(string bookingcode)
        {

            IsActivated result = new IsActivated();
            Activation_SIM objActivation_SIM = new Activation_SIM();
            bool IsActivated;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                IsActivated = objActivation_SIM.IsActivated(bookingcode, Convert.ToInt32(ClientContext.Instance["RegId"]));
                result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                result.IsActivate = IsActivated;
                return result;

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return result;
            }
        }

        //public GetPostSignupProcessingStatusResult GetPostSignupProcessingStatus()
        //{

        //    GetPostSignupProcessingStatusResult result = new GetPostSignupProcessingStatusResult();
        //    Activation_SIM objActivation_SIM = new Activation_SIM();
        //    string status = string.Empty;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        status = objActivation_SIM.GetPostSignupProcessingStatus(Convert.ToInt32(ClientContext.Instance["RegId"]));
        //        result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        result.Status = status;
        //        return result;
        //    }
        //    else
        //    {
        //        result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //        return result;
        //    }
        //}

        public booleanResult ReactivateAccount(string email, string msisdn)
        {
            booleanResult result = new booleanResult();
            Activation_SIM objActivation_SIM = new Activation_SIM();
            ResponseCode responseCode = objActivation_SIM.ReactivateAccount(email, msisdn);
            result.Response = (new ValidationMsg())[responseCode].Result;
            return result;
        }

    }
}