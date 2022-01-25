using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;


namespace LP.WSC.Micro.DataContact.RechargeAccountBalance
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }

    [Serializable]
    [DataContract]
    public class spendingResponse : ReturnResponse
    {
        [DataMember]
        public decimal Currentspendlimit { set; get; }
        [DataMember]
        public decimal Currentspending { set; get; }
        [DataMember]
        public decimal Minspendlimit { set; get; }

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
    public enum Services
    {
        BookingNumber = 1,
        OneTimeRecharge = 2,
        RecurrentRecharge = 3,
        ThresholdRecharge = 4,
        subscribBilling = 5,
        PayPostPaidBill = 6,
        IncreaseCreditLimit = 7,
        VerifyCC = 8,
        ExchangePP = 9,
        TopUpForSubAccount = 10

    }

    public enum RechargService
    {

        Amount_From_Card = 1,
        Automatic_Recharge_From_Card = 2,
        PlanAmount_Recharge_From_Card = 3,
        Amount_Of_Discount = 4,

        Auto_Refill = 5,
        Plan_Price_Auto_Refill = 6,
        Quick_Refill = 7,
        OneTime_Refill = 8,
        Debit_OneTime_Refill = 9

    }


    [DataContract]
    [Serializable]
    public class PaymentOneTimeResults : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }

    [DataContract]
    [Serializable]
    public class OnlineOneOffConfirmationResponse : ReturnResponse
    {
        [DataMember]
        public double RechargeAmount { set; get; }

        [DataMember]
        public double RechargeAmountWithVat { get; set; }

        [DataMember]
        public double Balance { get; set; }
    }


    [DataContract]
    [Serializable]
    public class OnlineOneOffApplePayResponse : ReturnResponse
    {
        [DataMember]
        public double RechargeAmount { set; get; }

        [DataMember]
        public double RechargeAmountWithVat { get; set; }

        [DataMember]
        public double Balance { get; set; }
    }


    [Serializable]
    [DataContract]
    public class RechargeUsingDebitCardWebResponse : ReturnResponse
    {
        [DataMember]
        public string HTML { set; get; }

        [DataMember]
        public string OrderID { get; set; }

        [DataMember]
        public string Status { get; set; }
    }

}
