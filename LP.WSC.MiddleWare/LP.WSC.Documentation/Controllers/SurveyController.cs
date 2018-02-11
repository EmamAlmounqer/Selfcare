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
    public class SurveyController : ApiController
    {
        // GET: SubmitRespondentAnswer
        /// <summary>
        /// To submit respondent answer
        /// </summary>
        /// <param name="email">email address</param>
        /// <param name="surveyType">survey type</param>
        /// <param name="answer">answer</param>
        /// <param name="comment">comment</param>
        /// <param name="sessionID">header data: Session Id (need to be generated first)</param>
        /// <param name="loginId">header data: Login Id (need to be generated first)</param>
        /// <returns></returns>
        [System.Web.Http.HttpGet]
        [System.Web.Http.Route("SubmitRespondentAnswer_v1")]
        public Survey_V1.SubmitRespondentAnswerResponse SubmitRespondentAnswer(string email, string surveyType, string answer, string comment, string loginId, string sessionID=null)
        {
            Survey_V1.SubmitRespondentAnswerResponse objSubmitRespondentAnswerResponse = null;
            using (Survey_V1.SCSurveyClient client = new Survey_V1.SCSurveyClient())
            {
                using (OperationContextScope nbScope = new OperationContextScope(client.InnerChannel))
                {
                    Utility.SetWSCRequestHeader(sessionID, loginId);
                    objSubmitRespondentAnswerResponse = client.SubmitRespondentAnswer(email,surveyType,answer,comment);
                }
            }
            return objSubmitRespondentAnswerResponse;
        }
    }
}