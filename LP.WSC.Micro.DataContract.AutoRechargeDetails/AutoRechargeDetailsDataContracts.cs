using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.AutoRechargeDetails
{
    [Serializable]
    [DataContract]
    public class GetAutoRechargeDetailsResponse : ReturnResponse
    {
        [DataMember]
        public decimal? RechargeAmount { set; get; }
        [DataMember]
        public decimal? MinimumRechargeBalance { set; get; }
        [DataMember]
        public bool AutoRechargeStatus { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetAutoRechargeDetailsV2Response : ReturnResponse
    {
        [DataMember]
        public decimal? RechargeAmount { set; get; }
        [DataMember]
        public decimal? MinimumRechargeBalance { set; get; }
        [DataMember]
        public bool AutoRechargeStatus { set; get; }
        [DataMember]
        public bool? TopUpPlanAmount { set; get; }
        [DataMember]
        public int PaymentMethodId { set; get; }
        [DataMember]
        public decimal BonusPercentage { set; get; }
        [DataMember]
        public bool isBonusSet { set; get; }
        [DataMember]
        public int BonusThresholdValue { set; get; }
        [DataMember]
        public List<double> ThresholdsAutoTopUp { set; get; }

        
    }

    [Serializable]
    [DataContract]
    public class Scheduled : ReturnResponse
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public decimal Amount { set; get; }
        [DataMember]
        public int PaymentMethodId { set; get; }

    }


    [Serializable]
    [DataContract]
    public class SetAutoRechargeDetailsResponse : ReturnResponse
    {
    }
    [Serializable]
    [DataContract]
    public class ConfirmRechargeResponse : ReturnResponse
    {
    }

    public enum RechargServiceStatus
    {
        Initial = 1,
        Waitingpaymentconfirmation = 2,
        Confirmcharged = 3,
        Failed = 4,
        PaidNotCharged = 5,
    }

    public enum PromotionPluginCode
    {
        manual_recharge = 1,
        auto_topup = 2,
        
    }

    public enum RechargService
    {

        Amount_From_Card = 1,
        Automatic_Recharge_From_Card = 2,
        PlanAmount_Recharge_From_Card = 3,
        Amount_Of_Discount = 4,
        //-----------------------------New Charging Type 
        Auto_Refill = 5,
        Plan_Price_Auto_Refill=6,
        Quick_Refill=7,
        OneTime_Refill=8

    }

    [Serializable]
    [DataContract]
    public class AutomaticRechargeFromCardResponse : ReturnResponse
    {

    }


    //[Serializable]
    //[DataContract]
    //public class AvailableTopupDenominationsResponse : ReturnResponse
    //{

    //    [DataMember]
    //    public Denominations Denominations { set; get; }
    //}

    [Serializable]
    [DataContract]
    public class AvailableTopupDenominationsResponse : ReturnResponse
    {

        [DataMember(EmitDefaultValue = false)]
        public List<denomination> DenominationsAutoTopUp { set; get; }
        [DataMember(EmitDefaultValue = false)]
        public List<denomination> DenominationsTopUp { set; get; }
    }

    [Serializable]
    [DataContract]
    public class denomination
    {
        [DataMember]
        public double Value { set; get; }
        [DataMember]
        public decimal BonusPercentage { set; get; }

        [DataMember]
        public decimal WalletTopupTriggerValue{ set; get; }

    }

    [Serializable]
    [DataContract]
    public class AvailableTopupDenominationsResponseV2 : ReturnResponse
    {
       

        [DataMember(EmitDefaultValue = false)]
        public List<denominationV2> DenominationsTopUp { set; get; }

        [DataMember(EmitDefaultValue = false)]
        public List<denominationV2> DenominationsAutoTopUp { set; get; }
    }

    [Serializable]
    [DataContract]
    public class denominationV2
    {
        [DataMember]
        public double Value { set; get; }
        [DataMember]
        public decimal BonusPercentage { set; get; }

        [DataMember]
        public decimal WalletTopupTriggerValue { set; get; }

        [DataMember]
        public decimal BonusTopup { set; get; }

        [DataMember]
        public decimal actualValue { set; get; }

    }
}
