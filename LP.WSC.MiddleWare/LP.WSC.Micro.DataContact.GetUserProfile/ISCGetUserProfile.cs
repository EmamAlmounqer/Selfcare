using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.GetUserProfile
{
    [ServiceContract]
    public interface ISCGetUserProfile
    {
        [OperationContract]
        LoginData GetUserProfile();
        [OperationContract]
        GetFlowStatusResponse GetFlowStatus();
        
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetUserProfile/V1")]
    public interface IGetUserProfile
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUserProfile")]
        LoginData GetUserProfile();
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetFlowStatus")]
        GetFlowStatusResponse GetFlowStatus();
    }



    [ServiceContract]
    public interface ISCGetUserProfileV2
    {
        [OperationContract]
        LoginData GetUserProfile();
        [OperationContract]
        GetFlowStatusResponse GetFlowStatus();

    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetUserProfile/V2")]
    public interface IGetUserProfileV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetUserProfile")]
        LoginData GetUserProfile();
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetFlowStatus")]
        GetFlowStatusResponse GetFlowStatus();
    }
}
