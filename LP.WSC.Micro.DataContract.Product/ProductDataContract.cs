using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Product
{



    [DataContract]
    [Serializable]
    public class GetProductListResponse : ReturnResponse
    {
        [DataMember]
        public List<Product> ListProduct { get; set; }
    }

    [DataContract]
    [Serializable]
    public class GetProductResponse : ReturnResponse
    {
        [DataMember]
        public Product Product { get; set; }
    }
    [DataContract]
    [Serializable]
    public class Product
    {
        [DataMember]
        public int ProductId { get; set; }
        [DataMember]
        public int ProductCode { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string StartDateTime { get; set; }
        [DataMember]
        public string EndDateTime { get; set; }
        [DataMember]
        public string WithdrawalDateTime { get; set; }
        [DataMember]
        public int StatusId { get; set; }
        [DataMember]
        public string StatusDesc { get; set; }
        [DataMember]
        public string CustomerProfile { get; set; }
        [DataMember]
        public string VanityLevel { get; set; }
        [DataMember]
        public string CurrencyDesc { get; set; }
        [DataMember]
        public List<string> ProcessRestriction { get; set; }
        [DataMember]
        public string ProductCategory { get; set; }
        [DataMember]
        public double CommitmentDiscountPercent { get; set; }
        [DataMember]
        public int CommitmentDuration { get; set; }
        [DataMember]
        public List<ProductPaymentMethod> ProductPaymentMethods { get; set; }
        [DataMember]
        public List<AllowedFeature> AllowedFeatures { get; set; }

        [DataMember]
        public String SimType { get; set; }

        public Product() : base()
        {
            ProductPaymentMethods = new List<ProductPaymentMethod>();
        }
    }

    [DataContract]
    [Serializable]
    public class AllowedFeature
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Code { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string FullName { get; set; }
    }
    [DataContract]
    [Serializable]
    public class ProductPaymentMethod
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int Priority { get; set; }
    }


    [DataContract]
    [Serializable]
    public class ProductsByCategorynResponse : ReturnResponse
    {
        [DataMember]
        public List<Product> ListProduct { get; set; }
    }


    //[DataContract]
    //[Serializable]
    //public class ProductWithPlan
    //{
    //    [DataMember]
    //    public int ProductId { get; set; }
    //    [DataMember]
    //    public int ProductCode { get; set; }
    //    [DataMember]
    //    public string Name { get; set; }
    //    [DataMember]
    //    public string StartDateTime { get; set; }
    //    [DataMember]
    //    public string EndDateTime { get; set; }
    //    [DataMember]
    //    public string WithdrawalDateTime { get; set; }
    //    [DataMember]
    //    public int StatusId { get; set; }
    //    [DataMember]
    //    public string StatusDesc { get; set; }
    //    [DataMember]
    //    public string CustomerProfile { get; set; }
    //    [DataMember]
    //    public string VanityLevel { get; set; }
    //    [DataMember]
    //    public string CurrencyDesc { get; set; }
    //    [DataMember]
    //    public List<string> ProcessRestriction { get; set; }
    //    [DataMember]
    //    public string ProductCategory { get; set; }
    //    [DataMember]
    //    public List<ProductPaymentMethod> ProductPaymentMethods { get; set; }
    //    [DataMember]
    //    public List<PreDefinedBundle> PreDefinedBundles { get; set; }
    //    [DataMember]
    //    public List<PurchasablePlan> AvailablePlans { set; get; }
    //    [DataMember]
    //    public List<PackagesPricingTable> PackagesPricingTable { set; get; }
    //    //[DataMember]
    //    //public List<int> RecommendedPlans = new List<int>();
    //    //[DataMember]
    //    //public PurchasablePlan UpSellingBooster { set; get; }

    //    public ProductWithPlan() : base()
    //    {
    //        ProductPaymentMethods = new List<ProductPaymentMethod>();
    //        AvailablePlans = new List<PurchasablePlan>();
    //        PreDefinedBundles = new List<PreDefinedBundle>();
    //        PackagesPricingTable = new List<DataContract.Product.PackagesPricingTable>();

    //    }
    //}


    //[Serializable]
    //[DataContract]
    //public class PreDefinedBundle
    //{
    //    [DataMember]
    //    public int ID { set; get; }
    //    [DataMember]
    //    public string Name { get; set; }
    //    [DataMember]
    //    public string Validity { get; set; }
    //    [DataMember]
    //    public bool IsPopular { get; set; }
    //    [DataMember]
    //    public decimal OriginalPrice { set; get; }
    //    [DataMember]
    //    public decimal DiscountPercentage { set; get; }
    //    [DataMember]
    //    public decimal DiscountedPrice { set; get; }
    //    [DataMember]
    //    public decimal DiscountValue { set; get; }
    //    [DataMember]
    //    public decimal VATPercentage { get; set; }
    //    [DataMember]
    //    public decimal DiscountedPriceVATExc { set; get; }
    //    [DataMember]
    //    public decimal OriginalPriceVATExc { set; get; }
    //    [DataMember]
    //    public List<Plan> Plans { set; get; }

    //}
    //[Serializable]
    //[DataContract]
    //public class Plan
    //{
    //    [DataMember]
    //    public string Name { get; set; }
    //    [DataMember]
    //    public string Type { get; set; }
    //    [DataMember]
    //    public double Value { get; set; }
    //    [DataMember]
    //    public string Unit { get; set; }
    //    [DataMember]
    //    public int PlanID { get; set; }
    //}

    //[Serializable]
    //[DataContract]
    //public class PurchasablePlan : Plan
    //{
    //    [DataMember]
    //    public float Price { get; set; }
    //    [DataMember]
    //    public string Validity { get; set; }
    //    [DataMember]
    //    public int ID { set; get; }
    //    [DataMember]
    //    public int SubscriptionID { set; get; }
    //    [DataMember]
    //    public decimal PriceVATExc { get; set; }
    //    [DataMember]
    //    public decimal VATPercentage { get; set; }

    //}

    //[Serializable]
    //[DataContract]
    //public class PackagesPricingTable
    //{
    //    [DataMember]
    //    public List<int> Plans { set; get; }
    //    [DataMember]
    //    public decimal Price { set; get; }
    //    [DataMember]
    //    public decimal VATPercentage { get; set; }
    //    [DataMember]
    //    public decimal DiscountedPriceVATExc { set; get; }
    //    [DataMember]
    //    public decimal OriginalPriceVATExc { set; get; }
    //}



}
