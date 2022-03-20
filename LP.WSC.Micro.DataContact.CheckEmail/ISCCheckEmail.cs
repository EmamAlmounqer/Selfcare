using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.CheckEmail
{
    [ServiceContract]
  public  interface ISCCheckEmail
    {
        [OperationContract]
        CheckEmailResponse CheckEmail(string Email);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/CheckEmail/V1")]
    public interface ICheckEmail
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CheckEmail?Email={email}")]
        CheckEmailResponse CheckEmail(string email);
    }
}
