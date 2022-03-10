using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.NPS
{
    [ServiceContract]
    public interface ISCNPS
    {
        [OperationContract]
        SubmitNPSResult SubmitNPS(int rating, string comment);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/NPS/V1")]
    public interface INPS
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        BodyStyle = WebMessageBodyStyle.Bare, ResponseFormat = WebMessageFormat.Json,
        UriTemplate = "SubmitNPS?rating={rating}&comment={comment}")]
        SubmitNPSResult SubmitNPS(int rating, string comment);

    }


}
