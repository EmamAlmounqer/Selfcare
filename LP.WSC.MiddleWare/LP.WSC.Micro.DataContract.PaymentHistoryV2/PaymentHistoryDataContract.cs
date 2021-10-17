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
        public CreditTransferDetails CreditTransferDetails { get; set; }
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
        [DataMember]
        public string PackName { get; set; }
        [DataMember]
        public string PackCode { get; set; }
    }

    [Serializable]
    [DataContract]
    public class CreditTransferDetails
    {
        [DataMember]
        public string TransferToMSISDN { get; set; }
        [DataMember]
        public string TransferFomMSISDN { get; set; }
        
    }
    

    [Serializable]
    [DataContract]
    public class PDFResponse : ReturnResponse
    {

    }
}
