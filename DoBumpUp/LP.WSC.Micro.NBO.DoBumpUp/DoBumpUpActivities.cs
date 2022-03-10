using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.DoBumpUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LP.WSC.Micro.NBO.DoBumpUp
{
    public class DoBumpUpActivities
    {
        public bool DoBumpUp(int regId, BumpUpType bumpUpType, out int responseCode)
        {
            string regID = Convert.ToString(regId).Trim();
            responseCode = -1;
            using (WSCEntities dbEntities = new WSCEntities())
            {
                var bookingQueueDetails = dbEntities.BQDetails.FirstOrDefault(x => x.RegId.Trim() == regID);
                if (bookingQueueDetails != null)
                {
                    if (bumpUpType.ToString().ToUpper() == BumpUpType.Invitation.ToString().ToUpper())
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