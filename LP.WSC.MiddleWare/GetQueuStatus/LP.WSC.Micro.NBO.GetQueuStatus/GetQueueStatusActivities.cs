using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.GetQueueStatus;
using System;
using System.Linq;

namespace LP.WSC.Micro.NBO.GetQueueStatus
{
    public class GetQueueStatusActivities
    {
        public GetQueueStatusResult GetQueueStatus(int queuelevel, out int responseCode)
        {
            responseCode = -1;
            GetQueueStatusResult result = new GetQueueStatusResult();
            using (WSCEntities dbEntities = new WSCEntities())
            {
                if (queuelevel == 0)
                {

                    var QueueData = dbEntities.BQDetails.Where(x => x.Status == BookingQueueStatus.initial.ToString() && x.QueueLevel == 0);
                    result.TotlaCount = QueueData.Count();
                }
                if (queuelevel == 1)
                {
                    var QueueData = dbEntities.BQDetails.Where(x => x.Status != BookingQueueStatus.initial.ToString() && x.QueueLevel == 1);
                    result.TotlaCount = QueueData.Count();
                    result.StageOneCount = QueueData.Count(x => x.Status == BookingQueueStatus.DeliveryNotRequested.ToString());
                    result.StageTwoCount = QueueData.Count(x => x.Status == BookingQueueStatus.DeliveryRequestedNotDelivered.ToString());
                    result.StageThreeCount = QueueData.Count(x => x.Status == BookingQueueStatus.RequestedAndActivated.ToString());
                }
                responseCode = 0;
            }
            return result;
        }
    }
}