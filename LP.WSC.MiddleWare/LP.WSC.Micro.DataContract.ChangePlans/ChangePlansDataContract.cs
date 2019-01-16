using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.ChangePlans
{
    [Serializable]
    [DataContract]
    public class ChangePlanResponse : ReturnResponse
    {

        [DataMember]
        public List<PaymentMethod> PaymentMethod { set; get; }
    }
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
        [DataMember]
        public bool Transformation { set; get; }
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


    [Serializable]
    [DataContract]
    public class RefundResponse : ReturnResponse
    {
        [DataMember]
        public double newPlanPrice { set; get; }

        [DataMember]
        public double RefundAmount { set; get; }
        [DataMember]
        public double WalletNeededBalance { set; get; }
    }
}
