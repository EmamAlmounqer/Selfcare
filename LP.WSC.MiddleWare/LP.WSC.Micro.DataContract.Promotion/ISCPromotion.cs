using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace LP.WSC.Micro.DataContract.Promotion
{
    [ServiceContract]
    public interface ISCPromotion
    {
        [OperationContract]
        ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode(string promoCode, string idNumber);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Promotion/V1")]
    public interface IPromotion
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ValidateAndReservePromoCode?promoCode={promoCode}&idNumber={idNumber}")]
        ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode(string promoCode, string idNumber);
    }

    [ServiceContract]
    public interface ISCPromotionV2
    {
        [OperationContract]
        ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode(string promoCode, string idNumber);
        [OperationContract]
        ValidatePromoCode ValidatePromoCode(string promoCode);
        [OperationContract]
        ValidatePromoCode RedeemPromoCode(string promoCode);
    }
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Promotion/V1")]
    public interface IPromotionV2
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ValidateAndReservePromoCode?promoCode={promoCode}&idNumber={idNumber}")]
        ValidateAndReservePromoCodeResponse ValidateAndReservePromoCode(string promoCode, string idNumber);
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ValidatePromoCode?promoCode={promoCode}")]
        ValidatePromoCode ValidatePromoCode(string promoCode);
        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RedeemPromoCode?promoCode={promoCode}")]
        ValidatePromoCode RedeemPromoCode(string promoCode);

    }
}



