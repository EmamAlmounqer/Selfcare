using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.DataSharing
{
    [Serializable]
    [DataContract]
    public class PlanShareSummaryResponse : ReturnResponse
    {
        [DataMember]
        public double TotalPlan { set; get; }
        [DataMember]
        public double MaxAllowedLimit { set; get; }
        [DataMember]
        public double Used { set; get; }
        [DataMember]
        public string Unit { set; get; }
        [DataMember]
        public int MaxAllowedConsumers { set; get; }
        [DataMember]
        public List<ActiveSharingObj> ActiveSharings { set; get; }
        [DataMember]
        public List<InactiveSharingsObj> InactiveSharings { set; get; }
        [DataMember]
        public List<RemovedSharingsObj> RemovedSharings { set; get; }



    }

    [Serializable]
    [DataContract]
    public class ActiveSharingObj
    {
        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public decimal Limit { set; get; }

        [DataMember]
        public decimal Used { set; get; }

        [DataMember]
        public decimal Available { set; get; }

        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public int PlanShareId { set; get; }

        [DataMember]
        public string Relation { set; get; }

        [DataMember]
        public string AvatarName { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public bool IsSuspended { set; get; }

        [DataMember]
        public NextCycleShareActionObj NextCycleShareAction { set; get; }


        [DataMember]
        public List<string> Requests { set; get; }
    }
    [Serializable]
    [DataContract]
    public class InactiveSharingsObj
    {
        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public string Relation { set; get; }

        [DataMember]
        public string AvatarName { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public EligilbityObj Eligilbity { set; get; }

    }



    [Serializable]
    [DataContract]
    public class NextCycleShareActionObj
    {
        [DataMember]
        public string Action { set; get; }

        [DataMember]
        public decimal Amount { set; get; }

    }

    [Serializable]
    [DataContract]
    public class RemovedSharingsObj
    {
        [DataMember]
        public string MSISDN { set; get; }

        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public decimal Limit { set; get; }

        [DataMember]
        public string Unit { set; get; }

        [DataMember]
        public decimal Used { set; get; }

        [DataMember]
        public string RemoveDate { set; get; }

        [DataMember]
        public string Relation { set; get; }

        [DataMember]
        public string AvatarName { set; get; }

        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public EligilbityObj Eligilbity { set; get; }

    }



    [Serializable]
    [DataContract]
    public class EligilbityObj
    {
        [DataMember]
        public bool IsEligible { set; get; }

        [DataMember]
        public List<IneligibilityReasonsObj> IneligibilityReasons { set; get; }

        [DataMember]
        public List<WarningsObj> Warnings { set; get; }


    }

    [Serializable]
    [DataContract]
    public class IneligibilityReasonsObj
    {
        [DataMember]
        public string Key { set; get; }

        [DataMember]
        public string Action { set; get; }


    }

    [Serializable]
    [DataContract]
    public class WarningsObj
    {
        [DataMember]
        public string Key { set; get; }

        [DataMember]
        public string Action { set; get; }


    }



    [Serializable]
    [DataContract]
    public class PlanShareUpdateRequest
    {
        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public double Limit { set; get; }

    }

    [Serializable]
    [DataContract]
    public class RequestMoreDataResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class PlanShareUpdateResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class NotifyUserToAddPlanResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class DeletePlanShareResponse : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class MainNumberResponse : ReturnResponse
    {
        [DataMember]
        public EligilbityObj Eligilbity { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PlanShareConsumerResponse : ReturnResponse
    {
        [DataMember]
        public SharedPlanDetailsObj SharedPlanDetails { set; get; }
    }

    [Serializable]
    [DataContract]
    public class PlanShareStatusResponse : ReturnResponse
    {
        [DataMember]
        public bool IsPlanShared { set; get; }
        [DataMember]
        public decimal TotalSharingAmounts { set; get; }
        [DataMember]
        public int ActiveSharingCount { set; get; }
        [DataMember]
        public string Unit { set; get; }

    }

    [Serializable]
    [DataContract]
    public class SharedPlanDetailsObj
    {
        [DataMember]
        public int PlanShareId { set; get; }

        [DataMember]
        public string MSISDN { set; get; }
        [DataMember]
        public string SharedFrom { set; get; }
        [DataMember]
        public string Unit { set; get; }

        [DataMember]
        public string Type { set; get; }
        [DataMember]
        public decimal Limit { set; get; }
        [DataMember]
        public decimal Used { set; get; }
        [DataMember]
        public decimal Available { set; get; }
        [DataMember]
        public decimal MaxAllowedLimit { set; get; }
    }
}
