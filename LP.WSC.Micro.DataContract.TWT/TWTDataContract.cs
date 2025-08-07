using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.TWT
{
    [DataContract]
    [Serializable]
    public class GetWPUrlResponse : ReturnResponse
    {
        [DataMember]
        public string webviewUrl { get; set; }
    }

    [DataContract]
    [Serializable]
    public class GetWPUrl
    {
        public bool isSuccess { get; set; }
        public int statusCode { get; set; }
        public string description { get; set; }
        public string webviewUrl { get; set; }
    }

    [DataContract]
    [Serializable]
    public class GetTWTeligibilityResponse : ReturnResponse
    {
        [DataMember]
        public bool isEligible { get; set; }
    }

    [DataContract]
    [Serializable]
    public class GetWPUrlRequest
    {
        public string msisdn { get; set; }
        public string transactionID { get; set; }
        public string transactionTimestamp { get; set; }
        public string language { get; set; }
    }  
    
    [DataContract]
    [Serializable]
    public class GetTWTeligibilityResponse : ReturnResponse
    {
        [DataMember]
        public bool isEligible { get; set; }
    }
}
