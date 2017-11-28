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
        public int Value { set; get; }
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



    public enum PlanPromotionType
    {
        [EnumMember]
        DiscountEquation = 1,
        [EnumMember]
        FreePlan = 2,

    }
}
