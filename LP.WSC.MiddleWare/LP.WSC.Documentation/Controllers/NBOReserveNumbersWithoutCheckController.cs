using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{/// <summary>
/// 
/// </summary>
    public class NBOReserveNumbersWithoutCheckController : ApiController
    {
        // GET: ReserveNumbersWithoutCheck
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ReservationWithoutCheck_v1")]
        public NBOReserveNumbersWithoutLimitation_V1.ReservationResponse ReservationWithoutCheck(string MSISDN, string sessionID, string loginId)
        {
            NBOReserveNumbersWithoutLimitation_V1.ReservationResponse ObjLoginResponse = null;

            using (NBOReserveNumbersWithoutLimitation_V1.SCReserveNumbersWithoutCheckClient client = new NBOReserveNumbersWithoutLimitation_V1.SCReserveNumbersWithoutCheckClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.ReservationWithoutCheck(MSISDN);
                }
            }
            return ObjLoginResponse;
        }
    }
}