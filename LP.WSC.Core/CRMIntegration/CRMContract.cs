using LP.WSC.Core.ActvationService;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.CRMIntegration
{
    public class CRMEnums
    {
        public enum Gender
        {
            Male = 1,
            Female = 2
        }

        public enum AccountType
        {
            Primary = 1,
            NonPrimary = 2
        }

        public enum CRM_Response
        {
            Success = 10001,
            Failed = 20001
        }

        public enum Action_Level
        {
            Contact = 1,
            Account = 2
        }
        public enum eBrand
        {
            FA = 1,
            VM = 2,
            NONVirgin = 3,

        }
    }

    public class AddCustomerResponse
    {
        public int StatusCode { get; set; }
        public int CRMResponseCode { get; set; }
        public string Status { get; set; }
        public CustomerData Data { get; set; }
        public AddCustomerResponse()
        {
            StatusCode = (int)CRMEnums.CRM_Response.Failed;
        }
    }
    public class SendRegistrationOTP
    {
        public int StatusCode { get; set; }
    }
    public class UpdateSubscriptionResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public CustomerData Data { get; set; }
    }

    public class CustomerData
    {
        public string AccountNo { get; set; }
        public string ContactId { get; set; }
    }
    //public class AddAccountsResponse
    //{
    //    public int StatusCode { get; set; }
    //    public string Status { get; set; }
    //    public AccountData Data { get; set; }
    //}
    //public class AccountData
    //{
    //    public string AccountNo { get; set; }
    //}
    public class AddCustomerRequest
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string emailaddress { get; set; }
        public string gendercode { get; set; }
    }
    //public class AddAccountsRequest
    //{
    //    public string contactid { get; set; }
    //    public string accounttype { get; set; }
    //    public string emailaddress { get; set; }
    //}

    public class ReadCustomerRequest
    {
        public string contactid { get; set; }
    }

    public class VATDetails
    {
        public string CompanyName { get; set; }
        public string TRN { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string POBox { get; set; }
        public string City { get; set; }
        public string UpdateDate { get; set; }
    }
    public class UpdateSubscriptionRequest
    {
        public string msisdn { get; set; }
        public string portinoutongoing { get; set; }
        public string portinoutgoing { get; set; }
        public string directoryservice { get; set; }
        public string imsi { get; set; }
        public string puk { get; set; }
        public string iccid { get; set; }
        public string Subscriptionstatus { get; set; }
        public string Blockedreason { get; set; }
        public string endofcallbalancenotification { get; set; }
        public string missedcallnotification { get; set; }
    }
    public class ReactivateCustomerRequest
    {
        public string contactid { get; set; }
        public string email { get; set; }
    }


    public class ReadCustomerResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public CustomerDetails Data { get; set; }
    }

    public class ReactivateCustomerResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public CustomerDetails Data { get; set; }
    }

    public class CustomerDetails
    {
        public string contactid { get; set; }
        public string nobillcontactid { get; set; }
        public string title { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string arabicfullname { get; set; }
        public string contacttype { get; set; }
        public string Email { get; set; }
        public string mobilephone { get; set; }
        public string address { get; set; }
        public string nationality { get; set; }
        public string gender { get; set; }
        public string birthdate { get; set; }
        public string signupdate { get; set; }
        public string registrationdate { get; set; }
        public string languagepreference { get; set; }
        public string preferrednotificationchannel { get; set; }
        public string preferredpromotionchannel { get; set; }
        public bool acceptmarketinginformation { get; set; }
        public string creditid { get; set; }
        public object facebookid { get; set; }
        public object googleid { get; set; }
        public object twitterid { get; set; }
        public string idnumber { get; set; }
        public string idtype { get; set; }
        public string issueddate { get; set; }
        public string expirydate { get; set; }
        public string verificationstatus { get; set; }
        public string verificationdate { get; set; }
        public VATDetails VATDetails { get; set; }
        public List<ReadCustomerResponseAccount> Accounts { get; set; }
        public List<ReadCustomerResponseDocument> Documents { get; set; }
    }
    public class ReadCustomerResponseAccount
    {
        public string AccountId { get; set; }
    }
    public class ReadCustomerResponseDocument
    {
        public string docid { get; set; }
        public string doctype { get; set; }
    }
    public class ReadCustomerResponseNationality
    {
        public string Id { get; set; }
        public string LogicalName { get; set; }
        public string Name { get; set; }
        public List<object> KeyAttributes { get; set; }
        public object RowVersion { get; set; }
    }

    public class DeleteCustomerRequest
    {
        public string contactid { get; set; }
    }
    public class DeleteCustomerResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public DeleteCustomerDetails Data { get; set; }
    }
    public class DeleteCustomerDetails
    {
        public string contactid { get; set; }
    }

    public class CreateTroubleTicketRequest
    {
        public string emailid { get; set; }
        public string deviceid { get; set; }
        public string description { get; set; }
        public string code { get; set; }
        public string appversion { get; set; }
        public string devicemodel { get; set; }
        public string deviceosversion { get; set; }
    }
    public class CreateTroubleTicketResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public object Data { get; set; }
    }

    public class CRMFlowStatusRequest
    {
        public string contactid { get; set; }
        public string customerjourneystatus { get; set; }
        public string customerjourneystatusdate { get; set; }
        public string description { get; set; }

    }
    public class CRMFlowStatusResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public object Data { get; set; }
    }

    public class OutgoingintlPAYGResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public OutgoingintlData Data { get; set; }
    }
    public class OutgoingintlData
    {
        public OutgoingintlCountry[] Countries { get; set; }
        public OutgoingintlPricing[] Pricing { get; set; }
    }
    public class OutgoingintlCountry
    {
        public string name { get; set; }
        public string iso3 { get; set; }
        public bool includeininternationalpack { get; set; }
        public int? zoneid { get; set; }
        public string zonename { get; set; }
    }
    public class OutgoingintlPricing
    {
        public int? zoneid { get; set; }
        public string zonename { get; set; }
        public CallPricing CallPricing { get; set; }
        public SMSPricing SMSPricing { get; set; }
    }

    public class CallPricing
    {
        public string name { get; set; }
        public string currency { get; set; }
        public float price { get; set; }
        public string unit { get; set; }
    }

    public class SMSPricing
    {
        public string name { get; set; }
        public string currency { get; set; }
        public float price { get; set; }
        public string unit { get; set; }
    }

    public class RoamingintlPAYGResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public Data Data { get; set; }
    }
    public class Data
    {
        public RoamingintlPAYCountry[] Countries { get; set; }
        public RoamingintlPAYPricing[] Pricing { get; set; }
    }
    public class RoamingintlPAYCountry
    {
        public string name { get; set; }
        public string iso3 { get; set; }
        public List<RoamingintlPAYOperatorRating> operators { get; set; }
    }
    public class RoamingintlPAYOperatorRating
    {
        public int zoneid { get; set; }
        public string zonename { get; set; }
        public string name { get; set; }
    }

    public class RoamingintlPAYPricing
    {
        public int? zoneid { get; set; }
        public string zonename { get; set; }
        public string name { get; set; }
        public int roamingratetype { get; set; }
        public string currency { get; set; }
        public float price { get; set; }
        public string unit { get; set; }
    }


    public class RoamingDataPlansPreferredoperators
    {
        public int? zoneid { get; set; }
        public string zonename { get; set; }
        public string name { get; set; }
    }

    public class RoamingDataPlansCountry
    {
        public string name { get; set; }
        public string iso3 { get; set; }
        public List<RoamingDataPlansPreferredoperators> operators { get; set; }
    }
    public class RoamingDataPlansPricing
    {
        public int? zoneid { get; set; }
        public string zonename { get; set; }
        public string name { get; set; }
        public string eventid { get; set; }
        public string counterid { get; set; }
        public string countertype { get; set; }
        public string nobillvalue { get; set; }
        public string currency { get; set; }
        public float price { get; set; }
        public string unit { get; set; }
        public string validity { get; set; }
        public string status { set; get; }
    }
    public class RoamingDataPlansData
    {
        public List<RoamingDataPlansCountry> Countries { get; set; }
        public List<RoamingDataPlansPricing> Pricing { get; set; }
    }
    public class RoamingDataPlansResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public RoamingDataPlansData Data { get; set; }
    }




    public enum roamingratetype
    {
        CallbacktoUAE = 1,
        Callinsidevisitedcountry = 2,
        Calltoanothercountry = 3,
        Inboundcalls = 4,
        SendingSMS = 5,
        ReceivingSMS = 6

    }





    public class UpdateCustomerRequest
    {
        public string contactid { get; set; }
        public string emailaddress { get; set; }
        public string mobilephone { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string verificationstatus { get; set; }
        public DateTime verificationdate { get; set; }
        public VATDetails VATDetails { get; set; }
        public string idnumber { get; set; }
        public string idtype { get; set; }
        public string address { get; set; }
        public string title { get; set; }
        public string arabicfullname { get; set; }
        public string nationality { get; set; }
        public string GenderCode { get; set; }
        public DateTime birthdate { get; set; }
        public DateTime issueddate { get; set; }
        public DateTime expirydate { get; set; }
        public string verificationchannel { get; set; }
        public string Governerate { get; set; }
        public string Area { get; set; }
        public string BlockNumber { get; set; }
        public string BuildingNumber { get; set; }
        public string BuildingType { get; set; }
        public string FloorNumber { get; set; }
        public string PaciBuildingNumber { get; set; }
        public string StreetName { get; set; }
        public string UnitNumber { get; set; }
        public string UnitType { get; set; }
        public string LanguagePreference { get; set; }

        public List<Documents> Document { get; set; }


    }
    public class Documents
    {
        public string DocumentType { get; set; }
        public string Key { get; set; }
    }



    public class UpdateCustomerResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public Data Data { get; set; }
    }
    public class UpdateNewEmailRequest
    {
        public string contactid { get; set; }
        public string accountno { get; set; }
        public string newemail { get; set; }
        public string oldemail { get; set; }
        public int Action_Level { get; set; }
    }

    public class UpdateNewEmailResponse
    {
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public UpdateNewEmailData Data { get; set; }
    }
    public class UpdateNewEmailData
    {
        public string ContactId { get; set; }
    }

    public class ActivationDetailsResponse
    {
        public string ContactID { get; set; }
        public string AccountNo { get; set; }
        public string EmailAddress { get; set; }
        public int StatusCode { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public string ContactNumber { get; set; }



    }

    public class AddAccountsRequest
    {
        //  public string AccountNo { get; set; }
        public int ContactID { get; set; }
        public string PricePlan { get; set; }
        public string EmailAddress { get; set; }
        public string AccountType { get; set; }
    }
    public class AddAccountsResponse
    {
        public int Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public AccountData Data { get; set; }
        public int CRMResponseCode { get; set; }
    }
    public class AccountData
    {
        public string AccountNo { get; set; }
    }

    public class CleanupOnboardingActivationRequest
    {
        public string contactid { get; set; }
        public string AccountNo { get; set; }
        public int Action_Level { get; set; }


    }

    public class CleanupOnboardingActivationResponse
    {
        public CleanupOnboardingAccountData Data { get; set; }
        public int Status { get; set; }
        public int StatusCode { get; set; }

    }



    public class CleanupOnboardingAccountData
    {
        public string ContactID { get; set; }
    }

    public class AddTicketResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }

    }



    public class AddTicketRequest
    {
        public string PhoneNo { get; set; }
        public string Summary { get; set; }
        public string Description { get; set; }

        public string Group_ID { get; set; }
        public string Priorty { get; set; }
        public string Status { get; set; }

        public string TicketType { get; set; }
        public string TicketCategory { get; set; }
        public string SubTicketCategory { get; set; }

        public string Attachment { get; set; }
        public string ContactPhone { get; set; }
        public string PendingFor { get; set; }

        public string Source { get; set; }
        public string numberLimit { get; set; }
        public string FileName { get; set; }
        public int Brand { get; set; }
        public string Email { get; set; }
        public string RefundMethod { get; set; }



    }

    public class Rootobject
    {
        public TicketCategory[] Property1 { get; set; }
    }

    public class TicketCategoryJson
    {
        [JsonProperty("")]
        public TicketCategory TicketCategory { get; set; }
    }

    public class TicketCategories
    {
        [JsonProperty("TicketCategory")]
        public TicketCategory TicketCategory { get; set; }
        [JsonProperty("TicketSubCategories")]
        public List<Ticketsubcategory> TicketSubCategories { get; set; }
    }
    public class Ticketsubcategory
    {
        [JsonProperty("ID")]
        public int ID { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("NameAr")]
        public string NameAr { get; set; }

        [JsonProperty("RefundMethods")]
        public List<RefundMethods> RefundMethods { get; set; }
    }

    public class RefundMethods
    {
        [JsonProperty("ID")]
        public int ID { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("NameAr")]
        public string NameAr { get; set; }


    }


    public class TicketCategory
    {
        [JsonProperty("ID")]
        public int ID { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }
        [JsonProperty("NameAr")]
        public string NameAr { get; set; }
    }




    public class EvaluateCustomerRequest
    {
        [DataMember]
        public string CustomerIDNumber { get; set; }

        [DataMember]
        public string PPLCode { get; set; }

        [DataMember]
        public string MSISDN { get; set; }

        [DataMember]
        public int TransactionType { get; set; }

        [DataMember]
        public string IdType { get; set; }

        [DataMember]
        public string FirstName { get; set; }

        [DataMember]
        public string FamilyName { get; set; }

        [DataMember]
        public int Gender { get; set; }

        [DataMember]
        public DateTime DateOfBirth { get; set; }

        [DataMember]
        public int Nationality { get; set; }

        [DataMember]
        public int MaritalStatus { get; set; }
    }

    public class EvaluateCustomerResponse
    {
        public bool AllowPostpaidActivation { get; set; }
        public bool AllowPreToPostMigration { get; set; }
        public bool AllowPPLUpgrade { get; set; }
        public bool IsDepositRequired { get; set; }
        public decimal DepositAmount { get; set; }
        public bool IsAdvancePaymentRequired { get; set; }
        public decimal AdvancePaymentAmount { get; set; }
        public string RankScoreSource { get; set; }
        public bool IsEligible { get; set; }
    }



    public class GetContractCreditLimitDetailsRequest
    {
        public string MSISDN { get; set; }
    }


    public class GetContractCreditLimitDetailsResponse
    {
        public decimal DefaultCreditLimitAmount { get; set; }


        public decimal AdditionalPaidAmount { get; set; }


        public decimal AdditionalNonPaidAmount { get; set; }


        public decimal RemainingCreditLimit { get; set; }


        public decimal ConsumedCreditLimitAmount { get; set; }

    }


    public class GetPendingInvoiceDetailsRequest
    {
        public string InvoiceNo { get; set; }
    }

    [DataContract]
    public class GetPendingInvoiceDetailsResponse
    {
        [DataMember]
        public long InvoiceNo { get; set; }

        [DataMember]
        public string DueDate { get; set; }

        [DataMember]
        public string PricePlanName { get; set; }

        [DataMember]
        public string PricePlanCode { get; set; }

        [DataMember]
        public List<OutOfBundleUsage> OutOfBundleUsages { get; set; }

        [DataMember]
        public decimal MonthlySubFees { get; set; }

        [DataMember]
        public decimal TaxAmount { get; set; }

        [DataMember]
        public decimal TotalInvoiceAmount { get; set; }

        [DataMember]
        public string BillDate { get; set; }

        [DataMember]
        public decimal UsageSubFee { get; set; }

        [DataMember]
        public double PreviousBalance { get; set; }

        [DataMember]
        public string OptimaPplCode { get; set; }

        [DataMember]
        public string OptimaPplName { get; set; }

        [DataMember]
        public double ReceivedPayment { get; set; }

        [DataMember]
        public string FromDate { get; set; }

        [DataMember]
        public string ToDate { get; set; }
    }

    [DataContract]
    public class OutOfBundleUsage
    {
        [DataMember]
        public string Type { get; set; }

        [DataMember]
        public decimal UsageBasedSubFees { get; set; }
    }

    public class PaymentAPIRequest
    {
        public string MSISDN { get; set; }
        public decimal Amount { get; set; }
        public string Notes { get; set; }
        public string ContactNo { get; set; }
        public int PaymentMethod { get; set; }
        public string ReceiptNumber { get; set; }
        public string PaymentChannel { get; set; }

    }

    public class PaymentAPIResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }
        public bool IsSuccess { get; set; }
    }


    public class UpdateOOBUARequest
    {
        public string PhoneNo { get; set; }
        public decimal Amount { get; set; }
        public string ReceiptNumber { get; set; }
        public int PaymentMethod { get; set; }
    }

    public class UpdateOOBUAResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }
        public bool IsSuccess { get; set; }
    }


    public class DownloadBillInvoiceRequest
    {
        public string InvoiceNo { get; set; }
    }

    public class DownloadBillInvoiceResponse
    {
        public byte[] FileByteArray { get; set; }
    }


    public class GetInvoicesListRequest
    {
        public string MSISDN { get; set; }
        public Language Language { get; set; }
        public short NumberOfRecords { get; set; }
    }

    public enum Language
    {
        EN,
        AR,
    }

    public class GetInvoicesListResponse
    {
        public List<InvoiceDetails> InvoicesList { get; set; }
    }


    public class InvoiceDetails
    {
        public string Month { get; set; }
        public string BillDate { get; set; }
        public string BillDueDate { get; set; }
        public decimal BillAmount { get; set; }
        public string Status { get; set; }
        public string InvoiceNo { get; set; }
    }


    public class GetLastInvoiceUsageRequest
    {
        public string PhoneNo { get; set; }
    }


    public class GetLastInvoiceUsageResponse
    {
        public double SavedAmount { get; set; }
        public double OutOfBundleUsage { get; set; }
        public double TotalDueAmount { get; set; }
        public double DueAmount { get; set; }
        public string Package { get; set; }
        public string Date { get; set; }
        public string DueDate { get; set; }
        public string InvoiceNo { get; set; }
        public string TaxAmount { get; set; }
        public string SelectedTier { get; set; }
        public TierDetails TierDetails { get; set; }

    }


    public class TierDetails
    {
        public string OnnetMinutes { get; set; }
        public string OffnetMinutes { get; set; }
        public string OnnetSMS { get; set; }
        public string OffnetSMS { get; set; }
        public string Data { get; set; }
    }


    //public class TicketCategory
    //{
    //    public int ID { get; set; }
    //    public string Name { get; set; }
    //    public List<TicketSubCategories> TicketSubCategories { get; set; }
    //}

    //public class TicketSubCategories
    //{
    //    public int ID { get; set; }
    //    public string Name { get; set; }
    //}
    //public class Rootobject
    //{
    //    public List<TicketCategoryResponse> Property1 { get; set; }
    //}

    //public class TicketCategoryResponse
    //{
    //    public Ticketcategory TicketCategory { get; set; }
    //    public List<Ticketsubcategory> TicketSubCategories { get; set; }
    //}



    //public class Ticketcategory
    //{
    //    public int ID { get; set; }
    //    public string Name { get; set; }
    //}



    //public class Ticketsubcategory
    //{
    //    public int ID { get; set; }
    //    public string Name { get; set; }
    //}

    public class ReconnectRequest
    {
        public string PhoneNo { get; set; }
        public Level Level { get; set; }
        public string Note { get; set; }
        public ReconnectionReason Reason { get; set; }
    }

    public enum ReconnectionReason
    {
        AmountPaid,
        VIPCustomer,
        Lost,
        Exception,
        Others,
    }

    public class ReconnectResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }
    }



    public class SuspendRequest
    {
        public string PhoneNo { get; set; }
        public Level Level { get; set; }
        public string Note { get; set; }
        public SuspentionReason Reason { get; set; }
    }

    public enum Level
    {
        Account,
        Subscription,
    }

    public enum SuspentionReason
    {
        BadDebtOnDebtReview,
        ArrearsAndCollections,
        DUNNING,
    }
    public class SuspendResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }
    }


    public class GetFullOutstandingAmountRequest
    {
        public string MSISDN { get; set; }
    }

    public class GetFullOutstandingAmountResponse
    {
        public decimal FullOutstandingAmount { get; set; }
        public decimal BilledAmount { get; set; }
        public decimal UnbilledAmounts { get; set; }
        public decimal OutOfBundleUsage { get; set; }
    }

    public class ExchangePricePlanRequest
    {
        public string PhoneNo { get; set; }
        public string PPLCode { get; set; }
        public bool IsVanity { get; set; }
        public int AdvancedPaymentAmount { get; set; }
        public int PricePlanDeposit { get; set; }
        public int PaymentMethod { get; set; }
        public string ReceiptNumber { get; set; }
    }

    public class MigrateResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }
    }

    public class MigrateRequest
    {
        public string PhoneNo { get; set; }
        public string PPLCode { get; set; }
    }

    public class CancelDowngradeRequest
    {
        public string TransactionNumber { get; set; }
    }

    public class CancelDowngradeResponse
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }
    }

    public class GetDowngradeDetailsRequest
    {
        public string MSISDN { get; set; }
    }

    public class GetDowngradeDetailsResponse
    {
        public string ID { get; set; }
        public int Status { get; set; }
        public string EffectiveDate { get; set; }
        public string PricePlanName { get; set; }
        public string PricePlanCode { get; set; }
    }

    public class ChangeAccountStatusRequest
    {
        public string MSISDN { get; set; }
        public Level Level { get; set; }
        public string Note { get; set; }
        public WarnReason Reason { get; set; }
    }



    public enum WarnReason
    {
        DUNNING,
        Others,
    }


    public class ChangeAccountStatusResponse
    {
        public string Message { get; set; }
        public string ErrorCode { get; set; }
    }

    public class GetSubscriptionDataRequest
    {
        public string MSISDN { get; set; }
    }
    public class GetSubscriptionDataResponse
    {
        public string PricePlanName { get; set; }
        public string PricePlanCode { get; set; }
        public decimal MonthlySubFees { get; set; }
        public decimal UsageSubFee { get; set; }
        public string SubscriptionStatus { get; set; }
        public decimal BilledDues { get; set; }
        public List<BundleDetails> BundleDetails { get; set; }
        public decimal AdvancePaymentBalance { get; set; }
        public int UnpaidBillsNo { get; set; }
        public string BillDueDate { get; set; }
        public string BillDueAction { get; set; }
        public string NextBillDate { get; set; }
        public string LastInvoiceDate { get; set; }
    }


    public class BundleDetails
    {
        public string Value { get; set; }
        public string Remaining { get; set; }
        public string Used { get; set; }
        public string Type { get; set; }
        public string Unit { get; set; }
        public string PlanValidity { get; set; }
    }

    public class SecondaryMigrateRequest
    {
        public string PhoneNo { get; set; }
        public string PPLCode { get; set; }
        public bool IsVanity { get; set; }
        public string AbshirOTP { get; set; }
        public decimal AdvancedPaymentAmount { get; set; }
        public decimal PricePlanDeposit { get; set; }
        public int PaymentMethod { get; set; }
        public string ReceiptNumber { get; set; }
    }

   
    public class CRMPendingInvoiceResponse
    {
        public string CustomerName { get; set; }

        public string MSISDN { get; set; }

       
        public decimal Amount { get; set; }

      
        public string Status { get; set; }

       
        public string DueDate { get; set; }

       
        public string SuspensionDate { get; set; }

        /// <summary>CRM sends <c>recieptNumber</c> (typo). Mapped to <see cref="ReceiptNumber"/> for use as <c>receiptNumber</c> in API responses.</summary>
        [JsonProperty("recieptNumber")]
        public string ReceiptNumber { get; set; }

       
        public string NumberType { get; set; }

        
        public string Email { get; set; }
    }

    public class CRMCheckUnpaidBillsResponse
    {
        public string CustomerName { get; set; }
        public bool HasUnpaidBills { get; set; }
        public decimal TotalUnpaidAmount { get; set; }
        public string Currency { get; set; }
        public int BillsCount { get; set; }
    }

}


