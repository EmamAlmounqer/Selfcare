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
using LP.WSC.Micro.NBO.CommitReservation.API;

namespace LP.WSC.Micro.RegisterCCWVerify.V3.API
{
    public class RegisterCCWVerifyOperation : OperationBase
    {


        public ConfirmRegisterCreditCardWithVerificationResult ConfirmRegistrationAndCommitNumber(string orderId, string status, string bookingCode)
        {
            string Email = string.Empty;
            int responseCode = -1;
            string paidNumber = null;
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
            response = RegisterCCWVerifyObj.ConfirmUIPaymentAsync(orderId, status, Convert.ToInt32(ClientContext.Instance["RegId"]), out responseCode, out paidNumber);

            Result.result = response;
            if (responseCode == 0)
            {
                NumberBooking CommitNumber = new NumberBooking();
                CommitNumber.commitReservation(bookingCode, paidNumber, out responseCode);
                if (responseCode == 2)
                    Result.Response = (new ValidationMsg())[ResponseCode.InvalidMSISDN].Result;
                else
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

    }
}