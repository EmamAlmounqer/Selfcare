using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContract.NBO.GetBookedNumbers
{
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
        public string Email { set; get; }
        [DataMember]
        public string productcategory { set; get; }
        [DataMember]
        public string productCode { set; get; }

    }


    [Serializable]
    [DataContract]
    public class BookedNumberV3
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
        public string Email { set; get; }
        [DataMember]
        public string productcategory { set; get; }
        [DataMember]
        public string productCode { set; get; }
        [DataMember]
        public bool IsMNP { set; get; }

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
    public class BookedNumberOldV2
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
        public string Email { set; get; }
        [DataMember]
        public string productcategory { set; get; }
        [DataMember]
        public string productCode { set; get; }
    }

    [Serializable]
    [DataContract]
    public class BookedNumberOldV3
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
        public string Email { set; get; }
        [DataMember]
        public string productcategory { set; get; }
        [DataMember]
        public string productCode { set; get; }
        [DataMember]
        public bool IsMNP { set; get; }
    }

    [Serializable]
    [DataContract]
    public class GetSubscriptionDataResponse
    {
        [DataMember]
        public int SubscriptionStatus { set; get; }
        [DataMember]
        public int NumberStatus { set; get; }
        [DataMember]
        public int SubscriptionStatusChangeDays { get; set; }
      
    }
    
    [Serializable]
    [DataContract]
    public class GetRandomNumberDetailsResponse : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOld> ListResult { set; get; }
        public GetRandomNumberDetailsResponse()
            : base()
        {
            ListResult = new List<BookedNumberOld>();
        }
    }
    [Serializable]
    [DataContract]
    public class GetRandomNumberDetailsResponseV2 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOldV2> ListResult { set; get; }
        public GetRandomNumberDetailsResponseV2()
            : base()
        {
            ListResult = new List<BookedNumberOldV2>();
        }
    }

    [Serializable]
    [DataContract]
    public class GetRandomNumberDetailsResponseV3 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOldV3> ListResult { set; get; }
        public GetRandomNumberDetailsResponseV3()
            : base()
        {
            ListResult = new List<BookedNumberOldV3>();
        }
    }

    [Serializable]
    [DataContract]
    public class GetMyNumbersResponse : ReturnResponse
    {
        [DataMember]
        public List<BookedNumber> ListResult { set; get; }
        public GetMyNumbersResponse()
            : base()
        {
            ListResult = new List<BookedNumber>();
        }
    }
    [Serializable]
    [DataContract]
    public class GetMyNumbersResponseV3 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberV3> ListResult { set; get; }
        public GetMyNumbersResponseV3()
            : base()
        {
            ListResult = new List<BookedNumberV3>();
        }
    }
    //[Serializable]
    //[DataContract]
    //public class GetMyNumbersResponse : ReturnResponse
    //{
    //    [DataMember]
    //    public List<BookedNumber> ListResult { set; get; }
    //    public GetMyNumbersResponse()
    //        : base()
    //    {
    //        ListResult = new List<BookedNumber>();
    //    }
    //}

    [Serializable]
    [DataContract]
    public class CommitedBookingNumbersResponse : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOld> ListResult { set; get; }
        public CommitedBookingNumbersResponse()
            : base()
        {
            ListResult = new List<BookedNumberOld>();
        }
    }
    [Serializable]
    [DataContract]
    public class CommitedBookingNumbersResponseV2 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOldV2> ListResult { set; get; }
        public CommitedBookingNumbersResponseV2()
            : base()
        {
            ListResult = new List<BookedNumberOldV2>();
        }
    }

    [Serializable]
    [DataContract]
    public class CommitedBookingNumbersResponseV3 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOldV3> ListResult { set; get; }
        public CommitedBookingNumbersResponseV3()
            : base()
        {
            ListResult = new List<BookedNumberOldV3>();
        }
    }

    [Serializable]
    [DataContract]
    public class IsUserCommitedBookingNumbers : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class InitialBookingNumbersResponse : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOld> ListResult { set; get; }
        public InitialBookingNumbersResponse()
            : base()
        {
            ListResult = new List<BookedNumberOld>();
        }
    }

    [Serializable]
    [DataContract]
    public class InitialBookingNumbersResponseV2 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOldV2> ListResult { set; get; }
        public InitialBookingNumbersResponseV2()
            : base()
        {
            ListResult = new List<BookedNumberOldV2>();
        }
    }
    [Serializable]
    [DataContract]
    public class InitialBookingNumbersResponseV3 : ReturnResponse
    {
        [DataMember]
        public List<BookedNumberOldV3> ListResult { set; get; }
        public InitialBookingNumbersResponseV3()
            : base()
        {
            ListResult = new List<BookedNumberOldV3>();
        }
    }
    [Serializable]
    [DataContract]
    public enum eProcessType
    {
        [EnumMember]
        Regular = 1,
        [EnumMember]
        Family = 2,

    }
}
