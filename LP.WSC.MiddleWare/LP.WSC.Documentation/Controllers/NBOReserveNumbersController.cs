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
    public class NBOReserveNumbersController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    { /// <summary> 
      ///Reserve the available  number
      /// </summary>
      /// <param name="MSISDN">phone number </param>
      /// <param name="lang"> language</param>
      /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
      /// <param name="loginId">header data: Login Id (need to be generated first)</param>
      /// <returns></returns>
      /// 
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("Reservation_v1")]
        public NBOReserveNumbers_V1.ReservationResponse Reservation(string MSISDN, string sessionID, string loginId, string lang = null)
        {
            NBOReserveNumbers_V1.ReservationResponse ObjLoginResponse = null;

            using (NBOReserveNumbers_V1.SCReserveNumbersClient client = new NBOReserveNumbers_V1.SCReserveNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.Reservation(MSISDN, lang);
                }
            }
            return ObjLoginResponse;
        }

       
        /// <summary> 
        ///Reserve the available  number
        /// </summary>
        /// <param name="MSISDN">phone number </param>
        /// <param name="lang"> language</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        ///  <param name="DeviceID">unique device ID number</param>
        /// <returns></returns>
        /// 
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("Reservation_v2")]
        public NBOReserveNumbers_V2.ReservationResponse Reservation_v2(string MSISDN, string loginId, string lang = null, string DeviceID = null, string sessionID = null)
        {
            NBOReserveNumbers_V2.ReservationResponse ObjLoginResponse = null;

            using (NBOReserveNumbers_V2.SCReserveNumbersV2Client client = new NBOReserveNumbers_V2.SCReserveNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjLoginResponse = client.Reservation(MSISDN, lang);
                }
            }
            return ObjLoginResponse;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="externalNumber"></param>
        /// <param name="sessionID"></param>
        /// <param name="DeviceID"></param>
        /// <param name="loginId"></param>
        /// <param name="lang"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ReserveRandomForMNP_v2")]
        public NBOReserveNumbers_V2.ReservationRandomResponse ReserveRandomForMNP_v2(string externalNumber,int operatorId, string loginId, string lang = null, string DeviceID = null, string sessionID=null)
        {
            NBOReserveNumbers_V2.ReservationRandomResponse ObjLoginResponse = null;

            using (NBOReserveNumbers_V2.SCReserveNumbersV2Client client = new NBOReserveNumbers_V2.SCReserveNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId,DeviceID);
                    ObjLoginResponse = client.ReserveRandomForMNP(externalNumber,operatorId, lang);
                }
            }
            return ObjLoginResponse;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="externalNumber"></param>
        /// <param name="operatorId"></param>
        /// <param name="loginId"></param>
        /// <param name="lang"></param>
        /// <param name="DeviceID"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ReservRandomNumber_v2")]
        public NBOReserveNumbers_V2.ReservationResponse ReservRandomNumber_V2(string loginId, string DeviceID = null, string sessionID = null)
        {
            NBOReserveNumbers_V2.ReservationResponse ObjResponse = null;

            using (NBOReserveNumbers_V2.SCReserveNumbersV2Client client = new NBOReserveNumbers_V2.SCReserveNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjResponse = client.ReservRandomNumber();
                }
            }
            return ObjResponse;

        }
    }
}