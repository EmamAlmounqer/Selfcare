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
        public List<Extra> Extras { get; set; }

    }

  
    [Serializable]
    [DataContract]
    public class PaymentResult : ReturnResponse
    {
        [DataMember]
        public string Status { set; get; }

        [DataMember]
        public string HTML_ANSWER { get; set; }

        [DataMember]
        public string OrderID { get; set; }
    }


    [Serializable]
    [DataContract]
    public class SummaryResult : ReturnResponse
    {
        [DataMember] public List<Extra> Extras { get; set; }
        [DataMember] public decimal TotalCost { get { return VATAmount + CostVATex; } }
        [DataMember] public decimal VATAmount { get; set; }
        [DataMember] public decimal CostVATex { get; set; }
    }

    [Serializable]
    [DataContract]
    public class ListResult : ReturnResponse
    {
        [DataMember]
        public List<ExtraLookup> Extras { get; set; }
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
        public decimal Price { get; set; }
    }
}
