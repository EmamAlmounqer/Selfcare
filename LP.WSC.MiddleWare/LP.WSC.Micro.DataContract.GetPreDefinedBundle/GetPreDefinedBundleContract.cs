using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContract.GetPreDefinedBundle
{
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesResponse : ReturnResponse
    {
        [DataMember]
        public List<PreDefinedBundle> GetPreDefinedBundle { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeResponse : ReturnResponse
    {
        [DataMember]
        public List<GetPreDefinedBundlesByProductCode> PreDefinedBundles { set; get; }
    }
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV3Response : ReturnResponse
    {
        [DataMember]
        public List<GetPreDefinedBundlesByProductCodeV3> PreDefinedBundles { set; get; }
    }
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV3
    {
        [DataMember]
        public List<PreDefinedBundleV3> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }
    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV3Response : ReturnResponse
    {
        [DataMember]
        public List<GetPreDefinedBundlesByProductCodeV3> PreDefinedBundles { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCodeV3
    {
        [DataMember]
        public List<PreDefinedBundleV3> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPreDefinedBundlesByProductCode
    {
        [DataMember]
        public List<PreDefinedBundle> PreDefinedBundle { set; get; }
        [DataMember]
        public int ProductCode { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PreDefinedBundle
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public bool IsPopular { get; set; }
        [DataMember]
        public decimal OriginalPrice { set; get; }
        [DataMember]
        public decimal DiscountPercentage { set; get; }
        [DataMember]
        public decimal DiscountedPrice { set; get; }
        [DataMember]
        public decimal DiscountValue { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }
        //[DataMember]
        //public List<PackagePromotion> Promotions { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PreDefinedBundleV3
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public bool IsPopular { get; set; }
        [DataMember]
        public decimal OriginalPrice { set; get; }
        [DataMember]
        public decimal DiscountPercentage { set; get; }
        [DataMember]
        public decimal DiscountedPrice { set; get; }
        [DataMember]
        public decimal DiscountValue { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public string PaymentFrequency { get; set; }
        [DataMember]
        public string PlanCode { get; set; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PackagePromotion
    {
        [DataMember] public string Type { get; set; }
        [DataMember] public string Value { get; set; }
        [DataMember] public string PromotionCode { get; set; }

    }
    [Serializable]
    [DataContract]
    public class PreDefinedBundleV3
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public bool IsPopular { get; set; }
        [DataMember]
        public decimal OriginalPrice { set; get; }
        [DataMember]
        public decimal DiscountPercentage { set; get; }
        [DataMember]
        public decimal DiscountedPrice { set; get; }
        [DataMember]
        public decimal DiscountValue { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public List<PreDefinedPlan> Plan { set; get; }
        [DataMember]
        public List<PackagePromotion> Promotions { get; set; }
        [DataMember]
        public string PaymentFrequency { get; set; }
        [DataMember]
        public string PlanCode { get; set; }



    }
    [Serializable]
    [DataContract]
    public class PackagePromotion
    {
        [DataMember] public string Type { get; set; }
        [DataMember] public string Value { get; set; }
        [DataMember] public string PromotionCode { get; set; }
        [DataMember] public bool IsMetrics { get; set; }

    }
    [Serializable]
    [DataContract]
    public class PreDefinedPlan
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
    }
    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }

}

