using LP.WSC.Documentation.ChangeNumber_V1;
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
    public class ChangeNumberController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {/// <summary>
     /// 
     /// </summary>
     /// <param name="oldnumber"></param>
     /// <param name="newnumber"></param>
     /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
     /// <param name="loginId">header data: Login Id (need to be generated first)</param>
     /// <returns></returns>
        // GET: ChangeNumber
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ChangeNumber_v1")]

        public ChangeNumber_V1.booleanResult ChangeNumber(string oldnumber,string newnumber, string sessionID, string loginId)
        {
            ChangeNumber_V1.booleanResult ObjCheckEmailResponse = null;
            using (ChangeNumber_V1.ChangeNumberClient client = new ChangeNumber_V1.ChangeNumberClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.ChangeNumber(oldnumber,newnumber);
                }
            }
            return ObjCheckEmailResponse;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="oldnumber"></param>
        /// <param name="externalNumber"></param>
        /// <param name="operator"></param>
        /// <param name="Signature"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("MNPChangeNumber_v1")]

        public ChangeNumber_V1.booleanResult MNPChangeNumber(string oldnumber, string externalNumber, int @operator, Signature Signature, string sessionID, string loginId)
        {
            ChangeNumber_V1.booleanResult ObjCheckEmailResponse = null;
            using (ChangeNumber_V1.ChangeNumberClient client = new ChangeNumber_V1.ChangeNumberClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCheckEmailResponse = client.MNPChangeNumber(oldnumber,externalNumber,@operator,Signature );
                }
            }
            return ObjCheckEmailResponse;
        }
    }
}