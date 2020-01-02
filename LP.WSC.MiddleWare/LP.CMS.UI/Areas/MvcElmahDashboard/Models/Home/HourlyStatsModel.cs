using System;
using System.Collections.Generic;

namespace LP.CMS.UI.Areas.MvcElmahDashboard.Models.Home
{
    public class HourlyStatsModel
    {
        public HourlyStatsModel()
        {
            this.AppHourlyErrorsCounters = new Dictionary<string, int[]>();
            this.AppHourlyTraceCounters = new Dictionary<string, int[]>();
        }

        public DateTime Timestamp { get; set; }

        public DateTime RangeStart { get; set; }

        public DateTime RangeEnd { get; set; }

        public int[] HourlyErrorsCounters { get; set; }

        public int[] HourlyTraceCounters { get; set; }

        public List<Code.ElmahErrorItem> LastHourErrors { get; set; }

        public List<Code.ElmahErrorItem> LastHourTrace { get; set; }

        public Dictionary<string, int[]> AppHourlyErrorsCounters { get; set; }

        public Dictionary<string, int[]> AppHourlyTraceCounters { get; set; }

        public int SampleLogCount { get; set; }
    }
}