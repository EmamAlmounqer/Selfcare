using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel.Web;


namespace LP.WSC.Micro.DataContract.VerifyMNPNumbers
{
    [ServiceContract]
    public interface ISCVerifyMNPNumbers
    {
        [OperationContract]
        VerifyMNPNumberResponse VerifyMNPNumber(string externalNumber, int @operator);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/IVerifyMNPNumbers/V1")]
    public interface IVerifyMNPNumbers
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "VerifyMNPNumber?externalNumber={externalNumber}&operator={operator}")]
        VerifyMNPNumberResponse VerifyMNPNumber(string externalNumber, int @operator);
    }
}
