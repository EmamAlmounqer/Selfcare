using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.ChangeNumber
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class IsCustomerAllowedToChangeNumberResponse : ReturnResponse
    {
        [DataMember]
        public bool IsCustomerAllowedToChangeNumber { set; get; }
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
    public class Signature
    {
        [DataMember]
        public string ContentBase64 { set; get; }
    }

    public enum RechargService
    {
        Amount_From_Card = 1,
        Automatic_Recharge_From_Card = 2,
        PlanAmount_Recharge_From_Card = 3,
        Amount_Of_Discount = 4
    }

    [Serializable]
    [DataContract]
    public class ChangeNumberOnlinePaymentResponse : ReturnResponse
    {
        [DataMember]
        public string HTML_ANSWER { set; get; }
        [DataMember]
        public string OrderID { set; get; }
        [DataMember]
        public string Status { set; get; }
    }
}
