using LP.WSC.Micro.DataContact.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using LP.WSC.Micro.DataContract.LastSuccessVideoVerification;

namespace LP.WSC.ServiceAPIHost.RestWrapper.LastSuccessVideoVerification
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/LastSuccessVideoVerification/V1")]
    public interface ILastSuccessVideoVerification
    {

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetLastSuccessVideoVerification")]
        LastSuccessVideoVerificationResponse GetLastSuccessVideoVerification();
    }
}