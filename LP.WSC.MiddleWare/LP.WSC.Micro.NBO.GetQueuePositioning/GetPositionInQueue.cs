using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.GetPositionInQueue;

namespace LP.WSC.Micro.NBO.GetPositionInQueue
{
    public class GetQueuePositioning
    {
        public PositionInQueueResult GetPositionInQueue(int regId, out int responseCode)
        {
            responseCode = -1;
            PositionInQueueResult result = new PositionInQueueResult();
            string regID = Convert.ToString(regId).Trim();
            using (WSCEntities dbEntities = new WSCEntities())
            {
                var bookingQueueDetails = dbEntities.BQDetails.FirstOrDefault(x => x.RegId.Trim() == regID);
                if (bookingQueueDetails != null)
                {
                    if (bookingQueueDetails.QueueLevel == 0 && bookingQueueDetails.Status == BookingQueueStatus.initial.ToString())
                    {
                        var allInitialQueue = dbEntities.BQDetails.Where(x => x.Status == BookingQueueStatus.initial.ToString() && x.QueueLevel == 0).ToList();
                        var AheadDaysQueue = allInitialQueue.Where(x => x.QueueJoiningDate.Date < bookingQueueDetails.QueueJoiningDate.Date);//Ahead

                        var withinSameDayQueue = allInitialQueue.Where(x => x.RegId != bookingQueueDetails.RegId && x.QueueJoiningDate.Date == bookingQueueDetails.QueueJoiningDate.Date);

                        var behindWithinSameDayQueueCount = withinSameDayQueue.Count(x => x.NumberOfInvitations > bookingQueueDetails.NumberOfInvitations
                        || (x.NumberOfInvitations == bookingQueueDetails.NumberOfInvitations && x.NumberOfShares > bookingQueueDetails.NumberOfShares)
                        || (x.NumberOfInvitations == bookingQueueDetails.NumberOfInvitations &&x.NumberOfShares == bookingQueueDetails.NumberOfShares && x.QueueJoiningDate <= bookingQueueDetails.QueueJoiningDate));

                        result.Ahead = AheadDaysQueue.Count() + behindWithinSameDayQueueCount;
                        result.Behind = allInitialQueue.Count() - result.Ahead - 1;
                       
                        responseCode = 0;
                    }
                    else
                    {
                        responseCode = 2;
                    }
                }
                else
                {
                    responseCode = 1;
                }
            }
            return result;
        }
    }
}