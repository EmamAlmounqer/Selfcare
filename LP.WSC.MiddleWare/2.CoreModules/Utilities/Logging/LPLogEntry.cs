using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Serialization;

namespace LP.Core.Utilities.Logging
{
    [Serializable]
    [DataContract]
    public class LPLogEntry
    {
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public DateTime Timestamp { get; set; }
        [DataMember]
        public string Message { get; set; }
        [DataMember]
        public string Category { get; set; }
        [DataMember]
        public int Priority { get; set; }
        [DataMember]
        public int EventId { get; set; }
        [DataMember]
        public LPLogEntrySeverity Severity { get; set; }
        [DataMember]
        public string Title { get; set; }
        [DataMember]
        public string Machine { get; set; }
        [DataMember]
        public string ApplicationDomain { get; set; }
        [DataMember]
        public int ProcessId { get; set; }
        [DataMember]
        public string ProcessName { get; set; }
        [DataMember]
        public int Win32ThreadId { get; set; }
        [DataMember]
        public string ThreadName { get; set; }
        [DataMember]
        public string ExtendedProperties { get; set; }
        [DataMember]
        public string OriginalEntry { get; set; }

        public bool Deserialize(string text, string source)
        {
            try
            {
                this.Source = source;
                this.OriginalEntry = text;

                int startIndex = 0;
                int endIndex = 0;

                this.Timestamp = DateTime.Parse(ReadProperty(text, "Timestamp:", Environment.NewLine, ref startIndex, ref endIndex));
                this.Message = ReadProperty(text, "Message:", Environment.NewLine + "Category:", ref startIndex, ref endIndex);
                this.Category = ReadProperty(text, "Category:", Environment.NewLine, ref startIndex, ref endIndex);
                this.Priority = int.Parse(ReadProperty(text, "Priority:", Environment.NewLine, ref startIndex, ref endIndex));
                this.EventId = int.Parse(ReadProperty(text, "EventId:", Environment.NewLine, ref startIndex, ref endIndex));
                this.Severity = (LPLogEntrySeverity)Enum.Parse(typeof(LPLogEntrySeverity), ReadProperty(text, "Severity:", Environment.NewLine, ref startIndex, ref endIndex));
                this.Title = ReadProperty(text, "Title:", Environment.NewLine, ref startIndex, ref endIndex);
                this.Machine = ReadProperty(text, "Machine:", Environment.NewLine, ref startIndex, ref endIndex);
                this.ApplicationDomain = ReadProperty(text, "Application Domain:", Environment.NewLine, ref startIndex, ref endIndex);
                this.ProcessId = int.Parse(ReadProperty(text, "Process Id:", Environment.NewLine, ref startIndex, ref endIndex));
                this.ProcessName = ReadProperty(text, "Process Name:", Environment.NewLine, ref startIndex, ref endIndex);
                this.Win32ThreadId = int.Parse(ReadProperty(text, "Win32 Thread Id:", Environment.NewLine, ref startIndex, ref endIndex));
                this.ThreadName = ReadProperty(text, "Thread Name:", Environment.NewLine, ref startIndex, ref endIndex);
                this.ExtendedProperties = ReadProperty(text, "Extended Properties:", Environment.NewLine, ref startIndex, ref endIndex);
                
                //Take only the first line and charCount characters of the message..
                int charCount = 79;
                int msgIndex = this.Message.IndexOf(Environment.NewLine);
                
                if (msgIndex != -1)
                {
                    if (msgIndex > charCount)
                    {
                        this.Message = this.Message.Substring(0, charCount) + " ...";
                    }
                    else
                    {
                        this.Message = this.Message.Substring(0, msgIndex);
                    }
                }
                else
                {
                    if (this.Message.Length > charCount)
                    {
                        this.Message = this.Message.Substring(0, charCount) + " ...";
                    }
                }

                //fix the time to be in local format..
                this.Timestamp = this.Timestamp.ToLocalTime();

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string ReadProperty(string text, string propertyName, string endSeparator, 
            ref int startIndex, ref int endIndex)
        {
            string value = string.Empty;

            startIndex = text.IndexOf(propertyName, startIndex);
            if (startIndex == -1) throw new Exception("Invalid LogEntry text");
            startIndex += propertyName.Length;
            endIndex = text.IndexOf(endSeparator, startIndex);
            if (endIndex == -1) throw new Exception("Invalid LogEntry text");
            value = text.Substring(startIndex, endIndex - startIndex);
            startIndex = endIndex;

            return value.Trim();
        }
    }

    [Serializable]
    [DataContract]
    public enum LPLogEntrySeverity
    {
        [EnumMember]
        All = 1,
        [EnumMember]
        Error = 2,
        [EnumMember]
        Warning = 4,
        [EnumMember]
        Information = 8,
        [EnumMember]
        Verbose = 16
    }
}
