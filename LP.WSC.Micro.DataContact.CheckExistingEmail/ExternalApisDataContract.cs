using LP.WSC.Core.General;
using LP.WSC.Core.Utilites;
using LP.WSC.Micro.DataContract.Extras;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Policy;

namespace LP.WSC.Micro.DataContact.ExternalApis
{

    [Serializable]
    [DataContract]
    public class IsprimaryResult : ReturnResponse
    {
        [DataMember]
        public bool IsPrimary { get; set; }
    }
    [Serializable]
    [DataContract]
    public class VanityDetail
    {
        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public decimal Price { get; set; }

        [DataMember]
        public decimal Discount { get; set; }
    }
    [Serializable]
    [DataContract]
    public class VanityDetailListResponse : ReturnResponse
    {
        [DataMember]
        public List<VanityDetail> List { set; get; }

    }
    [Serializable]
    [DataContract]
    public class DenominationsResponse : ReturnResponse
    {
        [DataMember]
        public List<Denomination> List { set; get; }

    }
    [Serializable]
    [DataContract]
    public class Denomination
    {
        [DataMember]
        public int Id { set; get; }

        [DataMember]
        public int Value { set; get; }

        [DataMember]
        public string Brand { set; get; }

    }
    [Serializable]
    [DataContract]
    public enum PromoStausEnum
    {
        [EnumMember]
        NotUsed = 1,

        [EnumMember]
        Reserved = 2,

        [EnumMember]
        Used = 3
    }

    [Serializable]
    [DataContract]
    public class SavePromoCodesResponse : ReturnResponse
    {
        [DataMember]
        public List<string> DuplicatedCodes { set; get; }

