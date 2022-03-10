using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.UpdateDeliveryStatus;
using System;
using System.Linq;

namespace LP.WSC.Micro.NBO.UpdateDeliveryStatus
{
    public class UpdateDeliveryStatusActivities
    {
        public bool UpdateDeliveryStatus(int regId, BookingQueueStatus status, out int responseCode)
        {
            string regID = Convert.ToString(regId).Trim();
            responseCode = -1;
            using (WSCEntities dbEntities = new WSCEntities())
            {
                var bookingQueueDetails = dbEntities.BQDetails.FirstOrDefault(x => x.RegId.Trim() == regID);
                if (bookingQueueDetails != null)
                {
                    if (bookingQueueDetails.QueueLevel == 1 && bookingQueueDetails.Status.ToUpper() == "DELIVERYNOTREQUESTED")
                    {
                        bookingQueueDetails.Status = status.ToString();
                        bookingQueueDetails.LastUpdateDate = DateTime.Now;

                        dbEntities.SaveChanges();
                        responseCode = 0;
                        return true;
                    }
                    else
                    {
                        responseCode = 2;
                        return false;
                    }
                }
                else
                {
                    responseCode = 1;
                    return false;
                }

            }
        }
    }
}