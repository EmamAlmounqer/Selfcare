using LP.WSC.Core.General;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Serialization;
using System.Runtime.Remoting.Messaging;

namespace LP.WSC.Core.Logs
{

    public enum LogsType
    {
        Exception,
        IntegrationError,
        Information
    }

    public static class Logs
    {
        public static void Error(Exception exception, object data = null)
        {
            using (LogsEntities db = new LogsEntities())
            {
                string InvokedMethodName = ClientContext.InvokedMethodName();
                if (string.IsNullOrEmpty(InvokedMethodName) && !string.IsNullOrEmpty(HttpClientContext.Get("MethodName")))
                    InvokedMethodName = (string)HttpClientContext.Get("MethodName");

                StringBuilder details = new StringBuilder("");
                string message = exception?.Message;
                details.Append(exception?.ToString());
                exception = exception?.InnerException;

                while (exception != null)
                {
                    details.AppendLine("-----------------------------------------------");
                    details.AppendLine("Inner exception:");
                    details.Append(exception.ToString());

                    exception = exception.InnerException;
                }
                Log LogObj = new Log();
                //LogObj.Channel = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"] ?? "";
                LogObj.Channel = (string)HttpClientContext.Get("ChannelID") ?? "";
                LogObj.DateTime = DateTime.Now;
                LogObj.Server = System.Environment.MachineName;
                //LogObj.SessionID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionId"];
                LogObj.SessionID = (string)HttpClientContext.Get("SessionId");
                if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                {
                    LogObj.RegID = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                }
                LogObj.Source = String.IsNullOrEmpty(InvokedMethodName)?  String.Empty : InvokedMethodName;
                LogObj.Message = !string.IsNullOrEmpty(message) ? message : "";
                LogObj.Details = details.ToString();
                LogObj.Type = LogsType.Exception.ToString();
                LogObj.Data = ToXML(data);
                db.Log.Add(LogObj);
                db.SaveChanges();
            }
        }
        public static void Information(string message, string invokedMethodName, object data = null)
        {
            using (LogsEntities db = new LogsEntities())
            {
                string _InvokedMethodName = ClientContext.InvokedMethodName();
                if (string.IsNullOrEmpty(_InvokedMethodName) && !string.IsNullOrEmpty(HttpClientContext.Get("MethodName")))
                    _InvokedMethodName = (string)HttpClientContext.Get("MethodName");

                StringBuilder details = new StringBuilder("");

                Log LogObj = new Log();
                //LogObj.Channel = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"] ?? "";
                LogObj.Channel = (string)HttpClientContext.Get("ChannelID") ?? "";
                LogObj.DateTime = DateTime.Now;
                LogObj.Server = System.Environment.MachineName;
                //LogObj.SessionID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionId"];
                LogObj.SessionID = (string)HttpClientContext.Get("SessionId");
                if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                {
                    LogObj.RegID = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                }
                LogObj.Source = string.IsNullOrWhiteSpace(_InvokedMethodName) ? invokedMethodName : _InvokedMethodName;
                LogObj.Message = message;
                LogObj.Details = details.ToString();
                LogObj.Type = LogsType.Information.ToString();
                LogObj.Data = ToXML(data);
                db.Log.Add(LogObj);
                db.SaveChanges();
            }
        }

        public static void IntegrationError(string methodName, string details, object data = null)
        {

            Log LogObj = null;
            using (LogsEntities db = new LogsEntities())
            {
                LogObj = new Log();
                string InvokedMethodName = ClientContext.InvokedMethodName();
                try
                {
                    if (string.IsNullOrEmpty(InvokedMethodName) && HttpContext.Current.Items["MethodName"] != null)
                        InvokedMethodName = HttpContext.Current.Items["MethodName"].ToString();
                }
                catch
                {
                    InvokedMethodName = methodName;
                }
                if(InvokedMethodName==null)
                {
                    InvokedMethodName = methodName;
                }
                LogObj.Channel = (string)HttpClientContext.Get("ChannelID")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ChannelID"]*/ ?? "";
                LogObj.DateTime = DateTime.Now;
                LogObj.Server = GetCurrentHostIP();
                //LogObj.SessionID = (string)HttpClientContext.Get("SessionId")/*System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["SessionId"]*/;
                //if (LogObj.SessionID != "")
                //{
                //    if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                //    {
                //        LogObj.RegID = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                //    }
                //}
                //else
                //{
                //    LogObj.RegID = int.Parse(HttpClientContext.Get("RegId"));
                //}
                LogObj.SessionID = (string)HttpClientContext.Get("SessionId");
                if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                {
                    LogObj.RegID = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                }
                LogObj.Source = InvokedMethodName;
                LogObj.Message = "Error while Call: " + methodName;
                LogObj.Details = details;
                LogObj.Type = LogsType.IntegrationError.ToString();
                LogObj.Data = ToXML(data);
                db.Log.Add(LogObj);
                db.SaveChanges();
            }
        }

        public static string ToXML(object data)
        {
            if (data != null)
            {
                try
                {
                    var stringwriter = new System.IO.StringWriter();
                    var serializer = new XmlSerializer(data.GetType());
                    serializer.Serialize(stringwriter, data);
                    return stringwriter.ToString();
                }
                catch
                {
                    return data.ToString();

                }
            }
            return string.Empty;
        }

        public static string GetCurrentHostIP()
        {
            string serverName = Dns.GetHostName();
            var hostEntry = Dns.GetHostEntry(serverName).AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);

            if (hostEntry != null)
            {
                return hostEntry.ToString();
            }
            else
            {
                return serverName;
            }
        }

        public static void CourierErrorLogs(string methodName, string message, object data = null)
        {
            CustomerDelivaryErrors LogObj = new CustomerDelivaryErrors();
            using (LogsEntities db = new LogsEntities())
            {
                LogObj.DateTime = DateTime.Now;
                LogObj.Server = System.Environment.MachineName;
                if (LP.WSC.Core.SessionsManagement.ClientContext.Instance != null && LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"] != null)
                {
                    LogObj.RegId = int.Parse(LP.WSC.Core.SessionsManagement.ClientContext.Instance["RegId"]);
                }
                LogObj.Source = methodName;
                LogObj.Message = message;
                LogObj.Data = ToXML(data);
                db.CustomerDelivaryErrors.Add(LogObj);
                db.SaveChanges();
            }
        }

        public static void ESBErrorLogs(string methodName, string message, object data = null)
        {
            Log LogObj = new Log();
            using (LogsEntities db = new LogsEntities())
            {
                LogObj.DateTime = DateTime.Now;
                LogObj.Server = System.Environment.MachineName;
                LogObj.Source = methodName;
                LogObj.Message = message;
                LogObj.Data = ToXML(data);
                LogObj.Type = "ESB";
                db.Log.Add(LogObj);
                db.SaveChanges();
            }
        }
        public static void PaymentCallBack(string methodName, string message, object data = null)
        {
            Log LogObj = new Log();
            using (LogsEntities db = new LogsEntities())
            {
                LogObj.DateTime = DateTime.Now;
                LogObj.Server = System.Environment.MachineName;
                LogObj.Source = methodName;
                LogObj.Message = message;
                LogObj.Data = ToXML(data);
                LogObj.Type = "PaymentCallBack";
                db.Log.Add(LogObj);
                db.SaveChanges();
            }
        }
    }

    public enum Type
    {
        input,
        output

    }
}

