using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.CallMeBack
{

    [Serializable]
    [DataContract]
    public class AddDestionationNumbersResponse : ReturnResponse
    {

    }
    [Serializable]
    [DataContract]
    public class CallMeBackHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<string> CallMeBackHistory { get; set; }
      
    }

    [Serializable]
    [DataContract]
    public class CheckLimitReachedResponse : ReturnResponse
    {
        [DataMember]
        public bool LimitReached { get; set; }

    }
}
