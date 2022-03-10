using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.AccountStatement
{
    public interface ISCAccountStatement
    {
        [OperationContract]
        booleanResult SendAccountStatement(string date);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/AccountStatement/V1")]
    public interface IAccountStatement
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
             ResponseFormat = WebMessageFormat.Json,
             BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SendAccountStatement?date={date}")]
        booleanResult SendAccountStatement(string date);
    }
}
