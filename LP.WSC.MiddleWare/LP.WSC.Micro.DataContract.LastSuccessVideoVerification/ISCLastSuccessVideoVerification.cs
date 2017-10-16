using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.LastSuccessVideoVerification
{
    [ServiceContract]
    public interface ISCLastSuccessVideoVerification
    {
        [OperationContract]
        LastSuccessVideoVerificationResponse GetLastSuccessVideoVerification();
    }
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
