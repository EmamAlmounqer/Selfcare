using LP.WSC.Micro.DataContract.PaymentHistoryV2;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace DocumentsGenerator
{
    [Serializable]
    public class paymentHistoryData
    {
        public string ServiceType { get; set; }
        public double Amount { get; set; }
        public double VAT { get; set; }
        public List<LP.WSC.Micro.DataContract.PaymentHistoryV2.ServiceTypeDetails> ServiceTypeDetails { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PlanTypes
    {
        [DataMember]
        public int ID { get; set; }
        [DataMember]
        public string Name { get; set; }
    }

    [Serializable]
    [DataContract]
    public class AccountStatementRequest
    {
        [DataMember]
        public DateTime StartDate { get; set; }
        [DataMember]
        public DateTime EndDate { get; set; }
        [DataMember]
        public string PhoneNumber { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string FirstName { get; set; }
        [DataMember]
        public string LastName { get; set; }
        [DataMember]
        public List<PlanTypes> PlanTypes { get; set; }
    }
    [Serializable]
    [DataContract]
    public class AccountStatementData
    {
        [DataMember]
        public string CustomerName { get; set; }
        [DataMember]
        public float Balance { get; set; }
        [DataMember]
        public string AccountNo { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public DateTime StartDate { get; set; }
        [DataMember]
        public DateTime EndDate { get; set; }
        [DataMember]
        public decimal StartingBalance { get; set; }
        [DataMember]
        public decimal EndingBalance { get; set; }
        [DataMember]
        public string Lang { get; set; }
        [DataMember]
        public List<PaymentTransactions> PaymentTransactions { get; set; }
    }
    [Serializable]
    [DataContract]
    public class AccountStatementResponse : ReturnResponse
    {
        [DataMember]
        public string DocumentId { get; set; }
    }

    [Serializable]
    [DataContract]
    public class AccountStatementARResponse : ReturnResponse
    {
        [DataMember]
        public string DocumentId { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TaxInvoiceRequest
    {
        [DataMember]
        public string CRMCustomerId { get; set; }
        [DataMember]
        public string InvoiceNo { get; set; }
        [DataMember]
        public DateTime InvoiceDate { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string PhoneNumber { get; set; }
        [DataMember]
        public string TRN { get; set; }
        [DataMember]
        public string CompanyName { get; set; }
        [DataMember]
        public string CompanyAddress { get; set; }
        [DataMember]
        public string Code { get; set; }

        [DataMember]
        public List<TaxInvoiceDetails> InvoiceDetails { get; set; }
    }

    [Serializable]
    [DataContract]
    public class TaxInvoiceDetails
    {
        [DataMember]
        public string No { get; set; }
        [DataMember]
        public string Description { get; set; }
        [DataMember]
        public decimal? Quantity { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public decimal DiscountPercentage { get; set; }
        [DataMember]
        public decimal DiscountAmount { get; set; }
        [DataMember]
        public decimal SubTotal { get; set; }
        [DataMember]
        public decimal VATPercentage { get; set; }
        [DataMember]
        public decimal VatAmount { get; set; }
        [DataMember]
        public decimal Total { get; set; }

    }


    [Serializable]
    [DataContract]
    public class TaxInvoiceResponse : ReturnResponse
    {
        [DataMember]
        public string DocumentId { get; set; }
    }



    [Serializable]
    [DataContract]
    public abstract class ReturnResponse
    {
        [DataMember]
        public ResponseResult Response { get; set; }

        public ReturnResponse()
        {
            Response = new ResponseResult();
        }

    }



    [Serializable]
    [DataContract]
    public enum PlanType
    {
        VOICE_LCL = 1,
        SMS_LCL = 2,
        DATA = 3,
        VOICE_INT = 4,
        SMS_INT = 5,
        DATA_ROM = 6,
        SMS_ROM = 7,
        VOICE_IN_ROM = 8,
        VOICE_OUT_ROM = 9,
        DATA_SOCIAL = 10
    }


    [Serializable]
    [DataContract]
    public class UsageSummaryPDFDetails
    {
        [DataMember]
        public List<Calls_Details> Calls { set; get; }
        [DataMember]
        public List<Data_Details> Data { set; get; }
        [DataMember]
        public List<SMS_Details> SMS { set; get; }

    }

    [Serializable]
    [DataContract]
    public class Calls_Details
    {
        [DataMember]
        public double Duration { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public string Timestamp { get; set; }
        [DataMember]
        public string TrafficRecordType { get; set; }
        [DataMember]
        public string Destination { get; set; }
        [DataMember]
        public decimal Cost { get; set; }
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public string SourceChannel { get; set; }

    }

    [Serializable]
    [DataContract]
    public class Data_Details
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
        public string Source { get; set; }
        [DataMember]
        public decimal? Cost { get; set; }
        [DataMember]
        public string Timestamp { get; set; }
        [DataMember]
        public string SourceChannel { get; set; }
        [DataMember]
        public double Duration { get; set; }

    }

    [Serializable]
    [DataContract]
    public class SMS_Details
    {
        //[DataMember]
        //public string Name { get; set; }
        //[DataMember]
        //public string Type { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public string Timestamp { get; set; }
        [DataMember]
        public string Destination { get; set; }
        [DataMember]
        public decimal Cost { get; set; }
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public string TrafficRecordType { get; set; }
        [DataMember]
        public string SourceChannel { get; set; }
        [DataMember]
        public double Duration { get; set; }


    }
    [Serializable]
    [DataContract]
    public class UsageSummaryPDFResponse
    {
        [DataMember]
        public MemoryStream dataBytes { get; set; }
    }

    
}
