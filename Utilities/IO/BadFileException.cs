using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.Core.Utilities.IO
{
    [Serializable]
    public class BadFileException : Exception
    {
        private string _fileName = string.Empty;
        private string _reason = string.Empty;
        private string _extraDetails = string.Empty;

        public string Reason
        {
            get { return _reason; }
        }

        public string FileName
        {
            get { return _fileName; }
        }

        public string ExtraDetails
        {
            get { return _extraDetails; }
            set { _extraDetails = value; }
        }

        public BadFileException(string reason, string fileName, string extraDetials = "")
        {
            _reason = reason;
            _fileName = fileName;
            _extraDetails = extraDetials;
        }

        protected BadFileException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            _reason = info.GetString("reason");
            _fileName = info.GetString("fileName");
            _extraDetails = info.GetString("extraDetails");
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("reason", _reason, typeof(string));
            info.AddValue("fileName", _fileName, typeof(string));
            info.AddValue("extraDetails", _extraDetails, typeof(string));
            base.GetObjectData(info, context);
        }

    }
}
