using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.MGM
{
    [Serializable]
    [DataContract]
    public class MGMPromoResponse : ReturnResponse
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public int Value { get; set; }
        [DataMember]
        public string PromotionCategory { get; set; }
    }

    [Serializable]
    [DataContract]
    public class MGMCodeDetailsResponse : ReturnResponse
    {
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public DateTime? CanGenerateAfter { get; set; }
    }
    [Serializable]
    [DataContract]
    public class MGMRecentRefereesResponse : ReturnResponse
    {
        [DataMember]
        public List<Referees> Referees { get; set; }
        [DataMember]
        public Limits Limits { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Referees
    {
        [DataMember]
        public string MSISDN { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Limits
    {
        [DataMember]
        public int MaxAllowed { get; set; }
        [DataMember]
        public int Remaining { get; set; }
    }






    [Serializable]
    [DataContract]
    public class MGMCodeResponse : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class MGMPromotionsResponse : ReturnResponse
    {
        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public string Value { set; get; }

        [DataMember]
        public List<availablePacks> EligibleServices { set; get; }
    }

    [Serializable]
    [DataContract]
    public class availablePacks : ReturnResponse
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
        public List<PriceDetailsObj> PriceDetails { get; set; }
    }


    [Serializable]
    [DataContract]
    public class Services : ReturnResponse
    {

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
        public SocialChannels SocialChannels { get; set; }
        [DataMember]
        public decimal? WalletTopupTriggerValue { get; set; }
        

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
    public class SizeType
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public double Size { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PromotionsValue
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
        public int Commitment { get; set; }

        [DataMember]
        public int PromotionDuration { get; set; }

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
        public string WalletTopupTriggerValue { get; set; }

        [DataMember]
        public bool IsDouble { get; set; }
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
        public double Price { get; set; }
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
        public double PromotionDuration { get; set; }
        [DataMember]
        public double promotionDuration { get; set; }
        [DataMember]
        public string PromotionExpiryDate { get; set; }
        [DataMember]
        public string PromotionCode { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }

    }

    

    [Serializable]
    [DataContract]
    public class SocialChannels
    {
        public string Code { set; get; }
        public bool IsLimited { set; get; }
    }
}
