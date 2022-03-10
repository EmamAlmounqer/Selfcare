using System.Configuration;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.NBO.CommitReservationWithoutCheck;
using LP.WSC.Core.Utilites;

namespace LP.WSC.Micro.NBO.CommitReservationWithoutCheck
{
    public class CommitReservationOperation : OperationBase
    {
        private string COUNTRY_CODE = ConfigurationManager.AppSettings.Get("COUNTRY_CODE");
        public CommitResult commitReservationWithoutCheck(string bookingCode)
        {

            CommitResult commitResult = new CommitResult();
            NumberBooking numberBookingObj = new NumberBooking();
            RegexUtilities regexUtilities = new RegexUtilities();
            string RegId = ClientContext.Instance["RegId"];
            bool IsSocialLoginExpired =regexUtilities.IsSocialLoginExpired(RegId);
            if(IsSocialLoginExpired == false)
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return commitResult;
            }

            int responseCode = 0;
            string errorMsg = string.Empty;
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                commitResult.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return commitResult;
            }
            commitResult = numberBookingObj.commitReservationWithoutCheck(bookingCode, out responseCode);
            errorMsg = commitResult.Response.ErrorMessage;
             if (commitResult != null && responseCode == 1)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNoLongerAvailable].Result;
             else if (commitResult != null && responseCode == 2)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.ThisNumberIsNotReserved].Result;
             else if (commitResult != null && responseCode == 3)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.thisreservationalreadycommited].Result;
             else if (commitResult != null && responseCode == 4)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.WaitingPaymentIdentification].Result;
             else if (commitResult != null && responseCode == 5)
             {
                 commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentError].Result;
                 commitResult.Response.ErrorMessage = errorMsg;
             }
             else if (commitResult != null && responseCode == 6)
             {
                 commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentPending].Result;
                 commitResult.Response.ErrorMessage = errorMsg;
             }
             else if (commitResult != null && responseCode == 7)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.MaxBookedNumberNumbersLimitationsForEmail].Result;

             else if (commitResult != null && responseCode == 8)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.PaymentUnderProcessing].Result;
             else if (commitResult != null && responseCode == 9)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseenteralias].Result;
             else if (commitResult != null && responseCode == 10)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseenterpaymenttype].Result;
             else if (commitResult != null && responseCode == 11)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.Thisreservationalreadycommitedbutwaitingpayment].Result;
             else if (commitResult != null && responseCode == 12)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.Pleaseentercorrectpaymenttype].Result;
             else if (commitResult != null && responseCode == -1)
                 return commitResult;

              else if (commitResult != null && responseCode == 14)
                 commitResult.Response =(new ValidationMsg())[ResponseCode.EmailNotVerfiedAndPasswordNotSet].Result;


             else if (commitResult != null && responseCode == 15)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.youAlreadyHaveCommittedNumberToChange].Result;
             else if (commitResult != null && responseCode == 16)
                 commitResult.Response = (new ValidationMsg())[ResponseCode.youMustHaveActiveNumberToChangeIt].Result;
             else
                 commitResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;
             return commitResult;
        }

        //public booleanResult ConfirmCommitReservation(string orderId, string status)
        //{
        //    NumberBooking numberBookingObj = new NumberBooking();
        //    booleanResult Result = new booleanResult();
        //    string Email=string.Empty;
        //    if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
        //    {
        //        Email = ClientContext.Instance["Email"].Trim();
        //    }
        //    else
        //    {
        //            Result.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
        //            return Result;
        //    }

        //        bool response = false;

        //        response = numberBookingObj.ConfirmUIPayment(orderId, status);
        //        if (response)
        //            Result.Response = (new ValidationMsg())[ResponseCode.Success].Result;
        //        else
        //            Result.Response = (new ValidationMsg())[ResponseCode.Failure].Result;
        //    return Result;
        //}
    }
}