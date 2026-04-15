using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace LP.StoreFront.Core.DataContract
{
    [Serializable]
    [DataContract]
    public class CardRequest : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int SubCategoryId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int CardShapeId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int ChannelId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int BrandId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsWebHomePageCards { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsChangePlanCards { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsHidden { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool? IsSuggestedPrepaidPlan { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool? IsSuggestedPostpaidPlan { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<int> VisibilityTypeList { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<CardDetail> CardDetailList { get; set; }




    }
    //[Serializable]
    //[DataContract]
    //public class GetChannelsResponse : ReturnResponse
    //{
    //    [DataMember(EmitDefaultValue = false)]
    //    public List<Channel> Channels { get; set; }
    //}
    //public class Channel
    //{
    //    [DataMember(EmitDefaultValue = false)]
    //    public string Name { get; set; }
    //    [DataMember(EmitDefaultValue = false)]
    //    public List<Shape> Shapes { get; set; }
    //}
    [Serializable]
    [DataContract]
    public class GetMainCategoriesResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<MainCategory> List { get; set; }
    }
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class AddResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
    }

    [Serializable]
    [DataContract]
    public class LookupsReponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Lookup> Lookups { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Lookup
    {
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public List<Value> List { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Value
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
    }
    [Serializable]
    [DataContract]
    public class DeleteMainCategoriesResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public bool IsSuccess { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<int> List { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetSubCategoriesResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<SubCategory> List { get; set; }
    }
    [Serializable]

    [DataContract]
    public class GetCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]

        public List<Card> Cards { get; set; }
    }



    [DataContract]
    public class MainCategory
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
        public string Icon { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int BrandId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool DisplayInChangePlan { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool DisplayInStoreFront { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool DisplayOnlyToNonLoggedInUsers { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsHidden { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public bool IsDeleted { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public DateTime? DeletionDate { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string DeeplLink { get; set; }

    }


    [DataContract]
    [Serializable]
    public class SubCategory
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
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
        public bool IsHidden { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool IsDeleted { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool DisplayInStoreFront { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int BrandId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public DateTime? DeletionDate { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsCTAEnabled { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int? CTAId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberOfCardsForWeb { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberOfCardsForApp { get; set; }
        
        [DataMember(EmitDefaultValue = false)]
        public string DeepLink { get; set; }

    }
    public class CardsBySub
    {
        [DataContract]
        [Serializable]
        public class Card
        {
            [DataMember(EmitDefaultValue = false)]
            public int SubCategoryId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int Id { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool IsHidden { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int BrandId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int Order { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int CardShapeId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public string Shape { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool IsWebHomePageCard { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool IsChangePlanCard { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int ChannelId { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool IsDeleted { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public DateTime? DeletionDate { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public List<CardDetail> CardList { get; set; }

        }
    }
    [DataContract]
    [Serializable]
    public class Card : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public int SubCategoryId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsHidden { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int BrandId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int CardShapeId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Shape { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsWebHomePageCard { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsChangePlanCard { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int ChannelId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool IsDeleted { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public DateTime? DeletionDate { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool? IsSuggestedPrepaidPlan { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool? IsSuggestedPostpaidPlan { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<int> CardVisibilityList { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<CardDetail> CardList { get; set; }

    }

    [Serializable]
    [DataContract]
    public class Details
    {

        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
    }
    [Serializable]
    [DataContract]
    public class CardDetail
    {

        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string BackgroundColor { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string PlanName { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Description1Key { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public string Description2Key { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Description1 { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public string Description2 { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool? eSIM { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int? ImageSizeId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string ImageSize { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool? IsWebImage { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int CardTypeId { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public string CardType { get; set; }


        [DataMember(EmitDefaultValue = false)]//used for only getsubbyid
        public string Type { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public int ProductCode { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public string ServiceIds { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string BannerBackgroundColor { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string ImageKey { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string PlanType { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<int> DigitalServices { get; set; }//PackagePromotion

        [DataMember(EmitDefaultValue = false)]
        public List<string> Offers { get; set; }//PackagePromotion

        [DataMember(EmitDefaultValue = false)]
        public bool? WebImage { get; set; }//???


        [DataMember(EmitDefaultValue = false)]
        public int? SubscriptionPerid { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int Vanity { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsHidden { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public bool IsDeleted { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public int? CTAId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public decimal? Price { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public double? GBs { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public double? Minutes { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public string Number { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public string Title_Key { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string PackCode { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Title { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public decimal? DiscountedPrice { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public decimal? DiscountedPercent { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public decimal? DiscountedAmount { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int? PredefinedAmount { get; set; } 
        [DataMember(EmitDefaultValue = false)]
        public int CardId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public DateTime? DeletionDate { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<string> NameListForDigitalServices { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool? EnableOptima { get; set; }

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
    public class SubCategoryRequest
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public bool DisplayInStoreFront { get; set; }
        [DataMember]
        public bool DisplayOnChangePlan { get; set; }
        [DataMember]
        public int BrandId { get; set; }
        [DataMember]
        public int NumberOfCardsForApp { get; set; }
        [DataMember]
        public int NumberOfCardsForWeb { get; set; }
        [DataMember]
        public bool IsCTAEnabled { get; set; }
        //[DataMember]
        //public string CTA { get; set; }
        [DataMember]
        public int? CTAId { get; set; }
        [DataMember]
        public string DeepLink { get; set; }

    }
    [Serializable]
    [DataContract]
    public class MainCategoryRequest
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int Order { get; set; }
        [DataMember]
        public int BrandId { get; set; }
        [DataMember]
        public bool DisplayInChangePlan { get; set; }
        [DataMember]
        public bool DisplayInStorefront { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool DisplayOnlyToNonLoggedInUsers { get; set; }
        [DataMember]
        public string DeepLink { get; set; }
        [DataMember]
        public bool IsHidden { get; set; }
    }
    [Serializable]
    [DataContract]
    public class ConfigurationRequest
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Value { get; set; }
    }

    [Serializable]
    [DataContract]
    public class DeleteCategoryResponse : ReturnResponse
    {
        [DataMember]
        public bool IsDeleted { get; set; }
        [DataMember]
        public List<int> SubCategoryList { get; set; }
    }


    [Serializable]
    [DataContract]
    public class DeleteSubCategoryResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<int> CardList { get; set; }
    }



    [Serializable]
    [DataContract]
    public class GetChangePlanCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }
    }
    

    [Serializable]
    [DataContract]
    public class GetPostpaidPlanCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetPrepaidPlanCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetWebHomePageCardsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }
    }
    
    [Serializable]
    [DataContract]
    public class EligibleProductCodesResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public string Key { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Value { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Codes { get; set; }

    }

    [Serializable]
    [DataContract]
    public class GetSubCategoryByIdResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int ChannelId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int ShapeId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }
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
        public bool IsHidden { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool IsDeleted { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public bool DisplayInStoreFront { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int BrandId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public DateTime? DeletionDate { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool IsCTAEnabled { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string CTA { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int? CTAId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberOfCardsForWeb { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int NumberOfCardsForApp { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<Card> Cards { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetChannelConfigurationsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<ChannelConfiguration> List { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetCardShapesResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Shape> Shapes { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetChannelsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Channel> Channels { get; set; }
    }

    public class Channel
    {
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<Shape> Shapes { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetLastMainIdResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public int MainId { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetAttachedListByIdResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<int> List { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetCardsBySubCategoryIdResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<CardsBySub.Card> Cards { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Shape
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<Type> Types { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Type
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetVanityDetailsResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<VanityDetail> List { get; set; }
    }
    [Serializable]
    [DataContract]
    public class VanityDetail
    {
        [DataMember(EmitDefaultValue = false)]
        public int VanityID { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ChannelConfiguration : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int ChaneelId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int BrandId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Key { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Value { get; set; }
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
        public string PlanIds { get; set;  }

    }

    [Serializable]
    [DataContract]
    public class GetBannersResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<BannerDTO> BannerList { get; set; }
    }

    [Serializable]
    [DataContract]
    public class BrowsePlansDTO
    {
        [DataMember(EmitDefaultValue = false)]
        public string ProductCode { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public Nullable<decimal> Price { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetBrowsePlansResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<BrowsePlansDTO> BrowsePlanList { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PopularPlansDTO
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string ProductCode { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int BundleId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string PlanCode { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string PackTag { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public string SmartTags { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public List<PopularPlansDetailsDTO> Plans { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PopularPlansDetailsDTO
    {
        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int BundleId { get; set; }
        [DataMember(EmitDefaultValue = false)]
        public int PlanID { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetPopularPlansResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<PopularPlansDTO> PopularPlanList { get; set; }
    }
    #region Tree
    [Serializable]
    [DataContract]
    public class StoreFrontTreeResponse : ReturnResponse
    {
        [DataMember(EmitDefaultValue = false)]
        public List<Tree.MainCategory> MainCategory { get; set; }
    }
    public class Tree
    {
        [Serializable]
        [DataContract]
        public class MainCategory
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
            public string Icon { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int BrandId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool DisplayInChangePlan { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool DisplayInStoreFront { get; set; }


            [DataMember(EmitDefaultValue = false)]
            public bool IsHidden { get; set; }


            [DataMember(EmitDefaultValue = false)]
            public bool IsDeleted { get; set; }


            [DataMember(EmitDefaultValue = false)]
            public int Order { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public DateTime? DeletionDate { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public string DeepLink { get; set; }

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
            public int? Vanity { get; set; }
            [DataMember(EmitDefaultValue = false)]//added
            public int Order { get; set; }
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
            public bool IsHidden { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool IsDeleted { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool DisplayInStoreFront { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public int BrandId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public DateTime? DeletionDate { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool IsCTAEnabled { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string CTA { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int NumberOfCardsForWeb { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public int NumberOfCardsForApp { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string DeepLink { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public List<Cards> Cards { get; set; }

        }
        [DataContract]
        [Serializable]
        public class Cards
        {
            [DataMember(EmitDefaultValue = false)]
            public int SubCategoryId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int Id { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool IsHidden { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int BrandId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int Order { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int CardShapeId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public string Shape { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public string BannerBackgroundColor { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public bool IsDeleted { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public DateTime DeletionDate { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public int ChannelId { get; set; }

            [DataMember(EmitDefaultValue = false)]
            public List<Tree.CardDetail> CardList { get; set; }

        }

        [Serializable]
        [DataContract]
        public class CardDetail
        {

            [DataMember(EmitDefaultValue = false)]
            public int Id { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string ImageKey { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string BannerBackgroundColor { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string BackgroundColor { get; set; }// for customized card
            [DataMember(EmitDefaultValue = false)]
            public int Order { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string PlanName { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Description1 { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Description1Key { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Description2 { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Description2Key { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool? eSIM { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public int? ImageSizeId { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string ImageSize { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string SimType { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool IsWebImage { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public int CardTypeId { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Type { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public int ProductCode { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string ServiceIds { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string PlanType { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public List<string> DigitalServices { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public List<string> Offers { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public List<int> DigitalServicesIdList { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool? WebImage { get; set; }//???
            [DataMember(EmitDefaultValue = false)]
            public int? SubscriptionPerid { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public int Vanity { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool IsHidden { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool IsDeleted { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string CTA { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public decimal? Price { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public double? GBs { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public double? Minutes { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Number { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string PackCode { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Title { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public string Title_Key { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public decimal DiscountedPrice { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public decimal DiscountedPercent { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public decimal DiscountedAmount { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public int? PredefinedAmount { get; set; }
            [DataMember(EmitDefaultValue = false)]
            public bool? EnableOptima { get; set; }
        }

    }
    [Serializable]
    [DataContract]
    public class MainCategoryList
    {

        [DataMember(EmitDefaultValue = false)]
        public int Id { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Name { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public int BrandId { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool DisplayInChangePlan { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public bool DisplayInStoreFront { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public bool IsHidden { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public bool IsDeleted { get; set; }


        [DataMember(EmitDefaultValue = false)]
        public int Order { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public DateTime? DeletionDate { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string DeeplLink { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public List<SubCategory> SubCategoryList { get; set; }

    }



    #endregion

    #region Enums
    [Serializable]
    [DataContract]
    public enum Channels
    {
        [EnumMember]
        Web = 1,
        [EnumMember]
        App = 2,
        [EnumMember]
        Both = 3,
    }

    [Serializable]
    [DataContract]
    public enum Systems
    {
        [EnumMember]
        SelfCare = 1,
        [EnumMember]
        SupportTool = 2,
    }

    [Serializable]
    [DataContract]
    public enum Brands
    {
        [EnumMember]
        Virgin = 1,
        [EnumMember]
        Friendi = 2,
        [EnumMember]
        Both = 3,

    }
    [Serializable]
    [DataContract]
    public enum TreeItems
    {
        [EnumMember]
        MainCategory = 1,
        [EnumMember]
        SubCategory = 2,
        [EnumMember]
        Card = 3,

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
    public enum FriendiCardShapes
    {
        SingleBanner = 7,
        SliderBanner = 8,
        SwipeBanner = 9,
        VerticalCard = 10,
        HorizontalCard = 11,
        NumberCard = 12,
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
        PredefinedDenominationCard = 17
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
        PredefinedDenominationCard = 18
    }
    #endregion



}

