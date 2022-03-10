using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.WSC.DataContracts
{
    [Serializable]
    [DataContract]
    public class ReturnReasonResult : ReturnResponse
    {

        [DataMember]
        public List<ReturnReason> ReturnReasons { get; set; }

    }

    [Serializable]
    [DataContract]
    public class ReturnReason
    {
        [DataMember]
        public int ID { get; set; }

        [DataMember]
        public string ArabicDescription { set; get; }

        [DataMember]
        public string EnglishDescription { get; set; }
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
    public class AvailableNumbersResponse : ReturnResponse
    {
        //[DataMember]
        //public ResponseResult Response { get; set; }
        [DataMember]
        public List<AvailableNumbers> ListResult { set; get; }
        public AvailableNumbersResponse()
            : base()
        {
            ListResult = new List<AvailableNumbers>();
        }

    }
    [Serializable]
    [DataContract]
    public class SearchNumbersResponse : ReturnResponse
    {
        //[DataMember]
        //public ResponseResult Response { get; set; }
        [DataMember]
        public bool isNumberAvailable { set; get; }

        [DataMember]
        public string AvailableNumberVanity { set; get; }

        [DataMember]
        public string AvailableNumberPrice { set; get; }

        [DataMember]
        public List<AvailableNumbers> closetNumbers { set; get; }

        [DataMember]
        public string[] ExpectedSubscriptionType { set; get; }
        [DataMember]
        public string DeliveryFees { set; get; }

    }

    [Serializable]
    [DataContract]
    public class LooKUps
    {
        [DataMember]
        public string Value { set; get; }
        [DataMember]
        public string Text { set; get; }

    }

    [Serializable]
    [DataContract]
    public enum LookUpType
    {

        [EnumMember(Value = "salutation")]
        salutation = 1,
        [EnumMember(Value = "nationality")]
        nationality = 2,
        [EnumMember(Value = "IDType")]
        IDType = 3,
        [EnumMember(Value = "city")]
        city = 4,
        [EnumMember(Value = "Province")]
        Province = 5

    }

    [Serializable]
    [DataContract]
    public class LookUpObject
    {
        [DataMember]
        public string lookupType { set; get; }
        [DataMember]
        public List<LooKUps> lookup { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CitiesList 
    {
        public CitiesList() { Cities = new List<LooKUps>(); }
        [DataMember]
        public List<LooKUps> Cities { set; get; }      
    }

    [Serializable]
    [DataContract]
    public class CitiesByProvince 
    {
        [DataMember]
        public string ProvinceID { set; get; }
        [DataMember]
        public CitiesList Citieslist { set; get;}
    }
    [Serializable]
    [DataContract]
    public class CitiesResponce : ReturnResponse
    {
        [DataMember]
        public List<CitiesByProvince> Citieslist { set; get; }
    }


    [Serializable]
    [DataContract]
    public class LookUpsList
    {

        [DataMember]
        public List<LooKUps> City { set; get; }

        [DataMember]
        public List<LooKUps> Nationality { set; get; }

        [DataMember]
        public List<LooKUps> Salutation { set; get; }

        [DataMember]
        public List<LooKUps> IDType { set; get; }

        [DataMember]
        public List<LooKUps> Province { set; get; }
    }




    [Serializable]
    [DataContract]
    public class LookUpResponse : ReturnResponse
    {
        [DataMember]
        public List<LookUpObject> lookup { set; get; }
    }

    [Serializable]
    [DataContract]
    public enum ReservationType
    {
        [EnumMember]
        initial = 1,
        [EnumMember]
        extend = 2,
        [EnumMember]
        commit = 3,
        [EnumMember]
        cancel = 4,
        [EnumMember]
        autoCancel=5,
        [EnumMember]
         Return = 6,
        [EnumMember]
        CommitedWaitingPayment = 7,
        [EnumMember]
        Termination = 8,
        


    }

    [Serializable]
    [DataContract]
    public enum VanityLevel
    {
        [EnumMember(Value = "Free")]
        Free = 0,
        [EnumMember(Value = "Special")]
        Special = 1,
        [EnumMember(Value = "Silver")]
        Silver = 2,
        [EnumMember(Value = "ClassicSilver")]
        ClassicSilver = 3,
        [EnumMember(Value = "Gold")]
        Gold = 4,
        //[EnumMember(Value = "All")]
        All = -2,

    }

    [Serializable]
    [DataContract]
    public enum NumberOfDigits
    {
        [EnumMember]
          OneDigit = 1,
        [EnumMember]
          twoDigits = 2,
        [EnumMember]
         ThreeDigits = 3,
        [EnumMember]
        FourDigits = 4,
        [EnumMember]
         FiveDigits = 5

    }

    [Serializable]
    [DataContract]
    public enum Direction
    {
        [EnumMember]
        First = 1,
        [EnumMember]
        Middle = 2,
         [EnumMember]
        Last = 3,
         [EnumMember]
        Random = 4
    }

    [Serializable]
    [DataContract]
    public class VanityResult : ReturnResponse
    {
        [DataMember]
        public VanityLevel vanityLevel { set; get; }
    }

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        [DataMember]
        public bool result { set; get; }
    }
    [Serializable]
    [DataContract]
    public class stringResult : ReturnResponse
    {

        [DataMember]
        public string result { set; get; }

    }

    [Serializable]
    [DataContract]
    public class CommitResult : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CopyCustomersID
    {
        [DataMember]
        public string Content { get; set; }
    }
    

    [Serializable]
    [DataContract]
    public class ReservationInfo 
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string reservationCode { set; get; }
        [DataMember]
        public bool IsPaid { set; get; }
        [DataMember]
        public DateTime ReservationDate { set; get; }
        [DataMember]
        public DateTime ExpiryDate { set; get; }
        [DataMember]
        public string Price{ set; get; }

        [DataMember]
        public string Description { set; get; }

        [DataMember]
        public string Discount { set; get; }

        [DataMember]
        public string CommitmentPeriod { set; get; }

        [DataMember]
        public string CRMDiscountPlanID { set; get; }
        [DataMember]
        public string VanitLevel { set; get; }

        [DataMember]
        public string ExpectedSubscriptionType { set; get; }

        [DataMember]
        public List<AvailableSubscription> AvailableSubscription { set; get; }
    }
     [Serializable]
    [DataContract]
    public class AvailableSubscription
    {
         [DataMember]
         public string SubscriptionType { set; get; }
         [DataMember]
         public string CRMDiscountPlan { set; get; }

     }
    

    public enum idType { 
    [EnumMember]
     SaudiNationalID=5,
    [EnumMember]
    Iqama = 6,
    [EnumMember]
    VisitVisa = 9,
    [EnumMember]
    GCCID = 10,
    [EnumMember]
    GCCPassport  = 11,
    
    }

    [Serializable]
    [DataContract]
    public enum RedemptionChannel
    {
        [EnumMember]
        Activation = 1,
        [EnumMember]
        NumberChange = 2,
        [EnumMember]
        NumberChangeSelfService = 3,
     

      
    }

    [Serializable]
    [DataContract]
    public class ReservationInfoResponse : ReturnResponse
    {
        [DataMember]
        public List<ReservationInfo> ListResult { set; get; }


    }

    [Serializable]
    [DataContract]
    public class ReservationByBookingCode : ReturnResponse
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string reservationCode { set; get; }
        [DataMember]
        public bool IsPaid { set; get; }
        [DataMember]
        public DateTime ReservationDate { set; get; }
        [DataMember]
        public DateTime ExpiryDate { set; get; }
        [DataMember]
        public string Price { set; get; }

        [DataMember]
        public string Description { set; get; }

        [DataMember]
        public string Discount { set; get; }

        [DataMember]
        public string CommitmentPeriod { set; get; }

        [DataMember]
        public string CRMDiscountPlanID { set; get; }
        [DataMember]
        public string VanitLevel { set; get; }
        [DataMember]
        public string idNumber { set; get; }
        [DataMember]
        public string idType { set; get; }

        [DataMember]
        public string ExpectedSubscriptionType { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ReservationByBookedNumberID : ReturnResponse
    {
        [DataMember]
        public int UserBookedNumberId { get; set; }
        [DataMember]
        public string BookedNumber { get; set; }
        [DataMember]
        public Nullable<int> Salutation { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string IDNumber { get; set; }
        [DataMember]
        public Nullable<int> IDType { get; set; }
        [DataMember]
        public string CurrentMSISDN { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Aaddress { get; set; }
        [DataMember]
        public Nullable<int> City { get; set; }
        [DataMember]
        public Nullable<int> ReservationStatus { get; set; }
        [DataMember]
        public Nullable<System.DateTime> ReservationTime { get; set; }
        [DataMember]
        public Nullable<int> BookingStatus { get; set; }
        [DataMember]
        public string NumberBookingCode { get; set; }
        [DataMember]
        public Nullable<int> VanityLevelId { get; set; }
        [DataMember]
        public Nullable<System.DateTime> BookingExpiryDate { get; set; }
        [DataMember]
        public string Language { get; set; }
        [DataMember]
        public Nullable<System.DateTime> ExtendReservationTime { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CommitReservationTime { get; set; }
        [DataMember]
        public Nullable<int> Nationality { get; set; }
        [DataMember]
        public Nullable<int> Province { get; set; }
        [DataMember]
        public string UserIP { get; set; }
        [DataMember]
        public Nullable<int> PaymentTransactionId { get; set; }
        [DataMember]
        public Nullable<System.DateTime> CancelReservationTime { get; set; }
        [DataMember]
        public Nullable<System.DateTime> RedemptionTime { get; set; }
        [DataMember]
        public string CancellationUser { get; set; }
        [DataMember]
        public string CancellationReason { get; set; }
        [DataMember]
        public string RedeemBy { get; set; }
        [DataMember]
        public Nullable<int> RedemptionChannel { get; set; }
        [DataMember]
        public Nullable<System.DateTime> TerminationTime { get; set; }
        [DataMember]
        public string ExpectedSubscriptionType { get; set; }

    }

    [Serializable]
    [DataContract]
    public class ReservationResponse : ReturnResponse
    {
        [DataMember]
       public ReservationInfo result { set; get; } 


    }

    [Serializable]
    [DataContract]
    public class WorkFlowTransactions 
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public int BookedNumberId { get; set; }
        [DataMember]
        public bool IsSent { get; set; }


    }

    [Serializable]
    [DataContract]
    public class WorkFlowTransactionsResponse:ReturnResponse
    {
        [DataMember]
        public List<WorkFlowTransactions> result { get; set; }
    }

}
