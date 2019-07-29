using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.CreditTransfer.V2
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [DataContract]
    public class CreditTransferOTPRequest
    {
        /// <summary>
        /// Amount that need to be transfered
        /// </summary>
        [DataMember]
        public decimal Amount { get; set; }
        /// <summary>
        /// Customer who will get the money, it should be VM customer. Format 
        /// </summary>
        [DataMember]
        public string TransferTo { get; set; }
        /// <summary>
        /// Number which will get money from, it should be customer related number. Format 
        /// </summary>
        [DataMember]
        public string TransferFrom { get; set; }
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
    public class ValidatenResult : ReturnResponse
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
