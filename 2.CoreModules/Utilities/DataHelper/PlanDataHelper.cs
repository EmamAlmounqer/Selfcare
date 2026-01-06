using System;
using System.Text.RegularExpressions;

namespace LP.Core.Utilities.DataHelper
{
    /// <summary>
    /// Helper class for Plan Data
    /// </summary>
    public static class PlanDataHelper
    {
        /// <summary>
        /// Convert bytes to GB
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static long ConvertBytesToGB(double bytes) => Convert.ToInt64(bytes / (1024 * 1024 * 1024));
        /// <summary>
        /// Convert milliseconds to minutes
        /// </summary>
        /// <param name="milliseconds"></param>
        /// <returns></returns>
        public static long ConvertMilliSecondsToMinutes(double milliseconds) => Convert.ToInt64(milliseconds / 60000);
    }
}
