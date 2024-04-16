using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.OTP
{
    [Serializable]
    [DataContract]
    public class RequestOTPResponse : ReturnResponse
    {
        [DataMember]
        public string RemainigTime { get; set; }
    }
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }
    [Serializable]
    [DataContract]
    public class Request
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public string Email { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Verify
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string OTP { get; set; }
    }
}
