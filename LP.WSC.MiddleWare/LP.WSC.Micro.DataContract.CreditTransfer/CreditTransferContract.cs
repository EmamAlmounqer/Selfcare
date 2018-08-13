using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.CreditTransfer
{
    [Serializable]
    [DataContract]
    public class CreditTransferOTPRequest
    {
        [DataMember]
        public decimal Amount { get; set; }
        [DataMember]
        public string TransferTo { get; set; }
    }
    [Serializable]
    [DataContract]
    public class CreditTransferRequest : CreditTransferOTPRequest
    {
        [DataMember]
        public string VerificationCode { get; set; }
    }
    [Serializable]
    [DataContract]
    public class VerificationResult : ReturnResponse
    {


    }
    [Serializable]
    [DataContract]
    public class TransferResult : ReturnResponse
    {
        [DataMember]
        public decimal NewWalletBalance { get; set; }

    }

}
