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
    public class SaveSelectedPlansController : ApiController
    {
        // GET: SaveSelectedPlans_v1
        /// <summary>
        /// This method to save Plans that user Selected.
        /// </summary>
        ///<param name="DeviceID"></param>
        /// <param name="selectedSubscriptionTypeIDs">the IDs of services that user selected</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SaveSelectedPlans_v1")]
        public SaveSelectedPlans_V1.SaveSelectedPlanResponse SaveSelectedPlans(string selectedSubscriptionTypeIDs,string loginId, string DeviceID = null, string sessionID = null)
        {
            SaveSelectedPlans_V1.SaveSelectedPlanResponse ObjCommitResult = null;
            using (SaveSelectedPlans_V1.SCSaveSelectedPlansClient client = new SaveSelectedPlans_V1.SCSaveSelectedPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId,DeviceID);
                    ObjCommitResult = client.SaveSelectedPlans(selectedSubscriptionTypeIDs);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="DeviceID"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.Route("GetSavedPlans_v1")]
        [System.Web.Http.HttpGet]
        public SaveSelectedPlans_V1.SavedPlanResponse GetSavedPlans(string loginId, string DeviceID = null, string sessionID = null)
        {
            SaveSelectedPlans_V1.SavedPlanResponse ObjCommitResult = null;
            using (SaveSelectedPlans_V1.SCSaveSelectedPlansClient client = new SaveSelectedPlans_V1.SCSaveSelectedPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjCommitResult = client.GetSavedPlans();
                }
            }
            return ObjCommitResult;
        }





        // GET: SaveSelectedPlans_v1
        /// <summary>
        /// This method to save Plans that user Selected.
        /// </summary>
        ///<param name="DeviceID"></param>
        /// <param name="selectedSubscriptionTypeIDs">the IDs of services that user selected</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SaveSelectedPlans_v3")]
        public SaveSelectedPlans_V3.SaveSelectedPlanResponse SaveSelectedPlans_V3(string selectedSubscriptionTypeIDs, string loginId, string DeviceID = null, string sessionID = null)
        {
            SaveSelectedPlans_V3.SaveSelectedPlanResponse ObjCommitResult = null;
            using (SaveSelectedPlans_V3.SCSaveSelectedPlansClient client = new SaveSelectedPlans_V3.SCSaveSelectedPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjCommitResult = client.SaveSelectedPlans(selectedSubscriptionTypeIDs);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="DeviceID"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.Route("GetSavedPlans_v3")]
        [System.Web.Http.HttpGet]
        public SaveSelectedPlans_V3.SavedPlanResponse GetSavedPlans_V3(string loginId, string DeviceID = null, string sessionID = null)
        {
            SaveSelectedPlans_V3.SavedPlanResponse ObjCommitResult = null;
            using (SaveSelectedPlans_V3.SCSaveSelectedPlansClient client = new SaveSelectedPlans_V3.SCSaveSelectedPlansClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjCommitResult = client.GetSavedPlans();
                }
            }
            return ObjCommitResult;
        }
    }
}