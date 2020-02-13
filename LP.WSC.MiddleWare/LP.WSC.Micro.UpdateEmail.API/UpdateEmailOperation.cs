using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.UpdateEmail;

namespace LP.WSC.Micro.UpdateEmail.API
{
    public class UpdateEmailOperation : OperationBase
    {
        public booleanResult UpdateEmailRequest(string newEmail)
        {
            booleanResult Response = new booleanResult();
            string Email = null;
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
            var responseCode = new ResponseCode();
            bool result = UpdateEmailObj.UpdateEmailRequest(newEmail, Email, out responseCode);
            Response.Response = (new ValidationMsg())[responseCode].Result;
            return Response;
        }

        public booleanResult ConfirmUpdateEmail(string code/*, string newEmail*/)
        {
            booleanResult Response = new booleanResult();
            string Email = null;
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
            var responseCode = new ResponseCode();
            bool result = UpdateEmailObj.ConfirmUpdateEmail(code, Email/*, newEmail*/, out responseCode);
            Response.Response = (new ValidationMsg())[responseCode].Result;
            return Response;
        }

        public booleanResult Update(string newEmail, string password)
        {
            booleanResult Response = new booleanResult();
            string CurrentEmail = null;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                CurrentEmail = ClientContext.Instance["Email"].Trim();
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            UpdateEmail UpdateEmailObj = new UpdateEmail();
            var responseCode = new ResponseCode();
            bool result = UpdateEmailObj.Update(newEmail, CurrentEmail, password,out responseCode);
            Response.Response = (new ValidationMsg())[responseCode].Result;
            return Response;
        }
    }
}