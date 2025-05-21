using LP.WSC.Core;
using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.QuickTopUp
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
    }



    public enum PromotionPluginCode
    {
        manual_recharge = 1,
        auto_topup = 2,

    }
    [Serializable]
    [DataContract]
    public class LRechargeData
    {
        [DataMember]
        public RechargeData[] RechargesData { set; get; }
    }

    [Serializable]
    [DataContract]
    public class RechargeData
    {
        [DataMember]
        public decimal Amount { set; get; }

        [DataMember]
        public string Number { set; get; }
    }


    [Serializable]
    [DataContract]
    public class BalanceData
    {
        [DataMember]
        public decimal balance { set; get; }

        [DataMember]
        public decimal rechargeAmount { set; get; }

        [DataMember]
        public decimal rechargeAmountWithVAT { set; get; }

        [DataMember]
        public string number { set; get; }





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
        public List<OnlineOneOffConfirmation> ConfirmationList { set; get; }
    }

    [DataContract]
    [Serializable]
    public class OnlineOneOffConfirmation
    {
        [DataMember]
        public string Number { set; get; }
        [DataMember]
        public decimal RechargeAmount { set; get; }

        [DataMember]
        public decimal RechargeAmountWithVat { get; set; }

        [DataMember]
        public decimal Balance { get; set; }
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

    [DataContract]
    [Serializable]
    public class SummaryResponse : ReturnResponse
    {
        [DataMember]
        public List<NumberList> NumberList { set; get; }

        [DataMember]
        public double VatPercentage { get; set; }

        [DataMember]
        public double WithoutVatAmount { get; set; }

        [DataMember]
        public double VatAmount { get; set; }

        [DataMember]
        public double TotalAmount { get; set; }
    }


    [DataContract]
    [Serializable]
    public class NumberList
    {
        [DataMember]
        public string number { set; get; }

        [DataMember]
        public double amount { get; set; }

        [DataMember]
        public double cashback { get; set; }
    }
    [DataContract]
    [Serializable]
    public class DebitPaymentOneTimeResults : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }

    [DataContract]
    [Serializable]
    public class NumberElgibilityResponse : ReturnResponse
    {

        [DataMember]
        public bool IsEligible { get; set; }

        [DataMember]
        public double MaximumRechargeAmount { get; set; }
    }

    public enum RechargServiceStatus
    {
        Initial = 1,
        Waitingpaymentconfirmation = 2,
        Confirmcharged = 3,
        Failed = 4,
        PaidNotCharged = 5,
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
    public enum PromotionPluginCode
    {
        manual_recharge = 1,
        auto_topup = 2,

}
}
