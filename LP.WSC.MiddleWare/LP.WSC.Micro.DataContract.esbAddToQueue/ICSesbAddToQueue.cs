using System;
using System.ServiceModel;

namespace LP.WSC.Micro.DataContract.esbAddToQueue
{
    [ServiceContract]
    public interface ICSesbAddToQueue
    {
        [OperationContract]
        bool AddNewDeliveryToCheck(string DeliveryBookingId, string regId);

        [OperationContract]
        bool AddScheduleAccountTermination(string email, DateTime scheduleDate);
        [OperationContract]
        bool ScheduleRecharge(int thresholdID, DateTime scheduleDate);
    }
}
