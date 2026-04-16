using LP.WSC.Core;
using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace LP.WSC.Micro.DataContract.TerminatedCustomersBillPaymnet
{

    [Serializable]
    [DataContract]
    public class UnpaidBillsResponse : ReturnResponse
    {
        [DataMember(Name = "success")]
        public bool Success { get; set; }
        [DataMember(Name = "hasUnpaidBills")]
        public bool HasUnpaidBills { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TerminatedPaymentRequest
    {
        [DataMember(Name = "civilId")]
        public string CivilId { get; set; }

        [DataMember(Name = "payments")]
        public List<PaymentModel> Payments { get; set; }

        [DataMember(Name = "paymentMethod")]
        public PaymentMethodRequest PaymentMethod { get; set; }

        [DataMember(Name = "totalAmount")]
        public decimal TotalAmount { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PaymentMethodRequest
    {
        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "cardToken")]
        public string CardToken { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PaymentModel
    {
        [DataMember(Name = "msisdn")]
        public string Msisdn { get; set; }

        [DataMember(Name = "receiptNumber")]
        public string ReceiptNumber { get; set; }

        [DataMember(Name = "amount")]
        public decimal Amount { get; set; }
    }


    [Serializable]
    [DataContract]
    public class PaidBillItem
    {
        [DataMember(Name = "msisdn")]
        public string Msisdn { get; set; }

        [DataMember(Name = "receiptNumber")]
        public string ReceiptNumber { get; set; }

        [DataMember(Name = "amount")]
        public decimal Amount { get; set; }

        [DataMember(Name = "paymentStatus")]
        public string PaymentStatus { get; set; }
    }

    
    [Serializable]
    [DataContract]
    public class TerminatedPaymentResponse
    {
        [DataMember(Name = "transactionId")]
        public string TransactionId { get; set; }

        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "paidBills")]
        public List<PaidBillItem> PaidBills { get; set; }

        [DataMember(Name = "totalPaid")]
        public decimal TotalPaid { get; set; }

        [DataMember(Name = "paymentDate")]
        public string PaymentDate { get; set; }
    }

    /// <summary>
    /// One line returned by GET secure-links/{id}: bill amount, status, receipt, number type, pay range (min/max), and status date (former due date from CRM).
    /// </summary>
    [Serializable]
    [DataContract]
    public class SecureLinkBillPaymentItem
    {
        [DataMember(Name = "msisdn")]
        public string Msisdn { get; set; }

        [DataMember(Name = "amount")]
        public decimal Amount { get; set; }

        [DataMember(Name = "status")]
        public string Status { get; set; }

        [DataMember(Name = "receiptNumber")]
        public string ReceiptNumber { get; set; }

        [DataMember(Name = "numberType")]
        public string NumberType { get; set; }

        [DataMember(Name = "minAmount")]
        public decimal MinAmount { get; set; }

        [DataMember(Name = "maxAmount")]
        public decimal MaxAmount { get; set; }

        [DataMember(Name = "statusDate")]
        public string StatusDate { get; set; }
    }

    /// <summary>
    /// Wrapper for audit/logging (inherits <see cref="ReturnResponse"/>). HTTP body is only <see cref="Bills"/> JSON array.
    /// </summary>
    [Serializable]
    [DataContract]
    public class SecureLinkBillsListResponse : ReturnResponse
    {
        [DataMember(Name = "bills")]
        public List<SecureLinkBillPaymentItem> Bills { get; set; }
    }

    /// <summary>
    /// Outcome of resolving a secure link and loading CRM unpaid bills (for controller mapping).
    /// </summary>
    [Serializable]
    public class SecureLinkBillsGetResult
    {
        public bool Success { get; set; }
        public SecureLinkBillsListResponse Data { get; set; }
        public int HttpStatusCode { get; set; }
        public string ErrorMessage { get; set; }
        public string ErrorCode { get; set; }
    }

    [Serializable]
    [DataContract]
    public class BillPaymentData
    {
        [DataMember]
        public decimal Amount { get; set; }

        [DataMember]
        public string Number { get; set; }

        [DataMember]
        public string InvoiceNo { get; set; }
    }


    public class booleanResult : ReturnResponse
    {
    }

    [Serializable]
    [DataContract]
    public class ConfirmBillPaymentResponse : ReturnResponse
    {
        [DataMember]
        public List<NumberList> NumberList { get; set; }
    }

    public class LBillPaymnetData
    {
        [DataMember]
        public BillPaymentData[] BillPaymnetData { get; set; }
    }

    [Serializable]
    [DataContract]
    public class NumberList
    {
        [DataMember]
        public string Number { get; set; }

        [DataMember]
        public double Amount { get; set; }

        [DataMember]
        public string Status { get; set; }
    }

    [Serializable]
    [DataContract]
    public class OnlineBillsPaymentResults : ReturnResponse
    {
        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }


    [Serializable]
    [DataContract]
    public class PendingBillsPaymentDetails : ReturnResponse
    {
        [DataMember]
        public string MSISDN { get; set; }

        [DataMember]
        public string MaskMSISDN { get; set; }

        [DataMember]
        public decimal TotalDueAmount { get; set; }

        [DataMember]
        public string InvoiceNo { get; set; }

        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public decimal MinimumAmount { get; set; }

        [DataMember]
        public decimal MaximumAmount { get; set; }

        [DataMember]
        public string NumberType { get; set; }

        [DataMember]
        public string SuspensionDate { get; set; }

        [DataMember]
        public string DueDate { get; set; }

        [DataMember]
        public string email { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PendingBillsPaymentResponse : ReturnResponse
    {
        [DataMember]
        public List<PendingBillsPaymentDetails> PendingBillsPaymentDetails { get; set; }
    }
}
