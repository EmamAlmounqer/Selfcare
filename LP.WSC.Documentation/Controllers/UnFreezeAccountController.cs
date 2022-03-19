using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class UnFreezeAccountController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {/// <summary>
     /// 
     /// </summary>
     /// <param name="MSISDN"></param>
     /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
     /// <param name="loginId">header data: Login Id (need to be generated first)</param>
     /// <returns></returns>
        // GET: UnFreezeAccount
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("UnFreezeMyAccount_v1")]
        public UnFreezeAccount_V1.UnFreezeAccountResponse UnFreezeMyAccount(string MSISDN, string sessionID, string loginId)
        {
            UnFreezeAccount_V1.UnFreezeAccountResponse ObjCommitResult = null;
            using (UnFreezeAccount_V1.UnFreezeAccountClient client = new UnFreezeAccount_V1.UnFreezeAccountClient())

            using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
            {
                Utility.SetWSCRequestHeader(sessionID, loginId);
                ObjCommitResult = client.UnFreezeMyAccount(MSISDN);
            }
            return ObjCommitResult;
        }

    }
}
