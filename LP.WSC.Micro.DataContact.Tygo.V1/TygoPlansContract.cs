using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;
using System.ComponentModel.DataAnnotations;
using LP.WSC.Micro.DataContact.Tygo.V1.Validators;

namespace LP.WSC.Micro.DataContact.Tygo.Plans.V1
{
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
        [StringTypeOnly(ErrorMessage = "Name contains unsafe characters")]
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
        [StringTypeOnly(ErrorMessage = "simType contains unsafe characters")]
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
        [DataMember]
        public decimal PriceWithVATExcDiscount { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TygoPackagePromotion
    {
        [DataMember] 
        [StringTypeOnly(ErrorMessage = "Type contains unsafe characters")]
        public string Type { get; set; }
        [DataMember] 
        [StringTypeOnly(ErrorMessage = "Value contains unsafe characters")]
        public string Value { get; set; }
        [DataMember] 
        [StringTypeOnly(ErrorMessage = "PromotionCode contains unsafe characters")]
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
        [StringTypeOnly(ErrorMessage = "Name contains unsafe characters")]
        public string Name { get; set; }
        [DataMember]
        [StringTypeOnly(ErrorMessage = "Type contains unsafe characters")]
        public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        [StringTypeOnly(ErrorMessage = "Unit contains unsafe characters")]
        public string Unit { get; set; }
        [DataMember]
        public int PlanID { get; set; }
        [DataMember]
        [StringTypeOnly(ErrorMessage = "ChargingType contains unsafe characters")]
        public string ChargingType { get; set; }
        [DataMember]
        public int Validity { get; set; }
        [DataMember]
        public List<string> Countries { get; set; }
        [DataMember]
        public List<SocialChannels> SocialChannels { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SocialChannels
    {
        [StringTypeOnly(ErrorMessage = "Code contains unsafe characters")]
        public string Code { set; get; }
        public bool IsLimited { set; get; }
    }

    #region Standard Response Models

    [Serializable]
    [DataContract]
    public class PlansStandardResponse
    {
        [DataMember]
        public int id { get; set; }

        [DataMember]
        public string name { get; set; }

        [DataMember]
        public int planTypeId { get; set; }

        [DataMember]
        public int simTypeId { get; set; }

        [DataMember]
        public int contractTypeId { get; set; }

        [DataMember]
        public int localInternt { get; set; }

        [DataMember]
        public string simTypeName { get; set; }

        [DataMember]
        public string contractTypeName { get; set; }

        [DataMember]
        public int socialMedia { get; set; }

        [DataMember]
        public decimal price { get; set; }

        [DataMember]
        public decimal priceVATInclDiscountIncl { get; set; }
        [DataMember]
        public decimal priceVATInclDiscountExc { get; set; }
        [DataMember]
        public decimal priceVATExcDiscountIncl { get; set; }

        [DataMember]
        public string discountRate { get; set; }

        [DataMember]
        public double minutesInSideProvider { get; set; }

        [DataMember]
        public double minutesOutSideProvider { get; set; }

        [DataMember]
        public int validityTimeInDays { get; set; }

        [DataMember]
        public bool isAutoRenew { get; set; }

        [DataMember]
        public bool isSupportFiveG { get; set; }

        [DataMember]
        public bool isVisitor { get; set; }

        [DataMember]
        public bool requiresPayment { get; set; }

        [DataMember]
        public int localCallsAfterFreeMinutes { get; set; }

        [DataMember]
        public int dataAfterConsumingThePackage { get; set; }

        [DataMember]
        public double smSForCurrentProvider { get; set; }

        [DataMember]
        public double smSForOtherProvider { get; set; }

        [DataMember]
        public int internationalCalls { get; set; }

        [DataMember]
        public object internationalCallCountries { get; set; }

        [DataMember]
        public int numberOfMultipleSims { get; set; }

        [DataMember]
        public string features { get; set; }

        [DataMember]
        public MultipleSimsStandardResponse multipleSims { get; set; }

        [DataMember]
        public FairUsageStandardResponse fairUsage { get; set; }

        [DataMember]
        public DataRoamingStandardResponse dataRoaming { get; set; }

        [DataMember]
        public DataRolloverStandardResponse dataRollover { get; set; }

        [DataMember]
        public List<SocialNetworkStandardResponse> socialNetworks { get; set; }
    }

    [Serializable]
    [DataContract]
    public class MultipleSimsStandardResponse
    {
        [DataMember]
        public int isApplicable { get; set; }

        [DataMember]
        public int count { get; set; }
    }

    [Serializable]
    [DataContract]
    public class FairUsageStandardResponse
    {
        [DataMember]
        public int isApplicable { get; set; }

        [DataMember]
        public string allowedUsageBeforeDowngrade { get; set; }

        [DataMember]
        public string speedAfterFairUsage { get; set; }
    }

    [Serializable]
    [DataContract]
    public class DataRoamingStandardResponse
    {
        [DataMember]
        public int isApplicable { get; set; }

        [DataMember]
        public int value { get; set; }
    }

    [Serializable]
    [DataContract]
    public class DataRolloverStandardResponse
    {
        [DataMember]
        public int isApplicable { get; set; }

        [DataMember]
        public int value { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SocialNetworkStandardResponse
    {
        [DataMember(Name = "name")]
        public string name { set; get; }

        [DataMember]
        public bool IsLimited { set; get; }
    }

    #endregion
}
