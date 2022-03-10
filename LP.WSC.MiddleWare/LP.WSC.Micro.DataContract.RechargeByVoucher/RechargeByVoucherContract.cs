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

    [Serializable]
    [DataContract]
    public class RechargeByVoucherV2Response : ReturnResponse
    {
        [DataMember]
        public WalletObj Wallet { set; get; }
        [DataMember]
        public PlanObj Plan { set; get; }

    }

    [Serializable]
    [DataContract]
    public class WalletObj
    {
        [DataMember]
        public float RefillAmount { set; get; }
        [DataMember]
        public float Balance { set; get; }
        [DataMember]
        public float VAT { set; get; }
        [DataMember]
        public string BalanceCurrency { set; get; }
        [DataMember]
        public decimal AdvanceAmount { set; get; }


        
    }

    [Serializable]
    [DataContract]
    public class PlanObj
    {
        [DataMember]
        public double Value { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public int ValidityInDays { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public string Unit { set; get; }



    }


}
