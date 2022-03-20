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
        GetProductListResponse GetProductList();
        [OperationContract]
        GetProductListResponse SelectProduct(Dictionary<string, string> customerDetails);
        [OperationContract]
        GetProductResponse SelectAndSaveProduct(Dictionary<string, string> customerDetails);
        [OperationContract]
        GetProductResponse GetProduct(int ProductId);
        [OperationContract]
        ProductsByCategorynResponse GetProductsByAttribute(string productAttribute);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Product/V1")]
    public interface IProduct
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetProductList")]
        GetProductListResponse GetProductList();

        [OperationContract()]
        [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SelectProduct")]
        GetProductListResponse SelectProduct(Dictionary<string, string> customerDetails);

        [OperationContract()]
        [WebInvoke(Method = "POST",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "SelectAndSaveProduct")]
        GetProductResponse SelectAndSaveProduct(Dictionary<string, string> customerDetails);

        [OperationContract()]
        [WebInvoke(Method = "GET",
         ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetProduct?ProductId={ProductId}")]
        GetProductResponse GetProduct(int ProductId);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetProductsByAttribute?productAttribute={productAttribute}")]
        ProductsByCategorynResponse GetProductsByAttribute(string productAttribute);

    }
}
