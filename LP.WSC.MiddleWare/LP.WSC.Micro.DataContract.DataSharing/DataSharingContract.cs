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
        public List<ActiveSharingObj> ActiveSharings { set; get; }
        [DataMember]
        public List<InactiveSharingsObj> InactiveSharings { set; get; }

    }

    [Serializable]
    [DataContract]
    public class ActiveSharingObj
    {
        [DataMember]
        public string Type { set; get; }

        [DataMember]
        public double Limit { set; get; }

        [DataMember]
        public double Used { set; get; }

        [DataMember]
        public string MSISDN { set; get; }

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


   
}
