using System;
using System.Runtime.Serialization;

namespace LP.WSC.Core.CASIntegration
{
    /// <summary>
    /// CAS Activation Request DTO matching the CAS REST API structure
    /// </summary>
    [Serializable]
    [DataContract]
    public class CasActivationRequest
    {
        [DataMember]
        public string AbsherToken { get; set; }

        [DataMember]
        public string Address { get; set; }

        [DataMember]
        public decimal AdvancedPaymentAmount { get; set; }

        [DataMember]
        public string Brand { get; set; }

        [DataMember]
        public int CityID { get; set; }

        [DataMember]
        public string CountryCode { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string IAMToken { get; set; }

        [DataMember]
        public string IDNumber { get; set; }

        [DataMember]
        public string IDTypeCode { get; set; }

        [DataMember]
        public string IMSI { get; set; }

        [DataMember]
        public bool IsDefaultSubscription { get; set; }

        [DataMember]
        public bool IsESIMActivation { get; set; }

        [DataMember]
        public string KitID { get; set; }

        [DataMember]
        public string Language { get; set; }

        [DataMember]
        public string MSISDN { get; set; }

        [DataMember]
        public int PaymentMethod { get; set; }

        [DataMember]
        public decimal PricePlanDeposit { get; set; }

        [DataMember]
        public string Process { get; set; }

        [DataMember]
        public int[] PromotionIds { get; set; }

        [DataMember]
        public string RatePlan { get; set; }

        [DataMember]
        public string ReceiptNumber { get; set; }

        [DataMember]
        public string cRMAccountID { get; set; }

        [DataMember]
        public string cRMContactID { get; set; }

        [DataMember]
        public string deviceId { get; set; }

        [DataMember]
        public string scProductCode { get; set; }

        [DataMember]
        public decimal simPrice { get; set; }

        [DataMember]
        public string ReferenceNo { get; set; }

        [DataMember]
        public bool IsFamilyMember { get; set; }

        [DataMember]
        public CasSavedPlan SavedPlan { get; set; }

        /// <summary>
        /// Nobill Customer No (nobillcontactid) from CRM ReadCustomer response - used for family activation
        /// </summary>
        [DataMember]
        public string ParentNobillCustomerNo { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CasSavedPlan
    {
        [DataMember]
        public CasSavedPlanPlan Plan { get; set; }

        [DataMember]
        public int ProductCode { get; set; }

        [DataMember]
        public int PaymentTransactionId { get; set; }

        [DataMember]
        public decimal AdvancePayment { get; set; }

        [DataMember]
        public CasExtrasSummary ExtrasSummary { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CasSavedPlanPlan
    {
        [DataMember]
        public string Ids { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CasExtrasSummary
    {
        [DataMember]
        public decimal TotalCost { get; set; }

        [DataMember]
        public decimal CostVATex { get; set; }
    }

    /// <summary>
    /// CAS Activation Response DTO matching the CAS REST API response structure
    /// </summary>
    [Serializable]
    [DataContract]
    public class CasActivationResponse
    {
        [DataMember]
        public string imsi { get; set; }

        [DataMember]
        public bool? isSuccess { get; set; }

        [DataMember]
        public string msisdn { get; set; }

        [DataMember]
        public int? responseCode { get; set; }  // Make nullable to handle null from CAS API

        [DataMember]
        public string responseMessage { get; set; }

        [DataMember]
        public string smdpUrl { get; set; }
    }

    /// <summary>
    /// CAS Check Eligibility Response DTO matching the CAS REST API response structure
    /// </summary>
    [Serializable]
    [DataContract]
    public class CASCheckEligibilityResponse
    {
        [DataMember]
        public bool isEligible { get; set; }

        [DataMember]
        public bool? isSuccess { get; set; }

        [DataMember]
        public string responseCode { get; set; }

        [DataMember]
        public string responseMessage { get; set; }
    }

    /// <summary>
    /// CAS RetrieveEsimQR Success Response DTO matching the CAS REST API response structure
    /// </summary>
    [Serializable]
    [DataContract]
    public class RetrieveEsimQRResponse
    {
        [DataMember]
        public bool success { get; set; }

        [DataMember]
        public string smdb { get; set; }
    }

    /// <summary>
    /// CAS RetrieveEsimQR Error Response DTO matching the CAS REST API error response structure
    /// </summary>
    [Serializable]
    [DataContract]
    public class RetrieveEsimQRErrorResponse
    {
        [DataMember]
        public string status { get; set; }

        [DataMember]
        public string message { get; set; }

        [DataMember]
        public string[] errors { get; set; }
    }
}

