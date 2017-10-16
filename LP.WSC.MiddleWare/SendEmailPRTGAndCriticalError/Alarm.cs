using LP.WSC.Core.NotificationIntegration;
using LP.WSC.DataAccess;
using LP.WSC.Micro.DataContract.SendEmailPRTGAndCriticalError;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LP.WSC.Micro.SendEmailPRTGAndCriticalError
{
    public static class Alarm
    {
        private static ReaderWriterLockSlim _readWriteLock = new ReaderWriterLockSlim();
        public static AlarmFluent Initialize(IntegrationChannel channel, IntegrationAPIName apiName, DataContract.SendEmailPRTGAndCriticalError.Type errorType, [CallerMemberName] string caller = null)
        {
            return new AlarmFluent(caller, channel, apiName, _readWriteLock, errorType);
        }
    }
    public class AlarmFluent
    {
        private string _callerMemeberName;
        private IntegrationChannel _channelName;
        private IntegrationAPIName _apiName;
        private DataContract.SendEmailPRTGAndCriticalError.Type _errorType;
        private static ReaderWriterLockSlim _readWriteLock = new ReaderWriterLockSlim();
        private static bool AddErrorDetails = Convert.ToBoolean(ConfigurationManager.AppSettings["AddErrorDetails"] ?? "true");
        private static int eventID = Convert.ToInt16(ConfigurationManager.AppSettings["SystemExceptionsEventID"] ?? "163".ToString());
        private static string EmailsList = ConfigurationManager.AppSettings["EmailsReceiver"];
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
        public AlarmFluent(string callerMamberName, IntegrationChannel channelName, IntegrationAPIName apiName, ReaderWriterLockSlim readWriteLock, DataContract.SendEmailPRTGAndCriticalError.Type errorType)
        {
            _callerMemeberName = callerMamberName;
            _readWriteLock = readWriteLock;
            _channelName = channelName;
            _apiName = apiName;
            _errorType = errorType;
        }
        public bool RiseAlarm(string exception, string code, string message, int? regId, params Expression<Func<object>>[] inputParameters)
        {
            _readWriteLock.EnterWriteLock();
            try
            {
                StringBuilder sb = new StringBuilder();
                string Message = string.Empty;
                using (WSCEntities db = new WSCEntities())
                {
                    SevereErrorNotification errorMessage = db.SevereErrorNotification.FirstOrDefault(p => p.ID == (int)_apiName && p.IsActive && p.SendEmail);
                    if (errorMessage != null)
                    {
                        Message = string.Format(errorMessage.Message, code, message, regId);
                        sb.AppendLine("Message=" + Message);
                        sb.AppendLine("DateTime=" + DateTime.Now.ToString());
                        sb.AppendLine("MethodName=" + _callerMemeberName);
                        sb.AppendLine("Channel=" + _channelName);
                        sb.AppendLine("Server=" + GetCurrentHostIP());
                        sb.AppendLine("InputParameters:");
                        foreach (var item in inputParameters)
                        {
                            var name = GetExpressionName(item);
                            var value = GetExpressionValue(item);
                            sb.Append(name + "=" + value);
                        }
                        if (errorMessage.IncludeException)
                        {
                            sb.AppendLine("ErrorDetails:");
                            sb.AppendLine("ErrorMessage=" + exception);
                            // sb.AppendLine("ErrorTrace=" + FlattenException(exception));
                            sb.Append("----------------------------------------------------------------------");
                        }
                        if (_errorType == DataContract.SendEmailPRTGAndCriticalError.Type.generalError)
                        {
                            LP.WSC.Core.NotificationContract.PostEventData postEventData = new LP.WSC.Core.NotificationContract.PostEventData();
                            postEventData.EventParam = new List<LP.WSC.Core.NotificationContract.EventParam>();
                            postEventData.EventParam.Add(new LP.WSC.Core.NotificationContract.EventParam() { Name = "SystemFaultException", Value = sb.ToString() });
                            Core.Utilites.CommonUtilites CommonUtilitesobj = new Core.Utilites.CommonUtilites();
                            bool SendNotification = CommonUtilitesobj.SendEmailCriticalError(eventID, EmailsList, postEventData);

                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LP.WSC.Core.Logs.Logs.IntegrationError("Alarm", "Alarm throw exception " + ex);
                return false;
            }
            finally
            {
                _readWriteLock.ExitWriteLock();
            }
        }
        public static string GetExpressionName<T>(Expression<Func<T>> memberExpression)
        {
            MemberExpression _memberExpression;
            Expression bodyType = memberExpression.Body;
            if (bodyType is MemberExpression)
            {
                _memberExpression = ((MemberExpression)memberExpression.Body);
            }
            else if (bodyType is UnaryExpression)
            {
                UnaryExpression unaryExpression = (UnaryExpression)memberExpression.Body;
                _memberExpression = ((MemberExpression)unaryExpression.Operand);

            }
            else
            {
                throw new Exception("Expression type unknown.");
            }
            return _memberExpression.Member.Name;
        }
        public static object GetExpressionValue<T>(Expression<Func<T>> memberExpression)
        {
            return memberExpression.Compile();
        }
        public static string FlattenException(System.Exception exception)
        {
            var stringBuilder = new StringBuilder();
            while (exception != null)
            {
                stringBuilder.AppendLine(exception.Message).AppendLine(exception.StackTrace);
                exception = exception.InnerException;
            }
            return stringBuilder.ToString();
        }
    }
}
