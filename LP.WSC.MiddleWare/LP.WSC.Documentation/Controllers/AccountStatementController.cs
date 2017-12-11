using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{   /// <summary>
    /// 
    /// </summary>
    public class AccountStatementController : ApiController
    {
        /// <summary>
        /// To send account statement
        /// </summary>
        /// <param name="date">date of statement</param>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        // GET: SendAccountStatement
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SendAccountStatement_v1")]
        public AccountStatement_V1.booleanResult SendAccountStatement(string date, string loginId, string sessionID)
        {
            AccountStatement_V1.booleanResult ObjbooleanResult = null;
            using (AccountStatement_V1.AccountStatementClient client = new AccountStatement_V1.AccountStatementClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.SendAccountStatement(date);
                }
            }
            return ObjbooleanResult;
        }

    }
}