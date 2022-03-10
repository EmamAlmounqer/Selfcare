using LP.WSC.Micro.DataContract.VideoVerification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.VideoVerification
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/VideoVerification/V1")]
    interface IVideoVerification
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        BodyStyle = WebMessageBodyStyle.Bare, ResponseFormat = WebMessageFormat.Json,
        UriTemplate = "GetVideoVerificationQueueID")]
        GetVideoVerificationQueueIDResponse GetVideoVerificationQueueID();
    }
}
