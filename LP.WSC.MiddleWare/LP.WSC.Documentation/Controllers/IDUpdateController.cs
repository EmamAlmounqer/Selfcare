using LP.WSC.Documentation.IDUpdate_V1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace LP.WSC.Documentation.Controllers
{
    public class IDUpdateController : ApiController
    {

        /// <summary>
        ///  ID Update.
        /// </summary>
        /// <param name="firstName">first Name</param>
        /// <param name="surName">surName</param>
        /// <param name="dateOfBirth">dateOfBirth</param>
        /// <param name="EIDNumber">EIDNumber</param>
        /// <param name="issueDate">issueDate</param>
        /// <param name="expriyDate">expriyDate</param>
        /// <param name="nationality">nationality</param>
        /// <param name="gender">gender</param>
        /// <param name="idType">idType</param>
        /// <returns></returns>
        // POST: IDUpdate_v1
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("IDUpdate_v1")]
        public IDUpdate_V1.UpdateCustomerIdResult IDUpdate_v1(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> Documents, string sessionID, string loginId)
        {
            IDUpdate_V1.UpdateCustomerIdResult updateCustomerIdResultResponse = null;
            using (IDUpdate_V1.SCIDUpdateClient client = new IDUpdate_V1.SCIDUpdateClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    updateCustomerIdResultResponse = client.UpdateCustomerId(firstName,surName,dateOfBirth,EIDNumber,issueDate,expriyDate,nationality,idType, gender, Documents);
                }
            }
            return updateCustomerIdResultResponse;

        }

        /// <summary>
        ///  To update id for mnp resubmission.
        /// </summary>
        /// <param name="firstName">first Name</param>
        /// <param name="surName">surName</param>
        /// <param name="dateOfBirth">dateOfBirth</param>
        /// <param name="EIDNumber">EIDNumber</param>
        /// <param name="issueDate">issueDate</param>
        /// <param name="expriyDate">expriyDate</param>
        /// <param name="nationality">nationality</param>
        /// <param name="gender">gender</param>
        /// <param name="idType">idType</param>
        /// <returns></returns>
        // POST: IDUpdate_v1
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("UpdateIDForMNPResubmission_v1")]
        public IDUpdate_V1.UpdateIDForMNPResubmissionResult UpdateIDForMNPResubmission_v1(string firstName, string surName, int dateOfBirth, string EIDNumber, int issueDate, int expriyDate, string nationality, int idType, int gender, List<Documents> Documents, string sessionID, string loginId)
        {
            IDUpdate_V1.UpdateIDForMNPResubmissionResult updateIDForMNPResubmissionResultResponse = null;
            using (IDUpdate_V1.SCIDUpdateClient client = new IDUpdate_V1.SCIDUpdateClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    updateIDForMNPResubmissionResultResponse = client.UpdateIDForMNPResubmission(firstName, surName, dateOfBirth, EIDNumber, issueDate, expriyDate, nationality, idType, gender, Documents);
                }
            }
            return updateIDForMNPResubmissionResultResponse;

        }

    }
}