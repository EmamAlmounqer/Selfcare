using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContact.ScheduledActions
{
    [ServiceContract]
    public interface ISCGetScheduledActions
    {
        [OperationContract]
        ScheduledActions GetScheduledActions();
        

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Termination/V1")]
    public interface IGetScheduledActions
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetScheduledActions")]
        ScheduledActions GetScheduledActions();


   
    }
}
