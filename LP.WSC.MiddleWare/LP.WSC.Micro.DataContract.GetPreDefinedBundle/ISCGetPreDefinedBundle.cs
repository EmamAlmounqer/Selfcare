using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.GetPreDefinedBundle
{
    [ServiceContract]
    public interface ISCGetPreDefinedBundle
    {
        [OperationContract]
        GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPreDefinedBundle/V1")]
    public interface IGetPreDefinedBundle
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPreDefinedBundle?MSISDN={MSISDN}")]
        GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN);
    }

    [ServiceContract]
    public interface ISCGetPreDefinedBundleV2
    {
        [OperationContract]
        GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPreDefinedBundle/V2")]
    public interface IGetPreDefinedBundleV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPreDefinedBundle?MSISDN={MSISDN}")]
        GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN);
    }

    [ServiceContract]
    public interface ISCGetPreDefinedBundleV3
    {
        [OperationContract]
        GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN);

        [OperationContract]
        GetPreDefinedBundlesByProductCodeResponse GetPreDefinedBundlesByProductCode(int productCode);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPreDefinedBundle/V2")]
    public interface IGetPreDefinedBundleV3
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPreDefinedBundle?MSISDN={MSISDN}")]
        GetPreDefinedBundlesResponse GetPreDefinedBundles(string MSISDN);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPreDefinedBundlesByProductCode?productCodes={productCodes}")]
        GetPreDefinedBundlesByProductCodeResponse GetPreDefinedBundlesByProductCode(string productCodes);
    }

}

