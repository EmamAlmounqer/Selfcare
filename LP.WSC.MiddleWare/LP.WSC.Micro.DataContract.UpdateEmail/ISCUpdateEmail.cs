using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.UpdateEmail
{
    [ServiceContract]
    public interface ISCUpdateEmail
    {
        [OperationContract]
        booleanResult UpdateEmailRequest(string newEmail);
        [OperationContract]
        booleanResult CancelEmailRequest(string newEmail);
        [OperationContract]
        booleanResult ConfirmUpdateEmail(string code,string oldEmail);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/UpdateEmail/V1")]
   public interface IUpdateEmail
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "UpdateEmailRequest?newEmail={newEmail}")]
        booleanResult UpdateEmailRequest(string newEmail);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmUpdateEmail?code={code}&oldEmail={oldEmail}")]
        booleanResult ConfirmUpdateEmail(string code, string oldEmail);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CancelEmailRequest?newEmail={newEmail}")]
        booleanResult CancelEmailRequest(string newEmail);
    }
}
