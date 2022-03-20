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
    [DataContract]
    public class ResultCode
    {
        [DataMember]
        public string ErrorCode;
        [DataMember]
        public string Message;
        [DataMember]
        public string MessageDetails;
        [DataMember]
        public ResultCodeStatus ResultStatus;

        public override string ToString()
        {
            string message = "ErrorCode: " + ErrorCode + Environment.NewLine;
            message += "Message: " + Message + Environment.NewLine;
            message += "MessageDetails: " + MessageDetails + Environment.NewLine;
            message += "ResultStatus: " + ResultStatus.ToString();
             return message;
        }
    }

    [Serializable]
    [DataContract]
    public enum ResultCodeStatus
    {
        [EnumMember]
        Success = 1,
        [EnumMember]
        Failure,
        [EnumMember]
        RetryLater,
        [EnumMember]
        SevereFailure
    }

}
