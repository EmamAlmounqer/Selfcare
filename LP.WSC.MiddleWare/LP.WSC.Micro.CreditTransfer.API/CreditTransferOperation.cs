using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using System.Text.RegularExpressions;
using LP.WSC.DataAccess;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.CreditTransfer;

namespace LP.WSC.Micro.CreditTransfer.API
{
    public class CreditTransferOperation : OperationBase
    {


        internal VerificationResult Verification(decimal amount, string transferTo)
        {
            // RetryCreditTransfer response = new RetryCreditTransfer();
            VerificationResult verificationResult  = new VerificationResult();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                HttpClientContext.Add("ResponseCode", "9");
            }

            verificationResult.Response = (new ValidationMsg())[ResponseCode.Success].Result;

            return verificationResult;
        }



    }
}
    