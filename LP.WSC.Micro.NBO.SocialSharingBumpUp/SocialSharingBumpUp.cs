using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.SocialSharingBumpUp;

namespace LP.WSC.Micro.NBO.SocialSharingBumpUp
{
    public class SocialSharingBumpUp
    {
        public bool QueueBumpUpUsingSocialSharing(int regId, int SocialSharingType, out int responseCode)
        {
            string regID = Convert.ToString(regId).Trim();
            responseCode = -1;
            using (WSCEntities dbEntities = new WSCEntities())
            {
                var bookingQueueDetails = dbEntities.BQDetails.FirstOrDefault(x => x.RegId.Trim() == regID);
                if (bookingQueueDetails != null)
                {
                    if (SocialSharingType == (int)BumpUpType.Invitation)
                        bookingQueueDetails.NumberOfInvitations += 1;
                    else
                        bookingQueueDetails.NumberOfShares += 1;

                    dbEntities.SaveChanges();
                    responseCode = 0;
                }
                else
                {
                    responseCode = 1;
                    return false;
                }
            }
            if (responseCode == 0)
                return true;
            else
                return false;
        
            
        }
    }
}