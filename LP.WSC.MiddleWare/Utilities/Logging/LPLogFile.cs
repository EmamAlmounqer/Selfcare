using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace LP.Core.Utilities.Logging
{
    public class LPLogFile
    {
        private static string[] LogEntrySeparator = null;

        private string _filePath = string.Empty;
        private string _source = string.Empty;

        static LPLogFile()
        {
            string header = ConfigurationManager.AppSettings["LP.Core.Utilities.Logging.LPLogFile.Header"];
            string footer = ConfigurationManager.AppSettings["LP.Core.Utilities.Logging.LPLogFile.Footer"];

            if (!string.IsNullOrEmpty(header) && !string.IsNullOrEmpty(footer))
            {
                LogEntrySeparator = new string[] { footer + Environment.NewLine + header + Environment.NewLine};
            }
            else
            {
                LogEntrySeparator = new string[] { "----------------------------------------" + 
                    Environment.NewLine + "----------------------------------------" + Environment.NewLine};
            }
        }

        public LPLogFile(string filePath, string source)
        {
            _filePath = filePath;
            _source = source;
        }

        public List<LPLogEntry> GetLogEntries(DateTime dateFrom, DateTime dateTo, LPLogEntrySeverity severity)
        {
            List<LPLogEntry> logEntryList = new List<LPLogEntry>();

            string content = string.Empty;
            using (System.IO.FileStream stream = System.IO.File.Open(_filePath, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))
            {
                using (System.IO.StreamReader reader = new System.IO.StreamReader(stream))
                {
                    content = reader.ReadToEnd();
                }
            }

            string[] entries = content.Split(LogEntrySeparator, StringSplitOptions.None);

            foreach (string entry in entries)
            {
                LPLogEntry logEntry = new LPLogEntry();
                if (logEntry.Deserialize(entry, _source))
                {
                    if (logEntry.Timestamp >= dateFrom && logEntry.Timestamp <= dateTo &&
                        (severity == LPLogEntrySeverity.All || severity == logEntry.Severity))
                    {
                        logEntryList.Add(logEntry);
                    }
                }
            }

            return logEntryList;
        }
    }
}
