using LP.WSC.Core.General;
using System;
using System.Runtime.Serialization;

namespace LP.WSC.Micro.DataContact.NBO.ReserveNumbersWithoutCheck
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
        [DataMember]
        public string MSISDN { set; get; }
    }

}
