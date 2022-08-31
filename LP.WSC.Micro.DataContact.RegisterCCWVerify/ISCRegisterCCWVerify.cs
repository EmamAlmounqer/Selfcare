using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContact.RegisterCCWVerify
{
    [ServiceContract]
    public interface ISCRegisterCCWVerify
    {
        [OperationContract]
        RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string customerName);
        [OperationContract]
        RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS,string CVV, string customerName);
        [OperationContract]
        ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status);
        [OperationContract]
        RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayPal(bool addNewCreditCard);
        [OperationContract]
        ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayPal(string payerID);
        [OperationContract]
        CreditCardInfo GetCreditCardInfo();
        [OperationContract]
        CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse);
        [OperationContract]
        PaymentTransactionByOrderIDResultForCreditCard CheckPaymentStatusWithConfirmRegisterCC(string orderID);
        [OperationContract]
        booleanResult RemoveCreditCard();

    }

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
       BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "PayForPlansWithCCRegistration?ALIAS={ALIAS}&CVV={CVV}&customerName={customerName}")]
        RegisterCreditCardWithVerificationResults PayForPlansWithCCRegistration(string ALIAS,string CVV, string customerName);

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

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "CheckPaymentStatusWithConfirmRegisterCC?orderID={orderID}")]
        PaymentTransactionByOrderIDResultForCreditCard CheckPaymentStatusWithConfirmRegisterCC(string orderID);

        [OperationContract()]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "RemoveCreditCard")]
        booleanResult RemoveCreditCard();

    }


    //[ServiceContract]
    //public interface ISCRegisterCCWVerify_v2
    //{
    //    [OperationContract]
    //    RegisterCreditCardWithVerificationResults RegisterCCWVerifyPayFort(string ALIAS, string fortResponse);
    //    [OperationContract]
    //    ConfirmRegisterCreditCardWithVerificationResult ConfirmRegisterCCWVerifyPayFort(string orderId, string status, string fortResponse);
    //    [OperationContract]
    //    CheckCCEligibilityResult CheckCCEligibility(string ALIAS, string fortResponse);

    //}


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
