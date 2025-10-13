using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.Tygo.V1
{
    #region CheckEligibility Contracts
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class CheckEligibilityRequest
    {
        [DataMember]
        public string Name { get; set; }
        
        [DataMember]
        public string NationalityID { get; set; }
        
        [DataMember]
        public string IDNumber { get; set; }
        
        [DataMember]
        public string IDType { get; set; }
        
        [DataMember]
        public string CityId { get; set; }
    }

    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class CheckEligibilityResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { get; set; }
    }

    #endregion

    #region PlaceOrder Contracts
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class PlaceOrderRequest
    {
        [DataMember]
        public TygoNationality Nationality { get; set; }
        
        [DataMember]
        public TygoNumber Number { get; set; }
        
        [DataMember]
        public TygoCustomer Customer { get; set; }
        
        [DataMember]
        public int SimType { get; set; }
        
        [DataMember]
        public string PlanId { get; set; }
        
        [DataMember]
        public string Source { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class TygoNationality
    {
        [DataMember]
        public string Id { get; set; }
        
        [DataMember]
        public string IdType { get; set; }
        
        [DataMember]
        public bool Eligible { get; set; }
        
        [DataMember]
        public int CountryId { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class TygoNumber
    {
        [DataMember]
        public string ReservationId { get; set; }
        
        [DataMember]
        public string Identifier { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class TygoCustomer
    {
        [DataMember]
        public string Email { get; set; }
        
        [DataMember]
        public string ContactNumber { get; set; }
        
        [DataMember]
        public bool EmailVerified { get; set; }
        
        [DataMember]
        public bool ContactNumberVerified { get; set; }
        
        [DataMember]
        public string Name { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class PlaceOrderResponse : ReturnResponse
    {
        [DataMember]
        public string VirginOrderId { get; set; }
        
        [DataMember]
        public string VirginCheckoutId { get; set; }
        
        [DataMember]
        public string CurrentState { get; set; }
        
        [DataMember]
        public int SimTypeId { get; set; }
        
        [DataMember]
        public DateTime ExpiresAt { get; set; }
        
        [DataMember]
        public List<TygoFee> Fees { get; set; }
        
        [DataMember]
        public TygoOtp Otp { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class TygoFee
    {
        [DataMember]
        public int Id { get; set; }
        
        [DataMember]
        public string Name { get; set; }
        
        [DataMember]
        public string NameEn { get; set; }
        
        [DataMember]
        public decimal Value { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class TygoOtp
    {
        [DataMember]
        public string Id { get; set; }
        
        [DataMember]
        public string OtpFor { get; set; }
    }

    #endregion

    #region VerifyOrderOtp Contracts
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class VerifyOrderOtpRequest
    {
        [DataMember]
        public string Id { get; set; }
        
        [DataMember]
        public string Code { get; set; }
        
        [DataMember]
        public string Source { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class VerifyOrderOtpResponse : ReturnResponse
    {
        [DataMember]
        public string Message { get; set; }
    }

    #endregion

    #region ResendOrderOtp Contracts
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class ResendOrderOtpRequest
    {
        [DataMember]
        public string VirginOrderId { get; set; }
        
        [DataMember]
        public string ContactNumber { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class ResendOrderOtpResponse : ReturnResponse
    {
        [DataMember]
        public TygoOtp Otp { get; set; }
        
        [DataMember]
        public string Message { get; set; }
    }

    #endregion

    #region ConfirmOrderPayment Contracts
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class ConfirmOrderPaymentRequest
    {
        [DataMember]
        public string VirginOrderId { get; set; }
        
        [DataMember]
        public decimal Amount { get; set; }
        
        [DataMember]
        public string VirginCheckoutId { get; set; }
        
        [DataMember]
        public string TygoCheckoutId { get; set; }
        
        [DataMember]
        public string TygoTransactionId { get; set; }
        
        [DataMember]
        public bool PaymentStatus { get; set; }
        
        [DataMember]
        public DateTime Date { get; set; }
        
        [DataMember]
        public string TygoOrderId { get; set; }
        
        [DataMember]
        public string EntityType { get; set; }
        
        [DataMember]
        public string Source { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class ConfirmOrderPaymentResponse : ReturnResponse
    {
        [DataMember]
        public string VirginOrderId { get; set; }
        
        [DataMember]
        public string TygoOrderId { get; set; }
        
        [DataMember]
        public bool IsConfirm { get; set; }
    }

    #endregion

    #region CancelOrder Contracts
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class CancelOrderRequest
    {
        [DataMember]
        public string ProviderOrderId { get; set; }
        
        [DataMember]
        public string ReservedNumber { get; set; }
        
        [DataMember]
        public string IdCardNumber { get; set; }
        
        [DataMember]
        public string CardType { get; set; }
        
        [DataMember]
        public int ContractType { get; set; }
    }
    //Please update based on individual usage
    [Serializable]
    [DataContract]
    public class CancelOrderResponse : ReturnResponse
    {
        [DataMember]
        public string OrderId { get; set; }
        
        [DataMember]
        public string BookedNumber { get; set; }
        
        [DataMember]
        public string IdCardNumber { get; set; }
        
        [DataMember]
        public bool IsCancelled { get; set; }
        
        [DataMember]
        public string Message { get; set; }
    }

    #endregion

    #region Order Status Constants
    
    /// <summary>
    /// Order status constants for TygoOrders table
    /// </summary>
    public static class OrderStatus
    {
        public const int Pending = 1;
        public const int PaymentConfirmed = 2;
        public const int Activated = 3;
        public const int Cancelled = 4;
        public const int Failed = 5;
    }
    
    /// <summary>
    /// Activation status constants for TygoOrders table
    /// </summary>
    public static class ActivationStatus
    {
        public const int NotStarted = 0;
        public const int InProgress = 1;
        public const int Completed = 2;
        public const int Failed = 3;
    }
    
    /// <summary>
    /// SIM type constants
    /// </summary>
    public static class SimType
    {
        public const int ESIM = 1;
        public const int PhysicalSIM = 2;
    }
    
    #endregion

    #region Order Management Models
    
    /// <summary>
    /// Represents a Tygo order with all related information
    /// </summary>
    public class TygoOrderModel
    {
        public int ID { get; set; }
        public string VirginOrderId { get; set; }
        public string VirginCheckoutId { get; set; }
        public string TygoOrderId { get; set; }
        public string TygoCheckoutId { get; set; }
        public string TygoTransactionId { get; set; }
        public int RegID { get; set; }
        public int BookedNumberID { get; set; }
        public int? ServicePaymentID { get; set; }
        public int? ESimDetailsID { get; set; }
        public int? OtpID { get; set; }
        public int? UserSelectedPlanID { get; set; }
        public int OrderStatus { get; set; }
        public string PlanID { get; set; }
        public int SimTypeId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string FeesJson { get; set; }
        public decimal? TotalAmount { get; set; }
        public string PaymentEntityType { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string NafathTransactionId { get; set; }
        public int? ActivationStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    /// <summary>
    /// Represents order creation parameters
    /// </summary>
    public class CreateOrderRequest
    {
        public string VirginOrderId { get; set; }
        public string VirginCheckoutId { get; set; }
        public string TygoOrderId { get; set; }
        public int RegID { get; set; }
        public int BookedNumberID { get; set; }
        public int? ESimDetailsID { get; set; }
        public int? OtpID { get; set; }
        public int? UserSelectedPlanID { get; set; }
        public string PlanID { get; set; }
        public int SimTypeId { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string FeesJson { get; set; }
        public decimal? TotalAmount { get; set; }
    }
    
    /// <summary>
    /// Represents order update parameters
    /// </summary>
    public class UpdateOrderRequest
    {
        public string VirginOrderId { get; set; }
        public int? OrderStatus { get; set; }
        public int? ServicePaymentID { get; set; }
        public string TygoCheckoutId { get; set; }
        public string TygoTransactionId { get; set; }
        public string PaymentEntityType { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string NafathTransactionId { get; set; }
        public int? ActivationStatus { get; set; }
    }
    
    #endregion

    #region Fee Calculation Models
    
    /// <summary>
    /// Represents fee calculation parameters
    /// </summary>
    public class FeeCalculationRequest
    {
        public string PlanID { get; set; }
        public int ProductCode { get; set; }
        public decimal BasePrice { get; set; }
        public decimal VATPercentage { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal NumberFee { get; set; }
    }
    
    /// <summary>
    /// Represents calculated fees for an order
    /// </summary>
    public class CalculatedFees
    {
        public decimal NumberFee { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal PlanFee { get; set; }
        public decimal VATAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<FeeBreakdown> FeeBreakdowns { get; set; }
    }
    
    /// <summary>
    /// Represents individual fee breakdown
    /// </summary>
    public class FeeBreakdown
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public decimal Value { get; set; }
        public string FeeType { get; set; }
    }
    
    #endregion

    #region OTP Management Models
    
    /// <summary>
    /// Represents OTP creation parameters
    /// </summary>
    public class CreateOtpRequest
    {
        public string ContactNumber { get; set; }
        public string OrderId { get; set; }
        public int ExpiryMinutes { get; set; }
        public string OtpType { get; set; }
    }
    
    /// <summary>
    /// Represents OTP verification parameters
    /// </summary>
    public class VerifyOtpRequest
    {
        public string OtpId { get; set; }
        public string OtpCode { get; set; }
        public string ContactNumber { get; set; }
    }
    
    /// <summary>
    /// Represents OTP model
    /// </summary>
    public class OtpModel
    {
        public int Id { get; set; }
        public string OtpCode { get; set; }
        public string ContactNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }
        public int AttemptCount { get; set; }
        public string OrderId { get; set; }
    }
    
    #endregion

    #region Payment Models
    
    /// <summary>
    /// Represents payment confirmation parameters
    /// </summary>
    public class PaymentConfirmationRequest
    {
        public string VirginOrderId { get; set; }
        public decimal Amount { get; set; }
        public string VirginCheckoutId { get; set; }
        public string TygoCheckoutId { get; set; }
        public string TygoTransactionId { get; set; }
        public bool PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }
        public string TygoOrderId { get; set; }
        public string EntityType { get; set; }
    }
    
    /// <summary>
    /// Represents service payment model
    /// </summary>
    public class ServicePaymentModel
    {
        public int ID { get; set; }
        public string PaymentReference { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string EntityType { get; set; }
        public DateTime PaymentDate { get; set; }
        public bool PaymentStatus { get; set; }
        public string TransactionId { get; set; }
        public string CheckoutId { get; set; }
    }
    
    #endregion

    #region Validation Models
    
    /// <summary>
    /// Represents order validation result
    /// </summary>
    public class OrderValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> ValidationErrors { get; set; }
        public List<string> ValidationWarnings { get; set; }
    }
    
    /// <summary>
    /// Represents eligibility check parameters
    /// </summary>
    public class EligibilityCheckRequest
    {
        public string Name { get; set; }
        public string NationalityID { get; set; }
        public string IDNumber { get; set; }
        public string IDType { get; set; }
        public string CityId { get; set; }
    }
    
    #endregion
}
