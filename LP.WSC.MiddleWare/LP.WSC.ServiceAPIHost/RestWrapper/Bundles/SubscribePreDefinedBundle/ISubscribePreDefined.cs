using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;


namespace LP.WSC.ServiceAPIHost.RestWrapper.Bundles.SubscribePreDefinedBundle
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/SubscribePreDefinedBundle/V1")]
    interface ISubscribePreDefined
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SubscribePreDefinedBundle?MSISDN={MSISDN}&ID={ID}")]
        LP.WSC.Micro.DataContract.SubscribePreDefinedBundle.booleanResult SubscribePreDefinedBundle(string MSISDN, string ID);


        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SaveSelectedPreDefinedBundle?ID={ID}")]
        LP.WSC.Micro.DataContract.SubscribePreDefinedBundle.booleanResult SaveSelectedPreDefinedBundle(string ID);
    }
}
