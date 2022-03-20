using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContact.RegisterCCWVerify
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }
    [DataContract]
    [Serializable]
    public class RegisterCreditCardWithVerificationResults : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }

        [DataMember]
        public string PAYPAL_REDIRECT_URL { get; set; }

        [DataMember]
        public string Note { get; set; }
    }

    [DataContract]
    [Serializable]
    public class PayForEsimResponse : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }

        [DataMember]
        public string PAYPAL_REDIRECT_URL { get; set; }

        [DataMember]
        public string Note { get; set; }
    }

    [DataContract]
    [Serializable]
    public class ConfirmRegisterCreditCardWithVerificationResult : ReturnResponse
    {
        [DataMember]
        public string Note { get; set; }
        [DataMember]
        public bool result { set; get; }
    }

    [DataContract]
    [Serializable]
    public class CreditCardInfo : ReturnResponse
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string ALIAS { set; get; }
        [DataMember]
        public string CARDNO { set; get; }
        [DataMember]
        public string CardType { set; get; }
        [DataMember]
        public string HolderName { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public bool SupportRecurringPayment { set; get; }
    }


    [DataContract]
    [Serializable]
    public class CheckCCEligibilityResult : ReturnResponse
    {
        [DataMember]
        public bool IsEligibile { set; get; }
        [DataMember]
        public bool SupportRecurringPayment { set; get; }
    }



    public enum PromotionType
    {
        [EnumMember]
        DiscountEquation = 1,
        [EnumMember]
        FreePlan = 2,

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
        RefererCode = 4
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
    public class PaymentMethodsResponse : ReturnResponse
    {
        [DataMember]
        public List<PaymentMethod> PaymentMethods { set; get; }

    }

    [Serializable]
    [DataContract]
    public class PaymentMethod
    {
        [DataMember]
        public int Id  { set; get; }
        [DataMember]
        public string CARDNO { set; get; }
        [DataMember]
        public string HolderName { set; get; }
        [DataMember]
        public string CardType { set; get; }
        [DataMember]
        public string info { set; get; }
        [DataMember]
        public string method { set; get; }
        [DataMember]
        public bool IsDefaultForNonRecurring { set; get; }
        [DataMember]
        public bool IsDefultforRecurringPayment { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public bool SupportRecurringPayment { set; get; }
    }

    public enum RechargServiceStatus
    {
        Initial = 1,
        Waitingpaymentconfirmation = 2,
        Confirmcharged = 3,
        Failed = 4,
        PaidNotCharged = 5,
    }

    [Serializable]
    [DataContract]
    public enum eDelivery
    {
        [EnumMember]
        DeliveryRequested = 1,
        [EnumMember]
        DeliveryInProgress = 2,
        [EnumMember]
        SIMDelivered = 3,
        [EnumMember]
        NoDelivery = 4,
    }
}
