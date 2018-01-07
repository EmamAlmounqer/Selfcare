using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContract.ActivationSIM
{
    [Serializable]
    [DataContract]
    public class ActivationResult : ReturnResponse
    {
        [DataMember]
        public string MSISDN { set; get; }
    }

    public enum IDType
    {
        emiratesid = 1,
        passport = 2,
        gccid = 3
    }

    [Serializable]
    [DataContract]
    public class IsActivated : ReturnResponse
    {
        [DataMember]
        public bool IsActivate { set; get; }
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class LostSimOnlinePaymentResult : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetPostSignupProcessingStatusResult : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }
    }

    public enum PostSignupProcessingStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Failed,
    }
}
