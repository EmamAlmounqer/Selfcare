using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace VMSA.Common.PropertyAttribute
{
    public class ConstraintViolationException: Exception
        {
            private string _reason;

            protected ConstraintViolationException(SerializationInfo info, StreamingContext context)
                : base(info, context)
            {
                _reason = info.GetString("reason");
            }

          
            public override void GetObjectData(SerializationInfo info, StreamingContext context)
            {
                info.AddValue("reason", _reason, typeof(string));
                base.GetObjectData(info, context);
            }
            public ConstraintViolationException(string reason)
            {
                _reason = reason;
            }

            public string Reason
            {
                get { return _reason; }
                set { _reason = value; }
            }
        }
}
