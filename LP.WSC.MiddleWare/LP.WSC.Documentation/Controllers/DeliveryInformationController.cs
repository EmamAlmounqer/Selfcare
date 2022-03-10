using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    public class DeliveryInformationController : ApiController
    {
        // GET: DeliveryInformation_v1
        /// <summary>
        /// 
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetDeliverSIMTripInformation_v1")]
        public DeliveryInformation_V1.GetDeliveryTripInformationResponse GetDeliverSIMTripInformation(string sessionID, string loginId, string deliverybookingID=null)
        {
            DeliveryInformation_V1.GetDeliveryTripInformationResponse ObjCommitResult = null;

            using (DeliveryInformation_V1.SCDeliveryInformationClient client = new DeliveryInformation_V1.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetDeliverSIMTripInformation(deliverybookingID);
                }
            }
            return ObjCommitResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetDeliverSIMTripTracking_v1")]
        public DeliveryInformation_V1.GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking(string deliverybookingID, string sessionID, string loginId)
        {
            DeliveryInformation_V1.GetDeliveryTripTrackingResponse ObjCommitResult = null;

            using (DeliveryInformation_V1.SCDeliveryInformationClient client = new DeliveryInformation_V1.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetDeliverSIMTripTracking(deliverybookingID);
                }
            }
            return ObjCommitResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetETAforDeliverSIMNow_v1")]
        public DeliveryInformation_V1.GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow(double longitude, double latitude, string sessionID, string loginId)
        {
            DeliveryInformation_V1.GetnearestdriverfordelivernowResponse ObjCommitResult = null;

            using (DeliveryInformation_V1.SCDeliveryInformationClient client = new DeliveryInformation_V1.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetETAforDeliverSIMNow(longitude, latitude);
                }
            }
            return ObjCommitResult;

        }


        // GET: DeliveryInformation_v2
        /// <summary>
        /// 
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetDeliverSIMTripInformation_v2")]
        public DeliveryInformation_V2.GetDeliveryTripInformationResponse GetDeliverSIMTripInformation_v2( string sessionID, string loginId, string deliverybookingID = null)
        {
            DeliveryInformation_V2.GetDeliveryTripInformationResponse ObjCommitResult = null;

            using (DeliveryInformation_V2.SCDeliveryInformationClient client = new DeliveryInformation_V2.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetDeliverSIMTripInformation(deliverybookingID);
                }
            }
            return ObjCommitResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetDeliverSIMTripTracking_v2")]
        public DeliveryInformation_V2.GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking_v2( string sessionID, string loginId, string deliverybookingID=null)
        {
            DeliveryInformation_V2.GetDeliveryTripTrackingResponse ObjCommitResult = null;

            using (DeliveryInformation_V2.SCDeliveryInformationClient client = new DeliveryInformation_V2.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetDeliverSIMTripTracking(deliverybookingID);
                }
            }
            return ObjCommitResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetETAforDeliverSIMNow_v2")]
        public DeliveryInformation_V2.GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow_v2(double longitude, double latitude, string sessionID, string loginId)
        {
            DeliveryInformation_V2.GetnearestdriverfordelivernowResponse ObjCommitResult = null;

            using (DeliveryInformation_V2.SCDeliveryInformationClient client = new DeliveryInformation_V2.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetETAforDeliverSIMNow(longitude, latitude);
                }
            }
            return ObjCommitResult;

        }


        // GET: DeliveryInformation_v3
        /// <summary>
        /// 
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetDeliverSIMTripInformation_v3")]
        public DeliveryInformation_V3.GetDeliveryTripInformationResponse GetDeliverSIMTripInformation_v3(string sessionID, string loginId, string deliverybookingID = null)
        {
            DeliveryInformation_V3.GetDeliveryTripInformationResponse ObjCommitResult = null;

            using (DeliveryInformation_V3.SCDeliveryInformationClient client = new DeliveryInformation_V3.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetDeliverSIMTripInformation(deliverybookingID);
                }
            }
            return ObjCommitResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="deliverybookingID"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetDeliverSIMTripTracking_v2")]
        public DeliveryInformation_V3.GetDeliveryTripTrackingResponse GetDeliverSIMTripTracking_v3(string sessionID, string loginId, string deliverybookingID = null)
        {
            DeliveryInformation_V3.GetDeliveryTripTrackingResponse ObjCommitResult = null;

            using (DeliveryInformation_V3.SCDeliveryInformationClient client = new DeliveryInformation_V3.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetDeliverSIMTripTracking(deliverybookingID);
                }
            }
            return ObjCommitResult;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="longitude"></param>
        /// <param name="latitude"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("GetETAforDeliverSIMNow_v2")]
        public DeliveryInformation_V3.GetnearestdriverfordelivernowResponse GetETAforDeliverSIMNow_v3(double longitude, double latitude, string sessionID, string loginId)
        {
            DeliveryInformation_V3.GetnearestdriverfordelivernowResponse ObjCommitResult = null;

            using (DeliveryInformation_V3.SCDeliveryInformationClient client = new DeliveryInformation_V3.SCDeliveryInformationClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.GetETAforDeliverSIMNow(longitude, latitude);
                }
            }
            return ObjCommitResult;

        }

    }
}