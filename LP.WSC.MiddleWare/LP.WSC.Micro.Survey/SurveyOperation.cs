using LP.WSC.Core.General;
using System;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Survey;

namespace LP.WSC.Micro.Survey
{
    public class SurveyOperation : OperationBase
    {
        public SubmitRespondentAnswerResponse SubmitRespondentAnswer(string email, string surveyType, string answer, string comment)
        {
            SubmitRespondentAnswerResponse SubmitRespondentAnswerResponseobj = new SubmitRespondentAnswerResponse();
            Survey surveyobj = new Survey();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                email = ClientContext.Instance["Email"];
            }
            if (surveyobj.SubmitRespondentAnswer(email, surveyType, answer, comment))
            {
                SubmitRespondentAnswerResponseobj.Response = (new ValidationMsg())[ResponseCode.Success].Result;
                return SubmitRespondentAnswerResponseobj;
            }
            else
            {
                SubmitRespondentAnswerResponseobj.Response = (new ValidationMsg())[ResponseCode.FAILED].Result;
                return SubmitRespondentAnswerResponseobj;
            }
        }
    }
}