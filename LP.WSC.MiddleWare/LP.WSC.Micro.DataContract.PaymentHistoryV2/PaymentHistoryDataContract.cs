using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.PaymentHistoryV2
{
    [Serializable]
    [DataContract]
    public class PaymentTransactionHistory
    {
        [DataMember]
        public string PaymentTransactionName { get; set; }
        [DataMember]
        public string PaymentTransactionDate { get; set; }
        [DataMember]
        public double Total { get; set; }
        [DataMember]
        public List<PaymentTransactionDetail> PaymentTransactionDetails { get; set; }
        [DataMember]
        public List<PaymentTransactionBreakDown> PaymentTransactionBreakDowns { get; set; }
    }
    [Serializable]
    [DataContract]
    public class PaymentTransactionDetail
    {
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public long Value { get; set; }
    }
    [Serializable]
    [DataContract]
    public class PaymentTransactionBreakDown
    {
        [DataMember]
        public string PaymentMethod { get; set; }
        [DataMember]
        public double Amount { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetSpendingTransactions
    {
        [DataMember]
        public string SpendingEventDatetime { get; set; }
        [DataMember]
        public double Amount { get; set; }
        [DataMember]
        public string SpendingEventType { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetSpendingTransactionResponse : ReturnResponse
    {
        [DataMember]
        public List<GetSpendingTransactions> SpendingTransactions { set; get; }
        [DataMember]
        public double SpendingAvarage { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetPaymentTransactionsHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<PaymentTransactionHistory> PaymentTransactionsHistory { set; get; }
        [DataMember]
        public float SpendingAvarage { get; set; }
    }
    [Serializable]
    [DataContract]
    public class UserAccountHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> userAccountHistories { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PaymentTransactionsLogs : ReturnResponse
    {
        [DataMember]
        public List<PaymentTransactions> PaymentTransaction { set; get; }
        [DataMember]
        public double SpendingAverage { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PaymentTransactions
    {
        [DataMember]
        public string PaymentMethod { set; get; }
        [DataMember]
        public double Amount { set; get; }
        [DataMember]
        public double VAT { set { } get { return (ServiceType != Core.POPlanServices.ePaymentMethod.CreditTransfer.ToString() && Amount > 0) ? Amount * 0.05 : 0.00; } }
        [DataMember]
        public string Datetime { set; get; }
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public List<ServiceTypeDetails> ServiceTypeDetails { get; set; }
        [DataMember]
        public string TransactionGroupingKey { get; set; }
        [DataMember]
        public string CardNumber { get; set; }
        [DataMember]
        public string CardType { get; set; }


    }

    [Serializable]
    [DataContract]
    public class ServiceTypeDetails
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PDFResponse : ReturnResponse
    {

    }
}
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.PaymentHistoryV2
{
    [Serializable]
    [DataContract]
    public class PaymentTransactionHistory
    {
        [DataMember]
        public string PaymentTransactionName { get; set; }
        [DataMember]
        public string PaymentTransactionDate { get; set; }
        [DataMember]
        public double Total { get; set; }
        [DataMember]
        public List<PaymentTransactionDetail> PaymentTransactionDetails { get; set; }
        [DataMember]
        public List<PaymentTransactionBreakDown> PaymentTransactionBreakDowns { get; set; }
    }
    [Serializable]
    [DataContract]
    public class PaymentTransactionDetail
    {
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public long Value { get; set; }
    }
    [Serializable]
    [DataContract]
    public class PaymentTransactionBreakDown
    {
        [DataMember]
        public string PaymentMethod { get; set; }
        [DataMember]
        public double Amount { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetSpendingTransactions
    {
        [DataMember]
        public string SpendingEventDatetime { get; set; }
        [DataMember]
        public double Amount { get; set; }
        [DataMember]
        public string SpendingEventType { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetSpendingTransactionResponse : ReturnResponse
    {
        [DataMember]
        public List<GetSpendingTransactions> SpendingTransactions { set; get; }
        [DataMember]
        public double SpendingAvarage { get; set; }
    }
    [Serializable]
    [DataContract]
    public class GetPaymentTransactionsHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<PaymentTransactionHistory> PaymentTransactionsHistory { set; get; }
        [DataMember]
        public float SpendingAvarage { get; set; }
    }
    [Serializable]
    [DataContract]
    public class UserAccountHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> userAccountHistories { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PaymentTransactionsLogs : ReturnResponse
    {
        [DataMember]
        public List<PaymentTransactions> PaymentTransaction { set; get; }
        [DataMember]
        public double SpendingAverage { set; get; }
    }
    [Serializable]
    [DataContract]
    public class PaymentTransactions
    {
        [DataMember]
        public string PaymentMethod { set; get; }
        [DataMember]
        public double Amount { set; get; }
        [DataMember]
        public double VAT { set { } get { return (ServiceType != Core.POPlanServices.ePaymentMethod.CreditTransfer.ToString() && Amount > 0) ? Amount * 0.05 : 0.00; } }
        [DataMember]
        public string Datetime { set; get; }
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public List<ServiceTypeDetails> ServiceTypeDetails { get; set; }
        [DataMember]
        public availablePacks StandalonePack { get; set; }
        [DataMember]
        public string DestinatonNumber { set; get; }
        [DataMember]
        public string TransactionGroupingKey { get; set; }
        [DataMember]
        public string CardNumber { get; set; }
        [DataMember]
        public string CardType { get; set; }

        


    }

    [Serializable]
    [DataContract]
    public class ServiceTypeDetails
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }

    }

    [Serializable]
    [DataContract]
    public class PDFResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class availablePacks 
    {
        [DataMember]
        public string ID { set; get; }
        [DataMember]
        public string Code { set; get; }
        [DataMember]
        public int SubscriptionId { set; get; }
        [DataMember]
        public List<Services> Services { set; get; }
        [DataMember]
        public string Validity { set; get; }
        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public int packagestatus { set; get; }
        [DataMember]
        public bool PausedRenewal { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string PackageType { set; get; }
        [DataMember]
        public double ValidityInDays { set; get; }
        [DataMember]
        public string packCode { get; set; }
        [DataMember]
        public List<string> Countries { set; get; }
        [DataMember]
        public List<string> Zones { set; get; }

    }

    [Serializable]
    [DataContract]
    public class Services : ReturnResponse
    {

        [DataMember]
        public decimal Price { set; get; }
        [DataMember]
        public string Validity { set; get; }
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public decimal PriceVATExc { set; get; }
        [DataMember]
        public decimal VATPercentage { set; get; }
        [DataMember]
        public string ChargingType { set; get; }
        [DataMember]
        public string Name { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public decimal Value { set; get; }
        [DataMember]
        public string Unit { set; get; }
        [DataMember]
        public double Remaining { set; get; }
        [DataMember]
        public double Used { set; get; }
        [DataMember]
        public string RemainingUnit { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }
        [DataMember]
        public bool isBooster { set; get; }
        [DataMember]
        public int SubscriptionID { set; get; }
        [DataMember]
        public string ResetDate { set; get; }
        [DataMember]
        public string CountryCode { set; get; }
        [DataMember]
        public bool PausedRenewal { set; get; }
        [DataMember]
        public bool IsChangeBase { set; get; }
        [DataMember]
        public string NextRenewalDate { set; get; }
        [DataMember]
        public int Ordinal { set; get; }
        [DataMember]
        public double ValidityInDays { set; get; }
        [DataMember]
        public List<string> Countries { set; get; }
        [DataMember]
        public List<string> Zones { set; get; }

        [DataMember]
        public string TimeSegment { get; set; }
        [DataMember]
        public List<SocialChannels> SocialChannels { get; set; }
        [DataMember]
        public decimal? WalletTopupTriggerValue { get; set; }


        [DataMember]
        public bool IsVocherPlan { get; set; }



    }

    public class SocialChannels
    {
        public string Code { set; get; }
        public bool IsLimited { set; get; }
    }
}


