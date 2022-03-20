using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PaymentCallback
{
    public class DataContract
    {

    }
    [DataContract]
    public enum ePaymentStatus
    {
        [EnumMember]
        COMPLETED = 1,
        [EnumMember]
        DECLINED = 2,
    }
    [DataContract]
    public enum eServiceTypes
    {
        [EnumMember]
        NUMBER_BOOKING = 1,
        [EnumMember]
        OneTimeRecharge = 2,
        [EnumMember]
        RECURRENT_TOP_UP = 3,
        [EnumMember]
        THRESHOLD_TOPUP = 4,
        [EnumMember]
        subscribBilling = 5,
        [EnumMember]
        PAY_BILL = 6,
        [EnumMember]
        INCREASE_CREDIT_LIMIT = 7,
        [EnumMember]
        REGISTER_CREDIT_CARD = 8,
        [EnumMember]
        EXCHANGE_PRICE_PLAN = 9,
        [EnumMember]
        TOPUP = 10,
    }
}