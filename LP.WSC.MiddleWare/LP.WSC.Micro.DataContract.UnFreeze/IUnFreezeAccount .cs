
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.UnFreeze
{
    [ServiceContract]
    public interface ISCUnFreezeAccount
    {
        [OperationContract]
        UnFreezeAccountResponse UnFreezeMyAccount(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/UnFreezeAccount/V1")]
     public interface IUnFreezeAccount
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "UnFreezeMyAccount?MSISDN={MSISDN}")]
        UnFreezeAccountResponse UnFreezeMyAccount(string MSISDN);
    }

}
