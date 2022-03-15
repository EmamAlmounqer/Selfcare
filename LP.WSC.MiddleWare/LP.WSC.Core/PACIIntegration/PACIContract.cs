using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.PACIIntegration
{
    public class HasMobileIDRequest
    {
        public string civilNo { get; set; }
        public string channelID { get; set; }
        public string channelTrxID { get; set; }
        public AdditionalDataObj additionalData { get; set; }
        public bool validatePACIresponse { get; set; }
    }

    public class AdditionalDataObj
    {
        public AdditionalData additionalData { get; set; }
    }

    public class AdditionalData
    {
        public string DateSent { get; set; }
        public CaptureMethodsObj CaptureMethods { get; set; }
    }


    public class CaptureMethodsObj
    {
        public string Method { get; set; }
        public string CardType { get; set; }
    }

    public class HasMobileIDResponse
    {
        public bool hasMobileID { get; set; }
        public string civilNo { get; set; }
        public string status { get; set; }
        public int signatureValidationResult { get; set; }
        public string verificationLevel { get; set; }
        public string dspCorrelationID { get; set; }
        public string channelID { get; set; }
        public string channelTrxID { get; set; }
        public AdditionalDataObj additionalData { get; set; }
        public ErrorObj errorObj { get; set; }
    }

    public class ErrorObj
    {
        public int errorNumber { get; set; }
        public string errorMessage { get; set; }
    }

    public class InitiateAuthRequestPNRequest
    {
        public string civilNo { get; set; }
        public bool RequestUserDetails { get; set; }
        public string AssuranceLevel { get; set; }
        public string AuthenticationReasonAr { get; set; }
        public string AuthenticationReasonEn { get; set; }
        public string ServiceDescriptionAR { get; set; }
        public string ServiceDescriptionEN { get; set; }
        public string channelID { get; set; }
        public string channelTrxID { get; set; }
        public AdditionalDataObj additionalData { get; set; }
        public string AdditionalDataPACI { get; set; }
        public string clientCallBackEndPoint { get; set; }
        public bool validatePACIresponse { get; set; }
    }

    public class InitiateAuthRequestPNResponse
    {
        public bool MessageAcceptedByPACI { get; set; }
        public string dspCorrelationID { get; set; }
        public string channelID { get; set; }
        public string channelTrxID { get; set; }
        public AdditionalDataObj additionalData { get; set; }
        public ErrorObj errorObj { get; set; }
    }
}
