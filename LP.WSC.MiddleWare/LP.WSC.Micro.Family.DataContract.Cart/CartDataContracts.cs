using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.Cart
{
    [Serializable]
    [DataContract]
    public class CartSummary : ReturnResponse
    {
        [DataMember]
        public List<FamilySimCard> SimCards { set; get; }

        [DataMember]
        public CartTotal Payment { set; get; }
    }

    public class FamilySimCard
    {
        [DataMember]
        public List<SimPlan> Plans { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public decimal NumberPrice { set; get; }

        [DataMember]
        public decimal Allowance { set; get; }

        [DataMember]
        public decimal total { set; get; }

        [DataMember]
        public bool IsMonthlyTopup { set; get; }

        [DataMember]
        public int VanityId { set; get; }

        [DataMember]
        public string BookingCode { set; get; }

        [DataMember]
        public string ProductCategory { set; get; }

        [DataMember]
        public decimal DevicePrice { set; get; }

        [DataMember]
        public string DeviceToken { set; get; }

        [DataMember]
        public decimal SimPrice { set; get; }

        [DataMember]
        public bool IsEsim { set; get; }


    }

    public class SimPlan
    {
        [DataMember]
        public System.Runtime.Serialization.ExtensionDataObject ExtensionData;

        [DataMember]
        public string AdjustmentReason;

        [DataMember]
        public bool AllowMultiple;

        [DataMember]
        public LP.WSC.Core.POPlanServices.eServiceChargingType ChargingType;

        [DataMember]
        public decimal Cost;

        [DataMember]
        public decimal CostVATExc;

        [DataMember]
        public int CounterId;

        [DataMember]
        public string CounterTypeName;

        [DataMember]
        public string CountryCode;

        [DataMember]
        public string Currency;

        [DataMember]
        public string CustomerServiceName;

        [DataMember]
        public int DurationInDays;

        [DataMember]
        public int EventId;

        [DataMember]
        public string GLCode;

        [DataMember]
        public LP.WSC.Core.POPlanServices.eServiceINStructure INStructure;

        [DataMember]
        public int Id;

        [DataMember]
        public long InitialValue;

        [DataMember]
        public bool IsActive;

        [DataMember]
        public string Name;

        [DataMember]
        public System.Collections.Generic.List<LP.WSC.Core.POPlanServices.PromotionBenefit> Promotions;

        [DataMember]
        public string RoamingRateType;

        [DataMember]
        public LP.WSC.Core.POPlanServices.eServiceCategory ServiceCategory;

        [DataMember]
        public string ServiceType;

        [DataMember]
        public string USSDCode;

        [DataMember]
        public string Unit;

        [DataMember]
        public bool UnlimitedPresentation;

        [DataMember]
        public decimal VATPercentage;

        [DataMember]
        public System.Nullable<int> VisibilityRole;

        [DataMember]
        public System.Nullable<int> ZoneId;

        [DataMember]
        public System.Collections.Generic.List<int> ZoneIds;

        [DataMember]
        public string ZoneName;

        [DataMember]
        public System.Collections.Generic.List<LP.WSC.Core.POPlanServices.Zone> Zones;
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
        [DataMember]
        public List<Promotions> PlanPromotions { set; get; }
        [DataMember]
        public List<String> PromotionIDs { set; get; }


    }

    [Serializable]
    [DataContract]
    public class Promotions
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Value { set; get; }
        [DataMember]
        public bool IsPromoCode { set; get; }

        [DataMember] public string PromotionCode { get; set; }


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

    public class CartTotal
    {
        [DataMember]
        public decimal PaymnetAmount { set; get; }

        [DataMember]
        public decimal VatAmount { set; get; }

        [DataMember]
        public decimal TotalVatIncluded { set; get; }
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

        [DataMember]
        public bool IsChangeBase { get; set; }

        [DataMember]
        public int SubscriptionID { get; set; }

        [DataMember]
        public string ChargingType { get; set; }
    }

    //[Serializable]
    //[DataContract]
    //public class BookedNumber
    //{
    //    [DataMember]
    //    public string MSISDN { set; get; }
    //    [DataMember]
    //    public int VanityLevelID { set; get; }
    //    [DataMember]
    //    public string Cateogry { set; get; }
    //    [DataMember]
    //    public decimal Price { set; get; }

    //    public decimal PriceWithoutPlan { set; get; }

    //}

    [Serializable]
    [DataContract]
    public class FamilyPendingReservationRsponse : ReturnResponse
    {
        [DataMember]
        public List<FamilyBookedNumber> ListResult { set; get; }

        public FamilyPendingReservationRsponse()
           : base()
        {
            ListResult = new List<FamilyBookedNumber>();
        }
    }

    [Serializable]
    [DataContract]
    public class FamilyBookedNumber : ReturnResponse
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public int Status { set; get; }

        [DataMember]
        public string IMSI { set; get; }

        [DataMember]
        public bool IsEsim { set; get; }

        [DataMember]
        public bool IsSimAttached { set; get; }

        [DataMember]
        public bool IsDelivered { set; get; }

        [DataMember]
        public bool IsPaid { set; get; }

        [DataMember]
        public int VanityLevelId { set; get; }

        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public bool isMain { set; get; }

        [DataMember]
        public bool IsMNP { set; get; }

        [DataMember]
        public int MNPStatus { set; get; }

        [DataMember]
        public int ActivationState { set; get; }


    }

    [Serializable]
    [DataContract]
    public enum eActivationState
    {
        [EnumMember]
        InProgress = 1,
        [EnumMember]
        Activated = 2,
        [EnumMember]
        failed = 3,
        [EnumMember]
        Initial = 4,



    }
}