using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.General;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using static LP.WSC.Core.General.TransformFeatures;
using static LP.WSC.Core.General.TransformToGenericItems;


namespace LP.WSC.Micro.DataContract.GetPreDefinedBundle
{
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesResponse : ReturnResponse
    {
        [DataMember]
        public List<PreDefinedBundle> GetPreDefinedBundle { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeResponse : ReturnResponse
    {
        [DataMember]
        public List<GetPreDefinedBundlesByProductCode> PreDefinedBundles { set; get; }
    }
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV3Response : ReturnResponse
    {
        [DataMember]
        public List<GetPreDefinedBundlesByProductCodeV3> PreDefinedBundles { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PluginInfo
    {
        [DataMember]
        public string PluginCode { get; set; }
        [DataMember]
        public int PluginId { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV3
    {
        [DataMember]
        public List<PreDefinedBundleV3> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetUpsellingPlanResponse : ReturnResponse
    {
        [DataMember]
        public PreDefinedBundleV3 Plan { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCode
    {
        [DataMember]
        public List<PreDefinedBundle> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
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
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }



        //[DataMember]
        //public List<PackagePromotion> Promotions { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PreDefinedBundleV3: MVIVAblueStrips
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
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
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public string PaymentFrequency { get; set; }
        [DataMember]
        public string PlanCode { get; set; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
        [DataMember]
        public decimal MonthlyNetCost { get; set; }
        [DataMember]
        public decimal MonthlyDiscountedPrice { get; set; }
        [DataMember]
        public string simType { get; set; }
        [DataMember]
        public decimal MonthlyDiscountedPriceVATIncl { get; set; }

        [DataMember]
        public decimal DiscountedPriceVATIncl { get; set; }

        [DataMember]
        public decimal PlanCardPrice { get; set; }

        [DataMember]
        public decimal PlanCardDiscountedPrice { get; set; }

        [DataMember]
        public decimal OriginalPriceVATIncl { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
    }

    [Serializable]
    [DataContract]
    public class MVIVAblueStrips
    {
        [DataMember]
        public string MVIVAblueStrip { get; set; }

        [DataMember]
        public string MVIVAblueStrip2 { get; set; }
        [DataMember]
        public string MVIVAblueStrip3 { get; set; }

        [DataMember]
        public string MVIVAblueStripIconsUrl1 { get; set; }

        [DataMember]
        public string MVIVAblueStripIconsUrl2 { get; set; }

        [DataMember]
        public string MVIVAblueStripIconsUrl3 { get; set; }

        [DataMember]
        public string MVIVAofferStartDate { get; set; }

        [DataMember]
        public string MVIVAofferEndDate { get; set; }

        [DataMember]
        public string MVIVAnavigationId5 { get; set; }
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
    public class PromotionDtoValue
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public string Type { get; set; }
        [DataMember] public string Unit { get; set; }
        [DataMember] public long Value { get; set; }
        [DataMember] public double Duration { get; set; }
        [DataMember] public double Commitment { get; set; }
        [DataMember] public double PromotionDuration { get; set; }
        [DataMember] public bool AlreadyUsed { get; set; }
        [DataMember] public bool AlreadyStarted { get; set; }
        [DataMember] public double Worth { get; set; }
        [DataMember] public bool IsOptional { get; set; }
        [DataMember] public bool IsSelected { get; set; }
        [DataMember] public string GroupName { get; set; }
        [DataMember] public double WalletTopupTriggerValue { get; set; }
        [DataMember] public bool IsDouble { get; set; }
        [DataMember] public double WalletTopupTriggerValueV2 { get; set; }
        [DataMember] public string PromotionClass { get; set; }
        [DataMember] public int ExtensionPeriodInDays { get; set; }
        [DataMember] public string SelectedPackages { get; set; }
        [DataMember] public double DiscountAmount { get; set; }
        [DataMember] public bool IsCVM { get; set; }
        [DataMember] public bool IsStandAlone { get; set; }
        [DataMember] public bool IsMetrics { get; set; }
        [DataMember] public string ExpiryDate { get; set; }
        [DataMember] public List<SocialChannels> SocialChannels { get; set; }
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
        [DataMember]
        public int PlanID { get; set; }
        [DataMember]
        public string ChargingType { get; set; }
        [DataMember]
        public int Validity { get; set; }
        [DataMember]
        public List<string> Countries { get; set; }
        [DataMember]
        public List<SocialChannels> SocialChannels { get; set; }
    }

    public class SocialChannels
    {
        public string Code { set; get; }
        public bool IsLimited { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PromotionDTO
    {
        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public long Value { get; set; }

        [DataMember]
        public double Duration { get; set; }

        [DataMember]
        public double Commitment { get; set; }

        [DataMember]
        public double PromotionDuration { get; set; }

        [DataMember]
        public bool AlreadyUsed { get; set; }

        [DataMember]
        public bool AlreadyStarted { get; set; }

        [DataMember]
        public double Worth { get; set; }

        [DataMember]
        public bool IsOptional { get; set; }

        [DataMember]
        public bool IsSelected { get; set; }

        [DataMember]
        public string GroupName { get; set; }

        [DataMember]
        public double WalletTopupTriggerValue { get; set; }

        [DataMember]
        public bool IsDouble { get; set; }

        [DataMember]
        public double WalletTopupTriggerValueV2 { get; set; }

        [DataMember]
        public string PromotionClass { get; set; }

        [DataMember]
        public int ExtensionPeriodInDays { get; set; }

        [DataMember]
        public string SelectedPackages { get; set; }

        [DataMember]
        public double DiscountAmount { get; set; }

        [DataMember]
        public bool IsCVM { get; set; }

        [DataMember]
        public bool IsStandAlone { get; set; }

        [DataMember]
        public bool IsMetrics { get; set; }

        [DataMember]
        public string ExpiryDate { get; set; }
    }

    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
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
    public class PreDefinedBundleResponse : ReturnResponse
    {
        [DataMember]
        public List<GetPreDefinedBundlesByProductCodeV4> PreDefinedBundles { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV4
    {
        [DataMember]
        public List<PreDefinedBundleV4> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PreDefinedBundleV4 : MVIVAblueStrips
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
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
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public string PaymentFrequency { get; set; }
        [DataMember]
        public string PlanCode { get; set; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
        [DataMember]
        public decimal MonthlyNetCost { get; set; }
        [DataMember]
        public decimal MonthlyDiscountedPrice { get; set; }
        [DataMember]
        public string simType { get; set; }
        [DataMember]
        public decimal MonthlyDiscountedPriceVATIncl { get; set; }

        [DataMember]
        public decimal DiscountedPriceVATIncl { get; set; }

        [DataMember]
        public decimal PlanCardPrice { get; set; }

        [DataMember]
        public decimal PlanCardDiscountedPrice { get; set; }

        [DataMember]
        public decimal OriginalPriceVATIncl { get; set; }
        [DataMember]
        public string PackTag { get; set; }
        [DataMember]
        public int ProductCode { set; get; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string CommitmentInDays { set; get; }
        [DataMember]
        public string HighlightService { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<Item> SmartTags { get; set; }
    }
    public class CodeItem
    {
        public string Code { get; set; }
    }



    public class PlanSearchFilters
    {
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public decimal? MinData { get; set; }
        public decimal? MaxData { get; set; }

        public int? MinCallMin { get; set; }
        public int? MaxCallMin { get; set; }

        public List<int> Validity { get; set; }
    }

    public class PlansRequest
    {
        public string MSISDN { get; set; }
        public string ServiceTypes { get; set; }
        public bool IncludeVanityPlan { get; set; }
        public bool Is5G {  get; set; }
        public string Plugins { get; set; } = null;
        public bool IsEligibleForMviva { get; set; } = false;
        public string productCode { get; set; }
        public List<PlanFilter> Filters { get; set; }
    }
    [Serializable]
    [DataContract]
    public class PlanFilter
    {
        [DataMember]
        public int ProductCode { get; set; }
        [DataMember]
        public List<string> Validity { get; set; }
        [DataMember]
        public List<RangeBar> RangeBars { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<string> CallingDestinations { get; set; }
        /// <summary>Pack category: "combo", "data", or "minutes" (call packs).</summary>
        [DataMember(EmitDefaultValue = false)]
        public string PackType { get; set; }
    }
    [Serializable]
    [DataContract]
    public class RangeBar
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public int MinValue { get; set; }
        [DataMember]
        public int MaxValue { get; set; }
        
        [DataMember]
        public bool IsUnlimited { get; set; }
    }    

    [Serializable]
    [DataContract]
    public class PlanFiltersResponse : ReturnResponse
    {
        [DataMember]
        public List<PlanFilter> PlanFilters { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PlanBanner
    {
        [DataMember(EmitDefaultValue = false)]
        public int? UID { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Action { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public BannerDetails Extras { get; set; }
    }

    [Serializable]
    [DataContract]
    public class BannerDetails
    {
        [DataMember(EmitDefaultValue = false)]
        public int ProductCode { get; set; }
    }

    [DataContract]
    [Serializable]
    public class PlanBannersResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<PlanBanner> PlanBannerList { get; set; }

    }

    public enum Brands
    {
        Virgin = 1,
        Friendi = 2,
    }
    public enum Screens
    {

        StoreFront = 1,
        Plans = 2

    }
}
