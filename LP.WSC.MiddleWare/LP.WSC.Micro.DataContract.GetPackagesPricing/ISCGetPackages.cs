using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.GetPackagesPricing
{
    [ServiceContract]
    public interface ISCGetPackagesPricing
    {
        [OperationContract]
        GetPackagesData GetPackagesPricing(string MSISDN);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/GetPackagesPricing/V1")]
    public interface IGetPackagesPricing
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPackagesPricing?MSISDN={MSISDN}")]
        GetPackagesData GetPackagesPricing(string MSISDN);
    }
}
