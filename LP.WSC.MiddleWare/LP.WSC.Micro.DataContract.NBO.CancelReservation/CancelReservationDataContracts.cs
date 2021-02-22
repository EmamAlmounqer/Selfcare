using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.NBO.CancelReservation
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    public enum DeliveryRequestStatus
    {
        Initial = 1,
        WaitingToAssignToDelivery = 2,
        Confirmed = 3,
        Canceled = 4,
        AutoCanceled = 5,
        OldData = 6
    }

}
