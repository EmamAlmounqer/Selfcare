using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.WSC.Micro.DataContract.VideoVerification
{
    [Serializable]
    [DataContract]
    public class GetVideoVerificationQueueIDResponse : ReturnResponse
    {
        [DataMember]
        public string action_id { get; set; }
        [DataMember]
        public string queue { get; set; }
        [DataMember]
        public string customer_name { get; set; }

    }


 


}
