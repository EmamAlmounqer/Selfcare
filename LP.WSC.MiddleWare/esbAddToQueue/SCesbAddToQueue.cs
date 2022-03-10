using System;
using LP.WSC.Micro.DataContract.esbAddToQueue;

namespace LP.WSC.Micro.NBO.esbAddToQueue
{
    public class SCesbAddToQueue : ICSesbAddToQueue
    {
        /// <summary>
        /// to add delivery to start tracking
        /// </summary>
        /// <param name="deliverybookingID">delivery Id</param>
        /// <param name="regId">registration Id</param>
        /// <returns></returns>
        public bool AddNewDeliveryToCheck(string deliverybookingID, string regId)
        {
            ESBOpreation eSBOpreation = new ESBOpreation();
            return eSBOpreation.AddNewDeliveryToCheck(deliverybookingID, regId);
        }
        /// <summary>
        /// to add account to schedule termination
        /// </summary>
        /// <param name="email">email address</param>
        /// <param name="scheduleDate">date for termination</param>
        /// <returns></returns>
        public bool AddScheduleAccountTermination(string email, DateTime scheduleDate)
        {
            ESBOpreation eSBOpreation = new ESBOpreation();
            return eSBOpreation.AddScheduleAccountTermination(email, scheduleDate);
        }
        /// <summary>
        /// schedule a perioic recharge
        /// </summary>
        /// <param name="thresholdID">Auto recharge record id (threshold id) to reference specific record..</param>
        /// <param name="scheduleDate">Date of the rechage</param>
        /// <returns></returns>
        public bool ScheduleRecharge(int thresholdID, DateTime scheduleDate)
        {
            ESBOpreation eSBOpreation = new ESBOpreation();
            return eSBOpreation.ScheduleRecharge(thresholdID, scheduleDate);
        }
    }
}
