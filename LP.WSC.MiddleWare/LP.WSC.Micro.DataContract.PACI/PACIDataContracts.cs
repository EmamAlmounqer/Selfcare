using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.PACI
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class CheckAndSubmitPACIResponse : ReturnResponse
    {
        [DataMember]
        public bool HasPACI { set; get; }
    }


    [Serializable]
    [DataContract]
    public class StatusPACIResponse : ReturnResponse
    {
        [DataMember]
        public int Status { set; get; }
    }


    [Serializable]
    [DataContract]
    public enum PACIStatus
    {
        [EnumMember]
        Unknown = 0,
        [EnumMember]
        Pending_InProgress = 1,
        [EnumMember]
        Failed = 2,
        [EnumMember]
        Activated = 3
    }
}
