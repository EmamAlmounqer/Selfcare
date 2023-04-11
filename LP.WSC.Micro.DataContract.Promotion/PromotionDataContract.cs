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

    }


    [Serializable]
    [DataContract]
    public class ValidateAndReservePromoCodeResponseV5 : ReturnResponse
    {
        [DataMember]
        public PromotionV5 Promotion { set; get; }
    }
    [Serializable]
    [DataContract]
    public class ValidatePromoCodeV5 : ReturnResponse
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public IConvertible Value { set; get; }
        [DataMember]
        public string PromotionCategory { set; get; }
        [DataMember]
        public bool IsPromotion { set; get; }

        [DataMember]
        public string PromoCode { set; get; }

        [DataMember]
        public string ExpiryDate { set; get; }


    }

    public class CheckPromoCodeResults : ReturnResponse
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Value { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PromotionV5
    {
        //[DataMember]
        //public int ID { get; set; }
        [DataMember]
        public string Type { get; set; }
        //[DataMember]
        //public string Category { get; set; }
        [DataMember]
        public decimal Value { get; set; }
        //[DataMember]
        //public string SchedulingType { get; set; }
        //[DataMember]
        //public Plan Plan { get; set; }
        //[DataMember]
        //public bool ShowId { get; set; }
        //[DataMember]
        //public string StartDate { get; set; }
        //[DataMember]
        //public string EndDate { get; set; }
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
    public enum SubscribtionStatus
    {
        [EnumMember]
        Active = 1,
        [EnumMember]
        NotEligible = 2,
        [EnumMember]
        Expired = 3,
        [EnumMember]
        Inactive = 4,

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
        Recurring = 5,
        [EnumMember]
        Zomato = 6,
        [EnumMember]
        CashBack = 7,
    }


    public class Plan
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public decimal Price { get; set; }
        [DataMember]
        public int SubscriptionID { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public double Value { get; set; }
        public int Category { get; set; }
    }


    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }


    public enum EligibilityType
    {
        SignUp = 1,
        AfterSales = 2,
        ALL = 3
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class GetPromoResult : ReturnResponse
    {
        [DataMember]
        public string PromoCode { get; set; }
    }


    [Serializable]
    [DataContract]
    public class AvailableEventsPromotionResponse : ReturnResponse
    {
        [DataMember]
        public int OrderID { get; set; }
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string DTO { get; set; }
        [DataMember]
        public string MediaType { get; set; }
        [DataMember]
        public string PositiveAction { set; get; }
        [DataMember]
        public string NegativeAction { set; get; }


        [DataMember]
        public Dictionary<string, string> PositiveExtras { set; get; }

        [DataMember]
        public Dictionary<string, string> NegativeExtras { set; get; }

    }




    [Serializable]
    [DataContract]
    public class AvailableEventsResponse : ReturnResponse
    {
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public Dictionary<string, dynamic> DTO { get; set; }
        [DataMember]
        public string MediaType { get; set; }


    }

    [Serializable]
    [DataContract]
    public class DTOValue
    {
        [DataMember]
        public string Key { get; set; }
        [DataMember]
        public dynamic value { get; set; }

    }



    [Serializable]
    [DataContract]
    public class RewardsHistoryRespons : ReturnResponse
    {
        [DataMember]
        public string Currency { set; get; }
        [DataMember]
        public double TotalRewards { set; get; }
        [DataMember]
        public List<Reward> Rewards { set; get; }

    }

    public class Reward
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public double Amount { set; get; }
        [DataMember]
        public string Datetime { set; get; }
        [DataMember]
        public double Percentage { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
    }


    //[Serializable]
    //[DataContract]
    //public class UserAccountHistoryRequest
    //{
    //    [DataMember]
    //    public string MSISDN { get; set; }
    //    [DataMember]
    //    public DateTime fromDate { get; set; }
    //    [DataMember]
    //    public DateTime toDate { get; set; }
    //    [DataMember]
    //    public eEventType eventType { get; set; }
    //    [DataMember]
    //    public int quantity { get; set; }
    //}

    [Serializable]
    [DataContract]
    public enum eEventType
    {
        [EnumMember]
        undefined = -1,
        [EnumMember]
        all = 0,
        [EnumMember]
        call = 1,
        [EnumMember]
        sms = 2,
        [EnumMember]
        data = 3,
        [EnumMember]
        recharge = 4,
        [EnumMember]
        credittransfer = 5,
        [EnumMember]
        adjustments = 6,
        [EnumMember]
        events = 7,
        [EnumMember]
        creditcardrecharge = 8,
        [EnumMember]
        InternationalCall = 9,
        [EnumMember]
        InternationalSMS = 10,
        [EnumMember]
        Plans = 11,
        [EnumMember]
        AutomaticRecharge = 12,
        [EnumMember]
        RoamingCall_Out = 13,
        [EnumMember]
        RoamingCall_In = 14,
        [EnumMember]
        RoamingSMS = 15,
        [EnumMember]
        RoamingData = 16
    }
}
