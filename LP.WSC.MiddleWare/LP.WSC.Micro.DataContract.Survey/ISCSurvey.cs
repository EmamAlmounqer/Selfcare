using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.Survey
{
    [ServiceContract]
    public interface ISCSurvey
    {
        [OperationContract]
        SubmitRespondentAnswerResponse SubmitRespondentAnswer(string email, string surveyType, string answer,string comment);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/AutoRechargeDetails/V2")]
    public interface ISurvey
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SubmitRespondentAnswer?email={email}&surveyType={surveyType}&answer={answer}&comment={comment}")]
        SubmitRespondentAnswerResponse SubmitRespondentAnswer(string email,string surveyType,string answer,string comment);
    }
}
