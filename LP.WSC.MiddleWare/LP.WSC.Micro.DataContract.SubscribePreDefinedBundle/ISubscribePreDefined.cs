using LP.WSC.DataContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.SubscribePreDefinedBundle
{
    [ServiceContract]
    public interface ISCSubscribePreDefined
    {
        [OperationContract]
        booleanResult SubscribePreDefinedBundle(string MSISDN, string ID);

        [OperationContract]
        booleanResult SaveSelectedPreDefinedBundle(string ID);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/SubscribePreDefinedBundle/V1")]
   public interface ISubscribePreDefined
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
