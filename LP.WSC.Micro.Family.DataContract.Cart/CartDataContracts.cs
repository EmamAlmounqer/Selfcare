using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.General;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using static LP.WSC.Core.General.TransformFeatures;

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

        public bool isPlanPaid { set; get; }
        [DataMember]
        public double OutstandingAmount { set; get; }
        [DataMember]
        public double MNPServiceCharge { set; get; }
        [DataMember]
        public string MNPOperatorName { set; get; }
        [DataMember]
        public int PlanCommitmentPeriod { set; get; }
        [DataMember]
        public bool EnablePayLater { set; get; }
        [DataMember]
        public bool EnablePayNow { set; get; }
        [DataMember]
        public decimal AdvancePayment { set; get; }
        [DataMember]
        public decimal Deposit { set; get; }
        [DataMember]
        public decimal CreditLimit { set; get; }
        //[DataMember]
        //public decimal TotalAmountVatIncluded { set; get; }
        //[DataMember]
        //public decimal TotalAmountVatExcluded { set; get; }
    }

    public class FamilySimCard
    {
        [DataMember]
        public List<SavedPlan> SavedPlans { set; get; }

        [DataMember]
        public List<Extra> Extras { get; set; }

        [DataMember]
        public List<SubscriptionType> Promotions { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public decimal NumberPrice { set; get; }

        [DataMember]
        public decimal NumberDiscountedPrice { set; get; }

        [DataMember]
        public decimal Allowance { set; get; }

        [DataMember]
        public decimal total { set; get; }

        [DataMember]
        public decimal totalWithoutDisc { set; get; }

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
        public decimal PlanPrice { set; get; }

        [DataMember]
        public bool IsEsim { set; get; }

        [DataMember]
        public bool IsMNP { set; get; }

        [DataMember]
        public bool IsNumberPaid { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Extra
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public decimal Price { get; set; }
        [DataMember]
        public bool Ispaid { get; set; }
        [DataMember]
        public double DaysOfTrailLeft { get; set; }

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
        public float MonthlyNetCost { set; get; }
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
        [DataMember]
        public bool IsPlanPaid { set; get; }
        [DataMember]
        public string PlanCode { set; get; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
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

        [DataMember]
        public int ExtendedValidity { set; get; }
        

    }

   

    public class CartTotal
    {
        [DataMember]
        public decimal PaymnetAmount { set; get; }

        [DataMember]
        public decimal VatAmount { set; get; }

        [DataMember]
        public decimal TotalVatIncluded { set; get; }


        [DataMember]
        public decimal TotalOriginalAmountVatIncluded { set; get; }

       

        [DataMember]
        public decimal TotalDiscountAmount { set; get; }

       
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

        [DataMember]
        public int PlanValidity { get; set; }

        [DataMember]
        public List<string> Countries { get; set; }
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

    //[Serializable]
    //[DataContract]
    //public class FamilyPendingReservationRsponse : ReturnResponse
    //{
    //    [DataMember]
    //    public List<FamilyBookedNumber> ListResult { set; get; }

    //    public FamilyPendingReservationRsponse()
    //       : base()
    //    {
    //        ListResult = new List<FamilyBookedNumber>();
    //    }
    //}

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


    [Serializable]
    [DataContract]
    public class AvailablePlansResponse : ReturnResponse
    {
        [DataMember]
        public List<PurchasablePlan> AvailablePlans { set; get; }
        [DataMember]
        public List<int> RecommendedPlans = new List<int>();
        [DataMember]
        public PurchasablePlan UpSellingBooster { set; get; }
    }



    [Serializable]
    [DataContract]
    public class Plan
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public bool IsChangeBase { get; set; }
    }


    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }



    [Serializable]
    [DataContract]
    public class PurchasablePlan : Plan
    {
        [DataMember]
        public float Price { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public int SubscriptionID { set; get; }
        [DataMember]
        public decimal PriceVATExc { get; set; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public string ChargingType { get; set; }
        [DataMember]
        public string ResetDate { get; set; }
        [DataMember]
        public int ZoneID { get; set; }
        [DataMember]
        public List<int> ZoneIDs { get; set; }
        [DataMember]
        public string CountryCode { get; set; }
        [DataMember]
        public bool PausedRenewal { get; set; }
        [DataMember]
        public bool canBoost { get; set; }
        [DataMember]
        public int Commitment { get; set; }
        [DataMember]
        public string ServiceStatus { get; set; }
        [DataMember]
        public decimal PromotionDuration { get; set; }
        [DataMember]
        public decimal promotionDuration { get; set; }
        [DataMember]
        public string PromotionExpiryDate { get; set; }
        [DataMember]
        public string PromotionCode { get; set; }

        [DataMember]
        public int planValidity { get; set; }


        [DataMember]
        public List<string> Countries { get; set; }

    }





}