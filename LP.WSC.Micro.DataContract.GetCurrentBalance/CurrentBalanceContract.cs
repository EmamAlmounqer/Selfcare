using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.GetCurrentBalance
{
    [Serializable]
    [DataContract]
    public class CurrentBalanceResponse : ReturnResponse
    {
        [DataMember]
        public string RemainingBalance { set; get; }
        [DataMember]
        public decimal RemainingBalanceValue { set; get; }
        [DataMember]
        public decimal TotalBalance { set; get; }
        [DataMember]
        public string Currency { set; get; }
        [DataMember]
        public bool HasFamilyAllowance { set; get; }
        [DataMember]
        public decimal FamilyAllowanceAmount { set; get; }
        [DataMember]
        public decimal BonusPercentage { set; get; }
        [DataMember]
        public int BonusThresholdValue { set; get; }
        [DataMember]
        public Decimal BounsWallet { set; get; }
        [DataMember]
        public Decimal ExpiringBonusAmount { set; get; }
        [DataMember]
        public string ExpiringBonusDate { set; get; }
        [DataMember]
        public bool ShouldAllowAdvance { set; get; }
        [DataMember]
        public float AdvanceAllowance { set; get; }
        [DataMember]
        public float AdvanceCredit { set; get; }
        [DataMember]
        public float AdvanceFee { set; get; }
        [DataMember]
        public int AdvanceDuration { set; get; }
        [DataMember]
        public string AdvanceExpiryDate { set; get; }

    }

    public class CurrentBalanceV3Response : ReturnResponse
    {
        [DataMember]
        public string RemainingBalance { set; get; }
        [DataMember]
        public decimal RemainingBalanceValue { set; get; }
        [DataMember]
        public string Currency { set; get; }
        [DataMember]
        public bool HasFamilyAllowance { set; get; }
        [DataMember]
        public decimal FamilyAllowanceAmount { set; get; }
        [DataMember]
        public decimal BonusPercentage { set; get; }
        [DataMember]
        public int BonusThresholdValue { set; get; }
        [DataMember]
        public Decimal BounsWallet { set; get; }
        [DataMember]
        public Decimal ExpiringBonusAmount { set; get; }
        [DataMember]
        public string ExpiringBonusDate { set; get; }
        [DataMember]
        public bool ShouldAllowAdvance { set; get; }
        [DataMember]
        public float AdvanceAllowance { set; get; }
        [DataMember]
        public float AdvanceCredit { set; get; }
        [DataMember]
        public float AdvanceFee { set; get; }
        [DataMember]
        public int AdvanceDuration { set; get; }
        [DataMember]
        public string AdvanceExpiryDate { set; get; }
        [DataMember]
        public List<Bonuses> BonusesHistory { set; get; }

    }


    public class Bonuses
    {
        public decimal BonusAmount { get; set; }
        public DateTime BonusDate { get; set; }
    }

    public enum PromotionPluginCode
    {
        manual_recharge = 1,
        auto_topup = 2,

    }
}
