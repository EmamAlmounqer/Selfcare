using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.PostPaidBillManagment
{

    [Serializable]
    [DataContract]
    public class ListofPendingInvoiceDetailsResponse : ReturnResponse
    {
        [DataMember]
        public List<PendingInvoiceDetails> PendingInvoiceDetails { get; set; }
    }
    [Serializable]
    [DataContract]
    public class PendingInvoiceDetails 
    {
        [DataMember]
        public string InvoiceNo { get; set; }
        [DataMember]
        public string DueDate { get; set; }
        [DataMember]
        public string PricePlanName { get; set; }
        [DataMember]
        public string PricePlanCode { get; set; }
        [DataMember]
        public List<OutOfBundleUsages> OutOfBundleUsage { get; set; }
        [DataMember]
        public decimal MonthlySubFees { get; set; }
        [DataMember]
        public decimal UsageSubFee { get; set; }
        [DataMember]
        public decimal TaxAmount { get; set; }
       

        [DataMember]
        public decimal TotalMonthlyCharges { get; set; }

        [DataMember]
        public decimal OptimaSavings { get; set; }

        [DataMember]
        public decimal TotalDueAmount { get; set; }

        [DataMember]
        public decimal TaxableAmount { get; set; }



        [DataMember]
        public double PreviousBalance { get; set; }

        [DataMember]
        public string OptimaPplCode { get; set; }

        [DataMember]
        public string OptimaPplName { get; set; }

        [DataMember]
        public double ReceivedPayment { get; set; }

        [DataMember]
        public string FromDate { get; set; }

        [DataMember]
        public string ToDate { get; set; }


    }


    public class OutOfBundleUsages
    {
        public string Type { get; set; }
        public decimal UsageBasedSubFees { get; set; }
    }

    [Serializable]
    [DataContract]
    public class SCDownloadBillInvoiceResponse : ReturnResponse
    {
        [DataMember]
        public byte[] FileByteArray { get; set; }
    }
   
    [Serializable]
    [DataContract]
    public class InvoicesListResponse : ReturnResponse
    {
        [DataMember]
        public List<InvoiceDetails> InvoicesList { get; set; }

        [DataMember]
        public decimal DueAmount { get; set; }

        
    }

    [Serializable]
    [DataContract]
    public class InvoiceDetails
    {
        [DataMember]
        public string Month { get; set; }
        [DataMember]
        public string BillDate { get; set; }
        [DataMember]
        public string BillDueDate { get; set; }
        [DataMember]
        public decimal BillAmount { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public string InvoiceNo { get; set; }
    }

   

    [Serializable]
    [DataContract]
    public class LastInvoiceUsageResponse : ReturnResponse
    {
        [DataMember]
        public double SavedAmount { get; set; }
        [DataMember]
        public double OutOfBundleUsage { get; set; }
        [DataMember]
        public double TotalDueAmount { get; set; }
        [DataMember]
        public double DueAmount { get; set; }
        [DataMember]
        public string Package { get; set; }
        [DataMember]
        public string Date { get; set; }
        [DataMember]
        public string DueDate { get; set; }
        [DataMember]
        public string InvoiceNo { get; set; }
        [DataMember]
        public string TaxAmount { get; set; }
        [DataMember]
        public string SelectedTier { get; set; }
        [DataMember]
        public TierDetails TierDetails { get; set; }

    }


    public class TierDetails
    {
        [DataMember]
        public string OnnetMinutes { get; set; }
        [DataMember]
        public string OffnetMinutes { get; set; }
        [DataMember]
        public string OnnetSMS { get; set; }
        [DataMember]
        public string OffnetSMS { get; set; }
        [DataMember]
        public string Data { get; set; }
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

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        //[DataMember]
        //public bool result { set; get; }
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

    [DataContract]
    [Serializable]
    public class FullOutstandingAmountResponse :ReturnResponse
    {
        [DataMember]
        public decimal FullOutstandingAmount { get; set; }
        [DataMember]
        public decimal BilledAmount { get; set; }
        [DataMember]
        public decimal UnbilledAmounts { get; set; }
        [DataMember]
        public decimal OutOfBundleUsage { get; set; }
        [DataMember]
        public string BillStartDate { get; set; }
        [DataMember]
        public string BillEndtDate { get; set; }
        [DataMember]
        public decimal VatAmount { get; set; }
        [DataMember]
        public decimal FullOutstandingAmountVated { get; set; }


    }
    [DataContract]
    [Serializable]
    public class AutomaticBillFromCardResponse : ReturnResponse
    {
    }
}
