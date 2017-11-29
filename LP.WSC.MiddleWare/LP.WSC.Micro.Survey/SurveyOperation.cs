using LP.WSC.Core.General;
using System;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Survey;

namespace LP.WSC.Micro.Survey
{
    public class SurveyOperation : OperationBase
    {
        public SubmitRespondentAnswerResponse SubmitRespondentAnswer(string email, string surveyType, string answer)
        {
            SubmitRespondentAnswerResponse SubmitRespondentAnswerResponseobj = new SubmitRespondentAnswerResponse();
            bool Result;
            Survey surveyobj = new Survey();
            if (ClientContext.Instance != null && ClientContext.Instance["Email"] != null)
            {
                int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
                surveyobj.SubmitRespondentAnswer(email, surveyType, answer, out Result);
                if (Result)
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
            else
            {
                SubmitRespondentAnswerResponseobj.Response = (new ValidationMsg())[ResponseCode.CallloginFirst].Result;
                return SubmitRespondentAnswerResponseobj;
            }
        }
    }
}

