using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.LastSuccessVideoVerification;

namespace LP.WSC.Micro.LastSuccessVideoVerification
{
    public class LastSuccessVideoVerificationOperation : OperationBase
    {
        public LastSuccessVideoVerificationResponse GetLastSuccessVideoVerification()
        {
            LastSuccessVideoVerificationResponse Response = new LastSuccessVideoVerificationResponse();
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

            LastSuccessVideoVerification LastSuccessVideoVerificationObj = new LastSuccessVideoVerification();
            int responseCode = -1;
            Response = LastSuccessVideoVerificationObj.GetLastSuccessVideoVerification(Convert.ToInt32(ClientContext.Instance["RegId"]),out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
            }
            return Response;
        }

    }
}