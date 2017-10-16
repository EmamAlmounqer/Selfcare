using System;
using System.Runtime.Serialization;

namespace LP.WSC.BusinessLogic.Modules.WSCExceptions
{
    /// <summary>
    /// Custom exception thrown when there is an error in connecting to Nobill System.
    /// </summary>
    [Serializable]
    public class NobillConnectionException : Exception
    {
        public string ExceptionMsg;

        public NobillConnectionException()
        {
        }

        protected NobillConnectionException(SerializationInfo info,
                                                   StreamingContext context)
            : base(info, context)
        {
        }
    }

    /// <summary>
    /// Custom exception thrown when there is an error in connecting to WSC Database server.
    /// </summary>
    [Serializable]
    public class WSCDatabaseConnectionException : Exception
    {
        public string ExceptionMsg;

        public WSCDatabaseConnectionException()
        {
        }

        protected WSCDatabaseConnectionException(SerializationInfo info,
                                                   StreamingContext context)
            : base(info, context)
        {
        }
    }

    /// <summary>
    /// Custom exception thrown when there is an error in raising trouble ticket to FAS TTS web service.
    /// </summary>
    [Serializable]
    public class TroubleTicketRaiseException : Exception
    {
        public string ExceptionMsg;

        public TroubleTicketRaiseException()
        {
        }

        protected TroubleTicketRaiseException(SerializationInfo info,
                                                   StreamingContext context)
            : base(info, context)
        {
        }
    }
}