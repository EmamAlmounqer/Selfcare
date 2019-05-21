using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.RechargeByVoucher
{
    [Serializable]
    [DataContract]
    public class RechargeByVoucherResponse : ReturnResponse
    {
        [DataMember]
        public float RefillAmount { set; get; }
        [DataMember]
        public float Balance { set; get; }
        [DataMember]
        public float VAT { set; get; }
        [DataMember]
        public string BalanceCurrency { set; get; }
    }
}
