using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.Family.DataContract.PaymentManagement
{
    [Serializable]
    [DataContract]
    public class RetryPaymentResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class SubmitFamilyTransactionOnlinePaymentResult : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }

        [DataMember]
        public List<PaymentMethod> PaymentMethod { set; get; }

        [DataMember]
        public PayLoad PayLoad { set; get; }


    }
    [Serializable]
    [DataContract]
    public class PaymentTransactionResult : ReturnResponse
    {


    }
    [Serializable]
    [DataContract]
    public class PaymentTransactionByOrderIDResult : ReturnResponse
    {
        [DataMember]
        public int PaymentStatus { set; get; }
        [DataMember]
        public string PaymentStatusDec { set; get; }

    }
    [Serializable]
    [DataContract]
    public class PaymentTransaction
    {
        [DataMember]
        public int ServiceType { set; get; }
        [DataMember]
        public string DateTime { set; get; }
    }

    [DataContract]
    [Serializable]
    public class ConfirmOnlinePaymentTransactionResult : ReturnResponse
    {

    }

    [DataContract]
    [Serializable]
    public class SubmitFamilyTransOnlinePaymentResponse : ReturnResponse
    {

    }

    

    [Serializable]
    public enum eTransactionType
    {
        [EnumMember]
        Booster = 1,
        [EnumMember]
        Roaming = 2,
        [EnumMember]
        ResumePlan = 3,
        [EnumMember]
        RetryRenewal = 4
    }


    [Serializable]
    [DataContract]
    public class PaymentMethod
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public double Amount { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PayLoad
    {
        [DataMember]
        public double Amount { set; get; }
    }




}
