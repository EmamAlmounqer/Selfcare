using LP.WSC.Micro.DataContract.ActivationSIM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.ServiceAPIHost.RestWrapper.Activation
{
    [ServiceContract(Namespace = "http://www.leading-point.com/WSCWebAPI/Activation/V1")]
    interface IActivationSIM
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
    }
}
