using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.Connect
{
    [ServiceContract]
    public interface ISCConnect
    {
        [OperationContract]
        ServicesLoginData Connect(string UserName, string Password);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Connect/V1")]
    public interface IConnect
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
         BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "Connect?UserName={UserName}&Password={Password}")]
        ServicesLoginData Connect(string UserName, string Password);
    }
}
