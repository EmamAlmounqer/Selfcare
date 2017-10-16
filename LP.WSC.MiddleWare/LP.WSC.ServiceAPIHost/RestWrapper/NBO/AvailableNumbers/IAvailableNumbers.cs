using LP.WSC.Micro.DataContract.NBO.AvailableNumbers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.NBO.AvailableNumbers
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/AvailableNumbers/V1")]
    public interface IAvailableNumbers
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetAvailableNumbers?pageSize={pageSize}")]
        AvailableNumbersResponse GetAvailableNumbers( int pageSize);
    }
}
