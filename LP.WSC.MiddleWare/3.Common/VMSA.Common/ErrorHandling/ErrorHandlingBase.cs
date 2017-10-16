using System.Configuration;
using System.Net.Mail;
using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using VMSA.Common.AuditLog;

namespace VMSA.Common.ErrorHandling
{
    public abstract class ErrorHandlingBase<BackendResultCode>
    {
        static private Dictionary<string, ResultCode> _internalResultCodes = new Dictionary<string, ResultCode>();

        private string _genericErrorCode = "1000";
        private string _constraintViolationExceptionErrorCode = "1001";
        private string _otrsSmtpHost = "10.249.31.248";
        private int _otrsSmtpPort = 25;
        private string _otrsEmailAddress = string.Empty;
        private string _otrsCategory = string.Empty;
        private string _otrsSenderEmailAddress = string.Empty;

        protected ErrorHandlingBase()
        {
            _genericErrorCode = GenericErrorCode;
            _constraintViolationExceptionErrorCode = ConstraintViolationExceptionErrorCode;

            AddErrorCode(_genericErrorCode, "Fatal internal error", "Review log files for more information", ResultCodeStatus.Failure);
            AddErrorCode(_constraintViolationExceptionErrorCode, "Property Constraint is violated", "", ResultCodeStatus.Failure);

            AddCustomErrorCodes();

            try
            {
                _otrsSmtpHost = ConfigurationManager.AppSettings["VMSA.Common.ErrorHandling.ErrorHandlingBase.TTSmtpHost"];
                _otrsSmtpPort = int.Parse(ConfigurationManager.AppSettings["VMSA.Common.ErrorHandling.ErrorHandlingBase.TTSmtpPort"]);
                _otrsEmailAddress = ConfigurationManager.AppSettings["VMSA.Common.ErrorHandling.ErrorHandlingBase.TTEmailAddress"];
                _otrsSenderEmailAddress = ConfigurationManager.AppSettings["VMSA.Common.ErrorHandling.ErrorHandlingBase.TTSenderEmailAddress"];
                _otrsCategory =
                    ConfigurationManager.AppSettings["VMSA.Common.ErrorHandling.ErrorHandlingBase.TTCategory"];
            }
            catch
            { }
        }

        protected void AddErrorCode(string errorCode, string message, string messageDetails, ResultCodeStatus resultStatus)
        {
            if (!_internalResultCodes.ContainsKey(errorCode))
            {
                _internalResultCodes.Add(errorCode, new ResultCode() { ErrorCode = errorCode, Message = message, MessageDetails = messageDetails, ResultStatus = resultStatus });
            }
        }

        public ResultCode GenericResultCode
        {
            get { return _internalResultCodes[_genericErrorCode]; }
        }

        public ResultCode GetResultCodeFromCustomCode(string errorCode)
        {
            if (_internalResultCodes.ContainsKey(errorCode))
            {
                return _internalResultCodes[errorCode];
            }
            else
            {
                try { LPLogger.Warning("Error code provided was not found in the internal dictionary. Error Code: " + errorCode); }
                catch { }

                return GenericResultCode;
            }
        }

        public ResultCode GetResultCodeFromException(Exception ex, ResultCodeStatus resultCodeStatus)
        {
            if (ex != null)
            {
                return new ResultCode() { ErrorCode = _genericErrorCode, Message = ex.Message, MessageDetails = ex.ToString(), ResultStatus = resultCodeStatus };
            }
            else
            {
                try { LPLogger.Warning("Exception provided was null!"); }
                catch { }

                return GenericResultCode;
            }
        }

        public ResultCode PublishResultCode(ResultCodeException rcEx, Audit auditObject = null, bool logResult = true,
            [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
            ResultCode resultCode = GetResultCodeFromCustomCode(rcEx.Code);

            if (!string.IsNullOrWhiteSpace(rcEx.ExtraDetails))
            {
                resultCode.MessageDetails = rcEx.ExtraDetails;
            }

            if (auditObject != null) auditObject.NotifyError(resultCode.ToString(), null, memberName, sourceFilePath, sourceLineNumber);

            if (logResult)
            {
                try
                {
                    if (resultCode.ResultStatus == ResultCodeStatus.SevereFailure)
                    {
                        LPLogger.SevereError(resultCode.ToString());
                    }
                    else
                    {
                        LPLogger.Error(resultCode.ToString());
                    }
                }

                catch { }
            }

            return resultCode;
        }

        public ResultCode PublishResultCode(VMSA.Common.PropertyAttribute.ConstraintViolationException cvEx, Audit auditObject = null, bool logResult = true,
            [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
            ResultCode resultCode = GetResultCodeFromCustomCode(_constraintViolationExceptionErrorCode);

            if (!string.IsNullOrWhiteSpace(cvEx.Reason))
            {
                resultCode.MessageDetails = cvEx.Reason;
            }

            if (auditObject != null) auditObject.NotifyError(resultCode.ToString(), null, memberName, sourceFilePath, sourceLineNumber);

            if (logResult)
            {
                try { LPLogger.Error(resultCode.ToString()); }
                catch { }
            }

            return resultCode;
        }

        public ResultCode PublishResultCode(Exception ex, ResultCodeStatus resultCodeStatus, Audit auditObject = null,
            [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
            if (auditObject != null) auditObject.NotifyError(ex.ToString(), null, memberName, sourceFilePath, sourceLineNumber);

            try
            {
                if (resultCodeStatus == ResultCodeStatus.SevereFailure)
                {
                    LPLogger.SevereError(ex);
                }
                else
                {
                    LPLogger.Error(ex);
                    //string message = " --------------------------------------------------------------- " + "\r\n";
                    //message += "Message: " + ex.Message + "\r\n";
                    //message +=  "Stack Trace: " + ex.StackTrace + "\r\n";

                    //if (ex.InnerException !=null)
                    //{
                    //    message += "Inner Message: " + ex.InnerException.Message;
                    //    message += "Inner Stack Trace: " + ex.StackTrace + "\r\n";
                    //}

                    //System.IO.File.AppendAllText(@"C:\Leadingpoint\Allied\Logs\log.txt", message);
                }
            }
            catch { }

            return GetResultCodeFromException(ex, resultCodeStatus);
        }

        public ResultCode GetResultCodeFromBackendResultCode(BackendResultCode backendResultCode)
        {
            if (backendResultCode != null)
            {
                return TranslateBackendResultCodeToResultCode(backendResultCode);
            }
            
            try { LPLogger.Warning("Backend result code provided was null!"); }
            catch { }

            return GenericResultCode;
        }

        public void RaiseTicket(string ticketDetails)
        {
            try
            {
                MailMessage mailMessage = new MailMessage();
                
                SmtpClient objSmtpClient = new SmtpClient(_otrsSmtpHost, _otrsSmtpPort) {UseDefaultCredentials = true};

                mailMessage.From = new MailAddress(_otrsSenderEmailAddress);
                mailMessage.To.Add(_otrsEmailAddress);
                mailMessage.Body = ticketDetails;
                mailMessage.Subject = _otrsCategory;
                mailMessage.IsBodyHtml = true;
                objSmtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                LPLogger.Error(ex);
            }
        }

        protected abstract string GenericErrorCode { get; }
        protected abstract string ConstraintViolationExceptionErrorCode { get; }

        protected abstract void AddCustomErrorCodes();

        protected abstract ResultCode TranslateBackendResultCodeToResultCode(BackendResultCode backendResultCode);
    }
}
