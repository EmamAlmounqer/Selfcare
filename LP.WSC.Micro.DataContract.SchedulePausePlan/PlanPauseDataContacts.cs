using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;


namespace LP.WSC.Micro.DataContract.PlanPause
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
     
    }

    [Serializable]
    [DataContract]
    public class ResumePausedPlanResponse : ReturnResponse
    {
        [DataMember]
        public List<PaymentMethod> PaymentMethod { get; set; }
    }

    [Serializable]
    [DataContract]
    public class PaymentMethod
    {
        [DataMember]
        public string Name { set; get; }

        [DataMember]
        public double Amount { set; get; }
    }
}
