using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace LP.WSC.DataContracts.ResponseDataContract
{
    [Serializable]
    [DataContract]
      public enum SubscriptionManagementPricePlan
        {
            [EnumMember(Value = "Successful Operation")]
            SuccessfulOperation = 0,
            [EnumMember(Value = "Subscription not found")]
            SubscriptionNotFound= 1,
            [EnumMember(Value = "Access denied")]
            AccessDenied = 2,
            [EnumMember(Value = "General Error. Please try again")]
            GeneralError_PleaseTryAgain = 3,
            [EnumMember(Value = "Network Connection Error")]
            NetworkConnectionError = 4,
            [EnumMember(Value = "Phone Number not found")]
            PhoneNumberNotFound = 5,
            [EnumMember(Value = "Nobill Related Error")]
            NobillRelatedError = 7,
            [EnumMember(Value = "Transfer Account Fund is Unsuccessful")]
            TransferAccountFundIsUnsuccessful = 14,
            [EnumMember(Value = "Transfer Counters Funds is not successful")]
            TransferCountersFundsIsNotSuccessful = 15,
            [EnumMember(Value = "MSISDN Length is not correct it should be 11 Digits")]
            MSISDNLengthIsNotCorrectItShouldBe11Digits = 17,
            [EnumMember(Value = "Provisioning Error")]
            ProvisioningError = 19
    }
    [Serializable]
    [DataContract]
    public class ViewPUKcodeResponse : ReturnResponse
    {
        [DataMember]
      public string PUKcode { set; get; }
    }
    [Serializable]
    [DataContract]
    public class ChangeNumberResponse : ReturnResponse
    {
        [DataMember]
        public string NewMSISDN { set; get; }
    }

 [Serializable]
    [DataContract]
    public class strandedToPremiumUpgradeFeeResponse : ReturnResponse
    {
        [DataMember]
     public string strandedToPremiumUpgradeFeeAmount { set; get; }
        [DataMember]
        public string AmountToBePaid { set; get; }
    }

    [Serializable]
    [DataContract]
    public class MigratePreToPostPricePlans
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string PreToPostPricePlansType { set; get; }
      
    }

    [Serializable]
    [DataContract]
    public class MigratePreToPostPricePlansResponse : ReturnResponse
    {
        [DataMember]
        public List<MigratePreToPostPricePlans> PreToPostPricePlan { set; get; }
    }

    [DataContract]
    [Serializable]
    public class ExchangePricePlanResults : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }


    }
    
}
