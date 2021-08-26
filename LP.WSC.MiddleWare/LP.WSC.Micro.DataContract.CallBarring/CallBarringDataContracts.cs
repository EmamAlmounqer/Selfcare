using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.CallBarring
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class GetServicesResponse : ReturnResponse
    {
        [DataMember]
        public List<PurchasablePlan> Services { set; get; }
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
    public class CurrentResponse : ReturnResponse
    {
        [DataMember]
        public List<PurchasablePlan> Services { set; get; }

        [DataMember]
        public List<string> Numbers { set; get; }
        [DataMember]
        public List<string> Countries { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SubscriptionResponse : ReturnResponse
    {
        //[DataMember]
        //public List<string> Numbers { set; get; }
        //[DataMember]
        //public List<string> Countries { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SubscriptionDeleteResponse : ReturnResponse
    {

    }

}
