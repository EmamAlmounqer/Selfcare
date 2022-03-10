using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.ServiceModel;
using System.Web.Http;

namespace LP.WSC.Documentation.Controllers
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class SNSController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bookingCode"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>

        [HttpGet]
        [System.Web.Http.Route("SNS_v1")]

        public SNS_V1.SaveCustomerSelectionResponse SaveCustomerSelection(string email, string number, string planIds, string customerName, string sessionID, string loginId)
        {
            SNS_V1.SaveCustomerSelectionResponse ObjSaveCustomerSelectionResult = null;
            using (SNS_V1.SCSNSClient client = new SNS_V1.SCSNSClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjSaveCustomerSelectionResult = client.SaveCustomerSelection(email,number,planIds,customerName);
                }
            }
            return ObjSaveCustomerSelectionResult;
        }

    }
}