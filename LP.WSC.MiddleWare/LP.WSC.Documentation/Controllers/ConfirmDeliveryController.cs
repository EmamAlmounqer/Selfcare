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
    public class ConfirmDeliveryController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: ConfirmDelivery_v1
        /// <summary>
        /// 
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="reason"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmDeliverSIMNowCancellation_v1")]
        public ConfirmDelivery_V1.ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation(string deliverybookingID,string reason, string sessionID, string loginId)
        {
            ConfirmDelivery_V1.ConfirmdelivernowcancellationResponse ObjCommitResult = null;
            using (ConfirmDelivery_V1.SCConfirmDeliveryClient client = new ConfirmDelivery_V1.SCConfirmDeliveryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.ConfirmDeliverSIMNowCancellation(deliverybookingID,reason);
                }
            }
            return ObjCommitResult;

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="navigationInstruction"></param>
        /// <param name="mobileNumber"></param>
        /// <param name="customerName"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmDeliverSIMNow_v1")]
        public ConfirmDelivery_V1.ConfirmDeliveryResponse ConfirmDeliverSIMNow(double longitude,double latitude, string navigationInstruction, string  mobileNumber,string customerName, string sessionID, string loginId)
        {
            ConfirmDelivery_V1.ConfirmDeliveryResponse ObjCommitResult = null;
            using (ConfirmDelivery_V1.SCConfirmDeliveryClient client = new ConfirmDelivery_V1.SCConfirmDeliveryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.ConfirmDeliverSIMNow(longitude,latitude,navigationInstruction,mobileNumber,customerName);
                }
            }
            return ObjCommitResult;

        }



        // GET: ConfirmDelivery_v1
        /// <summary>
        /// This API to confirm delivery (this API call production environment)
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="reason"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmDeliverSIMNowCancellation_v2")]
        public ConfirmDelivery_V2.ConfirmdelivernowcancellationResponse ConfirmDeliverSIMNowCancellation_v2(string reason, string sessionID, string loginId, string deliverybookingID = null)
        {
            ConfirmDelivery_V2.ConfirmdelivernowcancellationResponse ObjCommitResult = null;
            using (ConfirmDelivery_V2.SCConfirmDeliveryClient client = new ConfirmDelivery_V2.SCConfirmDeliveryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.ConfirmDeliverSIMNowCancellation(deliverybookingID, reason);
                }
            }
            return ObjCommitResult;

        }


        /// <summary>
        /// This API To cancel confirm delivery (this API call production environment)
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="navigationInstruction"></param>
        /// <param name="mobileNumber"></param>
        /// <param name="customerName"></param>
        /// <param name="operation"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("ConfirmDeliverSIMNow_v2")]
        public ConfirmDelivery_V2.ConfirmDeliveryResponse ConfirmDeliverSIMNow_v2(double longitude, double latitude, string navigationInstruction, string mobileNumber, string customerName,int operation, string sessionID, string loginId)
        {
            ConfirmDelivery_V2.ConfirmDeliveryResponse ObjCommitResult = null;
            using (ConfirmDelivery_V2.SCConfirmDeliveryClient client = new ConfirmDelivery_V2.SCConfirmDeliveryClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.ConfirmDeliverSIMNow(longitude, latitude, navigationInstruction, mobileNumber, customerName,operation);
                }
            }
            return ObjCommitResult;

        }
    }
}