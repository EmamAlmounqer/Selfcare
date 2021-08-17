using System;
using System.ComponentModel;
using System.Net;
using System.Web;

namespace LP.CMS.UI
{
    public class ElmahFile
    {
        public static string WebAPiLogLevel()
        {
            //advanced
            //basic
            //none
            var retval = System.Web.Configuration.WebConfigurationManager.AppSettings["WebAPiLogLevel"];
            if (retval == null) retval = "trace";
            return retval;
        }

        public static void WriteCustomeExceptionToElmah(string source, string userName, string Message, string Detail)
        {
            Message = Message.Length == 0 ? "WebAPI Error 499 " : Message;
            WarningException ex = new WarningException(Detail);
            WriteToElmah(userName, Message, Detail, (HttpStatusCode)499, source, ex);
        }

        public static void WriteCustomeExceptionToElmah(string source, string userName, string Message, string Detail, HttpStatusCode StatusCode)
        {
            Message = Message.Length == 0 ? StatusCode.ToString() : Message;
            WarningException ex = new WarningException(Detail);
            WriteToElmah(userName, Message, Detail, StatusCode, source, ex);
        }

        public static void WriteInfoToElmah(string source, string userName, string Message, string Detail)
        {
            if (ElmahFile.WebAPiLogLevel() == "trace" || ElmahFile.WebAPiLogLevel() == "info")
            {
                Message = Message.Length == 0 ? "Info" : Message;
                Detail = Detail.Length == 0 ? Message : Detail;
                Detail = Detail + "\n" + Environment.StackTrace;
                InfoException ex = new InfoException(Detail);
                WriteToElmah(userName, Message, Detail, (HttpStatusCode)0, source, ex);
            }
        }

        public static void WriteAPILogToElmah(string source, string userName, string Message, string Detail, HttpStatusCode StatusCode)
        {
            TraceException ex = new TraceException(Detail);
            WriteToElmah(userName, Message, Detail, StatusCode, source, ex);
        }

        private static void WriteToElmah(string userName, string Message, string Detail, HttpStatusCode StatusCode, string source, Exception ex)
        {
           //// Elmah.Error e = new Elmah.Error(ex);

           // e.Message = Message;
           // e.User = userName;
           // e.Detail = Detail.Length == 0 ? e.Message : Detail;
           // e.StatusCode = (int)StatusCode;
           // e.Source = source;
           // // if (isApliLog) e.HostName = e.HostName + ".WEBAPILOG";
           // Elmah.ErrorLog.GetDefault(HttpContext.Current).Log(e);
        }

        public static DateTime CovertToDateTime(long UTCDateTime)
        {
            DateTime start = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime Retval = start.AddMilliseconds(UTCDateTime).ToLocalTime();
            return Retval;
        }
    }
}