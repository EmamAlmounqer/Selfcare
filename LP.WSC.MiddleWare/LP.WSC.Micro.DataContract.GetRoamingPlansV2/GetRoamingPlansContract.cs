using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.GetRoamingPlansV2
{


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
    public class RomaingPlan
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

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

    }

    public class RomaingRatingResponse : ReturnResponse
    {
        public List<Regions> Regions { get; set; }
        public List<RomaingPlan> RomaingPlans { get; set; }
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

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
    }

    public class CurrentPlansResponse : ReturnResponse
    {
        public List<CurrentPlan> CurrentPlans { get; set; }
    }

    [Serializable]
    [DataContract]
    public class RoamingPLan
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
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
    }

    [Serializable]
    [DataContract]
    public class RoamingPack
    {
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public List<RoamingPLan> Services { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public List<int> ZonesIDs { get; set; }
        [DataMember]
        public List<string> Countries { get; set; }
        [DataMember]
        public decimal Price { get; set; }
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
    }

    [Serializable]
    [DataContract]
    public class AvailableRoamingPack : ReturnResponse
    {
        [DataMember]
        public List<RoamingPack> RoamingPackages { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SubscripedRoamingPLan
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
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

    }

    [Serializable]
    [DataContract]
    public class SubscripedRoamingPack
    {
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public List<SubscripedRoamingPLan> Services { get; set; }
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
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

    }

    [Serializable]
    [DataContract]
    public class SubscripedRoamingPacks : ReturnResponse
    {
        [DataMember]
        public List<SubscripedRoamingPack> SubscripedRoamingPack { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SubscripeRoamingResponse : ReturnResponse
    {
    }




    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }

    [Serializable]
    [DataContract]
    public enum Packagestatus
    {
        [EnumMember]
        Pending = 1,
        [EnumMember]
        Added = 2,
        [EnumMember]
        Expired = 3,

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
}
