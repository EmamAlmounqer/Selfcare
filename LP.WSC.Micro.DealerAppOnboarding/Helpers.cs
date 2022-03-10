using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace LP.WSC.Micro.DealerAppOnboarding
{
    /// <summary>
    /// Helpers
    /// </summary>
    public static class Helpers
    {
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
    }
}