        [DataMember]
        public List<PromoCodeEditModel> InsertedCodes { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SearchPromoCodesResponse : ReturnResponse
    {
        public SearchPromoCodesResponse()
        {
            this.PromoCodes = new List<PromoCodeModel>();
        }

        [DataMember]
        public List<PromoCodeModel> PromoCodes { set; get; }

        [DataMember]
        public int RecordsCount { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetPromoCodeResponse : ReturnResponse
    {
        [DataMember]
        public GetPromoCodeModel PromoCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PromoCodeModel
    {
        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public int ActualNumberOfUses { get; set; }

        [DataMember]
        public int NumberOfUses { get; set; }

        [DataMember]
        public DateTime ExpiryDate { get; set; }

        [DataMember]
        public int StatusID { get; set; }

        [DataMember]
        public string StatusText { get; set; }

        [DataMember]
        public string PluginCode { get; set; }

        [DataMember]
        public int PluginID { get; set; }

        [DataMember]
        public string Deeplink { get; set; }

        [DataMember]
        public List<ExtraPromoCode> ExtraPromoCode { get; set; }

        [DataMember]
        public string Permission { get; set; }
    }


    [Serializable]
    [DataContract]
    public class GetPromoCodeModel
    {

        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public int ActualNumberOfUses { get; set; }

        [DataMember]
        public int NumberOfUses { get; set; }

        [DataMember]
        public DateTime ExpiryDate { get; set; }

        [DataMember]
        public int StatusID { get; set; }

        [DataMember]
        public string StatusText { get; set; }

        [DataMember]
        public string PluginCode { get; set; }

        [DataMember]
        public int PluginID { get; set; }

        [DataMember]
        public List<PromoCustomerModel> PromoCustomers { get; set; }

        [DataMember]
        public string Deeplink { get; set; }

        [DataMember]
        public List<ExtraPromoCode> ExtraPromoCode { get; set; }

        [DataMember]
        public string Permission { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PromoCustomerModel
    {
        [DataMember]
        public DateTime RedumptionTime { get; set; }

        [DataMember]
        public string Email { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ExtraPromoCode
    {
        [DataMember]
        public string PluginCode { get; set; }

        [DataMember]
        public int PluginID { get; set; }
    }




    [Serializable]
    [DataContract]
    public class PromoCodeEditModel
    {
        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public int NumberOfUses { get; set; }

        [DataMember]
        public DateTime ExpiryDate { get; set; }

        [DataMember]
        public string PluginCode { get; set; }

        [DataMember]
        public int PluginID { get; set; }

        [DataMember]
        public int StatusID { get; set; }

        [DataMember]
        public string Deeplink { get; set; }

        [DataMember]
        public List<ExtraPromoCode> ExtraPromoCode { get; set; }

        [DataMember]
        public string Permission { get; set; }
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class AddpaymentResult : ReturnResponse
    {
        [DataMember]
        public int Count { get; set; }
    }

  

    [Serializable]
    [DataContract]
    public class PaymentbooleanResult : ReturnResponse
    {
        [DataMember]
        public int Count { get; set; }
        [DataMember]
        public List<string> Payids { get; set; }

    }
    [Serializable]
    [DataContract]
    public class DevicePropertiesResponse : ReturnResponse
    {
        [DataMember]
        public List<DeviceProperty> DeviceProperties { set; get; }
    }
    [Serializable]
    [DataContract]
    public class DeviceProperty
    {
        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public string Value { set; get; }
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
    public class GetEmailByMsisdinResponse : ReturnResponse
    {
        [DataMember]
        public string email { set; get; }
        [DataMember]
        public string UID { set; get; }
    }

    [Serializable]
    [DataContract]
    public class UpdateEmailRequestResponse : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class GetSavedRequestMNPResponse : ReturnResponse
    {
        [DataMember]
        public string externalNumber { set; get; }

        [DataMember]
        public string SignatureId { set; get; }

        [DataMember]
        public string CreationDate { set; get; }

        [DataMember]
        public string CustomerID { set; get; }

        [DataMember]
        public string BookedNumber { set; get; }

        [DataMember]
        public OperatorType Opreator { set; get; }

        [DataMember]
        public MNPStatus Status { set; get; }
    }

    [Serializable]
    [DataContract]
    public class DetailsResponse : ReturnResponse
    {
        [DataMember]
        public string DeviceID { set; get; }

        [DataMember]
        public string MSISDN { set; get; }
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
        [DataMember]
        public int MaritalStatus { set; get; }
        [DataMember]
        public int Gender { set; get; }
        [DataMember]
        public bool HasValidPaymentAuthorization { set; get; }
    }
    [Serializable]
    [DataContract]
    public class CustomerDetailsAllStatusResponse : ReturnResponse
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
        public bool IsActive { set; get; }

        [DataMember]
        public string TerminationDate { set; get; }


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
        public decimal DiscountedAmount { set; get; }

        [DataMember]
        public decimal VanityDiscountedPrice { set; get; }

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
        Recurring = 5,
    }

    [Serializable]
    [DataContract]
    public enum TriggerType
    {
        [EnumMember]
        Renew = 1,

        [EnumMember]
        BeforeRenew = 2,

        [EnumMember]
        Terminate = 3,

        [EnumMember]
        Suspend = 4,
    }

    [Serializable]
    [DataContract]
    public class BookedNumberResponse : ReturnResponse
    {
        [DataMember]
        public List<BookedNumber> ListResult { set; get; }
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
    public class Bundle
    {
        [DataMember(IsRequired = false)]
        public string Ids { set; get; }

        [DataMember]
        public bool? IsDiscounted { set; get; }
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
    public class RefererCustomer
    {
        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public string MSISDN { set; get; }
    }

    public enum PromotionType
    {
        [EnumMember]
        DiscountEquation = 1,

        [EnumMember]
        FreePlan = 2,
    }

    [Serializable]
    [DataContract]
    public class ServiceStatusObj
    {
        [DataMember]
        public ServiceStatus status { set; get; }

        [DataMember]
        public int transactionID { set; get; }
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

        [DataMember]
        public bool IsDigitalOffer { get; set; }

        [DataMember]
        public decimal Deposit { get; set; }

        [DataMember]
        public decimal AdvancePayment { get; set; }

        [DataMember]
        public string RankScoreSource { get; set; }


        [DataMember]
        public string PPLCode { get; set; }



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
    public enum ParamID
    {
        [EnumMember]
        DeviceID = 1,

        [EnumMember]
        MSISDN = 2
    }

    [Serializable]
    [DataContract]
    public class CheckOperation : ReturnResponse
    {
        [DataMember]
        public int Opreation { set; get; }

        [DataMember]
        public string OpreationDescription { set; get; }

        [DataMember]
        public bool CustomerHasSIM { set; get; }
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
    public enum StatusCode
    {
        [EnumMember]
        Undefined = -1,

        [EnumMember]
        Valid = 0,

        [EnumMember]
        Invalid = 1,

        [EnumMember]
        RegisteredInWSC = 2,

        [EnumMember]
        NotRegisteredInWSC = 3,

        [EnumMember]
        ValidVirginUser = 4,

        [EnumMember]
        InvalidVirginUser = 5,

        [EnumMember]
        VirginAccountActive = 6,

        [EnumMember]
        VirginAccountNotActive = 7,

        [EnumMember]
        Blocked = 8,

        [EnumMember]
        Unblocked = 9,

        [EnumMember]
        LoggedIn = 10,

        [EnumMember]
        LoggedOut = 11,

        [EnumMember]
        Success = 12,

        [EnumMember]
        Failure = 13,

        [EnumMember]
        RegisteredInWSC_Uncompleted = 14,
    }

    [Serializable]
    [DataContract]
    public class AvailableNumbers
    {
        [DataMember]
        public string phoneNumber { set; get; }

        [DataMember]
        public string vanityLevel { set; get; }

        [DataMember]
        public string price { set; get; }

        [DataMember]
        public string[] ExpectedSubscriptionType { set; get; }

        [DataMember]
        public string DeliveryFees { set; get; }
    }

    [Serializable]
    [DataContract]
    public class FlowStatusesResponse : ReturnResponse
    {
        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public flages NumberReserved { set; get; }

        [DataMember]
        public flages EmailVerified { set; get; }

        [DataMember]
        public flages PlanSelected { set; get; }

        [DataMember]
        public flages PasswordSet { set; get; }

        [DataMember]
        public flages CreditCardRegistered { set; get; }

        [DataMember]
        public flages CustomerValidated { set; get; }

        [DataMember]
        public flages SIMActivated { set; get; }

        public FlowStatusesResponse()
        {
            NumberReserved = flages.False;
            EmailVerified = flages.False;
            PlanSelected = flages.False;
            PasswordSet = flages.False;
            CreditCardRegistered = flages.False;
            CustomerValidated = flages.False;
            SIMActivated = flages.False;
        }
    }

    [Flags]
    public enum flages
    {
        True = 1,
        False = 0,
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
    public class NotifiDLGenerator
    {
        [DataMember]
        public string DeepLinkingName { set; get; }

        [DataMember]
        public List<DeepLinkingParam> Params { set; get; }

        public NotifiDLGenerator()
        {
            Params = new List<DeepLinkingParam>();
        }
    }

    [Serializable]
    [DataContract]
    public class DeepLinkingParam
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string Value { set; get; }
    }

    [Serializable]
    [DataContract]
    public class NotifiDLGeneratorRequest
    {
        [DataMember]
        public List<NotifiDLGenerator> Request { set; get; }

        public NotifiDLGeneratorRequest()
        {
            Request = new List<NotifiDLGenerator>();
        }
    }

    [Serializable]
    [DataContract]
    public class NotifiDLGeneratorResult
    {
        [DataMember]
        public string DeepLinkingName { set; get; }

        [DataMember]
        public string DeepLinkingURL { set; get; }
    }

    [Serializable]
    [DataContract]
    public class NotifiDLGeneratorResponse : ReturnResponse
    {
        public NotifiDLGeneratorResponse()
        {
            DeepLinking = new List<NotifiDLGeneratorResult>();
        }

        [DataMember]
        public List<NotifiDLGeneratorResult> DeepLinking { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetActiveCreditCardIDsByMSISDNsResponse : ReturnResponse
    {
        [DataMember]
        public List<CreditCardIDAndMSISDN> CreditCardIDs { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CreditCardIDAndMSISDN
    {
        [DataMember]
        public int CreditCardID { set; get; }

        [DataMember]
        public string MSISDN { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetMSISDNsByCreditCardIDsResponse : ReturnResponse
    {
        [DataMember]
        public List<CreditCardIDAndMSISDN> CreditCardIDs { set; get; }
    }

    [Serializable]
    [DataContract]
    public class DeepLinkingGeneratorByIdResponse : ReturnResponse
    {
        [DataMember]
        public string URL { set; get; }
    }

    public enum CourierType
    {
        Carry = 1,
        Careem = 2
    }

    [Serializable]
    [DataContract]
    public class GetDeiveryInfoResponse : ReturnResponse
    {
        [DataMember]
        public List<GetDeiveryInfo> GetDeiveryInfo { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetDeiveryInfo
    {
        [DataMember]
        public string CustomerName { set; get; }

        [DataMember]
        public string CustomerMobileNumber { set; get; }

        [DataMember]
        public string NavigationInstruction { set; get; }

        [DataMember]
        public string CustomerLongitude { set; get; }

        [DataMember]
        public string CustomerLatitude { set; get; }

        [DataMember]
        public string CourierId { set; get; }

        [DataMember]
        public string DriverArrivingETA { set; get; }

        [DataMember]
        public string DriverName { set; get; }

        [DataMember]
        public string DriverURL { set; get; }

        [DataMember]
        public string PlateNumber { set; get; }

        [DataMember]
        public string RequestDatetime { set; get; }

        [DataMember]
        public string DeriverAssignTime { set; get; }

        [DataMember]
        public string DriverComingTime { set; get; }

        [DataMember]
        public string DriverHereTime { set; get; }

        [DataMember]
        public string CustomerCancellationTime { set; get; }

        [DataMember]
        public string CustomerCancellationReason { set; get; }

        [DataMember]
        public string DeliveryRequestType { set; get; }

        [DataMember]
        public string CourierPartner { set; get; }

        [DataMember]
        public string TripEndDate { set; get; }

        [DataMember]
        public string DriverCancellationTime { set; get; }

        [DataMember]
        public string DriverCancellationReason { set; get; }

        [DataMember]
        public string CurrentDriverETA { set; get; }

        [DataMember]
        public string DriverLongitude { set; get; }

        [DataMember]
        public string DriverLatitude { set; get; }

        [DataMember]
        public string CurrentDeliveryStatus { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetOngoingDeliveryResponse : ReturnResponse
    {
        [DataMember]
        public List<OngoingDelivery> OngoingDeliverys { set; get; }

        public GetOngoingDeliveryResponse()
        {
            OngoingDeliverys = new List<OngoingDelivery>();
        }
    }

    [Serializable]
    [DataContract]
    public class OngoingDelivery
    {
        [DataMember]
        public string CourierOrderID { set; get; }

        [DataMember]
        public string Operation { set; get; }

        [DataMember]
        public string BookedNumber { set; get; }

        [DataMember]
        public OngoingDriverDetails DriverInfo { set; get; }

        [DataMember]
        public OngoingCustomerDetails CustomerInfo { set; get; }

        [DataMember]
        public int MinutesSinceRequested { get; set; }

        public OngoingDelivery()
        {
            DriverInfo = new OngoingDriverDetails();
            CustomerInfo = new OngoingCustomerDetails();
        }
    }

    [Serializable]
    [DataContract]
    public class OngoingDriverDetails
    {
        [DataMember]
        public Location CurrentLocation { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string PhoneNumber { set; get; }

        [DataMember]
        public string VehiclePlateNumber { set; get; }

        [DataMember]
        public string VehicleMake { set; get; }

        [DataMember]
        public string VehicleModel { set; get; }

        [DataMember]
        public string VehicleColor { set; get; }

        [DataMember]
        public int ETA { set; get; }

        public OngoingDriverDetails()
        {
            CurrentLocation = new Location();
        }
    }

    [Serializable]
    [DataContract]
    public class OngoingCustomerDetails
    {
        [DataMember]
        public Location RequestLocation { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string PhoneNumber { set; get; }

        [DataMember]
        public string NavigationInstructions { set; get; }

        [DataMember]
        public string CustomerID { set; get; }

        [DataMember]
        public string Email { set; get; }

        public OngoingCustomerDetails()
        {
            RequestLocation = new Location();
        }
    }

    [Serializable]
    [DataContract]
    public class Location
    {
        [DataMember]
        public string Latitude { get; set; }

        [DataMember]
        public string Longtiude { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UpdateIDRequest
    {
        [DataMember]
        public eReviewType Action { set; get; }

        [DataMember]
        public DateTime ActionDate { set; get; }

        [DataMember]
        public string refernceCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class UsageHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<UsageHistory> UsageHistory { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UsageHistory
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
        public decimal Amount { get; set; }
    }

    public class SizeType
    {
        public string Type { set; get; }
        public double Size { set; get; }
    }

    public class History
    {
        public List<GetLocalCalls_Result> LocalCalls { get; set; }
        public List<GetInternationalCalls_Result> InitCalls { get; set; }
        public List<GetRoamInCalls_Result> RoamInCalls { get; set; }
        public List<GetRoamOutCalls_Result> RoamOutCalls { get; set; }
        public List<GetNationalSMS_Result> LocalSMSs { get; set; }
        public List<GetInternationalSMS_Result> InitSMSs { get; set; }
        public List<GetRoamingSMS_Result> RoamSMSs { get; set; }
        public List<GetDataUsage_Result> Data { get; set; }
        public List<GetRoamingDataUsage_Result> RoamData { get; set; }
    }
    public class GetLocalCalls_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string bno { get; set; }
        public string cno { get; set; }
        public string imsi { get; set; }
        public Nullable<int> duration { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string term_zone { get; set; }
        public string tariff { get; set; }
        public Nullable<int> disconnectreason { get; set; }
        public string location { get; set; }
        public Nullable<int> mobilecountrycode { get; set; }
        public Nullable<int> mobilenetworkcode { get; set; }
        public Nullable<int> locationareacode { get; set; }
        public Nullable<int> cellidentity { get; set; }
        public string other_party_service_provider_id { get; set; }
        public string deviation_keys { get; set; }
        public Nullable<bool> ff_flag { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<decimal> usedcountervaluesamount { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetDataUsage_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string imsi { get; set; }
        public Nullable<int> serviceid { get; set; }
        public Nullable<int> duration { get; set; }
        public Nullable<long> usedquota { get; set; }
        public Nullable<int> quotaunit { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string tariff { get; set; }
        public string sgsnaddress { get; set; }
        public Nullable<int> mobilecountrycode { get; set; }
        public Nullable<int> mobilenetworkcode { get; set; }
        public Nullable<int> locationareacode { get; set; }
        public Nullable<int> cellidentity { get; set; }
        public string deviation_keys { get; set; }
        public string additional_info { get; set; }
        public string additionalinfo2 { get; set; }
        public string additionalinfo3 { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetRoamingDataUsage_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string imsi { get; set; }
        public Nullable<int> serviceid { get; set; }
        public Nullable<int> duration { get; set; }
        public Nullable<long> usedquota { get; set; }
        public Nullable<int> quotaunit { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string tariff { get; set; }
        public string sgsnaddress { get; set; }
        public Nullable<int> mobilecountrycode { get; set; }
        public Nullable<int> mobilenetworkcode { get; set; }
        public Nullable<int> locationareacode { get; set; }
        public Nullable<int> cellidentity { get; set; }
        public string deviation_keys { get; set; }
        public string additional_info { get; set; }
        public string additionalinfo2 { get; set; }
        public string additionalinfo3 { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetRoamingSMS_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string bno { get; set; }
        public string imsi { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string term_zone { get; set; }
        public string tariff { get; set; }
        public string location { get; set; }
        public string other_party_service_provider_id { get; set; }
        public string deviation_keys { get; set; }
        public Nullable<bool> ff_flag { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<decimal> usedcountervaluesamount { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetInternationalSMS_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string bno { get; set; }
        public string imsi { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string term_zone { get; set; }
        public string tariff { get; set; }
        public string location { get; set; }
        public string other_party_service_provider_id { get; set; }
        public string deviation_keys { get; set; }
        public Nullable<bool> ff_flag { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<decimal> usedcountervaluesamount { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetNationalSMS_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string bno { get; set; }
        public string imsi { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string term_zone { get; set; }
        public string tariff { get; set; }
        public string location { get; set; }
        public string other_party_service_provider_id { get; set; }
        public string deviation_keys { get; set; }
        public Nullable<bool> ff_flag { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<decimal> usedcountervaluesamount { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetRoamOutCalls_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string bno { get; set; }
        public string cno { get; set; }
        public string imsi { get; set; }
        public Nullable<int> duration { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string term_zone { get; set; }
        public string tariff { get; set; }
        public Nullable<int> disconnectreason { get; set; }
        public string location { get; set; }
        public Nullable<int> mobilecountrycode { get; set; }
        public Nullable<int> mobilenetworkcode { get; set; }
        public Nullable<int> locationareacode { get; set; }
        public Nullable<int> cellidentity { get; set; }
        public string other_party_service_provider_id { get; set; }
        public string deviation_keys { get; set; }
        public Nullable<bool> ff_flag { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<decimal> usedcountervaluesamount { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetRoamInCalls_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string bno { get; set; }
        public string cno { get; set; }
        public string imsi { get; set; }
        public Nullable<int> duration { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string term_zone { get; set; }
        public string tariff { get; set; }
        public Nullable<int> disconnectreason { get; set; }
        public string location { get; set; }
        public Nullable<int> mobilecountrycode { get; set; }
        public Nullable<int> mobilenetworkcode { get; set; }
        public Nullable<int> locationareacode { get; set; }
        public Nullable<int> cellidentity { get; set; }
        public string other_party_service_provider_id { get; set; }
        public string deviation_keys { get; set; }
        public Nullable<bool> ff_flag { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<decimal> usedcountervaluesamount { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    public class GetInternationalCalls_Result
    {
        public int ID { get; set; }
        public Nullable<int> calltype { get; set; }
        public Nullable<System.DateTime> timestamp { get; set; }
        public Nullable<System.DateTime> localtimestamp { get; set; }
        public string timezoneid { get; set; }
        public string ano { get; set; }
        public string bno { get; set; }
        public string cno { get; set; }
        public string imsi { get; set; }
        public Nullable<int> duration { get; set; }
        public Nullable<decimal> amount { get; set; }
        public string currency { get; set; }
        public string orig_zone { get; set; }
        public string term_zone { get; set; }
        public string tariff { get; set; }
        public Nullable<int> disconnectreason { get; set; }
        public string location { get; set; }
        public Nullable<int> mobilecountrycode { get; set; }
        public Nullable<int> mobilenetworkcode { get; set; }
        public Nullable<int> locationareacode { get; set; }
        public Nullable<int> cellidentity { get; set; }
        public string other_party_service_provider_id { get; set; }
        public string deviation_keys { get; set; }
        public Nullable<bool> ff_flag { get; set; }
        public string internalreferenceid { get; set; }
        public Nullable<decimal> usedcountervaluesamount { get; set; }
        public Nullable<int> CallZone { get; set; }
    }
    [Serializable]
    [DataContract]
    public class CustomerAge : ReturnResponse
    {
        [DataMember]
        public int Age { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CustomerPromoCodes
    {
        [DataMember]
        public string MSISDN { get; set; }

        [DataMember]
        public string PromoCodes { get; set; }

        [DataMember]
        public int PromotionID { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CustomerPromoCodesResponse : ReturnResponse
    {
        [DataMember]
        public List<CustomerPromoCodes> CustomerPromoCodes { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CustomerScheduledActionResponse : ReturnResponse
    {
        [DataMember]
        public CurrentScheduledAction currentScheduledAction { get; set; }

        [DataMember]
        public List<ScheduledActionHistory> ScheduledActionHistory { get; set; }

        [DataMember]
        public CurrentStatus CurrentStatus { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CurrentScheduledAction
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string EffectiveDate { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CurrentStatus
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string EffectiveDate { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ScheduledActionHistory
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string RequestDate { get; set; }

        [DataMember]
        public string CancelDate { get; set; }
    }

    #region PaymentHistory

    [Serializable]
    [DataContract]
    public class PaymentHistoryLogs : ReturnResponse
    {
        [DataMember]
        public List<PaymentHistory> PaymentHistory { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PaymentHistory
    {
        [DataMember]
        public string PaymentMethod { set; get; }

        [DataMember]
        public double Amount { set; get; }

        [DataMember]
        public string Datetime { set; get; }

        [DataMember]
        public string ServiceType { get; set; }

        [DataMember]
        public List<ServiceTypeDetails> ServiceTypeDetails { get; set; }

        [DataMember]
        public string TransactionGroupingKey { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ServiceTypeDetails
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

    #endregion PaymentHistory

    [Serializable]
    [DataContract]
    public class GetCreditCardIDsByEmailsResponse : ReturnResponse
    {
        [DataMember]
        public List<CreditCardIDAndEmail> CreditCardIDs { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CreditCardIDAndEmail
    {
        [DataMember]
        public int CreditCardID { set; get; }

        [DataMember]
        public string Email { set; get; }
    }

    /// <summary>
    /// Get registration info
    /// </summary>
    [Serializable]
    [DataContract]
    public class GetRegistrationInfoResponse : ReturnResponse
    {
        /// <summary>
        /// Registration email
        /// </summary>
        [DataMember]
        public string Email { set; get; }

        /// <summary>
        /// Register date
        /// </summary>
        [DataMember]
        public DateTime RegisterDate { set; get; }

        /// <summary>
        /// Current reserved phone number
        /// </summary>
        [DataMember]
        public string CurrentReservedPhone { set; get; }

        /// <summary>
        /// Is current reserved phone already activated
        /// </summary>
        [DataMember]
        public bool IsCurrentPhoneIsActivated { set; get; }
    }

    /// <summary>
    /// Get number info
    /// </summary>
    [Serializable]
    [DataContract]
    public class GetNumberInfoResponse : ReturnResponse
    {
        /// <summary>
        /// Phone number
        /// </summary>
        [DataMember]
        public string Phone { set; get; }

        /// <summary>
        /// Vanity level
        /// </summary>
        [DataMember]
        public int VanityLevel { set; get; }

        /// <summary>
        /// Is current phone number available for reservation
        /// </summary>
        [DataMember]
        public bool IsAvailableForReservation { set; get; }
    }

    /// <summary>
    /// Reservation special number for customer result
    /// </summary>
    [Serializable]
    [DataContract]
    public class ReserveNumberResponse : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class GetCustomerChannelResponse : ReturnResponse
    {
        [DataMember]
        public string ChannelId { set; get; }
    }

    [Serializable]
    [DataContract]
    public class TerminationAccounts : ReturnResponse
    {
        [DataMember]
        public List<TerminationResult> TerminationResult { set; get; }
    }

    [Serializable]
    [DataContract]
    public class TerminationResult : ReturnResponse
    {
        [DataMember]
        public string Email { set; get; }
    }

    [Serializable]
    [DataContract]
    public class AccountDetails
    {
        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public string TerminationReason { set; get; }
    }

    [Serializable]
    [DataContract]
    public class SendVerificationCodeForVVIPCustomerResponse : ReturnResponse
    {
        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public string URLGeneratedForVerification { set; get; }
    }

    [Serializable]
    [DataContract]
    public class FatherAccountId : ReturnResponse
    {
        [DataMember]
        public List<RelativesNumbers> RelativeNumbers { set; get; }
    }

    [Serializable]
    [DataContract]
    public class RelativesNumbers
    {
        [DataMember]
        public string AccountID { set; get; }

        [DataMember]
        public string number { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PrimaryAccountDetails
    {
        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public string Email { set; get; }

        [DataMember]
        public string Balance { set; get; }
    }

    [Serializable]
    [DataContract]
    public class VanityPromotion
    {
        [DataMember]
        public string MINUTE { set; get; }

        [DataMember]
        public string GB { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CustomerOnbordingJourney : ReturnResponse
    {
        [DataMember]
        public string OnBoardingStatus { set; get; }

        [DataMember]
        public string OnBoardingType { set; get; }

        [DataMember]
        public List<PrimaryAccountDetails> PrimaryAccountDetails { set; get; }

        [DataMember]
        public string OnboardingChannel { set; get; }

        [DataMember]
        public List<VanityDetailsResponse> VanityDetails { set; get; }

        [DataMember]
        public string SelectedPlan { set; get; }

        [DataMember]
        public string PaymentMethod { set; get; }

        [DataMember]
        public string DeliveryMethod { set; get; }

        [DataMember]
        public string RegisteredCreditCardStatus { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ValidateAndRegistFm : ReturnResponse
    {
        [DataMember]
        public string Number { set; get; }

        [DataMember]
        public string Email { set; get; }
    }

    [Serializable]
    [DataContract]
    public enum OnBoardingTypeStatus
    {
        [EnumMember]
        Normal = 1,

        [EnumMember]
        Family = 2,

        [EnumMember]
        IoT = 3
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
    public class ValidateAndRegisterFMRequest
    {
        [DataMember]
        public string MainAccountEmail { set; get; }

        [DataMember]
        public string AccountType { set; get; }

        [DataMember]
        public string SubAccountEmail { set; get; }

        [DataMember]
        public string TagName { set; get; }

        [DataMember]
        public decimal AllowanceAmount { set; get; }

        [DataMember]
        public bool IsMonthlyAllowance { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CreditCardDetailsResponse : ReturnResponse
    {
        [DataMember]
        public string CARDNO { set; get; }

        [DataMember]
        public string CardType { set; get; }

        [DataMember]
        public DateTime? CheckPaymentDate { set; get; }

        [DataMember]
        public DateTime? CreationDate { set; get; }

        [DataMember]
        public DateTime ExpiryDate { set; get; }

        [DataMember]
        public string HolderName { set; get; }
    }

    [Serializable]
    [DataContract]
    public class VanityDetailsResponse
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
    public enum PaymentMethod
    {
        [EnumMember]
        CREDIT_CARD_ONLINE = 1,

        [EnumMember]
        CREDIT_CARD_OFFLINE = 2,

        [EnumMember]
        VOUCHER_PAYMENT = 3,

        [EnumMember]
        SHOP_PAYMENT = 4,

        [EnumMember]
        PAYPAL_PAYMENT = 5,

        [EnumMember]
        CREDIT_CARD_REFUND = 6,

        [EnumMember]
        ALL = 7,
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
    [Serializable]
    [DataContract]
    public class GetOnboardingFulfillmentsResponse : ReturnResponse
    {
        [DataMember]
        public List<Fulfilment> Fulfilments { set; get; }
        [DataMember]
        public List<CustomerDocuments> CustomerDocuments { set; get; }
    }
    [Serializable]
    [DataContract]
    public class Fulfilment
    {

        [DataMember]
        public string OnboardingItemType { set; get; }

        [DataMember]
        public string Key { set; get; }

        [DataMember]
        public Dictionary<string, string> ExtraData { set; get; }

        [DataMember]
        public bool IsFulfilled { set; get; }
    }

    public class CustomerIdentity
    {
        public string IDNumber { get; set; }
        public Nullable<int> IDType { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string NationalityID { get; set; }
        public string NationalityName { get; set; }
        public Nullable<System.DateTime> DateOfBirth { get; set; }
        public Nullable<System.DateTime> ExpiryDate { get; set; }
        public Nullable<int> Gender { get; set; }
        public string PACINumber { get; set; }
        public string ContactNumber { get; set; }
    }

    public class CustomerDocuments
    {
        public string Type { get; set; }
        public string DocumentId { get; set; }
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
    public enum IdentityImageType
    {
        [EnumMember]
        SignatureOnID = 1,
        [EnumMember]
        FrontPageDocument = 2,
        [EnumMember]
        BackPageDocument = 3,
        [EnumMember]
        UserSignature = 4
    }

    //[Serializable]
    //[DataContract]
    //public class Item
    //{
    //    [DataMember]
    //    public string Key { set; get; }

    //    [DataMember]
    //    public Dictionary<string, string> ExtraData { set; get; }
    //}



    [Serializable]
    [DataContract]
    public class GetEligibilityDetails : ReturnResponse
    {
        [DataMember]
        public List<UserDetail> UsersDetail { set; get; }
    }

    [Serializable]
    [DataContract]
    public class UserDetail
    {

        [DataMember]
        public string Email { set; get; }
        [DataMember]
        public string BookedNumber { set; get; }
        [DataMember]
        public string BookingDate { set; get; }

        [DataMember]
        public string ReservationState { set; get; }

        [DataMember]
        public string ActivationState { set; get; }


        [DataMember]
        public string ActivationDate { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public string ContactNumber { set; get; }

        [DataMember]
        public DateTime Date { set; get; }

        [DataMember]
        public string CustomerID { set; get; }

        [DataMember]
        public string OnboardingType { set; get; }

        [DataMember]
        public string SIMType { set; get; }

        [DataMember]
        public PaymentDetails PaymentDetails { set; get; }

        [DataMember]
        public string ActivationType { set; get; }

        [DataMember]
        public EligibilityDetail EligibilityDetail { set; get; }

        [DataMember]
        public DeliveryDetails DeliveryDetails { set; get; }



    }




    [Serializable]
    [DataContract]
    public class DeliveryCoordinates
    {
        [DataMember]
        public double longitude { set; get; }

        [DataMember]
        public double latitude { set; get; }




    }

    [Serializable]
    [DataContract]
    public class DeliveryDetails
    {
        [DataMember]
        public bool DeliveryCoverage { set; get; }

        [DataMember]
        public string SimDeliveryStatus { set; get; }

        [DataMember]
        public DeliveryCoordinates DeliveryCity { set; get; }




    }

    [Serializable]
    [DataContract]
    public class PaymentDetails
    {
        [DataMember]
        public string PaymentMethod { set; get; }

        [DataMember]
        public decimal Amount { set; get; }

        [DataMember]
        public DateTime date { set; get; }


    }

    [Serializable]
    [DataContract]
    public class EligibilityDetail
    {
        [DataMember]
        public string IDNumber { set; get; }

        [DataMember]
        public string IDType { set; get; }

        [DataMember]
        public string NationalityID { set; get; }

        [DataMember]
        public string CityID { set; get; }

        [DataMember]
        public bool IsEligible { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PaymentTransactionsLogs : ReturnResponse
    {
        [DataMember]
        public List<PaymentTransactions> PaymentTransaction { set; get; }
        [DataMember]
        public double SpendingAverage { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PaymentTransactions
    {
        [DataMember]
        public string PaymentMethod { set; get; }
        [DataMember]
        public double Amount { set; get; }
        [DataMember]
        public double VAT { set { } get { return (ServiceType != ePaymentMethod.CreditTransfer.ToString() && Amount > 0) ? Amount * 0.05 : 0.00; } }
        [DataMember]
        public string Datetime { set; get; }
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public List<ServiceTypeDetails> ServiceTypeDetails { get; set; }
        [DataMember]
        public string TransactionGroupingKey { get; set; }
    }

    [Serializable]
    [DataContract]
    public class UsageDailyDetailsPAYG_Response : ReturnResponse
    {
        [DataMember]
        public List<UsageDailyDetailsPAYG> UsageDailyDetailsPAYG { get; set; }

    }

    [DataContract]
    public class UsageDailyDetailsPAYG
    {
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public List<DailyDetailsPAYG_Data> Data { get; set; }

    }

    public class DailyDetailsPAYG_Data
    {
        [DataMember]
        public string Timestamp { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public decimal Cost { get; set; }
        [DataMember]
        public string Type { get; set; }

    }
    /// <summary>
    /// ///////////////////////
    /// </summary>

    [Serializable]
    public enum Services
    {
        BookingNumber = 1,
        OneTimeRecharge = 2,
        RecurrentRecharge = 3,
        ThresholdRecharge = 4,
        subscribBilling = 5,
        PayPostPaidBill = 6,
        IncreaseCreditLimit = 7,
        VerifyCC = 8,
        ExchangePP = 9,
        TopUpForSubAccount = 10

    }

    public enum RechargService
    {

        Amount_From_Card = 1,
        Automatic_Recharge_From_Card = 2,
        PlanAmount_Recharge_From_Card = 3,
        Amount_Of_Discount = 4,

        Auto_Refill = 5,
        Plan_Price_Auto_Refill = 6,
        Quick_Refill = 7,
        OneTime_Refill = 8
    }

    public enum IdTypeDisplay
    {
        [EnumMember]
        Civil_ID = 1,
        [EnumMember]
        Passport = 2,
        [EnumMember]
        GCC = 3,
        [EnumMember]
        Bedoon = 4
    }
    //[Serializable]
    //[DataContract]
    //public class PaymentTransactionsLogs : ReturnResponse
    //{
    //    [DataMember]
    //    public List<PaymentTransactions> PaymentTransaction { set; get; }
    //    [DataMember]
    //    public double SpendingAverage { set; get; }
    //}

    //[Serializable]
    //[DataContract]
    //public class PaymentTransactions
    //{
    //    [DataMember]
    //    public string PaymentMethod { set; get; }
    //    [DataMember]
    //    public double Amount { set; get; }
    //    [DataMember]
    //    public double VAT { set { } get { return (ServiceType != Core.POPlanServices.ePaymentMethod.CreditTransfer.ToString() && Amount > 0) ? Amount * 0.05 : 0.00; } }
    //    [DataMember]
    //    public string Datetime { set; get; }
    //    [DataMember]
    //    public string ServiceType { get; set; }
    //    [DataMember]
    //    public List<ServiceTypeDetails> ServiceTypeDetails { get; set; }
    //    [DataMember]
    //    public string TransactionGroupingKey { get; set; }
    //}

    //[Serializable]
    //[DataContract]
    //public class UsageDailyDetailsPAYG_Response : ReturnResponse
    //{
    //    [DataMember]
    //    public List<UsageDailyDetailsPAYG> UsageDailyDetailsPAYG { get; set; }

    //}

    //[DataContract]
    //public class UsageDailyDetailsPAYG
    //{
    //    [DataMember]
    //    public string Source { get; set; }
    //    [DataMember]
    //    public List<DailyDetailsPAYG_Data> Data { get; set; }

    //}

    //public class DailyDetailsPAYG_Data
    //{
    //    [DataMember]
    //    public string Timestamp { get; set; }
    //    [DataMember]
    //    public double Value { get; set; }
    //    [DataMember]
    //    public string Unit { get; set; }
    //    [DataMember]
    //    public decimal Cost { get; set; }
    //    [DataMember]
    //    public string Type { get; set; }

    //}


    public class GetInitialCustomersForCertainPeriodResponse : ReturnResponse
    {
        [DataMember]
        public List<string> BookedNumbers { get; set; }

    }

    public class GetCustomerPropertiesResponse : ReturnResponse
    {
        [DataMember]
        public List<CustomerProperty> CustomerProperty { get; set; }

    }

    public class CustomerProperty
    {
        [DataMember]
        public string Property { get; set; }
        [DataMember]
        public string Value { get; set; }

    }

    public class PaymentTestToolResponse : ReturnResponse
    {
        [DataMember]
        public List<PaymentTestList> CommitedNumber { get; set; }

        [DataMember]
        public int CommitedCounter { get; set; }

        [DataMember]
        public List<PaymentTestList> InitialNumber { get; set; }

        [DataMember]
        public int InitialCounter { get; set; }

        [DataMember]
        public List<PaymentTestList> ExpiredNumber { get; set; }

        [DataMember]
        public int ExpiredCounter { get; set; }

        [DataMember]
        public List<PaymentTestList> CanceledNumber { get; set; }

        [DataMember]
        public int CanceledCounter { get; set; }

    }

    public class PaymentTestList
    {
        [DataMember]
        public int Regid { get; set; }
        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public int BookedNumberid { get; set; }

        [DataMember]
        public string MSISDN { get; set; }

        [DataMember]
        public int Stutas { get; set; }



    }


    [Serializable]
    [DataContract]
    public class GetOffersDetailsResponse : ReturnResponse
    {
        [DataMember]
        public List<OffersDetails> OffersDetails { get; set; }
    }

    [Serializable]
    [DataContract]
    public class OffersDetails
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public int PromotionId { get; set; }
        [DataMember]
        public string PluginCode { get; set; }
        [DataMember]
        public string OfferType { get; set; }
        [DataMember]
        public string NavigationKey { get; set; }
        [DataMember]
        public string PreRequisite { get; set; }
        [DataMember]
        public string GroupName { get; set; }
        [DataMember]
        public bool? IsAdvertising { get; set; }
    }
    public class CustomerIdentityResponse : ReturnResponse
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
    }


    [Serializable]
    [DataContract]
    public class SavedPlanV2Response : ReturnResponse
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
        public List<int?> PaymentTransactionId { set; get; }

        [DataMember]
        public RefererCustomer RefererCustomer { set; get; }

        [DataMember]
        public string ProductCode { set; get; }

        [DataMember]
        public SummaryResult ExtrasSummary { get; set; }

        [DataMember]
        public List<PromotionIDs> PromotionIDs { get; set; }

        [DataMember]
        public bool IsDigitalOffer { get; set; }

    }

    public class ReservedNumberDetails : ReturnResponse
    {
        [DataMember]
        public DateTime? PaymentDate { set; get; }

        [DataMember]
        public int ReservationStatus { set; get; }

        [DataMember]
        public int BookingStatus { set; get; }

        [DataMember]
        public int VanityLevel { set; get; }

        [DataMember]
        public bool? IsMNP { set; get; }

    }

    public class PaymentTransactionObj
    {
        [DataMember]
        public int? NumberPaymentTransactionId { set; get; }

        [DataMember]
        public int? PlanPaymentTransactionId { set; get; }
    }



    public class UpdateUserIdentityResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class UserIdentitys
    {
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string IDNumber { get; set; }
        [DataMember]
        public Nullable<int> IDType { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string SecondName { get; set; }
        [DataMember]
        public string ThirdName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public string NationalityID { get; set; }
        [DataMember]
        public string NationalityName { get; set; }
        [DataMember]
        public DateTime? DateOfBirth { get; set; }
        [DataMember]
        public DateTime? ExpiryDate { get; set; }
        [DataMember]
        public int? Gender { get; set; }
        [DataMember]
        public string PACINumber { get; set; }
        [DataMember]
        public string ContactNumber { get; set; }
        [DataMember]
        public int? Provider { get; set; }
        [DataMember]
        public string Channel { get; set; }
        [DataMember]
        public IdentityAddress IdentityAddress { get; set; }

        [DataMember]
        public List<Documents> Documents { set; get; }
    }

    [Serializable]
    [DataContract]
    public class IdentityAddress
    {
        [DataMember]
        public int GovernorateID { get; set; }
        [DataMember]
        public int AreaID { get; set; }
        [DataMember]
        public string Area { get; set; }
        [DataMember]
        public string Block { get; set; }
        [DataMember]
        public string Street { get; set; }
        [DataMember]
        public string Building { get; set; }
        [DataMember]
        public string Floor { get; set; }
        [DataMember]
        public string Direction { get; set; }
    }

    [Serializable]
    [DataContract]
    public class Documents
    {
        [DataMember]
        public int TypeID { get; set; }
        [DataMember]
        public string Base64String { get; set; }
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

    [Serializable]
    [DataContract]
    public class RedeemDealerAppPromoCodeResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class GetCustomerContactNumberResponse : ReturnResponse
    {
        [DataMember]
        public string ContactNumber { get; set; }
        [DataMember]
        public string Email { get; set; }
    }


    [Serializable]
    [DataContract]
    public class GetReservedNumberByCivilIDResponse : ReturnResponse
    {
        [DataMember]
        public List<string> reservedNumbers { set; get; }

    }

}

