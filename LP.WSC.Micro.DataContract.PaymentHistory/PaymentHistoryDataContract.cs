using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.PaymentHistory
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
        public float SpendingAvarage { get; set; }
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
    }
    [Serializable]
    [DataContract]
    public class PaymentTransactions
    {
        [DataMember]
        public string PaymentMethod { set; get; }
        [DataMember]
        public string Amount { set; get; }
        [DataMember]
        public string Datetime { set; get; }
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public string ServiceTypeDetails { get; set; }
        [DataMember]
        public string TransactionGroupingKey { get; set; }
    }

    

}
