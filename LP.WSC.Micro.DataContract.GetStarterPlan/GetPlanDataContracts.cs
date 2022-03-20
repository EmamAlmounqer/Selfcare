using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.GetStarterPlan
{
    [Serializable]
    [DataContract]
    public class PlanData 
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public int Value { get; set; }
        [DataMember]
        public float Price { get; set; }
        [DataMember]
        public string Validity { get; set; }
        [DataMember]
        public string Unit { get; set; }

    }

    [Serializable]
    [DataContract]
    public class PlanDataResponse : ReturnResponse
    {
        [DataMember]
        public List<PlanData> result { set; get; }

    }

}