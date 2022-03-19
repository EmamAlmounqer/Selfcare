using System;
using System.Runtime.Serialization;
using LP.Core.Utilities.Common;

namespace LP.Core.Utilities.Exceptions
{
    [Serializable]
    public class DBCViolationException : BaseException
    {
        private DBCConditionType type = DBCConditionType.Unknown;

        public DBCViolationException(string message, DBCConditionType type)
            : base(message)
        {
            this.type = type;
        }

        public DBCViolationException(string message, DBCConditionType type, Exception inner)
            : base(message, inner)
        {
            this.type = type;
        }

        protected DBCViolationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        public DBCConditionType Type
        {
            get { return type; }
        }
    }
}