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
