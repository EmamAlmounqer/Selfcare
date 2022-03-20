using LP.Core.Utilities.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace VMSA.Common.ErrorHandling
{
    [Serializable]
    public class ResultCodeException : Exception
    {
        private string _code;
        private string _extraDetails = "";

        protected ResultCodeException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            _code = info.GetString("code");
            _extraDetails = info.GetString("extraDetails");
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("code", _code, typeof(string));
            info.AddValue("extraDetails", _extraDetails, typeof(string));
            base.GetObjectData(info, context);
        }

        public ResultCodeException(string code, string extraDetails = "")
        {
            _code = code;
            _extraDetails = extraDetails;
        }

        public string ExtraDetails
        {
            get { return _extraDetails; }
            set { _extraDetails = value; }
        }

        public string Code
        {
            get { return _code; }
            set { _code = value; }
        }
    }
}
