using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using System.Runtime.Serialization;
namespace LP.WSC.Micro.Family.DataContract
{

    [Serializable]
    [DataContract]
    public enum MonitoredProcesses
    {
        [EnumMember]
        resetPassword = 1,
        [EnumMember]
        changePassword = 2,
        [EnumMember]
        login = 3
    }

    public class booleanResult : ReturnResponse
    {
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
    public class ReservationResponse : ReturnResponse
    {
        [DataMember]
        public string bookingCode { set; get; }
        [DataMember]
        public string ReservationDate { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ReservationRandomNumberResponse : ReturnResponse
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string bookingCode { set; get; }
        [DataMember]
        public string ReservationDate { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ReservationRandomResponse : ReturnResponse
    {
        public ReservationRandomResponse()
        {
            ListResult = new BookedNumber();
        }
        [DataMember]
        public BookedNumber ListResult { set; get; }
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
        [DataMember]
        public string ProductCode { set; get; }

    }


    [Serializable]
    [DataContract]
    public class ReservationRandomDetailsResponse : ReturnResponse
    {
        [DataMember]
        public BookedNumber RandomNumberDetails { set; get; }
        public ReservationRandomDetailsResponse()
            : base()
        {
            RandomNumberDetails = new BookedNumber();
        }

    }

    [Serializable]
    [DataContract]
    public class CommitResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class FamilyChangeEmailResponse : ReturnResponse
    {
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
    public enum FamilydProcesses
    {
        [EnumMember]
        FamilySameEmail = 1,
        [EnumMember]
        FamilyNewEmail = 2,
        [EnumMember]
        IOT = 3
    }



    [Serializable]
    [DataContract]
    public class IOTDvice : ReturnResponse
    {
        [DataMember]
        public int Count { set; get; }
        [DataMember]
        public double Price { set; get; }
    }


    [Serializable]
    [DataContract]
    public class AgeRanges
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string Value { set; get; }

        [DataMember]
        public bool IsPreselected { set; get; }

        
    }

    [Serializable]
    [DataContract]
    public class AgeRangesResponse : ReturnResponse
    {
        [DataMember]
        public List<AgeRanges> AgeRanges { set; get; }
    }
}




