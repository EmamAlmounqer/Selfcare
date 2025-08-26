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
        public string planIdEventId { get; set; }
        public string blueStripIconsUrl1 { get; set; }
        public string blueStripIconsUrl2 { get; set; }
        public string navigationId5 { get; set; }
        public string bannerFlag { get; set; }
        // Other properties as needed...
    }
}
