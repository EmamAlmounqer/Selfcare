using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.GetPosition;
using System;
using System.Linq;

namespace LP.WSC.Micro.NBO.GetPosition
{
    public class GetPositionActivities
    {
        public GetPositionResult GetPosition(int regId, out int responseCode)
        {
            responseCode = -1;
            GetPositionResult result = new GetPositionResult();
            string regID = Convert.ToString(regId).Trim();
            using (WSCEntities dbEntities = new WSCEntities())
            {
                var bookingQueueDetails = dbEntities.BQDetails.FirstOrDefault(x => x.RegId.Trim() == regID );
                if (bookingQueueDetails != null)
                {
                    if (bookingQueueDetails.QueueLevel == 0 && bookingQueueDetails.Status == BookingQueueStatus.initial.ToString())
                    {
                        var allInitialQueue = dbEntities.BQDetails.Where(x => x.Status == BookingQueueStatus.initial.ToString() && x.QueueLevel == 0).ToList();
                        var behindDaysQueue = allInitialQueue.Where(x => x.QueueJoiningDate.Date < bookingQueueDetails.QueueJoiningDate.Date);

                        var withinSameDayQueue = allInitialQueue.Where(x => x.RegId != bookingQueueDetails.RegId && x.QueueJoiningDate.Date == bookingQueueDetails.QueueJoiningDate.Date);
                        var behindWithinSameDayQueueCount = withinSameDayQueue.Count(x => x.NumberOfInvitations >= bookingQueueDetails.NumberOfInvitations
                         || (x.NumberOfInvitations == bookingQueueDetails.NumberOfInvitations && x.NumberOfShares >= bookingQueueDetails.NumberOfShares)
                         || (x.NumberOfInvitations == bookingQueueDetails.NumberOfInvitations && x.NumberOfShares == bookingQueueDetails.NumberOfShares && x.QueueJoiningDate >= bookingQueueDetails.QueueJoiningDate));

                        result.Behind = behindDaysQueue.Count() + behindWithinSameDayQueueCount;
                        result.Ahead = allInitialQueue.Count() - result.Behind - 1;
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