using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.NBO.UpdateDeliveryStatus
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }
    [Serializable]
    [DataContract]
    public enum BookingQueueStatus
    {
        [EnumMember]
        DeliveryRequestedNotDelivered = 3,
        [EnumMember]
        RequestedAndActivated = 4,
    }
}
