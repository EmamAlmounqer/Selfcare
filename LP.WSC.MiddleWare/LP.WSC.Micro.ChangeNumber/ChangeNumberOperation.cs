using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.ChangeNumber;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.ChangeNumber
{
    public class ChangeNumberOperation : OperationBase
    {
        public booleanResult ChangeNumber(string oldnumber, string newnumber)
        {
            booleanResult result = new booleanResult();
            ChangeNumber changeNumberObj = new Micro.ChangeNumber.ChangeNumber();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {

                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                string Email = ClientContext.Instance["Email"];
                int code;
                result.Response.IsSuccess = changeNumberObj._ChangeNumber(oldnumber, newnumber, regId, Email, out code);
                if (result.Response.IsSuccess && code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (code == -9)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.OldNumberNotcommitted].Result;
                }
                else if (code == -8)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.NewNumberNotreserved].Result;
                }
                else if (code == -7)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.ChangeNumberFAILED].Result;
                }
                else if (code == -6)
                {
                    // result.Response = (new ValidationMsg())[ResponseCode.SavedCreditCardNotFound].Result;
                    result.Response.ErrorMessage = "Saved credit card not found.";
                    result.Response.Code = -7099;
                    result.Response.IsSuccess = true;
                    result.Response.SuccessMessage = "";
                }
                else if (code == -5)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.TheCreditCardHadBeenExpired].Result;
                }
                else if (code == -4)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                }
                else if (code == -10)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.CustomerNotAllowedToChangeNumber].Result;
                }
                else if (code == 19)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Spendlimitreached].Result;
                }
                else if (code == 15)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.INSUFFICIENTFUNDS].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;

                }

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public booleanResult MNPChangeNumber(string oldnumber, string externalNumber, int @operator, Signature signature)
        {
            booleanResult Response = new booleanResult();
            ChangeNumber changeNumberObj = new Micro.ChangeNumber.ChangeNumber();
            int code;

            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int RegId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                Response.Response.IsSuccess = changeNumberObj.MNPChangeNumber(oldnumber, externalNumber, @operator, @signature, RegId, out code);

                if (Response.Response.IsSuccess == true && code == 0)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (code == -2)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.failedChangeMNPCAS].Result;
                }
                else if (code == -3)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.youHavePendingMNPRequest].Result;
                }
                else if (code == -4)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.yourMNPRequestIsSubmitted].Result;
                }
                else if (code == -6)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.TheExternalNumberAlreadyReserved].Result;
                    return Response;
                }
                else if (code == -7)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidLengthForExternalNumber].Result;
                    return Response;
                }
                else if (code == -8)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.InvalidLengthForOldNumber].Result;
                    return Response;
                }
                else if (code == -9)
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.theOldNumberWasRequestedToMNP].Result;
                    return Response;
                }
                else
                {
                    Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                    return Response;
                }
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;

            }
            return Response;
        }

        public IsCustomerAllowedToChangeNumberResponse IsCustomerAllowedToChangeNumber(string MSISDN)
        {
            IsCustomerAllowedToChangeNumberResponse result = new IsCustomerAllowedToChangeNumberResponse();
            ChangeNumber changeNumberObj = new Micro.ChangeNumber.ChangeNumber();
            int code = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                string Email = ClientContext.Instance["Email"];
                result.IsCustomerAllowedToChangeNumber = changeNumberObj.IsCustomerAllowedToChangeNumber(MSISDN, regId, out code);
                if (code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

        public ChangeNumberOnlinePaymentResponse ChangeNumberOnlinePayment(string oldMSISDN, string newMSISDN, string CVV)
        {
            ChangeNumberOnlinePaymentResponse result = new ChangeNumberOnlinePaymentResponse();
            ChangeNumber changeNumberObj = new Micro.ChangeNumber.ChangeNumber();
            int code = 0;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                string Email = ClientContext.Instance["Email"];
                result = changeNumberObj.ChangeNumberOnlinePayment(oldMSISDN, newMSISDN, CVV, regId, Email, out code);
                if (code == 0)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
                }
                else if (code == -1)
                {
                    result.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                }
                else
                {
                    result.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                }

            }
            else
            {
                result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
            }
            return result;
        }

    }
}