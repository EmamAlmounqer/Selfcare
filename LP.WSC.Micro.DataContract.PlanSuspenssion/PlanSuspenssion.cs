using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.PlanSuspenssion
{

    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {

    }

    [Serializable]
    [DataContract]
    public class GetPlanSuspenssion : ReturnResponse
    {
        [DataMember]
        public string StartDate { get; set; }
        [DataMember]
        public string ExpiryDate { get; set; }
        [DataMember]
        public int RemaningSuspenssionsCount { get; set; }
        [DataMember]
        public string Status { get; set; }
        [DataMember]
        public decimal Cost { set; get; }
        [DataMember]
        public decimal Duration { set; get; }
        [DataMember]
        public Extension Extension { set; get; }


    }


    [Serializable]
    [DataContract]
    public class Extension
    {

        [DataMember]
        public string ExtensionStartDate { get; set; }
        [DataMember]
        public string ExtensionExpiryDate { get; set; }



    }
}


