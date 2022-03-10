using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.Extras;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.DeliveryShipaCallBackService
{


    public enum HomeDeliveryStatus
    {
        Requested = 1,
        DriverAssign = 2,
        DriverComing = 3,
        DriverHere = 4,
        Closed = 5,
    }

    public enum ClosingReason
    {
        CanceledByCustomer = 1,
        CanceledByDriver = 2,
        ActivationDone = 3,
        ActivationFailed = 4,
        SimRepalcementDone = 5,
        SimRepalcementFailed = 6,
        TerminatedBySystem = 7,

    }

    public enum DeliverBookingStatus
    {
        UPCOMING,
        DRIVER_ASSIGNED,
        DRIVER_COMING,
        DRIVER_HERE,
        TRIP_STARTED,
        TRIP_ENDED,
        CANCELED,
        REJECTED_DUE_TO_CAPACITY,
        REJECTED_DUE_TO_BLACK_OUT,
        REJECTED_DUE_TO_NO_DRIVERS
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }
}