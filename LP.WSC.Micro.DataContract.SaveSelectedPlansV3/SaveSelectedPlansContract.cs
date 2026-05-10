using LP.WSC.Core.ExternalProductAPIs;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Extras;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static LP.WSC.Core.General.TransformFeatures;
using static LP.WSC.Core.General.TransformToGenericItems;

namespace LP.WSC.Micro.DataContract.SaveSelectedPlansV3
{
    [Serializable]
    [DataContract]
    public class SaveSelectedPlanResponse : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class SavedPlan
    {
        [DataMember]
        public List<SubscriptionType> Plans { set; get; }
        [DataMember]
        public string ID { set; get; }
        [DataMember]
        public int BundleId { get; set; }
        [DataMember]
        public string ProductCode { set; get; }
        [DataMember]
        public bool IsBundle { set; get; }
        [DataMember]
        public float OriginalPrice { set; get; }
        [DataMember]
        public string PlanCode { set; get; }
        [DataMember]
        public float DiscountPercentage { set; get; }
        [DataMember]
        public float DiscountedPrice { set; get; }
        [DataMember]
        public float MonthlyNetCost { set; get; }
        [DataMember]
        public float DiscountValue { set; get; }
        [DataMember]
        public decimal? PromotionDiscountValue { get; set; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal DiscountedPriceVATInc { get; set; }
        [DataMember]
        public decimal DiscountedVAT { get; set; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATInc { get; set; }
        [DataMember]
        public decimal OriginalVAT { get; set; }

        [DataMember]
        public Promotion Promotion { set; get; }
        [DataMember]
        public List<Promotions> PlanPromotions { set; get; }
        [DataMember]
        public List<String> PromotionIDs { set; get; }

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }

        [DataMember]
        public string PackTag { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<FeatureAttribute> FeatureAttributes { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public List<Item> SmartTags { get; set; }

        /// <summary>FE package token(s): DATA, Mix, VOICE-LCL, comma-separated when multiple; maps PO <c>eServiceType</c>.</summary>
        [DataMember]
        public string PackageType { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SubscriptionType
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public float Price { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public bool IsChangeBase { get; set; }
        [DataMember]
        public int SubscriptionID { get; set; }
        [DataMember]
        public string ChargingType { get; set; }
        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }
        [DataMember]
        public int PlanValidity { set; get; }

        [DataMember]
        public List<string> Countries { get; set; }

        [DataMember]
        public List<SocialChannels> SocialChannels { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SavedPlanResponse : ReturnResponse
    {
        [DataMember]
        public List<SavedPlan> SavePlans { set; get; }
    }

    [Serializable]
    [DataContract]
    public class BookedNumber
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public int VanityLevelID { set; get; }
        [DataMember]
        public string Cateogry { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public decimal DiscountedPrice { set; get; }
        [DataMember]
        public decimal SimPrice { set; get; }
        [DataMember]
        public bool IsEsim { set; get; }
        [DataMember]
        public decimal PriceWithoutPlan { set; get; }
        [DataMember]
        public bool IsMNP { set; get; }
        [DataMember]
        public bool IsNumberPaid { set; get; }
    }

    [Serializable]
    [DataContract]
    public class BookedNumberOverview
    {
        // From BookedNumber
        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public int VanityLevelID { set; get; }

        [DataMember]
        public string Cateogry { set; get; }

        [DataMember]
        public decimal Price { set; get; }

        [DataMember]
        public decimal DiscountedPrice { set; get; }

        [DataMember]
        public decimal SimPrice { set; get; }

        [DataMember]
        public bool IsEsim { set; get; }

        [DataMember]
        public decimal PriceWithoutPlan { set; get; }

        [DataMember]
        public bool IsMNP { set; get; }

        [DataMember]
        public bool IsNumberPaid { set; get; }

        [DataMember]
        public string BookingCode { set; get; }

        [DataMember]
        public string ReservationDate { set; get; }

        [DataMember]
        public string ExpiryDate { set; get; }

        [DataMember]
        public string StatusDesc { set; get; }

        [DataMember]
        public string TagName { set; get; }

        [DataMember]
        public int SubscriptionStatus { set; get; }

        [DataMember]
        public int NumberStatus { set; get; }

        [DataMember]
        public LP.WSC.Core.Utilites.ReservationType BookingStatus { get; set; }

        [DataMember]
        public int SubscriptionStatusChangeDays { get; set; }

        [DataMember]
        public string PUKCode { set; get; }

        [DataMember]
        public string InTransferTo { set; get; }

        [DataMember]
        public int TransferStatus { set; get; }

        [DataMember]
        public int Status { set; get; }

        [DataMember]
        public int? OperatorId { set; get; }

        [DataMember]
        public bool IsCustomerAllowedToChangeNumber { set; get; }

        [DataMember]
        public int MNPRecentStatus { set; get; }

        public static BookedNumberOverview From(BookedNumber bookedNumber, BookedNumberOld numberMetadata)
        {
            if (bookedNumber == null && numberMetadata == null)
                return new BookedNumberOverview();

            return new BookedNumberOverview
            {
                MSISDN = bookedNumber?.MSISDN ?? numberMetadata?.MSISDN,
                VanityLevelID = bookedNumber?.VanityLevelID
                                != 0 ? bookedNumber.VanityLevelID : numberMetadata?.VanityLevelId ?? 0,
                Cateogry = bookedNumber?.Cateogry,
                Price = bookedNumber?.Price ?? 0m,
                DiscountedPrice = bookedNumber?.DiscountedPrice ?? 0m,
                SimPrice = bookedNumber?.SimPrice ?? 0m,
                IsEsim = bookedNumber?.IsEsim ?? false,
                PriceWithoutPlan = bookedNumber?.PriceWithoutPlan ?? 0m,
                IsMNP = bookedNumber?.IsMNP ?? false,
                IsNumberPaid = bookedNumber?.IsNumberPaid ?? false,

                BookingCode = numberMetadata?.BookingCode,
                ReservationDate = numberMetadata?.ReservationDate,
                ExpiryDate = numberMetadata?.ExpiryDate,
                StatusDesc = numberMetadata?.StatusDesc,
                TagName = numberMetadata?.TagName,
                SubscriptionStatus = numberMetadata?.SubscriptionStatus ?? 0,
                NumberStatus = numberMetadata?.NumberStatus ?? 0,
                BookingStatus = numberMetadata?.BookingStatus ?? default,
                SubscriptionStatusChangeDays = numberMetadata?.SubscriptionStatusChangeDays ?? 0,
                PUKCode = numberMetadata?.PUKCode,
                InTransferTo = numberMetadata?.InTransferTo,
                TransferStatus = numberMetadata?.TransferStatus ?? 0,
                Status = numberMetadata?.Status ?? 0,
                OperatorId = numberMetadata?.OperatorId,
                IsCustomerAllowedToChangeNumber = numberMetadata?.IsCustomerAllowedToChangeNumber ?? false,
                MNPRecentStatus = numberMetadata?.MNPRecentStatus ?? 0
            };
        }
    }

    [Serializable]
    [DataContract]
    public class BookedNumberOld
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string BookingCode { set; get; }
        [DataMember]
        public string ReservationDate { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public string StatusDesc { set; get; }
        [DataMember]
        public string TagName { set; get; }
        [DataMember]
        public int SubscriptionStatus { set; get; }
        [DataMember]
        public int NumberStatus { set; get; }
        [DataMember]
        public LP.WSC.Core.Utilites.ReservationType BookingStatus { get; set; }
        [DataMember]
        public int SubscriptionStatusChangeDays { get; set; }
        [DataMember]
        public string PUKCode { set; get; }
        [DataMember]
        public string InTransferTo { set; get; }
        [DataMember]
        public int TransferStatus { set; get; }
        [DataMember]
        public int Status { set; get; }
        [DataMember]
        public int? OperatorId { set; get; }
        [DataMember]
        public bool IsCustomerAllowedToChangeNumber { set; get; }
        [DataMember]
        public int MNPRecentStatus { set; get; }
        [DataMember]
        public int VanityLevelId { set; get; }
    }

    [Serializable]
    [DataContract]

    public class OverviewResponse : ConfirmationResponse
    {
        [DataMember]
        public new BookedNumberOverview NumberDetails { get; set; }
        public static OverviewResponse From(ConfirmationResponse res)
        {
            if (res == null) return null;

            return new OverviewResponse
            {
                // copy all ConfirmationResponse fields except numberDetails
                SavedPlans = res.SavedPlans,
                Extras = res.Extras,
                TotalAmountVatIncluded = res.TotalAmountVatIncluded,
                TotalAmountVatExcluded = res.TotalAmountVatExcluded,
                TotalOriginalAmountVatIncluded = res.TotalOriginalAmountVatIncluded,
                TotalOriginalAmountVatExcluded = res.TotalOriginalAmountVatExcluded,
                TotalDiscountAmount = res.TotalDiscountAmount,
                VATAmount = res.VATAmount,
                Promotions = res.Promotions,
                isPlanPaid = res.isPlanPaid,
                OutstandingAmount = res.OutstandingAmount,
                MNPServiceCharge = res.MNPServiceCharge,
                MNPOperatorName = res.MNPOperatorName,
                PlanCommitmentPeriod = res.PlanCommitmentPeriod,
                IsNumberPaid = res.IsNumberPaid,
                Deposit = res.Deposit,
                AdvancePayment = res.AdvancePayment,
                CreditLimit = res.CreditLimit,
                EnablePayNow = res.EnablePayNow,
                EnablePayLater = res.EnablePayLater,
                Response = res.Response
            };
        }
    }

    [Serializable]
    [DataContract]
    public class ConfirmationResponse : ReturnResponse
    {
        public ConfirmationResponse()
        {
            Extras = new List<Extra>();
        }
        [DataMember]
        public List<SavedPlan> SavedPlans { set; get; }
        [DataMember]
        public List<Extra> Extras { get; set; }
        [DataMember]
        public BookedNumber NumberDetails { set; get; }
        [DataMember]
        public decimal TotalAmountVatIncluded { set; get; }
        [DataMember]
        public decimal TotalAmountVatExcluded { set; get; }
        [DataMember]
        public decimal TotalOriginalAmountVatIncluded { set; get; }
        [DataMember]
        public decimal TotalOriginalAmountVatExcluded { set; get; }
        [DataMember]
        public decimal TotalDiscountAmount { set; get; }
        [DataMember]
        public decimal TotalPromotionDiscountAmount { get; set; }
        [DataMember]
        public decimal VATAmount { set; get; }
        [DataMember]
        public decimal OriginalVATAmount { set; get; }
        [DataMember]
        public List<SubscriptionType> Promotions { set; get; }
        [DataMember]
        public bool isPlanPaid { set; get; }
        [DataMember]
        public double OutstandingAmount { set; get; }    
        [DataMember]
        public double MNPServiceCharge { set; get; } 
        [DataMember]
        public string MNPOperatorName { set; get; }
        [DataMember]
        public int PlanCommitmentPeriod { set; get; }
        
        [DataMember]
        public bool IsNumberPaid { set; get; }

        [DataMember]
        public decimal Deposit { set; get; }

        [DataMember]
        public decimal AdvancePayment { set; get; }

        [DataMember]
        public decimal CreditLimit { set; get; }

        [DataMember]
        public bool EnablePayNow { set; get; }

        [DataMember]
        public bool EnablePayLater { set; get; }
       

    }


    [Serializable]
    [DataContract]
    public class PlanSubscriptionResponse : ReturnResponse
    {
        [DataMember]
        public List<PaymemtMethod> Payments { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PaymemtMethod : ReturnResponse
    {
        [DataMember]
        public string PaymentMethod { get; set; }
        [DataMember]
        public decimal Amount { set; get; }

    }

    public class SocialChannels
    {
        public string Code { set; get; }
        public bool IsLimited { set; get; }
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
        public List<PreDefinedPlan> Plan { set; get; }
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
    }

    [Serializable]
    [DataContract]
    public class Promotion
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public decimal Value { set; get; }
        [DataMember]
        public string Unit { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PromotionDTO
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
        public double Commitment { get; set; }

        [DataMember]
        public double PromotionDuration { get; set; }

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
        public double WalletTopupTriggerValue { get; set; }

        [DataMember]
        public bool IsDouble { get; set; }

        [DataMember]
        public double WalletTopupTriggerValueV2 { get; set; }

        [DataMember]
        public string PromotionClass { get; set; }

        [DataMember]
        public int ExtensionPeriodInDays { get; set; }

        [DataMember]
        public string SelectedPackages { get; set; }

        [DataMember]
        public double DiscountAmount { get; set; }

        [DataMember]
        public bool IsCVM { get; set; }

        [DataMember]
        public bool IsStandAlone { get; set; }

        [DataMember]
        public bool IsMetrics { get; set; }

        [DataMember]
        public string ExpiryDate { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PromotionDtoValue
    {
        [DataMember] public int ID { get; set; }
        [DataMember] public string Type { get; set; }
        [DataMember] public string Unit { get; set; }
        [DataMember] public long Value { get; set; }
        [DataMember] public double Duration { get; set; }
        [DataMember] public double Commitment { get; set; }
        [DataMember] public double PromotionDuration { get; set; }
        [DataMember] public bool AlreadyUsed { get; set; }
        [DataMember] public bool AlreadyStarted { get; set; }
        [DataMember] public double Worth { get; set; }
        [DataMember] public bool IsOptional { get; set; }
        [DataMember] public bool IsSelected { get; set; }
        [DataMember] public string GroupName { get; set; }
        [DataMember] public string WalletTopupTriggerValue { get; set; }
        [DataMember] public bool IsDouble { get; set; }
        [DataMember] public string WalletTopupTriggerValueV2 { get; set; }
        [DataMember] public string PromotionClass { get; set; }
        [DataMember] public int ExtensionPeriodInDays { get; set; }
        [DataMember] public string SelectedPackages { get; set; }
        [DataMember] public double DiscountAmount { get; set; }
        [DataMember] public bool IsCVM { get; set; }
        [DataMember] public bool IsStandAlone { get; set; }
        [DataMember] public bool IsMetrics { get; set; }
        [DataMember] public string ExpiryDate { get; set; }
        [DataMember] public List<SocialChannels> SocialChannels { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Promotions
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Value { set; get; }
        [DataMember]
        public bool IsPromoCode { set; get; }

        [DataMember] public string PromotionCode { get; set; }
        [DataMember] public int ExtendedValidity { get; set; }


    }

    [Serializable]
    [DataContract]
    public class PromotionSummary
    {
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public string Value { set; get; }
        [DataMember]
        public string Unit { get; set; }
    }

    public enum PromotionType
    {
        [EnumMember]
        PercentDiscount = 1,
        [EnumMember]
        AmountDiscount = 2,
        [EnumMember]
        FreePlan = 3,

    }


    [Serializable]
    [DataContract]
    public enum PromoDiscountType
    {
        [EnumMember]
        AmountDiscount = 1,
        [EnumMember]
        PercentDiscount = 2,
        [EnumMember]
        Booster = 3,
        [EnumMember]
        RefererCode = 4,
        [EnumMember]
        Recurring = 5
    }

    [Serializable]
    [DataContract]
    public class CartItemsCountResponse : ReturnResponse
    {
        [DataMember]
        public int CartItemsCount { set; get; }

    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class PackSubscribeResponse : ReturnResponse
    {
        [DataMember]
        public List<AddedPromotions> AddedPromotions { set; get; }
    }

    [Serializable]
    [DataContract]
    public class AddedPromotions
    {
        [DataMember]
        public string Type { get; set; }


        [DataMember]
        public string Value { set; get; }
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
    public class PriceDetailsObj
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public decimal Value { get; set; }
    }



    public enum Screens
    {

        StoreFront = 1,
        Plans = 2

    }



}
