using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.Extras;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Tygo.V1 
{
    [Serializable]
    [DataContract]
    public class GetTygoPreDefinedBundlesResponse : ReturnResponse
    {
        [DataMember]
        public List<TygoPreDefinedBundle> GetPreDefinedBundle { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetTygoPreDefinedBundlesByProductCodeResponse : ReturnResponse
    {
        [DataMember]
        public List<GetTygoPreDefinedBundlesByProductCode> PreDefinedBundles { get; set; }
    }

    [Serializable]
    [DataContract]
    public class GetTygoPreDefinedBundlesByProductCode
    {
        [DataMember]
        public List<TygoPreDefinedBundle> PreDefinedBundle { get; set; }
        [DataMember]
        public int ProductCode { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TygoPreDefinedBundle
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public bool IsPopular { get; set; }
        [DataMember]
        public decimal OriginalPrice { get; set; }
        [DataMember]
        public decimal DiscountPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPrice { get; set; }
        [DataMember]
        public decimal DiscountValue { get; set; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { get; set; }
        [DataMember]
        public decimal OriginalPriceVATExc { get; set; }
        [DataMember]
        public string PaymentFrequency { get; set; }
        [DataMember]
        public string PlanCode { get; set; }
        [DataMember]
        public List<TygoPreDefinedPlan> Plan { get; set; }
        [DataMember]
        public List<TygoPackagePromotion> Promotions { get; set; }
        [DataMember]
        public decimal MonthlyNetCost { get; set; }
        [DataMember]
        public decimal MonthlyDiscountedPrice { get; set; }
        [DataMember]
        public string simType { get; set; }
        [DataMember]
        public decimal MonthlyDiscountedPriceVATIncl { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATIncl { get; set; }
        [DataMember]
        public decimal PlanCardPrice { get; set; }
        [DataMember]
        public decimal PlanCardDiscountedPrice { get; set; }
        [DataMember]
        public decimal OriginalPriceVATIncl { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TygoPackagePromotion
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public string PromotionCode { get; set; }
        [DataMember]
        public bool IsMetrics { get; set; }
        [DataMember]
        public int ExtendedValidity { get; set; }
        [DataMember]
        public int Validity { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TygoPreDefinedPlan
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
    public class TygoConnectResponse : ReturnResponse
    {
        [DataMember]
        public string LoginID { get; set; }

        public TygoConnectResponse()
        {
            LoginID = string.Empty;
        }
    }
}
