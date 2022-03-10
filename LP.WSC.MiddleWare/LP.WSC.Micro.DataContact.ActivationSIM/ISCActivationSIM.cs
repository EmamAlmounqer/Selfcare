using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.ActivationSIM
{
    [ServiceContract]
    public interface ISCActivationSIM
    {
        [OperationContract]
        ActivationResult ActivationSIM(string bookingcode, string SIMnumber);

        [OperationContract]
        booleanResult DeactivateSIM(string MSISDN, string reason);

        [OperationContract]
        IsActivated IsActivated(string bookingcode);

        [OperationContract]
        GetPostSignupProcessingStatusResult GetPostSignupProcessingStatus();

        [OperationContract]
        LostSimOnlinePaymentResult LostSimOnlinePayment(string MSISDN, string CVV, string reason);

        [OperationContract]
        booleanResult ReactivateAccount(string email,string msisdn);
    }

    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Activation/V1")]
    public interface IActivationSIM
    {
        [OperationContract]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ActivationSIM?bookingcode={bookingcode}&SIMnumber={SIMnumber}")]
        ActivationResult ActivationSIM(string bookingcode, string SIMnumber);

        [OperationContract]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "DeactivateSIM?MSISDN={MSISDN}&reason={reason}")]
        booleanResult DeactivateSIM(string MSISDN, string reason);

        [OperationContract]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "IsActivated?bookingcode={bookingcode}")]
        IsActivated IsActivated(string bookingcode);

        [OperationContract]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "GetPostSignupProcessingStatus")]
        GetPostSignupProcessingStatusResult GetPostSignupProcessingStatus();

        [OperationContract]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "LostSimOnlinePayment?MSISDN={MSISDN}&CVV={CVV}&reason={reason}")]
        LostSimOnlinePaymentResult LostSimOnlinePayment(string MSISDN, string CVV, string reason);

        [OperationContract]
        [WebInvoke(Method = "GET",
        ResponseFormat = WebMessageFormat.Json,
        BodyStyle = WebMessageBodyStyle.Bare, UriTemplate = "ReactivateAccount?email={email}&msisdn={msisdn}")]
        booleanResult ReactivateAccount(string email, string msisdn);
    }
}