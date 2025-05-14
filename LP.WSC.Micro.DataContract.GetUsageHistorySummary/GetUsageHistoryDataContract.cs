using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;
using System.IO;

namespace LP.WSC.Micro.DataContract.GetUsageHistory
{
    [Serializable]
    [DataContract]
    public class UsageHistorySummaryResponse : ReturnResponse
    {
        [DataMember]
        public List<UsageHistorySummary> UsageHistorySummary { set; get; }
    }

    [Serializable]
    [DataContract]
    public class UsageHistoryDetailsResponse : ReturnResponse
    {
        [DataMember]
        public List<Calls_Details> Calls { set; get; }
        [DataMember]
        public List<Data_Details> Data { set; get; }
        [DataMember]
        public List<SMS_Details> SMS { set; get; }
        [DataMember]
        public List<Calls_Details> RoamingCalls { set; get; }
        [DataMember]
        public List<SMS_Details> RoamingSMS { set; get; }
        [DataMember]
        public List<Calls_INT_Details> InternationalCalls { set; get; }   
        [DataMember]
        public List<SMS_INT_Details> InternationalSMS { set; get; }
    }
    [Serializable]
    [DataContract]
    public class UserAccountHistoryResponse : ReturnResponse
    {
        [DataMember]
        public List<LP.WSC.NobillCommunicator.NobilAccountHistory.UserAccountHistory> userAccountHistories { get; set; }
    }
    public enum FilterIdType
    {
        LastMonth = 1,
        CurrentMonth = 2,
        AllTime = 3,


    }

    [Serializable]
    [DataContract]
    public class Calls_Details
    {
        //[DataMember]
        //public string Name { get; set; }
        [DataMember]
        public int Id { get; set; }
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
    public class Calls_INT_Details
    {
        //[DataMember]
        //public string Name { get; set; }
        [DataMember]
        public int Id { get; set; }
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
        public int Id { get; set; }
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
        public int Id { get; set; }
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
    public class SMS_INT_Details
    {
        //[DataMember]
        //public string Name { get; set; }
        //[DataMember]
        //public string Type { get; set; }
        [DataMember]
        public int Id { get; set; }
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
    public class UsageHistorySummary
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
        public int Count { get; set; }


    }
    [Serializable]
    [DataContract]
    public class UsageDailyDetails_Response : ReturnResponse
    {
        [DataMember]
        public List<UsageDailyDetails> DailyHistory { get; set; }

    }

    [Serializable]
    [DataContract]
    public class UsageDailyDetailsPAYG_Response : ReturnResponse
    {
        [DataMember]
        public List<UsageDailyDetailsPAYG> UsageDailyDetailsPAYG { get; set; }

    }
    [DataContract]
    public class UsageDailyDetails
    {
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public List<DailyDetails_Data> Data { get; set; }

    }

    [DataContract]
    public class UsageDailyDetailsPAYG
    {
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public List<DailyDetailsPAYG_Data> Data { get; set; }

    }
    [Serializable]
    [DataContract]
    public class DailyDetails_Data
    {
        [DataMember]
        public string Timestamp { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
    }

    [Serializable]
    [DataContract]
    public class DailyDetailsPAYG_Data
    {
        [DataMember]
        public string Timestamp { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public decimal Cost { get; set; }
        [DataMember]
        public string Type { get; set; }

    }
    [Serializable]
    [DataContract]
    public class UsageDailyDetails_ResponseV2 : ReturnResponse
    {
        [DataMember]
        public List<UsageDailyDetailsV2> DailyHistory { get; set; }

    }
    [DataContract]
    public class UsageDailyDetailsV2
    {
        [DataMember]
        public string Timestamp { get; set; }
        [DataMember]
        public List<DailyDetails_DataV2> Usage { get; set; }

    }
    [DataContract]
    public class DailyDetails_DataV2
    {
        [DataMember]
        public string Source { get; set; }
        [DataMember]
        public double Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
    }

    [DataContract]
    public class UsageSummaryResponse : ReturnResponse
    {
        [DataMember]
        public List<ServiceSummary> ServicesSummary { get; set; }

    }

    [DataContract]
    public class ServiceSummary
    {
        [DataMember]
        public string ServiceType { get; set; }
        [DataMember]
        public long Value { get; set; }
        [DataMember]
        public string Unit { get; set; }
        [DataMember]
        public int PeriodInDays { get; set; }


    }

    [DataContract]
    public class DownloadUsageSummary : ReturnResponse
    {
        [DataMember]
        public string DownloadPDFLink { get; set; }

    }



    [Serializable]
    [DataContract]
    public class UsageSummaryPDFResponse
    {
        [DataMember]
        public byte[] dataBytes { get; set; }
    }
}
