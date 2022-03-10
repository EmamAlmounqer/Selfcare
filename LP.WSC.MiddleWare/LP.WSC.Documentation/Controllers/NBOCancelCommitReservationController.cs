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
    public class NBOCancelCommitReservationController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// This method to Cancel Commited number  
        /// </summary>
        /// <param name="bookingCode">Referance for reserve MSISDN</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelCommitReservation_v1")]
        public NBOCancelCommitReservation_V1.booleanResult CancelCommitReservation(string bookingCode, string sessionID, string loginId)
        {
            NBOCancelCommitReservation_V1.booleanResult ObjLoginResponse = null;
            using (NBOCancelCommitReservation_V1.SCCancelCommitReservationClient client = new NBOCancelCommitReservation_V1.SCCancelCommitReservationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.CancelCommitReservation(bookingCode);
                }
            }
            return ObjLoginResponse;
        }


        /// <summary>
        /// This method to Cancel Commited number  
        /// </summary>
        /// <param name="bookingCode">Referance for reserve MSISDN</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelCommitReservation_v2")]
        public NBOCancelCommitReservation_V2.booleanResult CancelCommitReservation_V2(string bookingCode, string sessionID, string loginId)
        {
            NBOCancelCommitReservation_V2.booleanResult ObjLoginResponse = null;
            using (NBOCancelCommitReservation_V2.SCCancelCommitReservationV2Client client = new NBOCancelCommitReservation_V2.SCCancelCommitReservationV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.CancelCommitReservation(bookingCode);
                }
            }
            return ObjLoginResponse;
        }
    }
}