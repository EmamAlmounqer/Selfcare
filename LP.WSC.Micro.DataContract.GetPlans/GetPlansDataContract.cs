using LP.WSC.Core.General;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using static LP.WSC.Core.General.TransformFeatures;

namespace LP.WSC.Micro.DataContract.GetPlans
{


    [Serializable]
    [DataContract]
    public class SubscribedPlan : PurchasablePlan
    {        
        [DataMember]
        public double Remaining { get; set; }
        [DataMember]
        public double Used { get; set; }
        [DataMember]
        public string RemainingUnit { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public Region Region { get; set; }
        [DataMember]
        public bool isBooster { get; set; }
        [DataMember]
        public string ServiceStatus { get; set; }
        [DataMember]
        public int Commitment { get; set; }

        [DataMember]
        public bool CanSwitch { get; set; }

        [DataMember]
        public bool IsScheduled { get; set; }
        [DataMember]
        public int promotionDuration { get; set; }

        [DataMember]
        public bool IsNeedTopUp { get; set; }
        [DataMember]
        public string SubscriptionType { get; set; }

        [DataMember]
        public bool canBoost { get; set; }
        [DataMember]
        public bool IsCVMPromotion { get; set; }

        [DataMember]
        public List<string> Countries { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
        [DataMember]
        public string TimeSegment { get; set; }
        public SubscribedPlan()
        {
            Region = new Region();
        }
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
        public int promotionDuration { get; set; }
        [DataMember]
        public string PromotionExpiryDate { get; set; }
        [DataMember]
        public string PromotionCode { get; set; }
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
        [DataMember]
        public List<SocialChannels> SocialChannels { get; set; }

        [DataMember]
        public bool? isEligible { get; set; }
        [DataMember]
        public string simType { get; set; }

        [DataMember]
        public int PlanValidity { get; set; }
        [DataMember]
        public string ExtendedValidityDate { get; set; }

        [DataMember]
        public List<string> Countries { get; set; }
        [DataMember]
        public bool IsCVMPromotion { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }

    }      

    [Serializable]
    [DataContract]
    public class SubscriptionPlan
    {
        [DataMember]
        public List<SubscribedPlan> CurrentPlans { set; get; }
        [DataMember]
        public PurchasablePlan NextRenew { set; get; }
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public bool IsNextRenewalPlanSameToCurrent { get; set; }

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
        [DataMember]
        public int SubscriptionID { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SubscriptionPlanV2
    {
        [DataMember]
        public List<SubscribedPlan> CurrentPlans { set; get; }
        [DataMember]
        public List<PurchasablePlan> NextRenew { set; get; }
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public List<SocialChannels> SocialChannels { get; set; }
        [DataMember]
        public bool IsNextRenewalPlanSameToCurrent { get; set; }

    }

    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }

    public class SocialChannels
    {
        public string Code { set; get; }
        public bool IsLimited { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CurrentPlansResponse : ReturnResponse
    {
        [DataMember]
        public List<SubscriptionPlan> SubscriptionPlans { set; get; }
        [DataMember]
        public decimal PackagePrice { get; set; }
        [DataMember]
        public decimal NextRenewalPackagePrice { get; set; }
        [DataMember]
        public bool IsPlanPaused { get; set; }
        [DataMember]
        public int LimitedSpeedBalance { get; set; }
        [DataMember]
        public bool IsLimitedSpeed { get; set; }
        [DataMember]
        public string AutoResumePlanDate { get; set; }
        [DataMember]
        public string PlanPauseStartDate { get; set; }
        [DataMember]
        public int PlanVanity { get; set; }
        [DataMember]
        public int ProductCode { get; set; }
        [DataMember]
        public int RenewalStatus { get; set; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
    }    

    [Serializable]
    [DataContract]
    public class CurrentPlansResponseV2 : ReturnResponse
    {
        [DataMember]
        public List<SubscriptionPlan> SubscriptionPlans { set; get; }
        [DataMember]
        public decimal PackagePrice { get; set; }
        [DataMember]
        public decimal NextRenewalPackagePrice { get; set; }
        [DataMember]
        public bool IsPlanPaused { get; set; }
        [DataMember]
        public int LimitedSpeedBalance { get; set; }
        [DataMember]
        public bool IsLimitedSpeed { get; set; }
        [DataMember]
        public string AutoResumePlanDate { get; set; }
        [DataMember]
        public string PlanPauseStartDate { get; set; }
        [DataMember]
        public int PlanVanity { get; set; }
        [DataMember]
        public int ProductCode { get; set; }
        [DataMember]
        public int RenewalStatus { get; set; }
        [DataMember]
        public string planReset { get; set; }
        [DataMember]
        public string expieryDates { get; set; }
        [DataMember]
        public bool canBoost { get; set; }
        [DataMember]
        public string FetchTime { get; set; }

    }

    [Serializable]
    [DataContract]
    public class CurrentPlansResponseV3 : ReturnResponse
    {
        [DataMember]
        public List<SubscriptionPlanV2> SubscriptionPlans { set; get; }
        [DataMember]
        public decimal PackagePrice { get; set; }
        [DataMember]
        public decimal NextRenewalPackagePrice { get; set; }
        [DataMember]
        public bool IsPlanPaused { get; set; }
        [DataMember]
        public int LimitedSpeedBalance { get; set; }
        [DataMember]
        public bool IsLimitedSpeed { get; set; }
        [DataMember]
        public string AutoResumePlanDate { get; set; }
        [DataMember]
        public string PlanPauseStartDate { get; set; }
        [DataMember]
        public int PlanVanity { get; set; }
        [DataMember]
        public int ProductCode { get; set; }
        [DataMember]
        public int RenewalStatus { get; set; }
        [DataMember]
        public string planReset { get; set; }
        [DataMember]
        public string expieryDates { get; set; }
        [DataMember]
        public bool canBoost { get; set; }
        [DataMember]
        public string FetchTime { get; set; }
        [DataMember]
        public string PackName { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
        [DataMember]
        public string PromotionCode { get; set; }
        [DataMember]
        public NextPlansRenewalDetails NextPlansRenewalDetails { get; set; }
        [DataMember]
        public bool HasBasePlan { get; set; }

        [DataMember]
        public bool EnablePAYG { get; set; }

        [DataMember]
        public PlanSuspension PlanSuspension { get; set; }

        [DataMember]
        public decimal PlanPrice { get; set; }
        [DataMember]
        public decimal DiscountedPrice { get; set; }

        [DataMember]
        public bool AllowChangePlan { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public decimal MonthlySubFees { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public decimal UsageSubFee { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string SubscriptionStatus { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public decimal BilledDues { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public decimal AdvancePaymentBalance { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int UnpaidBillsNo { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string BillDueDate { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string BillDueAction { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string NextBillDate { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string LastInvoiceDate { get; set; }

    }

    [Serializable]
    [DataContract]
    public class PlanSuspension
    {
        [DataMember]
        public string StartDate { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public int RemaningSuspenssionsCount { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public decimal Cost { set; get; }
        [DataMember]
        public decimal Duration { set; get; }

        [DataMember]
        public Extension Extension { set; get; }
    }


    [Serializable]
    [DataContract]
    public class Extension
    {

        [DataMember]
        public string ExtensionStartDate { get; set; }
        [DataMember]
        public string ExtensionExpiryDate { get; set; }
    }


    [Serializable]
    [DataContract]
    public class LocalAndRoamingAndInternationalResponse : ReturnResponse
    {

        [DataMember]
        public CurrentPlansResponseV3 Local { set; get; }
        [DataMember]
        public SubscripedPacks international { set; get; }
        [DataMember]
        public SubscripedPacks roaming { set; get; }
        [DataMember]
        public List<SubscriptionPlanV2> ContentServices { set; get; }
    }


    [Serializable]
    [DataContract]
    public class LocalResponse : ReturnResponse
    {

        [DataMember]
        public CurrentPlansResponseV3 Local { set; get; }

        [DataMember]
        public UpgradePlanDetails UpgradePlanDetails { set; get; }

        [DataMember]
        public bool NeedToDowngradeplan { set; get; }
    }

    [Serializable]
    [DataContract]
    public class UpgradePlanDetails
    {
        [DataMember]
        public decimal amountToBePaid { set; get; }

        [DataMember]
        public string nextPlanName { set; get; }
        [DataMember]
        public string nextPPLCode { set; get; }
        [DataMember]
        public List<BundelDetails> BundelDetail { set; get; }
    }

    [Serializable]
    [DataContract]
    public class BundelDetails
    {
        [DataMember]
        public int ID { set; get; }

        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public double Value { set; get; }

        [DataMember]
        public string Unit { set; get; }
    }

    [Serializable]
    [DataContract]
    public class OutOfBundelResponse : ReturnResponse
    {

        [DataMember]
        public SubscripedPacks international { set; get; }
        [DataMember]
        public SubscripedPacks roaming { set; get; }
        [DataMember]
        public List<SubscriptionPlanV2> ContentServices { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CurrentPacksResponse : ReturnResponse
    {
        [DataMember]
        public bool showBuyAndEarn { set; get; }
        [DataMember]
        public List<Pack> Packs { set; get; }
        [DataMember]
        public List<SubscriptionPlanV2> ContentServices { set; get; }
    }


    [Serializable]
    [DataContract]
    public class Pack : ReturnResponse
    {

        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public int SubscriptionId { set; get; }
        [DataMember]
        public List<Services> Services { set; get; }
        [DataMember]
        public string Validity { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public decimal OriginalPrice { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public string packagestatus { set; get; }
        [DataMember]
        public bool PausedRenewal { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string PackageType { set; get; }
        [DataMember]
        public double ValidityInDays { set; get; }
        [DataMember]
        public string TimeSegment { get; set; }
        [DataMember]
        public string packCode { get; set; }
        [DataMember]
        public bool CanBuyAgain { get; set; }
        [DataMember]
        public List<string> Countries { set; get; }
        [DataMember]
        public List<string> Zones { set; get; }

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
        [DataMember]
        public bool EligibleToAutoRenew { get; set; }
        [DataMember]
        public decimal AutoRenewDiscountPercentage { get; set; }
    }

    [Serializable]
    [DataContract]
    public class availablePacksResponse : ReturnResponse
    {
        [DataMember]
        public List<availablePacks> Packs { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SwitchContentServiceResponse : ReturnResponse
    {

    }
    [Serializable]
    [DataContract]
    public class AvaliableContentServicesResponse : ReturnResponse
    {

        [DataMember]
        public List<ContentServicesToSwitch> Services { set; get; }

    }

    [Serializable]
    [DataContract]
    public class ContentServicesToSwitch
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Unit { set; get; }
        [DataMember]
        public decimal Value { set; get; }
        [DataMember]
        public decimal Duration { set; get; }
        [DataMember]
        public int Commitment { set; get; }
        [DataMember]
        public int PromotionDuration { set; get; }
        [DataMember]
        public bool AlreadyUsed { set; get; }
        [DataMember]
        public bool AlreadyStarted { set; get; }
        [DataMember]
        public decimal Worth { set; get; }
        [DataMember]
        public bool IsOptional { set; get; }
        [DataMember]
        public bool IsSelected { set; get; }
        [DataMember]
        public string GroupName { set; get; }
        [DataMember]
        public decimal WalletTopupTriggerValue { set; get; }
        [DataMember]
        public bool IsDouble { set; get; }
        [DataMember]
        public bool Scheduled { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string Status { set; get; }
        [DataMember]
        public string PromotionCode { set; get; }
    }
    public class DiscountPromotionDTO
    {
        public string Type { get; set; }
        public string Value { get; set; }  // JSON string
    }

    public class PromotionValue
    {
        public double DiscountAmount { get; set; }
        public string Type { get; set; }
    }


    [Serializable]
    [DataContract]
    public class availablePacks : ReturnResponse
    {
        /// <summary>Product code for this pack.</summary>
        [DataMember(EmitDefaultValue = false)]
        public int ProductCode { set; get; }

        [DataMember]
        public string ID { set; get; }
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public int SubscriptionId { set; get; }
        [DataMember]
        public List<Services> Services { set; get; }
        [DataMember]
        public string Validity { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        /// <summary>Pack list price including VAT (rate from GetPlans API <c>VATPercent</c> appSetting, whole-number percent).</summary>
        [DataMember]
        public decimal PriceVATIncl { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public int packagestatus { set; get; }
        [DataMember]
        public bool PausedRenewal { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string PackageType { set; get; }
        [DataMember]
        public double ValidityInDays { set; get; }
        [DataMember]
        public string packCode { get; set; }
        [DataMember]
        public List<string> Countries { set; get; }
        [DataMember]
        public List<string> Zones { set; get; }

        [DataMember]
        public bool? IsEligible { set; get; }

        [DataMember]
        public int? Weight { set; get; }

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

        [DataMember]
        public List<SubscriptionPlanV2> ContentServices { set; get; }

        [DataMember]
        public bool EligibleToAutoRenew { set; get; }
        [DataMember]
        public decimal AutoRenewDiscountPercentage { set; get; }
        [DataMember]
        public decimal OriginalPrice { set; get; }
        [DataMember]
        public decimal DiscountAmount { set; get; }
        [DataMember]
        public string MVIVAblueStrip { get; set; }
        [DataMember]
        public string MVIVAblueStrip2 { get; set; }
        [DataMember]
        public string MVIVAblueStripIconsUrl1 { get; set; }
        [DataMember]
        public string MVIVAblueStripIconsUrl2 { get; set; }
        [DataMember]
        public string MVIVAofferStartDate { get; set; }
        [DataMember]
        public string MVIVAofferEndDate { get; set; }
        [DataMember]
        public string MVIVAnavigationId5 { get; set; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
    }


    [Serializable]
    [DataContract]
    public class Services : ReturnResponse
    {
        [DataMember]
        public bool IsGCC { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public string Validity { set; get; }
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public decimal PriceVATExc { set; get; }
        [DataMember]
        public decimal VATPercentage { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public decimal Value { set; get; }
        [DataMember]
        public string Unit { set; get; }
        [DataMember]
        public double Remaining { set; get; }
        [DataMember]
        public double Used { set; get; }
        [DataMember]
        public string RemainingUnit { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public bool isBooster { set; get; }
        [DataMember]
        public int SubscriptionID { set; get; }
        [DataMember]
        public string ResetDate { set; get; }
        [DataMember]
        public string CountryCode { set; get; }
        [DataMember]
        public bool PausedRenewal { set; get; }
        [DataMember]
        public bool IsChangeBase { set; get; }
        [DataMember]
        public string NextRenewalDate { set; get; }
        [DataMember]
        public int Ordinal { set; get; }
        [DataMember]
        public double ValidityInDays { set; get; }
        [DataMember]
        public List<string> Countries { set; get; }
        [DataMember]
        public List<string> Zones { set; get; }
        [DataMember]
        public string TimeSegment { get; set; }

        [DataMember]
        public decimal? WalletTopupTriggerValue { get; set; }
        [DataMember]
        public decimal? WalletTopupTriggerValueV2 { get; set; }

        [DataMember]
        public string PromotionClass { get; set; }

        [DataMember]
        public bool? IsEligible { set; get; }

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

        [DataMember]
        public bool IsVocherPlan { get; set; }
        public bool EligibeToAutoRenew { get; set; }

        [DataMember]
        public List<SocialChannels> SocialChannels { get; set; }

        [DataMember]
        public QuotaInfo QuotaInfo { get; set; }
        [DataMember]
        public RepurchaseBonus RepurchaseBonus { get; set; }

        [DataMember]
        public string PromotionCode { get; set; }
        [DataMember]
        public int? Weight { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ContentServices
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Unit { set; get; }
        [DataMember]
        public decimal Value { set; get; }
        [DataMember]
        public decimal Duration { set; get; }
        [DataMember]
        public int PromotionDuration { set; get; }
        [DataMember]
        public string GroupName { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string Status { set; get; }
        [DataMember]
        public string PromotionCode { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public DateTime ExpiryDate { set; get; }
    }


    [Serializable]
    [DataContract]
    public class QuotaInfo
    {
        [DataMember]
        public double Frequency { set; get; }
        [DataMember]
        public long Limit { set; get; }
    }

    [Serializable]
    [DataContract]
    public class RepurchaseBonus
    {
        [DataMember]
        public List<RepurchaseBonusDetails> Details { get; set; }

        [DataMember]
        public string PromotionEndDate { set; get; }
    }

    [Serializable]
    [DataContract]
    public class RepurchaseBonusDetails
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public decimal Value { set; get; }
        [DataMember]
        public int ValidityInDays { set; get; }
        [DataMember]
        public string Unit { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string TimeSegment { set; get; }
        [DataMember]
        public int ID { set; get; }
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
    public class PackagePriceResponse : ReturnResponse
    {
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
        public List<PackagePromotion> Promotions { get; set; }
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }


    }
    [Serializable]
    [DataContract]
    public class PackagePromotion
    {
        [DataMember] public string Type { get; set; }
        [DataMember] public string Value { get; set; }
        [DataMember] public string PromotionCode { get; set; }
        [DataMember] public bool IsMetrics { get; set; }
        [DataMember] public int ExtendedValidity { get; set; }
        [DataMember] public int Validity { get; set; }
        [DataMember] public decimal CustomerPromotionDurationCurrentCycle { get; set; }

        [DataMember] public decimal RemainingCycleOfGetThirdFree { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Region
    {
        [DataMember]
        public int RegionID { get; set; }
        [DataMember]
        public string RegionName { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Bundle
    {
        [DataMember]
        public List<Plans> Plans { get; set; }
        [DataMember]
        public string Name { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Plans
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Type { set; get; }

    }

    [Serializable]
    [DataContract]
    public class AvailablePlansWithBundlesResponse : ReturnResponse
    {
        [DataMember]
        public List<PurchasablePlan> AvailablePlans { set; get; }
        [DataMember]
        public List<Bundle> Bundles { set; get; }
    }

    [Serializable]
    [DataContract]
    public class NextPlansRenewal : ReturnResponse
    {
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public decimal PackagePrice { get; set; }
        [DataMember]
        public bool IsLastRenewalFailed { get; set; }
        [DataMember]
        public bool IsPlanPaused { get; set; }
        [DataMember]
        public bool isLastPaymentFailedDueToNonRecurringCard { get; set; }
        [DataMember]
        public bool RenewalPaymentPending { get; set; }
        [DataMember]
        public string NextPaymentDate { get; set; }
        [DataMember]
        public int NextRenewalProductCode { get; set; }
    }

    [Serializable]
    [DataContract]
    public class NextPlansRenewalDetails
    {
        [DataMember]
        public string RenewalDate { get; set; }
        [DataMember]
        public string PaymentDate { get; set; }
        [DataMember]
        public decimal PackagePrice { get; set; }
        [DataMember]
        public bool IsPlanPaused { get; set; }

        [DataMember]
        public decimal PlanPrice { get; set; }
        [DataMember]
        public decimal DiscountedPrice { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
    }


    [Serializable]
    [DataContract]
    public class IsEligibleForDoublingDataOffer : ReturnResponse
    {

        [DataMember]
        public bool IsEligible { get; set; }
        [DataMember]
        public bool IsLastRenewalWithDataDoubling { get; set; }
        [DataMember]
        public bool IsEligibleForBoosterDataDoubling { get; set; }
    }

    [Serializable]
    [DataContract]
    public class AvailablePlansByProductCodeResponse : ReturnResponse
    {
        [DataMember]
        public List<AvailablePlansWithPackagesPricing> AvailablePlansWithPackagesPricing { get; set; }
    }

    [Serializable]
    [DataContract]
    public class RecommendedPlansResponse : ReturnResponse
    {
        [DataMember]
        public List<PurchasablePlan> RecommendedPlans { get; set; }
    }

    [Serializable]
    [DataContract]
    public class AvailablePlansWithPackagesPricing
    {
        [DataMember]
        public List<PurchasablePlan> AvailablePlans { set; get; }
        [DataMember]
        public List<PackagesPricingTable> PackagesPricingTable { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }


    [Serializable]
    [DataContract]
    public class PackagesPricingTable
    {
        [DataMember]
        public List<int> Plans { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
        [DataMember]
        public decimal MonthlyNetCost { get; set; }

        [DataMember]
        public string simType { get; set; }
        [DataMember]
        public float DiscountedPriceVATIncl { get; set; }

        [DataMember]
        public float OriginalPriceVATIncl { get; set; }
        [DataMember]
        public float MonthlyNetCostIncl { get; set; }

    }

    [Serializable]
    [DataContract]
    public class RetryRenewal : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public enum PromoDiscountType
    {
        [EnumMember]
        MGM = 1,
        [EnumMember]
        RecurringData = 2,
        [EnumMember]
        SignupDoubleData = 3,
        [EnumMember]
        BoosterDoubleData = 4,
        [EnumMember]
        Booster = 6,
        [EnumMember]
        DiscountAmount = 5,
    }

    [Serializable]
    [DataContract]
    public class SubscripedPacks : ReturnResponse
    {
        [DataMember]
        public List<SubscripedPack> SubscripedPack { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SubscripedPack
    {
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public List<SubscripedPLan> Services { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public List<int> ZonesIDs { get; set; }
        [DataMember]
        public List<string> Countries { get; set; }
        [DataMember]
        public decimal Price { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public int packagestatus { get; set; }
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
        [DataMember]
        public string ServiceStatus { get; set; }
        [DataMember]
        public bool IsCVMPromotion { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SubscripedPLan
    {
        [DataMember]
        public float Price { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public decimal PriceVATExc { get; set; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public string ChargingType { get; set; }
        [DataMember]
        public int ZoneID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public long Remaining { get; set; }
        [DataMember]
        public float Used { get; set; }
        [DataMember]
        public string RemainingUnit { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public bool isBooster { get; set; }
        [DataMember]
        public int SubscriptionID { get; set; }
        [DataMember]
        public string ResetDate { get; set; }
        [DataMember]
        public string CountryCode { get; set; }
        [DataMember]
        public bool PausedRenewal { get; set; }
        [DataMember]
        public bool IsChangeBase { get; set; }
        [DataMember]
        public string NextRenewalDate { get; set; }
        [DataMember]
        public bool IsCVMPromotion { get; set; }
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

    }
    [Serializable]
    [DataContract]
    public enum Packagestatus
    {
        [EnumMember]
        Pending = 1,
        [EnumMember]
        Added = 2,
        [EnumMember]
        Expired = 3,

    }

    [Serializable]
    [DataContract]
    public enum PackageTypeID
    {
        [EnumMember]
        Roming = 5,

        [EnumMember]
        International = 6,


    }

    [Serializable]
    [DataContract]
    public enum epackType
    {
        [EnumMember]
        Mix = 7,

        [EnumMember]
        Single = 8,


    }

    [Serializable]
    [DataContract]
    public enum esort
    {
        [EnumMember]
        price_asc = 1,

        [EnumMember]
        price_desc = 2,

        [EnumMember]
        validity_asc = 3,

        [EnumMember]
        validity_desc = 4,

        [EnumMember]
        weight_asc = 5,

        [EnumMember]
        weight_desc = 6,
    }

    [Serializable]
    [DataContract]
    public class GetContentSubscriptionStatusResponse : ReturnResponse
    {
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public int DaysOfTrailLeft { get; set; }
        [DataMember]
        public bool CanSubscribeToServiceViaVM { get; set; }
        [DataMember]
        public bool IsAvaiableAsPackPromotion { get; set; }
        [DataMember]
        public long PromoOriginalValidity { get; set; }
        [DataMember]
        public long PromoExtendValidity { get; set; }
    }

    [Serializable]
    [DataContract]
    public class StopSubscriptionRenewalResponse : ReturnResponse
    {


    }

    public enum ServiceFilter
    {
        [EnumMember]
        NoFilter = 0,
        [EnumMember]
        HotOffers = 1,
        [EnumMember]
        BestSellers = 2,
        [EnumMember]
        BestValue = 3,
    }   

    [Serializable]
    [DataContract]
    public class EvaluateContentServicesResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { get; set; }
    }


    [Serializable]
    [DataContract]
    public class PackDetailsResponse : ReturnResponse
    {
        [DataMember]
        public string ID { set; get; }
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public int SubscriptionId { set; get; }
        [DataMember]
        public List<Services> Services { set; get; }
        [DataMember]
        public string Validity { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public int packagestatus { set; get; }
        [DataMember]
        public bool PausedRenewal { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string PackageType { set; get; }
        [DataMember]
        public double ValidityInDays { set; get; }
        [DataMember]
        public string packCode { get; set; }
        [DataMember]
        public List<string> Countries { set; get; }
        [DataMember]
        public List<string> Zones { set; get; }

        [DataMember]
        public bool? IsEligible { set; get; }

        [DataMember]
        public int? Weight { set; get; }
        [DataMember]
        public bool EligibleToAutoRenew { set; get; }
        [DataMember]
        public decimal AutoRenewDiscountPercentage { set; get; }
        [DataMember]
        public decimal OriginalPrice { set; get; }

        [DataMember]
        public decimal DiscountAmount { set; get; }
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
        [DataMember]
        public string MVIVAblueStrip { get; set; }

        [DataMember]
        public string MVIVAblueStrip2 { get; set; }

        [DataMember]
        public string MVIVAblueStripIconsUrl1 { get; set; }

        [DataMember]
        public string MVIVAblueStripIconsUrl2 { get; set; }

        [DataMember]
        public string MVIVAofferStartDate { get; set; }

        [DataMember]
        public string MVIVAofferEndDate { get; set; }

        [DataMember]
        public string MVIVAnavigationId5 { get; set; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PriceDetailsObj
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public decimal Value { get; set; }
    }


    [Serializable]
    [DataContract]
    public class OfferListOb
    {

        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int PromotionId { get; set; }
        [DataMember]
        public string PluginCode { get; set; }
        [DataMember]
        public string OfferType { get; set; }
        [DataMember]
        public string NavigationKey { get; set; }
        [DataMember]
        public string PreRequisite { get; set; }
        [DataMember]
        public string GroupName { get; set; }
        [DataMember]
        public Nullable<bool> IsAdvertising { get; set; }
    }


    [Serializable]
    [DataContract]
    public class EnableOPTinResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class PlanSearchFilters
    {
        [DataMember]
        public string Filter { get; set; }
        [DataMember]
        public decimal? MinPrice { get; set; }
        [DataMember]
        public decimal? MaxPrice { get; set; }
        [DataMember]
        public decimal? MinData { get; set; }
        [DataMember]
        public decimal? MaxData { get; set; }
        [DataMember]
        public int? MinCallMin { get; set; }
        [DataMember]
        public int? MaxCallMin { get; set; }
        [DataMember]
        public List<double> Validity { get; set; }
        [DataMember]
        public List<string> CallingDestinations { get; set; }
    }


    [Serializable]
    [DataContract]
    public class AvailablePacksRequest
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public string ProductCodes { get; set; }
        [DataMember]
        public string ServiceTypes { get; set; }
        /// <summary>
        /// Pack type: 7 = Combo/Mix, 8 = Single (Data or Call based on ServiceTypes).
        /// When null or 0, returns all three categories (combo, data, call).
        /// </summary>
        [DataMember]
        public int? PackType { get; set; }
        [DataMember]
        public string Sort { get; set; }
        [DataMember]
        public bool IsEligibleForMviva { get; set; }
        [DataMember]
        public PlanSearchFilters PlanSearchFilters { get; set; }
    }

    /// <summary>
    /// Response for AvailablePacks API when pack type is not specified.
    /// Returns combo, data, and call packs. When a specific pack type is requested, only that category is populated and others are null.
    /// </summary>
    [Serializable]
    [DataContract]
    public class AvailablePacksCombinedResponse : ReturnResponse
    {
        [DataMember]
        public availablePacksResponse combo { get; set; }

        [DataMember]
        public availablePacksResponse data { get; set; }

        [DataMember]
        public availablePacksResponse call { get; set; }
    }
}

public class Message
{
    public string bannerFlag { get; set; }
    public string validityPlan { get; set; }
    public string bonusContentDescription { get; set; }
    public string bonusValidity { get; set; }
    public string bonusAllowanceDataSocialData { get; set; }
    public string bonusAllowanceMin { get; set; }
    public string bonusAllowanceDiscount { get; set; }
    public string blueStrip1 { get; set; }
    public string blueStrip2 { get; set; }
    public string blueStripIconsUrl1 { get; set; }
    public string blueStripIconsUrl2 { get; set; }
    public string navigationId5 { get; set; }    
}

public class PrimaryMessage
{
    public string channelName { get; set; }
    public string language { get; set; }
    public Message message { get; set; }
}

public class Channels
{
    public List<object> secondaryMessage { get; set; }
    public List<PrimaryMessage> primaryMessage { get; set; }
}

public class Offer
{
    public string campaignName { get; set; }
    public string offerName { get; set; }
    public Channels channels { get; set; }
    public string offerStartDate { get; set; }
    public string offerEndDate { get; set; }    
}

public class MVivaOffers
{
    public int lookbackPeriodInDays { get; set; }
    public List<Offer> offers { get; set; }
    public string msisdn { get; set; }
}

public class RootObject
{
    public MVivaOffers mVivaOffers { get; set; }
}


public class BonusItem
{
    public string icon { get; set; }
    public string text { get; set; }
    public string validity { get; set; }
    public string unit { get; set; }
    public string timeSegment { get; set; }
    public string value { get; set; }
    public List<string> flags { get; set; }
    public List<string> social { get; set; }
}
