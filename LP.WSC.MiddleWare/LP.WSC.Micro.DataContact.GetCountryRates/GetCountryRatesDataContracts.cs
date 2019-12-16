using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.WSC.Micro.DataContract.GetCountryRates
{


    [Serializable]
    [DataContract]
    public class GetCountryRatesResponse : ReturnResponse
    {
        [DataMember]
        public string CountryCode { get; set; }
        [DataMember]
        public string CountryCodeISO2  { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string DialCode { get; set; }
        [DataMember]
        public bool IsIncludedInInterPacks { get; set; }
        [DataMember]
        public Outgoingcallrates OutgoingCallRates { get; set; }
        [DataMember]
        public Roamingcallsrates RoamingCallsRates { get; set; }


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
        [DataMember]
        public Price CallsPrice { get; set; }
        [DataMember]
        public Price SMSPrice { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Price
    {
        [DataMember]
        public float Amount { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public string Currency { get; set; }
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
}
