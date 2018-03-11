using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.SaveSelectedPlansV3
{
    [Serializable]
    [DataContract]
    public class SaveSelectedPlanResponse : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class SavedPlan
    {
        [DataMember]
        public List<SubscriptionType> Plans { set; get; }
        [DataMember]
        public string ID { set; get; }
        [DataMember]
        public string ProductCode { set; get; }
        [DataMember]
        public bool IsBundle { set; get; }
        [DataMember]
        public float OriginalPrice { set; get; }
        [DataMember]
        public float DiscountPercentage { set; get; }
        [DataMember]
        public float DiscountedPrice { set; get; }
        [DataMember]
        public float DiscountValue { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public Promotion Promotion { set; get; }
    }


    [Serializable]
    [DataContract]
    public class SubscriptionType
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public float Price { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public double Value { get; set; }


    }

    [Serializable]
    [DataContract]
    public class SavedPlanResponse : ReturnResponse
    {
        [DataMember]
        public List<SavedPlan> SavePlans { set; get; }
    }


    [Serializable]
    [DataContract]
    public class PreDefinedBundle
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public bool IsPopular { get; set; }
        [DataMember]
        public decimal OriginalPrice { set; get; }
        [DataMember]
        public decimal DiscountPercentage { set; get; }
        [DataMember]
        public decimal DiscountedPrice { set; get; }
        [DataMember]
        public decimal DiscountValue { set; get; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PreDefinedPlan
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Promotion
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public decimal Value { set; get; }
        [DataMember]
        public string Unit { get; set; }
    }

    public enum PromotionType
    {
        [EnumMember]
        PercentDiscount = 1,
        [EnumMember]
        AmountDiscount = 2,
        [EnumMember]
        FreePlan = 3,

    }


    [Serializable]
    [DataContract]
    public enum PromoDiscountType
    {
        [EnumMember]
        AmountDiscount = 1,
        [EnumMember]
        PercentDiscount = 2,
        [EnumMember]
        Booster = 3,
        [EnumMember]
        RefererCode = 4,
        [EnumMember]
        Recurring=5
    }
}
