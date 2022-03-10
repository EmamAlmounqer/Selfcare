using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;
using LP.WSC.Micro.DataContract.GetCurrentBalance;


namespace LP.WSC.ServiceAPIHost.RestWrapper.CurrentBalance
{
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
