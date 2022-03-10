using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.UpdateEmail;

namespace LP.WSC.Micro.UpdateEmail
{
    public class UpdateEmailOperation : OperationBase
    {
        public booleanResult UpdateEmailRequest(string newEmail)
        {
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            UpdateEmail UpdateEmailObj = new UpdateEmail();
            int responseCode = -1;
            responseCode = UpdateEmailObj.UpdateEmailRequest(newEmail);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode==1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNewEmailAlreadyExists].Result;
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidEmail].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }
        

        public booleanResult ConfirmUpdateEmail(string code,string oldEmail)
        {
            booleanResult Response = new booleanResult();
            UpdateEmail UpdateEmailObj = new UpdateEmail();
            int responseCode = -1;
            responseCode = UpdateEmailObj.ConfirmUpdateEmail(code,oldEmail);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode ==1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.YouMustRequestUpdateEmailFirst].Result;
            }
            else if (responseCode == 2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheVerifyCodeHasBeenExpired].Result;
            }
            else if (responseCode == 3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.InvalidCode].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }


        public booleanResult CancelEmailRequest(string newEmail)
        {

            booleanResult Response = new booleanResult();
            string Email = string.Empty;

            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            UpdateEmail UpdateEmailObj = new UpdateEmail();
            int responseCode = -2;
            Response.Response.IsSuccess = UpdateEmailObj.CancelEmailRequest(newEmail,out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.TheNewEmailNOtExistsORCancelled].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }
    }
}