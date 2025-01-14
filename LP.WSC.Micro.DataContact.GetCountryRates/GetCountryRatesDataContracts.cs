using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.GetCountryRates
{
    public class CountryTranslation
    {
        public string Name { set; get; }
        public string ISO3 { set; get; }
        public string Language { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetCountryRatesResponse : ReturnResponse
    {
        [DataMember]
        public string Operator { get; set; }
        [DataMember]
        public string CountryCode { get; set; }
        [DataMember]
        public string CountryCodeISO2 { get; set; }
        [DataMember]
        public string DialCode { get; set; }
        [DataMember]
        public string CountryName { get; set; }

        [DataMember]
        public bool IsIncludedInInterPacks { get; set; }

        [DataMember]
        public Outgoingcallrates OutgoingCallRates { get; set; }

        [DataMember]
        public Roamingcallsrates RoamingCallsRates { get; set; }

        [DataMember]
        public object[] Translations { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetCountryHistoryRatesResponse : ReturnResponse
    {
        [DataMember]
        public string CountryCode { get; set; }
        [DataMember]
        public string CountryCodeISO2 { get; set; }
        [DataMember]
        public string DialCode { get; set; }
        [DataMember]
        public string CountryName { get; set; }

        [DataMember]
        public bool IsIncludedInInterPacks { get; set; }

        [DataMember]
        public Outgoingcallrates OutgoingCallRates { get; set; }

        [DataMember]
        public Roamingcallsrates RoamingCallsRates { get; set; }

        [DataMember]
        public object[] Translations { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetSearchHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<GetCountryHistoryRatesResponse> CountriesRates { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetCountriesRatesResponse : ReturnResponse
    {
        [DataMember]
        public List<GetCountryRatesResponse> CountriesRates { get; set; }
    }

    [Serializable]
    [DataContract]
    public class includeCountry
    {
        [DataMember]
        public string CountryName { set; get; }

        [DataMember]
        public string CountryCode { set; get; }

        [DataMember]
        public string ISO_2Code { set; get; }

        [DataMember]
        public string ISO_3Code { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Outgoingcallrates
    {
        //[DataMember]
        //public string Operator { set; get; }
        [DataMember]
        public Price CallsPrice { set; get; }

        [DataMember]
        public Price SMSPrice { set; get; }

        [DataMember]
        public Price CallsPriceOffPeak { set; get; }

        [DataMember]
        public Price SMSPriceOffPeak { set; get; }




    }

    [Serializable]
    [DataContract]
    public class Price
    {
        [DataMember]
        public Nullable<float> Amount = null;

        [DataMember]
        public string Unit { set; get; }

        [DataMember]
        public string Currency { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Roamingcallsrates
    {
        [DataMember]
        public List<string> PreferedCarriers { get; set; }

        [DataMember]
        public CarrierRating PreferedCarriersRating { get; set; }

        [DataMember]
        public CarrierRating OtherCarriersRating { get; set; }

        [DataMember]
        public List<string> OtherCarriers { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CarrierRating
    {
        [DataMember]
        public Price InsideCountryPrice { get; set; }

        [DataMember]
        public Price BackToHomePrice { get; set; }

        [DataMember]
        public Price ToAnotherCountryPrice { get; set; }

        [DataMember]
        public Price CallReceivingPrice { get; set; }

        [DataMember]
        public Price SMSSendingPrice { get; set; }

        [DataMember]
        public Price SMSReceivingPrice { get; set; }

        [DataMember]
        public Price RoamingData { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetInternationalPlanCountriesResponse : ReturnResponse
    {
        [DataMember]
        public List<includeCountry> Country { set; get; }
    }

    [Serializable]
    [DataContract]
    public enum eRomingState
    {
        [EnumMember]
        Call_back_to_UAE = 1,

        [EnumMember]
        Call_inside_visited_country = 2,

        [EnumMember]
        Call_to_another_country = 3,

        [EnumMember]
        Inbound_calls = 4,

        [EnumMember]
        Sending_SMS = 5,

        [EnumMember]
        Receiving_SMS = 6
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

    public class RegionsandCountries
    {
        public string Countries { get; set; }
        public string RegionName { get; set; }
        public int? RegionID { get; set; }
    }

    public class Regions
    {
        public List<string> Countries { get; set; }
        public Region Region { get; set; }
    }
    public class Region
    {
        public string RegionName { get; set; }
        public int? RegionID { get; set; }
    }
    public class InternationalPlan
    {
        public int ID { get; set; }
        public float Price { get; set; }
        public int SubscriptionID { get; set; }
        public string Validity { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public double Value { get; set; }
        public Region Region { get; set; }


    }

    public class InternationalRatingResponse : ReturnResponse
    {
        public List<Regions> Regions { get; set; }
        public List<InternationalPlan> InternationalPlans { get; set; }
    }



    public class CurrentPlan
    {
        public string ExpiryDate { get; set; }
        public Region Region { get; set; }
        public double Remaining { get; set; }
        public string RemainingUnit { get; set; }
        public int ID { get; set; }
        public float Price { get; set; }
        public int SubscriptionID { get; set; }
        public string Validity { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public double Value { get; set; }
        public bool IsActive { get; set; }
    }

    public class CurrentPlansResponse : ReturnResponse
    {
        public List<CurrentPlan> CurrentPlans { get; set; }
    }

    [Serializable]
    [DataContract]
    public class InternationalPLan
    {
        [DataMember]
        public decimal Price { get; set; }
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
        public List<int> ZoneIDs { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public long Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
    }

    [Serializable]
    [DataContract]
    public class InternationalPack
    {
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public List<InternationalPLan> Services { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public Decimal ValidityInDays { get; set; }
        [DataMember]
        public List<int> ZonesIDs { get; set; }
        [DataMember]
        public List<string> Countries { get; set; }
        [DataMember]
        public decimal Price { get; set; }

    }

    [Serializable]
    [DataContract]
    public class AvailableInternationalPack : ReturnResponse
    {
        [DataMember]
        public List<InternationalPack> InternationalPackages { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SubscripedInternationalPLan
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


    }

    [Serializable]
    [DataContract]
    public class SubscripedInternationalPack
    {
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public List<SubscripedInternationalPLan> Services { get; set; }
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

    }

    [Serializable]
    [DataContract]
    public class SubscripedInternationalPacks : ReturnResponse
    {
        [DataMember]
        public List<SubscripedInternationalPack> SubscripedInternationalPack { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SubscripeInternationalResponse : ReturnResponse
    {
    }




    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CacheModel
    {
        public GetCountryRatesResponse GetCountryRatesResponse { get; set; }
        public Int32 CacheTimestamp { get; set; }
    }

    public class GetCountriesRatesv4Response : ReturnResponse
    {
        [DataMember]
        public List<GetCountryRatesV4Response> CountriesRates { get; set; }
    }
    public class GetCountriesForZeroRatesResponse : ReturnResponse
    {
        [DataMember]
        public List<GetCountryForZeroRatesResponse> CountriesRates { get; set; }
    }


    [Serializable]
    [DataContract]
    public class Roamingcallsratesv4
    {
        [DataMember]
        public string OperatorName { set; get; }
        [DataMember]
        public List<string> PreferedCarriers { get; set; }

        [DataMember]
        public CarrierRating PreferedCarriersRating { get; set; }

        [DataMember]
        public CarrierRating OtherCarriersRating { get; set; }

        [DataMember]
        public List<string> OtherCarriers { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetCountryRatesV4Response : ReturnResponse
    {
        [DataMember]
        public string CountryCode { get; set; }
        [DataMember]
        public string CountryCodeISO2 { get; set; }
        [DataMember]
        public string DialCode { get; set; }
        [DataMember]
        public string CountryName { get; set; }

        [DataMember]
        public bool IsIncludedInInterPacks { get; set; }

        [DataMember]
        public Outgoingcallrates OutgoingCallRates { get; set; }

        [DataMember]
        public List<Roamingcallsratesv4> RoamingCallsRatesList { get; set; }

        [DataMember]
        public object[] Translations { set; get; }
    }
    [Serializable]
    [DataContract]
    public class GetCountryForZeroRatesResponse : ReturnResponse
    {
        [DataMember]
        public string CountryCode { get; set; }
        [DataMember]
        public string CountryCodeISO2 { get; set; }
        [DataMember]
        public string DialCode { get; set; }
        [DataMember]
        public string CountryName { get; set; }
        [DataMember]
        public object[] Translations { set; get; }

    }

        [Serializable]
    [DataContract]
    public class CacheModelV4
    {
        public GetCountryRatesV4Response GetCountryRatesResponse { get; set; }
        public Int32 CacheTimestamp { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CacheModelForZeroRates
    {
        public GetCountryForZeroRatesResponse GetCountryWithZeroRatesResponse { get; set; }
        public Int32 CacheTimestamp { get; set; }
    }

    [Serializable]
    [DataContract]
    public class OperatorsDetails 
    {
        [DataMember]
        public string OperatorName { set; get; }
        [DataMember]
        public Outgoingcallrates OutgoingCallRates { get; set; }
    }
}