using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.NBO.AddToQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace LP.WSC.Micro.NBO.AddToQueue
{
    public class AddToQueueActivities
    {
        public bool AddToQueue(int regId, string MSISDN, string email, out int responseCode)
        {
            responseCode = -1;
            if (!IsValidMsisdn(MSISDN))
            {
                responseCode = 2;
                return false;
            }
            if (!IsEmail(email))
            {
                responseCode = 3;
                return false;
            }
            string regID = Convert.ToString(regId).Trim();
            using (WSCEntities dbEntities = new WSCEntities())
            {
                var bookingQueueDetails = dbEntities.BQDetails.FirstOrDefault(x => x.RegId.Trim() == regID);
                if (bookingQueueDetails == null)
                {
                    dbEntities.BQDetails.Add(new BQDetails
                    {
                        LastUpdateDate = DateTime.Now,
                        MSISDN = MSISDN,
                        RegId = Convert.ToString(regId),
                        QueueJoiningDate = DateTime.Now,
                        Status = BookingQueueStatus.initial.ToString(),
                        Email = email,
                        QueueLevel = 0
                    });
                    dbEntities.SaveChanges();
                    return true;
                }
                else
                {
                    responseCode = 1;
                    return false;
                }
            }
        }

        public bool IsEmail(string inputEmail)
        {
            try
            {
                string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                      @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                      @".)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";
                Regex re = new Regex(strRegex);
                if (re.IsMatch(inputEmail))
                    return (true);
                else
                    return (false);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private bool IsValidMsisdn(string inputMSISDN)
        {
            return true;
        }
    }
}