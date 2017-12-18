using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.Product
{
    [ServiceContract]
    public interface ISCProduct
    {
      [OperationContract]
      GetProductListResponse GetProductList(string Token);
      [OperationContract]
      GetProductResponse GetProduct(int ProductId, string Token);

    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Product/V1")]
    public interface IProduct
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetProductList?Token={Token}")]
        GetProductListResponse GetProductList(string Token);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetProduct?ProductId={ProductId}&Token={Token}")]
        GetProductResponse GetProduct(int ProductId, string Token);

    }
}
