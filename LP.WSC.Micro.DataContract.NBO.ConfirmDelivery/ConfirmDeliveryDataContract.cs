using System;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.NBO.ConfirmDelivery
{
    [Serializable]
    [DataContract]
    public class ConfirmDeliveryResponse : ReturnResponse
    {
        [DataMember]
        public string DeliveryBookingID { set; get; }
    }

    [Serializable]
    [DataContract]
    public class ConfirmdelivernowcancellationResponse : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class CancelDeliveryOnlinePaymentResponse : ReturnResponse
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
    public enum eCheckAndDeleteExpiredCreditCard
    {
        [EnumMember]
        Success = 0,
        [EnumMember]
        Failure = 1,
        [EnumMember]
        NotFound = 2,
        [EnumMember]
        CardValid = 3
    }

    [Serializable]
    [DataContract]
    public class SaveDeliveryInfoResponse : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class HBBDeliveryResponse : ReturnResponse
    {

        [DataMember]
        public int orderId { set; get; }

        [DataMember]
        public string status { get; set; }

        [DataMember]
        public string message { get; set; }

        [DataMember]
        public bool hasChanges { get; set; }
    }
}
