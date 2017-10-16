using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.Integration
{
    [Serializable]
    [DataContract]
    public class IdVerificationResponse
    {
        [DataMember]
        public bool Isverified { set; get; }
        [DataMember]
        public DateTime? LastDate { set; get; }
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public string Message { set; get; }
        [DataMember]
        public int CustomerStatus { set; get; }
    }
    [Serializable]
    [DataContract]
    public class IdVerificationRequest
    {
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public string Message { set; get; }
    }


}
