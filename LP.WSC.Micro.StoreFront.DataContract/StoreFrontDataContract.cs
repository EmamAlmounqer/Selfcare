using LP.WSC.Core.General;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using static LP.WSC.Core.General.TransformFeatures;
using static LP.WSC.Core.General.TransformToGenericItems;

namespace LP.WSC.Micro.StoreFront.DataContract
{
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
        public List<SocialChannels> SocialChannels { get; set; }
    }

    public class SocialChannels
    {
        public string Code { set; get; }
        public bool IsLimited { set; get; }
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

    public class VanityNumbers
    {
        public List<int> Ids { get; set; }
        public int Vanity { get; set; }
        public int NumberOfCards { get; set; }
    }
    public class AvaiableNumbersForCards
    {
        public int CardId { get; set; }
        public int Vanity { get; set; }
        public string Number { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV3 : IDisposable
    {
        private bool disposed = false;

        [DataMember]
        public List<PreDefinedBundleV3> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }


        // Implement IDisposable
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Destructor (finalizer)
        ~GetPreDefinedBundlesByProductCodeV3()
        {
            Dispose(false);
        }

        // Custom Dispose method
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Dispose of managed resources (if any)
                    // Put your custom cleanup logic here
                    PreDefinedBundle?.Clear();
                }

                // Dispose of unmanaged resources (if any)
                // Put your custom cleanup logic here

                disposed = true;
            }
        }

    }

    public class AvaiableNumbersWithDetails : IDisposable
    {
        public List<AvaiableNumbersForCards> avaiables { get; set; }
        public VanityDetailsResponse Details { get; set; }
        public string ExtraDetails { get; set; }
        public int Vanity { get; set; }

        private bool disposed = false;

        // Implement IDisposable
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Destructor (finalizer)
        ~AvaiableNumbersWithDetails()
        {
            Dispose(false);
        }

        // Custom Dispose method
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Dispose of managed resources (if any)
                    // Put your custom cleanup logic here
                    avaiables?.Clear();
                }

                // Dispose of unmanaged resources (if any)
                // Put your custom cleanup logic here

                disposed = true;
            }
        }
    }
    [Serializable]
    [DataContract]
    public class VanityDetailsResponse : IDisposable
    {
        [DataMember]
        public List<VanityDetailsData> VanityDetailsDataContracts { set; get; }

        public VanityDetailsResponse()
           : base()
        {
            VanityDetailsDataContracts = new List<VanityDetailsData>();
        }
        private bool disposed = false;

        // Implement IDisposable
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Destructor (finalizer)
        ~VanityDetailsResponse()
        {
            Dispose(false);
        }

        // Custom Dispose method
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Dispose of managed resources (if any)
                    // Put your custom cleanup logic here
                    VanityDetailsDataContracts?.Clear();
                }

                // Dispose of unmanaged resources (if any)
                // Put your custom cleanup logic here

                disposed = true;
            }
        }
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
    public class VanityPlansDetails
    {

        #region Public Properties

        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public bool IsChangeBase { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public decimal Discountprice { get; set; }

        [DataMember]
        public int SubscriptionID { get; set; }

        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public string Validity { get; set; }

        [DataMember]
        public int Value { get; set; }

        [DataMember]
        public string ChargingType { get; set; }

        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }

        #endregion Public Properties

    }
    [Serializable]
    [DataContract]
    public class VanityDetailsData
    {
        #region Public Constructors

        public VanityDetailsData()
        {
            Plans = new List<VanityPlansDetails>();

        }

        #endregion Public Constructors

        #region Public Properties

        [DataMember]
        public string Commitment { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public List<VanityPlansDetails> Plans { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public decimal Discountprice { get; set; }

        [DataMember]
        public int VanityID { get; set; }

        [DataMember]
        public string Vanity_Name { get; set; }

        [DataMember]
        public decimal DiscountPercentage { get; set; }

        [DataMember]
        public decimal DiscountAmount { get; set; }

        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }

        #endregion Public Properties
    }
    [Serializable]
    [DataContract]
    public class AvailableNumbersWithVanityLevelResponse
    {
        [DataMember]
        public List<AvailableNumbersWithVanityLevel> AvailableNumbers { set; get; }
        public AvailableNumbersWithVanityLevelResponse()
            : base()
        {
            AvailableNumbers = new List<AvailableNumbersWithVanityLevel>();
        }
    }
    [Serializable]
    [DataContract]
    public class AvailableNumbersWithVanityLevel
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public int VanityLevel { set; get; }
    }

    [Serializable]
    [DataContract]
    public class AvailableNumbers
    {
        [DataMember]
        public string phoneNumber { set; get; }
        [DataMember]
        public int VanityLevel { set; get; }

    }

    [DataContract]
    [Serializable]
    public class Mesurment
    {
        [DataMember(EmitDefaultValue = false)]

        public double Value { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public string Unit { get; set; }
    }


    public class HomePageCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]

        public List<Card> HomePageCards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class ChangePlanCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class GetSubCategoryByIdResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string NameKey { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string NameColor { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string DescriptionKey { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string DescriptionColor { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberPfCardForWeb { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int? Vanity { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberOfCardForApp { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class CategoryListResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<MainCategory> MainCategoryList { get; set; }

    }
    [DataContract]
    [Serializable]
    public class PrepaidPlansExplorerResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class PostpaidPlansExplorerResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }

    [DataContract]
    [Serializable]
    public class MainCategory
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string DeepLink { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool DisplayInChangePlan { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string NameKey { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string NameColor { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Icon { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<SubCategory> SubCategoryList { get; set; }

    }
    [DataContract]
    [Serializable]
    public class SubCategory
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string NameKey { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string NameColor { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string DescriptionKey { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string DescriptionColor { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberPfCardForWeb { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int? Vanity { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberOfCardForApp { get; set; }
        
        [DataMember(EmitDefaultValue = false)]
        public string DeepLink { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class Card
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Shape { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<CardDetails> CardList { get; set; }

    }
    [DataContract]
    [Serializable]
    public class Cards
    {
        [DataMember(EmitDefaultValue = false)]
        public string Shape { get; set; }

        public List<CardDetails> CardList { get; set; }

    }
    [DataContract]
    [Serializable]
    public class BooleanResult : ReturnResponse
    {
       

    }

    //[DataContract]
    //[Serializable]
    public class Details
    {

        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
    }
    [Serializable]
    [DataContract]
    public class CardDetails
    {

        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Type { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string PlanName { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int ProductCode { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string SimType { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string ImageSize { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool? WebImage { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string ImageKey { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string BannerBackgroundColor { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<Details> DigitalServices { get; set; }//PackagePromotion

        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string ExtraDetails { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Title { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Title_Key { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description1 { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description1Key { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description2 { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description2Key { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Number { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool? eSIM { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string PlanType { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int PredefinedAmount { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<string> Offers { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool? EnableOptima { get; set; }

    }
    [Serializable]
    [DataContract]
    public class ExtraDetails
    {
        [DataMember(EmitDefaultValue = false)]

        public Mesurment Minutes { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public Mesurment GBs { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public int SubscriptionPeriod { get; set; }
        [DataMember]
        public int Vanity { get; set; }
        [DataMember]

        public decimal OriginalPrice { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public decimal DiscountedPrice { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public decimal DiscountPercentage { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public decimal DiscountAmount { get; set; }
        [DataMember(EmitDefaultValue = false)]

        public List<Details> OfferDetails { get; set; }
        public List<Details> DigitalServices { get; set; }
    }


    [Serializable]
    [DataContract]
    public class BannerDTO
    {
        [DataMember(EmitDefaultValue = false)]
        public int? UID { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Action { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public BannerDetailsDTO Extras { get; set; }
    }

    [Serializable]
    [DataContract]
    public class BannerDetailsDTO
    {
        [DataMember(EmitDefaultValue = false)]
        public Nullable<System.DateTime> ValidTill { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CampaignId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string HighlightColor { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string ReferralBonus { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public Nullable<int> Limit { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string TermsUrl { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Category { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Tag { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public Nullable<System.DateTime> AvailableFrom { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public Nullable<int> ProductCode { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string PlanIDs { get; set; }

    }

    [DataContract]
    [Serializable]
    public class BannersResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<BannerDTO> BannerList { get; set; }

    }

    [Serializable]
    [DataContract]
    public class PlanData
    {

        [DataMember(EmitDefaultValue = false)]

        public int ProductCode { get; set; }

        [DataMember]

        public decimal? PlanCardPrice { get; set; }
        [DataMember]
        public decimal? PlanCardPriceVatIncl { get; set; }
    }

    [DataContract]
    [Serializable]
    public class BrowsePlansResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<PlanData> BrowsePlanList { get; set; }

    }   

    [Serializable]
    [DataContract]
    public class PopularPlansResponse : ReturnResponse
    {
        [DataMember]
        public List<PreDefinedBundleV4> PreDefinedBundle { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PopularPlans
    {
        [DataMember]
        public List<PreDefinedBundleV4> PreDefinedBundle { set; get; }        
    }

    [Serializable]
    [DataContract]
    public class PreDefinedBundleV4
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
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string CommitmentInDays { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<Item> SmartTags { get; set; }

    }
   
    #region Enums
    public enum Brands
    {
        Virgin = 1,
        Friendi = 2,
    }

    public enum Channels
    {
        Web = 1,
        App = 2,
        Both = 3
    }

    public enum VirginCardShapes
    {
        SingleBanner = 1,
        SliderBanner = 2,
        SwipeBanner = 3,
        VerticalCard = 4,
        HorizontalCard = 5,
        NumberCard = 6,
    }
    public enum VirginCardTypes
    {
        PredefinedPlanBanner = 1,
        CustomisedPlanBanner = 2,
        NumbersBanner = 3,
        MNPBanner = 4,
        DefaultBanner = 5,
        RechargeCards = 6,
        CVMCard = 7,
    }
    public enum FriendiCardTypes
    {
        PredefinedPlanBanner = 8,
        CustomisedPlanBanner = 9,
        NumbersBanner = 10,
        MNPBanner = 11,
        DefaultBanner = 12,
        RechargeCards = 13,
        CVMCard = 14,
    }
    #endregion
}
