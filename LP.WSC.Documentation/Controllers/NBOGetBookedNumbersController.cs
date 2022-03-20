using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;


namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class NBOGetBookedNumbersController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        ///Get user commited numbers.
        /// </summary>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: NBOCancelReservation
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetUserCommitedBookingNumbers_v1")]
        public NBOGetBookedNumbers_V1.CommitedBookingNumbersResponse GetUserCommitedBookingNumbers(string sessionID, string loginId)
        {
            NBOGetBookedNumbers_V1.CommitedBookingNumbersResponse ObjLoginResponse = null;
            using (NBOGetBookedNumbers_V1.SCGetBookedNumbersClient client = new NBOGetBookedNumbers_V1.SCGetBookedNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetUserCommitedBookingNumbers();
                }
            }
            return ObjLoginResponse;
        }


        /// <summary>
        ///  Get user initial booked numbers. 
        /// </summary>
        /// <param name="sessionID">Session Id (need to be generated first)</param>
        /// <param name="loginId">Login Id (need to be generated first)</param>
        /// <returns></returns>

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetUserInitialBookingNumbers_v1")]
        public NBOGetBookedNumbers_V1.InitialBookingNumbersResponse GetUserInitialBookingNumbers(string sessionID, string loginId)
        {
            NBOGetBookedNumbers_V1.InitialBookingNumbersResponse ObjLoginResponse = null;
            using (NBOGetBookedNumbers_V1.SCGetBookedNumbersClient client = new NBOGetBookedNumbers_V1.SCGetBookedNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetUserInitialBookingNumbers();
                }
            }
            return ObjLoginResponse;
        }


        /// <summary>
        ///  Get user initial booked numbers. 
        /// </summary>
        /// <param name="sessionID">Session Id (need to be generated first)</param>
        /// <param name="loginId">Login Id (need to be generated first)</param>
        ///  <param name="DeviceID">unique device ID number</param>
        /// <returns></returns>

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetUserInitialBookingNumbers_v2")]
        public NBOGetBookedNumbers_V2.InitialBookingNumbersResponse GetUserInitialBookingNumbers_v2(string loginId,string DeviceID=null, string sessionID=null)
        {
            NBOGetBookedNumbers_V2.InitialBookingNumbersResponse ObjLoginResponse = null;
            using (NBOGetBookedNumbers_V2.SCGetBookedNumbersV2Client client = new NBOGetBookedNumbers_V2.SCGetBookedNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId,DeviceID);
                    ObjLoginResponse = client.GetUserInitialBookingNumbers();
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// Is user commited numbers.
        /// </summary>
        /// <param name="sessionID">Session Id (need to be generated first)</param>
        /// <param name="loginId">Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("IsUserCommitedBookingNumbers_v1")]
        public NBOGetBookedNumbers_V1.IsUserCommitedBookingNumbers IsUserCommitedBookingNumbers(string sessionID, string loginId)
        {
            NBOGetBookedNumbers_V1.IsUserCommitedBookingNumbers ObjLoginResponse = null;
            using (NBOGetBookedNumbers_V1.SCGetBookedNumbersClient client = new NBOGetBookedNumbers_V1.SCGetBookedNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.IsUserCommitedBookingNumbers();
                }
            }
            return ObjLoginResponse;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetRandomNumberForMNP_v2")]
        public NBOGetBookedNumbers_V2.GetRandomNumberDetailsResponse GetRandomNumberForMNP_v2(string sessionID, string loginId)
        {
            NBOGetBookedNumbers_V2.GetRandomNumberDetailsResponse ObjLoginResponse = null;
            using (NBOGetBookedNumbers_V2.SCGetBookedNumbersV2Client client = new NBOGetBookedNumbers_V2.SCGetBookedNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetRandomNumberForMNP();
                }
            }
            return ObjLoginResponse;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetMyNumbers")]
        public NBOGetBookedNumbers_V2.GetMyNumbersResponse GetMyNumbers(string sessionID, string loginId, string reservationTypes)
        {
            NBOGetBookedNumbers_V2.GetMyNumbersResponse ObjLoginResponse = null;
            using (NBOGetBookedNumbers_V2.SCGetBookedNumbersV2Client client = new NBOGetBookedNumbers_V2.SCGetBookedNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetMyNumbers(reservationTypes);
                }
            }
            return ObjLoginResponse;
        }
    }

}