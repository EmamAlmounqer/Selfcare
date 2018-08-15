using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using LP.WSC.Core.General;

namespace LP.WSC.Micro.DataContract.Extras
{
    [Serializable]
    [DataContract]
    public class SelectionRequest
    {
        [DataMember]
        public Extra[] Extras { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SelectionResult : ReturnResponse
    {
        [DataMember]
        public Extra[] Extras { get; set; }

    }



    [Serializable]
    [DataContract]
    public class PaymentResult : ReturnResponse
    {

    }


    [Serializable]
    [DataContract]
    public class SummaryResult : ReturnResponse
    {
        public Extra[] Extras { get; set; }
        public float TotalCost { get; set; }
        public float VATAmount { get; set; }
        public float CostVATex { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ListResult : ReturnResponse
    {
        [DataMember]
        public ExtraLookup[] Extras { get; set; }
    }
    [Serializable]
    [DataContract]
    public class Extra
    {
        [DataMember]
        public string Type { get; set; }
        [DataMember]
        public string Value { get; set; }
    }
    [Serializable]
    [DataContract]
    public class ExtraLookup : Extra
    {
        [DataMember]
        public string Price { get; set; }
    }
}
