using System;
using System.Web;

namespace LP.CMS.UI
{
    [Serializable]
    public class InfoException : HttpException
    {
        public InfoException()
        {
        }

        public InfoException(string message)
            : base(message)
        {
        }

        public InfoException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }

    [Serializable]
    public class TraceException : HttpException
    {
        public TraceException()
        {
        }

        public TraceException(string message)
            : base(message)
        {
        }

        public TraceException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}