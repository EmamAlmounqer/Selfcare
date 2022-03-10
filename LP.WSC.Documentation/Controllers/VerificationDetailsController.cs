using LP.WSC.Documentation.VerificationDetails_V1;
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
    public class VerificationDetailsController : ApiController
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
    {
        // GET: VerificationDetails
        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstName"></param>
        /// <param name="surName"></param>
        /// <param name="dateOfBirth">datetime unix format</param>
        /// <param name="EIDNumber"></param>
        /// <param name="issueDate">datetime unix format</param>
        /// <param name="expriyDate">datetime unix format</param>
        /// <param name="nationality"></param>
        /// <param name="Documents">ScannedDocumentPageID : EIDFrontSide = 1, EIDBackSide = 2, PassportFirstPage = 3, PassportStampPage = 4</param>
        /// <param name="idType">you can passing (1) for EID or (2) for passport</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("SaveVerificationDetails_v1")]
        public VerificationDetails_V1.booleanResult SaveVerificationDetails(string firstName, string surName,int dateOfBirth,string EIDNumber,int issueDate,int expriyDate,string nationality,int idType, List<VerificationDetails_V1.Documents> Documents, string sessionID, string loginId)
        {
            VerificationDetails_V1.booleanResult ObjCommitResult = null;
            using (VerificationDetails_V1.SCVerificationDetailsClient client = new VerificationDetails_V1.SCVerificationDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.SaveVerificationDetails(firstName,surName,dateOfBirth,EIDNumber,issueDate,expriyDate,nationality,idType, Documents);
                }
            }
            return ObjCommitResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="TagName"></param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("UpdateNumberTagName_v1")]
        public VerificationDetails_V1.booleanResult UpdateNumberTagName(string MSISDN, string TagName, string sessionID, string loginId)
        {
            VerificationDetails_V1.booleanResult ObjCommitResult = null;
            using (VerificationDetails_V1.SCVerificationDetailsClient client = new VerificationDetails_V1.SCVerificationDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.UpdateNumberTagName(MSISDN,TagName);
                }
            }
            return ObjCommitResult;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MSISDN"></param>
        /// <param name="operation"></param>
        /// <param name="SignatureId"></param>
        /// <param name="sessionID"></param>
        /// <param name="loginId"></param>
        /// <returns></returns>
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("SaveSignature_v1")]
        public VerificationDetails_V1.booleanResult SaveSignature(string MSISDN,int operation, SignatureId SignatureId, string sessionID, string loginId)
        {
            VerificationDetails_V1.booleanResult ObjCommitResult = null;
            using (VerificationDetails_V1.SCVerificationDetailsClient client = new VerificationDetails_V1.SCVerificationDetailsClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    ObjCommitResult = client.SaveSignature(MSISDN,operation,SignatureId);
                }
            }
            return ObjCommitResult;
        }
    }
}