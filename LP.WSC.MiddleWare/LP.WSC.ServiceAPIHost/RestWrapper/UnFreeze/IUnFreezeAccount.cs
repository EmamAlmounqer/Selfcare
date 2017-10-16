using LP.WSC.Micro.DataContract.UnFreeze;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Services;

namespace LP.WSC.ServiceAPIHost.RestWrapper.UnFreeze
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/UnFreezeAccount/V1")]
    interface IUnFreezeAccount
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "UnFreezeMyAccount?MSISDN={MSISDN}")]
        UnFreezeAccountResponse UnFreezeMyAccount(string MSISDN);
    }
}
