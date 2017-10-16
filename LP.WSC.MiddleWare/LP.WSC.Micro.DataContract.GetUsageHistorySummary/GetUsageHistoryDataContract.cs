using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using LP.WSC.Core.General;
using LP.WSC.Micro.DataContract.GetPlans;

namespace LP.WSC.Micro.DataContract.GetUsageHistory
{

    [Serializable]
    [DataContract]
    public class UsageHistorySummaryResponse : ReturnResponse
    {
        [DataMember]
        public List<Plan> UsageHistorySummary { set; get; }
    }
   
    [Serializable]
    [DataContract]
    public enum eEventSubCategory
    {
        [EnumMember]
        Undefined = -1,
        [EnumMember]
        Outgoing = 0,
        [EnumMember]
        Forwarding = 1,
        [EnumMember]
        Received = 2,
        [EnumMember]
        Transferred = 3,
        [EnumMember]
        Incoming = 4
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
        LastMonth=1,
        CurrentMonth=2,
        AllTime=3
    }
}
