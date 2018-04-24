using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.NBO.ReserveNumbers
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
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
}