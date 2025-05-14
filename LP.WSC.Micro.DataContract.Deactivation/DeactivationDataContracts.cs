using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.Deactivation
{

    [Serializable]
    [DataContract]
    public class ReasonsResponse : ReturnResponse
    {
        [DataMember]
        public List<Reason> Reasons { get; set; }
    } 
    
    [Serializable]
    [DataContract]
    public class RequestOTPResponse : ReturnResponse
    {
       
    }
    [Serializable]
    [DataContract]
    public class ConfirmResponse : ReturnResponse
    {
       
    }
    public class booleanResult : ReturnResponse
    {
       
    }
    [Serializable]
    [DataContract]
    public class Reason : ReturnResponse
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
    }
    [Serializable]
    [DataContract]
    public class PostPaidTerminationTicketResponse : ReturnResponse
    {
        [DataMember]
        public string TicketId { get; set; }
    }
    [Serializable]
    [DataContract]
    public class checkMSISDNTypeResponse : ReturnResponse
    {
        [DataMember]
        public string MSISDNType { get; set; }
    }
    public enum MSISDNType
    {
        Prepaid = 0,
        Postpaid = 1,
        _5G = 2,
    }


    [Serializable]
    [DataContract]
    public class ConfirmResponseV2 : ReturnResponse
    {
        [DataMember]
        public string TicketId { get; set; }
    }
}
