using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.PelatroIntergration
{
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

    public class ThirdPartyOffer
    {
        public string campaignName { get; set; }
        public string offerName { get; set; }
        public string offerStartDate { get; set; }
        public string offerEndDate { get; set; }
        public string offerCategory { get; set; }
        public string offerSubCategory { get; set; }
        public int campaignId { get; set; }
        public long priority { get; set; }
        public string Id { get; set; }
        public Channels channels { get; set; }
        // Other properties as needed...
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
        public string blueStrip3 { get; set; }
        public string remainingEffort { get; set; }
        public string categoryPriority { get; set; }
        public string categoryName { get; set; }
        public string category { get; set; }
        public string planPriceDiscounted { get; set; }
        public string planPriceOriginal { get; set; }
        public string bonusAllowanceDataSocialData { get; set; }
        public string bonusAllowanceMin { get; set; }
        public string bonusAllowanceDiscount { get; set; }
        public string bonusValidity { get; set; }
        public string bonusContentDescription { get; set; }
        public string planIdEventId { get; set; }
        public string blueStripIconsUrl1 { get; set; }
        public string blueStripIconsUrl2 { get; set; }
        public string blueStripIconsUrl3 { get; set; }
        public string navigationId1 { get; set; }
        public string navigationId5 { get; set; }
        public string bannerFlag { get; set; }
        // Other properties as needed...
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
        // Add other properties as needed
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

    // Classes for the nested JSON properties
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

    public class TargetJson
    {
        public int ID { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public double Value { get; set; }
        public double Duration { get; set; }
        public int Commitment { get; set; }
        public int PromotionDuration { get; set; }
        public bool AlreadyUsed { get; set; }
        public bool AlreadyStarted { get; set; }
        public double Worth { get; set; }
        public bool IsOptional { get; set; }
        public bool IsSelected { get; set; }
        public string GroupName { get; set; }
        public double WalletTopupTriggerValue { get; set; }
        public bool IsDouble { get; set; }
        public double WalletTopupTriggerValueV2 { get; set; }
        public string PromotionClass { get; set; }
        public int ExtensionPeriodInDays { get; set; }
        public string SelectedPackages { get; set; }
        public double DiscountAmount { get; set; }
        public bool IsCVM { get; set; }
        public bool IsStandAlone { get; set; }
        public bool IsMetrics { get; set; }
        public string ExpiryDate { get; set; }
        public string timeSegment { get; set; }
        public string text { get; set; }
        public List<string> Social { get; set; }
        public List<string> flags { get; set; }

    }
}
