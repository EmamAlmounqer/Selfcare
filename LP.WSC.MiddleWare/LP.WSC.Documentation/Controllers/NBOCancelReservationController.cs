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
    public class NBOCancelReservationController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        /// <summary>
        /// Cancel reservation for the reserved MSISDN
        /// </summary>
        /// <param name="MSISDN">phone number </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: NBOCancelReservation
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelReservation_v1")]

        public NBOCancelReservation_V1.booleanResult CancelReservation(string MSISDN, string sessionID, string loginId)
        {
            NBOCancelReservation_V1.booleanResult ObjLoginResponse = null;
            using (NBOCancelReservation_V1.SCCancelReservationClient client = new NBOCancelReservation_V1.SCCancelReservationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.CancelReservation(MSISDN);
                }
            }
            return ObjLoginResponse;
        }



        /// <summary>
        /// Cancel reservation for the reserved MSISDN
        /// </summary>
        /// <param name="MSISDN">phone number </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        ///  <param name="DeviceID">unique device ID number</param>

        /// <returns></returns>
        // GET: NBOCancelReservation
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelReservation_v2")]

        public NBOCancelReservation_V2.booleanResult CancelReservation_v2(string MSISDN, string loginId,string DeviceID = null, string sessionID=null)
        {
            NBOCancelReservation_V2.booleanResult ObjLoginResponse = null;
            using (NBOCancelReservation_V2.SCCancelReservationClient client = new NBOCancelReservation_V2.SCCancelReservationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjLoginResponse = client.CancelReservation(MSISDN);
                }
            }
            return ObjLoginResponse;
        }


   /// <summary>
        /// Cancel reservation for the reserved MSISDN
        /// </summary>
        /// <param name="MSISDN">phone number </param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        ///  <param name="DeviceID">unique device ID number</param>

        /// <returns></returns>
        // GET: NBOCancelReservation
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CancelReservation_v3")]

        public NBOCancelReservation_V3.booleanResult CancelReservation_v3(string MSISDN, string loginId,string DeviceID = null, string sessionID=null)
        {
            NBOCancelReservation_V3.booleanResult ObjLoginResponse = null;
            using (NBOCancelReservation_V3.SCCancelReservationV3Client client = new NBOCancelReservation_V3.SCCancelReservationV3Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjLoginResponse = client.CancelReservation(MSISDN);
                }
            }
            return ObjLoginResponse;
        }
    }

}