using LP.WSC.Micro.DataContract.NBO.CancelCommitReservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Micro.DataContact.SimReplacement;
using LP.WSC.Micro.DataContact.RegisterCCWVerify;

namespace LP.WSC.ServiceAPIHost.RestWrapper.RegisterCCWVerify
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/RegisterCCWVerify/V1")]
    public interface IRegisterCCWVerify
    {
        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RegisterCCWVerifyPayFort?ALIAS={ALIAS}&customerName={customerName}")]
        RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string customerName);

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmRegisterCCWVerifyPayFort?orderId={orderId}&status={status}")]
        ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status);

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RegisterCCWVerifyPayPal?addNewCreditCard={addNewCreditCard}")]
        RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayPal(bool addNewCreditCard);

        [OperationContract()]
        [WebInvoke(Method = "GET",
            ResponseFormat = WebMessageFormat.Json,
            BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmRegisterCCWVerifyPayPal?payerID={payerID}")]
        ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayPal(string payerID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetCreditCardInfo")]
        CreditCardInfo GetCreditCardInfo();

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CheckCCEligibility?ALIAS={ALIAS}&fortResponse={fortResponse}")]
        CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse);
    }


    //[ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/RegisterCCWVerify/V1")]
    //public interface IRegisterCCWVerify_v2
    //{
    //    [OperationContract()]
    //    [WebInvoke(Method = "GET",
    //        ResponseFormat = WebMessageFormat.Json,
    //        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RegisterCCWVerifyPayFort?ALIAS={ALIAS}&fortResponse={fortResponse}")]
    //    RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string fortResponse);

    //    [OperationContract()]
    //    [WebInvoke(Method = "GET",
    //        ResponseFormat = WebMessageFormat.Json,
    //        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ConfirmRegisterCCWVerifyPayFort?orderId={orderId}&status={status}&fortResponse={fortResponse}")]
    //    ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status, string fortResponse);

    //    [OperationContract()]
    //    [WebInvoke(Method = "GET",
    //    ResponseFormat = WebMessageFormat.Json,
    //    BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CheckCCEligibility?ALIAS={ALIAS}&fortResponse={fortResponse}")]
    //    CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse);

    //}

}
