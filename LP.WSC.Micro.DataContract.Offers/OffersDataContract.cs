using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Offers
{
    [Serializable]
    [DataContract]
    public class OffersListResponse : ReturnResponse
    {
        [DataMember]
        public List<Offer> Offers { set; get; }
    }


    [Serializable]
    [DataContract]
    public class Offer
    {
        [DataMember]
        public string PromotionId { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string Unit { set; get; }

        [DataMember]
        public decimal Value { set; get; }

        [DataMember]
        public string NavigationKey { set; get; }

        [DataMember]
        public bool IsApplied { set; get; }

        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public string OfferType { set; get; }

        [DataMember]
        public bool IsOfferRemovable { set; get; }

        [DataMember]
        public string GroupName { set; get; }

        [DataMember]
        public double PromotionDuration { set; get; }

        [DataMember]
        public bool IsAdvertising { set; get; } // For ATL 

        [DataMember]
        public string PromoCode { set; get; }

        [DataMember]
        public int VanityId { set; get; }

        [DataMember]
        public int eligiblePlanIds { set; get; }

        [DataMember]
        public int[][] PlanIds { set; get; }

    }






    [Serializable]
    [DataContract]
    public class ApplyOfferResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class RemoveOfferResponse : ReturnResponse
    {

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
    public class MvivaOffersResponse : ReturnResponse
    {
        [DataMember]
        public List<MappedOfferGroup> OfferGroups { get; set; }

    }


    [Serializable]
    [DataContract]
    public class MappedOfferGroup
    {
        [DataMember]
        public int group_id { get; set; }
        [DataMember]
        public string offerCategory { get; set; }
        [DataMember]
        public string categoryName { get; set; }
        [DataMember]
        public int show_max_offer { get; set; }
        [DataMember]
        public bool show_view_all { get; set; }
        [DataMember]
        public int categoryPriority { get; set; }
        [DataMember]
        public List<MappedOffer> offers { get; set; }
    }

    public class MappedOffer
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public int campaignId { get; set; }
        [DataMember]
        public long priority { get; set; }
        [DataMember]
        public string cardStyle { get; set; }
        [DataMember]
        public string imageIdUrl { get; set; }
        [DataMember]
        public string header { get; set; }
        [DataMember]
        public string text { get; set; }
        [DataMember]
        public string buttonText { get; set; }
        [DataMember]
        public string buttonFunction { get; set; }
        [DataMember]
        public string validity { get; set; }
        [DataMember]
        public string validityPlan { get; set; }
        [DataMember]
        public string remainingEffort { get; set; }
        [DataMember]
        public string blueStrip { get; set; }
        [DataMember]
        public string blueStrip2 { get; set; }
        [DataMember]
        public string offerCategory { get; set; }
        [DataMember]
        public string categoryName { get; set; }
        [DataMember]
        public string offerName { get; set; }
        [DataMember]
        public string offerStartDate { get; set; }
        [DataMember]
        public string offerEndDate { get; set; }
        [DataMember]
        public string planPriceDiscounted { get; set; }
        [DataMember]
        public string planPriceOriginal { get; set; }
        [DataMember]
        public string bonusAllowanceDataSocialData { get; set; }
        [DataMember]
        public string bonusAllowanceMin { get; set; }
        [DataMember]
        public string bonusValidity { get; set; }
        [DataMember]
        public string bonusContentDescription { get; set; }
        [DataMember]
        public string bonusAllowanceDiscount { get; set; }
        [DataMember]
        public string planIdEventId { get; set; }
        [DataMember]
        public string blueStripIconsUrl1 { get; set; }
        [DataMember]
        public string blueStripIconsUrl2 { get; set; }
        [DataMember]
        public string navigationId5 { get; set; }
        [DataMember]
        public string bannerFlag { get; set; }
        [DataMember]
        public List<PreDefinedPlan> Plans { get; set; }

        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
        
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

    }
    public class ThirdPartyResponse
    {
        public mVivaOffers mVivaOffers { get; set; }
    }

    public class mVivaOffers
    {
        public int lookbackPeriodInDays { get; set; }
        public List<ThirdPartyOffer> offers { get; set; }
        public string msisdn { get; set; }
    }

    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }
    public class ThirdPartyOffer
    {
        public string campaignName { get; set; }
        public string offerName { get; set; }
        public string offerStartDate { get; set; }
        public string offerEndDate { get; set; }
        public string offerCategory { get; set; }
        public int campaignId { get; set; }
        public long priority { get; set; }
        public string Id { get; set; }
        public Channels channels { get; set; }
        // Other properties as needed...
    }

    public class Channels
    {
        public List<PrimaryMessage> primaryMessage { get; set; }
    }

    public class PrimaryMessage
    {
        public Message message { get; set; }
    }

    public class Message
    {
        public string header { get; set; }
        public string text { get; set; }
        public string buttonText { get; set; }
        public string buttonFunction { get; set; }
        public string cardStyle { get; set; }
        public string imageIdUrl { get; set; }
        public string validityPlan { get; set; }
        public string blueStrip1 { get; set; }
        public string blueStrip2 { get; set; }
        public string remainingEffort { get; set; }
        public string categoryPriority { get; set; }
        public string categoryName { get; set; }
        public string planPriceDiscounted { get; set; }
        public string planPriceOriginal { get; set; }
        public string bonusAllowanceDataSocialData { get; set; }
        public string bonusAllowanceMin { get; set; }
        public string bonusValidity { get; set; }
        public string bonusContentDescription { get; set; }
        public string bonusAllowanceDiscount { get; set; }
        public string planIdEventId { get; set; }
        public string blueStripIconsUrl1 { get; set; }
        public string blueStripIconsUrl2 { get; set; }
        public string navigationId5 { get; set; }
        public string bannerFlag { get; set; }
        // Other properties as needed...
    }

    [Serializable]
    [DataContract]
    public class IsEligibleForMvivaResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { get; set; }
    }

}
