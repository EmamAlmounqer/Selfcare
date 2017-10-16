using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.GetCurrentBalance
{
    [ServiceContract]
    public interface ISCCurrentBalance
    {
        [OperationContract]
        CurrentBalanceResponse GetCurrentBalance(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetCurrentBalance/V1")]
    public interface ICurrentBalance
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCurrentBalance?MSISDN={MSISDN}")]
        CurrentBalanceResponse GetCurrentBalance(string MSISDN);
    }
}
