using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.WSC.DataContracts
{
    [DataContract]
    [Serializable]
    public class VoucherRefillData
    {
        [DataMember]
        public string refillAmount { set; get; }
        [DataMember]
        public string balance { set; get; }
        [DataMember]
        public string balanceCurrency { set; get; }
    }

    [DataContract]
    [Serializable]
    public class CreditCardResponse : ReturnResponse
    {
        [DataMember]
        public List<CreditCardInfoResp> result { get; set; }
    }



     [DataContract]
    [Serializable]
    public class GetVoucherDenominationResponse : ReturnResponse
    {
        [DataMember]
         public string Denomination { get; set; }
    }



    

    [DataContract]
    [Serializable]
    public class VoucherRefillDataResponse : ReturnResponse
    {
        [DataMember]
        public VoucherRefillData result { get; set; }
    }

    [DataContract]
    [Serializable]
    public class CreditCardInfo
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string PSPID { set; get; }
        [DataMember]
        public string ORDERID { set; get; }
        [DataMember]
        public string USERID { set; get; }
        [DataMember]
        public string PSWD { set; get; }
        [DataMember]
        public string ALIAS { set; get; }
        [DataMember]
        public string CARDNO { set; get; }
    }
    [DataContract]
    [Serializable]
    public class CreditCardInfoResp
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string ALIAS { set; get; }
        [DataMember]
        public string CARDNO { set; get; }
        [DataMember]
        public string CardType { set; get; }
        [DataMember]
        public string HolderName { set; get; }
        [DataMember]
        public string ExpiryDate { set; get; }

    }
    [DataContract]
    [Serializable]
    public class MsisdnDenomnationInfoResponse : ReturnResponse
    {
        [DataMember]
        public List<MsisdnDenomnationInfo> result { get; set; }
    }
    [DataContract]
    [Serializable]
    public class MsisdnDenomnationInfo
    {
        [DataMember]
        public string DestAmount { get; set; }
        [DataMember]
        public string DestCurrency { get; set; }
        [DataMember]
        public string LocalAmount { get; set; }
    }

    [DataContract]
    [Serializable]
    public class Denomination
    {
        [DataMember]
        public int Id { set; get; }
        [DataMember]
        public string Value { set; get; }



    }
    [DataContract]
    [Serializable]
    public class DenominationRespons_creditmng : ReturnResponse
    {
        [DataMember]
        public decimal[] result { set; get; }
    }

    [DataContract]
    [Serializable]
    public class DenominationRespons : ReturnResponse
    {
        [DataMember]
        public List<Denomination> result { set; get; }
    }
    [DataContract]
    [Serializable]
    public class TopUpDateResponse : ReturnResponse
    {
        [DataMember]
        public TopUpResponse result { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PostpaidBillHisoryResponse : ReturnResponse
    {
        [DataMember]
        public List<Bill> InvoicesList { set; get; }
    }

    [Serializable]
    [DataContract]
    public class Bill
    {
        [DataMember]
        public string Month { set; get; }
        [DataMember]
        public string BillDate { set; get; }
        [DataMember]
        public string BillDueDate { set; get; }
        [DataMember]
        public string BillAmount { set; get; }
        [DataMember]
        public string InvoiceNumber { set; get; }
        [DataMember]
        public string Status { set; get; }
    }

    [Serializable]
    [DataContract]
    public class RegisterCreditCardRespinse : ReturnResponse
    {
        [DataMember]
        public string ID { set; get; }
    }

    [Serializable]
    [DataContract]
    public class CheckSubscribeThresholdResponse : ReturnResponse
    {
        [DataMember]
        public string Denomination { set; get; }
    }

    

    [DataContract]
    [Serializable]
    public class TopUpResponse
    {
        [DataMember]
        public int StatusCode { get; set; }
        [DataMember]
        public double ValidateInputValue { get; set; }
        [DataMember]
        public string DestinationCurrency { get; set; }
        [DataMember]
        public string ErrorText { get; set; }
        [DataMember]
        public double TopUpSentAmount { get; set; }
        [DataMember]
        public double InputVlaue { get; set; }
        [DataMember]
        public string AuthenticationKey { get; set; }
        [DataMember]
        public int ErrorCode { get; set; }
        [DataMember]
        public string DestinationMsISDN { get; set; }
        [DataMember]
        public string MsISDN { get; set; }
        [DataMember]
        public string TransactionID { get; set; }
        [DataMember]
        public double OutputValue { get; set; }
        [DataMember]
        public bool SMSSent { get; set; }
        [DataMember]
        public string OriginatingCurrency { get; set; }
    }

    [DataContract]
    [Serializable]
    public class AccountBalance : ReturnResponse
    {
        [DataMember]
        public decimal Balance;
        [DataMember]
        public string Currency;

    }
    //    ServiceUnavailable = -1,
    //Success = 0,
    //UnknownSubscriber = 2,
    //SourceAndDestinationSame = 3,
    //PinMismatch = 4,
    //TransferAmountBelowMin = 5,
    //TransferAmountAboveMax = 7,
    //InvalidSourcePhoneNumber = 20,
    //InvalidDestinationPhoneNumber = 21,
    //InvalidPin = 22,
    //InsuffientCredit = 23,
    //SourcePhoneNumberNotFound = 26,
    //DestinationPhoneNumberNotFound = 27
    //==================
    public enum CreditTransferServiceResponseCode
    {
        ServiceUnavailable = -1,
        Success = 0,
        SourceAndDestinationSame = 3,
        PinMismatch = 4,
        TransferAmountBelowMin = 5,
        TransferAmountAboveMax = 7,
        InvalidPin = 22,
        InsuffientCredit = 23,
        SourcePhoneNumberNotFound = 26,
        DestinationPhoneNumberNotFound = 27,
        UnknownSubscriber = 2,
        ApartyandBpartyphonenumbersaresame = 3,
        Invalidcredittransferpassword = 4,
        AmountrequestedislessthantheminimumtransferrableamountbyAparty = 5,
        AmountrequestedismorethanthemaximumamountthatcanbetransferredbytheAparty = 7,
        Miscellaneouserror = 14,
        InvalidSourcePhoneNumber = 20,
        InvalidDestinationPhoneNumber = 21,
        InvalidPIN = 22,
        InsufficientCredit = 23,
        SubscriptionNotFound = 24,
        ConcurrentUpdateDetected = 25,
        SourceSubscriptionNotFound = 26,
        DestinationSubscriptionNotFound = 27,
        UserNotAllowedToCallThisMethod = 28,
        ConfigurationError = 29,
        PropertyNotFound = 30,
        ExpiredReservationCode = 31,
        BadRequest = 32,
        Credittransferisnotallowedtothissuchaccounttype = 33,
        Subscriptionhasbeenreachedthenumberoftransfersperday = 34,
        InsufficientRemainingCredit = 35,
        Transferamountshouldbeamultipleof5 = 36,
        Anerroroccurredwhilesendingsmstothedestinationmsisdn = 37,
        Anerroroccurredwhilereserveamount = 38,
        Failedtocredittheamounttothesourcemsisdn = 39,
        Yourbalanceremainingshouldbemorethan50 = 40

    }

    public enum RechargServiceStatus
    {
        Initial = 1,
        Waitingpaymentconfirmation = 2,
        Confirmcharged = 3,
        Failed = 4,
        PaidNotCharged = 5,//added by osama 22-10-2014
    }

    public enum ePaymentTypes
    {
        CreditCard = 1,
        Shop = 2
    }
    [DataContract]
    [Serializable]
    public class OneTimeRechargeResults : ReturnResponse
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
    public class RegisterCreditCardWithVerificationResults : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }

        [DataMember]
        public string Note { get; set; }
    }

 [DataContract]
    [Serializable]
    public class ConfirmRegisterCreditCardWithVerificationResult : ReturnResponse
    {
        [DataMember]
        public string Note { get; set; }
        [DataMember]
        public bool result { set; get; }
    }



    [DataContract]
    [Serializable]
    public class IncreaseCreditLimitResults : ReturnResponse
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
    public class PayPostPaidBillResults : ReturnResponse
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
    public class OneTimeRechargeResult : ReturnResponse
    {
        [DataMember]
        public OneTimeRechargeResults result { set; get; }
    }
    [DataContract]
    [Serializable]
    public class PayPostPaidBillResult : ReturnResponse
    {
        [DataMember]

        public PayPostPaidBillResults result { set; get; }
    }
    [DataContract]
    [Serializable]
    public class BuyOperationInfo
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public string ALIAS { get; set; }
        // [DataMember]
        //  public string CardNo { get; set; }
        [DataMember]
        public decimal AMOUNT { get; set; }
        //web con  public string Currency { get; set; }
        [DataMember]
        public string OrderDescription { get; set; }
        [DataMember]
        public string CustomerName { set; get; }
        [DataMember]
        public string OrderId { set; get; }
    }

    public class CRM_USSD_YouSaveResponse : ReturnResponse
    {
        public string Balance { get; set; }
        public string SavedAmount { get; set; }
    }
    public class CRM_USSD_CreditLimitResponse : ReturnResponse
    {
        //public string WebServiceName { get; set; }
        //public string WebServiceMethodName { get; set; }
        //public string ErrorCode { get; set; }
        //public string ErrorMessage { get; set; }
        public string ResultValue { get; set; }
        public string Value { get; set; }
        public string CreditLimit { get; set; }

    }



    public class PaymentAndTargetTableCheckStatus
    {
        public int TargetTableStatus { get; set; }
        public int PaymentTransactionsStatus { get; set; }
    }
    [Serializable]
    [DataContract]
    public class CRM_USSD_PaymentsWebMethodResponse:ReturnResponse
    {
        [DataMember]
        public string ResultValue { set; get; }
        [DataMember]
        public string PaidAmount { set; get; }
        [DataMember]
        public string AdvanceAmount { set; get; }
        [DataMember]
        public string RemainingAmount { set; get; }
        [DataMember]
        public string UnBillChargesAmount { set; get; }

    }


  [Serializable]
    [DataContract]
    public class CRM_USSD_UpdateOOBUAWebMethodResponse:ReturnResponse
    {
        [DataMember]
        public string ResultValue { set; get; }
        [DataMember]
        public string Value { set; get; }
        [DataMember]
        public string CreditLimit { set; get; }
    }

  [Serializable]
  [DataContract]
  public class PostpaidPaymentsHistoryResponse : ReturnResponse
  {
    
      [DataMember]
      public List<PostpaidPaymentsHistory> PostpaidPaymentsHistory { set; get; }

  }
   
  public class PostpaidPaymentsHistory 
    {
     
        [DataMember]
        public decimal AllocatedAmount { set; get; }
        [DataMember]
        public string ContractNumber { set; get; }
        [DataMember]
        public string CreatedBy{ set; get; }
        [DataMember]
        public string Notes { set; get; }
        [DataMember]
        public decimal PaymentAmount { set; get; }
        [DataMember]
        public string PaymentDate { set; get; }
        [DataMember]
        public string PaymentMethod { set; get; }
        [DataMember]
        public string PaymentMethodDescription { set; get; }
        [DataMember]
        public string PaymentSubType{ set; get; }
        [DataMember]
        public string PaymentSubTypeDescription { set; get; }
        [DataMember]
        public string PaymentType { set; get; }
        [DataMember]
        public string PaymentTypeDescription { set; get; }
        [DataMember]
        public string PhoneNumber { set; get; }
      
     
    }
     [Serializable]
     [DataContract]
     public class PostpaidPaymentsHistoryResult
     {
         [DataMember]
         public string ErrorCode  { set; get; }
         [DataMember]
         public string ErrorDetails  { set; get; }
         [DataMember]
         public string ErrorMessage  { set; get; }
         [DataMember]
         public string ErrorType  { set; get; }
         [DataMember]
         public string ServiceInformation  { set; get; }
         [DataMember]
         public string Status { set; get; }
         [DataMember]
         public string WebServiceMethodName { set; get; }
         [DataMember]
         public string WebServiceName { set; get; }
         [DataMember]
         public string WebServiceNameSpace { set; get; }
     }


    #region 0000000000000000000000000000000000000000000   Classes For Casting Eskadinea   00000000000000000000000000000000000000000000000000
    [DataContract]
    [Serializable]
    public class BillingPaymentDetailResult : ReturnResponse
    {
        public BillingPaymentDetailResult()
        {
            this.Results = new BillingPaymentDetail();
        }

        private string statusField;

        private BillingPaymentDetail resultsField;

        public string Status
        {
            get
            {
                return this.statusField;
            }
            set
            {
                this.statusField = value;
            }
        }
        [DataMember]
        public BillingPaymentDetail Results
        {
            get
            {
                return this.resultsField;
            }
            set
            {
                this.resultsField = value;
            }
        }

        public override string ToString()
        {

            int ii = this.Results.YourTier.Length;
            string yourTiermsg = string.Empty;
            if (ii > 0)
            {
                for (int i = 0; i < ii; i++)
                {
                    yourTiermsg =
                         string.Format("Data:{0},OffnetMinutes:{1},OffnetSMS:{2},OnnetMinutes: {3},OnnetSMS: {4}",
                             this.Results.YourTier[i].Data, this.Results.YourTier[i].OffnetMinutes,
                             this.Results.YourTier[i].OffnetSMS, this.Results.YourTier[i].OnnetMinutes,
                             this.Results.YourTier[i].OnnetSMS);
                }
                yourTiermsg = '"' + yourTiermsg + '"';
            }
            else
            {
                yourTiermsg = "{Data: {0},OffnetMinutes:{0} ,OffnetSMS:{0},OnnetMinutes: {0},OnnetSMS: {0}}";
            }
            return
               string.Format(
                   "Status ={0},Results: OOBUA:{1},SavedAmount: {2},SelectedTier: {3},YourTier:[{4}]",
                 this.Status, this.Results.OOBUA,
                   this.Results.SavedAmount, this.Results.SelectedTier, yourTiermsg);

        }
    }


    public class BillingPaymentDetail
    {
        public BillingPaymentDetail()
        {
            this.YourTier = new TierDetail[] { };
        }
        private string selectedTierField;

        private double TotalDueAmountField;

        private double savedAmountField;

        private double DueAmountField;

        private string PackageField;

        private double oOBUAField;

        private string DateField;

        private string DueDateField;

        private string InvoiceNoField;
        private TierDetail[] yourTierField;

        /// <remarks/>
        public string SelectedTier
        {
            get
            {
                return this.selectedTierField;
            }
            set
            {
                this.selectedTierField = value;
            }
        }

        /// <remarks/>
        public double SavedAmount
        {
            get
            {
                return this.savedAmountField;
            }
            set
            {
                this.savedAmountField = value;
            }
        }

        /// <remarks/>
        public double OOBUA
        {
            get
            {
                return this.oOBUAField;
            }
            set
            {
                this.oOBUAField = value;
            }
        }

        public double TotalDueAmount
        {
            get
            {
                return this.TotalDueAmountField;
            }
            set
            {
                this.TotalDueAmountField = value;
            }
        }

        public double DueAmount
        {
            get
            {
                return this.DueAmountField;
            }
            set
            {
                this.DueAmountField = value;
            }
        }

        public string Package
        {
            get
            {
                return this.PackageField;
            }
            set
            {
                this.PackageField = value;
            }
        }

        public string Date
        {
            get
            {
                return this.DateField;
            }
            set
            {
                this.DateField = value;
            }
        }

        public string DueDate
        {
            get
            {
                return this.DueDateField;
            }
            set
            {
                this.DueDateField = value;
            }
        }

        public string InvoiceNo
        {
            get
            {
                return this.InvoiceNoField;
            }
            set
            {
                this.InvoiceNoField = value;
            }
        }
        /// <remarks/>
        public TierDetail[] YourTier
        {
            get
            {
                return this.yourTierField;
            }
            set
            {
                this.yourTierField = value;
            }
        }
    }


    public class TierDetail
    {

        private double onnetMinutesField;

        private double offnetMinutesField;

        private double onnetSMSField;

        private double offnetSMSField;

        private double dataField;

        /// <remarks/>
        public double OnnetMinutes
        {
            get
            {
                return this.onnetMinutesField;
            }
            set
            {
                this.onnetMinutesField = value;
            }
        }

        /// <remarks/>
        public double OffnetMinutes
        {
            get
            {
                return this.offnetMinutesField;
            }
            set
            {
                this.offnetMinutesField = value;
            }
        }

        /// <remarks/>
        public double OnnetSMS
        {
            get
            {
                return this.onnetSMSField;
            }
            set
            {
                this.onnetSMSField = value;
            }
        }

        /// <remarks/>
        public double OffnetSMS
        {
            get
            {
                return this.offnetSMSField;
            }
            set
            {
                this.offnetSMSField = value;
            }
        }

        /// <remarks/>
        public double Data
        {
            get
            {
                return this.dataField;
            }
            set
            {
                this.dataField = value;
            }
        }
    }
    #endregion


}
