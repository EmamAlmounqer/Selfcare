using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.VideoVerification
{
    [ServiceContract]
    public interface ISCVideoVerification
    {
        [OperationContract]
        GetVideoVerificationQueueIDResponse GetVideoVerificationQueueID();
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/VideoVerification/V1")]
    public interface IVideoVerification
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        BodyStyle = WebMessageBodyStyle.Bare, ResponseFormat = WebMessageFormat.Json,
        UriTemplate = "GetVideoVerificationQueueID")]
        GetVideoVerificationQueueIDResponse GetVideoVerificationQueueID();
    }
}
