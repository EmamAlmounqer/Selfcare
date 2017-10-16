using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.NBO.GetPositionInQueue 
{
        [Serializable]
        [DataContract]
    public class PositionInQueueResult : ReturnResponse
        {
            [DataMember]
            public int Ahead { get; set; }
            [DataMember]
            public int Behind { get; set; }
        }

    [Serializable]
    [DataContract]
    public enum BookingQueueStatus
    {
        [EnumMember]
        initial = 1,
        [EnumMember]
        DeliveryNotRequested = 2,
        [EnumMember]
        DeliveryRequestedNotDelivered = 3,
        [EnumMember]
        RequestedAndActivated = 4,
    }
}

