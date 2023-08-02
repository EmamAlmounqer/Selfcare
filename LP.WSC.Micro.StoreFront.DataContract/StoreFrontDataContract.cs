using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.StoreFront.DataContract
{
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
        public int Vanity { get; set; }
        public int NumberOfCards { get; set; }
    }
    public class AvaiableNumbersForCards
    {
        public int Vanity { get; set; }
        public string Number { get; set; }
    }
    public class AvaiableNumbersWithDetails
    {
        public List<AvaiableNumbersForCards> avaiables { get; set; }
        public VanityDetailsResponse Details { get; set; }
        public string ExtraDetails { get; set; }
        public int Vanity { get; set; }
    }
    [Serializable]
    [DataContract]
    public class VanityDetailsResponse
    {
        [DataMember]
        public List<VanityDetailsData> VanityDetailsDataContracts { set; get; }

        public VanityDetailsResponse()
           : base()
        {
            VanityDetailsDataContracts = new List<VanityDetailsData>();
        }

    }

    [Serializable]
    [DataContract]
    public class PackagePromotion
    {
        [DataMember] public string Type { get; set; }
        [DataMember] public string Value { get; set; }
        [DataMember] public string PromoDTO { get; set; }
        [DataMember] public string PromotionCode { get; set; }
        [DataMember] public int ExtendedValidity { get; set; }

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
    public class CategoryListResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<MainCategory> MainCategoryList { get; set; }

    }

    [DataContract]
    [Serializable]
    public class MainCategory
    {
        [DataMember(EmitDefaultValue = false)]
        public string DeepLink { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<SubCategory> SubCategoryList { get; set; }

    }
    [DataContract]
    [Serializable]
    public class SubCategory
    {
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }

    }
    [DataContract]
    [Serializable]
    public class Card
    {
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
        public string Type { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string PlanName { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int ProductCode { get; set; }
        [DataMember]
        public string SimType { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string ImageSize { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool WebImage { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<Details> DigitalServices { get; set; }//PackagePromotion

        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
        [DataMember]
        public string ExtraDetails { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Title { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description1 { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Description2 { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Number { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string PlanType { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<string> Offers { get; set; }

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
