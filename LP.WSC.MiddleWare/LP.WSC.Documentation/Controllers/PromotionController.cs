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
        /// <param name="promoCode">promotion code</param>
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

        // GET: Promotion
        /// <summary>
        /// To validate and reserve the promotion code
        /// </summary>
        /// <param name="promoCode">promotion code</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ValidateAndReservePromoCode_v2")]
        public Promotion_V2.ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode_v2(string promoCode, string idNumber, string sessionID, string loginId)
        {
            Promotion_V2.ValidateAndReservePromoCodeResponse ObjbooleanResult = null;
            using (Promotion_V2.SCPromotionV2Client client = new Promotion_V2.SCPromotionV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.ValidateAndReservePromoCode(promoCode, idNumber);
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// To validate the promotion code
        /// </summary>
        /// <param name="promoCode">promotion code</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ValidatePromoCode")]
        public Promotion_V2.ValidatePromoCode ValidatePromoCode(string promoCode, string sessionID, string loginId)
        {
            Promotion_V2.ValidatePromoCode ObjValidatePromoCode = null;
            using (Promotion_V2.SCPromotionV2Client client = new Promotion_V2.SCPromotionV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjValidatePromoCode = client.ValidatePromoCode(promoCode);
                }
            }
            return ObjValidatePromoCode;
        }

        /// <summary>
        /// To redeem promotion code
        /// </summary>
        /// <param name="promoCode">promotion code</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RedeemPromoCode")]
        public Promotion_V2.ValidatePromoCode RedeemPromoCode(string promoCode, string sessionID, string loginId)
        {
            Promotion_V2.ValidatePromoCode ObjValidatePromoCode = null;
            using (Promotion_V2.SCPromotionV2Client client = new Promotion_V2.SCPromotionV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjValidatePromoCode = client.RedeemPromoCode(promoCode);
                }
            }
            return ObjValidatePromoCode;
        }










        // GET: Promotion
        /// <summary>
        /// To validate and reserve the promotion code
        /// </summary>
        /// <param name="promoCode">promotion code</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ValidateAndReservePromoCode_v3")]
        public Promotion_V3.ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode_v3(string promoCode, string idNumber, string sessionID, string loginId)
        {
            Promotion_V3.ValidateAndReservePromoCodeResponse ObjbooleanResult = null;
            using (Promotion_V3.SCPromotionV2Client client = new Promotion_V3.SCPromotionV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjbooleanResult = client.ValidateAndReservePromoCode(promoCode, idNumber);
                }
            }
            return ObjbooleanResult;
        }

        /// <summary>
        /// To validate the promotion code
        /// </summary>
        /// <param name="promoCode">promotion code</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ValidatePromoCode_v3")]
        public Promotion_V3.ValidatePromoCode ValidatePromoCode_v3(string promoCode, string sessionID, string loginId)
        {
            Promotion_V3.ValidatePromoCode ObjValidatePromoCode = null;
            using (Promotion_V3.SCPromotionV2Client client = new Promotion_V3.SCPromotionV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjValidatePromoCode = client.ValidatePromoCode(promoCode);
                }
            }
            return ObjValidatePromoCode;
        }

        /// <summary>
        /// To redeem promotion code
        /// </summary>
        /// <param name="promoCode">promotion code</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("RedeemPromoCode_v3")]
        public Promotion_V3.ValidatePromoCode RedeemPromoCode_v3(string promoCode, string sessionID, string loginId)
        {

            Promotion_V3.ValidatePromoCode ObjValidatePromoCode = null;
            using (Promotion_V3.SCPromotionV2Client client = new Promotion_V3.SCPromotionV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjValidatePromoCode = client.RedeemPromoCode(promoCode);
                }
            }
            return ObjValidatePromoCode;
        }






    }
}