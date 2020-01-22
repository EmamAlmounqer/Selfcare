using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.Extras;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.ExternalApisV2
{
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
		public int NumberOfUses { get; set; }

		[DataMember]
		public DateTime ExpiryDate { get; set; }

		[DataMember]
		public int StatusID { get; set; }

		[DataMember]
		public string StatusText { get { return Enum.GetName(typeof(PromoStausEnum), (PromoStausEnum)StatusID); } }

		[DataMember]
		public string PluginCode { get; set; }

		[DataMember]
		public int PluginID { get; set; }
	}

	[Serializable]
	[DataContract]
	public class booleanResult : ReturnResponse
	{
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
}