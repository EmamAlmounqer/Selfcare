using System.ServiceModel;
using System.Web.Http;


namespace LP.WSC.Documentation.Controllers
{   /// <summary>
    /// 
    /// </summary>
    public class NPSController : ApiController
    {
        /// <summary>
        /// SubmitNPS
        /// </summary>
        /// <param name="rating">rating</param>
        /// <param name="comment">comment</param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        // GET: SubmitNPS
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SubmitNPS_v1")]
        public NPS_V1.SubmitNPSResult SubmitNPS(int rating, string comment, string sessionID, string loginId)
        {
            NPS_V1.SubmitNPSResult ObjSubmitNPSResult = null;
            using (NPS_V1.SCNPSClient client = new NPS_V1.SCNPSClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjSubmitNPSResult = client.SubmitNPS(rating, comment);
                }
            }
            return ObjSubmitNPSResult;
        }
    }
}