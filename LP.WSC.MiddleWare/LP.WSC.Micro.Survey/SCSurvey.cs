using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Micro.DataContract.Survey;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using VMSA.Common.AuditLog;

namespace LP.WSC.Micro.Survey
{
    public class SCSurvey : ISCSurvey, ISurvey
    {
        /// <summary>
        /// Submit Respondent Answer
        /// </summary>
        /// <param name="email"></param>
        /// <param name="surveyType"></param>
        /// <param name="answer"></param>
        /// <returns></returns>
        public SubmitRespondentAnswerResponse SubmitRespondentAnswer(string email, string surveyType, string answer, string comment)
        {
            var param = new Dictionary<string, object> { { "email", email }, { "surveyType", surveyType }, { "answer", answer }, {"comment", comment } };
            var outParam = new Dictionary<string, object>();
            SubmitRespondentAnswerResponse boolResult = new SubmitRespondentAnswerResponse();
            using (Audit audit = new Audit(param, () => boolResult))
            {
                try
                {
                    using (SurveyOperation surveyOperation = new SurveyOperation())
                    {
                        outParam.Add("boolResult", boolResult);
                        audit.NotifyOutputParameters(outParam, "", "SubmitRespondentAnswer");
                        return surveyOperation.SubmitRespondentAnswer(email, surveyType, answer, comment);
                    }
                }
                catch (SessionTimeOutException stoe)
                {
                    LP.WSC.Core.Logs.Logs.Error(stoe, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    return boolResult;
                }
                catch (UnAuthorizedException e)
                {
                    boolResult.Response = (new ValidationMsg())[e._ResponseCode].Result;
                    return boolResult;
                }
                catch (LoginIdExpireException)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LoginIdExpired].Result;
                    return boolResult;
                }
                catch (FaultException ex)
                {
                    boolResult.Response = (new ValidationMsg())[ResponseCode.DataValiationError].Result;
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    return boolResult;
                }
                catch (Exception ex)
                {
                    audit.NotifyError(ex.Message + Environment.NewLine + "APISession= " + ClientContext.APISessionId());
                    LP.WSC.Core.Logs.Logs.Error(ex, null);
                    boolResult.Response = (new ValidationMsg())[ResponseCode.LpGeneralerror].Result;
                    return boolResult;
                }
            }
        }
    }
}