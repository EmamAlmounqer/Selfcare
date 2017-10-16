
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.PlanPause
{
    [ServiceContract]
    public interface ISCPlanPause
    {
        [OperationContract]
        booleanResult SchedulePausePlan(string autoResumePlanDate);

        [OperationContract]
        ResumePausedPlanResponse ResumePausedPlan(string planIDs,string MSISDN);

        [OperationContract]
        booleanResult CancelSchedulePausePlan();
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/PlanPause/V1")]
    public interface IPlanPause
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SchedulePausePlan?autoResumePlanDate={autoResumePlanDate}")]
        booleanResult SchedulePausePlan(string autoResumePlanDate);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ResumePausedPlan?planIDs={planIDs}&MSISDN={MSISDN}")]
        ResumePausedPlanResponse ResumePausedPlan(string planIDs, string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelSchedulePausePlan")]
        booleanResult CancelSchedulePausePlan();

    }
}
