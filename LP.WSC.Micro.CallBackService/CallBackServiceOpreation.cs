using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.CallBackService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace LP.WSC.Micro.CallBackService
{
    public class CallBackServiceOpreation
    {
        public booleanResult TerminationAccount(string email)
        {
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            CallBackService ExternalApisObj = new CallBackService();
            int responseCode = -1;
            bool result = ExternalApisObj.TerminationAccount(email, out responseCode);
            if (responseCode == 0)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.Success].Result;
            }
            else if (responseCode == -1)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.YourEmailAlreadyTerminated].Result;
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService","Email:"+ email + Response.Response.ErrorMessage, Response.Response);
            }
            else if (responseCode == -2)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.PhoneNumberNotFound].Result;
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "Email:" + email + Response.Response.ErrorMessage, Response.Response);
            }
            else if (responseCode == -3)
            {
                Response.Response = (new ValidationMsg())[ResponseCode.ScheduledTerminationCanceled].Result;
                LP.WSC.Core.Logs.Logs.ESBErrorLogs("TerminationAccount-CallBackService", "Email:" + email + Response.Response.ErrorMessage, Response.Response);
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                
            }
            return Response;
        }
    }
}