using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.AccountStatement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace LP.WSC.Micro.AccountStatement
{
    public class AccountStatementOperation : OperationBase
    {
        public booleanResult SendAccountStatement(string date)
        {
            booleanResult Response = new booleanResult();
            string Email = string.Empty;
            int regId = -1;
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                Email = ClientContext.Instance["Email"].Trim();
                regId = Convert.ToInt32(ClientContext.Instance["RegId"].Trim());
            }
            else
            {
                Response.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return Response;
            }
            ResponseCode responseCode = new ResponseCode();
            AccountStatement accountStatement = new AccountStatement();
            accountStatement.SendAccountStatement(date, regId,out responseCode);
            Response.Response = (new ValidationMsg())[responseCode].Result;
            return Response;
        }
    }
}