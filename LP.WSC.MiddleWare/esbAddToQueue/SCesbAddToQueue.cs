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
        public bool AddNewDeliveryToCheck(string deliverybookingID,string regId)
        {
            CheckDeliveryStatusOpreation checkDeliveryStatusOpreation = new CheckDeliveryStatusOpreation();
            return checkDeliveryStatusOpreation.AddNewDeliveryToCheck(deliverybookingID, regId);
        }
        /// <summary>
        /// to add account to schedule termination
        /// </summary>
        /// <param name="email">email address</param>
        /// <param name="scheduleDate">date for termination</param>
        /// <returns></returns>
        public bool AddScheduleAccountTermination(string email,DateTime scheduleDate)
        {
            CheckDeliveryStatusOpreation checkDeliveryStatusOpreation = new CheckDeliveryStatusOpreation();
            return checkDeliveryStatusOpreation.AddScheduleAccountTermination(email, scheduleDate);
        }
        /// <summary>
        /// schedule a perioic recharge
        /// </summary>
        /// <param name="msisdn">Phone no that would be recharged.</param>
        /// <param name="rechargeTypeId">Scheduled by customer, scheduled by parent</param>
        /// <param name="scheduleDate">Date of the rechage</param>
        /// <returns></returns>
        public bool ScheduleRecharge(string msisdn,int rechargeTypeId,DateTime scheduleDate)
        {
            CheckDeliveryStatusOpreation checkDeliveryStatusOpreation = new CheckDeliveryStatusOpreation();
            return checkDeliveryStatusOpreation.ScheduleRecharge(msisdn, rechargeTypeId, scheduleDate);

        }
    }
}
