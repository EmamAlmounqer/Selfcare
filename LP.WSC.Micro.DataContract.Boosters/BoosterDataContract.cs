using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Boosters
{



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
        public float Price { get; set; }
        [DataMember]
        public decimal PriceVATExc { get; set; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public int ValidityInDays { get; set; }
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public int SubscriptionID { set; get; }

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

    }

    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetBoostersResponse : ReturnResponse
    {
        [DataMember]
        public List<PurchasablePlan> Plans { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetUpSellingBoosterResponse : ReturnResponse
    {
        [DataMember]
        public PurchasablePlan UpSellingBooster { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetRecommendedBoosterResponse : ReturnResponse
    {
        [DataMember]
        public PurchasablePlan Plan { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SubscribeBoosterResponse : ReturnResponse
    {
        [DataMember]
        public List<PaymentMethod> PaymentMethod { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ServiceTypesLowBalanceLevelsResponse : ReturnResponse
    {
        [DataMember]
        public List<ServiceTypesLowBalanceLevels> ServiceTypesLowBalanceLevels { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ServiceTypesLowBalanceLevels
    {
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public bool LowBalanceReached { get; set; }

    }



    [Serializable]
    [DataContract]
    public class PaymentMethod
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public double Amount { set; get; }
    }

    [Serializable]
    [DataContract]
    public class BoosterExpieryDateResponse : ReturnResponse
    {
        [DataMember]
        public string BoosterValidity { set; get; }
        [DataMember]
        public string BoosterDataValidity { set; get; }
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
