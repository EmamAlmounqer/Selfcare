using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Ads
{
    [Serializable]
    [DataContract]
    public class DismissAdSResponse : ReturnResponse
    {


    }

    [Serializable]
    [DataContract]
    public class GetAdSResponse : ReturnResponse
    {
        //[DataMember]
        //public List<Ads> ads { set; get; }
        [DataMember]
        public int UID { set; get; }

        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public Dictionary<string, string> Extras { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetAdS
    {
        //[DataMember]
        //public List<Ads> ads { set; get; }
        [DataMember]
        public int UID { set; get; }

        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public Dictionary<string, string> Extras { set; get; }

        [DataMember]
        public string DTO { set; get; }
        [DataMember]
        public MappedOffer MVivaOffer { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Ads
    {

        [DataMember]
        public int UID { set; get; }

        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public Dictionary<string, string> Extras { set; get; }


    }


    [Serializable]
    [DataContract]
    public class GetListOfAdSResponse : ReturnResponse
    {
      
        [DataMember]
        public List<GetAdS> ListOfAds { set; get; }

    }


    [DataContract]
    [Serializable]
    public class GetTWTBannerRequest
    {
        public string msisdn { get; set; }
        public string transactionID { get; set; }
        public string transactionTimestamp { get; set; }
        public string language { get; set; }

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
        public bool onlyBanner { get; set; }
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
        public string remainingEffort { get; set; }
        [DataMember]
        public string blueStrip { get; set; }
        [DataMember]
        public string blueStrip2 { get; set; }
        [DataMember]
        public string offerCategory { get; set; }
        [DataMember]
        public string offerSubCategory { get; set; }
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
        public string planIdEventId { get; set; }
        [DataMember]
        public string blueStripIconsUrl1 { get; set; }
        [DataMember]
        public string blueStripIconsUrl2 { get; set; }
        [DataMember]
        public string navigationId5 { get; set; }
        [DataMember]
        public string deepLink { get; set; }
        [DataMember]
        public string bannerFlag { get; set; }
    }
}
