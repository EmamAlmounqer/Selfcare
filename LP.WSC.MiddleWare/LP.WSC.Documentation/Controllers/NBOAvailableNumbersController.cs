using System.ServiceModel;
using System.Web.Http;

namespace LP.WSC.Documentation.Controllers
{
    public class AvailableNumbersController : ApiController
    {
        /// <summary>
        /// Get default available numbers
        /// </summary>
        /// <param name="pageSize">pageSize(Count of Available Numbers to return)</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: NBOAvailableNumbers
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("AvailableNumbers_v1")]
        public NBOAvailableNumbers_V1.AvailableNumbersResponse AvailableNumbers_v1(int pageSize, string loginId, string sessionID = null)
        {
            NBOAvailableNumbers_V1.AvailableNumbersResponse ObjLoginResponse = null;
            using (NBOAvailableNumbers_V1.SCAvailableNumbersClient client = new NBOAvailableNumbers_V1.SCAvailableNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetAvailableNumbers(pageSize);
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// Get available numbers by vanity level
        /// </summary>
        /// <param name="pageSize">pageSize(Count of Available Numbers to return)</param>
        /// <param name="vanityLevelIDs">vanity level Id</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("AvailableNumbers_v2")]
        public AvailableNumbers_V2.AvailableNumbersWithVanityLevelResponse AvailableNumbers_v2(int pageSize, string vanityLevelIDs, string loginId, string sessionID = null)
        {
            AvailableNumbers_V2.AvailableNumbersWithVanityLevelResponse ObjLoginResponse = null;
            using (AvailableNumbers_V2.SCAvailableNumbersV2Client client = new AvailableNumbers_V2.SCAvailableNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.GetAvailableNumbers(pageSize, vanityLevelIDs);
                }
            }
            return ObjLoginResponse;
        }
    }
}