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
    public class NBOGetNumbersController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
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
    }

}