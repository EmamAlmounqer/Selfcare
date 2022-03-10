using System;
using System.ServiceModel;
using LP.Core.Utilities.Logging;
using System.Runtime.Serialization;

namespace LP.Core.Utilities.Exceptions
{
    [Serializable]
    public class LPBizException : ApplicationException 
    {
        public const string GenericCode = "-1";
        private string _code;
        private string _message;

        protected LPBizException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            _code = info.GetString("code");
            _message = info.GetString("message");
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("code", _code, typeof(string));
            info.AddValue("message", _message, typeof(string));
            base.GetObjectData(info, context);
        }

        public LPBizException(string code, string message)
        {
            _code = code;

            _message = message;
        }


        //To be used for the UI errors -- read from the resource file directly 
        public LPBizException(string code)
        {
            _code = code;
        }


        public LPBizException(FaultException faultExp)
        {
            _code = faultExp.Code.Name;

            _message = faultExp.Message;
        }

        public LPBizException(Exception ex)
        {
            _code = GenericCode;

            _message = ex.Message;
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }

        public new string Message
        {
            get { return _message; }
            set { _message = value; }
        }

        public void PuplishFault()
        {
            LPLogger.Error(this);
            throw new FaultException(_message, new FaultCode(_code));
        }

        public static void PuplishGenericFault(Exception ex)
        {
            LPLogger.Error(ex);
            throw new FaultException(ex.Message, new FaultCode(GenericCode));
        }

        public static void PuplishGenericFault(string message, string code)
        {
            LPLogger.Error(message);
            throw new FaultException(message, new FaultCode(code));
        }
    }
}