using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{   /// <summary>
    /// 
    /// </summary>
    public class FAQController : ApiController
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="email"></param>
        /// <param name="description"></param>
        /// <param name="code"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <param name="DeviceID"></param>
        /// <returns></returns>
        // GET: FAQ
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CreateTroubleTicket_v1")]
        public FAQ_V1.CreateTroubleTicketResult CreateTroubleTicket( string description,string code, string loginId,string DeviceID ,string email=null, string sessionID=null)
        {
            FAQ_V1.CreateTroubleTicketResult ObjCreateTroubleTicketResult = null;
            using (FAQ_V1.SCFAQClient client = new FAQ_V1.SCFAQClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjCreateTroubleTicketResult = client.CreateTroubleTicket(email, description,code);
                }
            }
            return ObjCreateTroubleTicketResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="description"></param>
        /// <param name="code"></param>
        /// <param name="appversion"></param>
        /// <param name="devicemodel"></param>
        /// <param name="deviceosversion"></param>
        /// <param name="loginId"></param>
        /// <param name="DeviceID"></param>
        /// <param name="email"></param>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("CreateTroubleTicket_v2")]
        public FAQ_V2.CreateTroubleTicketResult CreateTroubleTicketv2(string description, string code, string loginId, string DeviceID, string appversion=null, string devicemodel=null, string deviceosversion=null, string email = null, string sessionID = null)
        {
            FAQ_V2.CreateTroubleTicketResult ObjCreateTroubleTicketResult = null;
            using (FAQ_V2.SCFAQ_V2Client client = new FAQ_V2.SCFAQ_V2Client())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId, DeviceID);
                    ObjCreateTroubleTicketResult = client.CreateTroubleTicket(email, description, code,appversion,devicemodel,deviceosversion);
                }
            }
            return ObjCreateTroubleTicketResult;
        }
    }
}