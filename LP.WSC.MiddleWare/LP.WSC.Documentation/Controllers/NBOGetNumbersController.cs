using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    public class GetNumbersController : ApiController
    {
        /// <summary>
        /// Search for specific or close number
        /// </summary>
        /// <param name="searchPattern">part of number you are looking for </param>
        /// <param name="MNCCode"> country code : (971597) </param>
        /// <param name="pageSize">pageSize(Count of Available Numbers to return)</param>       
        /// <param name="pageNumber">pageNumber (index of page) </param>
        /// <param name="containClosetNumbers">not used</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        // GET: NBOGetNumbers
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SearchNumber_v1")]
        public NBOGetNumbers_V1.SearchNumbersResponse SearchNumber(string searchPattern, string MNCCode, int pageSize, int pageNumber, bool containClosetNumbers , string loginId, string sessionID=null)
        {
            NBOGetNumbers_V1.SearchNumbersResponse ObjLoginResponse = null;

            using (NBOGetNumbers_V1.SCNBOGetNumbersClient client = new NBOGetNumbers_V1.SCNBOGetNumbersClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjLoginResponse = client.SearchNumber(searchPattern,MNCCode,pageSize,pageSize,containClosetNumbers);
                }
            }
            return ObjLoginResponse;
        }

        /// <summary>
        /// Search for specific or close number
        /// </summary>
        /// <param name="searchPattern">part of number you are looking for </param>
        /// <param name="MNCCode"> country code : (971597) </param>
        /// <param name="pageSize">pageSize(Count of Available Numbers to return)</param>       
        /// <param name="pageNumber">pageNumber (index of page) </param>
        /// <param name="containClosetNumbers">not used</param>
        /// <param name="vanityLevelIDs">vanity level Ids</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>

        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SearchNumber_v2")]
        public GetNumbers_V2.SearchNumbersWithVanityLevelResponse SearchNumber_v2(string searchPattern, string MNCCode, int pageSize, int pageNumber, string vanityLevelIDs, bool containClosetNumbers, string loginId, string sessionID = null)
        {
            GetNumbers_V2.SearchNumbersWithVanityLevelResponse objSearchNumbersWithVanityLevelResponse = null;

            using (GetNumbers_V2.SCNBOGetNumbersV2Client client = new GetNumbers_V2.SCNBOGetNumbersV2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    objSearchNumbersWithVanityLevelResponse = client.SearchNumber(searchPattern, MNCCode, pageSize, pageSize, vanityLevelIDs, containClosetNumbers);
                }
            }
            return objSearchNumbersWithVanityLevelResponse;
        }

    }

}