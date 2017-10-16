using LP.WSC.Micro.DataContract.GetUserProfile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;

namespace LP.WSC.ServiceAPIHost.RestWrapper.GetUserProfile
{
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
}
