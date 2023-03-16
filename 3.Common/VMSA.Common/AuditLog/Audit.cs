using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using LP.Core.Utilities.ExtensionMethods;
using System.Threading;
using LP.Core.Utilities.Serialization;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;
using VMSA.Common.ErrorHandling;
using System.Data;
using System.Diagnostics;
using Newtonsoft.Json;
using System.Runtime.Serialization.Formatters;
using System.Web;
using System.Collections;
//using LP.WSC.Core.SessionsManagement;

namespace VMSA.Common.AuditLog
{
    public class Audit : IDisposable
    {
        private static readonly bool _auditEnabled = false;
        private static readonly bool _applicationRequiresAuthentication = true;
        private static readonly string _application = "Unknown";

        private bool _isDisposed = false;

        private string _channelName = "Unknown";
        private string _channelIPAddress = string.Empty;

        private Func<Object> _getReturnParameter;
        private string _returnMessage = string.Empty;
        private string _returnMemberName = string.Empty;
        private string _returnSourceFilePath = string.Empty;

        //Ala'aldin : new params to have compacted logging
        private Dictionary<string, object> _headersParams = new Dictionary<string, object>();
        private Dictionary<string, object> _requestParams = new Dictionary<string, object>();
        private Dictionary<string, object> _responseParams = new Dictionary<string, object>();
        private static List<string> _headersToLog = "Virgin-Device-Id,APISessionId,UserIP,LoginId,SecTokn,ChannelID,AppVersion".Split(',').ToList();
        private string _methodName = string.Empty;
        bool IsSuccess = false;
        int ResponseCode = 0;
        string ErrorMessage = "";
        private string _conversationID = string.Empty;
        private Stopwatch processStopwatch = new Stopwatch();
        private int _RegID;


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
                _headersToLog = ConfigurationManager.AppSettings.Get("VMSA.Common.ErrorHandling.Audit.HeadersToLog").Split(',').ToList() ; 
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
            //if (System.Web.HttpContext.Current != null && System.Web.HttpContext.Current.Request != null)
            //{
            //    //if (_applicationRequiresAuthentication)
            //    //{
            //    //    _headersParams.Add("Channel", HttpContext.Current.Items["Channel"]);
            //    //}
            //    //else
            //    //{
            //    _headersParams.Add("Channel", HttpContext.Current.Items["Channel"]);
            //    //}
            //    _headersParams.Add("IPAddress", HttpContext.Current.Items["Channel"]);
            //}

            _headersToLog.ForEach(p => { _headersParams.Add(p, HttpContext.Current.Items[p] ?? ""); });

            try
            {
                _conversationID = System.ServiceModel.Web.WebOperationContext.Current.IncomingRequest.Headers["ConversationID"];
            }
            catch { }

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
            if (_methodName != "FamilyPendingReservation" && _methodName != "RegisterBYMSISDN" &&_methodName != "AvailableTopupDenominations"&& _methodName != "CheckCredentials" && _methodName != "AvailableEventsPromotion" && _methodName != "PlanShareUpdate"&& _methodName != "IsCustomerDownloadedApp" && _methodName != "CheckPromoCodeV2")
            {
                IsSuccess = Params?.Response?.IsSuccess ?? false;



                if (!IsSuccess)
                    IsSuccess = Params?.Response?.Code == 8 ? true : false;
                ResponseCode = Params?.Response?.Code ?? 0;
                ErrorMessage = Params?.Response?.ErrorMessage ?? null;
            }

            dynamic result = JsonConvert.DeserializeObject(JsonConvert.SerializeObject(HttpContext.Current.Items[HttpContext.Current.Items["APISessionId"] + "Session"]));
            if (result!=null)
            {
                for (int i = 0; i < result["WSCSession"].Count; i++)
                {
                    if (result["WSCSession"][i]["Id"] == "RegId")
                    {
                        _headersParams.Add("RegId", result["WSCSession"][i]["value"]);
                        _RegID = result["WSCSession"][i]["value"];
                    }
                    else if (result["WSCSession"][i]["Id"] == "Email")
                        _headersParams.Add("Email", result["WSCSession"][i]["value"]);
                }
            }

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
            //int regId = Convert.ToInt32(ClientContext.Instance["RegId"]);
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
                                RegID = _RegID,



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
