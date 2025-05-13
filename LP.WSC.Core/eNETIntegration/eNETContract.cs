using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Core.eNETIntegration
{

    public class eNETAccountVerificationRequest
    {
        public string MSISDN { get; set; }
        public string DonorId { get; set; }
        public string OTP { get; set; }
    }

    public class eNETAccountVerificationResponse
    {
        public string StatusDesc { get; set; }
        public string Company { get; set; }
        public string MobileType { get; set; }
        public double CurrentBalance { get; set; }
        public string AmountWithCharges { get; set; }
        public double MinimumAmount { get; set; }
        public double ServiceCharge { get; set; }
        public string ExpireDate { get; set; }
    }


    public class eNETDonorsResponse
    {
        public int CatID { get; set; }
        public string Category { get; set; }
        public int CompanyID { get; set; }
        public string CompanyName { get; set; }
        public int DonorId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int ServiceTypeID { get; set; }
        public string ServiceTypeName { get; set; }
        public string Label { get; set; }
        public int MaxSize { get; set; }
        public int MinSize { get; set; }
        public bool AmountReadOnly { get; set; }
    }

    public class eNETTransactionInitialRequest
    {
        public decimal Amount { get; set; }
        public string MSISDN { get; set; }
        public int DonorId { get; set; }
    }

    public class eNETTransactionRequest
    {
        public string TransactionId { get; set; }
    }

    public class eNETTransactionResponse
    {
        public List<string> CommittedTransactions { get; set; }
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int ProductId { get; set; }
        public double Amount { get; set; }
        public string Account { get; set; }
        public string AccountOption { get; set; }
        public string ContractId { get; set; }
        public string ContractAmount { get; set; }
        public double Fees { get; set; }
        public string TransactionDateTime { get; set; }
        public int TransactionId { get; set; }
        public string Error { get; set; }
        public int IntegrationLogId { get; set; }
        public string CommittedTransactionId { get; set; }
    }

    public class eNETTransactionConfirmationRequest
    {
        public string TransactionId { get; set; }
    }

    public class eNETTransactionConfirmationResponse
    {
        public int StatusCode { get; set; }
        public string Result { get; set; }
    }

    public class eNETTransactionByMSISDNRequest
    {
        public string MSISDN { get; set; }
    }
}
