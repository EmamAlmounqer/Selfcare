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
    public class TerminationController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: Termination
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("TerminationAccount_v1")]
        public Termination_V1.booleanResult TerminationAccount(string sessionID, string loginId, string DeviceID)
        {
            Termination_V1.booleanResult booleanResult = null;
            using (Termination_V1.SCTerminationClient client = new Termination_V1.SCTerminationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    booleanResult = client.TerminationAccount();
                }
            }
            return booleanResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="reason"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("TerminationReason_v1")]
        public Termination_V1.booleanResult TerminationReason(string email, string reason, string loginId, string sessionID=null)
        {
            Termination_V1.booleanResult booleanResult = null;
            using (Termination_V1.SCTerminationClient client = new Termination_V1.SCTerminationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    booleanResult = client.TerminationReason(email, reason);
                }
            }
            return booleanResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ScheduleAccountTermination_v1")]
        public Termination_V1.booleanResult ScheduleAccountTermination(string loginId, string sessionID = null)
        {
            Termination_V1.booleanResult booleanResult = null;
            using (Termination_V1.SCTerminationClient client = new Termination_V1.SCTerminationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    booleanResult = client.ScheduleAccountTermination();
                }
            }
            return booleanResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="loginId"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelTermination_v1")]
        public Termination_V1.booleanResult CancelTermination(string loginId, string sessionID = null)
        {
            Termination_V1.booleanResult booleanResult = null;
            using (Termination_V1.SCTerminationClient client = new Termination_V1.SCTerminationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    booleanResult = client.CancelTermination();
                }
            }
            return booleanResult;

        }
    }

}