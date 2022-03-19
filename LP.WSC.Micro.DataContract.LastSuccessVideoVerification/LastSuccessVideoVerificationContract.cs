using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.LastSuccessVideoVerification
{
    [Serializable]
    [DataContract]
    public class LastSuccessVideoVerificationResponse : ReturnResponse
    {
        [DataMember]
        public string DateTime { set; get; }
        // hh:mm
        [DataMember]
        public string TimeElapsed { get; set; } 
    }
}
