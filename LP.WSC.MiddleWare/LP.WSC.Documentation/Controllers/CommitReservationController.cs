using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;

namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class CommitReservationController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {

        /// <summary>
        /// Commit Reserve the available  number with payment details. The payment details are required with first reservation where the subscription fees are deducted. For the following number comitments, there payment details are not required.
        /// </summary>
        /// <param name="bookingCode">Referance for reserve MSISDN</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>

        [HttpGet]
        [System.Web.Http.Route("commitReservation_v1")]

        public NBOCommitReservation_V1.CommitResult commitReservation(string bookingCode, string sessionID, string loginId)
        {
            NBOCommitReservation_V1.CommitResult ObjCommitResult = null;
            using (NBOCommitReservation_V1.SCCommitReservationClient client = new NBOCommitReservation_V1.SCCommitReservationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.commitReservation(bookingCode);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bookingCode"></param>
        /// <param name="externalNumber"></param>
        /// <param name="Operator"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [HttpGet]
        [System.Web.Http.Route("commitReservationForMNP_v1")]

        public NBOCommitReservation_V1.CommitResult commitReservationForMNP(string bookingCode,string externalNumber,int Operator, string sessionID, string loginId)
        {
            NBOCommitReservation_V1.CommitResult ObjCommitResult = null;
            using (NBOCommitReservation_V1.SCCommitReservationClient client = new NBOCommitReservation_V1.SCCommitReservationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.commitReservationForMNP(bookingCode,externalNumber,Operator);
                }
            }
            return ObjCommitResult;
        }
    }
}