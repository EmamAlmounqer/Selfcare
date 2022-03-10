using System;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.NBO.CommitReservation
{
    [Serializable]
    [DataContract]
    public class CommitResult : ReturnResponse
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
}