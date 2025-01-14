using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.CRMIntegration;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.PostPaidPlan
{


    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class ReasoneResult : ReturnResponse
    {
        [DataMember]
        public List<string> Reasones { get; set; }
    }

    [Serializable]
    [DataContract]
    public class DowngradeDetailsResponse : ReturnResponse
    {
        [DataMember]
        public int Status { get; set; }
        [DataMember]
        public string EffectiveDate { get; set; }
        [DataMember]
        public string PricePlanName { get; set; }
        [DataMember]
        public string PricePlanCode { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ExchangePlanSummaryResponse : ReturnResponse
    {
        [DataMember]
        public decimal PlanAdvancePaymentAmount { get; set; }
        [DataMember]
        public decimal DepositAmount { get; set; }
        [DataMember]
        public decimal AdvancePaymentAmount { get; set; }
        [DataMember]
        public string RankScoreSource { get; set; }
        [DataMember]
        public bool IsEligible { get; set; }
        [DataMember]
        public decimal TotalAmount { get; set; }
        [DataMember]
        public decimal PaymentAmount { get; set; }

        [DataMember]
        public decimal VatValue { get; set; }

        [DataMember]
        public decimal EligibilityCreditLimitAmount { get; set; }

        [DataMember]
        public decimal RemainingAdvancepayment { get; set; }

        [DataMember]
        public decimal NewbundlePrice { get; set; }

        [DataMember]
        public decimal OldbundlePrice { get; set; }

        //[DataMember]
        //public decimal TotalAmountWithUnpaidBills { get; set; }



    }


    [Serializable]
    [DataContract]
    public class FullOutstandingAmountResponse : ReturnResponse
    {
        [DataMember]
        public decimal FullOutstandingAmount { get; set; }
        [DataMember]
        public decimal BilledAmount { get; set; }
        [DataMember]
        public decimal UnbilledAmounts { get; set; }
        [DataMember]
        public decimal OutOfBundleUsage { get; set; }



    }

    [DataContract]
    [Serializable]
    public class OnlineExchangePlanPaymentResults : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }
    public class UpgradePlanDetailsResult : ReturnResponse
    {
        [DataMember]
        public long DataDifference { get; set; }

        [DataMember]
        public decimal priceDifference { get; set; }
        
        [DataMember]
        public string unit{ get; set; }
    }
    [Serializable]
    [DataContract]
    public class MigrationCheckEligibilityResponse : ReturnResponse
    {
        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public string IDType { set; get; }

        [DataMember]
        public string CityId { set; get; }

        [DataMember]
        public string CityDescription { set; get; }

        [DataMember]
        public string NationalityId { set; get; }

        [DataMember]
        public string NationalityDescription { set; get; }

        [DataMember]
        public string IDNumber { set; get; }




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

}
