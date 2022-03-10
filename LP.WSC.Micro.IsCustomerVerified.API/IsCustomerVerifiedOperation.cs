using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.IsCustomerVerified;

namespace LP.WSC.Micro.IsCustomerVerified.API
{
    public class IsCustomerVerifiedOperation : OperationBase
    {

        public CheckCustomerVerifiedResponse CheckCustomerVerified()
        {
            CheckCustomerVerifiedResponse Response = new CheckCustomerVerifiedResponse();
            string Email = string.Empty;
            int regId;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }

            IsCustomerVerified IsCustomerVerifiedObj = new IsCustomerVerified();
            string responseCode = string.Empty;
            bool response = IsCustomerVerifiedObj.CheckCustomerVerified(regId, out responseCode);
            if (response && responseCode == "0")
            {
                Response.IsCustomerVerified = true;
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == "1")
            {
                Response.Response = (new ValidationMsg())[ResponseCode.IdVerifiedIsExpired].Result;
                Response.IsCustomerVerified = false;
            }
            else
            {

                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            return Response;
        }
    }
}