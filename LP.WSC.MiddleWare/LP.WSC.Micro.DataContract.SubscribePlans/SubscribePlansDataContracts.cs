using LP.WSC.Core.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace LP.WSC.Micro.DataContract.SubscribePlans
{
    [Serializable]
    [DataContract]
    public class booleanResult : ReturnResponse
    {
   
   
    }


    [Serializable]
    [DataContract]
    public class SubscribeResponse : ReturnResponse
    {

        [DataMember]
        public List<PaymentMethod> PaymentMethod { set; get; }
    }


    [Serializable]
    [DataContract]
    public class ChangePlanResponse : ReturnResponse
    {

        [DataMember]
        public List<PaymentMethod> PaymentMethod { set; get; }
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
