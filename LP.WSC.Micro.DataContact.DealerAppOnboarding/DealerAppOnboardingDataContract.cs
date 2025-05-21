using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.Extras;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.DealerAppOnboarding
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class OnboardingDetailsResponse : ReturnResponse
    {
        [DataMember]
        public bool IsMobileApp { set; get; }

        [DataMember]
        public List<BookedNumberV2> BookedNumber { set; get; }

        [DataMember]
        public SavedPlanResponse SavedPlan { set; get; }

        [DataMember]
        public CustomerDetailsResponse CustomerDetails { set; get; }

        [DataMember]
        public CustomerIdentity CustomerIdentityDetails { set; get; }

        [DataMember]
        public CustomerAddress CustomerAddressDetails { set; get; }
    }

    public class CustomerIdentity
    {
        [DataMember]
        public string IDNumber { set; get; }
        [DataMember]
        public Nullable<int> IDType { set; get; }
        [DataMember]
        public string FirstName { set; get; }
        [DataMember]
        public string LastName { set; get; }
        [DataMember]
        public string SecondName { get; set; }
        [DataMember]
        public string ThirdName { get; set; }
        [DataMember]
        public Nullable<System.DateTime> DateOfBirth { set; get; }
        [DataMember]
        public Nullable<System.DateTime> ExpiryDate { set; get; }
        public string PACINumber { get; set; }
        public string ContactNumber { get; set; }
        [DataMember]
        public List<UserIdentityImage> UserIdentityImages { get; set; }

    }

    [Serializable]
    [DataContract]
    public enum IdType
    {
        [EnumMember]
        CivilID = 1,
        [EnumMember]
        Passport = 2,
        [EnumMember]
        GCCId = 3,
        [EnumMember]
        Bedon = 4
    }

    [Serializable]
    [DataContract]
    public class UserIdentityImage
    {
        [DataMember]
        public string Image { get; set; }
        [DataMember]
        public string ImageType { get; set; }
    }
    public class CustomerAddress
    {
        public int GovernorateID { get; set; }
        public int AreaID { get; set; }
        public string Area { get; set; }
        public string Block { get; set; }
        public string Street { get; set; }
        public string Building { get; set; }
        public string Floor { get; set; }
        public string Direction { get; set; }

    }

    [Serializable]
    [DataContract]
    public class GovernoratesAreasResponse : ReturnResponse
    {
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string NameAr { set; get; }
        [DataMember]
        public List<Area> Areas { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Area : ReturnResponse
    {
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string NameAr { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CustomerDetailsResponse : ReturnResponse
    {
        [DataMember]
        public string CustomerID { set; get; }

        [DataMember]
        public string AccountNo { set; get; }

        [DataMember]
        public int? IDType { set; get; }

        [DataMember]
        public DateTime? RegistrationDate { set; get; }

        [DataMember]
        public string CardNo { set; get; }

        [DataMember]
        public int CardId { set; get; }

        [DataMember]
        public string ExpiryDate { set; get; }

        [DataMember]
        public int FlowStatus { set; get; }

        [DataMember]
        public string DeviceId { set; get; }

        [DataMember]
        public bool IsAccountRecovery { set; get; }

        [DataMember]
        public string ChannelId { set; get; }

        [DataMember]
        public bool CustomerHasSIM { set; get; }

        [DataMember]
        public string ProductCode { set; get; }

        [DataMember]
        public string AccountID { set; get; }

        [DataMember]
        public List<Relative> Relatives { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Relative
    {
        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public RelativeType Type { set; get; }

        [DataMember]
        public RelativeStatus Status { set; get; }
    }

    [Serializable]
    [DataContract]
    public enum RelativeType
    {
        [EnumMember]
        Parent = 1,

        [EnumMember]
        SubAccount = 2,

        [EnumMember]
        Regular = 3
    }

    [Serializable]
    [DataContract]
    public enum RelativeStatus
    {
        [EnumMember]
        Active = 1,

        [EnumMember]
        Pending = 2,

        [EnumMember]
        Canceled = 3
    }

    [Serializable]
    [DataContract]
    public class BookedNumber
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
        public LP.WSC.Core.Utilites.ReservationType StatusID { set; get; }

        [DataMember]
        public string PromoCode { set; get; }

        [DataMember]
        public int? VanityID { set; get; }

        [DataMember]
        public decimal VanityPrice { set; get; }

        [DataMember]
        public string VanityDesc { set; get; }

        [DataMember]
        public string VanityCommitmentPeriod { set; get; }

        [DataMember]
        public string VanityNobillCS { set; get; }

        [DataMember]
        public decimal SimPrice { set; get; }

        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public string ProductCode { set; get; }

        [DataMember]
        public string CRMAccountNo { set; get; }

        [DataMember]
        public decimal? TopupAmount { set; get; }

        [DataMember]
        public string PaymentTransactionID { set; get; }

        [DataMember]
        public List<PromotionalPlan> PromotionalPlans { set; get; }

        [DataMember]
        public bool IsPrimary { set; get; }

        [DataMember]
        public string TagName { set; get; }

        [DataMember]
        public decimal DevicePrice { set; get; }

        [DataMember]
        public bool IsDealerReg { set; get; }

        //[DataMember]
        //public int PromoId { set; get; }
        //[DataMember]
        //public int EventId { set; get; }
        //[DataMember]
        //public Dictionary<string,string> PromoDetails { set; get; }
        //[DataMember]
        //public bool IsMNP { set; get; }
        //[DataMember]
        //public bool IsEsim { set; get; }
        //[DataMember]
        //public int OperatorId { set; get; }
        [DataMember]
        public string CancelReservationTime { set; get; }
        [DataMember]
        public bool PromotedESIM { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SavedPlanResponse : ReturnResponse
    {
        [DataMember]
        public Plan Plan { set; get; }

        [DataMember]
        public Bundle Bundle { set; get; }

        [DataMember]
        public int CreditID { set; get; }

        [DataMember]
        public string CardNumber { set; get; }

        [DataMember]
        public bool? IsProductB { set; get; }

        [DataMember]
        public List<Promotion> Promotion { set; get; }

        [DataMember]
        public string NumberToChange { set; get; }

        [DataMember]
        public int? PaymentTransactionId { set; get; }

        [DataMember]
        public RefererCustomer RefererCustomer { set; get; }

        [DataMember]
        public string ProductCode { set; get; }

        [DataMember]
        public SummaryResult ExtrasSummary { get; set; }

        [DataMember]
        public List<PromotionIDs> PromotionIDs { get; set; }

    }

    [Serializable]
    [DataContract]
    public class PromotionIDs
    {
        [DataMember]
        public int PromotionId { get; set; }

        [DataMember]
        public string PluginCode { set; get; }

    }


    [Serializable]
    [DataContract]
    public class RefererCustomer
    {
        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public string MSISDN { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Bundle
    {
        [DataMember(IsRequired = false)]
        public string Ids { set; get; }

        [DataMember]
        public bool? IsDiscounted { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Plan
    {
        [DataMember]
        public string Ids { set; get; }

        [DataMember]
        public bool? IsDiscounted { set; get; }

        [DataMember]
        public int PromotionId { set; get; }
    }


    [Serializable]
    [DataContract]
    public class Promotion
    {
        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public int Value { set; get; }

        [DataMember]
        public Dictionary<string, string> PromotionDetails { set; get; }

        public Promotion() : base()
        {
            PromotionDetails = new Dictionary<string, string>();
        }
    }

    [Serializable]
    [DataContract]
    public class PromotionalPlan
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public string Unit { set; get; }

        [DataMember]
        public string Value { set; get; }
    }


    [Serializable]
    [DataContract]
    public class RandomNumberResponse : ReturnResponse
    {
        [DataMember]
        public string RandomNumber { set; get; }
    }

    [Serializable]
    [DataContract]
    public class BookedNumberResponseV2 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberV2> ListResult { set; get; }
    }


    [Serializable]
    [DataContract]
    public class BookedNumberV2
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
        public LP.WSC.Core.Utilites.ReservationType StatusID { set; get; }

        [DataMember]
        public string PromoCode { set; get; }

        [DataMember]
        public int? VanityID { set; get; }

        [DataMember]
        public decimal VanityPrice { set; get; }

        [DataMember]
        public string VanityDesc { set; get; }

        [DataMember]
        public string VanityCommitmentPeriod { set; get; }

        [DataMember]
        public string VanityNobillCS { set; get; }

        [DataMember]
        public decimal SimPrice { set; get; }

        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public string ProductCode { set; get; }

        [DataMember]
        public string CRMAccountNo { set; get; }

        [DataMember]
        public decimal? TopupAmount { set; get; }

        [DataMember]
        public string PaymentTransactionID { set; get; }

        [DataMember]
        public List<PromotionalPlan> PromotionalPlans { set; get; }

        [DataMember]
        public bool IsPrimary { set; get; }

        [DataMember]
        public string TagName { set; get; }

        [DataMember]
        public decimal DevicePrice { set; get; }

        [DataMember]
        public bool IsDealerReg { set; get; }

        [DataMember]
        public int PromoId { set; get; }

        [DataMember]
        public int EventId { set; get; }

        [DataMember]
        public Dictionary<string, string> PromoDetails { set; get; }

        [DataMember]
        public bool IsMNP { set; get; }

        [DataMember]
        public bool IsEsim { set; get; }

        [DataMember]
        public int OperatorId { set; get; }

        [DataMember]
        public string CancelReservationTime { set; get; }

        [DataMember]
        public string IMSI { set; get; }

        [DataMember]
        public bool IsPlanPaid { set; get; }

        [DataMember]
        public bool IsNumberPaid { set; get; }

        [DataMember]
        public bool PromotedESIM { get; set; }

        [DataMember]
        public int eNETTransactionCode { get; set; }

        [DataMember]
        public bool HasLostSIM { get; set; }
        [DataMember]
        public int PaymentId { get; set; }

        [DataMember]
        public double MNPOutStanding { get; set; }     
        [DataMember]
        public double MNPServiceCharge { get; set; }

        [DataMember]
        public string MNPContactNumber { get; set; }
        [DataMember]
        public bool HasValidMNPOTP { get; set; }
    }


    [Serializable]
    [DataContract]
    public class ReservationResponse : ReturnResponse
    {
        [DataMember]
        public string bookingCode { set; get; }
        [DataMember]
        public string ReservationDate { set; get; }
    }


    [Serializable]
    [DataContract]
    public class VanityDetailsResponse : ReturnResponse
    {
        [DataMember]
        public List<VanityDetailsData> VanityDetailsDataContracts { set; get; }

        public VanityDetailsResponse()
           : base()
        {
            VanityDetailsDataContracts = new List<VanityDetailsData>();
        }

    }

    [Serializable]
    [DataContract]
    public class VanityDetailsData
    {
        #region Public Constructors

        public VanityDetailsData()
        {
            Plans = new List<VanityPlansDetails>();

        }

        #endregion Public Constructors

        #region Public Properties

        [DataMember]
        public string Commitment { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public List<VanityPlansDetails> Plans { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public int VanityID { get; set; }

        [DataMember]
        public string Vanity_Name { get; set; }

        #endregion Public Properties
    }

    [Serializable]
    [DataContract]
    public class VanityPlansDetails
    {

        #region Public Properties

        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public bool IsChangeBase { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public int SubscriptionID { get; set; }

        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public string Validity { get; set; }

        [DataMember]
        public int Value { get; set; }

        [DataMember]
        public string ChargingType { get; set; }


        #endregion Public Properties

    }



    [Serializable]
    [DataContract]
    public class RegisterResponse : ReturnResponse
    {
        [DataMember]
        public string CustomerId { set; get; }

        [DataMember]
        public string AccountNo { set; get; }
    }

    [Serializable]
    [DataContract]
    public enum DeliveryRequestStatus
    {
        [EnumMember]
        Initial = 1,
        [EnumMember]
        WaitingToAssignToDelivery = 2,
        [EnumMember]
        Confirmed = 3,
        [EnumMember]
        Canceled = 4,
        [EnumMember]
        AutoCanceled = 5,
        [EnumMember]
        OldData = 6
    }


    [Serializable]
    [DataContract]
    public enum eprocess
    {
        [EnumMember]
        regular = 1,
        [EnumMember]
        family = 2,


    }

    [Serializable]
    [DataContract]
    public enum eMNPStatus
    {
        [EnumMember]
        Pending = 1,
        [EnumMember]
        Rejected = 2,
        [EnumMember]
        Activated = 3,
        [EnumMember]
        Cancel = 4,
        [EnumMember]
        Accepted = 5,
        [EnumMember]
        Submitted = 6,
        [EnumMember]
        SendSMS = 7,
        [EnumMember]
        SMSReceived = 8,
        [EnumMember]
        SMSNotReceived = 9,
        [EnumMember]
        ActivationFailed = 10,
        [EnumMember]
        MNPDonePendingActivation = 11,
        [EnumMember]
        ActivationReceived = 12,
        [EnumMember]
        MNPSubmissionFailed = 13,


    }

    public class APIResponse
    {
        public string result { get; set; }
        public string reason { get; set; }
        public bool role { get; set; }
        public bool free { get; set; }
        public string email { get; set; }
        public bool success { get; set; }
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
        public decimal VATAmount { set; get; }
        [DataMember]
        public List<SubscriptionType> Promotions { set; get; }
        [DataMember]
        public bool isPlanPaid { set; get; }
        [DataMember]
        public double OutstandingAmount { set; get; }
        [DataMember]
        public int PlanCommitmentPeriod { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Extra
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public decimal Price { get; set; }
        [DataMember]
        public bool Ispaid { get; set; }
        [DataMember]
        public double DaysOfTrailLeft { get; set; }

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
        public string ProductCode { set; get; }
        [DataMember]
        public bool IsBundle { set; get; }
        [DataMember]
        public float OriginalPrice { set; get; }
        [DataMember]
        public float DiscountPercentage { set; get; }
        [DataMember]
        public float DiscountedPrice { set; get; }
        [DataMember]
        public float DiscountValue { set; get; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal DiscountedPriceVATExc { set; get; }
        [DataMember]
        public decimal OriginalPriceVATExc { set; get; }
        [DataMember]
        public Promotion Promotion { set; get; }
        [DataMember]
        public List<Promotions> PlanPromotions { set; get; }
        [DataMember]
        public List<String> PromotionIDs { set; get; }

        [DataMember]
        public List<PriceDetailsObj> PriceDetails { get; set; }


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


    }


    [Serializable]
    [DataContract]
    public enum IdentityImageType
    {
        [EnumMember]
        SignatureOnID = 1,
        [EnumMember]
        FrontPageDocument = 2,
        [EnumMember]
        BackPageDocument = 3,
        [EnumMember]
        UserSignature = 4,
        [EnumMember]
        Selfie = 5,
    }

    [Serializable]
    [DataContract]
    public enum IdentityProvider
    {
        [EnumMember]
        OCR = 1,
        [EnumMember]
        PACI = 2,
    }


    [Serializable]
    [DataContract]
    public class simResult : ReturnResponse
    {
        [DataMember]
        public bool IsQSA { get; set; }
    }


    [Serializable]
    [DataContract]
    public class GetEmailByMsisdinResponse : ReturnResponse
    {
        [DataMember]
        public string email { set; get; }
    }




    [Serializable]
    [DataContract]
    public class CheckEligiiblityStatusResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }
        [DataMember]
        public string IdType { set; get; }
        [DataMember]
        public string Nationalitydescription { set; get; }
        [DataMember]
        public string IdNumber { set; get; }
        [DataMember]
        public string Age { set; get; }
        [DataMember]
        public string ResponseCode { set; get; }
        [DataMember]
        public string ResponseMessage { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CheckMNPNumberResponse : ReturnResponse
    {
        [DataMember]
        public double Amount { set; get; }     
        [DataMember]
        public double ServiceChargeAmount { set; get; }

        [DataMember]
        public double AmountWithCharges { set; get; }
        [DataMember]
        public string MobileType { set; get; }   
        [DataMember]
        public string OperatorName { set; get; }

        [DataMember]
        public string OperatorId { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CheckMNPStatusResponse : ReturnResponse
    {
        [DataMember]
        public int MNPStatus { set; get; }

        [DataMember]
        public string Operator { set; get; }

        [DataMember]
        public string SubmitDate { set; get; }

        [DataMember]
        public bool CanRetry { set; get; }

        [DataMember]
        public int Code { set; get; }

        [DataMember]
        public string Message { set; get; }
    }

    [Serializable]
    [DataContract]
    public class EvaluateDealerAppPromoResponse : ReturnResponse
    {
        [DataMember]
        public int PromoID { get; set; }
        [DataMember]
        public string PluginCode { get; set; }
        //[DataMember]
        //public string DummyUserID { get; set; }
    }
}