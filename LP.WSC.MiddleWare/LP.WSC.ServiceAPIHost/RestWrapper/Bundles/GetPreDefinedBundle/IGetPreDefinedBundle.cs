using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContract.GetPreDefinedBundle;


namespace LP.WSC.ServiceAPIHost.RestWrapper.Bundles.GetPreDefinedBundle
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPreDefinedBundle/V1")]
    interface IGetPreDefinedBundle
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPreDefinedBundle?MSISDN={MSISDN}")]
        GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN);
    }
}
