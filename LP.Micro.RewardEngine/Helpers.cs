using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace LP.WSC.Micro.ExternalApis
{
    /// <summary>
    /// Helpers
    /// </summary>
    public static class Helpers
    {
        private static int nextSpinTime_Hours = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NextSpinTime.Hours"));
        private static int nextSpinTime_Minutes = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NextSpinTime.Minutes"));
        private static int nextSpinTime_Seconds = Convert.ToInt32(ConfigurationManager.AppSettings.Get("NextSpinTime.Seconds"));
        /// <summary>
        /// Check if input string is email address
        /// </summary>
        /// <param name="email">Input string with email address</param>
        /// <returns></returns>
        public static bool IsValidEmailAddress(string email)
        {
            try
            {
                var mailAddress = new MailAddress(email);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
        public static bool RedeemRewardEnable(DateTime lastRedeemDate)
        {
            DateTime now = DateTime.Now;

            //if the customer has no RewardHistory, so he can spin the wheel any time
            if (lastRedeemDate == DateTime.MinValue)
                return true;

            TimeSpan duration = new TimeSpan(nextSpinTime_Hours, nextSpinTime_Minutes, nextSpinTime_Seconds);
            DateTime nextSpinTime = lastRedeemDate.Add(duration);

            if (now >= nextSpinTime)
                return true;

            TimeSpan remainingTime = nextSpinTime.Subtract(now);

            if (now < nextSpinTime)
                return false;

            return false;
        }
    }
}