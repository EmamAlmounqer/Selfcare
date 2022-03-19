using LP.WSC.Micro.DataContract.VerifyMNPNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.MNPNumbers.VerifyMNPNumbers
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/IVerifyMNPNumbers/V1")]
    public interface IVerifyMNPNumbers
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "VerifyMNPNumber?ExternalNumber={ExternalNumber}&Operator={Operator}")]
        VerifyMNPNumberResponse VerifyMNPNumber(string ExternalNumber, int Operator);
    }
}
