using LP.Core.Utilities.Logging;
using LP.WSC.Core.SessionsManagement;
using LP.WSC.Core.TraccarProxy;
using LP.WSC.DataAccess;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters;
using System.Web;
using VMSA.Common.AuditLog;
using MethodTrace = VMSA.Common.AuditLog.MethodTrace;

namespace LP.WSC.Micro.Tygo.API.V1.Auditing
{
    public class Audit : IDisposable
    {
        private static readonly bool _auditEnabled = false;
        private static readonly bool _applicationRequiresAuthentication = true;
        private static readonly string _application = "Unknown";

        private bool _isDisposed = false;


        private Func<Object> _getReturnParameter;
        private string _returnMessage = string.Empty;

        private Dictionary<string, object> _headersParams = new Dictionary<string, object>();
        private Dictionary<string, object> _requestParams = new Dictionary<string, object>();
        private Dictionary<string, object> _responseParams = new Dictionary<string, object>();
        private static readonly List<string> _headersToLog = "device-id".Split(',').ToList();
        private string _methodName = string.Empty;
        bool IsSuccess = false;
        int ResponseCode = 0;
        string ErrorMessage = "";
        private string _conversationID = string.Empty;
        private Stopwatch processStopwatch = new Stopwatch();
        private int? _RegID;
        private string _deviceId;


        static Audit()
        {
            try
            {
                if (!bool.TryParse(ConfigurationManager.AppSettings.Get("VMSA.Common.ErrorHandling.Audit.AuditEnabled"), out _auditEnabled))
                {
                    _auditEnabled = false;
                }
                if (!bool.TryParse(ConfigurationManager.AppSettings.Get("VMSA.Common.ErrorHandling.Audit.ApplicationRequiresAuthentication"), out _applicationRequiresAuthentication))
                {
                    _applicationRequiresAuthentication = true;
                }
                _application = ConfigurationManager.AppSettings.Get("VMSA.Common.ErrorHandling.Audit.Application");
                _headersToLog = ConfigurationManager.AppSettings.Get("VMSA.Common.ErrorHandling.Audit.HeadersToLog").Split(',').ToList();
            }
            catch (Exception ex)
            {
                LPLogger.Error("Audit encountered errors while initializing, review the next entry for details.");
                LPLogger.Error(ex);
            }
        }

        public Audit(Dictionary<string, object> parameters, Func<Object> getReturnParameter, string message = "",
            [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
            if (!_auditEnabled) return;
            processStopwatch.Start();
            _methodName = memberName;
            if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null)
            {
                _headersParams.Add("device-Id", HttpContext.Current.Request.Headers["device-Id"]);
                HttpClientContext.Add("device-Id", HttpContext.Current.Request.Headers["device-Id"]);
                _deviceId = HttpContext.Current.Request.Headers["device-Id"];

                _RegID = GetRegIdByDeviceId(_deviceId);
                HttpClientContext.Add("RegId", _RegID);
               
            }
            _requestParams = parameters;
        }

        public void NotifyProgress(string message, Dictionary<string, object> parameters = null,
            [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
            if (!_auditEnabled) return;
            _methodName = memberName;
            _responseParams = parameters;
        }

        public void NotifyError(string message, Dictionary<string, object> parameters = null,
            [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
            _responseParams.Add("Error", message);
        }

        public void NotifyOutputParameters(Dictionary<string, object> parameters, string outputParametersMessage = "",
            [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
            if (!_auditEnabled) return;
            _methodName = memberName;
            _responseParams = parameters;

            dynamic Params;
            parameters.TryGetValue("returnParam", out Params);
            IsSuccess = Params?.Response?.IsSuccess ?? false;

            if (!IsSuccess)
                IsSuccess = Params?.Response?.Code == 8 ? true : false;
            ResponseCode = Params?.Response?.Code ?? 0;
            ErrorMessage = Params?.Response?.ErrorMessage ?? null;

        }

        public void NotifyReturnParameter(Func<Object> getReturnParameter, string returnMmessage = "")
        {
            if (!_auditEnabled) return;

            _getReturnParameter = getReturnParameter;
            _returnMessage = returnMmessage;
            _responseParams.Add("ReturnMessage", returnMmessage);
            _responseParams.Add("GetReturnParameter", getReturnParameter);
        }

        public void Dispose()
        {
           
            if (!_isDisposed)
            {
                if (_auditEnabled)
                {
                    processStopwatch.Stop();
                    try
                    {
                        string headers = GetJosn(_headersParams);
                        string request = GetJosn(_requestParams);
                        string response = GetJosn(_responseParams);
                        using (AuditLogEntities context = new AuditLogEntities())
                        {
                            context.MethodTraces.Add(new MethodTrace()
                            {

                                ConversationID = _conversationID,
                                Headers = headers,
                                Name = _methodName,
                                Request = request ?? "",
                                Response = response ?? "",
                                TimeElapsed = (int)processStopwatch.ElapsedMilliseconds,
                                Timestamp = DateTime.Now,
                                Application = _application,
                                IsSuccess = IsSuccess,
                                ResponseCode = ResponseCode,
                                ErrorMessage = ErrorMessage,
                                RegID = _RegID == null? GetRegIdByDeviceId(_deviceId) : _RegID
                            });
                            context.SaveChanges();
                        }

                    }
                    catch (Exception ex)
                    {
                        LPLogger.Error(ex);
                    }
                }

                _isDisposed = true;
                _headersParams = _requestParams = _responseParams = null;
            }

            GC.SuppressFinalize(this);
        }
        int? GetRegIdByDeviceId(string deviceId)
        {
            using (WSCEntities db = new WSCEntities())
            {
               return  db.Registration.Where(x => x.DeviceId == deviceId).FirstOrDefault()?.ID;
            }
        }
        string GetJosn(Dictionary<string, object> dic)
        {
            if (dic == null || dic.Count == 0)
            {
                return null;
            }
            string json = JsonConvert.SerializeObject(dic, Newtonsoft.Json.Formatting.None, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                TypeNameAssemblyFormat = FormatterAssemblyStyle.Simple
            });
            return json;
        }
    }
}