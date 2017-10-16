using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class PromotionController : ApiController
    {
        // GET: Promotion
        /// <summary>
        /// 
        /// </summary>
        /// <param name="promoCode">LP2017</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ValidateAndReservePromoCode_v1")]
        public Promotion_V1.ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode(string promoCode, string sessionID, string loginId)
        {
            Promotion_V1.ValidateAndReservePromoCodeResponse ObjbooleanResult = null;
            using (Promotion_V1.SCPromotionClient client = new Promotion_V1.SCPromotionClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.ValidateAndReservePromoCode(promoCode);
                }
            }
            return ObjbooleanResult;
        }
    }
}