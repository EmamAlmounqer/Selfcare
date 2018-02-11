using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Promotion
{

    [Serializable]
    [DataContract]
    public class ValidateAndReservePromoCodeResponse : ReturnResponse
    {
        [DataMember]
        public Promotion Promotion { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ValidatePromoCode : ReturnResponse
    {
        [DataMember]
        public Promotion Promotion { set; get; }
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
    [Serializable]
    [DataContract]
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
    public enum PlanPromotionType
    {
        [EnumMember]
        DiscountEquation = 1,
        [EnumMember]
        FreePlan = 2,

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
        Recurring = 5
    }
}
