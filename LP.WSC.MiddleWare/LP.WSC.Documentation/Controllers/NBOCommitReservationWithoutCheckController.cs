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
    public class NBOCommitReservationWithoutCheckController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: NBOCommitReservationWithoutCheck
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bookingCode">Referance for reserve MSISDN</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        /// 
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("commitReservationWithoutCheck_v1")]
        public NBOCommitReservationWithoutCheck_V1.CommitResult commitReservationWithoutCheck(string bookingCode, string sessionID, string loginId)
        {
            NBOCommitReservationWithoutCheck_V1.CommitResult ObjLoginResponse = null;
            using (NBOCommitReservationWithoutCheck_V1.SCCommitReservationWithoutCheckClient  client = new NBOCommitReservationWithoutCheck_V1.SCCommitReservationWithoutCheckClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.commitReservationWithoutCheck(bookingCode);
                }
            }
            return ObjLoginResponse;
        }

       
    }
}