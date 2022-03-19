using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.GetQueueStatus
{
    [Serializable]
    [DataContract]
    public class GetQueueStatusResult : ReturnResponse
    {
        [DataMember]
        public int TotlaCount { get; set; }
        [DataMember]
        public int StageOneCount { get; set; }
        [DataMember]
        public int StageTwoCount { get; set; }
        [DataMember]
        public int StageThreeCount { get; set; }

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
