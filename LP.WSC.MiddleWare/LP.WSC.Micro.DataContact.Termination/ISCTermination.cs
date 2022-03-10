
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.Termination
{
    [ServiceContract]
    public interface ISCTermination
    {
        [OperationContract]
        booleanResult TerminationAccount();

        [OperationContract]
        booleanResult TerminationReason(string email, string reason);

        [OperationContract]
        booleanResult CancelTermination();

        [OperationContract]
        booleanResult ScheduleAccountTermination();
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Termination/V1")]
    public interface ITermination
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "TerminationAccount")]
        booleanResult TerminationAccount();


        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "TerminationReason?email={email}&reason={reason}")]
        booleanResult TerminationReason(string email, string reason);



        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelTermination")]
        booleanResult CancelTermination();



        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ScheduleAccountTermination")]
        booleanResult ScheduleAccountTermination();

    }
}
