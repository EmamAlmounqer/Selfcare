using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;
using Newtonsoft.Json;

namespace LP.WSC.Micro.DataContract.FraudManagement
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class InsertFraudResult : ReturnResponse
    {
        [DataMember]
        public string OperatorTCN { get; set; }
    }


    [Serializable]
    [DataContract]
    public class GetLookupsResponse : ReturnResponse
    {
        [DataMember]
        public string LookupID { set; get; }
        [DataMember]
        public string LookupNameEN { set; get; }

        [DataMember]
        public string LookupNameAR { set; get; }

        [DataMember]
        public List<LookupItem> LookupItems { set; get; }
       


    }


    [Serializable]
    [DataContract]
    public class GetLookupsV2Response : ReturnResponse
    {
        [DataMember]
        public string LookupID { set; get; }
        [DataMember]
        public string LookupNameEN { set; get; }

        [DataMember]
        public string LookupNameAR { set; get; }

        [DataMember]
        public List<LookupItemV2> LookupItems { set; get; }



    }




    [Serializable]
    [DataContract]
    public class LookupItemV2
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string NameAR { set; get; }

        [DataMember]
        public string NameEN { set; get; }

        [DataMember]
        public int RequestTypeID { set; get; }

        [DataMember]
        public string FraudGenericType { set; get; }

        [DataMember]
        public List<LookupSubItem> LookupSubItems { set; get; }

    }


    [Serializable]
    [DataContract]
    public class LookupSubItem
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string NameAR { set; get; }

        [DataMember]
        public string NameEN { set; get; }

        [DataMember]
        public int RequestTypeID { set; get; }

        [DataMember]
        public string FraudGenericType { set; get; }



    }


    [Serializable]
    [DataContract]
    public class GetLookupsV2Response : ReturnResponse
    {
        [DataMember]
        public string LookupID { set; get; }
        [DataMember]
        public string LookupNameEN { set; get; }

        [DataMember]
        public string LookupNameAR { set; get; }

        [DataMember]
        public List<LookupItemV2> LookupItems { set; get; }



    }




    [Serializable]
    [DataContract]
    public class LookupItemV2
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string NameAR { set; get; }

        [DataMember]
        public string NameEN { set; get; }

        [DataMember]
        public int RequestTypeID { set; get; }

        [DataMember]
        public string FraudGenericType { set; get; }

        [DataMember]
        public List<LookupSubItem> LookupSubItems { set; get; }

    }


    [Serializable]
    [DataContract]
    public class LookupSubItem
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string NameAR { set; get; }

        [DataMember]
        public string NameEN { set; get; }

        [DataMember]
        public int RequestTypeID { set; get; }

        [DataMember]
        public string FraudGenericType { set; get; }



    }

    [Serializable]
    [DataContract]
    public class LookupItem
    {
        [DataMember]
        public int ID { set; get; }
        [DataMember]
        public string NameAR { set; get; }

        [DataMember]
        public string NameEN { set; get; }

        [DataMember]
        public int RequestTypeID { set; get; }

        [DataMember]
        public string FraudGenericType { set; get; }



    }



    public class InsertFraudResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string OperatorTCN { get; set; }

    }
    public class BaseResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class SubmitFraudSurveyFeedbackRequest
    {
        public string OperatorTCN { get; set; }
        public string ServiceRating { get; set; }
        public string ServiceFeedback { get; set; }
    }
    public class BaseResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }


    public class InsertFraudRequest
    {
        public string ReportingMSISDN { get; set; }
        public string ReportedMSISDN { get; set; }
    ///    public int ReportedOperatorID { get; set; }

        public string UserName { get; set; }
        public bool IsReportedByOtherOperator { get; set; }
        public int FraudRequestTypeID { get; set; }

        public int FraudRequestSubTypeID { get; set; }
    //    public int CategoryID { get; set; }
        public DateTime ReceivedDate { get; set; }

        public string Notes { get; set; }
        public int reportingChannel { get; set; }
        public string SMSContent { get; set; }
        public string Lang { get; set; }
    }


    public class FraudManagementLookup
    {
        [JsonProperty("LookupID")]
        public string LookupID { get; set; }
        [JsonProperty("LookupNameEN")]
        public string LookupNameEN { get; set; }
        [JsonProperty("LookupNameAR")]
        public string LookupNameAR { get; set; }
        [JsonProperty("LookupItems")]
        public List<FraudManagementLookupItem> LookupItems { get; set; }
    }

    public class FraudManagementLookupItem
    {
        [JsonProperty("ID")]
        public int ID { get; set; }
        [JsonProperty("NameAR")]
        public string NameAR { get; set; }
        [JsonProperty("NameEN")]
        public string NameEN { get; set; }
        [JsonProperty("RequestTypeID")]
        public int? RequestTypeID { get; set; }
        [JsonProperty("FraudGenericType")]
        public int? FraudGenericType { get; set; }
    }

    public enum FraudGenericType
    {
        Call = 1,
        SMS = 2,
        LandLine = 3,
        SenderName = 4,
        International=5
    }





}
