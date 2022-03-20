using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;



namespace LP.WSC.DataContracts
{
    //represent the user account history request that will filled up from the UI
    [Serializable]
    [DataContract]

    public class UserAccountHistoryRequest
    {
        [DataMember]
        public string MSISDN { get; set; }
        [DataMember]
        public DateTime fromDate { get; set; }
        [DataMember]
        public DateTime toDate { get; set; }
        [DataMember]
        public eEventType eventType { get; set; }
        [DataMember]
        public int quantity { get; set; }
    }
    [Serializable]
    [DataContract]
    public class UserAccountHistory
    {
        [DataMember]
        public string eventTypeField { get; set; }
        [DataMember]
        public eEventSubCategory eventSubCategoryField { get; set; }
        [DataMember]
        public string eventDateTimeField { get; set; }
        [DataMember]
        public string phoneNumberField { get; set; }
        [DataMember]
        public string currencyField { get; set; }
        [DataMember]
        public string durationField { get; set; }
        [DataMember]
        public string amountField { get; set; }
        [DataMember]
        public string dataVolumeField { get; set; }
        [DataMember]
        public string adjustmentTypeField { get; set; }
        [DataMember]
        public string adjustmentReasonField { get; set; }
        [DataMember]
        public string dateTimeOrdering { get; set; }
        [DataMember]
        public string SourceMSISDN { get; set; }

    }

    //represent the user account history Response that will filled up from the UI
    [Serializable]
    [DataContract]
    public class UserAccountHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<UserAccountHistory> userAccountHistories { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PostpaidBillResponse : ReturnResponse
    {
        [DataMember]
        public List<CRMResponse> CRMResponse{ set; get; }
    }

     [Serializable]
    [DataContract]
    public class GetRelatedMSISDNsResponse : ReturnResponse
    {
        [DataMember]
         public string[] RelatedMSISDNs { set; get; }
    }



}
